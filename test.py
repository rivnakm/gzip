#!/usr/bin/env python3
# pyright: reportExplicitAny=false

import datetime as dt
import shutil
import tempfile
import humanize
import os
import subprocess
import time

from collections.abc import Callable
from dataclasses import dataclass
from os import PathLike
from termcolor import colored
from typing import Any

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))


@dataclass
class Impl:
    name: str
    build: Callable[[], bool]
    run: Callable[[list[str]], bool]
    is_system: bool


IMPLS = [
    Impl(
        "C#",
        lambda: subprocess.run(
            [
                "dotnet",
                "build",
                os.path.join(SCRIPT_DIR, "csharp", "GZip", "GZip.csproj"),
                "-c",
                "Release",
            ],
            check=True,
        ).returncode
        == 0,
        lambda args: subprocess.run(
            [
                os.path.join(
                    SCRIPT_DIR, "csharp", "GZip", "bin", "Release", "net10.0", "GZip"
                )
            ]
            + args,
            check=False,
        ).returncode
        == 0,
        False,
    ),
    Impl(
        "system gzip",
        lambda: True,
        lambda args: subprocess.run(
            ["gzip"] + args,
            check=True,
        ).returncode
        == 0,
        True,
    ),
    Impl(
        "system pigz",
        lambda: True,
        lambda args: subprocess.run(
            ["pigz"] + args,
            check=False,
        ).returncode
        == 0,
        True,
    ),
]

REFERENCE_IMPL = Impl(
    "system gzip",
    lambda: True,
    lambda args: subprocess.run(
        ["gzip"] + args,
        check=True,
    ).returncode
    == 0,
    True,
)

TEST_CASES = ["hello.txt"]


def file_hash(path: str | PathLike[str]) -> str:
    result = subprocess.run(["sha256sum", path], check=True, capture_output=True)
    return result.stdout.decode("utf-8").strip()


def run_round_trip_test(
    test_file: str | PathLike[str], run_fn: Callable[..., Any]
) -> tuple[bool, str | None]:
    with tempfile.TemporaryDirectory() as tempdir:
        file = shutil.copy(test_file, tempdir)
        z_file = file + ".gz"

        in_hash = file_hash(file)

        if not run_fn([file]):
            return (False, "Failed to compress file")
        if not os.path.exists(z_file):
            return (False, "Compressed output file not found")

        if not run_fn([z_file, "--decompress"]):
            return (False, "Failed to decompress file")
        if not os.path.exists(file):
            return (False, "Decompressed output file not found")

        out_hash = file_hash(file)
        return (in_hash == out_hash, "File hash mismatch")


def run_compat_test(
    test_file: str | PathLike[str],
    run_fn: Callable[..., Any],
    reference_run_fn: Callable[..., Any],
) -> tuple[bool, str | None]:
    with tempfile.TemporaryDirectory() as tempdir:
        file = shutil.copy(test_file, tempdir)
        z_file = file + ".gz"

        reference_run_fn([file])
        if not run_fn([z_file, "--decompress"]):
            return (False, "Failed to decompress file from system gzip")

        run_fn([file])
        if not reference_run_fn([z_file, "--decompress"]):
            return (False, "Failed to decompress file with system gzip")

        return (True, "")


def main():
    for impl in IMPLS:
        _ = impl.build()

    for impl in IMPLS:
        for test_case in TEST_CASES:
            start = time.perf_counter_ns()
            passed, msg = run_round_trip_test(
                os.path.join(SCRIPT_DIR, "tests", test_case), impl.run
            )
            end = time.perf_counter_ns()
            elapsed = humanize.precisedelta(
                dt.timedelta(microseconds=(end - start) / 1000.0)
            )
            if passed:
                print(f"[{impl.name}] Round-trip test '{test_case}' in {elapsed}")
            else:
                print(
                    f"[{impl.name}] Round-trip test '{test_case}' {colored('FAILED', 'red')}"
                )
                print(f"\tReason: {msg}")
    for impl in IMPLS:
        if impl.is_system:
            continue
        for test_case in TEST_CASES:
            passed, msg = run_compat_test(
                os.path.join(SCRIPT_DIR, "tests", test_case),
                impl.run,
                REFERENCE_IMPL.run,
            )
            if passed:
                print(f"[{impl.name}] Compatibility test '{test_case}'")
            else:
                print(
                    f"[{impl.name}] Compatibility test '{test_case}' {colored('FAILED', 'red')}"
                )
                print(f"\tReason: {msg}")


if __name__ == "__main__":
    main()

build:
    pushd csharp; just build; popd

test: build
    pushd csharp; just test; popd
    python3 test.py


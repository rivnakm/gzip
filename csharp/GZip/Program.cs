using System.CommandLine;

namespace GZip;

internal static class Program {
    private struct RunOptions {
        public bool Decompress { get; set; }
        public Stream Input { get; set; }
        public Stream Output { get; set; }
        public DateTime? Modified { get; set; }
    }

    private static void Main(string[] args) {
        var fileArgument = new Argument<string?>("file") {
            DefaultValueFactory = _ => null
        };

        var decompressOption = new Option<bool>("--decompress", "-v");

        var rootCmd = new RootCommand();
        rootCmd.Arguments.Add(fileArgument);
        rootCmd.Options.Add(decompressOption);

        rootCmd.SetAction(parseResult => {
            var opts = new RunOptions {
                Decompress = parseResult.GetValue(decompressOption),
            };
            var filename = parseResult.GetValue(fileArgument);
            if (filename is null) {
                opts.Input = Console.OpenStandardInput();
                opts.Output = Console.OpenStandardOutput();
            }
            else {
                opts.Modified = File.GetLastWriteTimeUtc(filename);
                opts.Input = File.OpenRead(filename);

                if (Path.GetExtension(filename) == ".gz") {
                    opts.Decompress = true;
                    opts.Output = File.OpenWrite(Path.GetFileNameWithoutExtension(filename));
                }
                else {
                    opts.Output = File.OpenWrite(filename + ".gz");
                }
            }

            Run(opts);
        });

        rootCmd.Parse(args).Invoke();
    }

    private static void Run(RunOptions opts) {
        try {

            if (opts.Decompress) {
                Decompressor.Decompress(opts.Input, opts.Output);
            }
            else {
                Compressor.Compress(opts.Input, opts.Output, new Compressor.Metadata { Modified = opts.Modified });
            }
        }
        catch (Exception e) {
            Console.Error.WriteLine(e.Message);
            Console.Error.WriteLine(e.StackTrace);
            Environment.Exit(-1);
        }
    }
}

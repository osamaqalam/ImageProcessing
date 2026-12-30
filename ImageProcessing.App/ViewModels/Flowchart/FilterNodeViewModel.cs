using ImageProcessing.App.Models.Flowchart;
using ImageProcessing.App.Services.Imaging;
using ImageProcessing.App.Utilities;
using ImageProcessing.App.ViewModels.Flowchart.Abstractions;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace ImageProcessing.App.ViewModels.Flowchart
{
    public class FilterNodeViewModel : ImageOutputNodeViewModel
    {
        private const string DefaultKernelText =
            "1 1 1\n" +
            "1 1 1\n" +
            "1 1 1";

        private static int _counter = 0;

        private string? _kernelText = DefaultKernelText;
        public string? KernelText
        {
            get => _kernelText;
            set
            {
                if (SetProperty(ref _kernelText, value))
                {
                    UpdateKernelError();
                }
            }
        }

        private string? _kernelError;
        public string? KernelError
        {
            get => _kernelError;
            private set => SetProperty(ref _kernelError, value);
        }

        public FilterNodeViewModel(IImageService imageService, ObservableDictionary<string, ImageNodeData> outputImages)
            : base(imageService, outputImages)
        {
            // Set custom size for image nodes
            Width = 100;
            Height = 40;

            Id = ++_counter;
            Label = $"Filter{(Id > 1 ? $" {Id}" : "")}";

            UpdateKernelError();
        }

        public override bool CanExecute()
        {
            return SelectedInImgLabel != null && TryParseKernel(out _);
        }

        public override void Execute()
        {
            if (SelectedInImgLabel != null && OutputImages != null
                && OutputImages.TryGetValue(SelectedInImgLabel, out ImageNodeData imageNodeData)
                && imageNodeData.Image != null
                && TryParseKernel(out int[,] kernel))
            {
                OutputImage = _imageService.Filter(imageNodeData.Image, kernel);
            }
        }

        private void UpdateKernelError()
        {
            KernelError = TryParseKernel(out _, out string? error) ? null : error;
        }

        private bool TryParseKernel(out int[,] kernel)
        {
            return TryParseKernel(out kernel, out _);
        }

        private bool TryParseKernel(out int[,] kernel, out string? error)
        {
            kernel = new int[0, 0];

            if (string.IsNullOrWhiteSpace(KernelText))
            {
                error = "Kernel cannot be empty.";
                return false;
            }

            string[] lines = KernelText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var rows = new List<int[]>();
            int width = 0;

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (line.Length == 0) continue;

                string[] tokens = line.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length == 0) continue;

                if (width == 0)
                    width = tokens.Length;
                else if (tokens.Length != width)
                {
                    error = "All kernel rows must have the same number of values.";
                    return false;
                }

                int[] row = new int[tokens.Length];
                for (int i = 0; i < tokens.Length; i++)
                {
                    if (!int.TryParse(tokens[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out row[i]))
                    {
                        error = $"'{tokens[i]}' is not a valid integer.";
                        return false;
                    }
                }

                rows.Add(row);
            }

            if (rows.Count == 0)
            {
                error = "Kernel cannot be empty.";
                return false;
            }

            if (rows.Count % 2 == 0 || width % 2 == 0)
            {
                error = "Kernel must have an odd number of rows and columns.";
                return false;
            }

            long total = 0;
            foreach (int[] row in rows)
                foreach (int value in row)
                    total += value;

            if (total == 0)
            {
                error = "Kernel weights must not sum to zero.";
                return false;
            }

            kernel = new int[rows.Count, width];
            for (int i = 0; i < rows.Count; i++)
                for (int j = 0; j < width; j++)
                    kernel[i, j] = rows[i][j];

            error = null;
            return true;
        }
    }
}

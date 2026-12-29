namespace ImageProcessing.App.Services.Imaging;

internal static class KernelOperations
{
    /// <summary>
    /// Verify the passed kernel is populated and not jagged
    /// </summary>
    /// <param name="kernel">Input to validate</param>
    /// <exception cref="ArgumentException"></exception>
    public static void Validate(int[][] kernel) {
        ArgumentNullException.ThrowIfNull(kernel);
        if (kernel.Length == 0)
            throw new ArgumentException("Kernel must not be empty.", nameof(kernel));
        if (kernel[0] is null)
            throw new ArgumentException("Kernel rows must not be null.", nameof(kernel));

        int kernelWidth = kernel[0].Length;
        if (kernelWidth == 0)
            throw new ArgumentException("Kernel rows must not be empty.", nameof(kernel));

        for (int i = 0; i < kernel.Length; i++)
        {
            if (kernel[i] is null)
                throw new ArgumentException($"Kernel row {i} must not be null.", nameof(kernel));
            if (kernel[i].Length != kernelWidth)
                throw new ArgumentException("Kernel must not be jagged (all rows must have the same length).", nameof(kernel));
        }
    }

    /// <summary>
    /// Normalize the kernel by summing the values in the kernel and dividing each element by the sum.
    /// </summary>
    /// <param name="kernel">Input to be normalized</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static float[][] Normalize(int[][] kernel)
    {
        Validate(kernel);

        float[][] normalized = new float[kernel.Length][];
        for (int i = 0; i < kernel.Length; i++)
            normalized[i] = new float[kernel[0].Length];

        // Calculate the total of all values in the kernel
        float total = 0;
        foreach (int[] row in kernel)
            foreach (int val in row)
                total += val;

        if (total == 0) throw new ArgumentException("Kernel weights must not sum to zero.", nameof(kernel));

        // Normalize the kernel
        for (int i = 0; i < kernel.Length; i++)
            for (int j = 0; j < kernel[i].Length; j++)
                normalized[i][j] = (1 / total) * kernel[i][j];

        return normalized;
    }
}

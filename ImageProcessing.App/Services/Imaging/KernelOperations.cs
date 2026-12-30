namespace ImageProcessing.App.Services.Imaging;

internal static class KernelOperations
{
    /// <summary>
    /// Verify the passed kernel is populated
    /// </summary>
    /// <param name="kernel">Input to validate</param>
    /// <exception cref="ArgumentException"></exception>
    public static void Validate(int[,] kernel)
    {
        ArgumentNullException.ThrowIfNull(kernel);
        if (kernel.GetLength(0) == 0 || kernel.GetLength(1) == 0)
            throw new ArgumentException("Kernel must not be empty.", nameof(kernel));
    }

    /// <summary>
    /// Normalize the kernel by summing the values in the kernel and dividing each element by the sum.
    /// </summary>
    /// <param name="kernel">Input to be normalized</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static float[,] Normalize(int[,] kernel)
    {
        Validate(kernel);

        int rows = kernel.GetLength(0);
        int columns = kernel.GetLength(1);
        float[,] normalized = new float[rows, columns];

        // Calculate the total of all values in the kernel
        float total = 0;
        foreach (int value in kernel)
            total += value;

        if (total == 0)
            throw new ArgumentException("Kernel weights must not sum to zero.", nameof(kernel));

        // Normalize the kernel
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < columns; j++)
                normalized[i, j] = (1 / total) * kernel[i, j];

        return normalized;
    }
}

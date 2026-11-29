namespace SmartProductCatalog.Services;

public static class VectorMath
{
    public static double CosineSimilarity(IReadOnlyList<float> left, IReadOnlyList<float> right)
    {
        if (left.Count != right.Count || left.Count == 0) return 0;
        double dot = 0, leftLength = 0, rightLength = 0;
        for (var i = 0; i < left.Count; i++) { dot += left[i] * right[i]; leftLength += left[i] * left[i]; rightLength += right[i] * right[i]; }
        return leftLength == 0 || rightLength == 0 ? 0 : dot / (Math.Sqrt(leftLength) * Math.Sqrt(rightLength));
    }
}

/// <summary>
/// wireframe shapes built from a simple rule
///
/// a cube in n dimensions has 2^n vertices: every combination of +-1 in each coordinate 
/// number the vertices 0 .. 2^n - 1 and let bit k of the number  decide the sign of coordinate k. 
/// two vertices share an edge exactly when they differ in one coordinate, which means their numbers differ in one bit.
/// </summary>

static class Shapes
{
    public static readonly Vec3[] CubeVertices = BuildCubeVertices();
    public static readonly (int A, int B)[] CubeEdges = BuildEdges(3); // 12 edges
    public static readonly Vec4[] TesseractVertices = BuildTesseractVertices();
    public static readonly (int A, int B)[] TesseractEdges = BuildEdges(4);   // 32 edges

    private static Vec4[] BuildTesseractVertices()
    {
        var vertices = new Vec4[16];
        for (int i = 0; i < vertices.Length; i++)
            vertices[i] = new Vec4(Sign(i, 0), Sign(i, 1), Sign(i, 2), Sign(i, 3));
        return vertices;
    }

    private static Vec3[] BuildCubeVertices()
    {
        var vertices = new Vec3[8];
        for (int i = 0; i < vertices.Length; i++)
            vertices[i] = new Vec3(Sign(i, 0), Sign(i, 1), Sign(i, 2));
        return vertices;
    }

    // all edges of an n-dimensional cube, as pairs of vertex indices
    private static (int A, int B)[] BuildEdges(int dimensions)
    {
        var edges = new List<(int, int)>();
        int count = 1 << dimensions;
        for (int a = 0; a < count; a++)
        {
            for (int bit = 0; bit < dimensions; bit++)
            {
                int b = a ^ (1 << bit);         // flip one bit -> move along one axis
                if (a < b) edges.Add((a, b));   // only add each edge once
            }
        }
        return edges.ToArray();
    }

    // +1 if bit k of i is set, otherwise -1
    private static double Sign(int i, int k) => ((i >> k) & 1) == 1 ? 1 : -1;
}
using Godot;

// Manages gravel roads and farm pathways.
public partial class RoadSystem : Node3D
{
    // ==================================================
    // SECTION 1: TERRAIN REFERENCE
    // ==================================================

    // Reference to our existing Terrain object.
    [Export]
    private Terrain _terrain = null!;


    // ==================================================
    // SECTION 2: ROAD SETTINGS
    // ==================================================

    // Width of the road in meters.
    [Export]
    private float _roadWidth = 4.0f;

    // Distance between road sampling positions.
    [Export]
    private float _segmentLength = 1.0f;

    // Distance above the terrain surface.
    [Export]
    private float _surfaceOffset = 0.05f;
    
    // Total length of our initial straight driveway.
    [Export]
    private float _roadLength = 90.0f;
    
    // Number of subdivisions across the road width.
    [Export(PropertyHint.Range, "1,32,1")]
    private int _widthSubdivisions = 4;

    
    // ==================================================
    // SECTION 3: ROAD SYSTEM INITIALIZATION
    // ==================================================

    public override void _Ready()
    {
        // Make sure the Terrain reference was assigned.
        if (_terrain == null)
        {
            GD.PushError("RoadSystem: Terrain is not assigned.");
            return;
        }

        // Display our road settings.
        GD.Print("Road system initialized.");
        GD.Print($"Road width: {_roadWidth} m");
        GD.Print($"Segment length: {_segmentLength} m");
        GD.Print($"Surface offset: {_surfaceOffset} m");

        // Request elevation from our Terrain class.
        float terrainHeight = _terrain.GetTerrainHeight(70, 70);

        // Display the returned elevation.
        GD.Print($"Road terrain sample: {terrainHeight:F2} m");
        
        
    
    // Verify that all road dimensions are valid.
        if (_roadWidth <= 0 ||
            _roadLength <= 0 ||
            _segmentLength <= 0 ||
            _widthSubdivisions < 1 ||
            _widthSubdivisions > 32)
        {
            GD.PushError("Invalid road dimensions.");
            return;
        }


    // Generate our road vertices.
        Vector3[] vertices = GenerateRoadVertices();

    // Display the results for testing.
        GD.Print($"Road length: {_roadLength} m");
        GD.Print($"Road vertices: {vertices.Length}");

        
// Calculate the number of vertices in each row.
        int verticesPerRow = _widthSubdivisions + 1;

// Display the road subdivision settings.
        GD.Print($"Width subdivisions: {_widthSubdivisions}");
        GD.Print($"Vertices per row: {verticesPerRow}");

// Display the four outside corners of the road.
        GD.Print($"First left vertex: {vertices[0]}");

        GD.Print($"First right vertex: " +
                 $"{vertices[verticesPerRow - 1]}");

        GD.Print($"Last left vertex: " +
                 $"{vertices[vertices.Length - verticesPerRow]}");

        GD.Print($"Last right vertex: " +
                 $"{vertices[vertices.Length - 1]}");

        
    // Generate the road triangle indices.
        int[] indices = GenerateRoadIndices(vertices.Length);

    // Build the road mesh.
        ArrayMesh roadMesh = BuildRoadMesh(vertices, indices);

    // Create the visible driveway.
        CreateRoadVisual(roadMesh);

    // Display our mesh statistics.
        GD.Print($"Road triangles: {indices.Length / 3}");
        GD.Print($"Road indices: {indices.Length}");
        GD.Print("Road generation complete.");


    }
    

    // ==================================================
    // SECTION 4: GENERATE ROAD VERTICES
    // ==================================================

    // Generates a subdivided road mesh that samples
    // terrain elevation across its length and width.
    private Vector3[] GenerateRoadVertices()
    {
        // Calculate the number of lengthwise segments.
        int segmentCount = Mathf.CeilToInt(
            _roadLength / _segmentLength);

        // Calculate the number of vertices across
        // each row of the road.
        int verticesPerRow = _widthSubdivisions + 1;

        // Allocate space for every road vertex.
        Vector3[] vertices = new Vector3[
            (segmentCount + 1) * verticesPerRow];

        // Calculate half the road width.
        float halfWidth = _roadWidth / 2.0f;

        // Calculate spacing between width subdivisions.
        float widthSpacing =
            _roadWidth / _widthSubdivisions;

        // Track our current array position.
        int index = 0;

        // Outer loop: travel along the road length.
        for (int row = 0; row <= segmentCount; row++)
        {
            // Calculate the current Z coordinate.
            float z = Mathf.Min(
                row * _segmentLength, _roadLength);

            // Inner loop: travel across the road width.
            for (int column = 0;
                 column < verticesPerRow;
                 column++)
            {
                // Calculate the current X coordinate.
                float x =
                    -halfWidth + column * widthSpacing;

                // Request terrain elevation at this point.
                float height =
                    _terrain.GetTerrainHeight(x, z);

                // Create the road vertex.
                vertices[index] = new Vector3(
                    x,
                    height + _surfaceOffset,
                    z);

                // Move to the next array position.
                index++;
            }
        }

        // Return all generated road vertices.
        return vertices;
    }

    

    // ==================================================
    // SECTION 5: GENERATE ROAD INDICES
    // ==================================================

    // Connects the subdivided road vertices into triangles.
    private int[] GenerateRoadIndices(int vertexCount)
    {
        // Calculate the number of vertices in each row.
        int verticesPerRow = _widthSubdivisions + 1;

        // Calculate the number of lengthwise segments.
        int segmentCount =
            (vertexCount / verticesPerRow) - 1;

        // Allocate six indices for every rectangular cell.
        int[] indices = new int[
            segmentCount * _widthSubdivisions * 6];

        // Track our position in the index array.
        int index = 0;

        // Outer loop: travel along the road.
        for (int row = 0; row < segmentCount; row++)
        {
            // Inner loop: travel across the road.
            for (int column = 0;
                 column < _widthSubdivisions;
                 column++)
            {
                // Calculate the four corners of this cell.
                int topLeft =
                    row * verticesPerRow + column;

                int topRight = topLeft + 1;

                int bottomLeft =
                    topLeft + verticesPerRow;

                int bottomRight = bottomLeft + 1;

                // Create the first triangle.
                indices[index++] = topLeft;
                indices[index++] = topRight;
                indices[index++] = bottomLeft;

                // Create the second triangle.
                indices[index++] = topRight;
                indices[index++] = bottomRight;
                indices[index++] = bottomLeft;
            }
        }

        // Return the completed index array.
        return indices;
    }

    
// ==================================================
// SECTION 6: BUILD ROAD MESH
// ==================================================

// Converts our vertices and indices into a mesh.
    private ArrayMesh BuildRoadMesh(
        Vector3[] vertices,
        int[] indices)
    {
        // Create a tool for constructing mesh geometry.
        SurfaceTool surfaceTool = new SurfaceTool();

        // Tell Godot we are creating triangles.
        surfaceTool.Begin(Mesh.PrimitiveType.Triangles);

        // Add every road vertex to the mesh.
        foreach (Vector3 vertex in vertices)
        {
            surfaceTool.AddVertex(vertex);
        }

        // Connect the vertices using our indices.
        foreach (int vertexIndex in indices)
        {
            surfaceTool.AddIndex(vertexIndex);
        }

        // Calculate surface directions for lighting.
        surfaceTool.GenerateNormals();

        // Create the completed mesh.
        ArrayMesh roadMesh = surfaceTool.Commit();

        // Return the finished road mesh.
        return roadMesh;
    }
    
// ==================================================
// SECTION 7: CREATE VISIBLE ROAD
// ==================================================

// Creates a visible road using our generated mesh.
    private void CreateRoadVisual(ArrayMesh roadMesh)
    {
        // Create a new 3D mesh node.
        MeshInstance3D roadVisual = new MeshInstance3D();

        // Give the node a descriptive name.
        roadVisual.Name = "MainDriveway";

        // Assign our generated mesh.
        roadVisual.Mesh = roadMesh;

        // Create a temporary road material.
        StandardMaterial3D roadMaterial =
            new StandardMaterial3D();

        // Set a temporary gravel-like color.
        roadMaterial.AlbedoColor =
            new Color("#A89D8B");

        // Make the road surface nonmetallic.
        roadMaterial.Metallic = 0.0f;

        // Give the surface a rough appearance.
        roadMaterial.Roughness = 1.0f;

        // Apply the material to the road.
        roadVisual.MaterialOverride = roadMaterial;

        // Add the visible road to our scene.
        AddChild(roadVisual);

        GD.Print("Main driveway created successfully.");
    }


}
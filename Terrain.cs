using Godot;
// Provides tools for measuring code execution time.
using System.Diagnostics;

// The Terrain class is responsible for generating our farm landscape.
//
// public  - Makes the class accessible to other code.
// partial - Allows Godot to extend this class with generated code.
// Node3D  - Gives our terrain a position, rotation and scale in 3D space.

public partial class Terrain : Node3D
{
    // =========================================================
    // SECTION 1: TERRAIN SETTINGS
    // =========================================================
    //
    // [Export] makes a field adjustable in the Godot Inspector.
    // private restricts direct access to within this class.
    //
    // Changing these settings allows us to customize our terrain
    // without having to rewrite our terrain generation code.

    // Total width and length of our terrain in meters.
    [Export] private int _terrainSize = 200;

    // Number of terrain grid sections along each axis.
    // Higher resolution creates more detailed terrain,
    // but requires more processing power.
    [Export] private int _resolution = 200;

    // Controls the vertical scale of our hills.
    // Higher values create taller hills and deeper valleys.
    [Export] private float _heightMultiplier = 8.0f;

    // Controls how frequently the terrain elevation changes.
    // Lower values generally create wider, smoother hills.
    [Export] private float _noiseFrequency = 0.025f;

    // Controls the procedural noise pattern.
    // Using the same seed and settings produces the same terrain.
    [Export] private int _seed = 12345;


    // =========================================================
    // SECTION 2: BUILDING AREA SETTINGS
    // =========================================================

    // Distance from the center of the farm that remains flat.
    // A radius of 35 meters creates a 70-meter-wide farmyard.
    [Export] private float _flatAreaRadius = 35.0f;

    // Distance over which the flat farmyard gradually
    // transitions into the surrounding natural hills.
    [Export] private float _transitionWidth = 20.0f;

    // Elevation of our flat building area.
    // Zero places the farmyard at Y = 0.
    [Export] private float _flatAreaHeight = 0.0f;
    
    
    // =========================================================
    // TERRAIN RUNTIME DATA
    // =========================================================

    // Stores our configured noise generator so other
    // methods within the Terrain class can reuse it.
    private FastNoiseLite _terrainNoise = null!;



    // =========================================================
    // SECTION 3: TERRAIN INITIALIZATION
    // =========================================================
    //
    // _Ready() is a built-in Godot method.
    // Godot calls this method when the node becomes ready
    // in the scene tree.
    //
    // override allows us to provide our own implementation.
    // void means this method does not return a value.

    public override void _Ready()
    {
        // Validate settings before generating terrain.
        if (!ValidateTerrainSettings())
        {
            // Stop initialization if validation fails.
            return;
        }

        // Start measuring terrain generation time.
        Stopwatch terrainTimer = Stopwatch.StartNew();

        // Print our terrain settings to the Godot Output panel.
        // The $ symbol allows us to insert variables into strings.
        // This is called string interpolation.

        GD.Print("Terrain system initialized.");
        GD.Print($"Terrain size: {_terrainSize} meters");
        GD.Print($"Resolution: {_resolution}");
        GD.Print($"Height multiplier: {_heightMultiplier}");
        GD.Print($"Noise frequency: {_noiseFrequency}");
        GD.Print($"Terrain seed: {_seed}");
        GD.Print($"Flat area radius: {_flatAreaRadius}");
        GD.Print($"Transition width: {_transitionWidth}");
        GD.Print($"Flat area height: {_flatAreaHeight}");


        // =====================================================
        // SECTION 4: PREPARE THE VERTEX ARRAY
        // =====================================================
        //
        // Calculate the number of vertices along each side.
        int verticesPerSide = _resolution + 1;

        // Calculate the distance between vertices.
        float spacing = (float)_terrainSize / _resolution;

        // Calculate half the terrain size for centering.
        float halfSize = _terrainSize / 2.0f;


        // ==================================================
        // SECTION 5: CONFIGURE PROCEDURAL NOISE
        // ==================================================

        // Configure and store our reusable noise generator.
        _terrainNoise = ConfigureNoise();


        // =====================================================
        // SECTION 6: GENERATE TERRAIN VERTICES
        // =====================================================
        //
        // Generate and receive our completed vertex array.
        Vector3[] vertices = GenerateVertices(
            _terrainNoise,
            verticesPerSide,
            spacing,
            halfSize);

        // ==================================================
        // SECTION 7: GENERATE TERRAIN TRIANGLES
        // ==================================================

        // Generate and receive our completed index array.
        int[] indices = GenerateIndices(verticesPerSide);

        // ==================================================
        // SECTION 8: CALCULATE TRIANGLE COUNT
        // ==================================================

        // Each triangle contains three vertex indices.
        int totalTriangles = indices.Length / 3;

        // ==================================================
        // SECTION 9: BUILD THE TERRAIN MESH
        // ==================================================

        // Build a mesh using our generated arrays.
        ArrayMesh terrainMesh = BuildTerrainMesh(
            vertices,
            indices);

        // =====================================================
        // SECTION 10: CREATE THE VISIBLE TERRAIN
        // =====================================================

        // Create a MeshInstance3D node.
        // This node displays our generated mesh in the game.
        MeshInstance3D terrainVisual = new MeshInstance3D();

        // Give our generated node a descriptive name.
        terrainVisual.Name = "TerrainVisual";

        // Assign our generated mesh to the new node.
        terrainVisual.Mesh = terrainMesh;


        // ==================================================
        // SECTION 11: APPLY GRASS MATERIAL
        // ==================================================

        // Apply our saved grass material to the terrain.
        ApplyGrassMaterial(terrainVisual);


        // =====================================================
        // SECTION 12: ADD TERRAIN TO THE SCENE
        // =====================================================

        // Add our generated MeshInstance3D as a child
        // of the Terrain node.
        //
        // Without this instruction, our generated terrain
        // would not be part of the active scene tree.

        AddChild(terrainVisual);


        // ==================================================
        // SECTION 13: GENERATE TERRAIN COLLISION
        // ==================================================

        // Generate physics collision for our terrain.
        CreateTerrainCollision(terrainVisual);


        // =====================================================
        // SECTION 14: TERRAIN DEBUGGING INFORMATION
        // =====================================================
        //
        // Debug messages help us verify that our terrain
        // was generated correctly.
        //
        // They are useful for troubleshooting problems.

        GD.Print($"Vertices per side: {verticesPerSide}");

        GD.Print($"Total vertices: {vertices.Length}");

        GD.Print($"Vertex 0: {vertices[0]}");

        GD.Print($"Vertex 1: {vertices[1]}");

        GD.Print($"Vertex 2: {vertices[2]}");

        // Array indexes begin at zero.
        // Therefore, the last index is always Length - 1.
        GD.Print($"Last vertex: {vertices[vertices.Length - 1]}");

        GD.Print($"Total triangles: {totalTriangles}");

        GD.Print($"Total indices: {indices.Length}");

        GD.Print("Terrain generation complete.");
        
        
    // Test our reusable terrain height method.
        GD.Print($"Farm center height: {GetTerrainHeight(0, 0):F2} m");

        GD.Print($"Farmyard height: {GetTerrainHeight(20, 20):F2} m");

        GD.Print($"Hillside height: {GetTerrainHeight(70, 70):F2} m");


        // Stop measuring now that terrain generation is complete.
        terrainTimer.Stop();

        // Display the total elapsed time in milliseconds.
        GD.Print($"Terrain generation time: {terrainTimer.ElapsedMilliseconds} ms");
    }


    // =========================================================
    // SECTION 15: FLATTEN BUILDING AREA METHOD
    // =========================================================
    //
    // This is our own custom method.
    //
    // private - Only accessible within the Terrain class.
    // float   - The method returns a floating-point number.
    //
    // PARAMETERS:
    //
    // worldX - The vertex's horizontal X coordinate.
    // worldZ - The vertex's horizontal Z coordinate.
    // height - The original noise-generated elevation.
    //
    // PURPOSE:
    //
    // Create a level farmyard while preserving the natural
    // hills surrounding it.
    //
    // This method is called once for every terrain vertex.

    private float FlattenBuildingArea(
        float worldX,
        float worldZ,
        float height)
    {
        // Create a Vector2 containing the horizontal coordinates.
        // We do not include elevation because we only want
        // the horizontal distance from the farm center.

        Vector2 position = new Vector2(worldX, worldZ);


        // Calculate the straight-line distance from (0, 0).
        // Length() returns the magnitude of the vector.

        float distance = position.Length();


        // Calculate a smooth blending factor between 0 and 1.
        //
        // Distance of 35 meters or less:
        // blend = 0 (completely flat)
        //
        // Distance between 35 and 55 meters:
        // blend gradually increases from 0 to 1.
        //
        // Distance of 55 meters or greater:
        // blend = 1 (original natural terrain)
        //
        // These distances are based on our default settings.

        float blend = Mathf.SmoothStep(
            _flatAreaRadius,
            _flatAreaRadius + _transitionWidth,
            distance
        );


        // Lerp stands for linear interpolation.
        // It blends between two values using a blending factor.
        //
        // When blend is 0:
        // Return the flat area height.
        //
        // When blend is 1:
        // Return the original natural terrain height.
        //
        // When blend is between 0 and 1:
        // Return an elevation between the two heights.
        //
        // The return keyword sends the calculated value
        // back to the code that called this method.

        return Mathf.Lerp(
            _flatAreaHeight,
            height,
            blend
        );
    }
    // ==================================================
    // SECTION 16: VALIDATE TERRAIN SETTINGS
    // ==================================================

    // Checks whether our terrain settings are valid.
    // Returns true if terrain generation can proceed.
    // Returns false if an invalid setting is detected.
    private bool ValidateTerrainSettings()
    {
        // Terrain must have a positive physical size.
        if (_terrainSize <= 0)
        {
            GD.PushError("Terrain size must be greater than zero.");
            return false;
        }

        // Prevent invalid or excessively large resolutions.
        if (_resolution < 1 || _resolution > 400)
        {
            GD.PushError("Resolution must be between 1 and 400.");
            return false;
        }

        // Prevent negative terrain height multipliers.
        if (_heightMultiplier < 0)
        {
            GD.PushError("Height multiplier cannot be negative.");
            return false;
        }

        // Noise frequency must be positive.
        if (_noiseFrequency <= 0)
        {
            GD.PushError("Noise frequency must be greater than zero.");
            return false;
        }

        // Prevent a negative farmyard radius.
        if (_flatAreaRadius < 0)
        {
            GD.PushError("Flat area radius cannot be negative.");
            return false;
        }

        // Prevent invalid terrain blending.
        if (_transitionWidth <= 0)
        {
            GD.PushError("Transition width must be greater than zero.");
            return false;
        }

        // All validation checks passed.
        return true;
    }
    // ==================================================
    // SECTION 17: CONFIGURE PROCEDURAL NOISE
    // ==================================================

    // Creates and returns a configured noise generator.
    private FastNoiseLite ConfigureNoise()
    {
        // Create a new FastNoiseLite object.
        FastNoiseLite noise = new FastNoiseLite();

        // Set the seed for repeatable terrain generation.
        noise.Seed = _seed;

        // Control the size and frequency of our hills.
        noise.Frequency = _noiseFrequency;

        // Use smooth procedural noise.
        noise.NoiseType =
            FastNoiseLite.NoiseTypeEnum.SimplexSmooth;

        // Return the configured object.
        return noise;
    }

    // ==================================================
    // SECTION 18: GENERATE TERRAIN VERTICES
    // ==================================================

    // Generates and returns all terrain vertices.
    private Vector3[] GenerateVertices(
        FastNoiseLite noise,
        int verticesPerSide,
        float spacing,
        float halfSize)
    {
        // Calculate the total number of vertices needed.
        int totalVertices = verticesPerSide * verticesPerSide;

        // Create an array to store our terrain vertices.
        Vector3[] vertices = new Vector3[totalVertices];

        // Track our current position in the array.
        int index = 0;

        // Loop through each row of the terrain.
        for (int z = 0; z < verticesPerSide; z++)
        {
            // Loop through each column of the terrain.
            for (int x = 0; x < verticesPerSide; x++)
            {
                // Calculate the horizontal world coordinates.
                float worldX = x * spacing - halfSize;
                float worldZ = z * spacing - halfSize;

                // Calculate the height using procedural noise.
                float height = noise.GetNoise2D(
                    worldX, worldZ) * _heightMultiplier;

                // Flatten the central building area.
                height = FlattenBuildingArea(
                    worldX, worldZ, height);

                // Store the completed vertex in our array.
                vertices[index] = new Vector3(
                    worldX, height, worldZ);

                // Advance to the next array position.
                index++;
            }
        }

        // Return the completed array to the calling method.
        return vertices;
    }

    // ==================================================
    // SECTION 19: GENERATE TERRAIN INDICES
    // ==================================================

    // Connects terrain vertices into triangles and
    // returns the completed array of vertex indices.
    private int[] GenerateIndices(int verticesPerSide)
    {
        // Calculate the total number of triangles.
        int totalTriangles = _resolution * _resolution * 2;

        // Each triangle requires three vertex indices.
        int[] indices = new int[totalTriangles * 3];

        // Track our current position in the index array.
        int triangleIndex = 0;

        // Loop through each row of terrain squares.
        for (int z = 0; z < _resolution; z++)
        {
            // Loop through each column of terrain squares.
            for (int x = 0; x < _resolution; x++)
            {
                // Identify the four corners of the square.
                int topLeft = z * verticesPerSide + x;
                int topRight = topLeft + 1;
                int bottomLeft = topLeft + verticesPerSide;
                int bottomRight = bottomLeft + 1;

                // Create the first triangle.
                indices[triangleIndex++] = topLeft;
                indices[triangleIndex++] = topRight;
                indices[triangleIndex++] = bottomLeft;

                // Create the second triangle.
                indices[triangleIndex++] = topRight;
                indices[triangleIndex++] = bottomRight;
                indices[triangleIndex++] = bottomLeft;
            }
        }

        // Return the completed index array.
        return indices;
    }

    // ==================================================
    // SECTION 20: BUILD TERRAIN MESH
    // ==================================================

    // Combines terrain vertices and indices into
    // a completed three-dimensional mesh.
    private ArrayMesh BuildTerrainMesh(
        Vector3[] vertices,
        int[] indices)
    {
        // Create a Godot SurfaceTool object.
        SurfaceTool surfaceTool = new SurfaceTool();

        // Tell Godot we are building a triangle mesh.
        surfaceTool.Begin(Mesh.PrimitiveType.Triangles);

        // Add every vertex to the surface.
        foreach (Vector3 vertex in vertices)
        {
            surfaceTool.AddVertex(vertex);
        }

        // Add every index to connect the vertices.
        foreach (int vertexIndex in indices)
        {
            surfaceTool.AddIndex(vertexIndex);
        }

        // Generate normals for correct lighting.
        surfaceTool.GenerateNormals();

        // Convert the surface into an ArrayMesh.
        ArrayMesh terrainMesh = surfaceTool.Commit();

        // Return the completed terrain mesh.
        return terrainMesh;
    }

    // ==================================================
    // SECTION 21: APPLY GRASS MATERIAL
    // ==================================================

    // Loads and applies our saved grass material
    // to the supplied terrain mesh instance.
    private void ApplyGrassMaterial(
        MeshInstance3D terrainVisual)
    {
        // Load our saved grass material from disk.
        StandardMaterial3D grassMaterial =
            GD.Load<StandardMaterial3D>(
                "res://Assets/Materials/Grass.tres");

        // Check whether the material loaded successfully.
        if (grassMaterial != null)
        {
            // Apply the material to our terrain object.
            terrainVisual.MaterialOverride = grassMaterial;

            // Report successful material application.
            GD.Print("Grass material applied successfully.");
        }
        else
        {
            // Report an error if the material cannot be loaded.
            GD.PushError("Unable to load grass material.");
        }
    }

    // ==================================================
    // SECTION 22: CREATE TERRAIN COLLISION
    // ==================================================

    // Generates a physics collision surface that
    // matches the visible terrain mesh.
    private void CreateTerrainCollision(
        MeshInstance3D terrainVisual)
    {
        // Generate collision geometry from the terrain mesh.
        terrainVisual.CreateTrimeshCollision();

        // Report that collision generation has completed.
        GD.Print("Terrain collision generated.");
    }
    
// ==================================================
// SECTION 23: GET TERRAIN HEIGHT
// ==================================================

// Calculates the procedural terrain elevation
// at the supplied horizontal coordinates.
//
// Other classes can call this public method
// to determine the expected terrain height.
    public float GetTerrainHeight(
        float worldX,
        float worldZ)
    {
        // Calculate the original procedural elevation.
        float height = _terrainNoise.GetNoise2D(
            worldX, worldZ) * _heightMultiplier;

        // Apply our existing farmyard flattening logic.
        height = FlattenBuildingArea(
            worldX, worldZ, height);

        // Return the calculated elevation.
        return height;
    }

}
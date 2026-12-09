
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
    [Export]
    private int _terrainSize = 200;

    // Number of terrain grid sections along each axis.
    // Higher resolution creates more detailed terrain,
    // but requires more processing power.
    [Export]
    private int _resolution = 200;

    // Controls the vertical scale of our hills.
    // Higher values create taller hills and deeper valleys.
    [Export]
    private float _heightMultiplier = 8.0f;

    // Controls how frequently the terrain elevation changes.
    // Lower values generally create wider, smoother hills.
    [Export]
    private float _noiseFrequency = 0.025f;

    // Controls the procedural noise pattern.
    // Using the same seed and settings produces the same terrain.
    [Export]
    private int _seed = 12345;


    // =========================================================
    // SECTION 2: BUILDING AREA SETTINGS
    // =========================================================

    // Distance from the center of the farm that remains flat.
    // A radius of 35 meters creates a 70-meter-wide farmyard.
    [Export]
    private float _flatAreaRadius = 35.0f;

    // Distance over which the flat farmyard gradually
    // transitions into the surrounding natural hills.
    [Export]
    private float _transitionWidth = 20.0f;

    // Elevation of our flat building area.
    // Zero places the farmyard at Y = 0.
    [Export]
    private float _flatAreaHeight = 0.0f;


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
        // A vertex is a point in 3D space.
        // Our terrain is constructed from thousands of vertices.
        //
        // Vector3 stores three coordinates:
        // X = horizontal position
        // Y = vertical position (height)
        // Z = horizontal position (depth)

        // A grid with 200 sections needs 201 vertices per side.
        int verticesPerSide = _resolution + 1;

        // Calculate the total number of vertices.
        // 201 multiplied by 201 equals 40,401 vertices.
        int totalVertices = verticesPerSide * verticesPerSide;

        // Create an array capable of storing all our vertices.
        // An array is a fixed-size collection of values.
        Vector3[] vertices = new Vector3[totalVertices];

        // Calculate the distance between neighboring vertices.
        //
        // (float) converts the integer into a floating-point
        // number so division can preserve decimal values.
        float spacing = (float)_terrainSize / _resolution;

        // Calculate half the terrain size.
        // This allows us to center the terrain around (0, 0).
        float halfSize = _terrainSize / 2.0f;


        // =====================================================
        // SECTION 5: CONFIGURE PROCEDURAL NOISE
        // =====================================================
        //
        // Procedural noise generates smoothly varying values.
        // We use those values to create natural-looking hills
        // instead of completely random elevations.

        // Create a new FastNoiseLite object.
        FastNoiseLite noise = new FastNoiseLite();

        // Set the seed controlling the terrain pattern.
        noise.Seed = _seed;

        // Set how frequently the elevation changes.
        noise.Frequency = _noiseFrequency;

        // Select a smooth noise algorithm for rolling hills.
        noise.NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth;


        // =====================================================
        // SECTION 6: GENERATE TERRAIN VERTICES
        // =====================================================
        //
        // We use nested for loops to generate a 2D grid.
        //
        // The outer loop moves along the Z axis.
        // The inner loop moves along the X axis.
        //
        // Each combination of X and Z creates one vertex.

        // Tracks our current position in the vertex array.
        int index = 0;

        // Outer loop: generate each row of vertices.
        for (int z = 0; z <= _resolution; z++)
        {
            // Inner loop: generate each vertex in the row.
            for (int x = 0; x <= _resolution; x++)
            {
                // Convert grid coordinates into world coordinates.
                // Subtracting halfSize centers our terrain.
                float worldX = x * spacing - halfSize;
                float worldZ = z * spacing - halfSize;

                // Generate the natural terrain elevation.
                // Multiplying by heightMultiplier scales the hills.
                float height = noise.GetNoise2D(worldX, worldZ)
                               * _heightMultiplier;

                // Pass the coordinates and original height
                // into our custom FlattenBuildingArea method.
                //
                // The method returns a modified height.
                // We assign that returned value back to height.
                height = FlattenBuildingArea(
                    worldX,
                    worldZ,
                    height
                );

                // Create a Vector3 containing the final coordinates.
                // Store the vertex at the current array index.
                vertices[index] = new Vector3(
                    worldX,
                    height,
                    worldZ
                );

                // Move to the next position in the array.
                // index++ is equivalent to index = index + 1.
                index++;
            }
        }


        // =====================================================
        // SECTION 7: PREPARE TERRAIN TRIANGLES
        // =====================================================
        //
        // Vertices alone do not create a visible surface.
        // We must connect them together to create triangles.
        //
        // Each square in our terrain grid uses two triangles.
        // Each triangle requires three vertex indices.

        // Calculate the total number of triangles.
        // 200 x 200 x 2 equals 80,000 triangles.
        int totalTriangles = _resolution * _resolution * 2;

        // Create an array to store triangle vertex indices.
        // 80,000 triangles require 240,000 indices.
        int[] indices = new int[totalTriangles * 3];

        // Tracks the next available position in the index array.
        int triangleIndex = 0;


        // =====================================================
        // SECTION 8: CONNECT VERTICES INTO TRIANGLES
        // =====================================================
        //
        // Unlike our vertex loops, these loops use less than
        // instead of less than or equal to.
        //
        // This prevents us from accessing vertices outside
        // the boundaries of our terrain grid.

        for (int z = 0; z < _resolution; z++)
        {
            for (int x = 0; x < _resolution; x++)
            {
                // Calculate the four corner indices
                // of the current terrain square.

                int topLeft = z * verticesPerSide + x;

                int topRight = topLeft + 1;

                int bottomLeft = topLeft + verticesPerSide;

                int bottomRight = bottomLeft + 1;


                // FIRST TRIANGLE
                //
                // Connect the top-left, top-right
                // and bottom-left vertices.

                indices[triangleIndex++] = topLeft;
                indices[triangleIndex++] = topRight;
                indices[triangleIndex++] = bottomLeft;


                // SECOND TRIANGLE
                //
                // Connect the top-right, bottom-right
                // and bottom-left vertices.
                //
                // The order of these indices determines
                // which direction the triangle faces.

                indices[triangleIndex++] = topRight;
                indices[triangleIndex++] = bottomRight;
                indices[triangleIndex++] = bottomLeft;
            }
        }


        // =====================================================
        // SECTION 9: BUILD THE TERRAIN MESH
        // =====================================================
        //
        // A mesh is a collection of vertices and triangles
        // that forms a visible 3D object.
        //
        // SurfaceTool is a Godot class that helps us
        // construct meshes programmatically.

        // Create a new SurfaceTool object.
        SurfaceTool surfaceTool = new SurfaceTool();

        // Tell SurfaceTool that we are constructing triangles.
        surfaceTool.Begin(Mesh.PrimitiveType.Triangles);


        // A foreach loop visits every element in a collection.
        // Add every generated vertex to our SurfaceTool.

        foreach (Vector3 vertex in vertices)
        {
            surfaceTool.AddVertex(vertex);
        }


        // Add every triangle index to our SurfaceTool.
        // These indices determine how vertices are connected.

        foreach (int vertexIndex in indices)
        {
            surfaceTool.AddIndex(vertexIndex);
        }


        // Generate surface normals.
        // Normals describe the direction a surface faces.
        // Godot uses them to calculate lighting and shading.

        surfaceTool.GenerateNormals();

        // Commit converts our generated data into an actual mesh.
        ArrayMesh terrainMesh = surfaceTool.Commit();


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


        // =====================================================
        // SECTION 11: LOAD AND APPLY THE GRASS MATERIAL
        // =====================================================
        //
        // Resources are reusable Godot assets.
        // Our Grass.tres resource contains our grass textures
        // and material settings.
        //
        // GD.Load<T>() loads a resource of the specified type.
        // The angle brackets specify the expected resource type.

        StandardMaterial3D grassMaterial =
            GD.Load<StandardMaterial3D>(
                "res://Assets/Materials/Grass.tres"
            );


        // Check whether the material loaded successfully.
        // null represents the absence of an object reference.
        // != means "not equal to".

        if (grassMaterial != null)
        {
            // Apply the grass material to the entire terrain.
            terrainVisual.MaterialOverride = grassMaterial;

            // Report success in the Output panel.
            GD.Print("Grass material applied successfully.");
        }
        else
        {
            // Report an error if the resource could not be loaded.
            GD.PushError("Unable to load grass material.");
        }


        // =====================================================
        // SECTION 12: ADD TERRAIN TO THE SCENE
        // =====================================================

        // Add our generated MeshInstance3D as a child
        // of the Terrain node.
        //
        // Without this instruction, our generated terrain
        // would not be part of the active scene tree.

        AddChild(terrainVisual);


        // =====================================================
        // SECTION 13: GENERATE TERRAIN COLLISION
        // =====================================================
        //
        // A visible mesh does not automatically have collision.
        // Without collision, our player would fall through it.
        //
        // CreateTrimeshCollision generates a static physics body
        // and collision shape based on the terrain triangles.

        terrainVisual.CreateTrimeshCollision();

        GD.Print("Terrain collision generated.");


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

        GD.Print($"Generated vertices: {index}");

        GD.Print($"Vertex 0: {vertices[0]}");

        GD.Print($"Vertex 1: {vertices[1]}");

        GD.Print($"Vertex 2: {vertices[2]}");

        // Array indexes begin at zero.
        // Therefore, the last index is always Length - 1.
        GD.Print($"Last vertex: {vertices[vertices.Length - 1]}");

        GD.Print($"Total triangles: {totalTriangles}");

        GD.Print($"Total indices: {indices.Length}");

        GD.Print($"Generated indices: {triangleIndex}");

        GD.Print("Terrain generation complete.");
        
        // Stop measuring now that terrain generation is complete.
        terrainTimer.Stop();

// Display the total elapsed time in milliseconds.
        GD.Print(
            $"Terrain generation time: " +
            $"{terrainTimer.ElapsedMilliseconds} ms"
        );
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
}

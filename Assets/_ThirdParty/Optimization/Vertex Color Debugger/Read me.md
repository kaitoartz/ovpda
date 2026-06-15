# Vertex Color Debugger

This tool adds custom draw modes to the SceneView in Unity to help visualize vertex colors on your meshes. The following draw modes are added under the "Vertex Colors" category in the SceneView's dropdown menu:

1. **Vertex RGB**: Displays the combined RGB vertex colors.
2. **Vertex R**: Displays only the red channel of the vertex colors.
3. **Vertex G**: Displays only the green channel of the vertex colors.
4. **Vertex B**: Displays only the blue channel of the vertex colors.

## How to Use

![Options](Read_me.png){: style="display: block; width: 100%;"}

1. Open the SceneView in Unity.
2. Click on the draw mode dropdown menu (usually set to "Shaded" by default).
3. Search for the "Vertex Colors" category.
4. Select one of the custom draw modes to visualize the vertex colors on your meshes.

## Notes

- The shaders are loaded by name, so make sure the shader assets are named correctly.
- This tool is intended for use in the Unity Editor and will not affect builds.

#version 330 core
in vec3 vColor;
out vec4 FragColor;
uniform float uBrightness;
uniform float uAlpha;
void main()
{
    FragColor = vec4(vColor * uBrightness, uAlpha);
}

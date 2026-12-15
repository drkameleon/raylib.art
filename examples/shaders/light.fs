#version 330

// a light: bright in the middle, fading all around it

uniform vec3 lamp;          // where it is (x, y) - & how far it reaches
uniform vec4 tint;          // its color

out vec4 finalColor;

void main()
{
    float away = distance(gl_FragCoord.xy, lamp.xy) / lamp.z;
    float light = pow(max(0.0, 1.0 - away), 1.6);

    finalColor = vec4(tint.rgb * light, 1.0);
}

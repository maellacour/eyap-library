# RandomPoints

Utils class to get a random point inside a shape.

The sphere and spherical shell samplers come in two versions:

- `GetInSphere` / `GetInSphericalShell` map random values to spherical coordinates.
- `GetInSphereByDiscarding` / `GetInSphericalShellByDiscarding` draw points in the bounding cube and discard the ones
  outside the shape. A point is accepted with a probability of about 52% for a sphere, and less for a thin shell.
  They throw an exception if no point is accepted after 100 tries.

# EyapLibrary

A library for developing Unity application in C#.

## Adding the Package

The package is published on [OpenUPM](https://openupm.com/packages/com.maellacour.eyap-library/), which also provides
its Unity Atoms dependency:

```sh
openupm add com.maellacour.eyap-library
```

Or add the `https://package.openupm.com` scoped registry with the `com.maellacour` and `com.unity-atoms` scopes in
**Project Settings > Package Manager**, then install the package by name.

It can also be added via git url with `https://github.com/maellacour/eyap-library.git?path=Unity_EyapLibrary/Packages/com.maellacour.eyap-library`.
The Unity Atoms scoped registry is still needed for the dependencies.

Requires Unity 6.0 or later.

## License

All the files in this package are released under the MPL-2.0 License, see [LICENSE](./LICENSE.md).

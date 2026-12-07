# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [3.0.0] - 2026-12-07

### Changed

- **BREAKING** Move `VersionDisplayer` from Utils to TMPHelpers: it is now `EyapLibrary.TMPHelpers.VersionDisplayer`, in the `EyapLibrary.TMPHelpers` assembly, and the Utils assembly no longer references TextMeshPro. The script keeps its GUID, so components already in scenes and prefabs keep working; code using the type must change its namespace, and its assembly definition must reference `EyapLibrary.TMPHelpers`.
- **BREAKING** Extensions: the shared `EnumerableExtensions.rng` field is private. Use the overloads taking a `System.Random` to control the random results.

### Removed

- **BREAKING** Data: remove `BinarySaver`, deprecated in 2.5.0. Use `JsonSaver` or `EncryptedJsonSaver`.
- **BREAKING** Utils: remove `MathUtils.Clamp`, deprecated in 2.5.0. Use `System.Math.Clamp`.
- **BREAKING** RandomPoints: remove `UniformRandomPoint3D.GetInMeshByDiscarding`, deprecated in 2.5.0. It was never implemented.

## [2.5.0] - 2026-12-07

### Added

- Declare the minimum Unity version (`"unity": "6000.0"`) in `package.json`. The package already needed Unity 6 through `com.unity.ugui` 2.0.0.
- CI: the tag release workflow signs the package with `upm pack` and attaches the signed tarball to the GitHub release, so Unity 6.3+ no longer reports the package as unsigned once OpenUPM publishes that tarball.
- Data: `EncryptedJsonSaver` has a constructor taking a password, from which the key is derived instead of the device identifier. `SystemInfo.deviceUniqueIdentifier` can change when the application is reinstalled on iOS or Android, and the save file can then no longer be read.
- Extensions: `RandomWeighted` and `RandomWeightedOrDefault` overloads taking a `System.Random`, like `Shuffle`, `Random` and `RandomOrDefault`.
- UI: `Fader` has a fade color field, black by default.
- Docs: every public type and member has an XML doc comment.
- Tests: add tests for `EnumerableExtensions`, `GameObjectExtensions`, `MathUtils.Modulo`, `UniformRandomPoint3D`, `TMPTextDisplayer`, and the new `EyapLibrary.Data.Tests` and `EyapLibrary.UI.Tests` assemblies for `JsonSaver`, `EncryptedJsonSaver` and `StringParserToInt`.

### Changed

- Require `com.unity-atoms.unity-atoms-base-atoms` 4.6.2. Unity Atoms 4.6.1 and older do not compile on Unity 6.6 (`Object.GetInstanceID()` is obsolete as an error).
- TMPHelpers: `TMPTextDisplayerBase` now accepts any `TMP_Text`, so the text displayers also work with 3D `TextMeshPro` components. Existing references to `TextMeshProUGUI` are kept.
- Utils: `VersionDisplayer` accepts any `TMP_Text`, and its `_versionText` field is now private.
- Utils: `EnumUtils.GetValues<T>()` and `GetValuesCount<T>()` are constrained to `Enum`, so a non-enum type is a compile error instead of an exception.
- Data: `EncryptedJsonSaver` uses `Aes`, `RandomNumberGenerator` and an explicit SHA-1 key derivation instead of `Rijndael` and `RNGCryptoServiceProvider`, which modern .NET marks obsolete. The file format is unchanged: files saved by previous versions still load.
- RandomPoints: `PoissonDisk3D` and `PoissonDisk3DGradient` now draw every random value from the given `System.Random`, so the same seed gives the same points. The points generated for a given seed differ from previous versions.
- Data: `JsonSaver` and `EncryptedJsonSaver` write to a temporary file (`<save file>.tmp`) which replaces the save file once the write is complete, so a crash or an error during a save keeps the previous save. A subclass overriding `GetWriteStream` must write to `_tempFilePath` to get the same guarantee.
- UI: `StringParserToInt.ParseFromString` ignores a text that is not an integer, such as the empty text of an input field, instead of throwing.
- UI: `Fader` uses unscaled time, so it keeps fading while `Time.timeScale` is 0.
- TMPHelpers: the displayers check their text component with Unity's null check instead of `?.`, which does not see a destroyed component.
- CI: the body of a GitHub release is the changelog section of the released version instead of the whole changelog. The manual release workflow uses `action-gh-release` v2.

### Deprecated

- Utils: `MathUtils.Clamp`. Use `System.Math.Clamp`, which also throws when min is greater than max.
- Data: `BinarySaver`. `BinaryFormatter` can run arbitrary code when it loads a tampered file, and modern .NET removed it. Use `JsonSaver` or `EncryptedJsonSaver`.
- RandomPoints: `UniformRandomPoint3D.GetInMeshByDiscarding`, which was never implemented and always throws.

### Removed

- **BREAKING** Remove `TransformExtensions.SetLayerRecursively`. It duplicated `GameObjectExtensions.SetLayerRecursively` in the same namespace, so `gameObject.SetLayerRecursively(layer)` did not compile (ambiguous call). Calls written as `TransformExtensions.SetLayerRecursively(gameObject, layer)` must use `GameObjectExtensions` instead.
- Remove the `SceneManagementDemo` sample. It belongs to the `com.maellacour.eyap-library.scenemanagement` package since 2.0.0 and no longer compiled here.
- Remove `StopEffect.cs`, which was entirely commented out.

### Fixed

- RandomPoints: `GetInSphereByDiscarding` and `GetInSphericalShellByDiscarding` returned points of a cube half the size of the sphere and never discarded any point. They now return uniform points inside the sphere / shell.
- RandomPoints: fix the argument exception messages of the annulus and spherical shell methods (the internal radius must be *smaller* than the external radius) and their parameter names.
- Utils: `MathUtils.Modulo` returned wrong results for large values (for example `Modulo(123456789, 10)` returned -1) because it divided in single precision.
- Extensions: `RandomWeighted` and `RandomWeightedOrDefault` threw on duplicate elements, and the dictionary overloads counted the weights of keys absent from the enumerable.
- TMPHelpers: `TMPTextDisplayer` and `TMPInputFieldDisplayer` display an empty text for a null object instead of throwing, like the Smart displayers.
- AtomsHelpers: `GradientConstant` now has its Atoms icon (the attribute was inside the doc comment). Remove the unused TextMeshPro reference of the assembly.
- Editor: `SceneScreenshot` captures the Game View at its real size instead of the size of the focused editor window, and captures the Scene View in pixels instead of points on scaled displays.
- Data: `EncryptedJsonSaver` kept the save file open when it could not decrypt it, so the file could not be written again.
- UI: starting a `Fader` fade while another one is running stops the running one, instead of both changing the image each frame.
- Extensions: `WithStarting` and `WithEnding` compare ordinally. They depended on the current culture, for which "ß" ends with "ss".
- Utils: `PersistentSingleton` no longer marks a duplicate instance as `DontDestroyOnLoad` before it is destroyed.
- CommonManagers: remove the unused reference to the Utils assembly.

## [2.4.0] - 2026-11-24

### Added

- Add the `EyapLibrary.LocalizationHelpers` module: `IntAtomSmartVariable`, `FloatAtomSmartVariable`, `StringAtomSmartVariable` and `BoolAtomSmartVariable` let a localized Smart String use a Unity Atoms variable and refresh itself when the variable changes. See `Runtime/LocalizationHelpers/README.md` for the reason they exist and how to use them.
- Tests: add tests for `TMPTextSmartDisplayer`.

### Changed

- Add `com.unity.ugui` 2.0.0 as a dependency: `EyapLibrary.TMPHelpers` (TextMeshPro lives in uGUI since Unity 6) and `EyapLibrary.UI` need it.

### Fixed

- TMPHelpers: `TMPTextSmartDisplayer` and `TMPInputFieldSmartDisplayer` now apply format specifiers such as `{0:F2}` or `{0:D3}`. The value was converted to a string before being formatted, so the specifier was ignored. Passing a null object no longer throws.
- Tests: test assemblies are now proper test assemblies (`UNITY_INCLUDE_TESTS` define constraint, not auto-referenced, referencing the test runner and NUnit). They no longer show up and fail in every project that installs the package; to run them in another project, add `com.maellacour.eyap-library` to `testables` in its `Packages/manifest.json`.
- Tests: replace the always-failing `CircleHelperTests.GetEvenlySpaced_ReturnFalse` with a test checking that `GetEvenlySpaced` throws `ArgumentException` for fewer than 2 points.
- Tests: fix flaky `FileUtilityTests.GetLatestFileMatchingPattern_ReturnsLatestFile` by setting the file timestamps explicitly. The fixture now writes to a unique temporary folder instead of the project's `Assets/TestData`.
- UI: add the missing `EyapLibrary.UI` assembly definition. `Fader` and `StringParserToInt` were never compiled, so they could not be used.
- UI: fix `StringParserToInt` compile errors (missing `UnityEngine.Events` using, `UnityEvent` has `Invoke`, not `Raise`).
- UI: `Fader.FadeInOut()` and `Fader.FadeOutIn()` now start the second fade when the first one ends, instead of running both fades at the same time.

## [2.3.0] - 2026-05-08


### Added

- Add `SceneScreenshot` editor tool (`Tools/EyapLibrary/Screenshots/`) to capture Scene View and Game View as timestamped PNGs saved to `<ProjectRoot>/Screenshots/`. Default shortcut Ctrl+Alt+S, rebindable via **Edit > Shortcuts... > Screenshots/Take Both**.

### Changed

- Move `Editor/` folder to package root (was `Runtime/Editor/`) to follow standard Unity package layout conventions.
- Group all editor menu items under `Tools/EyapLibrary/` to avoid polluting the shared `Tools/` menu root.

## [2.2.1] - 2026-05-07

### Removed

- **BREAKING** Remove `AtomColliderReferencer` class — `ColliderVariable` no longer exists in Unity Atoms 4.4.8. Any reference to this class must be deleted from consumer projects.

## [2.2.0] - 2026-02-23

### Fixed

- Package name was ambigus between eyaplibrary and eyap-library. Changed it to eyap-library to be consistent with the git url and avoid confusion.

## [2.1.1] - 2024-09-25

### Fixed

- Remove TMP component requirements in Refactor TMPHelpers.

## [2.1.0] - 2024-09-12

### Added

- Add TMPHelpers namespace structure and update related classes (see following features).
- TMPInputFieldDisplayer and TMPInputFieldDisplayerBase classes for displaying input fields in Unity.
- TMPTextDisplayer and SmartDisplayer classes for displaying text easily in Unity.
- AtomVariableOnEnableInvoke classes for different variable types.

### Changed

- Remove IntDisplayer class and add generic StringParserToInt class for UI in Unity.
- AtomsHelpers: Folder reorganisation.

## [2.0.0-pre] - 2023-11-14

### BREAKING CHANGE

- SceneManagement moved into own package.

## [1.5.1] - 2023-10-19

### Fixed

- SceneManagement: Fix ColdStartup that loaded twice the main scene.

## [1.5.0] - 2023-10-02

### Added

- SceneManagement: Add ReloadScene method on the SceneSwitcher script.

## [1.4.2] - 2023-10-02

### Fixed

- SceneManagement: Unload scene first BEFORE loading new scenes. For that, temporarily use empty scene as active.

## [1.4.1] - 2023-09-29

### Changed

- SceneManagement: Allow replay of same scene.

## [1.4.0] - 2023-09-28

### Added

- SceneManagement: Very simple behaviour to change scene.

### Changed

- CommonManagers: Pause menu is now triggered using a bool event.

## [1.3.2] - 2023-09-27

### Fixed

- Extensions: Fix the DestroyChildren for GO / Transform extension.

## [1.3.1] - 2023-09-27

### Added

- AtomsHelper: Add IntDisplayerInputField.
- SceneManagement: ColdStartup script, to start scene from the editor.
- Samples - SceneManagement: Add a new combinations for the scenes & show ColdStartup.

## [1.2.0] - 2023-09-18

Add the SceneManagement tools, so that you can load multiple scenes efficiently, based on a scriptable object requirements.

### Added

- SceneManagement: Scene loader callable from anywhere (static class).
- SceneManagement: SceneSwitcher as a persistent Singleton.
- SceneManagement: Initialization Loader, that loads scene defined in a SO.

## [1.1.0] - 2023-09-13

### Added

- Editor: Method to export all localization files as csv. Infortunately, that add the Localization package as dependency.
- Tests: Add tests for GameObjectExtensions.
- Tests: Tests for RandomPoints.UniformRandomPoint2D.

## [1.0.0] - 2023-01-05

First release of the package.
Contains common methods, helpers and classes to create application with Unity.
Some mentions :

- Helpers for the Atom package.
- Extensions for string, enumerable, monobehaviour
- Random point picker points inside a shape (2D or 3D)
- Maths utils

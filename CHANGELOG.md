# Changelog

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/),
versions follow [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

Each Revit version has its own package: `0.8.1` is released as `2019.8.1` … `2027.8.1`.

## [0.8.1] / 2026-12-15
### Updated
- Packages for Revit 2019 and 2020 target `net47` instead of `net48`, so they also install in `net47` projects.

## [0.8.0] / 2026-11-25
### Breaking changes
- `Element.Mirror(plane)` and `ElementId.Mirror(doc, plane)` return the ids of the mirrored copies, not the original element.
  To mirror the element itself, pass `mirrorCopies: false`.
- `GetUnitType`, `ToUnit` and `FromUnit` throw `ArgumentException` for an unknown unit instead of using millimeters.
- `OpenAndActivate*` methods return `null` instead of throwing when the document cannot be opened.
- Rebuild add-ins that use `OpenLocalDocument`, `OpenAndActivateLocalDocument` or `SetSaveAsOptions`: they have new optional parameters.
### Features
- Packages for Revit 2026 (`net8.0-windows`) and 2027 (`net10.0-windows`), released after the others.
- `OpenLocalDocument` and `OpenAndActivateLocalDocument` can keep an existing local file: `ExistingLocalFile.AppendTimestamp` renames it.
- `OpenAndActivate*` overloads with `out string error`.
- `SetSaveAsOptions(saveAsCentral: false)` for documents without worksharing.
### Fixed
- `GetView3D` finds views such as `{3D}` and `{3D - user}` instead of creating new ones, and works with documents open in the background.
- `SetValue` reads `"2,5"` as 2.5, not 25, and returns `false` for text that is not a number and for a fractional value of an integer parameter.
- `GetSharedParameterGUIDs`, `GetSharedParameterGUIDsDict` and `FindExternalDefinition` return `null`, and `GetSharedParameterGUIDByName`
  returns `Guid.Empty`, when there is no shared parameter file.
- `ToSolid` always returns the largest solid.
- `ToLine` returns `null` for elements without a straight location line instead of throwing.
- `BoundingBoxXYZ.Overlaps` no longer reports nearby rotated boxes as overlapping.
- `ToParameter(parameterId)` is faster for built-in and shared parameters.
- Local files can be created for user names such as `DOMAIN\user`.

## [0.7.0] / 2026-11-13
### Breaking changes
- `ElementExtensions.LocationType` is now `LocationType` in `BIMPlugins.ExtStorage.Extensions`.
- `OpenDocument`, `OpenDetachedDocument` and `OpenLocalDocument` no longer show a message box. Use the overloads with `out string error`.
- The `filePath` parameter of the `Open*` methods is removed: `path.OpenDetachedDocument(filePath)` becomes `path.OpenDetachedDocument()`.
- `new NaturalComparer()` ignores case and uses the current culture. For the old order use `NaturalComparer.Ordinal`.
- `ToElementIds<T>` requires `T : Element`.
- `WarningSkipper` deletes warnings even when the transaction also has errors.
### Features
- `NaturalComparer` takes a `StringComparison`, compares numbers of any length and has ready instances such as `OrdinalIgnoreCase`.
- Filters by a `double` value take a tolerance, `1e-6` by default.
- `ExMethods.CreateDirectShape(document, ...)` creates the shape in the given document.
- `SetWarningResolver` is an extension method of `Transaction`.
### Fixed
- Filters by a `double` value found almost nothing.
- `PickElement` and `PickElements` no longer fail on elements without a category or of another type.
- `GetBuiltInCategory` returns `INVALID` for elements without a category, `ToSolid` returns `null` for elements without geometry.
- `GetView3D` skips view templates and no longer fails on names with characters not allowed in Revit.
- `GetSharedParameterGUIDByName` and `GetSharedParameterGUIDsDict` no longer fail on short lines of the shared parameter file.
- `InsertParameter` uses the given document, not the active one.
- `OpeningsCreationSkipper` and `WarningSkipper` check the severity of each failure, not of the whole transaction.
- `BoundingBoxXYZ.Contains(other)` and `Overlaps` take the rotation of the boxes into account.
- `DialogBoxHide` and `WarningDialogHide` work in Revit 2025.
- `OpenLocalDocument` uses the Documents folder if Revit.ini has no folder for local files.
- `SetValue` accepts `null` for string parameters.
### Changed
- Transaction names are in English.

## [0.6.1] / 2026-11-05
No changes in the library.

## [0.6.0] / 2026-11-03 - 2026-11-05
First release on nuget.org.
### Features
- XML documentation for the whole public API and a symbol package.
### Fixed
- `PurgeUnused` works with any Revit UI language.
### Removed
- `SelectionMethods.GetIfcElements`, `IFCParameterFilter` and `IgnoredCategoryFilter`.

[0.8.1]: https://github.com/Samveyil/BIMPlugins.ExtStorage/compare/v0.8.0...v0.8.1
[0.8.0]: https://github.com/Samveyil/BIMPlugins.ExtStorage/compare/v0.7.0...v0.8.0
[0.7.0]: https://github.com/Samveyil/BIMPlugins.ExtStorage/compare/v0.6.1...v0.7.0
[0.6.1]: https://github.com/Samveyil/BIMPlugins.ExtStorage/compare/v0.6.0...v0.6.1
[0.6.0]: https://github.com/Samveyil/BIMPlugins.ExtStorage/tree/v0.6.0

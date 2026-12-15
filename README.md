# BIMPlugins.ExtStorage

[![Revit 2019+](https://img.shields.io/badge/Revit-2019%2B-blue.svg)](https://github.com/Samveyil/BIMPlugins.ExtStorage)
[![Visual Studio 2026](https://img.shields.io/badge/Visual%20Studio-2026-blue)](https://github.com/Samveyil/BIMPlugins.ExtStorage)
[![Nuke](https://img.shields.io/badge/Nuke-Build-blue)](https://nuke.build/)
[![License MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/Samveyil/BIMPlugins.ExtStorage/blob/master/LICENSE)
[![NuGet](https://img.shields.io/nuget/v/BIMPlugins.ExtStorage.svg)](https://www.nuget.org/packages/BIMPlugins.ExtStorage)

Extension methods and helpers for the Autodesk Revit API: elements, parameters, units, selection, geometry,
transforms, documents and failure handling.

## Installation

Each Revit version has its own package version:

| Revit       | Target framework  | Package version     |
|-------------|-------------------|---------------------|
| 2019 – 2024 | `net48`           | `2019.*` … `2024.*` |
| 2025 – 2026 | `net8.0-windows`  | `2025.*`, `2026.*`  |
| 2027        | `net10.0-windows` | `2027.*`            |

```xml
<PackageReference Include="BIMPlugins.ExtStorage" Version="$(RevitVersion).*" />
```

`RevitVersion` is a property of your project, for example `2025`. The package does not include `RevitAPI.dll`
and `RevitAPIUI.dll`, reference them separately.

```C#
using BIMPlugins.ExtStorage;                             // RevitAPI
using BIMPlugins.ExtStorage.Extensions;
using BIMPlugins.ExtStorage.Extensions.UtilsExtensions;  // units, transforms, draw order, solids
using BIMPlugins.ExtStorage.Methods;                     // ParameterMethods, FileMethods
using BIMPlugins.ExtStorage.FailuresProcessing;          // WarningSkipper
using BIMPlugins.ExtStorage.Interfaces;                  // FamilyLoadOptions
using BIMPlugins.ExtStorage.Comparers;                   // NaturalComparer
```

## RevitAPI

The running Revit session from any class:

```C#
var uiapp = RevitAPI.UIApplication;
var app   = RevitAPI.Application;
var uidoc = RevitAPI.UIDocument;
var doc   = RevitAPI.Document;
var view  = RevitAPI.ActiveView;
```

`UIDocument`, `Document` and `ActiveView` need an open document.

To call the Revit API from a modeless window, create an external event:

```C#
var updateEvent = RevitAPI.CreateExtEvent(this, vm => vm.UpdateWalls());
updateEvent.Raise();
```

Exceptions thrown in the action are shown in a `TaskDialog`.

## Collecting elements

```C#
var walls     = doc.ToElements<Wall>();
var floors    = doc.ToElements<Floor>(BuiltInCategory.OST_Floors);
var doors     = doc.ToElements(BuiltInCategory.OST_Doors);
var wallTypes = doc.ToElements(BuiltInCategory.OST_Walls, toTypes: true);
var onView    = doc.ToElements<FamilyInstance>(view.Id, BuiltInCategory.OST_Furniture);

var wallIds   = doc.ToElementIds<Wall>();
var model     = doc.ToModelElements();      // elements of all model categories
```

There are overloads with an `ElementFilter` and a view id.

## Parameter filters

```C#
var markId = new ElementId(BuiltInParameter.ALL_MODEL_MARK);

var walls = doc.ToElements<Wall>(markId.CreateBeginsWithFilter("W-"));
var empty = doc.ToElements<Wall>(markId.CreateHasNoValueFilter());
```

| Filter | Opposite |
|--------|----------|
| `CreateEqualsFilter` | `CreateNotEqualsFilter` |
| `CreateContainsFilter` | `CreateNotContainsFilter` |
| `CreateBeginsWithFilter` | `CreateNotBeginsWithFilter` |
| `CreateEndsWithFilter` | `CreateNotEndsWithFilter` |
| `CreateHasValueFilter` | `CreateHasNoValueFilter` |
| `CreateGreaterOrEqualFilter` | |

## Elements and ids

```C#
var wall     = id.ToElement<Wall>();            // in the active document, or pass doc
var wallType = wall.ToElementType<WallType>();
var bic      = wall.GetBuiltInCategory();
var param    = wall.ToParameter("Comments");
var start    = wall.ToPoint(LocationType.StartPoint);
var line     = wall.ToLine();
var solid    = wall.ToSolid();
var value    = id.GetValue();                   // int before Revit 2024, long since 2024
```

## Parameters

```C#
object value = param.GetValue();                 // double, int, string or ElementId
bool isSet   = param.SetValue(1500.0.FromMillimeters());
```

`SetValue` returns `false` if the value does not fit the parameter.

Bind a shared parameter from the current shared parameter file:

```C#
var guid = ParameterMethods.GetSharedParameterGUIDByName("BP_Section");
doc.ParameterBindings.InsertParameter(doc, "BP_Section", guid, categories, isInstance: true);
```

`InsertParameter` starts its own transactions, call it outside a transaction.

## Units

```C#
double internalLength = 1500.0.FromMillimeters();
double millimeters    = wall.Width.ToMillimeters();
double radians        = 45.0.FromDegrees();
double area           = room.Area.ToUnit("m2");
```

`FromUnit` and `ToUnit` accept `mm`, `cm`, `m`, `m2`, `m3`, `general`, `degrees`, `degreesMinutes`, `W`, `V`
and throw `ArgumentException` for anything else.

## Selection

```C#
var wall   = uidoc.PickElement<Wall>("Select a wall");
var doors  = uidoc.PickElements(BuiltInCategory.OST_Doors, "Select doors");
var point  = uidoc.PickPoint("Pick a point");
var picked = uidoc.ToSelectedElements();
```

`Pick*` methods return `null` if the user presses Esc.

## Transforms and draw order

Call these inside a transaction:

```C#
wall.Move(new XYZ(10, 0, 0));
wall.Rotate(axis, Math.PI / 2);
wall.Mirror(plane);                              // creates a copy
wall.Mirror(plane, mirrorCopies: false);         // mirrors the wall itself
var copies = ids.CopyElements(sourceDoc, targetDoc);

detailLine.BringToFront(view);
```

## Geometry

```C#
var flat      = point.SetZ(0);
bool inside   = bbox.Contains(point);
bool overlaps = bbox.Overlaps(otherBox);
var parts     = solid.SplitVolumes();
```

## Documents

```C#
var path = ModelPathUtils.ConvertUserVisiblePathToModelPath(filePath);

var detached = path.OpenDetachedDocument(out var error);
if (detached == null)
    TaskDialog.Show("Open", error);

var local = path.OpenLocalDocument(existingFile: ExistingLocalFile.AppendTimestamp);
```

- `Open*` methods return `null` if the file cannot be opened. `error` is ready to show to the user.
- All worksets are closed by default, pass `closeAllWorksets: false` to open them.
- `OpenLocalDocument` deletes an existing local file by default, with its unsynchronized changes. `AppendTimestamp` renames it instead.

Call these outside a transaction:

```C#
var view3D = doc.GetView3D("Navisworks");        // finds or creates the view and activates it
doc.PurgeUnused();                               // including materials
doc.SynchronizeWithCentral("Daily sync");        // relinquishes all worksets and elements
```

## Failure handling

```C#
using var t = new Transaction(doc, "Create walls");
t.Start();
t.SetWarningResolver(new WarningSkipper());
// ...
t.Commit();
```

| Class | What it does |
|-------|--------------|
| `WarningSkipper` | Deletes the warnings of the transaction |
| `OpeningsCreationSkipper` | Deletes the elements that cause errors, so the rest is committed |
| `FamilyLoadOptions` | Reloads a family that is already in the document |
| `DuplicateTypeNamesHandler` | Keeps the types of the target document when copying elements |

```C#
doc.LoadFamily(familyPath, new FamilyLoadOptions(overwriteParameters: true), out var family);
```

## Other helpers

```C#
var sorted  = names.OrderBy(n => n, NaturalComparer.OrdinalIgnoreCase);   // "Level 2" before "Level 10"
var rounded = value.Round(5);
var file    = directory.AppendPath("model.rvt");
var rel     = rootFolder.GetRelativePath(filePath);
```

## Differences between Revit versions

Some types follow the Revit API:

| Method | Before | Since |
|--------|--------|-------|
| `ElementId.GetValue()` | `int` | `long` (2024) |
| `GetUnitType()`, `FromUnit`, `ToUnit` | `DisplayUnitType` | `ForgeTypeId` (2021) |
| `GetParameterType()` | `ParameterType` | `ForgeTypeId` (2022) |
| `GetParameterGroup()`, `InsertParameter(..., group)` | `BuiltInParameterGroup` | `ForgeTypeId` (2022) |

## License

This project is [licensed](https://github.com/Samveyil/BIMPlugins.ExtStorage/blob/master/LICENSE) under the [MIT License](https://en.wikipedia.org/wiki/MIT_License).

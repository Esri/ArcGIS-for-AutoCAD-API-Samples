# ArcGIS for AutoCAD API Samples

![NewCoverPhoto](Resources/Images/Cover.png)

Welcome to our collection of samples that demonstrate the capabilities of the ArcGIS for AutoCAD API. This project's goal is to inspire you to develop your own ArcGIS for AutoCAD customizations, enhancing your projects and workflows.

Below you will find a series of samples that demonstrate how to use the ArcGIS for AutoCAD API methods to automate common workflows using real world examples. Each sample includes the following:

* A description of the sample

* Code file for the sample command

* A sample drawing file to demonstrate the command

* Links to the relevant API method documentation

* Explanation on how the API methods are used within the sample

  
## Samples
- [Alignment to M-Aware Line (Civil 3D)](https://github.com/Esri/ArcGIS-for-AutoCAD-API-Samples/tree/main/Samples/AlignmentToMPolyline/NET) (.NET Only) - Generates a Polyline2d feature with M-Values from an Autodesk Civil 3D horizontal alignment.
- [Calculate New Field](Samples/CalculateNewField/) - Calculates the values of a new attribute field by applying a mathematical expression onto the values of other fields.
- [Change Block Symbol from Field](Samples/ChangeBlockSymbolFromField/) - Applies different block symbols to points or block references based on an attribute field.
- [Copy Attributes](Samples/CopyAttributes/)  - Copies the ArcGIS for AutoCAD attributes from one entity and applies them to another.
- [Copy Object Data to Fields](Samples/CopyObjectDataToFields/AutoLisp) - Copies the Object Data from a feature entity to the existing attribute fields of the feature layer.
- [Detect Buildings Using Deep Learning](Samples/DetectBuildingsUsingDeepLearning/) - Uses ArcGIS Pro and a deep learning model to detect objects from an imagery layer in a drawing.
- [Export Attributes to CSV](Samples/ExportAttributesToCSV/)  - Exports a feature layer's attributes to a CSV file.
- [Label from Multiple Fields](Samples/LabelFromMultipleFields/)  - Concatenates multiple ArcGIS attribute values into one MText entity.
- [Rotate Blocks to Field Values](Samples/RotateBlocksFromField/) - Rotates block inserts based on rotation values stored as attributes.
- [Rotate Labels to Field Values](Samples/RotateLabelsFromField/) - Rotates labels based on rotation values stored as attributes.
- [Update COGO Points from Field (Civil 3D)](Samples/UpdateCOGOPointsFromField/) - Updates Autodesk Civil 3D COGO point descriptions with values from ArcGIS attributes.

## AutoLISP Instructions
1. [Download ArcGIS for AutoCAD](https://www.esri.com/en-us/arcgis/products/arcgis-for-autocad/overview).
2. Download the LSP and other files for the selected sample.
3. Load the LSP file. (Type ```APPLOAD``` in the AutoCAD command line.)

## .NET Instructions
1. [Download ArcGIS for AutoCAD](https://www.esri.com/en-us/arcgis/products/arcgis-for-autocad/overview).
2. Clone this repository locally.
3. Open Visual Studio 2022 or higher (Visual Studio 2026 if you are using .NET 10).
4. Open the [project file](AFASamples.csproj) in Visual Studio.
5. If building on a machine that does not have Civil 3D 2025 installed, update the project file ItemGroup where that version is referenced. (If Civil 3D is not installed, omit the ItemGroup and remove the Alignment to M-Aware Line sample to avoid build errors.) The project file will also have to be updated if you are using .NET 10.
6. Build the solution. (Some samples require code modification.)
7. In AutoCAD 2025 or higher, load the .NET dll created by Visual Studio. (Type ```NETLOAD``` in the AutoCAD command line.)

## Requirements

* [Supported Autodesk AutoCAD or Autodesk Civil 3D Version](https://doc.arcgis.com/en/arcgis-for-autocad/latest/get-started/system-requirements.htm)
* [A supported version of ArcGIS for AutoCAD](https://support.esri.com/en-us/products/arcgis-for-autocad/life-cycle) - [Download Here](https://www.esri.com/en-us/arcgis/products/arcgis-for-autocad/overview#download)

## Resources

* [ArcGIS for AutoCAD API Documentation](https://doc.arcgis.com/en/arcgis-for-autocad/latest/commands-api/automation.htm)
* [ArcGIS for AutoCAD Resources](https://www.esri.com/en-us/arcgis/products/arcgis-for-autocad/resources)
* [Autodesk Developer API Resources](https://aps.autodesk.com/developer/overview/autocad)

## Issues

Find a bug or want to request a new feature?  Please let us know by submitting an issue.

## Contributing

Esri welcomes contributions to our open source projects on GitHub. Please see our guidelines for contributing.

We do not currently accept new PRs for full features (e.g. a new sample or a significant change to the samples) but we encourage you to submit issues for:

Bugs you find while using the samples.
Enhancement requests for new code samples or new functionality in the sample viewer

## Licensing
Copyright 2024 Esri

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

   http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.

A copy of the license is available in the repository's [license.txt](license.txt) file.

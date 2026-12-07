# Detect Buildings in Imagery Using Deep Learning

This sample routine uses ArcGIS Pro and a deep learning model to detect objects from an imagery layer in a drawing. The outputs are added to the drawing. While this example uses a deep learning model that detects building footprints, you can adapt it to use other deep learning models. 

![Cover_](../../../Resources/Images/detectBuildings-1.png)


## Description
This example detects buildings in St. Louis, Missouri. The accompanying sample drawing includes an imagery layer of Washington University and the surrounding area, and the drawing has an ArcGIS for AutoCAD [coordinate system](https://doc.arcgis.com/en/arcgis-for-autocad/latest/manage/esri-coordinate-systems.htm) and [project area](https://doc.arcgis.com/en/arcgis-for-autocad/latest/manage/how-project-area-affects-feature-layers.htm). 

## Requirements
You must have the following before starting this routine:
- ArcGIS Pro
- [ArcGIS Pro Deep Learning Frameworks](https://github.com/Esri/deep-learning-frameworks) for your version of ArcGIS Pro
- [Living Atlas Building Footprint Extraction - USA](https://www.arcgis.com/home/item.html?id=a6857359a1cd44839781a4f113cd5934) deep learning model or a model of your choice
- An existing geodatabase
- Account signed in to ArcGIS Pro or [Python authorized outside of the ArcGIS Pro application](https://doc.esri.com/en/arcgis-pro/latest/arcpy/get-started/installing-python-for-arcgis-pro.html#F6F)

## Build the sample
To build the sample, complete the following steps:
1. Refer to the [.NET instructions](https://github.com/Esri/ArcGIS-for-AutoCAD-API-Samples#net-instructions) to build the solution. 

2. Update the local paths in the C# code file (lines 51, 52) and the Python code file (lines 36, 40).

3. Build the dll.
  
## Use the sample 
To use the sample, complete the following steps:
1. Open the [DetectBuildings_Sample.dwg](DetectBuildings_Sample.dwg) file and load the dll you built in Visual Studio.

2. To better understand the sample drawing, observe the imagery, coordinate system, and project area.

3. To detect buildings in the project area in the drawing, run the ```AFA_Samples_DetectObjectsUsingDeepLearning``` command.

    The drawing is automatically saved and closed. The buildings are saved in the designated geodatabase, and they can be viewed in ArcGIS Pro. The buildings are exported into the sample drawing and the drawing is reopened.

![Pic_](../../../Resources/Images/detectBuildings-2.png)


## How it works

1. The .NET script collects information from the drawing using ArcGIS for AutoCAD APIs and passes the information to the Python script.

2. The Python script launches the geoprocessing tools within ArcGIS Pro.

## Relevant ArcGIS for AutoCAD API

- [```CoordinateSystem.Get```](https://doc.arcgis.com/en/arcgis-for-autocad/latest/commands-api/coordinatesystemget-net.htm) — This method returns the Esri coordinate system definition currently defined in the drawing as a string.

- [```MapLayer.Names```](https://doc.arcgis.com/en/arcgis-for-autocad/latest/commands-api/maplayernames-net.htm) — This method returns an indexed dictionary of map and imagery layer names included in the current drawing.
 
- [```MapLayer.Get```](https://doc.arcgis.com/en/arcgis-for-autocad/latest/commands-api/maplayerget-net.htm) — This method returns the map or imagery layer properties for the specified map or imagery layer referenced by its map index number.

- [```ProjectArea.GetExtent```](https://doc.arcgis.com/en/arcgis-for-autocad/latest/commands-api/projectarea-getextent-net-.htm) — This method returns the lower left and upper right coordinates that define the extent of the project area.

## Relevant ArcGIS Pro API
- [```DetectObjectsUsingDeepLearning```](https://doc.esri.com/en/arcgis-pro/latest/tool-reference/image-analyst/detect-objects-using-deep-learning.html?tabs=python) — This function runs a trained deep learning model on an input raster to produce a feature class containing the objects it finds.

- [```ExportCAD```](https://doc.esri.com/en/arcgis-pro/latest/tool-reference/conversion/export-to-cad.html?tabs=python) — This function exports features to new or existing CAD files based on one or more input feature layers or feature classes.

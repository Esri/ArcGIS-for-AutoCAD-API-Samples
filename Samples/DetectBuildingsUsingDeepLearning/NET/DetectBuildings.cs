using System.Diagnostics;
using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using AFASamples;

using AFA = Esri.ArcGISForAutoCAD;

[assembly: CommandClass(typeof(DetectObjectsUsingDeepLearning))]

namespace AFASamples
{
  class DetectObjectsUsingDeepLearning
  {
    /// <summary>
    /// This sample routine collects information from the drawing and calls an ArcPy script.
    /// The ArcPy script is called and the active drawing is saved and closed.
    /// </summary>
    [CommandMethod("AFA_Samples_DetectObjectsUsingDeepLearning")]
    public static void DetectObjectsUsingDeepLearningCommand()
    {
      Document doc = Application.DocumentManager.MdiActiveDocument;
      Editor ed = doc.Editor;

      using (doc.LockDocument())
      {
        try
        {
          // Get spatial reference from drawing
          var coordSys = AFA.CoordinateSystem.Get(doc);
          if (string.IsNullOrEmpty(coordSys))
            return;

          // Get imagery layer from drawing
          var inputRasterURL = GetImageryLayerURLFromDrawing(doc, ed);
          if (string.IsNullOrEmpty(inputRasterURL))
            return;

          // Get project area extent from drawing
          var extent = GetProjectAreaExtentFromDrawing(doc);
          if (string.IsNullOrEmpty(extent))
            return;

          // Get drawing path
          string drawingPath = doc.Database.Filename;

          // Gather arguments for Python script
          var pythonExePath = @"C:\Program Files\ArcGIS\Pro\bin\Python\envs\arcgispro-py3\python.exe"; // ArcPy executable path
          var pythonScriptPath = @"C:\Users\USER\Downloads\DetectBuildings.py"; // ArcPy script path
          if (!File.Exists(pythonExePath) || !File.Exists(pythonScriptPath))
          {
            doc.Editor.WriteMessage("ArcPy executable or script not found. Please check the paths.");
            return; 
          }
          var arguments = $"\"{pythonScriptPath}\" \"{coordSys}\" \"{extent}\" \"{inputRasterURL}\" \"{drawingPath}\"";       
          
          // Save and close drawing
          doc.SendStringToExecute("_.QSAVE _.CLOSE ", true, false, false);
          
          // Call ArcPy script to run ArcGIS Pro geoprocessing tools
          ProcessStartInfo psi = new ProcessStartInfo
          {
            FileName = pythonExePath,
            Arguments = arguments,
            UseShellExecute = true,
            RedirectStandardOutput = false,
            RedirectStandardError = false
          };

          var process = Process.Start(psi);
        
        }
        catch (System.Exception ex)
        {
          ed.WriteMessage(ex.Message);
        }
      }

      /// <summary>
      /// This function gets the imagery layer URL from the designated imagery layer in the drawing.
      /// </summary>
      /// <param name="doc">The active document.</param>
      /// <param name="ed">The document editor.</param>
      /// <returns>The imagery URL.</returns>
      static string GetImageryLayerURLFromDrawing(Document doc, Editor ed)
      {
        var imageryLayers = AFA.MapLayer.Names(doc);
        if (imageryLayers == null || imageryLayers.Count == 0)
          return "";

        // Gather imagery layer index
        var mapLayerIndex = -1; 
        if (imageryLayers.Count == 1)
        {
          foreach (var kvp in imageryLayers)
          {
            mapLayerIndex = kvp.Key;
          }
        }

        // If drawing has multiple imagery layers, prompts user to choose
        else
        {
          foreach (var kvp in imageryLayers)
          {
            ed.WriteMessage($"{kvp.Key}: {kvp.Value}\n");
          }

          PromptIntegerResult indexInput = ed.GetInteger(new PromptIntegerOptions("\nEnter the index number of the imagery layer to use: "));
          if (indexInput.Status == PromptStatus.OK && imageryLayers.ContainsKey(indexInput.Value))
            mapLayerIndex = indexInput.Value;
        }

        // Get imagery layer properties
        var imageryProperties = AFA.MapLayer.Get(doc, mapLayerIndex);
        if (imageryProperties.ContainsKey("ServiceUri"))
          return imageryProperties["ServiceUri"].ToString();
        return string.Empty;
      }

      /// <summary>
      /// This function gets the project area extent from the drawing and formats it for use in ArcPy.
      /// </summary>
      /// <param name="doc">The active document.</param>
      /// <returns>The project area extent.</returns>
      static string GetProjectAreaExtentFromDrawing(Document doc)
      {
        var extentCoordinates = AFA.ProjectArea.GetExtent(doc);
        if (extentCoordinates == null)
          return "";
        
        var xmin = extentCoordinates.Value.MinPoint.X;
        var ymin = extentCoordinates.Value.MinPoint.Y;
        var xmax = extentCoordinates.Value.MaxPoint.X;
        var ymax = extentCoordinates.Value.MaxPoint.Y;

        return $"{xmin} {ymin} {xmax} {ymax}";
      }
    }
  }
}

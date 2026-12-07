"""
This script runs the Detect Objects Using Deep learning geoprocessing tool
using a deep learning model and inputs from the drawing.
The output detected objects are exported to the drawing using the
Export to CAD geoprocessing tool. The drawing is reopened.
"""
import arcpy
import os
import sys

if __name__ == "__main__":

    try:
        print("Process started.\n")

        # Arguments from AFA
        # Coordinate system from drawing
        wkt = sys.argv[1] 
        print("Spatial reference: " + wkt)
        
        # Project area extent from drawing
        extent = sys.argv[2] 
        print("Extent: " + extent)
        in_extent = extent + " " + wkt        
        
        # Imagery from drawing
        in_raster = sys.argv[3] 
        print("Input raster: " + in_raster)
        
         # Drawing path
        dwg_path = sys.argv[4]
        print("Drawing path: " + dwg_path)
        
        # Output feature class name and location
        # Need an existing geodatabase
        out_detected_objects = r"C:\GISData\ArcGIS\Projects\DeepLearning\DeepLearning.gdb\StLouis_BuildingFootprints" 
        
        # Deep learning model 
        # To use other deep learning models, replace the model and model-specific arguments
        in_model_definition = r"C:\GISData\usa_building_footprints.dlpk"
        
        # Model-specific arguments
        # These arguments are optimized for the sample data
        arguments = "padding 100;batch_size 4;threshold 0.34;return_bboxes False;test_time_augmentation False;merge_policy mean;tile_size 512" 

        # Run Detect Objects Using Deep Learning geoprocessing tool
        print("\nRunning Detect Objects Using Deep Learning.")
        with arcpy.EnvManager(outputCoordinateSystem=wkt, 
                            extent=in_extent, 
                            cellSize=0.5, # Optimized for the sample data
                            processorType="GPU", 
                            scratchWorkspace=r""):
            
            # These arguments are optimized for the sample data
            arcpy.ia.DetectObjectsUsingDeepLearning(
                in_raster=in_raster,
                out_detected_objects=out_detected_objects,
                in_model_definition=in_model_definition,
                arguments=arguments,
                run_nms="NMS",
                confidence_score_field="Confidence",
                class_value_field="Class",
                max_overlap_ratio=0,
                processing_mode="PROCESS_AS_MOSAICKED_IMAGE",
                use_pixelspace="NO_PIXELSPACE",
                in_objects_of_interest=""
            )
                
        # Run the Export to CAD geoprocessing tool to export the detected objects to the drawing
        print("\nRunning Export to CAD.")
        with arcpy.EnvManager(outputCoordinateSystem=wkt):
            arcpy.conversion.ExportCAD(
                in_features=out_detected_objects,
                Output_Type="DWG_R2018",
                Output_File=dwg_path,
                Ignore_FileNames="Ignore_Filenames_in_Tables",
                Append_To_Existing="Append_To_Existing_Files",
                Seed_File=None
            )
        # Note: An alternative is to publish the detected objects as a hosted feature service and add it to a drawing

        print("\nProcess completed. Reopening drawing.")

        # Reopen AutoCAD drawing
        os.startfile(dwg_path)

        input("Press Enter to exit.")

    except Exception as e:
        print(e)
        input("Press Enter to exit.")

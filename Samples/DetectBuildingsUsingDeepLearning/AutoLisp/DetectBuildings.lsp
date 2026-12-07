;@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
; This sample routine collects information from the drawing and calls an ArcPy script.
; The ArcPy script is called and the active drawing is saved and closed.
;@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@

(defun c:AFA_Samples_DetectObjectsUsingDeepLearning (/ coordSys extent url drawingPath arcpyExePath arcpyScriptPath cmdString)
 
  (progn 
    ; Get spatial reference from drawing
    (setq coordSys (car (esri_coordsys_get)))
    (if coordSys
      (progn
        
        ; Get project area extent from drawing
        (setq extent (Get-Project-Area-Extent))
               
        ; Get imagery layer from drawing
        (setq url (Get-Imagery-Layer-URL))
        (if url
          (progn
            
            ; Get drawing path
            (setq drawingPath (strcat (getvar "dwgprefix") (getvar "dwgname")))
            
            ; Gather arguments and build command string for ArcPy script
            (setq arcpyExePath "C:\\Program Files\\ArcGIS\\Pro\\bin\\Python\\envs\\arcgispro-py3\\python.exe")
            (setq arcpyScriptPath "C:\\Users\\USER\\Downloads\\DetectBuildings.py")
            (if (and (findfile arcpyExePath) (findfile arcpyScriptPath))
              (progn
                (setq cmdString (strcat arcpyExePath " \"" arcpyScriptPath "\" \"" coordSys "\" \"" extent "\" \"" url "\" \"" drawingPath "\""))

                ; Call ArcPy script to run ArcGIS Pro geoprocessing tools            
                (startapp cmdString)
            
                ; Save and close drawing
                (command "_.qsave" "_.close")
              )
  	          (princ "\nArcPy executable or script not found. Please check the paths.")
	        )
          )
          (princ "\nProblem retrieving imagery layer URL from drawing.")
        )
      )
      (princ "\nNo ArcGIS for AutoCAD coordinate system found in drawing.")
    )
  )
  (princ)
)         

;; This function gets the imagery layer URL from the designated imagery layer in the drawing.
(defun Get-Imagery-Layer-URL ( / imageryLayers mapLayerIndex imageryProperties url) 
  
  ; Gather imagery layer(s) in drawing
  (setq imageryLayers (esri_maplayers))
  
  ; Gather imagery layer index              
  (cond  
    ((null (caar imageryLayers))
      (princ "\nNo imagery layers found in drawing.")
      nil
    )
    
    ((= (length imageryLayers) 1)
      (setq mapLayerIndex (car (car imageryLayers)))
    )
    
    ; If drawing has multiple imagery layers, prompts user to choose
    (t
      (foreach imageryLayer imageryLayers
        (princ (strcat (itoa (car imageryLayer)) ": " (cdr imageryLayer) "\n"))
      ) 
      (setq mapLayerIndex (getint "\nEnter the index number of the imagery layer to use: "))
    )
  )
  
  ; Get imagery layer properties
  (if mapLayerIndex
    (progn
      (setq imageryProperties (esri_maplayer_get mapLayerIndex))
      (setq url (cdr (assoc "ServiceUri" imageryProperties)))
    )
  )
  url
)

;; This function gets the project area extent from the drawing and formats it for use in ArcPy.
(defun Get-Project-Area-Extent (/ extentCoords extent minpt maxpt xmin ymin xmax ymax)
  (setq extentCoords (esri_projectarea_getExtent))
  (progn
    (setq minpt (car extentCoords))   
    (setq maxpt (cadr extentCoords))  
    (setq xmin (rtos (car minpt) 2 6))    
    (setq ymin (rtos (cadr minpt) 2 6))    
    (setq xmax (rtos (car maxpt) 2 6))     
    (setq ymax (rtos (cadr maxpt) 2 6))   
    
    (setq extent (strcat xmin " " ymin " " xmax " " ymax))  
    extent  
  )
)

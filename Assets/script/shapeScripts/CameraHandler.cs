using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.UnityUtils;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CameraHandler : MonoBehaviour
{
    public RawImage rawImage;
    private WebCamTexture webCamTexture;
    private Texture2D outputTexture;
    private Mat rgbaMat;

    public string cameraName;
    void Start()
    {
        InitializeCamera();
    }

    void Update()
    {
        if (webCamTexture.didUpdateThisFrame)
        {
            ProcessFrame();
        }
    }

    void InitializeCamera()
    {

        webCamTexture = new WebCamTexture(cameraName, 640, 480);
        webCamTexture.Play();

        outputTexture = new Texture2D(webCamTexture.width, webCamTexture.height, TextureFormat.RGBA32, false);
        rawImage.texture = outputTexture;

    }

    void ProcessFrame()
    {
        try
        {
            // Debug.Log("Processing frame...");

            rgbaMat = new Mat(webCamTexture.height, webCamTexture.width, CvType.CV_8UC4);
            Utils.webCamTextureToMat(webCamTexture, rgbaMat);

            int cropWidth = rgbaMat.width() / 3;
            int cropHeight = rgbaMat.height() / 3;
            int xStart = (rgbaMat.width() - cropWidth) / 2;
            int yStart = (rgbaMat.height() - cropHeight) / 2;

            OpenCVForUnity.CoreModule.Rect cropRect = new OpenCVForUnity.CoreModule.Rect(xStart, yStart, cropWidth, cropHeight);
            Mat croppedMat = new Mat(rgbaMat, cropRect);

            // 确保 Texture2D 的尺寸匹配裁剪后的 Mat
            if (outputTexture == null || outputTexture.width != croppedMat.width() || outputTexture.height != croppedMat.height())
            {
                outputTexture = new Texture2D(croppedMat.width(), croppedMat.height(), TextureFormat.RGBA32, false);
                rawImage.texture = outputTexture;
            }

            if (ShapeDetector.Instance == null)
            {
                Debug.LogError("ShapeDetector.Instance is null!");
                return;
            }

            if (ShapeTracker.Instance == null)
            {
                Debug.LogError("ShapeTracker.Instance is null!");
                return;
            }

            // 转换为灰度图像
            Mat grayMat = new Mat();
            Imgproc.cvtColor(croppedMat, grayMat, Imgproc.COLOR_RGBA2GRAY);

            // 检测形状
            List<string> detectedShapes = ShapeDetector.Instance.DetectShapes(croppedMat, croppedMat);

            // 更新追踪
            ShapeTracker.Instance.UpdateShapes(detectedShapes);

            // 获取追踪到的形状
            string[] shapes = ShapeTracker.Instance.GetShapes();



            // 更新 3D 物体的位置
            ShapeManager.Instance.UpdateShapesPositions(shapes);

            // 更新 Texture2D 并显示在 RawImage 上
            Utils.matToTexture2D(croppedMat, outputTexture);
            rawImage.texture = outputTexture;

            // Debug.Log("Frame processed successfully.");
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error in ProcessFrame: " + ex.Message);
        }
    }
}
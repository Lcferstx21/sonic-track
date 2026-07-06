using System.Collections;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.UnityUtils;
using UnityEngine;
using UnityEngine.UI;
using Rect = OpenCVForUnity.CoreModule.Rect;

public class ShapeDetection : MonoBehaviour
{
    public RawImage displayImage;   // 用于显示摄像头画面的UI组件
    public Text shapeText;          // 用于显示形状检测结果的UI文本
    public int cameraIndex = 1;     // 摄像头的索引

    private WebCamTexture webcamTexture;
    private Mat frameMat;
    private Mat grayMat;
    private Mat blurredMat;
    private Mat hierarchy;

    private string lastDetectedShape = "None";
    private string stableShape = "None";
    private int stableCount = 0;
    private int stableThreshold = 5; // Number of consistent frames to lock in the shape
    void Start()
    {
        WebCamDevice[] devices = WebCamTexture.devices;
        Debug.Log("检测到的摄像头数量：" + devices.Length);

        for (int i = 0; i < devices.Length; i++)
        {
            Debug.Log("摄像头 " + i + ": " + devices[i].name + ", 前置摄像头: " + devices[i].isFrontFacing);
        }

        if (devices.Length > 0)
        {
            // 使用你指定的摄像头索引来选择外接摄像头
            webcamTexture = new WebCamTexture("PC Camera", 640, 480, 30);
            webcamTexture.Play();

            displayImage.texture = webcamTexture;

            // 等待摄像头启动后再获取实际的尺寸
            StartCoroutine(InitializeMatAfterWebCamTextureStarts());
        }
        else
        {
            Debug.LogError("没有检测到摄像头！");
        }
    }

    private IEnumerator InitializeMatAfterWebCamTextureStarts()
    {
        // 等待摄像头准备好
        yield return new WaitUntil(() => webcamTexture.width > 16);

        // 确保 Mat 对象与摄像头分辨率一致
        frameMat = new Mat(webcamTexture.height, webcamTexture.width, CvType.CV_8UC3);
        grayMat = new Mat(webcamTexture.height, webcamTexture.width, CvType.CV_8UC1);
        blurredMat = new Mat(webcamTexture.height, webcamTexture.width, CvType.CV_8UC1);
        hierarchy = new Mat();
    }

    void Update()
    {
        if (!webcamTexture.isPlaying)
            return;

        // 将摄像头图像转换为 Mat 对象
        Utils.webCamTextureToMat(webcamTexture, frameMat);
        Imgproc.cvtColor(frameMat, grayMat, Imgproc.COLOR_RGB2GRAY);
        Imgproc.GaussianBlur(grayMat, blurredMat, new Size(5, 5), 0);
        Imgproc.Canny(blurredMat, blurredMat, 50, 150);

        // 检测轮廓
        List<MatOfPoint> contours = new List<MatOfPoint>();
        Imgproc.findContours(blurredMat, contours, hierarchy, Imgproc.RETR_TREE, Imgproc.CHAIN_APPROX_SIMPLE);

        string currentShape = DetectShape(contours);

        if (currentShape == lastDetectedShape)
        {
            stableCount++;
            if (stableCount >= stableThreshold)
            {
                stableShape = currentShape;
                shapeText.text = "Detected Shape: " + stableShape;  // 更新UI文本
            }
        }
        else
        {
            stableCount = 0;
        }

        lastDetectedShape = currentShape;
    }
    string DetectShape(List<MatOfPoint> contours)
    {
        foreach (MatOfPoint contour in contours)
        {
            MatOfPoint2f approxCurve = new MatOfPoint2f();
            MatOfPoint2f contour2f = new MatOfPoint2f(contour.toArray());
            double epsilon = 0.04 * Imgproc.arcLength(contour2f, true);
            Imgproc.approxPolyDP(contour2f, approxCurve, epsilon, true);

            int vertexCount = approxCurve.toArray().Length;

            if (vertexCount == 3)
            {
                return "Triangle";
            }
            else if (vertexCount == 4)
            {
                // Check if it's square or rectangle
                Rect rect = Imgproc.boundingRect(contour);
                float aspectRatio = Mathf.Abs(1 - ((float)rect.width / rect.height));
                if (aspectRatio <= 0.1)
                {
                    return "Square";
                }
                else
                {
                    return "Rectangle";
                }
            }
            else
            {
                double area = Imgproc.contourArea(contour);
                double perimeter = Imgproc.arcLength(contour2f, true);
                double circularity = 4 * Mathf.PI * (float)area / (perimeter * perimeter);

                if (circularity > 0.8)
                {
                    return "Circle";
                }
            }
        }

        return "Unknown";
    }

    void OnDestroy()
    {
        if (webcamTexture != null)
            webcamTexture.Stop();
        frameMat.Dispose();
        grayMat.Dispose();
        blurredMat.Dispose();
        hierarchy.Dispose();
    }
}
using UnityEngine;
using UnityEngine.UI;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.UnityUtils;
using System.Collections.Generic;

public class MenuSliderOpenCV : MonoBehaviour
{
    public Text debugText; // 显示调试信息的UI组件
    public RawImage cameraView; // 用于显示摄像头实时画面的UI组件
    public GameObject button1, button2, button3; // 控制的三个按钮
    public Toggle displayToggle; // 控制实时画面显示的开关

    private WebCamTexture webCamTexture;
    private Mat frameMat;

    void Start()
    {
        // 初始化摄像头
        webCamTexture = new WebCamTexture(640, 480);
        cameraView.texture = webCamTexture;
        webCamTexture.Play();

        // 初始化 Mat 大小
        frameMat = new Mat(webCamTexture.height, webCamTexture.width, CvType.CV_8UC3);

        // 初始化Mat
        frameMat = new Mat();
        if (displayToggle != null)
        {
            displayToggle.onValueChanged.AddListener(ToggleCameraView);
        }
    }

    void Update()
    {
        if (webCamTexture.isPlaying)
        {
            // 如果 Mat 尺寸与摄像头画面不匹配，则重新初始化
            if (frameMat == null || frameMat.width() != webCamTexture.width || frameMat.height() != webCamTexture.height)
            {
                frameMat?.Dispose(); // 清理之前的 Mat
                frameMat = new Mat(webCamTexture.height, webCamTexture.width, CvType.CV_8UC3); // 使用摄像头的宽高初始化
            }

            // 获取摄像头画面
            Texture2D texture = new Texture2D(webCamTexture.width, webCamTexture.height);
            texture.SetPixels32(webCamTexture.GetPixels32());

            // 转换为 OpenCV 的 Mat
            Utils.texture2DToMat(texture, frameMat);

            // 检测弧线宽度
            int selectedButton = DetectArcWidth(frameMat);

            // 更新 UI 按钮状态
            UpdateUI(selectedButton);
        }
    }
    int DetectArcWidth(Mat mat)
    {
        // 转为灰度图像
        Imgproc.cvtColor(mat, mat, Imgproc.COLOR_RGB2GRAY);

        // 边缘检测
        Mat edges = new Mat();
        Imgproc.Canny(mat, edges, 50, 150);

        // 检测轮廓
        var contours = new List<MatOfPoint>();
        Imgproc.findContours(edges, contours, new Mat(), Imgproc.RETR_TREE, Imgproc.CHAIN_APPROX_SIMPLE);

        int selectedButton = 0;
        foreach (var contour in contours)
        {
            // 如果轮廓长度足够长，判断其宽度
            if (Imgproc.arcLength(new MatOfPoint2f(contour.toArray()), true) > 50)
            {
                OpenCVForUnity.CoreModule.Rect rect = Imgproc.boundingRect(new MatOfPoint2f(contour.toArray()));
                float avgWidth = rect.width;

                // 在画面上绘制矩形框，标记检测到的区域
                Imgproc.rectangle(mat, rect.tl(), rect.br(), new Scalar(0, 255, 0), 2);

                // 判断对应的按钮
                if (avgWidth < 10) selectedButton = 1; // 按钮1
                else if (avgWidth >= 10 && avgWidth < 20) selectedButton = 2; // 按钮2
                else selectedButton = 3; // 按钮3

                break; // 停止检测多个轮廓，只使用第一个
            }
        }

        return selectedButton;
    }
    void UpdateUI(int selectedButton)
    {
        // 根据检测结果激活相应按钮
        button1.SetActive(selectedButton == 1);
        button2.SetActive(selectedButton == 2);
        button3.SetActive(selectedButton == 3);
    // 显示调试信息
    if (debugText != null)
    {
        debugText.text = $"Selected Button: {selectedButton}\n" +
                         $"Detected Width: {frameMat.width()}";
    }
    }

    void ToggleCameraView(bool isVisible)
    {
        // 控制实时画面显示或隐藏
        cameraView.gameObject.SetActive(isVisible);
    }
    void OnDestroy()
    {
        if (frameMat != null)
        {
            frameMat.Dispose();
            frameMat = null;
        }
    }
}
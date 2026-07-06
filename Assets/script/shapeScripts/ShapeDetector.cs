using System.Collections.Generic;
using System.Linq;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using UnityEngine;

public class ShapeDetector : MonoBehaviour
{
    public static ShapeDetector Instance;

    private const double minAreaThreshold = 500.0;
    private const float positionThreshold = 20.0f;
    private const int positionHistoryLength = 10;
    private int lostFrameCount = 0;
    private const int maxLostFrames = 5;

    private Vector2 currentTrackedObject = Vector2.zero; // 当前跟踪的物体位置
    private string lockedShapeType = null; // 当前锁定的形状类型

    // 新增：音频源引用
    public AudioSource triangleSound;
    public AudioSource squareSound;
    public AudioSource circleSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public List<string> DetectShapes(Mat inputImage, Mat displayMat)
    {
        List<string> detectedShapes = new List<string>();

        if (currentTrackedObject != Vector2.zero)
        {
            TrackLockedShape(inputImage, displayMat);
        }
        else
        {
            HashSet<Vector2> detectedCenters = new HashSet<Vector2>();

            Mat hsvImage = new Mat();
            Imgproc.cvtColor(inputImage, hsvImage, Imgproc.COLOR_RGB2HSV);

            DetectShapeByColor(hsvImage, displayMat, "Quadrilateral", new Scalar(35, 50, 50), new Scalar(85, 255, 255), new Scalar(0, 255, 0), detectedShapes, detectedCenters);
            DetectShapeByColor(hsvImage, displayMat, "Triangle", new Scalar(1, 30, 100), new Scalar(15, 95, 180), new Scalar(255, 105, 180), detectedShapes, detectedCenters);
            DetectShapeByColor(hsvImage, displayMat, "Circle", new Scalar(20, 50, 50), new Scalar(30, 255, 255), new Scalar(255, 255, 0), detectedShapes, detectedCenters);

            if (detectedShapes.Count > 0)
            {
                currentTrackedObject = detectedCenters.First();
                lockedShapeType = detectedShapes[0];

                // 播放锁定形状的声音
                PlayShapeSound(lockedShapeType);
            }
        }

        return detectedShapes;
    }

    private void DetectShapeByColor(Mat hsvImage, Mat displayMat, string shapeType, Scalar lowerBound, Scalar upperBound, Scalar contourColor, List<string> detectedShapes, HashSet<Vector2> detectedCenters)
    {
        Mat mask = new Mat();
        Core.inRange(hsvImage, lowerBound, upperBound, mask);

        List<MatOfPoint> contours = new List<MatOfPoint>();
        Mat hierarchy = new Mat();
        Imgproc.findContours(mask, contours, hierarchy, Imgproc.RETR_TREE, Imgproc.CHAIN_APPROX_SIMPLE);

        foreach (MatOfPoint contour in contours)
        {
            double area = Imgproc.contourArea(contour);
            if (area >= minAreaThreshold)
            {
                Moments moments = Imgproc.moments(contour);
                int centerX = (int)(moments.m10 / moments.m00);
                int centerY = (int)(moments.m01 / moments.m00);
                Vector2 center = new Vector2(centerX, centerY);

                if (detectedCenters.Contains(center))
                    continue;

                Imgproc.drawContours(displayMat, new List<MatOfPoint> { contour }, -1, contourColor, 2);
                Imgproc.putText(displayMat, shapeType, new Point(centerX - 20, centerY - 10), Imgproc.FONT_HERSHEY_SIMPLEX, 0.5, new Scalar(255, 255, 255), 1);

                detectedShapes.Add(shapeType);
                detectedCenters.Add(center);

                Debug.Log($"Detected {shapeType} at ({centerX}, {centerY})");

                break;
            }
        }
    }

    private void TrackLockedShape(Mat hsvImage, Mat displayMat)
    {
        HashSet<Vector2> detectedCenters = new HashSet<Vector2>();
        List<string> detectedShapes = new List<string>();

        if (lockedShapeType == "Quadrilateral")
        {
            DetectShapeByColor(hsvImage, displayMat, "Quadrilateral", new Scalar(35, 50, 50), new Scalar(85, 255, 255), new Scalar(0, 255, 0), detectedShapes, detectedCenters);
        }
        else if (lockedShapeType == "Triangle")
        {
            DetectShapeByColor(hsvImage, displayMat, "Triangle", new Scalar(1, 30, 100), new Scalar(15, 95, 180), new Scalar(255, 105, 180), detectedShapes, detectedCenters);
        }
        else if (lockedShapeType == "Circle")
        {
            DetectShapeByColor(hsvImage, displayMat, "Circle", new Scalar(20, 50, 50), new Scalar(30, 255, 255), new Scalar(255, 255, 0), detectedShapes, detectedCenters);
        }

        if (detectedCenters.Count > 0)
        {
            // 如果检测到形状，并且类型与锁定的形状类型相同，那么继续锁定
            Vector2 newPosition = detectedCenters.First();
            currentTrackedObject = newPosition;
            lostFrameCount = 0;  // 重置未检测到的帧数
        }
        else
        {
            // 如果未检测到当前锁定的形状类型，开始增加丢失计数
            lostFrameCount++;

            // 如果连续多帧未检测到锁定的形状，则认为形状已经消失，解除锁定
            if (lostFrameCount > maxLostFrames)
            {
                Debug.Log($"Unlocking shape: {lockedShapeType} at position {currentTrackedObject}");
                currentTrackedObject = Vector2.zero;
                lockedShapeType = null;
                lostFrameCount = 0;  // 重置丢失计数
            }
        }
    }

    private void PlayShapeSound(string shapeType)
    {
        if (shapeType == "Triangle" && triangleSound != null)
        {
            triangleSound.Play();
        }
        else if (shapeType == "Quadrilateral" && squareSound != null)
        {
            squareSound.Play();
        }
        else if (shapeType == "Circle" && circleSound != null)
        {
            circleSound.Play();
        }
    }
}
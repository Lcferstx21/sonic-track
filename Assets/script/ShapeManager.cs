using UnityEngine;
using System.Collections.Generic;

public class ShapeManager : MonoBehaviour
{
    public static ShapeManager Instance;

    // 在Inspector中设置的原始物体
    public GameObject circleObject;
    public GameObject triangleObject;
    public GameObject quadrilateralObject;

    private Vector3 positionA = new Vector3(-13.6000004f, 6f, -32.4500008f);
    private Vector3 positionC = new Vector3(13.1999998f, 6f, -35.0999985f);
    private Vector3 positionB = new Vector3(0f, 6f, -20.2999992f);
    private Vector3 hiddenPosition = new Vector3(0f, -10f, 0f);

    // 当前显示的物体
    private GameObject currentA;
    private GameObject currentB;
    private GameObject currentC;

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

    void Start()
    {
        // 隐藏原始物体
        HideOriginalObjects();
    }

    public void UpdateShapesPositions(string[] shapes)
    {
        // 隐藏并销毁旧的副本
        DestroyCurrentShapes();

        // 根据检测到的形状更新位置
        for (int i = 0; i < shapes.Length; i++)
        {
            Vector3 targetPosition = hiddenPosition;
            GameObject newShape = null;

            switch (i)
            {
                case 0: targetPosition = positionA; break;
                case 1: targetPosition = positionB; break;
                case 2: targetPosition = positionC; break;
            }

            // 根据形状类型实例化新副本
            switch (shapes[i])
            {
                case "Circle":
                    newShape = Instantiate(circleObject, targetPosition, Quaternion.identity);
                    break;
                case "Triangle":
                    newShape = Instantiate(triangleObject, targetPosition, Quaternion.identity);
                    break;
                case "Quadrilateral":
                    newShape = Instantiate(quadrilateralObject, targetPosition, Quaternion.identity);
                    break;
            }

            // 启用新副本的Renderer，使其可见
            if (newShape != null)
            {
                Renderer renderer = newShape.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.enabled = true;
                }
            }

            // 将新副本赋值给相应的位置
            switch (i)
            {
                case 0: currentA = newShape; break;
                case 1: currentB = newShape; break;
                case 2: currentC = newShape; break;
            }
        }
    }

    private void HideOriginalObjects()
    {
        // 禁用原始物体的Renderer，使其不可见
        if (circleObject != null) circleObject.GetComponent<Renderer>().enabled = false;
        if (triangleObject != null) triangleObject.GetComponent<Renderer>().enabled = false;
        if (quadrilateralObject != null) quadrilateralObject.GetComponent<Renderer>().enabled = false;
    }

    private void DestroyCurrentShapes()
    {
        // 销毁当前显示的形状副本
        if (currentA != null) Destroy(currentA);
        if (currentB != null) Destroy(currentB);
        if (currentC != null) Destroy(currentC);
    }
}
using UnityEngine;
using UnityEngine.UI; // Image 컴포넌트를 사용하기 위해 추가합니다.

public class TestButton : MonoBehaviour
{
    private Image buttonImage;
    private bool isClicked = false;

    void Start()
    {
        // 버튼의 Image 컴포넌트를 가져옵니다.
        buttonImage = GetComponent<Image>();
    }

    public void OnClickSurrender()
    {
        // 클릭할 때마다 isClicked 변수의 값을 반전시킵니다.
        isClicked = !isClicked;

        if (isClicked)
        {
            // 클릭되면 색상을 빨간색으로 바꿉니다.
            buttonImage.color = Color.red;
            Debug.Log("버튼이 클릭되었습니다! (빨간색)");
        }
        else
        {
            // 다시 클릭되면 원래 색상으로 되돌립니다.
            buttonImage.color = Color.white;
            Debug.Log("버튼이 다시 클릭되었습니다! (흰색)");
        }
    }
}
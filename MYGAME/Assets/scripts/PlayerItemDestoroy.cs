using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerItemDestoroy : MonoBehaviour
{
    public GameObject targetobject;
    public int maxCount = 5;

    public TMP_Text actionText;
    public TMP_Text countText;

    private int getCount = 0;
    private GameObject targetItem;

    void Start()
    {
        actionText.gameObject.SetActive(false);
        countText.gameObject.SetActive(false);
    }

    void Update()
    {
        // アイテムの近くでEキーを押したら
        if (targetItem != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            getCount++;

            // カウント表示を更新
            countText.text = getCount + "/" + maxCount;

            Debug.Log("取得回数：" + getCount + "/" + maxCount);

            // 5回押したら両方のオブジェクトを削除
            if (getCount >= maxCount)
            {
                // 指定したオブジェクトを削除
                if (targetobject != null)
                {
                    Destroy(targetobject);
                    targetobject = null;
                }
                // 触れているItemを削除
                if (targetItem != null)
                {
                    Destroy(targetItem);
                    targetItem = null;
                }

                getCount = 0;

                actionText.gameObject.SetActive(false);
                countText.gameObject.SetActive(false);

                Debug.Log("Itemと指定したオブジェクトを削除！");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            targetItem = other.gameObject;

            actionText.gameObject.SetActive(true);
            countText.gameObject.SetActive(true);

            actionText.text = "Push to E";
            countText.text = getCount + "/" + maxCount;

            Debug.Log("アイテムに近づきました！");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == targetItem)
        {
            targetItem = null;

            actionText.gameObject.SetActive(false);
            countText.gameObject.SetActive(false);

            Debug.Log("アイテムから離れました！");
        }
    }
}

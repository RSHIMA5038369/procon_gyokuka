using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ChengeScene_Making : MonoBehaviour, IPointerClickHandler {
    // クリックされたときに呼び出されるメソッド
    public void OnPointerClick(PointerEventData eventData) {
        SceneManager.LoadScene("Scene_Making");
    }
}
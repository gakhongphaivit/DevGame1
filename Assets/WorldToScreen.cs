using UnityEngine;

public class WorldToScreen : MonoBehaviour
{
    void Update()
    {
        // Chuyển đổi vị trí của Cube (World Space) sang tọa độ màn hình (Screen Space)
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        
        // In ra Console để xem kết quả
        Debug.Log("Screen Pos: " + screenPos);
    }
}
using UnityEngine;

public class PlayerMazeInteraction : MonoBehaviour
    {
    private CharacterController controller;

    void Start()
        {
        controller = GetComponent<CharacterController>();
        if (MazeGameManager.Instance != null)
            {
            MazeGameManager.Instance.SetRespawnPoint(transform.position);
            }
        }

    private void OnTriggerEnter(Collider other)
        {
        if (MazeGameManager.Instance == null) return;

        // 1. جمع المفاتيح
        if (other.gameObject.name.StartsWith("Key_"))
            {
            MazeGameManager.Instance.CollectKey();
            other.gameObject.SetActive(false);
            }
        // 2. زرار فتح باب اللغز
        else if (other.gameObject.name == "PuzzleSwitch")
            {
            MazeGameManager.Instance.OpenPuzzleDoor();
            other.transform.localScale = new Vector3(1.5f, 0.05f, 1.5f); // ينضغط لتحت
            }
        // 3. نقطة الحفظ (Checkpoint)
        else if (other.gameObject.name.StartsWith("Checkpoint"))
            {
            MazeGameManager.Instance.SetRespawnPoint(other.transform.position + Vector3.up * 0.5f);

            // تغيير اللون للأخضر للتأكيد
            Renderer rend = other.GetComponent<Renderer>();
            if (rend != null) rend.material.color = Color.green;

            Debug.Log("Checkpoint Activated!");
            }
        // 4. الفخاخ (تشغيل الصوت وإعادة اللاعب لنقطة الحفظ)
        else if (other.gameObject.name.StartsWith("Trap_"))
            {
            MazeGameManager.Instance.PlayTrapSound();
            RespawnPlayer();
            }
        // 5. الفوز فور العبور من باب الخروج بعد فتحه
        else if (other.gameObject.name == "ExitDoor")
            {
            MazeGameManager.Instance.WinGame();
            }
        }

    private void RespawnPlayer()
        {
        Vector3 respawnPos = MazeGameManager.Instance.GetRespawnPoint();
        if (controller != null) controller.enabled = false;
        transform.position = respawnPos;
        if (controller != null) controller.enabled = true;
        }
    }
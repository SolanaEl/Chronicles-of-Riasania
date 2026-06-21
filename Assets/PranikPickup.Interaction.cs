using UnityEngine;

public partial class PranikPickup
{
    static Transform FindPlayer()
    {
        PlayerController controller = Object.FindObjectOfType<PlayerController>();
        if (controller != null)
            return controller.transform;

        GameObject tagged = GameObject.FindGameObjectWithTag("Player");
        if (tagged != null)
            return tagged.transform;

        GameObject named = GameObject.Find("player");
        return named != null ? named.transform : null;
    }

    void Update()
    {
        if (collected)
            return;

        if (player == null)
            player = FindPlayer();

        AnimateFloat();
        bool inRange = IsPlayerInRange();
        UpdatePrompt(inRange);

        if (!inRange)
            return;

        if (Input.GetKeyDown(KeyCode.E))
            Collect();
    }

    void LateUpdate()
    {
        if (visualRoot == null)
            return;

        Camera cam = Camera.main;
        if (cam == null)
            return;

        Vector3 dir = visualRoot.position - cam.transform.position;
        if (dir.sqrMagnitude < 0.0001f)
            return;

        visualRoot.rotation = Quaternion.LookRotation(dir);
    }

    void AnimateFloat()
    {
        float offsetY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = basePosition + Vector3.up * offsetY;
    }

    void UpdatePrompt(bool visible)
    {
        if (promptText != null)
            promptText.gameObject.SetActive(visible);
    }

    bool IsPlayerInRange()
    {
        if (player == null)
            return false;

        Vector3 playerPos = player.position;
        Vector3 pickupPos = transform.position;
        playerPos.y = 0f;
        pickupPos.y = 0f;

        return Vector3.Distance(playerPos, pickupPos) <= pickupRadius;
    }

    void OnTriggerStay(Collider other)
    {
        if (collected)
            return;

        if (other.GetComponentInParent<PlayerController>() == null)
            return;

        UpdatePrompt(true);

        if (Input.GetKeyDown(KeyCode.E))
            Collect();
    }

    void Collect()
    {
        if (collected)
            return;

        collected = true;

        if (PranikManager.Instance != null)
            PranikManager.Instance.OnPranikCollected();

        Destroy(gameObject);
    }
}

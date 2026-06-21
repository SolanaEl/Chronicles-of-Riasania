using System.Collections;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public partial class GunShotFlash : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private GunShotFlashSprites spriteSet;
    [SerializeField] private float frameRate = 22f;
    [SerializeField] private int sortingOrder = 120;
    [SerializeField] private string editorSpritesFolder = "Assets/Materials/GunShotAnim";

    private SpriteRenderer spriteRenderer;
    private Coroutine playRoutine;
    private Camera targetCamera;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;
        spriteRenderer.sortingOrder = sortingOrder;
        RefreshFrames();
    }

    void Start()
    {
        targetCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (!spriteRenderer.enabled)
            return;

        FaceCamera();
    }

    public void AssignSpriteSet(GunShotFlashSprites set)
    {
        spriteSet = set;
        frames = null;
        RefreshFrames();
    }

    public void Play()
    {
        RefreshFrames();

        if (frames == null || frames.Length == 0)
            return;

        if (playRoutine != null)
            StopCoroutine(playRoutine);

        playRoutine = StartCoroutine(PlayRoutine());
    }

    IEnumerator PlayRoutine()
    {
        spriteRenderer.enabled = true;
        float frameDuration = 1f / Mathf.Max(frameRate, 1f);

        for (int i = 0; i < frames.Length; i++)
        {
            spriteRenderer.sprite = frames[i];
            FaceCamera();
            yield return new WaitForSeconds(frameDuration);
        }

        spriteRenderer.enabled = false;
        playRoutine = null;
    }

    void FaceCamera()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null)
            return;

        transform.rotation = targetCamera.transform.rotation;
    }
}

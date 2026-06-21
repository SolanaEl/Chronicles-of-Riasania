using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GunShotFlashSetup
{
    const string SourceFolder = "Assets/Materials/GunShotAnim";
    const string SpriteSetPath = "Assets/Materials/GunShotAnim/GunShotFlashSprites.asset";

    [MenuItem("Chronicles/Setup Gun Shot Flash")]
    public static void SetupGunShotFlash()
    {
        Sprite[] sprites = LoadSprites();
        GunShotFlashSprites spriteSet = EnsureSpriteSet(sprites);

        WeaponShooting weapon = Object.FindObjectOfType<WeaponShooting>();
        if (weapon == null)
        {
            Debug.LogError("WeaponShooting не найден в сцене.");
            return;
        }

        Transform weaponTransform = weapon.transform;
        GunShotFlash flash = weapon.GetComponentInChildren<GunShotFlash>(true);

        if (flash == null)
        {
            GameObject flashObject = new GameObject("GunShotFlash");
            flashObject.transform.SetParent(weaponTransform, false);
            flashObject.transform.localPosition = new Vector3(-2.05f, 0.92f, 0.08f);
            flashObject.transform.localRotation = Quaternion.identity;
            flashObject.transform.localScale = Vector3.one * 0.38f;
            flash = flashObject.AddComponent<GunShotFlash>();
        }

        SerializedObject serializedFlash = new SerializedObject(flash);
        serializedFlash.FindProperty("spriteSet").objectReferenceValue = spriteSet;
        SerializedProperty framesProperty = serializedFlash.FindProperty("frames");
        framesProperty.arraySize = sprites.Length;
        for (int i = 0; i < sprites.Length; i++)
            framesProperty.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        serializedFlash.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject serializedWeapon = new SerializedObject(weapon);
        serializedWeapon.FindProperty("gunShotFlash").objectReferenceValue = flash;
        serializedWeapon.FindProperty("gunShotSprites").objectReferenceValue = spriteSet;
        serializedWeapon.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(flash);
        EditorUtility.SetDirty(weapon);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

        Debug.Log($"Анимация выстрела настроена ({sprites.Length} кадров). Сохраните сцену (Ctrl+S).");
    }

    static Sprite[] LoadSprites()
    {
        return AssetDatabase.FindAssets("t:Sprite", new[] { SourceFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(path => GunShotFlash.GetFrameNumberForSetup(path))
            .ThenBy(path => path)
            .Select(path => AssetDatabase.LoadAssetAtPath<Sprite>(path))
            .Where(sprite => sprite != null)
            .ToArray();
    }

    static GunShotFlashSprites EnsureSpriteSet(Sprite[] sprites)
    {
        GunShotFlashSprites spriteSet = AssetDatabase.LoadAssetAtPath<GunShotFlashSprites>(SpriteSetPath);
        if (spriteSet == null)
            spriteSet = ScriptableObject.CreateInstance<GunShotFlashSprites>();

        spriteSet.frames = sprites;

        if (AssetDatabase.LoadAssetAtPath<GunShotFlashSprites>(SpriteSetPath) == null)
            AssetDatabase.CreateAsset(spriteSet, SpriteSetPath);
        else
            EditorUtility.SetDirty(spriteSet);

        AssetDatabase.SaveAssets();
        return spriteSet;
    }
}

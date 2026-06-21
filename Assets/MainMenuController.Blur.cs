using UnityEngine;
using UnityEngine.UI;

public partial class MainMenuController
{
    private Material blurMaterialInstance;

    void SetBlur(bool enabled)
    {
        if (backMenuImage == null)
            return;

        if (enabled)
        {
            if (blurMaterialInstance == null)
            {
                Shader blurShader = Shader.Find("UI/GaussianBlur");
                if (blurShader != null)
                    blurMaterialInstance = new Material(blurShader);
            }

            if (blurMaterialInstance != null)
            {
                blurMaterialInstance.SetFloat("_BlurSize", blurAmount);
                backMenuImage.material = blurMaterialInstance;
            }
        }
        else
        {
            backMenuImage.material = defaultMaterial;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public partial class PlayerController
{
    public void RefreshMapBounds()
    {
        if (terrain == null)
            terrain = FindObjectOfType<Terrain>();

        if (terrain == null)
            return;

        Vector3 size = terrain.terrainData.size;
        Vector3 pos = terrain.transform.position;

        minX = pos.x;
        maxX = pos.x + size.x;
        minZ = pos.z;
        maxZ = pos.z + size.z;
    }

    void CheckMapEdge()
    {
        if (terrain == null)
            return;

        Vector3 pos = transform.position;

        float distLeft = pos.x - minX;
        float distRight = maxX - pos.x;
        float distBack = pos.z - minZ;
        float distFront = maxZ - pos.z;

        float closestEdge = Mathf.Min(distLeft, distRight, distBack, distFront);

        if (closestEdge < warningDistance && !isDying)
        {
            float targetAlpha = 1f - (closestEdge / warningDistance);
            currentAlpha = Mathf.Lerp(currentAlpha, targetAlpha, Time.deltaTime * fadeSpeed * 2f);
            SetScreenAlpha(currentAlpha);

            if (currentAlpha >= 0.99f && !edgeSequenceActive)
            {
                edgeSequenceActive = true;
                SetScreenAlpha(1f);
            }

            if (edgeSequenceActive)
            {
                blackWaitTimer += Time.deltaTime;
                if (blackWaitTimer >= BLACK_SCREEN_WAIT)
                {
                    textFadeTimer += Time.deltaTime;
                    textAlpha = Mathf.Clamp01(textFadeTimer / TEXT_FADE_DURATION);
                    SetTextAlpha(textAlpha);

                    if (textAlpha >= 1f)
                    {
                        DieFromEdge();
                    }
                }
            }
        }
        else
        {
            currentAlpha = Mathf.Lerp(currentAlpha, 0f, Time.deltaTime * fadeSpeed);
            textAlpha = 0f;
            textFadeTimer = 0f;
            blackWaitTimer = 0f;
            edgeSequenceActive = false;
            SetScreenAlpha(currentAlpha);
            SetTextAlpha(0f);
        }
    }

    void SetScreenAlpha(float alpha)
    {
        if (darknessOverlay != null)
        {
            Color c = darknessOverlay.color;
            c.a = Mathf.Clamp01(alpha);
            darknessOverlay.color = c;
        }
    }

    void SetTextAlpha(float alpha)
    {
        if (lostText != null)
        {
            Color c = lostText.color;
            c.a = Mathf.Clamp01(alpha);
            lostText.color = c;
        }
    }
}

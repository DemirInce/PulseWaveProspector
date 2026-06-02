using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ListController : MonoBehaviour
{
    [SerializeField] private RectTransform targetRect;
    [SerializeField] private List<GameObject> prefabs;
    [SerializeField] private float spawnDelay = 0.25f;
    [SerializeField] private float scale = 5f;
    [SerializeField] private bool useScale = false;

    public WinMenu menu; 
    public FailMenu failmenu; 

    public IEnumerator Spawn(List<int> indices, List<GameObject> outPrefabs, int amount)
    {
        ClearChildren();

        List<GameObject> usePrefabs = new List<GameObject>();

        if (outPrefabs == null) usePrefabs = prefabs;
        else usePrefabs = outPrefabs;

        if (targetRect == null || indices == null || indices.Count == 0)
            yield break;

        int count = indices.Count;

        float spacing = targetRect.rect.width / (count + 1);

        float startX = -spacing * (count - 1) / 2f;

        for (int i = 0; i < count; i++)
        {
            int prefabIndex = indices[i] - 1;

            if (prefabIndex < 0 || prefabIndex >= usePrefabs.Count)
                prefabIndex = 0;

            GameObject obj = Instantiate(usePrefabs[prefabIndex], targetRect);
            float x = startX + (i * spacing);
            obj.transform.localPosition = new Vector3(x, 0, 0);  

            if (useScale) obj.transform.localScale = new Vector3(scale,scale,scale);

            if (menu != null)
            {
                menu.AddScore(amount);
            } else
            {
                failmenu.AddScore(amount);
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    private void ClearChildren()
    {
        for (int i = targetRect.childCount - 1; i >= 0; i--)
        {
            Destroy(targetRect.GetChild(i).gameObject);
        }
    }
}
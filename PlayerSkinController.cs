using System.Collections;
using UnityEngine;

public class PlayerSkinController : MonoBehaviour
{
    [SerializeField] private Transform skinParent;
    [SerializeField] private Animator animator;
    [SerializeField] private string preservedStateParameter = "beer";
    [SerializeField] private float animatorRebindDelay = 0.05f;

    private int preservedStateHash;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        preservedStateHash = Animator.StringToHash(preservedStateParameter);
    }

    public void SetSkin(GameObject skinPrefab)
    {
        if (skinPrefab == null || skinParent == null)
            return;

        StartCoroutine(ApplySkinRoutine(skinPrefab));
    }

    private IEnumerator ApplySkinRoutine(GameObject skinPrefab)
    {
        ClearCurrentSkin();

        GameObject instance = Instantiate(skinPrefab);

        while (instance.transform.childCount > 0)
        {
            Transform child = instance.transform.GetChild(0);
            child.SetParent(skinParent, false);
        }

        Destroy(instance);

        yield return RebindAnimator();
    }

    private void ClearCurrentSkin()
    {
        for (int i = skinParent.childCount - 1; i >= 0; i--)
            Destroy(skinParent.GetChild(i).gameObject);
    }

    private IEnumerator RebindAnimator()
    {
        if (animator == null)
            yield break;

        bool preservedState = animator.GetBool(preservedStateHash);

        animator.enabled = false;

        if (animatorRebindDelay > 0f)
            yield return new WaitForSeconds(animatorRebindDelay);

        animator.enabled = true;
        animator.Rebind();
        animator.Update(0f);

        if (preservedState)
            animator.SetBool(preservedStateHash, true);
    }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SkinManager : MonoBehaviour
{
    [System.Serializable]
    public class SkinDefinition
    {
        public string id;
        public GameObject prefab;
        public int price;
        public bool unlocked;
    }

    [Header("UI")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private GameObject previousButton;
    [SerializeField] private GameObject nextButton;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private Text purchaseButtonText;
    [SerializeField] private Transform previewParent;

    [Header("Dependencies")]
    [SerializeField] private MonoBehaviour walletProvider;
    [SerializeField] private MonoBehaviour persistenceProvider;
    [SerializeField] private PlayerSkinController playerSkinController;

    [Header("Content")]
    [SerializeField] private List<SkinDefinition> skins = new();

    [Header("Animation")]
    [SerializeField] private float panelAnimationDuration = 0.75f;

    private IWallet wallet;
    private ISkinPersistence persistence;

    private Vector2 hiddenPosition;
    private Vector2 visiblePosition;

    private int currentIndex;
    private GameObject currentPreview;
    private bool isOpen;

    private void Awake()
    {
        wallet = walletProvider as IWallet;
        persistence = persistenceProvider as ISkinPersistence;

        visiblePosition = panel.anchoredPosition;
        hiddenPosition = visiblePosition + Vector2.up * Screen.height * 5f;
    }

    private void Start()
    {
        CloseInstantly();
        LoadState();
    }

    public void Open()
    {
        if (isOpen || skins.Count == 0)
            return;

        isOpen = true;

        SetNavigationVisible(true);

        panel.anchoredPosition = hiddenPosition;
        panel
            .DOAnchorPos(visiblePosition, panelAnimationDuration)
            .SetEase(Ease.OutCubic)
            .SetUpdate(true);

        ShowSkin(currentIndex);

        Time.timeScale = 0f;
    }

    public void Close()
    {
        if (!isOpen)
            return;

        isOpen = false;

        panel
            .DOAnchorPos(hiddenPosition, panelAnimationDuration)
            .SetEase(Ease.InCubic)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                SetNavigationVisible(false);
                DestroyPreview();
            });

        Time.timeScale = 1f;
    }

    public void NextSkin()
    {
        if (skins.Count == 0)
            return;

        currentIndex = (currentIndex + 1) % skins.Count;
        ShowSkin(currentIndex);
    }

    public void PreviousSkin()
    {
        if (skins.Count == 0)
            return;

        currentIndex = (currentIndex - 1 + skins.Count) % skins.Count;
        ShowSkin(currentIndex);
    }

    public void PurchaseOrEquip()
    {
        if (skins.Count == 0)
            return;

        SkinDefinition skin = skins[currentIndex];

        if (!skin.unlocked)
        {
            if (wallet == null || !wallet.TrySpend(skin.price))
                return;

            skin.unlocked = true;
        }

        EquipSkin(skin);
        SaveState();
        UpdatePurchaseButton();
    }

    private void ShowSkin(int index)
    {
        if (index < 0 || index >= skins.Count)
            return;

        DestroyPreview();

        SkinDefinition skin = skins[index];

        if (skin.prefab != null)
        {
            currentPreview = Instantiate(
                skin.prefab,
                previewParent
            );

            currentPreview.transform.localPosition = Vector3.zero;

            Animator previewAnimator =
                currentPreview.GetComponent<Animator>();

            if (previewAnimator != null)
                previewAnimator.updateMode =
                    AnimatorUpdateMode.UnscaledTime;
        }

        UpdatePurchaseButton();
    }

    private void EquipSkin(SkinDefinition skin)
    {
        if (playerSkinController == null || skin.prefab == null)
            return;

        playerSkinController.SetSkin(skin.prefab);
    }

    private void UpdatePurchaseButton()
    {
        SkinDefinition skin = skins[currentIndex];

        purchaseButtonText.text = skin.unlocked
            ? "Equip"
            : skin.price.ToString();
    }

    private void DestroyPreview()
    {
        if (currentPreview == null)
            return;

        Destroy(currentPreview);
        currentPreview = null;
    }

    private void SetNavigationVisible(bool visible)
    {
        previousButton.SetActive(visible);
        nextButton.SetActive(visible);
        purchaseButton.gameObject.SetActive(visible);
    }

    private void CloseInstantly()
    {
        isOpen = false;

        panel.anchoredPosition = hiddenPosition;

        SetNavigationVisible(false);
        DestroyPreview();
    }

    private void SaveState()
    {
        if (persistence == null)
            return;

        List<int> unlockedIndices = new();

        for (int i = 0; i < skins.Count; i++)
        {
            if (skins[i].unlocked)
                unlockedIndices.Add(i);
        }

        persistence.Save(
            unlockedIndices,
            currentIndex
        );
    }

    private void LoadState()
    {
        if (persistence == null)
            return;

        List<int> unlockedIndices = new();

        persistence.Load(
            unlockedIndices,
            out int selectedIndex
        );

        foreach (SkinDefinition skin in skins)
            skin.unlocked = false;

        foreach (int index in unlockedIndices)
        {
            if (index >= 0 && index < skins.Count)
                skins[index].unlocked = true;
        }

        if (selectedIndex >= 0 && selectedIndex < skins.Count)
            currentIndex = selectedIndex;

        if (skins.Count > 0 && skins[currentIndex].unlocked)
            EquipSkin(skins[currentIndex]);
    }
}
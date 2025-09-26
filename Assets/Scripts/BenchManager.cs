using UnityEngine;
using UnityEngine.UIElements;
using Game.Combat;
using System.Collections.Generic;

public class BenchManager : MonoBehaviour
{
    public static BenchManager Instance { get; private set; }

    [Header("UI Templates")]
    [SerializeField] private VisualTreeAsset unitCardTemplate;

    private VisualElement root;
    private VisualElement[] slots;

    private Dictionary<int, (UnitData data, VisualElement card)> cardMap = new();

    // Energy bar UI
    private VisualElement energyBarFill;
    private Label energyBarLabel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        var uiDoc = GetComponent<UIDocument>();
        root = uiDoc.rootVisualElement;

        // Grab slots
        slots = new VisualElement[5];
        for (int i = 0; i < 5; i++)
            slots[i] = root.Q<VisualElement>($"slot-{i + 1}");

        // Grab energy bar
        energyBarFill = root.Q<VisualElement>("energy-bar-fill");
        energyBarLabel = root.Q<Label>("energy-bar-label");
    }

    private void OnEnable()
    {
        StartCoroutine(WaitForEnergyManager());
    }

    private void OnDisable()
    {
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.OnEnergyChanged -= HandleEnergyChanged;
    }

    private void Update()
    {
        UpdateEnergyBar(); // ✅ Always keep text in sync with bar
    }

    private System.Collections.IEnumerator WaitForEnergyManager()
    {
        while (EnergyManager.Instance == null)
            yield return null;

        // Subscribe once available
        EnergyManager.Instance.OnEnergyChanged += HandleEnergyChanged;

        UpdateEnergyBar();
        UpdateAllCards();
    }

    // 🔑 Updated to match Action<float>
    private void HandleEnergyChanged(float newEnergy)
    {
        UpdateAllCards();
        UpdateEnergyBar();
    }

    public void SetCardInSlot(int index, UnitData unitData)
    {
        if (index < 0 || index >= slots.Length) return;
        if (unitData == null) return;

        slots[index].Clear();

        var card = unitCardTemplate.Instantiate();
        card.AddToClassList("unit-card");

        var image = card.Q<Image>("unitImage");
        var nameLabel = card.Q<Label>("unitName");
        var costLabel = card.Q<Label>("unitCost");

        if (image != null && unitData.unitIcon != null)
            image.image = unitData.unitIcon.texture;
        if (nameLabel != null)
            nameLabel.text = unitData.unitName;
        if (costLabel != null)
            costLabel.text = $"Cost: {unitData.cost}";

        // ✅ Defensive null checks for click
        card.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (EnergyManager.Instance == null)
            {
                Debug.LogError("❌ EnergyManager.Instance is NULL – cannot play card.");
                return;
            }

            if (UnitDragHandler.Instance == null)
            {
                Debug.LogError("❌ UnitDragHandler.Instance is NULL – cannot drag card.");
                return;
            }

            if (EnergyManager.Instance.CurrentEnergy >= unitData.cost)
            {
                Debug.Log($"▶ Attempting to play card: {unitData.unitName}");
                UnitDragHandler.Instance.BeginDrag(unitData);
            }
            else
            {
                Debug.Log($"❌ Not enough energy for {unitData.unitName} (Cost {unitData.cost})");
            }
        });

        slots[index].Add(card);
        cardMap[index] = (unitData, card);

        UpdateCardState(index);
    }

    public void UpdateAllCards()
    {
        foreach (var kvp in cardMap)
            UpdateCardState(kvp.Key);
    }

    private void UpdateCardState(int index)
    {
        if (!cardMap.ContainsKey(index)) return;

        var (unitData, card) = cardMap[index];
        bool canAfford = EnergyManager.Instance != null &&
                         EnergyManager.Instance.CurrentEnergy >= unitData.cost;

        if (canAfford)
            card.RemoveFromClassList("card-blocked");
        else
            card.AddToClassList("card-blocked");
    }

    private void UpdateEnergyBar()
    {
        if (energyBarFill == null || energyBarLabel == null || EnergyManager.Instance == null)
            return;

        float current = EnergyManager.Instance.CurrentEnergy;
        float max = EnergyManager.Instance.MaxEnergy;
        float ratio = Mathf.Clamp01(current / max);

        energyBarFill.style.width = new Length(ratio * 100, LengthUnit.Percent);
        energyBarLabel.text = $"{Mathf.FloorToInt(current)} / {max}";
    }
}

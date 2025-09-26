using UnityEngine;
using System.Collections.Generic;
using Game.Combat;

[CreateAssetMenu(menuName = "Game/UnitDeck")]
public class UnitDeck : ScriptableObject {
    public List<UnitData> deckUnits; // e.g. 8 cards
}
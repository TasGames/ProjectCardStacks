using UnityEngine;

public enum CardType { WEAPON, MONSTER, HEALTH, TIME, SPELL }

[CreateAssetMenu(fileName = "CardData", menuName = "Data/CardData")]
public class CardData : ScriptableObject
{
    [SerializeField]
    private string m_cardName;
    public string CardName { get { return m_cardName; } }

    [SerializeField]
    private string m_description;
    public string Description { get { return m_description; } }

    [SerializeField]
    private Sprite m_icon;
    public Sprite Icon { get { return m_icon; } }

    [SerializeField]
    private int m_effectPower;
    public int EffectPower { get { return m_effectPower; } }

    [SerializeField]
    private CardType m_cardType;
    public CardType CardType { get { return m_cardType; } }
}

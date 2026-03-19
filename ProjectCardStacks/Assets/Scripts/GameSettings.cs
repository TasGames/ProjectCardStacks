using UnityEngine;

[System.Serializable]
public struct CardTypeColour
{
    public CardType CardType;
    public Color Colour;
}

[CreateAssetMenu(fileName = "GameSettings", menuName = "Data/GameSettings")]
public class GameSettings : ScriptableObject
{
    [SerializeField]
    private int m_maxHealth = 20;
    public int MaxHealth { get { return m_maxHealth; } }

    [SerializeField]
    private int m_maxTime = 20;
    public int MaxTime { get { return m_maxTime; } }

    [SerializeField]
    private CardTypeColour[] m_cardTypeColours;

    public Color GetCardTypeColour(CardType cardType)
    {
        for (int i = 0; i < m_cardTypeColours.Length; i++)
        {
            if (cardType == m_cardTypeColours[i].CardType)
                return m_cardTypeColours[i].Colour;
        }

        Debug.LogError("Card type missing from list");
        return Color.magenta;
    }
}

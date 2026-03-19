using UnityEngine;

public class EffectHandler
{
    public EffectFactory m_effectFactory;

    public void Initialise()
    {
        
    }

    public void AddEffect(EffectType effectType, int power)
    {
        CardEffect effect = m_effectFactory.CreateEffect(effectType, power);

        //Code to add effect to list
    }
}

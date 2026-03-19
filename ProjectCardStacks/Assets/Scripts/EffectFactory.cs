using UnityEngine;

public abstract class EffectFactory
{
    public abstract CardEffect CreateEffect(EffectType effectType, int power);
}

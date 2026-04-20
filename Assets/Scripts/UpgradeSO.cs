using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeSO", menuName = "Scriptable Objects/UpgradeSO")]
public class UpgradeSO : ScriptableObject
{
    public Sprite _Sprite;
    public Sprite _CostSprite;
    [Multiline] public string UpgradeDescription; 
    public uint ScorePerClick;
    public uint ScorePerSecond;
    public uint Cost;
}

using UnityEngine;

/// <summary>
/// 商店占位：与场景序列化字段对齐；局内成长与选卡由 LevelUpManager 与 ShopRuntimeBootstrap 负责。
/// </summary>
public class ShopManager : MonoBehaviour
{
    [SerializeField] private ShopPoolDataSO shopPool;
    [SerializeField] private bool isOpen;
    [SerializeField] private string lastMessage;

    public ShopPoolDataSO ShopPool => shopPool;
    public bool IsOpen => isOpen;
    public string LastMessage => lastMessage;
}

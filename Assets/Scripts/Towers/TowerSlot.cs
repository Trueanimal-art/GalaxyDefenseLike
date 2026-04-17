using UnityEngine;

public class TowerSlot
{
    public TowerSlot(Vector2 position, GameObject slotView)
    {
        Position = position;
        SlotView = slotView;
    }

    public Vector2 Position { get; }
    public GameObject SlotView { get; }
    public TowerController Tower { get; private set; }
    public bool IsOccupied => Tower != null;

    public void SetTower(TowerController tower)
    {
        Tower = tower;

        if (SlotView != null)
        {
            SlotView.SetActive(tower == null);
        }
    }
}

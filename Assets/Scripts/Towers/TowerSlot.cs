using UnityEngine;

public class TowerSlot : MonoBehaviour
{
    [SerializeField] private Transform buildPoint;
    [SerializeField] private GameObject slotView;

    public Vector3 Position => buildPoint != null ? buildPoint.position : transform.position;
    public TowerController Tower { get; private set; }
    public bool IsOccupied => Tower != null;

    public void SetTower(TowerController tower)
    {
        Tower = tower;

        GameObject view = slotView != null ? slotView : gameObject;

        if (view != null)
        {
            view.SetActive(tower == null);
        }
    }
}

using UnityEngine;

public abstract class TowerAttackBehavior : MonoBehaviour
{
    protected TowerController tower;

    public virtual bool UsesTowerCooldown => true;

    public virtual void Initialize(TowerController towerController)
    {
        tower = towerController;
    }

    public virtual void Tick(float deltaTime)
    {
    }

    public virtual Transform SelectTarget(Transform defaultTarget)
    {
        return defaultTarget;
    }

    public abstract void Attack(Transform target);

    public virtual void OnDamageUpgraded(int amount)
    {
    }

    public virtual void OnFireIntervalReduced(float amount)
    {
    }

    public virtual void OnRangeIncreased(float amount)
    {
    }
}

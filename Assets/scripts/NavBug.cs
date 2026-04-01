using UnityEngine;

public class NavBug : Bug
{
    protected override void OnCollected()
    {
        base.OnCollected();
        GameManager.Instance.EnableGoalArrow();
    }
}
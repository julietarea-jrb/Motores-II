using UnityEngine;

public class SwipeData
{
    public Vector2 swipeDir;
    public float swipeForce;

    public SwipeData(Vector2 _swipeDir, float _swipeForce)
    {
        swipeDir = _swipeDir;
        swipeForce = _swipeForce;
    }
}
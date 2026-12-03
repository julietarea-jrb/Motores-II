using System;
using UnityEngine;

public class Barrier : MonoBehaviour, IFactoryProduct
{
    private Action<IFactoryProduct> _returnToPool;
    private Action _onReturned;

    public void OnCreated()
    {
        //se activa desde pool
    }

    public void SetReturnToPool(Action<IFactoryProduct> returnAction)
    {
        _returnToPool = returnAction;
    }

    public void SetOnReturned(Action callback)
    {
        _onReturned = callback;
    }

    public void Break()
    {
        _onReturned?.Invoke();
        _onReturned = null;

        if (_returnToPool != null)
        {
            _returnToPool.Invoke(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
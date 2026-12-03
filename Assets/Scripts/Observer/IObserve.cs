using UnityEngine;

public interface IObserve<T> 
{
    void OnNotify(T data);
}

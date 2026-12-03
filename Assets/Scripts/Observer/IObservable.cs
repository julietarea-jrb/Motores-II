using UnityEngine;

public interface IObservable<T> 
{
    void AddObserver(IObserve<T> data);
    void RemoveObserver(IObserve<T> observer);
}

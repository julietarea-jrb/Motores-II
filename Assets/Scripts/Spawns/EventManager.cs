using System;
using System.Collections.Generic;

public static class EventManager
{
    private static readonly Dictionary<Type, Action<object>> _eventDictionary = new Dictionary<Type, Action<object>>();
    private static readonly Dictionary<Delegate, Action<object>> _wrappers = new Dictionary<Delegate, Action<object>>();

    public static void Subscribe<T>(Action<T> listener) where T : struct
    {
        if (listener == null) return;

        if (_wrappers.ContainsKey(listener)) return;

        Action<object> wrapper = (evt) => listener((T)evt);
        _wrappers[listener] = wrapper;

        Type eventType = typeof(T);

        if (_eventDictionary.TryGetValue(eventType, out Action<object> existingAction))
        {
            _eventDictionary[eventType] = existingAction + wrapper;
        }
        else
        {
            _eventDictionary[eventType] = wrapper;
        }
    }

    public static void Unsubscribe<T>(Action<T> listener) where T : struct
    {
        if (listener == null) return;

        if (_wrappers.TryGetValue(listener, out Action<object> wrapper))
        {
            Type eventType = typeof(T);

            if (_eventDictionary.TryGetValue(eventType, out Action<object> existingAction))
            {
                existingAction -= wrapper;

                if (existingAction == null)
                {
                    _eventDictionary.Remove(eventType);
                }
                else
                {
                    _eventDictionary[eventType] = existingAction;
                }
            }

            _wrappers.Remove(listener);
        }
    }

    public static void Trigger<T>(T eventData) where T : struct
    {
        Type eventType = typeof(T);

        if (!_eventDictionary.TryGetValue(eventType, out Action<object> action))
            return;

        if (action == null)
            return;

        foreach (Action<object> listener in action.GetInvocationList())
        {
            try
            {
                listener.Invoke(eventData);
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogException(exception);
            }
        }
    }
}
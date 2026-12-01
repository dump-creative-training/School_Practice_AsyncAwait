using UnityEngine;

public class DummyResourceManager
{
    public static DummyResourceManager Instance { get; }

    public T Load<T>(string path) where T : class
    {
        return null;
    }
}

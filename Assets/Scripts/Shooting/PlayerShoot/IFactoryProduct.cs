
public interface IFactoryProduct
{
    void OnCreated();

    void SetReturnToPool(System.Action<IFactoryProduct> returnAction);
}

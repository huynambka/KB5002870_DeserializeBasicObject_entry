namespace Microsoft.Practices.ObjectBuilder2;

public interface ILifetimePolicy : IBuilderPolicy
{
	object GetValue();

	void SetValue(object newValue);

	void RemoveValue();
}

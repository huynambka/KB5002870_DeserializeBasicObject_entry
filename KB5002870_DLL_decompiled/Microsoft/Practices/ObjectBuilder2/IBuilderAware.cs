namespace Microsoft.Practices.ObjectBuilder2;

public interface IBuilderAware
{
	void OnBuiltUp(NamedTypeBuildKey buildKey);

	void OnTearingDown();
}

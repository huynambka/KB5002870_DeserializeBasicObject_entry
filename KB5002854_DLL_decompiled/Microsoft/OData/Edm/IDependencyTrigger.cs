namespace Microsoft.OData.Edm;

internal interface IDependencyTrigger
{
	HashSetInternal<IDependent> Dependents { get; }
}

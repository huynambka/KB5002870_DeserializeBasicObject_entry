namespace Microsoft.OData.Edm;

internal interface IDependent : IFlushCaches
{
	HashSetInternal<IDependencyTrigger> DependsOn { get; }
}

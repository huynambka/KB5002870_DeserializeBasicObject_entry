using System.Linq.Expressions;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal interface IServiceCallSite
{
	object Invoke(ServiceProvider provider);

	Expression Build(Expression provider);
}

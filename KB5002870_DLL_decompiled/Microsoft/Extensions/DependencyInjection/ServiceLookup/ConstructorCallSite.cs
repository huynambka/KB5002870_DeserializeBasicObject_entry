using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class ConstructorCallSite : IServiceCallSite
{
	private readonly ConstructorInfo _constructorInfo;

	private readonly IServiceCallSite[] _parameterCallSites;

	public ConstructorInfo Constructor => _constructorInfo;

	public ConstructorCallSite(ConstructorInfo constructorInfo, IServiceCallSite[] parameterCallSites)
	{
		_constructorInfo = constructorInfo;
		_parameterCallSites = parameterCallSites;
	}

	public object Invoke(ServiceProvider provider)
	{
		object[] array = new object[_parameterCallSites.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = _parameterCallSites[i].Invoke(provider);
		}
		try
		{
			return _constructorInfo.Invoke(array);
		}
		catch (Exception ex) when (ex.InnerException != null)
		{
			ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
			throw;
		}
	}

	public Expression Build(Expression provider)
	{
		ParameterInfo[] parameters = _constructorInfo.GetParameters();
		return Expression.New(_constructorInfo, _parameterCallSites.Select((IServiceCallSite callSite, int index) => Expression.Convert(callSite.Build(provider), parameters[index].ParameterType)));
	}
}

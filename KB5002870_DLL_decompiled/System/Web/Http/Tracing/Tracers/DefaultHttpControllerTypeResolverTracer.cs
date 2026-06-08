using System.Collections.Generic;
using System.Reflection;
using System.Web.Http.Dispatcher;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class DefaultHttpControllerTypeResolverTracer : DefaultHttpControllerTypeResolver, IDecorator<DefaultHttpControllerTypeResolver>
{
	private readonly DefaultHttpControllerTypeResolver _innerResolver;

	private readonly ITraceWriter _traceWriter;

	private readonly string _innerTypeName;

	public DefaultHttpControllerTypeResolver Inner => _innerResolver;

	protected internal override Predicate<Type> IsControllerTypePredicate => _innerResolver.IsControllerTypePredicate;

	public DefaultHttpControllerTypeResolverTracer(DefaultHttpControllerTypeResolver innerResolver, ITraceWriter traceWriter)
	{
		_innerResolver = innerResolver;
		_traceWriter = traceWriter;
		_innerTypeName = _innerResolver.GetType().Name;
		_innerResolver.SetGetTypesFunc(GetTypesAndTrace);
	}

	public override ICollection<Type> GetControllerTypes(IAssembliesResolver assembliesResolver)
	{
		ICollection<Type> result = null;
		_traceWriter.TraceBeginEnd(null, TraceCategories.ControllersCategory, TraceLevel.Debug, _innerTypeName, "GetControllerTypes", null, delegate
		{
			result = _innerResolver.GetControllerTypes(assembliesResolver);
		}, null, null);
		return result;
	}

	private Type[] GetTypesAndTrace(Assembly assembly)
	{
		try
		{
			return DefaultHttpControllerTypeResolver.GetTypes(assembly);
		}
		catch (Exception exception)
		{
			_traceWriter.Warn(null, TraceCategories.ControllersCategory, exception, SRResources.TraceHttpControllerTypeResolverError, assembly.FullName);
			throw;
		}
	}
}

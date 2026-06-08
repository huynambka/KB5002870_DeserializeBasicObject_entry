using System.Net.Http;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Dispatcher;

public class DefaultHttpControllerActivator : IHttpControllerActivator
{
	private Tuple<HttpControllerDescriptor, Func<IHttpController>> _fastCache;

	private object _cacheKey = new object();

	public IHttpController Create(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, Type controllerType)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (controllerDescriptor == null)
		{
			throw Error.ArgumentNull("controllerDescriptor");
		}
		if (controllerType == null)
		{
			throw Error.ArgumentNull("controllerType");
		}
		try
		{
			Func<IHttpController> activator;
			object value2;
			if (_fastCache == null)
			{
				IHttpController instanceOrActivator = GetInstanceOrActivator(request, controllerType, out activator);
				if (instanceOrActivator != null)
				{
					return instanceOrActivator;
				}
				Tuple<HttpControllerDescriptor, Func<IHttpController>> value = Tuple.Create(controllerDescriptor, activator);
				Interlocked.CompareExchange(ref _fastCache, value, null);
			}
			else if (_fastCache.Item1 == controllerDescriptor)
			{
				activator = _fastCache.Item2;
			}
			else if (controllerDescriptor.Properties.TryGetValue(_cacheKey, out value2))
			{
				activator = (Func<IHttpController>)value2;
			}
			else
			{
				IHttpController instanceOrActivator2 = GetInstanceOrActivator(request, controllerType, out activator);
				if (instanceOrActivator2 != null)
				{
					return instanceOrActivator2;
				}
				controllerDescriptor.Properties.TryAdd(_cacheKey, activator);
			}
			return activator();
		}
		catch (Exception innerException)
		{
			throw Error.InvalidOperation(innerException, SRResources.DefaultControllerFactory_ErrorCreatingController, controllerType.Name);
		}
	}

	private static IHttpController GetInstanceOrActivator(HttpRequestMessage request, Type controllerType, out Func<IHttpController> activator)
	{
		IHttpController httpController = (IHttpController)request.GetDependencyScope().GetService(controllerType);
		if (httpController != null)
		{
			activator = null;
			return httpController;
		}
		activator = TypeActivator.Create<IHttpController>(controllerType);
		return null;
	}
}

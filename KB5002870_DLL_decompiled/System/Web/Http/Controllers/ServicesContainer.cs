using System.Collections.Generic;
using System.Linq;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers;

public abstract class ServicesContainer : IDisposable
{
	internal readonly Lazy<IExceptionLogger> ExceptionServicesLogger;

	internal readonly Lazy<IExceptionHandler> ExceptionServicesHandler;

	protected ServicesContainer()
	{
		ExceptionServicesLogger = new Lazy<IExceptionLogger>(CreateExceptionServicesLogger);
		ExceptionServicesHandler = new Lazy<IExceptionHandler>(CreateExceptionServicesHandler);
	}

	public abstract object GetService(Type serviceType);

	public abstract IEnumerable<object> GetServices(Type serviceType);

	protected abstract List<object> GetServiceInstances(Type serviceType);

	protected virtual void ResetCache(Type serviceType)
	{
	}

	public abstract bool IsSingleService(Type serviceType);

	public void Add(Type serviceType, object service)
	{
		Insert(serviceType, int.MaxValue, service);
	}

	public void AddRange(Type serviceType, IEnumerable<object> services)
	{
		InsertRange(serviceType, int.MaxValue, services);
	}

	public virtual void Clear(Type serviceType)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (IsSingleService(serviceType))
		{
			ClearSingle(serviceType);
		}
		else
		{
			ClearMultiple(serviceType);
		}
		ResetCache(serviceType);
	}

	protected abstract void ClearSingle(Type serviceType);

	protected virtual void ClearMultiple(Type serviceType)
	{
		List<object> serviceInstances = GetServiceInstances(serviceType);
		serviceInstances.Clear();
	}

	public int FindIndex(Type serviceType, Predicate<object> match)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (match == null)
		{
			throw Error.ArgumentNull("match");
		}
		List<object> serviceInstances = GetServiceInstances(serviceType);
		return serviceInstances.FindIndex(match);
	}

	public void Insert(Type serviceType, int index, object service)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (service == null)
		{
			throw Error.ArgumentNull("service");
		}
		if (!serviceType.IsAssignableFrom(service.GetType()))
		{
			throw Error.Argument("service", SRResources.Common_TypeMustDriveFromType, service.GetType().Name, serviceType.Name);
		}
		List<object> serviceInstances = GetServiceInstances(serviceType);
		if (index == int.MaxValue)
		{
			index = serviceInstances.Count;
		}
		serviceInstances.Insert(index, service);
		ResetCache(serviceType);
	}

	public void InsertRange(Type serviceType, int index, IEnumerable<object> services)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (services == null)
		{
			throw Error.ArgumentNull("services");
		}
		object[] array = services.Where((object svc) => svc != null).ToArray();
		object obj = array.FirstOrDefault((object svc) => !serviceType.IsAssignableFrom(svc.GetType()));
		if (obj != null)
		{
			throw Error.Argument("services", SRResources.Common_TypeMustDriveFromType, obj.GetType().Name, serviceType.Name);
		}
		List<object> serviceInstances = GetServiceInstances(serviceType);
		if (index == int.MaxValue)
		{
			index = serviceInstances.Count;
		}
		serviceInstances.InsertRange(index, array);
		ResetCache(serviceType);
	}

	public bool Remove(Type serviceType, object service)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (service == null)
		{
			throw Error.ArgumentNull("service");
		}
		List<object> serviceInstances = GetServiceInstances(serviceType);
		bool result = serviceInstances.Remove(service);
		ResetCache(serviceType);
		return result;
	}

	public int RemoveAll(Type serviceType, Predicate<object> match)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (match == null)
		{
			throw Error.ArgumentNull("match");
		}
		List<object> serviceInstances = GetServiceInstances(serviceType);
		int result = serviceInstances.RemoveAll(match);
		ResetCache(serviceType);
		return result;
	}

	public void RemoveAt(Type serviceType, int index)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		List<object> serviceInstances = GetServiceInstances(serviceType);
		serviceInstances.RemoveAt(index);
		ResetCache(serviceType);
	}

	public void Replace(Type serviceType, object service)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (service != null && !serviceType.IsAssignableFrom(service.GetType()))
		{
			throw Error.Argument("service", SRResources.Common_TypeMustDriveFromType, service.GetType().Name, serviceType.Name);
		}
		if (IsSingleService(serviceType))
		{
			ReplaceSingle(serviceType, service);
		}
		else
		{
			ReplaceMultiple(serviceType, service);
		}
		ResetCache(serviceType);
	}

	protected abstract void ReplaceSingle(Type serviceType, object service);

	protected virtual void ReplaceMultiple(Type serviceType, object service)
	{
		RemoveAll(serviceType, (object _) => true);
		Insert(serviceType, 0, service);
	}

	public void ReplaceRange(Type serviceType, IEnumerable<object> services)
	{
		if (services == null)
		{
			throw Error.ArgumentNull("services");
		}
		RemoveAll(serviceType, (object _) => true);
		InsertRange(serviceType, 0, services);
	}

	public virtual void Dispose()
	{
	}

	private IExceptionLogger CreateExceptionServicesLogger()
	{
		return ExceptionServices.CreateLogger(this);
	}

	private IExceptionHandler CreateExceptionServicesHandler()
	{
		return ExceptionServices.CreateHandler(this);
	}
}

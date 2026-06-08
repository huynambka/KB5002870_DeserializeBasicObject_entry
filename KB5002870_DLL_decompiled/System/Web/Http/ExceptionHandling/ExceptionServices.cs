using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.ExceptionHandling;

public static class ExceptionServices
{
	public static IExceptionLogger GetLogger(HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		ServicesContainer services = configuration.Services;
		return GetLogger(services);
	}

	public static IExceptionLogger GetLogger(ServicesContainer services)
	{
		if (services == null)
		{
			throw new ArgumentNullException("services");
		}
		Lazy<IExceptionLogger> exceptionServicesLogger = services.ExceptionServicesLogger;
		return exceptionServicesLogger.Value;
	}

	internal static IExceptionLogger CreateLogger(ServicesContainer services)
	{
		IEnumerable<IExceptionLogger> exceptionLoggers = services.GetExceptionLoggers();
		return new CompositeExceptionLogger(exceptionLoggers);
	}

	public static IExceptionHandler GetHandler(HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		ServicesContainer services = configuration.Services;
		return GetHandler(services);
	}

	public static IExceptionHandler GetHandler(ServicesContainer services)
	{
		if (services == null)
		{
			throw new ArgumentNullException("services");
		}
		Lazy<IExceptionHandler> exceptionServicesHandler = services.ExceptionServicesHandler;
		return exceptionServicesHandler.Value;
	}

	internal static IExceptionHandler CreateHandler(ServicesContainer services)
	{
		IExceptionHandler innerHandler = services.GetExceptionHandler() ?? new EmptyExceptionHandler();
		return new LastChanceExceptionHandler(innerHandler);
	}
}

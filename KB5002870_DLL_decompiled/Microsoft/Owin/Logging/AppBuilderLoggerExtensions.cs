using System;
using System.Diagnostics;
using Owin;

namespace Microsoft.Owin.Logging;

public static class AppBuilderLoggerExtensions
{
	private class WrapLoggerFactory : ILoggerFactory
	{
		private readonly Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>> _create;

		public WrapLoggerFactory(Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>> create)
		{
			if (create == null)
			{
				throw new ArgumentNullException("create");
			}
			_create = create;
		}

		public ILogger Create(string name)
		{
			return new WrappingLogger(_create(name));
		}
	}

	private class WrappingLogger : ILogger
	{
		private readonly Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool> _write;

		public WrappingLogger(Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool> write)
		{
			if (write == null)
			{
				throw new ArgumentNullException("write");
			}
			_write = write;
		}

		public bool WriteCore(TraceEventType eventType, int eventId, object state, Exception exception, Func<object, Exception, string> message)
		{
			return _write(eventType, eventId, state, exception, message);
		}
	}

	public static void SetLoggerFactory(this IAppBuilder app, ILoggerFactory loggerFactory)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		app.Properties["server.LoggerFactory"] = (Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>>)((string name) => loggerFactory.Create(name).WriteCore);
	}

	public static ILoggerFactory GetLoggerFactory(this IAppBuilder app)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (app.Properties.TryGetValue("server.LoggerFactory", out var value) && value is Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>> create)
		{
			return new WrapLoggerFactory(create);
		}
		return null;
	}

	public static ILogger CreateLogger(this IAppBuilder app, string name)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		return (app.GetLoggerFactory() ?? LoggerFactory.Default).Create(name);
	}

	public static ILogger CreateLogger(this IAppBuilder app, Type component)
	{
		if (component == null)
		{
			throw new ArgumentNullException("component");
		}
		return app.CreateLogger(component.FullName);
	}

	public static ILogger CreateLogger<TType>(this IAppBuilder app)
	{
		return app.CreateLogger(typeof(TType));
	}
}

using System;
using System.Web;

namespace Microsoft.Office.Web.Common.IoC.HttpHandler;

public class InjectionHttpModule : IHttpModule
{
	public void Dispose()
	{
	}

	public void Init(HttpApplication context)
	{
		context.PreRequestHandlerExecute += ContextOnPreRequestHandlerExecute;
	}

	private static void ContextOnPreRequestHandlerExecute(object sender, EventArgs eventArgs)
	{
		(HttpContext.Current.Handler as IInjectionWrapper)?.Initialize(ContainerInitializer.Container);
	}
}

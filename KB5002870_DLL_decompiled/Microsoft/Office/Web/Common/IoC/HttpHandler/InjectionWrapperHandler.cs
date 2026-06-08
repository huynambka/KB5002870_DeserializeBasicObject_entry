using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Office.Web.Common.IoC.HttpHandler;

public class InjectionWrapperHandler<T> : HttpTaskAsyncHandler, IInjectionWrapper where T : HttpTaskAsyncHandler
{
	private T httpHandler;

	public override bool IsReusable => false;

	public void Initialize(IContainer container)
	{
		httpHandler = container.Resolve<T>();
	}

	public override Task ProcessRequestAsync(HttpContext context)
	{
		return httpHandler.ProcessRequestAsync(context);
	}
}

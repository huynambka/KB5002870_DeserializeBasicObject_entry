using System.Web.Http;
using System.Web.Http.Filters;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

internal class DelveApiExceptionFilterAttribute : ExceptionFilterAttribute
{
	public override void OnException(HttpActionExecutedContext context)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		throw new HttpResponseException(context.Request.CreateExceptionResponseMessage(context.Exception));
	}
}

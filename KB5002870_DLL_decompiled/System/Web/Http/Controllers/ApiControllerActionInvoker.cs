using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers;

public class ApiControllerActionInvoker : IHttpActionInvoker
{
	public virtual Task<HttpResponseMessage> InvokeActionAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		return InvokeActionAsyncCore(actionContext, cancellationToken);
	}

	private static async Task<HttpResponseMessage> InvokeActionAsyncCore(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		HttpActionDescriptor actionDescriptor = actionContext.ActionDescriptor;
		HttpControllerContext controllerContext = actionContext.ControllerContext;
		try
		{
			object result = await actionDescriptor.ExecuteAsync(controllerContext, actionContext.ActionArguments, cancellationToken);
			bool isDeclaredTypeActionResult = typeof(IHttpActionResult).IsAssignableFrom(actionDescriptor.ReturnType);
			if (result == null && isDeclaredTypeActionResult)
			{
				throw Error.InvalidOperation(SRResources.ApiControllerActionInvoker_NullHttpActionResult);
			}
			if (isDeclaredTypeActionResult || actionDescriptor.ReturnType == typeof(object))
			{
				IHttpActionResult actionResult = result as IHttpActionResult;
				if (actionResult == null && isDeclaredTypeActionResult)
				{
					throw Error.InvalidOperation(SRResources.ApiControllerActionInvoker_InvalidHttpActionResult, result.GetType());
				}
				if (actionResult != null)
				{
					HttpResponseMessage response = await actionResult.ExecuteAsync(cancellationToken);
					if (response == null)
					{
						throw Error.InvalidOperation(SRResources.ResponseMessageResultConverter_NullHttpResponseMessage);
					}
					response.EnsureResponseHasRequest(actionContext.Request);
					return response;
				}
			}
			return actionDescriptor.ResultConverter.Convert(controllerContext, result);
		}
		catch (HttpResponseException ex)
		{
			HttpResponseMessage response2 = ex.Response;
			response2.EnsureResponseHasRequest(actionContext.Request);
			return response2;
		}
	}
}

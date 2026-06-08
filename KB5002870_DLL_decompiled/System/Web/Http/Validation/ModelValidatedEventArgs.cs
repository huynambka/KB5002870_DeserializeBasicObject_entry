using System.Web.Http.Controllers;

namespace System.Web.Http.Validation;

public sealed class ModelValidatedEventArgs : EventArgs
{
	public HttpActionContext ActionContext { get; private set; }

	public ModelValidationNode ParentNode { get; private set; }

	public ModelValidatedEventArgs(HttpActionContext actionContext, ModelValidationNode parentNode)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		ActionContext = actionContext;
		ParentNode = parentNode;
	}
}

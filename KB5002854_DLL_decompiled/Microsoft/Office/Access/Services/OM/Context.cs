using System;
using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.OM;

internal class Context
{
	public Application Application { get; private set; }

	public CurrentUser User { get; private set; }

	public RequestContext RequestContext { get; private set; }

	public Context(RequestContext requestContext)
	{
		if (requestContext == null)
		{
			throw new ArgumentNullException("requestContext");
		}
		RequestContext = requestContext;
		Application = ((requestContext.RequestApplication != null) ? new Application(requestContext.RequestApplication) : null);
		User = ((requestContext.RequestUser != null) ? new CurrentUser(requestContext.RequestUser) : null);
	}
}

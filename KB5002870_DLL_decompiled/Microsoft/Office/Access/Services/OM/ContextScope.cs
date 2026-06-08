using System;

namespace Microsoft.Office.Access.Services.OM;

internal class ContextScope : MandatoryDisposeObject
{
	[ThreadStatic]
	private static Context s_context;

	public static Context Current => s_context;

	public ContextScope(RequestContext requestContext)
	{
		if (s_context != null)
		{
			throw new InvalidOperationException("Cannot nest ContextScope scopes.");
		}
		s_context = new Context(requestContext);
	}

	protected override void Dispose(bool disposing)
	{
		s_context = null;
		base.Dispose(disposing);
	}
}

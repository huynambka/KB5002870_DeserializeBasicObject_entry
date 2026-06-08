using System;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class UIException : ApplicationException
{
	public UIException(string msg)
		: this(msg, null)
	{
	}

	public UIException(string msg, Exception e)
		: base(msg, e)
	{
	}
}

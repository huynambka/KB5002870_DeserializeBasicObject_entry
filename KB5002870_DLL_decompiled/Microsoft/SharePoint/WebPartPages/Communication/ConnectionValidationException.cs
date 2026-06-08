using System;
using System.Runtime.Serialization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Serializable]
internal class ConnectionValidationException : WebPartPageUserException
{
	internal System.Web.UI.WebControls.WebParts.WebPart Part;

	internal bool DisableMenus;

	public ConnectionValidationException()
	{
	}

	public ConnectionValidationException(string message)
		: base(message)
	{
	}

	public ConnectionValidationException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ConnectionValidationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal ConnectionValidationException(System.Web.UI.WebControls.WebParts.WebPart part, string message, bool disableMenus)
		: base(message)
	{
		Part = part;
		DisableMenus = disableMenus;
	}
}

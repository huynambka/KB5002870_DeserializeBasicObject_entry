using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[Serializable]
public class WebSiteException : Exception
{
	public WebSiteException()
	{
	}

	public WebSiteException(string message)
		: base(message)
	{
	}

	public WebSiteException(string message, Exception exception)
		: base(message, exception)
	{
	}

	protected WebSiteException(SerializationInfo serInfo, StreamingContext context)
		: base(serInfo, context)
	{
	}
}

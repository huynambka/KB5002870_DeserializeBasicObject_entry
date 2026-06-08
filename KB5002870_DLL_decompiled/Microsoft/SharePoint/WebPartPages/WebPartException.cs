using System;
using System.Runtime.Serialization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class WebPartException : WebPartPageUserException
{
	private string _webPartTypeName;

	internal string WebPartTypeName => _webPartTypeName;

	internal WebPartException(System.Web.UI.WebControls.WebParts.WebPart part, string message)
		: base(message)
	{
		SetPartInformation(part);
	}

	internal WebPartException(System.Web.UI.WebControls.WebParts.WebPart part, string message, Exception innerException)
		: base(message, innerException)
	{
		SetPartInformation(part);
	}

	protected WebPartException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	private void SetPartInformation(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (!part.IsStatic)
		{
			Type type = part.GetType();
			if (null != type)
			{
				_webPartTypeName = type.Name;
			}
		}
	}
}

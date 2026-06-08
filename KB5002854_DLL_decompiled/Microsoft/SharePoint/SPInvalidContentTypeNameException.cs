using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint;

[Serializable]
internal class SPInvalidContentTypeNameException : SPException
{
	public SPInvalidContentTypeNameException(string ctName)
		: base(SPResource.GetString("InvalidContentTypeName", ctName))
	{
	}

	protected SPInvalidContentTypeNameException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}

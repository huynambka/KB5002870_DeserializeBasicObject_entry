using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class AppUnauthorizedException : AccessServerMessageIdException
{
	internal AppUnauthorizedException(string authUrl)
		: base(AccessServerMessageId.ExternalData_SourceAccessDenied, null, new KeyValuePair<string, string>[1]
		{
			new KeyValuePair<string, string>("authUrl", authUrl)
		})
	{
	}

	protected AppUnauthorizedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}

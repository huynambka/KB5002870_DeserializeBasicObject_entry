using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InvalidAccountException : Exception
{
	internal InvalidAccountException()
		: base(StringResourceManager.GetString(LocStringId.SecureSearchServiceAccountException))
	{
	}

	private InvalidAccountException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}

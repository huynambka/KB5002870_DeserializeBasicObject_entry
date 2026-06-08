using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server.KeyManagement;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class InvalidMasterKeyException : SecureStoreServiceException
{
	public InvalidMasterKeyException()
	{
	}

	public InvalidMasterKeyException(string message)
		: base(message)
	{
	}

	public InvalidMasterKeyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private InvalidMasterKeyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}

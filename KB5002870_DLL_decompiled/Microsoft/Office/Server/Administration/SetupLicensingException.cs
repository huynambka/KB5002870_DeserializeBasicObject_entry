using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SetupLicensingException : Exception
{
	public SetupLicensingException()
	{
	}

	public SetupLicensingException(string message)
		: base(message)
	{
	}

	public SetupLicensingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SetupLicensingException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}

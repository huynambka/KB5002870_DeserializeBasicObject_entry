using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPFieldValidationException : SPException
{
	protected SPFieldValidationException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}

	public SPFieldValidationException()
	{
	}

	public SPFieldValidationException(string message)
		: base(message)
	{
	}

	public SPFieldValidationException(string message, int errorCode)
		: base(message)
	{
		base.HResult = errorCode;
	}

	public SPFieldValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}

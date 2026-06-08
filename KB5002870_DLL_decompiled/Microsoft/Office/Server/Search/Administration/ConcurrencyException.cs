using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class ConcurrencyException : Exception
{
	internal ConcurrencyException()
	{
	}

	internal ConcurrencyException(string message)
		: this(message, null)
	{
	}

	internal ConcurrencyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ConcurrencyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}

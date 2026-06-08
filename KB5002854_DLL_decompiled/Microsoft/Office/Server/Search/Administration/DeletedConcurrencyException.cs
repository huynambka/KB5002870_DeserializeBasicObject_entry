using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class DeletedConcurrencyException : ConcurrencyException
{
	internal DeletedConcurrencyException(string message)
		: this(message, null)
	{
	}

	internal DeletedConcurrencyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private DeletedConcurrencyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}

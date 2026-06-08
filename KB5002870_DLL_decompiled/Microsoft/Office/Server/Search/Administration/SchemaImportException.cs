using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SchemaImportException : SchemaException, ISerializable
{
	private readonly IList<string> errors = new List<string>();

	public SchemaImportException(IEnumerable<string> errors)
		: this(errors, null)
	{
	}

	public SchemaImportException(IEnumerable<string> errors, Exception innerException)
		: base(ListsToMessage(errors), innerException)
	{
	}

	private static string ListsToMessage(IEnumerable<string> errors)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(StringResourceManager.GetString(LocStringId.Import_Errors));
		foreach (string error in errors)
		{
			stringBuilder.Append("*  ").AppendLine(error);
		}
		return stringBuilder.ToString();
	}

	private SchemaImportException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		errors = (List<string>)info.GetValue("errors", typeof(List<string>));
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("errors", errors);
		base.GetObjectData(info, context);
	}

	public IEnumerable<string> Errors()
	{
		return errors;
	}
}

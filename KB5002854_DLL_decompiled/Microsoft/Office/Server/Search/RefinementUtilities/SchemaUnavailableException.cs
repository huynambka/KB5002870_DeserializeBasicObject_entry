using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
public class SchemaUnavailableException : Exception
{
	public SchemaUnavailableException()
	{
	}

	public SchemaUnavailableException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	public SchemaUnavailableException(string message)
		: base(message)
	{
	}

	protected SchemaUnavailableException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}

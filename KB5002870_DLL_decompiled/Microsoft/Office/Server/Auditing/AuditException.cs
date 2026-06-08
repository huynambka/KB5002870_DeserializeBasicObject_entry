using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Auditing;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AuditException : Exception
{
	public AuditException()
	{
	}

	public AuditException(string message)
		: base(message)
	{
	}

	public AuditException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected AuditException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}

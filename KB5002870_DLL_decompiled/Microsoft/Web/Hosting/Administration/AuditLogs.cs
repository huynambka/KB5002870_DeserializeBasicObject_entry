using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract]
public class AuditLogs : List<AuditLog>
{
	public AuditLogs()
	{
	}

	public AuditLogs(List<AuditLog> auditLogs)
		: base((IEnumerable<AuditLog>)auditLogs)
	{
	}
}

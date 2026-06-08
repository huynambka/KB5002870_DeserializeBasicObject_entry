using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CEB RID: 3307
	[CollectionDataContract]
	public class AuditLogs : List<AuditLog>
	{
		// Token: 0x06008DF0 RID: 36336 RVA: 0x003E1BD3 File Offset: 0x003DFDD3
		public AuditLogs()
		{
		}

		// Token: 0x06008DF1 RID: 36337 RVA: 0x003E1BDB File Offset: 0x003DFDDB
		public AuditLogs(List<AuditLog> auditLogs)
			: base(auditLogs)
		{
		}
	}
}

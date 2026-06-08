using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DC5 RID: 11717
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class DataSourceControlDisabledException : SPException
	{
		// Token: 0x0601C698 RID: 116376 RVA: 0x009B1FD4 File Offset: 0x009B01D4
		public DataSourceControlDisabledException()
		{
		}

		// Token: 0x0601C699 RID: 116377 RVA: 0x009B1FDC File Offset: 0x009B01DC
		public DataSourceControlDisabledException(string s)
			: base(s)
		{
		}

		// Token: 0x0601C69A RID: 116378 RVA: 0x009B1FE5 File Offset: 0x009B01E5
		public DataSourceControlDisabledException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0601C69B RID: 116379 RVA: 0x009B1FEF File Offset: 0x009B01EF
		public DataSourceControlDisabledException(string s, Exception inner)
			: base(s, inner)
		{
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009ED RID: 2541
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebInfoCollection : IEnumerable<SPWebInfo>, IEnumerable
	{
		// Token: 0x06006A4C RID: 27212 RVA: 0x00321D54 File Offset: 0x0031FF54
		internal SPWebInfoCollection(SPWebQuery query)
		{
			this.m_query = query;
		}

		// Token: 0x06006A4D RID: 27213 RVA: 0x00321D63 File Offset: 0x0031FF63
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPWebInfo> GetEnumerator()
		{
			return new SPWebInfoEnumerator(this.m_query);
		}

		// Token: 0x06006A4E RID: 27214 RVA: 0x00321D70 File Offset: 0x0031FF70
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04003EDF RID: 16095
		private SPWebQuery m_query;
	}
}

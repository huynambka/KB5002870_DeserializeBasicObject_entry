using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002047 RID: 8263
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPEmailHeader
	{
		// Token: 0x17006196 RID: 24982
		// (get) Token: 0x06014560 RID: 83296 RVA: 0x007DEB1C File Offset: 0x007DCD1C
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17006197 RID: 24983
		// (get) Token: 0x06014561 RID: 83297 RVA: 0x007DEB24 File Offset: 0x007DCD24
		public string Value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x06014562 RID: 83298 RVA: 0x007DEB2C File Offset: 0x007DCD2C
		internal SPEmailHeader(string name, string val)
		{
			this.m_Name = name;
			this.m_Value = val;
		}

		// Token: 0x0400D4F2 RID: 54514
		private string m_Name;

		// Token: 0x0400D4F3 RID: 54515
		private string m_Value;
	}
}

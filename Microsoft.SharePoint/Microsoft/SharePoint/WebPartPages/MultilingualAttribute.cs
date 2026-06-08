using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E9A RID: 11930
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class MultilingualAttribute : Attribute
	{
		// Token: 0x0601CDBF RID: 118207 RVA: 0x009DB967 File Offset: 0x009D9B67
		public MultilingualAttribute()
		{
			this.m_multilingual = true;
		}

		// Token: 0x1700959B RID: 38299
		// (get) Token: 0x0601CDC0 RID: 118208 RVA: 0x009DB976 File Offset: 0x009D9B76
		// (set) Token: 0x0601CDC1 RID: 118209 RVA: 0x009DB97E File Offset: 0x009D9B7E
		public bool Multilingual
		{
			get
			{
				return this.m_multilingual;
			}
			set
			{
				this.m_multilingual = value;
			}
		}

		// Token: 0x04018078 RID: 98424
		private bool m_multilingual;
	}
}

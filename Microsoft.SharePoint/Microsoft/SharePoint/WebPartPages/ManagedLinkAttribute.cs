using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E79 RID: 11897
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ManagedLinkAttribute : Attribute
	{
		// Token: 0x0601CCA7 RID: 117927 RVA: 0x009D3DB0 File Offset: 0x009D1FB0
		public ManagedLinkAttribute()
		{
			this.m_fixup = true;
			this.m_convertServerLinksToRelative = true;
		}

		// Token: 0x17009562 RID: 38242
		// (get) Token: 0x0601CCA8 RID: 117928 RVA: 0x009D3DC6 File Offset: 0x009D1FC6
		// (set) Token: 0x0601CCA9 RID: 117929 RVA: 0x009D3DCE File Offset: 0x009D1FCE
		public bool Fixup
		{
			get
			{
				return this.m_fixup;
			}
			set
			{
				this.m_fixup = value;
			}
		}

		// Token: 0x17009563 RID: 38243
		// (get) Token: 0x0601CCAA RID: 117930 RVA: 0x009D3DD7 File Offset: 0x009D1FD7
		// (set) Token: 0x0601CCAB RID: 117931 RVA: 0x009D3DDF File Offset: 0x009D1FDF
		public bool ConvertServerLinksToRelative
		{
			get
			{
				return this.m_convertServerLinksToRelative;
			}
			set
			{
				this.m_convertServerLinksToRelative = value;
			}
		}

		// Token: 0x04017FE8 RID: 98280
		private bool m_fixup;

		// Token: 0x04017FE9 RID: 98281
		private bool m_convertServerLinksToRelative;
	}
}

using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200222F RID: 8751
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class MdsCompliantAttribute : Attribute
	{
		// Token: 0x060157A1 RID: 87969 RVA: 0x00840C88 File Offset: 0x0083EE88
		public MdsCompliantAttribute()
		{
		}

		// Token: 0x060157A2 RID: 87970 RVA: 0x00840C90 File Offset: 0x0083EE90
		public MdsCompliantAttribute(bool isCompliant)
		{
			this.isCompliant = isCompliant;
		}

		// Token: 0x17006609 RID: 26121
		// (get) Token: 0x060157A3 RID: 87971 RVA: 0x00840C9F File Offset: 0x0083EE9F
		// (set) Token: 0x060157A4 RID: 87972 RVA: 0x00840CA7 File Offset: 0x0083EEA7
		public bool IsCompliant
		{
			get
			{
				return this.isCompliant;
			}
			set
			{
				this.isCompliant = value;
			}
		}

		// Token: 0x0400DE66 RID: 56934
		private bool isCompliant;
	}
}

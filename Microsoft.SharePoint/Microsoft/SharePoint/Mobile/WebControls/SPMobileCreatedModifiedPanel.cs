using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200259F RID: 9631
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCreatedModifiedPanel : SPMobileComponent
	{
		// Token: 0x170070ED RID: 28909
		// (get) Token: 0x060178A4 RID: 96420 RVA: 0x008F6D27 File Offset: 0x008F4F27
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.CreatedFieldExists || this.ModifiedFieldExists;
			}
		}

		// Token: 0x170070EE RID: 28910
		// (get) Token: 0x060178A5 RID: 96421 RVA: 0x008F6D39 File Offset: 0x008F4F39
		private bool CreatedFieldExists
		{
			get
			{
				return this.ListItem != null && (this.ListItem.Fields.ContainsField("Created") || this.ListItem.Fields.ContainsField("Author"));
			}
		}

		// Token: 0x170070EF RID: 28911
		// (get) Token: 0x060178A6 RID: 96422 RVA: 0x008F6D73 File Offset: 0x008F4F73
		private bool ModifiedFieldExists
		{
			get
			{
				return this.ListItem != null && (this.ListItem.Fields.ContainsField("Modified") || this.ListItem.Fields.ContainsField("Editor"));
			}
		}
	}
}

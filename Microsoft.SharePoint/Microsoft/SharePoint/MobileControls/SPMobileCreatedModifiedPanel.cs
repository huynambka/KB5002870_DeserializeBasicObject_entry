using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002647 RID: 9799
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCreatedModifiedPanel : SPMobileComponent
	{
		// Token: 0x170072B3 RID: 29363
		// (get) Token: 0x06017C8A RID: 97418 RVA: 0x00905393 File Offset: 0x00903593
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.CreatedFieldExists || this.ModifiedFieldExists;
			}
		}

		// Token: 0x170072B4 RID: 29364
		// (get) Token: 0x06017C8B RID: 97419 RVA: 0x009053A5 File Offset: 0x009035A5
		private bool CreatedFieldExists
		{
			get
			{
				return this.ListItem != null && (this.ListItem.Fields.ContainsField("Created") || this.ListItem.Fields.ContainsField("Author"));
			}
		}

		// Token: 0x170072B5 RID: 29365
		// (get) Token: 0x06017C8C RID: 97420 RVA: 0x009053DF File Offset: 0x009035DF
		private bool ModifiedFieldExists
		{
			get
			{
				return this.ListItem != null && (this.ListItem.Fields.ContainsField("Modified") || this.ListItem.Fields.ContainsField("Editor"));
			}
		}
	}
}

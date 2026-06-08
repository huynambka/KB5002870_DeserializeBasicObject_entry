using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002377 RID: 9079
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WikiPageHistoryButton : FormButton
	{
		// Token: 0x170069F2 RID: 27122
		// (get) Token: 0x06016331 RID: 90929 RVA: 0x008822FC File Offset: 0x008804FC
		// (set) Token: 0x06016332 RID: 90930 RVA: 0x00882335 File Offset: 0x00880535
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.List != null && base.List.EnableVersioning && base.ListItem != null && !base.ItemContext.FormContext.IsFolder && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06016333 RID: 90931 RVA: 0x00882340 File Offset: 0x00880540
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.NavigateUrl))
				{
					base.NavigateUrl = string.Concat(new string[]
					{
						base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/VersionDiff.aspx"),
						"?List=",
						base.ListIdForUrlKeyValue,
						"&ID=",
						SPHttpUtility.UrlKeyValueEncode(Convert.ToString(base.ItemId, CultureInfo.InvariantCulture))
					});
				}
				base.PermissionContext = PermissionContext.CurrentItem;
				if (base.Permissions == SPBasePermissions.EmptyMask)
				{
					base.Permissions = SPBasePermissions.ViewVersions;
				}
			}
		}
	}
}

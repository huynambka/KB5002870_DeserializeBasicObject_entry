using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023F4 RID: 9204
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class VersionDiffDescription : FormComponent
	{
		// Token: 0x17006C57 RID: 27735
		// (get) Token: 0x060169A0 RID: 92576 RVA: 0x008A3A6E File Offset: 0x008A1C6E
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060169A1 RID: 92577 RVA: 0x008A3A74 File Offset: 0x008A1C74
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			HttpContext httpRequestContext = base.ItemContext.HttpRequestContext;
			if (base.List == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			if (this.ListItem.ID == 0)
			{
				throw new SPException(SPResource.GetString("ItemGone", new object[0]));
			}
			int num = -1;
			int num2 = -1;
			if (base.List.EnableVersioning)
			{
				int? num3 = SPRequestParameterUtility.TryGetValue<int?>(httpRequestContext.Request, "VersionNo");
				if (num3 != null)
				{
					num = num3.Value;
				}
				if ((num3 == null || num < 0) && this.ListItem != null)
				{
					num = (int)this.ListItem["_UIVersion"];
				}
				SPListItemVersionCollection versions = this.ListItem.Versions;
				num3 = SPRequestParameterUtility.TryGetValue<int?>(httpRequestContext.Request, "ComparedVersionNo");
				if (num3 != null)
				{
					num2 = num3.Value;
				}
				if (num2 < 0 || num3 == null)
				{
					if (versions.Count == 1)
					{
						num2 = num;
					}
					else
					{
						num2 = versions[1].VersionId;
					}
				}
				if (num >= 0 && num2 >= 0)
				{
					SPListItemVersion versionFromID = versions.GetVersionFromID(num);
					SPListItemVersion versionFromID2 = versions.GetVersionFromID(num2);
					if (versionFromID != null && versionFromID2 != null)
					{
						output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffDescription", new object[] { versionFromID.VersionLabel, versionFromID2.VersionLabel })));
					}
				}
			}
		}
	}
}

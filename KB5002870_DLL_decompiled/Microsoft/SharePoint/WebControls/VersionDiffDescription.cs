using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class VersionDiffDescription : FormComponent
{
	public override bool ComponentRequiresPostback => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		HttpContext httpRequestContext = base.ItemContext.HttpRequestContext;
		if (base.List == null)
		{
			throw new SPException(SPResource.GetString("ListGone"));
		}
		if (ListItem.ID == 0)
		{
			throw new SPException(SPResource.GetString("ItemGone"));
		}
		int num = -1;
		int num2 = -1;
		if (!base.List.EnableVersioning)
		{
			return;
		}
		int? num3 = SPRequestParameterUtility.TryGetValue<int?>(httpRequestContext.Request, "VersionNo");
		if (num3.HasValue)
		{
			num = num3.Value;
		}
		if ((!num3.HasValue || num < 0) && ListItem != null)
		{
			num = (int)ListItem["_UIVersion"];
		}
		SPListItemVersionCollection versions = ListItem.Versions;
		num3 = SPRequestParameterUtility.TryGetValue<int?>(httpRequestContext.Request, "ComparedVersionNo");
		if (num3.HasValue)
		{
			num2 = num3.Value;
		}
		if (num2 < 0 || !num3.HasValue)
		{
			num2 = ((versions.Count != 1) ? versions[1].VersionId : num);
		}
		if (num >= 0 && num2 >= 0)
		{
			SPListItemVersion versionFromID = versions.GetVersionFromID(num);
			SPListItemVersion versionFromID2 = versions.GetVersionFromID(num2);
			if (versionFromID != null && versionFromID2 != null)
			{
				output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffDescription", versionFromID.VersionLabel, versionFromID2.VersionLabel)));
			}
		}
	}
}

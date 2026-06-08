using System;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListSettingsPage : LayoutsPageBase
{
	protected SPList spList;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected bool CheckIfListHasUniqueFields()
	{
		return UserRoles.CheckIfListHasUniqueFields(spList);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		ListPageBase.ThrowIfNoListQueryString();
		spList = contextWeb.Lists.GetList(SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List", (SPRequestParameterSource)2).Value, true);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)spList;
	}
}

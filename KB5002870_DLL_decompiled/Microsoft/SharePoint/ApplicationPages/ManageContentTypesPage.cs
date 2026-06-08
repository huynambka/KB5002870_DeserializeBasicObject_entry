using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageContentTypesPage : LayoutsPageBase
{
	protected ContentTypeListRenderer ContentTypeList;

	protected DropDownList GroupFilter;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)256;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		ContentTypeList.GroupFilter = GroupFilter;
		ContentTypeList.Web = ((UnsecuredLayoutsPageBase)this).Web;
		ContentTypeList.Site = ((UnsecuredLayoutsPageBase)this).Site;
		SPFeatureActivationManager.ProvisionFieldsAndContentTypes(((Control)(object)this).Context);
	}
}

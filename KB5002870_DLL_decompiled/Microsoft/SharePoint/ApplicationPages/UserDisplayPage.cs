using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UserDisplayPage : UserDisplayEditPageBase
{
	protected DelegateControl DelctlProfileRedirection;

	protected override void OnLoad(EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPListItem listItem = UserListForm.ListItem;
		SPContentTypeId val = (SPContentTypeId)((SPItem)listItem)["ContentTypeId"];
		SPContentTypeId sharePointGroup = SPBuiltInContentTypeId.SharePointGroup;
		if (((SPContentTypeId)(ref sharePointGroup)).IsParentOf(val))
		{
			string text = "people.aspx?MembershipGroupId=" + ((SPItem)listItem).ID.ToString(CultureInfo.InvariantCulture);
			string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Source");
			if (value != null)
			{
				text = text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(value);
			}
			SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	protected override void OnInit(EventArgs evtargs)
	{
		base.OnInit(evtargs);
		if (((Control)(object)DelctlProfileRedirection).HasControls())
		{
			DelctlProfileRedirection.CallFormInitForChildren((object)UserListForm.ListItem);
		}
	}
}

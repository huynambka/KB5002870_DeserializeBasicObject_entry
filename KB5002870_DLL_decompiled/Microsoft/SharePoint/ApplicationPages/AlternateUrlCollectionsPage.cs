using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AlternateUrlCollectionsPage : GlobalAdminPageBase
{
	protected ToolBarButton idAddIncomingButton;

	protected ToolBarButton idEditOutboundButton;

	protected AlternateUrlCollectionSelector Selector;

	protected void OnContextChange(object sender, EventArgs e)
	{
		if ((SPPersistedObject)(object)((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem != (SPPersistedObject)null)
		{
			idAddIncomingButton.NavigateUrl = SPHttpUtility.NoEncode(SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/AddIncomingUrl.aspx", "CollectionId", ((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentId));
			idEditOutboundButton.NavigateUrl = SPHttpUtility.NoEncode(SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/EditOutboundUrls.aspx", "CollectionId", ((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentId));
		}
		else
		{
			idAddIncomingButton.NavigateUrl = SPHttpUtility.NoEncode("/_admin/AddIncomingUrl.aspx");
			idEditOutboundButton.NavigateUrl = SPHttpUtility.NoEncode("/_admin/EditOutboundUrls.aspx");
		}
	}
}

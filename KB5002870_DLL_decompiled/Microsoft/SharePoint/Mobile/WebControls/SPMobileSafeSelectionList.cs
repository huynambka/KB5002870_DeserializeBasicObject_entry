using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMobileSafeSelectionList : SPMobileSelectionList, IPostBackDataHandler
{
	bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		string text = postCollection[postDataKey];
		if (base.IsEnabled)
		{
			if (Items.Count == 1)
			{
				SelectedIndex = Convert.ToInt32(text, CultureInfo.InvariantCulture);
				return true;
			}
			int num = text.LastIndexOf(",", StringComparison.Ordinal);
			if (num != -1)
			{
				text = text.Substring(num + 1);
			}
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		int num2 = Convert.ToInt32(text, invariantCulture);
		if (Items != null && num2 < Items.Count)
		{
			return base.LoadPostData(postDataKey, postCollection);
		}
		return false;
	}

	void IPostBackDataHandler.RaisePostDataChangedEvent()
	{
		base.RaisePostDataChangedEvent();
	}
}

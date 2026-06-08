using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMobileSafeSelectionList : SPMobileSelectionList, IPostBackDataHandler
{
	bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		string text = postCollection[postDataKey];
		if (base.IsMultiSelect)
		{
			if (base.Items.Count == 1)
			{
				base.SelectedIndex = Convert.ToInt32(text, CultureInfo.InvariantCulture);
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
		if (base.Items != null && num2 < base.Items.Count)
		{
			return LoadPostData(postDataKey, postCollection);
		}
		return false;
	}

	void IPostBackDataHandler.RaisePostDataChangedEvent()
	{
		RaisePostDataChangedEvent();
	}
}

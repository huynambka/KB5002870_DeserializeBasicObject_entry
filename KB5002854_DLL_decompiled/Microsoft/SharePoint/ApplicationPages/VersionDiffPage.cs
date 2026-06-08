using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class VersionDiffPage : LayoutsPageBase
{
	protected HyperLink sourceListItem;

	public override RequestResources RequestResources
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			RequestResources requestResources = ((UnsecuredLayoutsPageBase)this).RequestResources;
			return (RequestResources)(requestResources | 1);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SQM.DpIncrementOne((SQMDP)6597);
		if (!SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && SPContext.Current.ListItem != null)
		{
			sourceListItem.Text = SPHttpUtility.HtmlEncode(SPContext.Current.ListItem.DisplayName);
			if (SPContext.Current.ListItem.File != null)
			{
				sourceListItem.NavigateUrl = SPHttpUtility.UrlPathEncode(SPContext.Current.ListItem.File.ServerRelativeUrl, true);
			}
		}
	}
}

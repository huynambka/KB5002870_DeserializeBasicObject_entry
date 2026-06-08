using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class KpiDisplayFormControlBase : UserControl
{
	protected IndicatorWebpart IndicatorWebPart;

	protected override void OnLoad(EventArgs e)
	{
		SPList list = SPContext.Current.List;
		SPListItem listItem = SPContext.Current.ListItem;
		if (list != null && listItem != null)
		{
			IndicatorWebPart.ListURL = list.DefaultViewUrl;
			IndicatorWebPart.KpiItemID = ((SPItem)SPContext.Current.ListItem).ID;
		}
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.Register(Page, "form.js", SPUtility.ContextCompatibilityLevel < 15);
		FilterValuesProviderCollectionProxy filterValuesProviderCollectionProxy = FilterValuesProviderCollectionProxy.ParseQueryString();
		if (filterValuesProviderCollectionProxy != null)
		{
			foreach (IFilterValues filterValuesProvider in filterValuesProviderCollectionProxy.FilterValuesProviders)
			{
				IndicatorWebPart.AddFilterProvider(filterValuesProvider);
			}
		}
		ScorecardFilterValuesProviderCollectionProxy scorecardFilterValuesProviderCollectionProxy = ScorecardFilterValuesProviderCollectionProxy.ParseQueryString();
		if (scorecardFilterValuesProviderCollectionProxy == null)
		{
			return;
		}
		foreach (IScorecardFilterValues scorecardFilterValuesProvider in scorecardFilterValuesProviderCollectionProxy.ScorecardFilterValuesProviders)
		{
			IndicatorWebPart.SetScorecardFilterProvider(scorecardFilterValuesProvider);
		}
	}
}

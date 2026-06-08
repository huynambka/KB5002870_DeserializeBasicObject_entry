using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListKeywords : SearchAdminPageBase
{
	private enum MenuItemIdEnum
	{
		AllKeywords,
		ExpiredKeywords,
		KeywordsForReview,
		BestBetPerformanceReport,
		BestBetRecommendationReport
	}

	private static char[] s_split = new char[1] { '?' };

	protected Menu actionMenu;

	protected PageLevelError pageLevelError;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		HideReportLinks();
		if (SearchAdminPageBase.IsCentralAdministrationSite(SPContext.Current.Site))
		{
			pageLevelError.ErrorText = StringResourceManager.GetString(LocStringId.SearchAdmin_AdminSite_Warning_Text);
		}
		CURLBuilder val = new CURLBuilder(SPAlternateUrl.ContextUri.ToString().Split(s_split)[0]);
		val.CopyAllParams();
		string param = CURLBuilder.GetParam("v");
		MenuItem actionMenuItem = GetActionMenuItem(MenuItemIdEnum.AllKeywords);
		MenuItem actionMenuItem2 = GetActionMenuItem(MenuItemIdEnum.ExpiredKeywords);
		MenuItem actionMenuItem3 = GetActionMenuItem(MenuItemIdEnum.KeywordsForReview);
		switch (param)
		{
		case "1":
			actionMenuItem2.Selected = true;
			break;
		case "2":
			actionMenuItem3.Selected = true;
			break;
		default:
			actionMenuItem.Selected = true;
			break;
		}
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		if (rootWeb != null && rootWeb.AllProperties.Contains("SRCH_ENH_FTR_SCOPE") && (int)rootWeb.AllProperties["SRCH_ENH_FTR_SCOPE"] == 0)
		{
			pageLevelError.EncodedErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Keywords_Error_EnhancedSrch_Disabled);
		}
		else
		{
			actionMenu.RenderingMode = MenuRenderingMode.Table;
		}
	}

	private MenuItem GetActionMenuItem(MenuItemIdEnum id)
	{
		int num = (int)id;
		string strB = num.ToString(CultureInfo.CurrentCulture);
		foreach (MenuItem item in actionMenu.Items)
		{
			if (string.Compare(item.Value, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return item;
			}
		}
		return null;
	}

	private void HideReportLinks()
	{
		MenuItem actionMenuItem = GetActionMenuItem(MenuItemIdEnum.BestBetPerformanceReport);
		MenuItem actionMenuItem2 = GetActionMenuItem(MenuItemIdEnum.BestBetRecommendationReport);
		if (actionMenuItem != null)
		{
			actionMenu.Items.Remove(actionMenuItem);
		}
		if (actionMenuItem2 != null)
		{
			actionMenu.Items.Remove(actionMenuItem2);
		}
	}
}

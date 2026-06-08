using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[ScriptDescriptorComponentType("Srch.AnalyticsRecommendation")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:AnalyticsHashTagWebPart")]
public class AnalyticsHashTagWebPart : AnalyticsRecommendationScriptWebPart
{
	protected override void OnPreRender(EventArgs e)
	{
		if (!SearchAdminUtils.CanUseSocialFeatures(SPContext.Current))
		{
			((WebPart)(object)this).Hidden = true;
		}
		base.OnPreRender(e);
	}

	public override string PartTitle()
	{
		return WebPartPlatform.Current.GetLocResourceString(LocStringId.IB_AnalyticsRecommendation_WpHashTagTitle);
	}

	public override string RecommendationType()
	{
		return "HashTags";
	}

	protected override void Render(HtmlTextWriter writer)
	{
		HashTagCollection trendingTags = PeopleManager.GetTrendingTags();
		if (trendingTags != null)
		{
			string[] propertyOptions = new string[2] { "Name", "UseCount" };
			JsonSerializationOptions jsonOptions = HtmlJsonUtil.GetJsonOptions(propertyOptions, isForCollection: true);
			HtmlJsonUtil.WriteHtmlJsonData(trendingTags, writer, jsonOptions, "AnalyticsRecommendation_SerializedHashTagCollection");
		}
		else
		{
			ULS.SendTraceTag(3541020u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "FeatureUsageEvent: HashTagCollection was null");
		}
		base.Render(writer);
	}
}

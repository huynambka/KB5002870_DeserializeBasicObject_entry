using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[ScriptDescriptorComponentType("Srch.AnalyticsRecommendation")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:AnalyticsRecommendationScriptWebPart")]
public abstract class AnalyticsRecommendationScriptWebPart : WebPart
{
	private string ItemTemplateId { get; set; }

	public string ResultId => "Recommendation_" + ItemTemplateId + "_results";

	public string PivotId => "Recommendation_" + ItemTemplateId + "_pivot";

	public string ShowMoreId => "Recommendation_" + ItemTemplateId + "_showmore";

	internal bool BypassCBSFeatureCheck { get; set; }

	protected AnalyticsRecommendationScriptWebPart()
	{
		ItemTemplateId = ((object)this).GetHashCode().ToString(CultureInfo.InvariantCulture);
	}

	public abstract string PartTitle();

	public abstract string RecommendationType();

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		RegisterOnDemandScript();
		((WebPart)this).OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentException("No writer to render to");
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom: 10px;");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-titleText");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(PartTitle());
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.AddAttribute("id", PivotId);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ResultId);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderEndTag();
	}

	private void RegisterOnDemandScript()
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "Search.AnalyticsRecommendation.js", false);
		string searchCenterUrl = SearchCommon.GetSearchCenterUrl();
		searchCenterUrl = (string.IsNullOrEmpty(searchCenterUrl) ? null : searchCenterUrl);
		string text = null;
		if (searchCenterUrl != null)
		{
			text = SPHttpUtility.EcmaScriptStringLiteralEncode(searchCenterUrl);
		}
		string text2 = "function loadTrendingTags() {SP.SOD.execute('search.analyticsrecommendation.js', 'Srch.AnalyticsRecommendation.ensureObject', '" + ItemTemplateId + "', '" + RecommendationType() + "', '" + text + "')}";
		string text3 = "_spBodyOnLoadFunctionNames.push('loadTrendingTags');";
		SPPageContentManager.RegisterStartupScript((Control)(object)this, ((object)this).GetType(), "Recommendation_" + ItemTemplateId, text2 + text3);
	}
}

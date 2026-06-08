using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[ParseChildren(true)]
[ScriptDescriptorComponentType("Srch.ContentBySearch")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:ItemBySearchWebPart")]
public class CatalogItemReuseWebPart : ContentBySearchWebPart
{
	private const int DefaultNumberOfItems = 1;

	private const string SingleItemDataQueryGroupName = "CatalogReuse-5265C6AD7964";

	private const string SingleItemQueryFormat = "Path:{{ITEM.{0}}}";

	private const string SingleItemFieldName = "CatalogSource";

	private string renderFormat;

	private bool useServersideRenderFormat;

	[DefaultValue("")]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string RenderFormat
	{
		get
		{
			return renderFormat;
		}
		set
		{
			renderFormat = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool UseServerSideRenderFormat
	{
		get
		{
			return useServersideRenderFormat;
		}
		set
		{
			useServersideRenderFormat = value;
		}
	}

	protected override bool ShouldSearchForTemplateSelectedPropsValue
	{
		get
		{
			if (!UseServerSideRenderFormat)
			{
				return base.ShouldSearchForTemplateSelectedPropsValue;
			}
			return false;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (!UseSharedDataProvider && base.AppManager != null && base.AppManager.QueryGroups != null && base.AppManager.QueryGroups.ContainsKey(base.QueryGroupName) && base.AppManager.QueryGroups[base.QueryGroupName].DataProvider != null && base.AppManager.QueryGroups[base.QueryGroupName].MasterDisplay != null)
		{
			UseSharedDataProvider = true;
		}
		if (base.DataProvider != null)
		{
			base.DataProvider.QueryGroupName = base.QueryGroupName;
			if (base.DataProvider.QueryTemplate == "{searchboxquery}")
			{
				base.DataProvider.QueryTemplate = string.Format(CultureInfo.InvariantCulture, "Path:{{ITEM.{0}}}", new object[1] { "CatalogSource" });
				if (base.DataProvider.SourceID == null)
				{
					base.DataProvider.SourceID = "8413CD39-2156-4E00-B54D-11EFD9ABDB89";
				}
			}
			base.DataProvider.ClientType = "CatalogItemReuseQuery";
		}
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (string.IsNullOrEmpty(base.RenderTemplateId))
		{
			base.RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Control_CatalogDefault.js";
			base.ItemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Item_CatalogDefault.js";
		}
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (UseServerSideRenderFormat)
		{
			output.Write(GetValueToRender());
		}
		else
		{
			base.RenderWebPart(output);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		RegisterAnalyticsScript();
		if (UseServerSideRenderFormat)
		{
			((WebPart)this).RenderWebPart(writer);
		}
		else
		{
			base.Render(writer);
		}
	}

	public CatalogItemReuseWebPart()
	{
		UseServerSideRenderFormat = true;
		base.AlwaysRenderOnServer = true;
		base.AddSEOPropertiesFromSearch = true;
		base.OverwriteResultPath = false;
		base.LogAnalyticsViewEvent = true;
		base.ResultsPerPage = 1;
		((Part)(object)this).Title = StringResourceManager.GetString(LocStringId.CBSItem_Title);
		((Part)(object)this).Description = StringResourceManager.GetString(LocStringId.CBSItem_Description);
		base.QueryGroupName = "CatalogReuse-5265C6AD7964";
		((WebPart)this).SuppressWebPartChrome = true;
	}

	private string GetValueToRender()
	{
		if (base.SelectedProperties == null || base.SelectedProperties.Length <= 0)
		{
			return string.Empty;
		}
		string text = base.SelectedProperties[0];
		if (base.SelectedProperties.Length > 1)
		{
			ULS.SendTraceTag(1352203u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ContentBySearchWebPart.GetValueToRender: There were too many properties specified: {0}. Consider using display templates. Rendering first property {1}.", base.SelectedPropertiesJson, "<PII propertyToRender>");
		}
		string propertyValueFromResult = GetPropertyValueFromResult(text);
		if (string.IsNullOrEmpty(propertyValueFromResult))
		{
			ULS.SendTraceTag(1352204u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ContentBySearchWebPart.GetValueToRender: Early return. There was no value to render for property {0}.", "<PII propertyToRender>");
			return string.Empty;
		}
		ULS.SendTraceTag(1352205u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ContentBySearchWebPart.GetValueToRender: Rendering value {0} for property {1}.", propertyValueFromResult, "<PII propertyToRender>");
		if (string.IsNullOrEmpty(RenderFormat))
		{
			return CatalogItemUtilities.GetRenderValueUsingPropertyType(text, propertyValueFromResult);
		}
		return CatalogItemUtilities.FormatDataForRendering(propertyValueFromResult, SPHttpUtility.HtmlDecode(RenderFormat));
	}

	private string GetPropertyValueFromResult(string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			return string.Empty;
		}
		EnsureResultTables(overrideForcedAsync: true);
		if (substrateRow == null)
		{
			ULS.SendTraceTag(1352206u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CatalogItemReuseWebPart.GetValueToRender: There were no results for this query returned");
			return string.Empty;
		}
		if (substrateRow.Table.Columns.Contains(propertyName))
		{
			string result = substrateRow[propertyName] as string;
			ULS.SendTraceTag(1352207u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "CatalogItemReuseWebPart.GetValueToRender: Found result for {0} : {1}", "<PII propertyName>", "<PII propValue>");
			return result;
		}
		ULS.SendTraceTag(1352208u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CatalogItemReuseWebPart.GetValueToRender: A value for {0} was not returned in the results", "<PII propertyName>");
		return string.Empty;
	}

	private void RegisterAnalyticsScript()
	{
		string friendlyUrlCacheKeyFromContext = CatalogUrlCache.GetFriendlyUrlCacheKeyFromContext();
		string text = string.Empty;
		EnsureResultTables(overrideForcedAsync: true);
		if (substrateRow != null && substrateRow.Table.Columns.Contains("Path"))
		{
			text = substrateRow["Path"] as string;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(2365329u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CatalogItemReuseWebPart.RegisterAnalyticsScript: There were no results for this query. Trying key from context: {0}", "<PII urlKey>");
		}
		if (!string.IsNullOrEmpty(friendlyUrlCacheKeyFromContext))
		{
			UsageAnalyticsInfo val = CatalogUrlCache.TryGetCachedAnalyticsInfo(friendlyUrlCacheKeyFromContext);
			if (val == null && !string.IsNullOrWhiteSpace(text))
			{
				val = CatalogUrlCache.TryGetCachedAnalyticsInfo(text);
			}
			if (val != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("var catalogItemAnalyticsProperties = new Array();");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "catalogItemAnalyticsProperties['{0}'] = \"{1:B}\";", new object[2]
				{
					UsageAnalyticsInfo.AnalyticsPropertySiteId,
					val.SiteId
				});
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "catalogItemAnalyticsProperties['{0}'] = \"{1}\";", new object[2]
				{
					UsageAnalyticsInfo.AnalyticsPropertyOriginalUrl,
					val.OriginalUrl
				});
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "catalogItemAnalyticsProperties['{0}'] = \"{1:B}\";", new object[2]
				{
					UsageAnalyticsInfo.AnalyticsPropertyWebId,
					val.WebId
				});
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "catalogItemAnalyticsProperties['{0}'] = \"{1}\";", new object[2]
				{
					UsageAnalyticsInfo.AnalyticsPropertyUsageAnalyticsId,
					val.UsageAnalyticsId
				});
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "catalogItemAnalyticsProperties", stringBuilder.ToString());
			}
		}
	}
}

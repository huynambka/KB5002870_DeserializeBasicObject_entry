using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Analytics.Reporting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class TopReportPage : LayoutsPageBase
{
	private const string CBSClientType = "ContentSearchEdiscoveryTopReport";

	private const string OOBCBSClientTypePropertyName = "OOBCBSClientType";

	protected SearchBoxScriptWebPart TopReport_Searchbox;

	protected ContentBySearchWebPart SPResultList;

	protected RefinementScriptWebPart TopReportRefiner;

	protected DataProviderScriptWebPart SPDataProvider;

	protected DropDownList eventTypeSelector;

	internal SPList _listGoBack;

	protected SPList listGoBack => _listGoBack;

	protected override void OnInit(EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(((Page)this).Request.QueryString["List"]))
		{
			ULS.SendTraceTag(2123613u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "TopReportPage.OnInit: No list query parameter supplied.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "MissingRequiredQueryString", new object[1] { "List" }));
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		_listGoBack = contextWeb.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SetupTopReport(contextWeb, _listGoBack);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	internal unsafe void SetupTopReport(SPWeb web, SPList list)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val = item;
			string text2 = ((object)val.Parent.Id/*cast due to .constrained prefix*/).ToString();
			SPContentTypeId folder = SPBuiltInContentTypeId.Folder;
			if (text2.Equals(((object)(*(SPContentTypeId*)(&folder))/*cast due to .constrained prefix*/).ToString(), StringComparison.OrdinalIgnoreCase))
			{
				text = ((object)val.Id/*cast due to .constrained prefix*/).ToString();
			}
		}
		SPDataProvider.QueryTemplate = string.Concat("siteid:(", ((UnsecuredLayoutsPageBase)this).Site.ID, " OR {", ((UnsecuredLayoutsPageBase)this).Site.ID, "}) webid:(", web.ID, " OR {", web.ID, "}) contenttypeid:0x01* listId:(", list.ID, " OR {", list.ID, "})", (text != null) ? (" NOT(contenttypeid=" + text + ")") : "", " {searchboxquery}");
		SPDataProvider.SourceID = "8413cd39-2156-4e00-b54d-11efd9abdb89";
		IList<AnalyticsEventTypeDefinition> topReportEventTypes = GetTopReportEventTypes(((UnsecuredLayoutsPageBase)this).Site);
		PopulateEventTypeSelector(topReportEventTypes, out var eventTypesStr);
		SPResultList.PropertyMappings = PreparePropertyMappings(eventTypesStr);
		PrepareRefiners();
		((ResultScriptWebPart)SPResultList).AvailableSorts = PrepareSorts(eventTypesStr);
		SPDataProvider.Properties["OOBCBSClientType"] = "ContentSearchEdiscoveryTopReport";
		SPResultList.BypassCBSFeatureCheck = true;
	}

	private static IList<AnalyticsEventTypeDefinition> GetTopReportEventTypes(SPSite site)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceApplicationProxy val = null;
		val = CommonUtility.GetSearchApplicationProxy(site, shouldThrow: true);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable));
		}
		IList<AnalyticsEventTypeDefinition> list = new List<AnalyticsEventTypeDefinition>(AnalyticsReport.DetermineEventTypes(site, (ISearchServiceApplication)(object)val, multiItemQuery: false));
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (AnalyticsEventTypeDefinition.GetRecentAnalyticsSearchManagedProperty(list[num].EventTypeId) == null || AnalyticsEventTypeDefinition.GetLifeTimeAnalyticsSearchManagedProperty(list[num].EventTypeId) == null)
			{
				list.RemoveAt(num);
			}
		}
		return list;
	}

	private void PopulateEventTypeSelector(IList<AnalyticsEventTypeDefinition> eventTypes, out string[] eventTypesStr)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		eventTypesStr = new string[eventTypes.Count * 2 + 2];
		for (int i = 0; i < eventTypes.Count; i++)
		{
			eventTypesStr[2 * i] = AnalyticsEventTypeDefinition.GetRecentAnalyticsSearchManagedProperty(eventTypes[i].EventTypeId);
			eventTypesStr[2 * i + 1] = AnalyticsEventTypeDefinition.GetLifeTimeAnalyticsSearchManagedProperty(eventTypes[i].EventTypeId);
			if ((eventTypes[i].AggregationType & 1) == 1)
			{
				string text = string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "topreport_hit_event_title"), new object[1] { eventTypes[i].EventName });
				ListItem listItem = new ListItem(text);
				listItem.Attributes["title"] = text;
				listItem.Attributes["trrecentvalue"] = eventTypesStr[2 * i];
				listItem.Attributes["trlifetimevalue"] = eventTypesStr[2 * i + 1];
				eventTypeSelector.Items.Add(listItem);
			}
			if ((eventTypes[i].AggregationType & 2) == 2)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "topreport_unique_user_event_title"), new object[1] { eventTypes[i].EventName });
				ListItem listItem = new ListItem(text2);
				listItem.Attributes["title"] = text2;
				if (eventTypes[i].EventTypeId == 1)
				{
					listItem.Attributes["trrecentvalue"] = "ViewsRecentUniqueUsers";
					listItem.Attributes["trlifetimevalue"] = "ViewsLifeTimeUniqueUsers";
				}
				else
				{
					listItem.Attributes["trrecentvalue"] = eventTypesStr[2 * i];
					listItem.Attributes["trlifetimevalue"] = eventTypesStr[2 * i + 1];
				}
				eventTypeSelector.Items.Add(listItem);
			}
			if (eventTypes[i].EventTypeId == 1)
			{
				eventTypeSelector.SelectedIndex = i;
			}
		}
		eventTypesStr[eventTypes.Count * 2] = "ViewsRecentUniqueUsers";
		eventTypesStr[eventTypes.Count * 2 + 1] = "ViewsLifeTimeUniqueUsers";
	}

	private static string PreparePropertyMappings(string[] eventTypesStr)
	{
		string text = "";
		foreach (string text2 in eventTypesStr)
		{
			string text3 = text;
			text = text3 + "&quot;" + text2 + "&quot;:&quot;" + text2 + "&quot;,";
		}
		return text + "&quot;Image Url&quot;:&quot;PictureThumbnailURL;PictureURL&quot;,&quot;Title&quot;,&quot;Path&quot;,&quot;Description&quot;,&quot;FileExtension&quot;,&quot;ListItemID&quot;,&quot;ListID&quot;,&quot;HitHighlightedSummary&quot;,&quot;HitHighlightedProperties&quot;";
	}

	private static ComplexResultSort[] PrepareSorts(string[] properties)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		ComplexResultSort[] array = (ComplexResultSort[])(object)new ComplexResultSort[properties.Length];
		for (int i = 0; i < properties.Length; i++)
		{
			ComplexResultSort val = new ComplexResultSort();
			val.name = properties[i];
			val.sorts = new List<ResultSort>();
			val.sorts.Add(new ResultSort(properties[i], (SortDirection)1));
			array[i] = val;
		}
		return array;
	}

	private void PrepareRefiners()
	{
		TopReportRefiner.SelectedRefinementControlsJson = "{\"refinerConfigurations\":[{\"propertyName\":\"FileType\",\"propertyID\":null,\"displayName\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"maxNumberRefinementOptions\":7,\"type\":\"Text\",\"description\":null,\"refinerSpecStringOverride\":null,\"useDefaultDateIntervals\":false,\"countDisplay\":0,\"isInherited\":false,\"sortBy\":0,\"sortOrder\":0,\"intervals\":null},{\"propertyName\":\"contentclass\",\"propertyID\":null,\"displayName\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"maxNumberRefinementOptions\":7,\"type\":\"Text\",\"description\":null,\"refinerSpecStringOverride\":null,\"useDefaultDateIntervals\":false,\"countDisplay\":0,\"isInherited\":false,\"sortBy\":0,\"sortOrder\":0,\"intervals\":null},{\"propertyName\":\"ContentType\",\"propertyID\":null,\"displayName\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"maxNumberRefinementOptions\":7,\"type\":\"Text\",\"description\":null,\"refinerSpecStringOverride\":null,\"useDefaultDateIntervals\":false,\"countDisplay\":0,\"isInherited\":false,\"sortBy\":0,\"sortOrder\":0,\"intervals\":null},{\"propertyName\":\"WebTemplate\",\"propertyID\":null,\"displayName\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"maxNumberRefinementOptions\":7,\"type\":\"Text\",\"description\":null,\"refinerSpecStringOverride\":null,\"useDefaultDateIntervals\":false,\"countDisplay\":0,\"isInherited\":false,\"sortBy\":0,\"sortOrder\":0,\"intervals\":null},{\"propertyName\":\"DisplayAuthor\",\"propertyID\":null,\"displayName\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"maxNumberRefinementOptions\":7,\"type\":\"Text\",\"description\":null,\"refinerSpecStringOverride\":null,\"useDefaultDateIntervals\":false,\"countDisplay\":0,\"isInherited\":false,\"sortBy\":0,\"sortOrder\":0,\"intervals\":null},{\"propertyName\":\"LastModifiedTime\",\"propertyID\":null,\"displayName\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_SliderBarGraph.js\",\"maxNumberRefinementOptions\":0,\"type\":\"DateTime\",\"description\":null,\"refinerSpecStringOverride\":null,\"useDefaultDateIntervals\":true,\"countDisplay\":0,\"isInherited\":false,\"sortBy\":0,\"sortOrder\":0,\"intervals\":null},{\"propertyName\":\"owstaxidmetadataalltagsinfo\",\"propertyID\":null,\"displayName\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"maxNumberRefinementOptions\":7,\"type\":\"Text\",\"description\":null,\"refinerSpecStringOverride\":null,\"useDefaultDateIntervals\":false,\"countDisplay\":0,\"isInherited\":false,\"sortBy\":0,\"sortOrder\":0,\"intervals\":null}]}";
	}
}

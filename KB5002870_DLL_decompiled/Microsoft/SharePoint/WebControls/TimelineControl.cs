using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls.SharePointJsApiUtils.Timeline;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimelineControl : WebControl
{
	private const string TimelineViewNamePrefix = "Timeline_";

	private const int MaxQueryCountAllowed = 500;

	private const string _startUpScriptName = "TimelinePageComponentStartupScript";

	private List<string> _requiredJsFiles;

	private List<string> _requiredjsTopLevelObjects;

	private string _pinnacleRequiredFile;

	private string _pinnacleRequiredType;

	private string _startupScript;

	private string _dataSourceVariableName;

	private string _timelineControlType;

	private IEnumerable<SPListItem> _externalListItems;

	private List<SPListItem> _timelineListItems;

	private SPFolder _folder;

	private static readonly string[] _queryFields = new string[6] { "ID", "GUID", "Title", "StartDate", "DueDate", "ContentTypeId" };

	private static string TLFirstNode = "<TLViewData";

	public static string DefaultFormatting => "\r\n<TLViewData>\r\n  <fltSet>\r\n    <ft id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" uidSrc=\"1\" onTL=\"0\" fmt=\"1\" \r\n        x=\"0\" \r\n        y=\"4294967282\" \r\n        h=\"20\" \r\n        top=\"1\" /> \r\n  </fltSet>\r\n  <fmtSet>\r\n    <fmt id=\"0\" type=\"0\" clr=\"FFEE2222\" thm=\"0001\" t1=\"0\" t2=\"1\" /> \r\n    <fmt id=\"1\" type=\"1\" clr=\"FFEE2222\" thm=\"0001\" t1=\"2\" t2=\"3\" /> \r\n    <fmt id=\"2\" type=\"2\" clr=\"FFEE2222\" thm=\"0001\" t1=\"4\" t2=\"5\" /> \r\n    <fmt id=\"3\" type=\"3\" clr=\"FFEE2222\" thm=\"0001\" t1=\"6\" t2=\"7\" />\r\n  </fmtSet>\r\n  <mlSet>\r\n    <m id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" \r\n        uidSrc=\"1\" onTL=\"0\" fmt=\"2\"\r\n        x=\"0\" \r\n        y=\"35\" \r\n        top=\"0\" /> \r\n  </mlSet>\r\n  <options dateFormat=\"255\" \r\n           minMode=\"0\" \r\n           numTextLines=\"1\" \r\n           panZoomT=\"9\" \r\n           ProjSummFmt=\"3\" \r\n           round=\"1\"\r\n           showDates=\"1\" \r\n           showOverlaps=\"1\" \r\n           showPanZoom=\"0\"\r\n           showProjSummDates=\"0\" \r\n           showToday=\"1\"\r\n           showTS=\"1\" \r\n           timelineWidth=\"-1\"\r\n           timescaleT=\"8\" \r\n           todayT=\"10\" \r\n           zoom2Screen=\"1\"/> \r\n  <tskSet>\r\n    <t id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" \r\n    uidSrc=\"1\" onTL=\"0\" fmt=\"0\" ch=\"4294967295\" /> \r\n  </tskSet>\r\n  <txtSet>\r\n    <style id=\"0\" shared=\"0\" type=\"0\" \r\n        clr=\"FFEE2222\"\r\n        thm=\"0001\" \r\n        sz=\"8\" \r\n        font=\"Segoe UI\" \r\n        bold=\"0\" \r\n        ital=\"0\" \r\n        und=\"0\" \r\n        strk=\"0\" /> \r\n    <style id=\"1\" shared=\"0\" type=\"1\" \r\n        clr=\"FFEE2222\"\r\n        thm=\"0001\" \r\n        sz=\"8\" \r\n        font=\"Segoe UI\" \r\n        bold=\"0\" \r\n        ital=\"0\" \r\n        und=\"0\" \r\n        strk=\"0\" /> \r\n    <style id=\"2\" shared=\"0\" type=\"2\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"3\" shared=\"0\" type=\"3\" clr=\"FFB3B3B3\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Light\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"4\" shared=\"0\" type=\"4\" clr=\"FF525051\" thm=\"0001\" sz=\"10\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"5\" shared=\"0\" type=\"5\" clr=\"FFB3B3B3\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Light\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"6\" shared=\"0\" type=\"6\" clr=\"FF999999\" thm=\"0001\" sz=\"9\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"7\" shared=\"0\" type=\"7\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"8\" shared=\"0\" type=\"8\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"9\" shared=\"0\" type=\"9\" clr=\"FFFFA614\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Semibold\" bold=\"1\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"10\" shared=\"0\" type=\"10\" clr=\"FFFFA72B\" thm=\"0001\" sz=\"10\" font=\"Segoe UI Semibold\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n  </txtSet>\r\n</TLViewData>\r\n";

	private bool ShouldShowTimeline
	{
		get
		{
			if (HttpContext.Current != null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "HideAllTimelines");
				if (string.IsNullOrEmpty(value))
				{
					return true;
				}
				if (string.Equals("true", value, StringComparison.Ordinal))
				{
					return false;
				}
			}
			return true;
		}
	}

	private List<string> RequiredJSFiles
	{
		get
		{
			if (_requiredJsFiles == null)
			{
				_requiredJsFiles = new List<string>();
			}
			return _requiredJsFiles;
		}
	}

	private List<string> RequiredJSTopLevelObjects
	{
		get
		{
			if (_requiredjsTopLevelObjects == null)
			{
				_requiredjsTopLevelObjects = new List<string>();
			}
			return _requiredjsTopLevelObjects;
		}
	}

	public string PinnacleRequiredFile
	{
		get
		{
			return _pinnacleRequiredFile;
		}
		set
		{
			_pinnacleRequiredFile = value;
		}
	}

	public string PinnacleRequiredType
	{
		get
		{
			return _pinnacleRequiredType;
		}
		set
		{
			_pinnacleRequiredType = value;
		}
	}

	public string DataSourceVariableName
	{
		get
		{
			if (string.IsNullOrEmpty(_dataSourceVariableName))
			{
				return "tlds_" + ClientID;
			}
			return _dataSourceVariableName;
		}
		set
		{
			_dataSourceVariableName = value;
		}
	}

	public string TimelineVariableName => "tl_" + ClientID;

	public string TimelineControlType
	{
		get
		{
			return _timelineControlType;
		}
		set
		{
			_timelineControlType = value;
		}
	}

	public string StartupScript => string.Format(CultureInfo.InvariantCulture, "var {0} = new {1}();\r\n{0}.SetMinHeight({5});\r\n{0}.Init('{2}', {3});\r\n{4}\r\n{0}.Render();", TimelineVariableName, TimelineControlType, ClientID, DataSourceVariableName, string.IsNullOrEmpty(PostInitJavaScript) ? string.Empty : PostInitJavaScript, MinHeight);

	public string PostInitJavaScript { get; set; }

	public int MinHeight { get; set; }

	public IEnumerable<SPListItem> TimelineItems => _timelineListItems;

	public IEnumerable<string> QueryFields => _queryFields;

	public TimelineControl()
	{
		EnableViewState = false;
		_pinnacleRequiredFile = "SP.UI.Timeline.js";
		_pinnacleRequiredType = "SP.UI.Timeline";
		_timelineControlType = "SP.UI.Timeline.TimelineControl";
	}

	private void RegisterScript(string ScriptToRegister)
	{
		ScriptLink.RegisterScriptAfterUI(this, Page, ScriptToRegister, localizable: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (ShouldShowTimeline)
		{
			CssRegistration.Register(this, "Timeline.css", enableTheming: true, null);
			RegisterScript(PinnacleRequiredFile);
			ScriptLink.RegisterOnDemand(this, Page, "SP.UI.Rte.js", localizable: false);
			ScriptLink.RegisterOnDemand(this, Page, "SP.js", localizable: false);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		JsApiManager.RegisterJsApiScript(Page, Context);
		JsApiManager.RegisterApiOfType(ClientApi.Timeline, Page);
		base.OnPreRender(e);
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProjectServer_MultiTimelineBars))
		{
			SPRibbon current = SPRibbon.GetCurrent(Page);
			if (current != null)
			{
				current.TrimById("Ribbon.Timeline.CurrentSel.MoveUpTimelineBar");
				current.TrimById("Ribbon.Timeline.CurrentSel.MoveDownTimelineBar");
				current.TrimById("Ribbon.Timeline.TimelineBar");
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (ShouldShowTimeline && !string.IsNullOrEmpty(_startupScript))
		{
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "TimelinePageComponentStartupScript" + ClientID, _startupScript);
		}
	}

	public void AddRequiredJsFile(string fileName, string topLevelObject)
	{
		RequiredJSFiles.Add(fileName);
		RequiredJSTopLevelObjects.Add(topLevelObject);
	}

	public void AddScriptBlockToPage(string datasourceStartupScript)
	{
		if (ShouldShowTimeline && !string.IsNullOrEmpty(datasourceStartupScript))
		{
			_startupScript = BuildLoadJSForTimeline(datasourceStartupScript);
		}
	}

	public void SetExternalListItems(IEnumerable<SPListItem> externalListItems, SPFolder folder)
	{
		_externalListItems = externalListItems;
		_folder = folder;
	}

	private static SPList GetList(string listId)
	{
		if (string.IsNullOrEmpty(listId) || SPContext.Current == null || SPContext.Current.Web == null)
		{
			return null;
		}
		return SPContext.Current.Web.Lists.GetById(new Guid(listId));
	}

	private SPFolder GetFolder(SPList list)
	{
		if (_folder == null || _folder.ParentList.ID != list.ID)
		{
			_folder = list.RootFolder;
		}
		return _folder;
	}

	private static string PropertyNameFromViewName(string viewName)
	{
		return "Timeline_" + viewName;
	}

	private static HashSet<string> GetTLIdsAndTLHeight(string formattingXML, ref int initialHeight)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (!string.IsNullOrEmpty(formattingXML))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(formattingXML));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.Name == "options")
				{
					string attribute = xmlTextReader.GetAttribute("timelineHeight");
					int result = 0;
					if (!string.IsNullOrEmpty(attribute) && int.TryParse(attribute, out result) && result > initialHeight)
					{
						initialHeight = result;
					}
				}
				else if (xmlTextReader.Name == "t" || xmlTextReader.Name == "ft" || xmlTextReader.Name == "m")
				{
					string attribute2 = xmlTextReader.GetAttribute("uid");
					string attribute3 = xmlTextReader.GetAttribute("onTL");
					if (!string.IsNullOrEmpty(attribute2) && attribute2 != "0" && !string.IsNullOrEmpty(attribute3) && attribute3 == "1" && !hashSet.Contains(attribute2))
					{
						hashSet.Add(attribute2);
					}
				}
			}
		}
		return hashSet;
	}

	private void QueryForIds(SPList list, HashSet<string> ids)
	{
		_timelineListItems = new List<SPListItem>();
		if (ids.Count <= 0)
		{
			return;
		}
		if (_externalListItems != null)
		{
			foreach (string itemId in ids)
			{
				int parsedId;
				SPListItem sPListItem = _externalListItems.FirstOrDefault((SPListItem item) => int.TryParse(itemId, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedId) && item.ID == parsedId);
				if (sPListItem != null)
				{
					_timelineListItems.Add(sPListItem);
				}
			}
			return;
		}
		string text = string.Empty;
		string[] queryFields = _queryFields;
		foreach (string text2 in queryFields)
		{
			text = text + "<FieldRef Name=\"" + text2 + "\"/>";
		}
		while (ids.Count != 0)
		{
			HashSet<string> idsToQuery = new HashSet<string>();
			foreach (string id in ids)
			{
				idsToQuery.Add(id);
				if (idsToQuery.Count == 500)
				{
					break;
				}
			}
			ids.RemoveWhere((string item) => idsToQuery.Contains(item));
			string text3 = string.Empty;
			foreach (string item in idsToQuery)
			{
				text3 = text3 + "<Value Type=\"Number\">" + item + "</Value>";
			}
			SPQuery sPQuery = new SPQuery();
			sPQuery.ViewXml = "\r\n                            <View>\r\n                                <ViewFields>" + text + "\r\n                                </ViewFields>\r\n                                <Query>\r\n                                 <Where>\r\n                                       <In>\r\n                                          <FieldRef Name=\"ID\"/>\r\n                                          <Values>" + text3 + "\r\n                                            </Values>\r\n                                     </In>\r\n                                    </Where>\r\n                                </Query>\r\n                            </View>";
			_timelineListItems.AddRange(list.GetItems(sPQuery).OfType<SPListItem>());
		}
	}

	private static bool TLDataLightVerificationAndCanonicalization(ref string candidateTLData)
	{
		if (string.IsNullOrEmpty(candidateTLData))
		{
			return false;
		}
		if (candidateTLData.IndexOf(TLFirstNode, StringComparison.Ordinal) != 0)
		{
			ULS.SendTraceTag(2430878u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Apparently not a timeline view [{0}]", candidateTLData);
			return false;
		}
		int num = candidateTLData.LastIndexOf(">", StringComparison.Ordinal);
		if (num >= 0)
		{
			candidateTLData = candidateTLData.Substring(0, num + 1);
		}
		return true;
	}

	private string QueryAndJSONifyResult(string formattingXML, SPList list, ref int initialHeight)
	{
		HashSet<string> ids;
		try
		{
			if (TLDataLightVerificationAndCanonicalization(ref formattingXML))
			{
				ids = GetTLIdsAndTLHeight(formattingXML, ref initialHeight);
			}
			else
			{
				ids = new HashSet<string>();
				formattingXML = null;
			}
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(2430879u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "QueryAndJSONifyResult: Timeline format is not a valid xml. Content = '{0}'", formattingXML);
			ids = new HashSet<string>();
			formattingXML = null;
		}
		QueryForIds(list, ids);
		List<Dictionary<string, string>> list2 = new List<Dictionary<string, string>>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["Formatting"] = formattingXML;
		dictionary["ListRO"] = ((!list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems | SPBasePermissions.ManageLists)) ? "1" : "0");
		dictionary["ItemsRO"] = ((!list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems)) ? "1" : "0");
		list2.Add(dictionary);
		if (_timelineListItems.Count > 0)
		{
			foreach (SPListItem timelineListItem in _timelineListItems)
			{
				dictionary = new Dictionary<string, string>();
				string[] queryFields = _queryFields;
				foreach (string text in queryFields)
				{
					if (timelineListItem.Fields.ContainsField(text) && timelineListItem[text] != null)
					{
						if (timelineListItem.Fields.GetField(text).Type == SPFieldType.DateTime)
						{
							dictionary[text] = ((DateTime)timelineListItem[text]).ToString("u", CultureInfo.InvariantCulture);
						}
						else
						{
							dictionary[text] = timelineListItem[text].ToString();
						}
					}
				}
				list2.Add(dictionary);
			}
		}
		return Serializer.Shared.SerializeToJson(list2);
	}

	internal string FetchTimelineData(SPList targetList, string viewName, ref int initialHeight)
	{
		if (targetList == null)
		{
			return string.Empty;
		}
		SPFolder folder = GetFolder(targetList);
		if (string.IsNullOrEmpty(viewName) || viewName == "null")
		{
			viewName = (string)folder.Properties["TimelineDefaultView"];
			if (string.IsNullOrEmpty(viewName))
			{
				viewName = WebPartPageResource.GetString("Timeline_List_DefaultViewName");
			}
		}
		string text = PropertyNameFromViewName(viewName);
		if (!folder.Properties.Keys.OfType<string>().Contains(text))
		{
			string text2 = folder.Properties.Keys.OfType<string>().FirstOrDefault((string propertyName) => propertyName.StartsWith("Timeline_", StringComparison.Ordinal));
			if (!string.IsNullOrEmpty(text2))
			{
				text = text2;
				ULS.SendTraceTag(16876550u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Cannot Find Default Timeline view for '{0}', Extracting View from first Timeline Instead. First Timeline View: '{1}'", viewName, text2);
			}
			else
			{
				ULS.SendTraceTag(16876551u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "TimelineViewName: Could not find any Timeline property in the targetFolder starting with '{0}'", "Timeline_");
			}
		}
		string formattingXML = (string)folder.Properties[text];
		return QueryAndJSONifyResult(formattingXML, targetList, ref initialHeight);
	}

	public string GenerateStandardListDatasource(string listId, string viewName, ref int initialHeight)
	{
		SPList list = GetList(listId);
		return GenerateStandardListDatasource(list, viewName, ref initialHeight);
	}

	public string GenerateStandardListDatasource(SPList targetList, string viewName, ref int initialHeight)
	{
		string initialTimelineData = ((targetList == null) ? string.Empty : FetchTimelineData(targetList, viewName, ref initialHeight));
		return GenerateListDataSource(targetList.ID.ToString(), viewName, null, initialTimelineData);
	}

	internal string GenerateListDataSource(string listId, string viewName, string webAddress, string initialTimelineData)
	{
		ScriptLink.RegisterOnDemand(this, Page, "hierarchytaskslist.js", localizable: false);
		ScriptLink.RegisterOnDemand(this, Page, "SP.js", localizable: false);
		if (webAddress != null && Uri.IsWellFormedUriString(webAddress, UriKind.Relative))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			string leftPart = contextUri.GetLeftPart(UriPartial.Authority);
			webAddress = leftPart + webAddress;
		}
		string text = (string.IsNullOrEmpty(viewName) ? "null" : ('"' + viewName + '"'));
		string text2 = (string.IsNullOrEmpty(webAddress) ? "null" : ('"' + webAddress + '"'));
		string text3 = (string.IsNullOrEmpty(initialTimelineData) ? "null" : initialTimelineData);
		return string.Format(CultureInfo.InvariantCulture, "var {0} = new SP.UI.Timeline.ListTimelineDatasource(); {0}.Init(\"{1}\", {2}, {3}, {4});", DataSourceVariableName, listId, text3, text2, text);
	}

	public static WebPartContextualInfo GetWebPartContextualInfo(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		WebPartContextualInfo webPartContextualInfo = new WebPartContextualInfo();
		WebPartRibbonContextualGroup webPartRibbonContextualGroup = new WebPartRibbonContextualGroup();
		WebPartRibbonTab webPartRibbonTab = new WebPartRibbonTab();
		webPartRibbonContextualGroup.Id = "Ribbon.ContextualTabs.Timeline";
		webPartRibbonContextualGroup.Command = "cxtTL";
		webPartRibbonContextualGroup.VisibilityContext = "WSSGeneral";
		webPartRibbonTab.Id = "Ribbon.Timeline";
		webPartRibbonTab.VisibilityContext = "WSSGeneral";
		webPartContextualInfo.ContextualGroups.Add(webPartRibbonContextualGroup);
		webPartContextualInfo.Tabs.Add(webPartRibbonTab);
		webPartContextualInfo.ConvertableToNormalTab = true;
		webPartContextualInfo.PageComponentId = SPRibbon.GetWebPartPageComponentId(webPart);
		return webPartContextualInfo;
	}

	internal string BuildLoadJSForTimeline(string datasourceStartupScript)
	{
		string innerMostContent = string.Format(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilScriptLoaded(\r\n    function()\r\n    {{\r\n        {0}\r\n        {1}\r\n        var ctxRibbon = SP.UI.Timeline.TimelinePageComponent.initialize({2}, \"{3}\");\r\n    }}\r\n    , \"{4}\");\r\nSP.SOD.executeFunc(\"{4}\", \"{5}\", null);", datasourceStartupScript, StartupScript, TimelineVariableName, ClientID, PinnacleRequiredFile, PinnacleRequiredType);
		return BuildLoadJS(innerMostContent);
	}

	internal string BuildLoadJS(string innerMostContent)
	{
		if (RequiredJSFiles.Count != RequiredJSTopLevelObjects.Count)
		{
			throw new InvalidOperationException();
		}
		string format = "\r\nExecuteOrDelayUntilScriptLoaded(\r\n    function()\r\n        {{\r\n            {0}\r\n        }},\r\n    \"{1}\");\r\nSP.SOD.executeFunc(\"{1}\", \"{2}\", null);\r\n";
		string text = innerMostContent;
		for (int num = RequiredJSFiles.Count - 1; num >= 0; num--)
		{
			string text2 = RequiredJSFiles[num];
			string text3 = RequiredJSTopLevelObjects[num];
			text = string.Format(CultureInfo.InvariantCulture, format, new object[3] { text, text2, text3 });
		}
		return text;
	}

	internal static string GetTimelineViewName(SPList list)
	{
		if (list == null)
		{
			ULS.SendTraceTag(2364379u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: List is null");
			return null;
		}
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder == null || !rootFolder.Exists)
		{
			ULS.SendTraceTag(2364380u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Root folder not found");
			return null;
		}
		string text = (string)rootFolder.GetProperty(SPTimelineWebPart.PropertyNameForSelectedView);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2364381u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: name of selected view is empty");
			string text2 = (string)rootFolder.GetProperty("TimelineDefaultView");
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(2364382u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: name of default view is empty");
				text2 = WebPartPageResource.GetString("Timeline_List_DefaultViewName");
			}
			else
			{
				ULS.SendTraceTag(2364383u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Found default view name'{0}'", text2);
			}
			return text2;
		}
		ULS.SendTraceTag(2364384u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Found selected view name '{0}'", text);
		return text;
	}

	internal static void SaveTimelineViewName(SPList list, string value)
	{
		if (list != null)
		{
			if (HttpContext.Current.Request.HttpMethod.ToUpperInvariant() == "POST" && list.ParentWeb.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
			{
				SPFolder rootFolder = list.RootFolder;
				if (rootFolder != null && rootFolder.Exists)
				{
					ULS.SendTraceTag(2364385u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Updating selected view name to '{0}'", value);
					rootFolder.SetProperty(SPTimelineWebPart.PropertyNameForSelectedView, value);
					rootFolder.Update();
				}
				else
				{
					ULS.SendTraceTag(2364386u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Root folder not found");
				}
			}
		}
		else
		{
			ULS.SendTraceTag(2364387u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: List is null");
		}
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.ApplicationPages.HierarchyTasks;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls.SharePointJsApiUtils.SPGantt;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

internal class GanttV4 : Control, IGantt
{
	private JSGrid m_grid;

	private string m_timelineView;

	private Panel _viewSelectorCtl;

	private CSRViewSelectorMenuPivotControl _viewPivotCtl;

	private GanttIntrinsicFields _ganttFields;

	private HierarchyIntrinsicFields _hierarchyFields;

	private SPList m_list;

	private SPView m_view;

	private SPWeb _web;

	private SPContext _spContext;

	private bool _inErrorState;

	private bool _supportsHierarchy;

	private SPGridInitGenerator _initGen;

	public SPListItemCollection DataSourceItemCollection { private get; set; }

	public DataTable DataSource { get; set; }

	public SPList DataSourceList => m_list;

	public bool RequiresData => !_supportsHierarchy;

	private bool CouldSupportTimeline
	{
		get
		{
			if (m_list != null)
			{
				return m_list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy;
			}
			return false;
		}
	}

	private WebPart WebPart => (WebPart)SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebPartPages.ListViewWebPart"));

	public GanttV4(string ID, SPList dataSourceList, SPView dataSourceView, GanttIntrinsicFields fields)
	{
		base.ID = ID;
		try
		{
			_spContext = SPContext.GetContext(Context);
			m_list = dataSourceList;
			m_view = dataSourceView;
			_web = SPControl.GetContextWeb(Context);
			_ganttFields = fields;
			_hierarchyFields = HierarchyIntrinsicFields.GetIntrinsicFieldsFromView(m_view);
			_supportsHierarchy = SPUtility.ContextCompatibilityLevel >= 15 && !string.IsNullOrEmpty(_hierarchyFields.ParentID) && !string.IsNullOrEmpty(_hierarchyFields.Order);
			if (dataSourceList == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "GanttNoList"));
			}
			if (!ValidateMinimumGanttColumns(dataSourceList))
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "GanttMissingFields"));
			}
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				_viewSelectorCtl = new Panel();
				Controls.Add(_viewSelectorCtl);
				_viewPivotCtl = new CSRViewSelectorMenuPivotControl
				{
					List = m_list
				};
				if (_viewPivotCtl.RenderContext.List != m_list)
				{
					_spContext.ForceUpdateViews = true;
				}
				Controls.Add(_viewPivotCtl);
			}
			m_grid = new JSGrid();
			m_grid.ID = "ListViewWebPartJSGrid";
			m_grid.IncludeGanttJavaScript = true;
			Controls.Add(m_grid);
			_initGen = new SPGridInitGenerator(m_list, m_view, _web)
			{
				HierarchyFields = (_supportsHierarchy ? _hierarchyFields : null)
			};
			Controls.Add(_initGen.Control);
		}
		catch (SPException ex)
		{
			SetErrorState(ex.Message);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (m_list != null && m_view != null && CouldSupportTimeline)
		{
			m_timelineView = TimelineControl.GetTimelineViewName(m_list);
			if (m_view.ViewSupportsTimeline)
			{
				int initialHeight = 0;
				TimelineControl timelineControl = new TimelineControl();
				Controls.AddAt(0, timelineControl);
				timelineControl.AddScriptBlockToPage(timelineControl.GenerateStandardListDatasource(m_list.ID.ToString(null, CultureInfo.InvariantCulture), m_timelineView, ref initialHeight));
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		try
		{
			if (_inErrorState)
			{
				return;
			}
			SPGridSerializerGenerator sPGridSerializerGenerator = new SPGridSerializerGenerator(m_list, m_view, _web);
			if (!_supportsHierarchy)
			{
				if (DataSourceItemCollection == null)
				{
					DataSourceItemCollection = m_list.GetItems(m_view);
				}
				sPGridSerializerGenerator.DataSourceItemCollection = DataSourceItemCollection;
				sPGridSerializerGenerator.DataSource = DataSource;
				_initGen.FilterLink = DataSourceItemCollection.FilterLink;
			}
			sPGridSerializerGenerator.EnableGanttPane(_ganttFields);
			string text = ((WebPart != null) ? WebPart.Qualifier : null);
			if (WebPart != null)
			{
				RenderClientContextScript(_web, m_list, m_view, WebPart);
				if (!_supportsHierarchy)
				{
					string text2 = sPGridSerializerGenerator.BuildPagingString(text);
					if (!string.IsNullOrEmpty(text2))
					{
						HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
						Controls.Add(htmlGenericControl);
						htmlGenericControl.InnerHtml = text2;
					}
				}
			}
			_initGen.AdditionalInitProperties = GetAdditionalInitProperties();
			m_grid.JsInitObject = _initGen.GetInitObject(text);
			m_grid.JSControllerClassName = "SP.GanttControl";
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				m_grid.JSFileToDelayFor = "SPGantt.js";
			}
			if (text != null)
			{
				m_grid.JSControllerInstanceName = _initGen.GetInstanceName(text);
			}
			m_grid.GridDataSerializer = (_supportsHierarchy ? null : sPGridSerializerGenerator.CreateGridSerializer());
			JsApiManager.RegisterJsApiScript(Page, Context);
			JsApiManager.RegisterApiOfType(ClientApi.SPGantt, Page);
			RegisterScript("JSGrid.js", localizable: false);
			RegisterScript("SPGantt.js", localizable: false);
			RegisterScript("datepicker.js", localizable: false);
			RegisterScript("SP.js", localizable: false);
			RegisterScript("SP.Runtime.js", localizable: false);
			RegisterScript("core.js", SPUtility.ContextCompatibilityLevel < 15);
			if (_viewSelectorCtl != null)
			{
				RegisterScript("clienttemplates.js", localizable: false);
			}
			m_grid.Height = ((WebPart != null && string.IsNullOrEmpty(WebPart.Height)) ? Unit.Pixel(500) : Unit.Percentage(100.0));
			if (!_supportsHierarchy)
			{
				SPRibbon.GetCurrent(Page)?.TrimHierarchyControls();
			}
		}
		catch (SPException ex)
		{
			SetErrorState(ex.Message);
		}
	}

	private void RegisterScript(string fileName, bool localizable)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ScriptLink.RegisterOnDemand(Page, fileName, localizable);
		}
		else
		{
			ScriptLink.RegisterScriptAfterUI(Page, fileName, localizable);
		}
	}

	private IEnumerable<KeyValuePair<string, object>> GetAdditionalInitProperties()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("startColumnName", _ganttFields.StartDate);
		dictionary.Add("finishColumnName", _ganttFields.EndDate);
		dictionary.Add("pctCompleteColumnName", _ganttFields.PercentComplete);
		dictionary.Add("selectedTimelineView", m_timelineView);
		dictionary.Add("showAddColumn", true);
		IEnumerable<KeyValuePair<string, object>> first = dictionary;
		first = ((!_supportsHierarchy) ? first.Concat(new Dictionary<string, object>
		{
			{
				"folderContentTypeId",
				_spContext.ViewContext.FolderContentTypeId.ToString()
			},
			{
				"viewRootFolder",
				_spContext.ViewContext.RootFolder
			}
		}) : first.Concat(new Dictionary<string, object> { 
		{
			"hierarchyTasksDataServiceUrl",
			HierarchyTasksService.GetServiceUrlFromWeb(_web)
		} }));
		if (_viewSelectorCtl != null)
		{
			first = first.Concat(new Dictionary<string, object>
			{
				{ "viewSelectorId", _viewSelectorCtl.ClientID },
				{ "viewTitle", m_view.Title },
				{
					"ViewSelectorPivotMenuOptions",
					new JavaScriptSerializer().Serialize(_viewPivotCtl.ViewPivotOptions)
				}
			});
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			string value;
			try
			{
				value = m_list.EditFormUrl;
			}
			catch (NullReferenceException)
			{
				value = m_list.RootFolder.ToString() + "/EditForm.aspx";
			}
			first = first.Concat(new Dictionary<string, object> { { "editFormUrl", value } });
		}
		return first;
	}

	private void SetErrorState(string errorMessage)
	{
		if (!_inErrorState)
		{
			Controls.Clear();
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.Attributes.Add("class", "ms-descriptiontext");
			htmlGenericControl.Style.Add("padding", "5px");
			htmlGenericControl.InnerText = errorMessage;
			Controls.Add(htmlGenericControl);
			_inErrorState = true;
		}
	}

	internal void RenderClientContextScript(SPWeb web, SPList list, SPView view, WebPart webPart)
	{
		string qualifier = webPart.Qualifier;
		string text = list.ID.ToString("B").ToUpperInvariant();
		string text2 = view.ID.ToString("B").ToUpperInvariant();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var ctx=new ContextInfo();");
		stringBuilder.AppendFormat("ctx.listBaseType='{0}';", list.BaseType);
		stringBuilder.AppendFormat("ctx.listTemplate='{0}';", list.BaseTemplate);
		stringBuilder.AppendFormat("ctx.listName='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(text));
		stringBuilder.AppendFormat("ctx.view='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
		stringBuilder.AppendFormat("ctx.listUrlDir='{0}';", SPEncode.UrlEncodeAsUrl(web.ServerRelativeUrl.TrimEnd('/') + "/" + SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.Path)));
		stringBuilder.AppendFormat("ctx.HttpPath='{0}';", SPHttpUtility.UrlPathEncodeEx(web.Url + "/_vti_bin/owssvr.dll?CS=65001", allowHashParameter: true));
		stringBuilder.AppendFormat("ctx.HttpRoot='{0}';", SPHttpUtility.UrlPathEncodeEx(web.Url, allowHashParameter: true));
		stringBuilder.AppendFormat("ctx.imagesPath='/" + SPUtility.ContextLayoutsFolder + "/images/';");
		stringBuilder.AppendFormat("ctx.PortalUrl='{0}';", SPHttpUtility.UrlPathEncodeEx(web.PortalUrl, allowHashParameter: true));
		stringBuilder.AppendFormat("ctx.SendToLocationName='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(list.SendToLocationName));
		stringBuilder.AppendFormat("ctx.SendToLocationUrl='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(list.SendToLocationName));
		stringBuilder.AppendFormat("ctx.RecycleBinEnabled='{0}';", web.Site.WebApplication.RecycleBinEnabled ? "1" : "0");
		OfficialFile.GetOfficialFileNames(web.Site.WebApplication, out var serializedNames);
		stringBuilder.AppendFormat("ctx.OfficialFileName='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(web.Site.WebApplication.OfficialFileName));
		stringBuilder.AppendFormat("ctx.OfficialFileNames='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(serializedNames));
		stringBuilder.AppendFormat("ctx.WriteSecurity='{0}';", list.WriteSecurity.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat("ctx.SiteTitle='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(web.Title));
		stringBuilder.AppendFormat("ctx.ListTitle='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(list.Title));
		stringBuilder.Append("if (ctx.PortalUrl=='') {{ ctx.PortalUrl=null; }}");
		string listItemDisplayFormPrefix = SPUtility.GetListItemDisplayFormPrefix(web);
		string text3 = "&RootFolder=" + list.RootFolder;
		string urlToEncode = listItemDisplayFormPrefix + "4&ListId=" + text;
		string urlToEncode2 = listItemDisplayFormPrefix + "6&ListId=" + text;
		string urlToEncode3 = listItemDisplayFormPrefix + "8&ListId=" + text + text3;
		stringBuilder.AppendFormat("ctx.displayFormUrl='{0}';", SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true));
		stringBuilder.AppendFormat("ctx.editFormUrl='{0}';", SPHttpUtility.UrlPathEncodeEx(urlToEncode2, allowHashParameter: true));
		stringBuilder.AppendFormat("ctx.newFormUrl='{0}';", SPHttpUtility.UrlPathEncodeEx(urlToEncode3, allowHashParameter: true));
		stringBuilder.Append("ctx.isWebEditorPreview=0;");
		if (view.IsXslView)
		{
			stringBuilder.Append("ctx.isXslView=true;");
		}
		stringBuilder.AppendFormat("ctx.ctxId='{0}';", qualifier);
		stringBuilder.AppendFormat("if (g_ViewIdToViewCounterMap['{0}']==null) {{ g_ViewIdToViewCounterMap['{0}']='{1}'; }};", text2, qualifier);
		if (web.CurrentUser != null)
		{
			stringBuilder.AppendFormat("ctx.CurrentUserId={0};", web.CurrentUser.ID);
		}
		if (list.EnableModeration)
		{
			stringBuilder.Append("ctx.isModerated=true;");
		}
		if (list.ForceCheckout)
		{
			stringBuilder.Append("ctx.isForceCheckout=true;");
		}
		if (list.EnableMinorVersions)
		{
			stringBuilder.Append("ctx.EnableMinorVersions=true;");
		}
		if (list.EnableVersioning)
		{
			stringBuilder.Append("ctx.verEnabled=1;");
		}
		if ((view.Flags & 0x1000) != 0)
		{
			stringBuilder.Append("ctx.recursiveView=true;");
		}
		if (list.WorkflowsAssociated)
		{
			stringBuilder.Append("ctx.WorkflowsAssociated=true;");
		}
		if (list.HasExternalDataSource)
		{
			stringBuilder.Append("ctx.ExternalDataList=true;");
		}
		if (list.ContentTypesEnabled)
		{
			stringBuilder.Append("ctx.ContentTypesEnabled=true;");
		}
		stringBuilder.AppendFormat("ctx{0}=g_ctxDict['ctx{0}']=ctx;", qualifier);
		if (SPContext.GetContext(Context).Web.UIVersion >= 15)
		{
			stringBuilder.Append("SP.SOD.executeFunc(\"SPGantt.js\", \"undefined\", null);");
		}
		SPPageContentManager.RegisterStartupScript(webPart, typeof(GanttV4), "ContextInfo" + qualifier, stringBuilder.ToString());
	}

	protected virtual bool ValidateMinimumGanttColumns(SPList list)
	{
		if (list.Fields.GetField(_ganttFields.StartDate, bThrowException: false) == null || !list.Fields.GetField(_ganttFields.StartDate).IsDateTimeField || list.Fields.GetField(_ganttFields.EndDate, bThrowException: false) == null || !list.Fields.GetField(_ganttFields.EndDate).IsDateTimeField || list.Fields.GetField(_ganttFields.Title, bThrowException: false) == null || list.Fields.GetField(_ganttFields.Title).Type != SPFieldType.Text)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(_ganttFields.PercentComplete) && (list.Fields.GetField(_ganttFields.PercentComplete, bThrowException: false) == null || (list.Fields.GetField(_ganttFields.PercentComplete).Type != SPFieldType.Number && list.Fields.GetField(_ganttFields.PercentComplete).Type != SPFieldType.Integer)))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(_ganttFields.Predecessors) && (!(list.Fields.GetField(_ganttFields.Predecessors, bThrowException: false) is SPFieldLookup { AllowMultipleValues: not false } sPFieldLookup) || !SPUtility.TryParseGuid(sPFieldLookup.LookupList, out var guid) || guid != list.ID))
		{
			return false;
		}
		if (_supportsHierarchy)
		{
			if (!string.IsNullOrEmpty(_hierarchyFields.ParentID) && (!(list.Fields.GetField(_hierarchyFields.ParentID, bThrowException: false) is SPFieldLookup { AllowMultipleValues: false } sPFieldLookup2) || !SPUtility.TryParseGuid(sPFieldLookup2.LookupList, out var guid2) || guid2 != list.ID))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(_hierarchyFields.Order) && (list.Fields.GetField(_hierarchyFields.Order, bThrowException: false) == null || list.Fields.GetField(_hierarchyFields.Order).Type != SPFieldType.Number))
			{
				return false;
			}
		}
		return true;
	}

	private string GetPredecessorsColumnName()
	{
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<ViewData>" + m_view.ViewData + "</ViewData>"));
		string result = null;
		while (xmlTextReader.Read())
		{
			if (string.Compare(xmlTextReader.LocalName, "FieldRef", StringComparison.OrdinalIgnoreCase) == 0)
			{
				string attribute = xmlTextReader.GetAttribute("Type");
				if (!string.IsNullOrEmpty(attribute) && string.Compare(attribute, "GanttPredecessors", StringComparison.OrdinalIgnoreCase) == 0)
				{
					result = xmlTextReader.GetAttribute("Name");
				}
			}
		}
		return result;
	}
}

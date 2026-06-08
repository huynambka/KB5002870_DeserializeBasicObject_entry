using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AjaxCalendarView : SPCalendarBase
{
	private const string PICKER_DIALOG_INFO_V4 = "\r\nfunction __spPickerDialogFunc(type, id, add){{\r\n    function dlgCallback(xml){{\r\n      if (xml != null) {{\r\n          var sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(type, id);\r\n          sel.selectEntities(xml, add);\r\n      }}\r\n    }}\r\n    var sDialogUrl = (type == 1 ? '{0}' : '{1}');\r\n    var sFeatures='{2}';\r\n    var rv=commonShowModalDialog(sDialogUrl, sFeatures, dlgCallback);\r\n}}";

	private const string PICKER_DIALOG_INFO = "\r\nfunction __spPickerDialogFunc(type, id, add){{\r\n    function dlgCallback(dialogResult, xml){{\r\n      if (xml != null) {{\r\n          var sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(type, id);\r\n          sel.selectEntities(xml, add);\r\n      }}\r\n    }}\r\n    var sDialogUrl = (type == 1 ? '{0}' : '{1}');\r\n    var options = {{ title: \"{2}\", width: {3}, height: {4}, resizeable: true, url: sDialogUrl, dialogReturnValueCallback: dlgCallback }};\r\n    var rv = EnsureScriptParams(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.showModalDialog\", options); \r\n}}";

	private const string BODY_ONLOAD_SCRIPT = "function _spAjaxOnLoadWait{0}(){{\r\n function _spAjaxCalendarInit{0}(){{\r\n   SP.UI.ApplicationPages.CalendarContainerFactory.create(document.getElementById('{1}'),{5},'{2}','{3}',{6}); \r\n }}\r\n EnsureScript(\"sp.ui.applicationpages.calendar.js\", typeof(sp_ui_applicationpages_calendar_initialize), _spAjaxCalendarInit{0});\r\n}}\r\n_spBodyOnLoadFunctionNames.push(\"_spAjaxOnLoadWait{0}\");";

	private const string CalendarSelectorVisibilityContext = "WSSCalendarSelector";

	private const string CalendarGroupViewVisibilityContext = "WSSCalendarGroupView";

	private const string CalendarSelectorPeopleVisibilityContext = "WSSCalendarSelectorPeople";

	private const string CalendarSelectorResourceVisibilityContext = "WSSCalendarSelectorResource";

	private string IMAGE_PATH = "/" + SPUtility.ContextLayoutsFolder + "/images/";

	private string m_viewType = "month";

	private string m_ctxid = string.Empty;

	private CalendarContext m_cctx;

	private ICalendarAccessor m_accessor;

	private ICalendarAccessorManager m_manager;

	private object m_dataSource;

	private SPList m_list;

	private SPView m_view;

	private static SPRegionalSettings Settings => SPContext.Current.RegionalSettings;

	private ICalendarAccessor DefaultAccessor
	{
		get
		{
			while (m_accessor == null)
			{
				if (m_dataSource is SPCalendarDataSource && TargetView != null)
				{
					m_accessor = new DefaultCalendarListAccessor(TargetView);
					break;
				}
				string displayFormUrl = base.FormDialogUrl + "/" + base.DisplayItemFormUrl;
				if (m_dataSource is IDataSource dataSource)
				{
					DataSourceView view = dataSource.GetView(ViewType);
					view.Select(base.SelectArguments, base.OnDataSourceViewSelectCallback);
					IEnumerable<ISPCalendarItem> dataSource2 = from object obj in base.EventDataSet
						let item = obj as ISPCalendarItem
						where item != null
						select item;
					m_accessor = new UserDataSourceAccessor(dataSource2, displayFormUrl);
					break;
				}
				SPCalendarItemCollection sPCalendarItemCollection = m_dataSource as SPCalendarItemCollection;
				if (sPCalendarItemCollection == null)
				{
					sPCalendarItemCollection = new SPCalendarItemCollection();
				}
				m_accessor = new UserDataSourceAccessor(sPCalendarItemCollection, displayFormUrl);
			}
			return m_accessor;
		}
	}

	private bool PeopleEnabled
	{
		get
		{
			if (TargetList != null)
			{
				return TargetList.EnablePeopleSelector;
			}
			return false;
		}
	}

	private bool ResourceEnabled
	{
		get
		{
			if (TargetList != null)
			{
				return TargetList.EnableResourceSelector;
			}
			return false;
		}
	}

	private ICalendarAccessorManager AccessorManager
	{
		get
		{
			if (TargetView != null && m_manager == null)
			{
				m_manager = CalendarService.GetAccessorManager(TargetView);
			}
			return m_manager;
		}
	}

	private SPList TargetList
	{
		get
		{
			if (m_list == null && m_dataSource is SPCalendarDataSource sPCalendarDataSource)
			{
				m_list = sPCalendarDataSource.List;
			}
			return m_list;
		}
	}

	private SPView TargetView
	{
		get
		{
			if (m_view == null && TargetList != null && base.ViewName != null)
			{
				m_view = TargetList.Views[new Guid(base.ViewName)];
			}
			return m_view;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("month")]
	[Description("Initial view scope for this calendar.")]
	public string ViewType
	{
		get
		{
			switch (m_viewType)
			{
			case "weekgroup":
			case "daygroup":
				if (PeopleEnabled || ResourceEnabled)
				{
					return m_viewType;
				}
				return "month";
			case "month":
			case "week":
			case "day":
				return m_viewType;
			default:
				return "month";
			}
		}
		set
		{
			m_viewType = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("Instance id for this calendar.")]
	public string CtxId
	{
		get
		{
			return m_ctxid;
		}
		set
		{
			m_ctxid = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		m_cctx = new CalendarContext(CtxId);
		m_cctx.AddAccessor(DefaultAccessor);
		if (TargetList != null && TargetView != null)
		{
			m_cctx.AttachList(TargetView);
			if (AccessorManager.AggregationEnabled)
			{
				foreach (Guid availableAccessorID in AccessorManager.AvailableAccessorIDs)
				{
					m_cctx.AddAccessor(AccessorManager.GetAccessorByID(availableAccessorID));
				}
			}
		}
		Control control;
		if (SPContext.Current.Web != null && SPContext.Current.Web.UIVersion == 3)
		{
			if (!PeopleEnabled)
			{
				Parent.FindControl("PeopleSelector").Visible = false;
			}
			if (!ResourceEnabled)
			{
				Parent.FindControl("ResourceSelector").Visible = false;
			}
		}
		else
		{
			control = Parent.FindControl("PeopleSelector");
			if (control != null)
			{
				if (ViewType == "weekgroup" || ViewType == "daygroup")
				{
					m_cctx.SharedPickerClientId = control.ClientID;
				}
				else
				{
					control.Visible = false;
				}
			}
		}
		control = Parent.FindControl("ExpandCollapse");
		if (control != null && ViewType != "month" && ViewType != "weekgroup")
		{
			control.Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		SPWeb web = SPContext.Current.Web;
		if (Page == null || web == null)
		{
			return;
		}
		ScriptLink.RegisterOnDemand(Page, "SP.UI.ApplicationPages.Calendar.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "inplview.js", localizable: false);
		m_cctx.IsPostBack = Page.IsPostBack;
		m_cctx.AM12String = m_DateOptions.GetTimeStringFromPattern(new DateTime(2000, 1, 1, 0, 0, 0), Settings.Time24);
		SPPageContentManager.RegisterStartupScript(Page, typeof(AjaxCalendarView), ClientID, CreateBodyOnLoadScript(web));
		if (TargetList != null && TargetView != null)
		{
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "PICKER_DIALOG_FUNC") && (PeopleEnabled || ResourceEnabled))
			{
				RegisterPickerDialogInfo(TargetList.ResourceListId, web.ServerRelativeUrl);
			}
			AccessorManager.UpdateExcludeAccessorIDs(AccessorManager.ExcludeAccessorIDs);
			RegisterContext(web);
		}
		else
		{
			RegisterFakeContext();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (DataSourceID.Length == 0 && DataSource == null && SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.SPCalendarView")) is SPCalendarView sPCalendarView)
		{
			m_dataSource = sPCalendarView.DataSource;
			sPCalendarView.DataSource = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		InitCalendar();
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			if (!PeopleEnabled && !ResourceEnabled)
			{
				current.TrimById("Ribbon.Calendar.Calendar.Selector", "WSSCalendarSelector");
				current.TrimById("Ribbon.Calendar.Calendar.Scope.WeekGroup", "WSSCalendarGroupView");
				current.TrimById("Ribbon.Calendar.Calendar.Scope.DayGroup", "WSSCalendarGroupView");
			}
			else if (!PeopleEnabled)
			{
				current.TrimById("Ribbon.Calendar.Calendar.Selector.People", "WSSCalendarSelectorPeople");
				current.DisableVisibilityContext("WSSCalendarGroupView");
				current.DisableVisibilityContext("WSSCalendarSelector");
				current.DisableVisibilityContext("WSSCalendarSelectorResource");
			}
			else if (!ResourceEnabled)
			{
				current.TrimById("Ribbon.Calendar.Calendar.Selector.Resource", "WSSCalendarSelectorResource");
				current.DisableVisibilityContext("WSSCalendarGroupView");
				current.DisableVisibilityContext("WSSCalendarSelector");
				current.DisableVisibilityContext("WSSCalendarSelectorPeople");
			}
			else
			{
				current.DisableVisibilityContext("WSSCalendarGroupView");
				current.DisableVisibilityContext("WSSCalendarSelector");
				current.DisableVisibilityContext("WSSCalendarSelectorPeople");
				current.DisableVisibilityContext("WSSCalendarSelectorResource");
			}
			if (!SPContext.Current.Site.WebApplication.WebService.AllowAggregationCalendar)
			{
				current.TrimById("Ribbon.Calendar.Calendar.Settings.AddCalendar");
			}
		}
		string script = "var _fV4Calendar= true;";
		SPPageContentManager.RegisterStartupScript(Page, typeof(AjaxCalendarView), "v4calendarflag", script);
	}

	protected override void RenderCalendar(HtmlTextWriter output)
	{
		output.WriteBeginTag("div");
		output.WriteAttribute("id", ClientID);
		output.WriteAttribute("class", "ms-acal-rootdiv");
		output.Write('>');
		output.Write(CalendarService.GenerateTable(Settings, m_DateOptions, ViewType, TargetList));
		output.WriteEndTag("div");
	}

	private string CreateBodyOnLoadScript(SPWeb web)
	{
		return string.Format(CultureInfo.InvariantCulture, "function _spAjaxOnLoadWait{0}(){{\r\n function _spAjaxCalendarInit{0}(){{\r\n   SP.UI.ApplicationPages.CalendarContainerFactory.create(document.getElementById('{1}'),{5},'{2}','{3}',{6}); \r\n }}\r\n EnsureScript(\"sp.ui.applicationpages.calendar.js\", typeof(sp_ui_applicationpages_calendar_initialize), _spAjaxCalendarInit{0});\r\n}}\r\n_spBodyOnLoadFunctionNames.push(\"_spAjaxOnLoadWait{0}\");", CtxId, ClientID, ViewType, SPHttpUtility.EcmaScriptStringLiteralEncode(GetSelectedDate()), "SP.UI.ApplicationPages.Calendar.js", m_cctx.GenerateJSON(), SupportsStartupData(web) ? CreateStartupData(ViewType, GetSelectedDate()) : "null");
	}

	private bool SupportsStartupData(SPWeb web)
	{
		if ((PeopleEnabled || ResourceEnabled) && Page.IsPostBack && web.UIVersion < 4)
		{
			return false;
		}
		return true;
	}

	private string CreateStartupData(string viewType, string selectedDate)
	{
		CalendarQueryResponse calendarQueryResponse;
		if (!PeopleEnabled && ResourceEnabled)
		{
			calendarQueryResponse = CalendarService.CreateStartupResponse(viewType, selectedDate);
		}
		else
		{
			Dictionary<string, string> entityParameter = CalendarListAccessor.GetEntityParameter(TargetList, SPRequestParameterUtility.TryGetValueCheckType<int>(HttpContext.Current.Request, "AccountId"));
			calendarQueryResponse = CalendarService.CreateStartupResponse(DefaultAccessor, entityParameter, viewType, selectedDate);
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return "[" + javaScriptSerializer.Serialize(calendarQueryResponse) + "]";
	}

	private void RegisterFakeContext()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("ctx{0}={{}};", CtxId);
		SPPageContentManager.RegisterStartupScript(Page, typeof(AjaxCalendarView), "ContextInfo" + CtxId, stringBuilder.ToString());
	}

	private void RegisterContext(SPWeb web)
	{
		SPList targetList = TargetList;
		if (targetList != null)
		{
			string text = targetList.ID.ToString();
			string ctxId = CtxId;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ctx=new ContextInfo();");
			stringBuilder.AppendFormat("ctx.listBaseType={0};", (int)targetList.BaseType);
			stringBuilder.AppendFormat("ctx.listTemplate=\"{0}\";", (int)targetList.BaseTemplate);
			stringBuilder.AppendFormat("ctx.listName=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			stringBuilder.AppendFormat("ctx.view=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(base.ViewName));
			stringBuilder.AppendFormat("ctx.listUrlDir=\"{0}\";", SPEncode.UrlEncodeAsUrl(web.ServerRelativeUrl.TrimEnd('/') + "/" + targetList.RootFolder.Url));
			stringBuilder.AppendFormat("ctx.HttpPath=\"{0}\";", SPHttpUtility.UrlPathEncode(web.Url + "/_vti_bin/owssvr.dll?CS=65001", allowHashParameter: true));
			stringBuilder.AppendFormat("ctx.HttpRoot=\"{0}\";", SPHttpUtility.UrlPathEncode(web.Url, allowHashParameter: true));
			stringBuilder.AppendFormat("ctx.imagesPath=\"{0}\";", IMAGE_PATH);
			stringBuilder.AppendFormat("ctx.PortalUrl=\"{0}\";", SPHttpUtility.UrlPathEncode(web.PortalUrl, allowHashParameter: true));
			stringBuilder.AppendFormat("ctx.SendToLocationName=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(targetList.SendToLocationName));
			stringBuilder.AppendFormat("ctx.SendToLocationUrl=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(targetList.SendToLocationUrl));
			stringBuilder.AppendFormat("ctx.RecycleBinEnabled=\"{0}\";", web.Site.WebApplication.RecycleBinEnabled ? "1" : "0");
			OfficialFile.GetOfficialFileNames(web.Site.WebApplication, out var serializedNames);
			stringBuilder.AppendFormat("ctx.OfficialFileName=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(web.Site.WebApplication.OfficialFileName));
			stringBuilder.AppendFormat("ctx.OfficialFileNames=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(serializedNames));
			stringBuilder.AppendFormat("ctx.WriteSecurity=\"{0}\";", targetList.WriteSecurity.ToString(CultureInfo.InvariantCulture));
			stringBuilder.AppendFormat("ctx.SiteTitle=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(web.Title));
			stringBuilder.AppendFormat("ctx.ListTitle=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(targetList.Title));
			stringBuilder.Append("if (ctx.PortalUrl == \"\") ctx.PortalUrl = null;");
			string listItemDisplayFormPrefix = SPUtility.GetListItemDisplayFormPrefix(web);
			string text2 = "&RootFolder=" + targetList.RootFolder;
			string urlToEncode = listItemDisplayFormPrefix + "4&ListId=" + text;
			string urlToEncode2 = listItemDisplayFormPrefix + "6&ListId=" + text;
			string urlToEncode3 = listItemDisplayFormPrefix + "8&ListId=" + text + text2;
			stringBuilder.AppendFormat("ctx.displayFormUrl=\"{0}\";", SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true));
			stringBuilder.AppendFormat("ctx.editFormUrl=\"{0}\";", SPHttpUtility.UrlPathEncode(urlToEncode2, allowHashParameter: true));
			stringBuilder.AppendFormat("ctx.newFormUrl=\"{0}\";", SPHttpUtility.UrlPathEncode(urlToEncode3, allowHashParameter: true));
			stringBuilder.Append("ctx.isWebEditorPreview=0;");
			stringBuilder.Append("ctx.isXslView=false;");
			stringBuilder.AppendFormat("ctx.ctxId={0};", "\"" + ctxId + "\"");
			stringBuilder.AppendFormat("if (g_ViewIdToViewCounterMap[\"{0}\"] == null){{g_ViewIdToViewCounterMap[\"{0}\"]={1}}};", base.ViewName, "\"" + ctxId + "\"");
			if (web.CurrentUser != null)
			{
				stringBuilder.AppendFormat("ctx.CurrentUserId={0};", web.CurrentUser.ID);
			}
			if (targetList.EnableModeration)
			{
				stringBuilder.Append("ctx.isModerated=true;");
			}
			if (targetList.ForceCheckout)
			{
				stringBuilder.Append("ctx.isForceCheckout=true;");
			}
			if (targetList.EnableMinorVersions)
			{
				stringBuilder.Append("ctx.EnableMinorVersions=true;");
			}
			if (targetList.EnableVersioning)
			{
				stringBuilder.Append("ctx.verEnabled=1;");
			}
			if (targetList.WorkflowsAssociated)
			{
				stringBuilder.Append("ctx.WorkflowsAssociated=true;");
			}
			if (targetList.HasExternalDataSource)
			{
				stringBuilder.Append("ctx.ExternalDataList=true;");
			}
			if (targetList.ContentTypesEnabled)
			{
				stringBuilder.Append("ctx.ContentTypesEnabled=true;");
			}
			stringBuilder.AppendFormat("ctx{0}=ctx;", ctxId);
			stringBuilder.AppendFormat("g_ctxDict['ctx{0}']=ctx;", ctxId);
			if (web.UIVersion >= 4)
			{
				stringBuilder.AppendFormat("ExecuteOrDelayUntilScriptLoaded(function(){{if (!ctx{0}.clvp) return;ctx{0}.clvp.wpq = 'WebPart{0}';ctx{0}.clvp.fnOnCommitPopup = function(result){{if (result == 1)SP.UI.ApplicationPages.CalendarInstanceRepository.lookupInstance(\"{0}\").refreshItems();}}}}, \"inplview.js\");", ctxId);
			}
			SPPageContentManager.RegisterStartupScript(Page, typeof(AjaxCalendarView), "ContextInfo" + ctxId, stringBuilder.ToString());
		}
	}

	private void RegisterPickerDialogInfo(string resourceListId, string url)
	{
		string empty = string.Empty;
		string text = SPUtility.ContextLayoutsFolder + "/";
		EntityEditorWithPicker entityEditorWithPicker = new EntityEditorWithPicker();
		entityEditorWithPicker.MultiSelect = true;
		entityEditorWithPicker.DialogImage = "/" + text + "images/ppeople.gif";
		entityEditorWithPicker.DialogTitle = SPResource.GetString("ResourcePickerDialogTitle");
		entityEditorWithPicker.CustomProperty = resourceListId;
		PeopleEditor peopleEditor = new PeopleEditor();
		peopleEditor.MultiSelect = true;
		peopleEditor.SelectionSet = "User,SPGroup";
		if (!url.EndsWith("/", StringComparison.Ordinal))
		{
			url += "/";
		}
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(url, allowHashParameter: false) + text + PickerDialog.GetPickerDialogPage(entityEditorWithPicker, typeof(ResourcePickerDialog), entityEditorWithPicker.DialogTitle, null, entityEditorWithPicker.DialogImage));
		string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(url, allowHashParameter: false) + text + PickerDialog.GetPickerDialogPage(peopleEditor, typeof(PeoplePickerDialog), peopleEditor.DialogTitle, null, peopleEditor.DialogImage));
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			empty = string.Format(CultureInfo.InvariantCulture, "\r\nfunction __spPickerDialogFunc(type, id, add){{\r\n    function dlgCallback(dialogResult, xml){{\r\n      if (xml != null) {{\r\n          var sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(type, id);\r\n          sel.selectEntities(xml, add);\r\n      }}\r\n    }}\r\n    var sDialogUrl = (type == 1 ? '{0}' : '{1}');\r\n    var options = {{ title: \"{2}\", width: {3}, height: {4}, resizeable: true, url: sDialogUrl, dialogReturnValueCallback: dlgCallback }};\r\n    var rv = EnsureScriptParams(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.showModalDialog\", options); \r\n}}", text2, text3, entityEditorWithPicker.DialogTitle, peopleEditor.DialogWidth.ToString(CultureInfo.InvariantCulture), peopleEditor.DialogHeight.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			string format = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : {0}px; dialogHeight : {1}px;";
			if (!peopleEditor.IsIE55Plus())
			{
				format = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width={0}px,height={1}px";
			}
			format = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				peopleEditor.DialogWidth.ToString(CultureInfo.InvariantCulture),
				peopleEditor.DialogHeight.ToString(CultureInfo.InvariantCulture)
			});
			empty = string.Format(CultureInfo.InvariantCulture, "\r\nfunction __spPickerDialogFunc(type, id, add){{\r\n    function dlgCallback(xml){{\r\n      if (xml != null) {{\r\n          var sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(type, id);\r\n          sel.selectEntities(xml, add);\r\n      }}\r\n    }}\r\n    var sDialogUrl = (type == 1 ? '{0}' : '{1}');\r\n    var sFeatures='{2}';\r\n    var rv=commonShowModalDialog(sDialogUrl, sFeatures, dlgCallback);\r\n}}", new object[3] { text2, text3, format });
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(AjaxCalendarView), "PICKER_DIALOG_FUNC", empty);
	}
}

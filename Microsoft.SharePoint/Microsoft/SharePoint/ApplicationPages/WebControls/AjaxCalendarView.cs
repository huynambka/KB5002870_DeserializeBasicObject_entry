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

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D32 RID: 3378
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AjaxCalendarView : SPCalendarBase
	{
		// Token: 0x06009030 RID: 36912 RVA: 0x003E79F8 File Offset: 0x003E5BF8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.m_cctx = new CalendarContext(this.CtxId);
			this.m_cctx.AddAccessor(this.DefaultAccessor);
			if (this.TargetList != null && this.TargetView != null)
			{
				this.m_cctx.AttachList(this.TargetView);
				if (this.AccessorManager.AggregationEnabled)
				{
					foreach (Guid guid in this.AccessorManager.AvailableAccessorIDs)
					{
						this.m_cctx.AddAccessor(this.AccessorManager.GetAccessorByID(guid));
					}
				}
			}
			Control control;
			if (SPContext.Current.Web != null && SPContext.Current.Web.UIVersion == 3)
			{
				if (!this.PeopleEnabled)
				{
					this.Parent.FindControl("PeopleSelector").Visible = false;
				}
				if (!this.ResourceEnabled)
				{
					this.Parent.FindControl("ResourceSelector").Visible = false;
				}
			}
			else
			{
				control = this.Parent.FindControl("PeopleSelector");
				if (control != null)
				{
					if (this.ViewType == "weekgroup" || this.ViewType == "daygroup")
					{
						this.m_cctx.SharedPickerClientId = control.ClientID;
					}
					else
					{
						control.Visible = false;
					}
				}
			}
			control = this.Parent.FindControl("ExpandCollapse");
			if (control != null && this.ViewType != "month" && this.ViewType != "weekgroup")
			{
				control.Visible = false;
			}
		}

		// Token: 0x06009031 RID: 36913 RVA: 0x003E7B98 File Offset: 0x003E5D98
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			SPWeb web = SPContext.Current.Web;
			if (this.Page != null && web != null)
			{
				ScriptLink.RegisterOnDemand(this.Page, "SP.UI.ApplicationPages.Calendar.js", false);
				ScriptLink.RegisterOnDemand(this.Page, "inplview.js", false);
				this.m_cctx.IsPostBack = this.Page.IsPostBack;
				this.m_cctx.AM12String = this.m_DateOptions.GetTimeStringFromPattern(new DateTime(2000, 1, 1, 0, 0, 0), AjaxCalendarView.Settings.Time24);
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(AjaxCalendarView), this.ClientID, this.CreateBodyOnLoadScript(web));
				if (this.TargetList != null && this.TargetView != null)
				{
					if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, "PICKER_DIALOG_FUNC") && (this.PeopleEnabled || this.ResourceEnabled))
					{
						this.RegisterPickerDialogInfo(this.TargetList.ResourceListId, web.ServerRelativeUrl);
					}
					this.AccessorManager.UpdateExcludeAccessorIDs(this.AccessorManager.ExcludeAccessorIDs);
					this.RegisterContext(web);
					return;
				}
				this.RegisterFakeContext();
			}
		}

		// Token: 0x06009032 RID: 36914 RVA: 0x003E7CB8 File Offset: 0x003E5EB8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (this.DataSourceID.Length == 0 && this.DataSource == null)
			{
				SPCalendarView spcalendarView = SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.SPCalendarView")) as SPCalendarView;
				if (spcalendarView != null)
				{
					this.m_dataSource = spcalendarView.DataSource;
					spcalendarView.DataSource = null;
				}
			}
		}

		// Token: 0x06009033 RID: 36915 RVA: 0x003E7D08 File Offset: 0x003E5F08
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			base.InitCalendar();
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current != null)
			{
				if (!this.PeopleEnabled && !this.ResourceEnabled)
				{
					current.TrimById("Ribbon.Calendar.Calendar.Selector", "WSSCalendarSelector");
					current.TrimById("Ribbon.Calendar.Calendar.Scope.WeekGroup", "WSSCalendarGroupView");
					current.TrimById("Ribbon.Calendar.Calendar.Scope.DayGroup", "WSSCalendarGroupView");
				}
				else if (!this.PeopleEnabled)
				{
					current.TrimById("Ribbon.Calendar.Calendar.Selector.People", "WSSCalendarSelectorPeople");
					current.DisableVisibilityContext("WSSCalendarGroupView");
					current.DisableVisibilityContext("WSSCalendarSelector");
					current.DisableVisibilityContext("WSSCalendarSelectorResource");
				}
				else if (!this.ResourceEnabled)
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
			string text = "var _fV4Calendar= true;";
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(AjaxCalendarView), "v4calendarflag", text);
		}

		// Token: 0x17002B3F RID: 11071
		// (get) Token: 0x06009034 RID: 36916 RVA: 0x003E7E62 File Offset: 0x003E6062
		private static SPRegionalSettings Settings
		{
			get
			{
				return SPContext.Current.RegionalSettings;
			}
		}

		// Token: 0x06009035 RID: 36917 RVA: 0x003E7E70 File Offset: 0x003E6070
		protected override void RenderCalendar(HtmlTextWriter output)
		{
			output.WriteBeginTag("div");
			output.WriteAttribute("id", this.ClientID);
			output.WriteAttribute("class", "ms-acal-rootdiv");
			output.Write('>');
			output.Write(CalendarService.GenerateTable(AjaxCalendarView.Settings, this.m_DateOptions, this.ViewType, this.TargetList));
			output.WriteEndTag("div");
		}

		// Token: 0x06009036 RID: 36918 RVA: 0x003E7EE0 File Offset: 0x003E60E0
		private string CreateBodyOnLoadScript(SPWeb web)
		{
			return string.Format(CultureInfo.InvariantCulture, "function _spAjaxOnLoadWait{0}(){{\r\n function _spAjaxCalendarInit{0}(){{\r\n   SP.UI.ApplicationPages.CalendarContainerFactory.create(document.getElementById('{1}'),{5},'{2}','{3}',{6}); \r\n }}\r\n EnsureScript(\"sp.ui.applicationpages.calendar.js\", typeof(sp_ui_applicationpages_calendar_initialize), _spAjaxCalendarInit{0});\r\n}}\r\n_spBodyOnLoadFunctionNames.push(\"_spAjaxOnLoadWait{0}\");", new object[]
			{
				this.CtxId,
				this.ClientID,
				this.ViewType,
				SPHttpUtility.EcmaScriptStringLiteralEncode(base.GetSelectedDate()),
				"SP.UI.ApplicationPages.Calendar.js",
				this.m_cctx.GenerateJSON(),
				this.SupportsStartupData(web) ? this.CreateStartupData(this.ViewType, base.GetSelectedDate()) : "null"
			});
		}

		// Token: 0x06009037 RID: 36919 RVA: 0x003E7F68 File Offset: 0x003E6168
		private bool SupportsStartupData(SPWeb web)
		{
			return (!this.PeopleEnabled && !this.ResourceEnabled) || !this.Page.IsPostBack || web.UIVersion >= 4;
		}

		// Token: 0x06009038 RID: 36920 RVA: 0x003E7F94 File Offset: 0x003E6194
		private string CreateStartupData(string viewType, string selectedDate)
		{
			CalendarQueryResponse calendarQueryResponse;
			if (!this.PeopleEnabled && this.ResourceEnabled)
			{
				calendarQueryResponse = CalendarService.CreateStartupResponse(viewType, selectedDate);
			}
			else
			{
				Dictionary<string, string> entityParameter = CalendarListAccessor.GetEntityParameter(this.TargetList, SPRequestParameterUtility.TryGetValueCheckType<int>(HttpContext.Current.Request, "AccountId"));
				calendarQueryResponse = CalendarService.CreateStartupResponse(this.DefaultAccessor, entityParameter, viewType, selectedDate);
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return "[" + javaScriptSerializer.Serialize(calendarQueryResponse) + "]";
		}

		// Token: 0x17002B40 RID: 11072
		// (get) Token: 0x06009039 RID: 36921 RVA: 0x003E814C File Offset: 0x003E634C
		private ICalendarAccessor DefaultAccessor
		{
			get
			{
				while (this.m_accessor == null)
				{
					if (this.m_dataSource is SPCalendarDataSource && this.TargetView != null)
					{
						this.m_accessor = new DefaultCalendarListAccessor(this.TargetView);
						break;
					}
					string text = base.FormDialogUrl + "/" + base.DisplayItemFormUrl;
					IDataSource dataSource = this.m_dataSource as IDataSource;
					if (dataSource != null)
					{
						DataSourceView view = dataSource.GetView(this.ViewType);
						view.Select(base.SelectArguments, new DataSourceViewSelectCallback(base.OnDataSourceViewSelectCallback));
						IEnumerable<ISPCalendarItem> enumerable = from object obj in base.EventDataSet
							let item = obj as ISPCalendarItem
							where item != null
							select item;
						this.m_accessor = new UserDataSourceAccessor(enumerable, text);
						break;
					}
					SPCalendarItemCollection spcalendarItemCollection = this.m_dataSource as SPCalendarItemCollection;
					if (spcalendarItemCollection == null)
					{
						spcalendarItemCollection = new SPCalendarItemCollection();
					}
					this.m_accessor = new UserDataSourceAccessor(spcalendarItemCollection, text);
				}
				return this.m_accessor;
			}
		}

		// Token: 0x17002B41 RID: 11073
		// (get) Token: 0x0600903A RID: 36922 RVA: 0x003E828F File Offset: 0x003E648F
		private bool PeopleEnabled
		{
			get
			{
				return this.TargetList != null && this.TargetList.EnablePeopleSelector;
			}
		}

		// Token: 0x17002B42 RID: 11074
		// (get) Token: 0x0600903B RID: 36923 RVA: 0x003E82A6 File Offset: 0x003E64A6
		private bool ResourceEnabled
		{
			get
			{
				return this.TargetList != null && this.TargetList.EnableResourceSelector;
			}
		}

		// Token: 0x17002B43 RID: 11075
		// (get) Token: 0x0600903C RID: 36924 RVA: 0x003E82BD File Offset: 0x003E64BD
		private ICalendarAccessorManager AccessorManager
		{
			get
			{
				if (this.TargetView != null && this.m_manager == null)
				{
					this.m_manager = CalendarService.GetAccessorManager(this.TargetView);
				}
				return this.m_manager;
			}
		}

		// Token: 0x17002B44 RID: 11076
		// (get) Token: 0x0600903D RID: 36925 RVA: 0x003E82E8 File Offset: 0x003E64E8
		private SPList TargetList
		{
			get
			{
				if (this.m_list == null)
				{
					SPCalendarDataSource spcalendarDataSource = this.m_dataSource as SPCalendarDataSource;
					if (spcalendarDataSource != null)
					{
						this.m_list = spcalendarDataSource.List;
					}
				}
				return this.m_list;
			}
		}

		// Token: 0x17002B45 RID: 11077
		// (get) Token: 0x0600903E RID: 36926 RVA: 0x003E8320 File Offset: 0x003E6520
		private SPView TargetView
		{
			get
			{
				if (this.m_view == null && this.TargetList != null && base.ViewName != null)
				{
					this.m_view = this.TargetList.Views[new Guid(base.ViewName)];
				}
				return this.m_view;
			}
		}

		// Token: 0x17002B46 RID: 11078
		// (get) Token: 0x0600903F RID: 36927 RVA: 0x003E836C File Offset: 0x003E656C
		// (set) Token: 0x06009040 RID: 36928 RVA: 0x003E83EF File Offset: 0x003E65EF
		[Bindable(true)]
		[DefaultValue("month")]
		[Category("Data")]
		[Description("Initial view scope for this calendar.")]
		public string ViewType
		{
			get
			{
				string viewType;
				if ((viewType = this.m_viewType) != null)
				{
					if (!(viewType == "weekgroup") && !(viewType == "daygroup"))
					{
						if (viewType == "month" || viewType == "week" || viewType == "day")
						{
							return this.m_viewType;
						}
					}
					else
					{
						if (this.PeopleEnabled || this.ResourceEnabled)
						{
							return this.m_viewType;
						}
						return "month";
					}
				}
				return "month";
			}
			set
			{
				this.m_viewType = value;
			}
		}

		// Token: 0x17002B47 RID: 11079
		// (get) Token: 0x06009041 RID: 36929 RVA: 0x003E83F8 File Offset: 0x003E65F8
		// (set) Token: 0x06009042 RID: 36930 RVA: 0x003E8400 File Offset: 0x003E6600
		[Category("Data")]
		[DefaultValue("")]
		[Bindable(true)]
		[Description("Instance id for this calendar.")]
		public string CtxId
		{
			get
			{
				return this.m_ctxid;
			}
			set
			{
				this.m_ctxid = value;
			}
		}

		// Token: 0x06009043 RID: 36931 RVA: 0x003E840C File Offset: 0x003E660C
		private void RegisterFakeContext()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("ctx{0}={{}};", this.CtxId);
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(AjaxCalendarView), "ContextInfo" + this.CtxId, stringBuilder.ToString());
		}

		// Token: 0x06009044 RID: 36932 RVA: 0x003E845C File Offset: 0x003E665C
		private void RegisterContext(SPWeb web)
		{
			SPList targetList = this.TargetList;
			if (targetList == null)
			{
				return;
			}
			string text = targetList.ID.ToString();
			string ctxId = this.CtxId;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ctx=new ContextInfo();");
			stringBuilder.AppendFormat("ctx.listBaseType={0};", (int)targetList.BaseType);
			stringBuilder.AppendFormat("ctx.listTemplate=\"{0}\";", (int)targetList.BaseTemplate);
			stringBuilder.AppendFormat("ctx.listName=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			stringBuilder.AppendFormat("ctx.view=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(base.ViewName));
			stringBuilder.AppendFormat("ctx.listUrlDir=\"{0}\";", SPEncode.UrlEncodeAsUrl(web.ServerRelativeUrl.TrimEnd(new char[] { '/' }) + "/" + targetList.RootFolder.Url));
			stringBuilder.AppendFormat("ctx.HttpPath=\"{0}\";", SPHttpUtility.UrlPathEncode(web.Url + "/_vti_bin/owssvr.dll?CS=65001", true));
			stringBuilder.AppendFormat("ctx.HttpRoot=\"{0}\";", SPHttpUtility.UrlPathEncode(web.Url, true));
			stringBuilder.AppendFormat("ctx.imagesPath=\"{0}\";", this.IMAGE_PATH);
			stringBuilder.AppendFormat("ctx.PortalUrl=\"{0}\";", SPHttpUtility.UrlPathEncode(web.PortalUrl, true));
			stringBuilder.AppendFormat("ctx.SendToLocationName=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(targetList.SendToLocationName));
			stringBuilder.AppendFormat("ctx.SendToLocationUrl=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(targetList.SendToLocationUrl));
			stringBuilder.AppendFormat("ctx.RecycleBinEnabled=\"{0}\";", web.Site.WebApplication.RecycleBinEnabled ? "1" : "0");
			string text2;
			OfficialFile.GetOfficialFileNames(web.Site.WebApplication, out text2);
			stringBuilder.AppendFormat("ctx.OfficialFileName=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(web.Site.WebApplication.OfficialFileName));
			stringBuilder.AppendFormat("ctx.OfficialFileNames=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
			stringBuilder.AppendFormat("ctx.WriteSecurity=\"{0}\";", targetList.WriteSecurity.ToString(CultureInfo.InvariantCulture));
			stringBuilder.AppendFormat("ctx.SiteTitle=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(web.Title));
			stringBuilder.AppendFormat("ctx.ListTitle=\"{0}\";", SPHttpUtility.EcmaScriptStringLiteralEncode(targetList.Title));
			stringBuilder.Append("if (ctx.PortalUrl == \"\") ctx.PortalUrl = null;");
			string listItemDisplayFormPrefix = SPUtility.GetListItemDisplayFormPrefix(web);
			string text3 = "&RootFolder=" + targetList.RootFolder;
			string text4 = listItemDisplayFormPrefix + "4&ListId=" + text;
			string text5 = listItemDisplayFormPrefix + "6&ListId=" + text;
			string text6 = listItemDisplayFormPrefix + "8&ListId=" + text + text3;
			stringBuilder.AppendFormat("ctx.displayFormUrl=\"{0}\";", SPHttpUtility.UrlPathEncode(text4, true));
			stringBuilder.AppendFormat("ctx.editFormUrl=\"{0}\";", SPHttpUtility.UrlPathEncode(text5, true));
			stringBuilder.AppendFormat("ctx.newFormUrl=\"{0}\";", SPHttpUtility.UrlPathEncode(text6, true));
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
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(AjaxCalendarView), "ContextInfo" + ctxId, stringBuilder.ToString());
		}

		// Token: 0x06009045 RID: 36933 RVA: 0x003E8878 File Offset: 0x003E6A78
		private void RegisterPickerDialogInfo(string resourceListId, string url)
		{
			string text = string.Empty;
			string text2 = SPUtility.ContextLayoutsFolder + "/";
			EntityEditorWithPicker entityEditorWithPicker = new EntityEditorWithPicker();
			entityEditorWithPicker.MultiSelect = true;
			entityEditorWithPicker.DialogImage = "/" + text2 + "images/ppeople.gif";
			entityEditorWithPicker.DialogTitle = SPResource.GetString("ResourcePickerDialogTitle", new object[0]);
			entityEditorWithPicker.CustomProperty = resourceListId;
			PeopleEditor peopleEditor = new PeopleEditor();
			peopleEditor.MultiSelect = true;
			peopleEditor.SelectionSet = "User,SPGroup";
			if (!url.EndsWith("/", StringComparison.Ordinal))
			{
				url += "/";
			}
			string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(url, false) + text2 + PickerDialog.GetPickerDialogPage(entityEditorWithPicker, typeof(ResourcePickerDialog), entityEditorWithPicker.DialogTitle, null, entityEditorWithPicker.DialogImage));
			string text4 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(url, false) + text2 + PickerDialog.GetPickerDialogPage(peopleEditor, typeof(PeoplePickerDialog), peopleEditor.DialogTitle, null, peopleEditor.DialogImage));
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				text = string.Format(CultureInfo.InvariantCulture, "\r\nfunction __spPickerDialogFunc(type, id, add){{\r\n    function dlgCallback(dialogResult, xml){{\r\n      if (xml != null) {{\r\n          var sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(type, id);\r\n          sel.selectEntities(xml, add);\r\n      }}\r\n    }}\r\n    var sDialogUrl = (type == 1 ? '{0}' : '{1}');\r\n    var options = {{ title: \"{2}\", width: {3}, height: {4}, resizeable: true, url: sDialogUrl, dialogReturnValueCallback: dlgCallback }};\r\n    var rv = EnsureScriptParams(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.showModalDialog\", options); \r\n}}", new object[]
				{
					text3,
					text4,
					entityEditorWithPicker.DialogTitle,
					peopleEditor.DialogWidth.ToString(CultureInfo.InvariantCulture),
					peopleEditor.DialogHeight.ToString(CultureInfo.InvariantCulture)
				});
			}
			else
			{
				string text5 = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : {0}px; dialogHeight : {1}px;";
				if (!peopleEditor.IsIE55Plus())
				{
					text5 = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width={0}px,height={1}px";
				}
				text5 = string.Format(CultureInfo.InvariantCulture, text5, new object[]
				{
					peopleEditor.DialogWidth.ToString(CultureInfo.InvariantCulture),
					peopleEditor.DialogHeight.ToString(CultureInfo.InvariantCulture)
				});
				text = string.Format(CultureInfo.InvariantCulture, "\r\nfunction __spPickerDialogFunc(type, id, add){{\r\n    function dlgCallback(xml){{\r\n      if (xml != null) {{\r\n          var sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(type, id);\r\n          sel.selectEntities(xml, add);\r\n      }}\r\n    }}\r\n    var sDialogUrl = (type == 1 ? '{0}' : '{1}');\r\n    var sFeatures='{2}';\r\n    var rv=commonShowModalDialog(sDialogUrl, sFeatures, dlgCallback);\r\n}}", new object[] { text3, text4, text5 });
			}
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(AjaxCalendarView), "PICKER_DIALOG_FUNC", text);
		}

		// Token: 0x040050BE RID: 20670
		private const string PICKER_DIALOG_INFO_V4 = "\r\nfunction __spPickerDialogFunc(type, id, add){{\r\n    function dlgCallback(xml){{\r\n      if (xml != null) {{\r\n          var sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(type, id);\r\n          sel.selectEntities(xml, add);\r\n      }}\r\n    }}\r\n    var sDialogUrl = (type == 1 ? '{0}' : '{1}');\r\n    var sFeatures='{2}';\r\n    var rv=commonShowModalDialog(sDialogUrl, sFeatures, dlgCallback);\r\n}}";

		// Token: 0x040050BF RID: 20671
		private const string PICKER_DIALOG_INFO = "\r\nfunction __spPickerDialogFunc(type, id, add){{\r\n    function dlgCallback(dialogResult, xml){{\r\n      if (xml != null) {{\r\n          var sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(type, id);\r\n          sel.selectEntities(xml, add);\r\n      }}\r\n    }}\r\n    var sDialogUrl = (type == 1 ? '{0}' : '{1}');\r\n    var options = {{ title: \"{2}\", width: {3}, height: {4}, resizeable: true, url: sDialogUrl, dialogReturnValueCallback: dlgCallback }};\r\n    var rv = EnsureScriptParams(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.showModalDialog\", options); \r\n}}";

		// Token: 0x040050C0 RID: 20672
		private const string BODY_ONLOAD_SCRIPT = "function _spAjaxOnLoadWait{0}(){{\r\n function _spAjaxCalendarInit{0}(){{\r\n   SP.UI.ApplicationPages.CalendarContainerFactory.create(document.getElementById('{1}'),{5},'{2}','{3}',{6}); \r\n }}\r\n EnsureScript(\"sp.ui.applicationpages.calendar.js\", typeof(sp_ui_applicationpages_calendar_initialize), _spAjaxCalendarInit{0});\r\n}}\r\n_spBodyOnLoadFunctionNames.push(\"_spAjaxOnLoadWait{0}\");";

		// Token: 0x040050C1 RID: 20673
		private const string CalendarSelectorVisibilityContext = "WSSCalendarSelector";

		// Token: 0x040050C2 RID: 20674
		private const string CalendarGroupViewVisibilityContext = "WSSCalendarGroupView";

		// Token: 0x040050C3 RID: 20675
		private const string CalendarSelectorPeopleVisibilityContext = "WSSCalendarSelectorPeople";

		// Token: 0x040050C4 RID: 20676
		private const string CalendarSelectorResourceVisibilityContext = "WSSCalendarSelectorResource";

		// Token: 0x040050C5 RID: 20677
		private string IMAGE_PATH = "/" + SPUtility.ContextLayoutsFolder + "/images/";

		// Token: 0x040050C6 RID: 20678
		private string m_viewType = "month";

		// Token: 0x040050C7 RID: 20679
		private string m_ctxid = string.Empty;

		// Token: 0x040050C8 RID: 20680
		private CalendarContext m_cctx;

		// Token: 0x040050C9 RID: 20681
		private ICalendarAccessor m_accessor;

		// Token: 0x040050CA RID: 20682
		private ICalendarAccessorManager m_manager;

		// Token: 0x040050CB RID: 20683
		private object m_dataSource;

		// Token: 0x040050CC RID: 20684
		private SPList m_list;

		// Token: 0x040050CD RID: 20685
		private SPView m_view;
	}
}

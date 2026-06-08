using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal.States;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SMObjectList : WebControl, ISmtPageControl, ICallbackEventHandler, IPostBackEventHandler
{
	public delegate void GoToEventHandler(object sender, SMGoToEventArgs e);

	public delegate void NewRelatedContextEventHandler(object sender, SMContextEventArgs e);

	public delegate void ClearRelatedContextEventHandler(object sender, EventArgs e);

	public delegate void RefreshTreeAfterDeleteEventHandler(object sender, SMRefreshEventArgs e);

	public const string NewCmd = "NewItem";

	public const string NewItemFolderCmd = "NewItemFolder";

	public const string NewContainer = "NewContainer";

	public const string UpLoadFileCmd = "UpLoadFile";

	public const string NewFolderCmd = "NewFolder";

	public const string DeleteContainersCmd = "DeleteContainers";

	public const string DeleteItemsCmd = "DeleteItems";

	public const string DeleteCmd = "SmtDelete";

	public const string EcbDeleteCmd = "EcbDelete";

	public const string CopyCmd = "Copy";

	public const string MoveCmd = "Move";

	public const string UpCmd = "Up";

	public const string ActionCmd = "SmtAction";

	public const string CheckOutCmd = "SmtCheckOut";

	public const string CheckInCmd = "SmtCheckIn";

	public const string UndoCheckOutCmd = "SmtUndoCheckOut";

	public const string ApproveCmd = "SmtApprove";

	public const string DenyCmd = "SmtDeny";

	public const string PublishCmd = "SmtPublish";

	public const string UnpublishCmd = "SmtUnPublish";

	public const string SubmitApprovalCmd = "SmtSubmitApproval";

	public const string FilterCmd = "Filter";

	public const string SettingsCmd = "Settings";

	public const string GoToCmd = "Goto";

	public const string ViewRelatedCmd = "ViewRelated";

	public const string RecycleBinCmd = "RecycleBin";

	public const string FilterOn = "FilterOn";

	public const string FilterOff = "FilterOff";

	public const string SortCmd = "Sort";

	public const string FilterSelection = "FilterSelection";

	public const string AddFavorites = "AddFavorites";

	public const string ViewSelection = "ViewSelection";

	public const string Reports = "Reports";

	public const string SortAscending = "ASC";

	public const string SortDescending = "DESC";

	private const string CallBackDelim = ";";

	internal const int DefaultPageSize = 100;

	internal const int DefaultThumbnailColumns = 4;

	internal const int DefaultThumbnailRows = 2;

	private const string FilterMenuTemplateId = "SmtGridViewFilterMenuTemplate";

	internal const string SelectedItem = "SMItem";

	internal const string RadioButtonItem = "SMRadioItem";

	private const string MenuPrefixForObjectList = "OL";

	private const string SelectedValueScriptFormatMask = "\r\nfunction SmtGetSelectedValue(chooserId,colname,controlid)\r\n{{ \r\n   var chooser;    var choosers = document.body.getElementsByTagName(\"select\") \r\n   for(var i=0; i<choosers.length; i++) \r\n    {{     if(choosers[i].id.indexOf(chooserId) >= 0) \r\n      {{ \r\n        chooser=choosers[i]; \r\n        break; \r\n     }} \r\n   }} \r\n   if(chooser != null)   {{\r\n        theForm.{0:S}.value = chooser.options[chooser.selectedIndex].value;\r\n        theForm.{1:S}.value = colname;\r\n        __doPostBack(controlid,'{2}');   }}\r\n}}\r\n";

	private const string EcbDeleteTargetHiddenFieldName = "OLEcbDeleteTarget";

	internal const string DeleteOrRecycleHiddenFieldName = "SmtDeleteOrRecycle";

	private const string ToolbarDeleteScriptMask = "function SmtDelete( smtObjectId, control )\n{{\n    var nonwebmess = theForm.{0:S}.value;\n    var webmess = '{1:S}';\n    var proceed;\n    var selItems;\n    var sourceId = smtObjectId;\n    if(control == SiteManagerRadioSelection)\n    {{\n        smtObjectId = SmtGridSelectPivotObject();\n        sourceId = smtObjectId;\n    }}\n    else    {{\n        if(smtObjectId == null)\n        {{\n            if(1 > SmtGridGetSelectedItemCount(SiteManagerSelectItemName)) return;\n            selItems = SmtGridGetSelectedItems(SiteManagerSelectItemName); \n            sourceId = SmtPickerGetHighestTypeObjectId( selItems ); \n        }}\n    }}\n    if(sourceId.indexOf(\"SPWeb\") == 0 || sourceId.indexOf(\"Area\") == 0) \n    {{\n        proceed = confirm(webmess);\n    }}\n    else \n    {{\n\r        proceed = confirm(nonwebmess); \n    }}\n    if(proceed)\n    {{\n        if(smtObjectId != null && smtObjectId != '')\n        {{\n            theForm.{2:S}.value = smtObjectId;\n        }}\n        {3:S}\n    }}\n}}\n";

	private const string ToolbarDeleteScriptKey = "SmtDelete";

	private const string AddToFavoritesScript = "function SmtBookMarkSite(url, title)\n\r{\n    if (document.all)    {\n        window.external.AddFavorite(url, title);\n        //window.open(url,'_self','',true);\n    }\n    else if (window.sidebar)     {\n        //var p = window.sidebar.addPanel(title, url, '')\n        window.open(url,'_self','');\n    }\n}\n";

	private const string AddToFavoritesScriptKey = "SmtBookMarkSite";

	private const string ShowLinkScript = "function SmtShowLink(url)\n\r{\n    if (document.all)    {\n        window.open(url,'_self','',true);\n    }\n    else if (window.sidebar)     {\n        window.open(url,'_self','');\n    }\n}\n";

	private const string ShowLinkScriptKey = "SmtShowLink";

	private const string CheckInOutScriptMask = "function SmtCheckOut( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n    {{\n         theForm.{0:S}.value = smtObjectId; \n         if(controlid == null) controlid = '{9:S}'; \n    }}\n    __doPostBack(controlid,'{1:S}'); \n}}\nfunction SmtUndoCheckOut( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n        theForm.{0:S}.value = smtObjectId;\n        if(controlid == null) controlid = '{9:S}'; \n    }}\n   __doPostBack(controlid,'{2:S}');\n}}\nfunction SmtCheckIn( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n       theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{3:S}{10:S}' + rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtCheckIn',features,commentcb,args ); \n}}\nfunction SmtApprove( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n       theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{4:S}{10:S}'+ rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtApprove',features,commentcb,args ); \n}}\nfunction SmtPublish( smtObjectId, controlid )\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n      theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{5:S}{10:S}'+ rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtPublish',features,commentcb,args ); \n}}\nfunction SmtUnPublish( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n      theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{6:S}{10:S}'+ rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    if(confirm('{12:S}') == 0) return; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtUnpublish',features,commentcb,args ); \n}}\nfunction SmtSubmitApproval( smtObjectId, controlid )\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n      theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{7:S}{10:S}' + rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtSubmitApproval',features,commentcb,args ); \n}}\nfunction SmtDeny( smtObjectId, controlid )\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n       theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{8:S}{10:S}' + rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtDeny',features,commentcb,args ); \n}}\n";

	private const string CheckInOutKey = "SmtCheckInOutPublishUnPublishKey";

	private const string CheckInOutObjectHiddenFieldName = "SmtCheckInOutPublishUnPublish";

	private const string CommentDialogUrlHiddenFieldName = "SmtCommentDialogUrl";

	private const string DialogFeaturesIE = "dialogwidth:460px;dialogheight:300px;resizable:yes;status:no;location:no;menubar:no;help:no";

	private const string DialogFeaturesFirefox = "dialogwidth:460;dialogheight:300;resizable:yes";

	private const string DialogFeaturesOther = "width=460,height=300,resizable=yes,menubar=no,location=no,left=300,top=200,scrollbars=no,status=no";

	private const string FilterValueHiddenFieldName = "FilterValue";

	private const string FilterColumnHiddenFieldName = "FilterColumn";

	private const string SelectedItemBgColorHiddenFieldName = "SmtSelectedItemBgColor";

	private const string SelectedItemDefaultBgColor = "lightblue";

	private const string DropDownListScriptKey = "chooser";

	internal const string ContextName = "Context";

	internal const string ViewContentContextPropertyName = "SmtContext";

	internal const string ViewRelatedParam = "vr";

	internal const string ViewRelatedModeParam = "vrmode";

	internal const string ReportsModeParam = "rptmode";

	internal const string ReportsModePropertyName = "CurrentQueryId";

	internal const string ViewRelatedModePropertyName = "IsParentPageInRelatedMode";

	internal const string ViewRelatedContextParam = "ViewRelatedContextParam";

	internal const string ViewRelatedContextPropertyName = "SmtContext";

	internal const string ViewRelatedMasterPivotPropertyName = "ViewRelatedMasterPivot";

	internal const string DatasourceModifications = "DataSourceModifications";

	internal const string DatasourceModificationsPropertyName = "DataSourceModificationCount";

	internal const string DatasourcePageSize = "DataSourcePageSize";

	internal const string DatasourcePageSizePropertyName = "PageSize";

	internal const string CancelSortingParam = "CancelSort";

	internal const string CancelSortingPropertyName = "CancelSortOperation";

	internal const string CancelPagingParam = "CancelPaging";

	internal const string CancelPagingPropertyName = "CancelPageOperation";

	internal const string ShowHiddenListsParam = "ShowHiddenLists";

	internal const string ShowHiddenListsPropertyName = "ShowHiddenLists";

	internal const string ShowWebFoldersParam = "ShowWebFolders";

	internal const string ShowWebFoldersPropertyName = "ShowWebFolders";

	internal const string ShowWebListsParam = "ShowListFolders";

	internal const string ShowWebListsPropertyName = "ShowListFolders";

	internal const string ShowListFoldersParam = "ShowListFolders";

	internal const string ShowListFoldersPropertyName = "ShowListFolders";

	internal const string PageIndexParam = "pgidx";

	internal const string PageIndexPropertyName = "PageIndex";

	internal const string PageSizeParam = "pgsz";

	internal const string PageSizePropertyName = "PageIndex";

	internal const string SortFieldParam = "sort";

	internal const string SortFieldPropertyName = "SortExpression";

	internal const string SortDirectionParam = "dir";

	internal const string SortDirectionPropertyName = "SortDirection";

	internal const string ListViewNameParam = "lvn";

	internal const string ListViewNamePropertyName = "ListViewName";

	internal const string QueryParams = "SmtQueryParameters";

	internal const string QueryParamsPropertyName = "SmtQueryParameters";

	internal const string LroQueryParam = "lro";

	internal const string LroPropertyName = "LROContext";

	private const string IsReportsView = "IsReportsView";

	private const string ErrorReportingState = "ErrorReportingState";

	private const string LroCtxt = "LroCtxt";

	private const string SmtContextKey = "SmtContext";

	private const string SiteKey = "ObjectListSiteContext";

	private const string ListViewNameKey = "SmtChosenView";

	private const string ExplicitViewNameKey = "SmtExplicitChosenView";

	private const string SortExpressionKey = "SortExpression";

	private const string SortDirectionKey = "SortDirection";

	private const string ViewRelatedContextKey = "RelatedContext";

	private const string HeaderCssClassKey = "HeaderCssClass";

	private const string DetailCssClassKey = "DetailCssClass";

	private const string ColumnsAcrossKey = "SmtColumnsAcross";

	private const string ThumbnailRowsKey = "SmtThumbnailRows";

	private const string PageSizeKey = "PageSize";

	private const bool DefaultShowHiddenLists = false;

	private const string KeyShl = "KeyShl";

	private const bool DefaultShowWebLists = true;

	private const string KeySwl = "KeySwl";

	private const bool DefaultShowWebFolders = false;

	private const string KeySwf = "KeySwf";

	private const bool DefaultShowListFolders = true;

	private const string KeySlf = "KeySlf";

	private static int maxpagesize = 1000;

	private static string queryParameters = "QueryParameters";

	private SmtContextManager smtContextManager;

	private string postbackEventHandlerId = string.Empty;

	private DateTime startObjectListTime = DateTime.Now;

	private SmtStateMap statemap;

	private SmtState stateobj;

	private string filterMode = "FilterOff";

	private string filterColumn = string.Empty;

	private Toolbar toolbar;

	private SmtGridView grid1;

	private SmtEcbMenu smtEcbMenu;

	private string toolbarDeleteScript;

	private string ecbCheckInOutScript;

	private string selectedValueScript;

	public static readonly object EventNew = new object();

	public static readonly object EventGoTo = new object();

	public static readonly object EventRefresh = new object();

	public static readonly object EventFilter = new object();

	public static readonly object EventRelated = new object();

	public static readonly object EventClearRelated = new object();

	internal SMObjectList relatedviewMasterControl;

	internal SMObjectList relatedViewDetailsControl;

	private string selitembgcolor;

	private bool cancelsort;

	private bool cancelpaging;

	private bool isviewrelatedmode;

	private string secondaryPurpose;

	private bool isconfigured;

	private SMDataSource smdsc;

	private int dsmodcount;

	private SPSite spsite;

	private string sourceParameter = string.Empty;

	private string eventArgument;

	public static string RecycleBinIcon => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/recycbin.gif");

	public static string NewObjectIcon => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/newitem.gif");

	public static string IconSortAscending => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/rsort.gif");

	public static string IconSortDescending => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/sort.gif");

	public static string IconBeginFilter => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/tbfilter.gif");

	public static string IconChangeFilter => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/filter.gif");

	public static string IconStopFilter => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/filter.gif");

	public static string IconDelete => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/delete.gif");

	public static string IconEdit => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/edititem.gif");

	public static string IconCopy => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/copy16.gif");

	public static string IconDisabled => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/warn_lg.gif");

	public static string IconMove => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/upload.gif");

	public static string IconFavorites => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/star.gif");

	public static string IconViews => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/desview.gif");

	public char CtlIdSeparator => base.IdSeparator;

	public static int MaxPageSize => maxpagesize;

	public SMQueryParams SmtQueryParameters
	{
		get
		{
			return ViewState[queryParameters] as SMQueryParams;
		}
		set
		{
			ViewState[queryParameters] = value;
		}
	}

	public string CurrentQueryId
	{
		get
		{
			if (SmtQueryParameters == null)
			{
				return string.Empty;
			}
			return SmtQueryParameters.QueryId;
		}
		set
		{
			SetReportProperties(value);
		}
	}

	internal SmtContextManager SmtContextManager
	{
		get
		{
			if (smtContextManager == null)
			{
				smtContextManager = new SmtContextManager();
			}
			return smtContextManager;
		}
		set
		{
			smtContextManager = value;
		}
	}

	public string PostBackEventHandlerId
	{
		get
		{
			return postbackEventHandlerId;
		}
		set
		{
			postbackEventHandlerId = value;
		}
	}

	private static string CommentDialogBaseUrl => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("SmtCommentsDialog.aspx");

	public string SelectedItemBackgroundColor
	{
		get
		{
			if (selitembgcolor != null)
			{
				return selitembgcolor;
			}
			return "lightblue";
		}
		set
		{
			selitembgcolor = value;
		}
	}

	public bool CancelSortOperation
	{
		get
		{
			return cancelsort;
		}
		set
		{
			cancelsort = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}

	public bool CancelPageOperation
	{
		get
		{
			return cancelpaging;
		}
		set
		{
			cancelpaging = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}

	public override bool Visible
	{
		get
		{
			return base.Visible;
		}
		set
		{
			base.Visible = value;
			toolbar.Visible = base.Visible;
			((Control)(object)grid1).Visible = base.Visible;
		}
	}

	public string State
	{
		get
		{
			if (stateobj != null)
			{
				return stateobj.Name;
			}
			return string.Empty;
		}
		set
		{
			statemap = SmtStateMap.GetStateMap(Purpose);
			stateobj = statemap[value];
		}
	}

	public bool IsParentPageInRelatedMode
	{
		get
		{
			return isviewrelatedmode;
		}
		set
		{
			isviewrelatedmode = value;
		}
	}

	internal bool IsReportsViewSelected
	{
		get
		{
			if (ViewState["IsReportsView"] == null)
			{
				ViewState["IsReportsView"] = false;
			}
			return (bool)ViewState["IsReportsView"];
		}
		set
		{
			ViewState["IsReportsView"] = value;
		}
	}

	internal bool IsErrorReportingState
	{
		get
		{
			if (ViewState["ErrorReportingState"] == null)
			{
				ViewState["ErrorReportingState"] = false;
			}
			return (bool)ViewState["ErrorReportingState"];
		}
		set
		{
			ViewState["ErrorReportingState"] = value;
		}
	}

	internal SPList SmtReportsList
	{
		get
		{
			SPList list = null;
			if (PublishingWeb.IsPublishingWeb(SiteContext.RootWeb))
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SiteContext.RootWeb);
				if (CommonUtilities.TryGetListByInternalID(SiteContext.RootWeb, publishingWeb.SiteCollectionReportsListId, out list))
				{
					return list;
				}
				ULS.SendTraceTag(947155814u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.SmtReportsList: Reports List was not provisioned");
			}
			return null;
		}
	}

	internal string LROContext
	{
		get
		{
			if (ViewState["LroCtxt"] == null)
			{
				return string.Empty;
			}
			return ViewState["LroCtxt"] as string;
		}
		set
		{
			ViewState["LroCtxt"] = value;
		}
	}

	internal string CurrentView
	{
		get
		{
			string result = ListViewName;
			if (IsReportsViewSelected)
			{
				result = SiteManagerUtils.GetStringFromResourceFileIfExists(SmtQueryParameters.QueryTitle);
			}
			else if (!string.IsNullOrEmpty(ExplicitViewName))
			{
				result = ExplicitViewName;
			}
			return result;
		}
	}

	public string Purpose
	{
		get
		{
			if (ViewState["ObjectListSuperState"] == null)
			{
				ViewState["ObjectListSuperState"] = "Structure";
			}
			return ViewState["ObjectListSuperState"] as string;
		}
		set
		{
			ViewState["ObjectListSuperState"] = value;
		}
	}

	public string SecondaryPurpose
	{
		get
		{
			return secondaryPurpose;
		}
		set
		{
			secondaryPurpose = value;
		}
	}

	internal bool IsConfigured
	{
		get
		{
			return isconfigured;
		}
		set
		{
			isconfigured = value;
		}
	}

	internal SMDataSource DataSource => smdsc;

	public int DataSourceModificationCount
	{
		get
		{
			return dsmodcount;
		}
		set
		{
			dsmodcount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}

	public Toolbar ObjectToolbar
	{
		get
		{
			return toolbar;
		}
		set
		{
			toolbar = value;
		}
	}

	public SmtGridView ObjectGridView
	{
		get
		{
			return grid1;
		}
		set
		{
			if (value != null)
			{
				grid1 = value;
			}
			else
			{
				value = null;
			}
		}
	}

	public string SmtContext
	{
		get
		{
			return ViewState["SmtContext"] as string;
		}
		set
		{
			EnsureChildControls();
			if (Page.IsPostBack)
			{
				previousSmtContext = ViewState["SmtContext"] as string;
				ViewState["SmtContext"] = value;
				if (ViewState["SmtContext"] == null || !((string)ViewState["SmtContext"]).Equals(previousSmtContext))
				{
					smdsc.FilterExpression = string.Empty;
					smdsc.FilterParameters.Clear();
					CancelSortOperation = true;
					SortExpression = string.Empty;
					SortDirection = "ASC";
					CancelPageOperation = true;
					PageIndex = 0;
					ListViewName = string.Empty;
					LROContext = string.Empty;
				}
			}
			else
			{
				previousSmtContext = value;
				ViewState["SmtContext"] = value;
			}
			EnsureChildControls();
		}
	}

	public SPSite SiteContext
	{
		get
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Expected O, but got Unknown
			if (spsite == null)
			{
				spsite = SPContext.Current.Site;
				if (ViewState["ObjectListSiteContext"] != null && ViewState["ObjectListSiteContext"] is string)
				{
					Guid guid = new Guid((string)ViewState["ObjectListSiteContext"]);
					if (!guid.Equals(spsite.ID))
					{
						if (spsite != null && spsite.ID != SPContext.Current.Site.ID)
						{
							spsite.Close();
						}
						spsite = new SPSite(guid);
					}
				}
			}
			return spsite;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			Guid iD = value.ID;
			ViewState["ObjectListSiteContext"] = iD.ToString();
			if (spsite != null && spsite.ID != SPContext.Current.Site.ID && spsite.ID != value.ID)
			{
				spsite.Close();
			}
			spsite = value;
		}
	}

	public string ListViewName
	{
		get
		{
			return ViewState["SmtChosenView"] as string;
		}
		set
		{
			ViewState["SmtChosenView"] = value;
		}
	}

	public string ExplicitViewName
	{
		get
		{
			return ViewState["SmtExplicitChosenView"] as string;
		}
		set
		{
			ViewState["SmtExplicitChosenView"] = value;
		}
	}

	public string SortExpression
	{
		get
		{
			if (ViewState["SortExpression"] != null)
			{
				return ViewState["SortExpression"] as string;
			}
			return string.Empty;
		}
		set
		{
			ViewState["SortExpression"] = value;
		}
	}

	public string SortDirection
	{
		get
		{
			if (ViewState["SortDirection"] != null)
			{
				return ViewState["SortDirection"] as string;
			}
			return "ASC";
		}
		set
		{
			switch (value)
			{
			case "ASC":
			case "DESC":
				ViewState["SortDirection"] = value;
				break;
			}
		}
	}

	public string ViewRelatedContext
	{
		get
		{
			return ViewState["RelatedContext"] as string;
		}
		set
		{
			if (ViewState["SmtContext"] == null || (string)ViewState["RelatedContext"] != value)
			{
				smdsc.FilterExpression = string.Empty;
				smdsc.FilterParameters.Clear();
				CancelSortOperation = true;
				SortExpression = string.Empty;
				SortDirection = "ASC";
				CancelPageOperation = true;
				((GridView)(object)ObjectGridView).PageIndex = 0;
			}
			ViewState["RelatedContext"] = value;
			string stateName = SmtStateMap.DetermineState(this);
			stateobj = statemap[stateName];
		}
	}

	public string SourceParameter
	{
		get
		{
			return sourceParameter;
		}
		set
		{
			sourceParameter = value;
		}
	}

	public string HeaderCssClass
	{
		get
		{
			if (ViewState["HeaderCssClass"] == null)
			{
				ViewState["HeaderCssClass"] = "ms-vh2";
			}
			return (string)ViewState["HeaderCssClass"];
		}
		set
		{
			ViewState["HeaderCssClass"] = value;
		}
	}

	public string ViewRelatedMasterPivot
	{
		get
		{
			if (relatedViewDetailsControl != null)
			{
				return relatedViewDetailsControl.SmtContext;
			}
			return null;
		}
	}

	public string DetailCssClass
	{
		get
		{
			if (ViewState["DetailCssClass"] == null)
			{
				ViewState["DetailCssClass"] = "ms-vbw2";
			}
			return ViewState["DetailCssClass"] as string;
		}
		set
		{
			ViewState["DetailCssClass"] = value;
		}
	}

	public int ThumbnailColumns
	{
		get
		{
			if (ViewState["SmtColumnsAcross"] == null)
			{
				return 4;
			}
			return Convert.ToInt32(ViewState["SmtColumnsAcross"], CultureInfo.InvariantCulture);
		}
		set
		{
			ViewState["SmtColumnsAcross"] = value;
		}
	}

	public int ThumbnailRows
	{
		get
		{
			if (ViewState["SmtThumbnailRows"] == null)
			{
				return 2;
			}
			return Convert.ToInt32(ViewState["SmtThumbnailRows"], CultureInfo.InvariantCulture);
		}
		set
		{
			ViewState["SmtThumbnailRows"] = value;
		}
	}

	public int PageSize
	{
		get
		{
			if (ViewState["PageSize"] == null)
			{
				return 100;
			}
			int num = Convert.ToInt32(ViewState["PageSize"], CultureInfo.InvariantCulture);
			if (num > MaxPageSize)
			{
				num = MaxPageSize;
			}
			return num;
		}
		set
		{
			ViewState["PageSize"] = value;
			int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (num > MaxPageSize)
			{
				ViewState["PageSize"] = MaxPageSize;
			}
		}
	}

	public int PageIndex
	{
		get
		{
			return ((GridView)(object)ObjectGridView).PageIndex;
		}
		set
		{
			((GridView)(object)ObjectGridView).PageIndex = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}

	public bool ShowHiddenLists
	{
		get
		{
			if (ViewState["KeyShl"] == null)
			{
				ViewState["KeyShl"] = false;
			}
			return Convert.ToBoolean(ViewState["KeyShl"], CultureInfo.InvariantCulture);
		}
		set
		{
			ViewState["KeyShl"] = value;
		}
	}

	public bool ShowWebLists
	{
		get
		{
			if (ViewState["KeySwl"] == null)
			{
				ViewState["KeySwl"] = true;
			}
			return Convert.ToBoolean(ViewState["KeySwl"], CultureInfo.InvariantCulture);
		}
		set
		{
			ViewState["KeySwl"] = value;
		}
	}

	public bool ShowWebFolders
	{
		get
		{
			if (ViewState["KeySwf"] == null)
			{
				ViewState["KeySwf"] = false;
			}
			return Convert.ToBoolean(ViewState["KeySwf"], CultureInfo.InvariantCulture);
		}
		set
		{
			ViewState["KeySwf"] = value;
		}
	}

	public bool ShowListFolders
	{
		get
		{
			if (ViewState["KeySlf"] == null)
			{
				ViewState["KeySlf"] = true;
			}
			return Convert.ToBoolean(ViewState["KeySlf"], CultureInfo.InvariantCulture);
		}
		set
		{
			ViewState["KeySlf"] = value;
		}
	}

	public string SelectionControl
	{
		get
		{
			if (!(SecondaryPurpose == "SmtViewRelatedSource") || !IsParentPageInRelatedMode)
			{
				return "SMItem";
			}
			return "SMRadioItem";
		}
	}

	public override ControlCollection Controls
	{
		get
		{
			EnsureChildControls();
			return base.Controls;
		}
	}

	private string previousSmtContext
	{
		get
		{
			if (ViewState["PreviousSmtContext"] != null)
			{
				return (string)ViewState["PreviousSmtContext"];
			}
			return string.Empty;
		}
		set
		{
			ViewState["PreviousSmtContext"] = value;
		}
	}

	public event GoToEventHandler GoTo
	{
		add
		{
			base.Events.AddHandler(EventGoTo, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventGoTo, value);
		}
	}

	public event NewRelatedContextEventHandler SetNewRelatedContext
	{
		add
		{
			base.Events.AddHandler(EventRelated, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventRelated, value);
		}
	}

	public event ClearRelatedContextEventHandler ClearRelatedContext
	{
		add
		{
			base.Events.AddHandler(EventClearRelated, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventClearRelated, value);
		}
	}

	public event EventHandler Refresh
	{
		add
		{
			base.Events.AddHandler(EventRefresh, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventRefresh, value);
		}
	}

	public event RefreshTreeAfterDeleteEventHandler RefreshAfterDelete
	{
		add
		{
			base.Events.AddHandler(EventRefresh, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventRefresh, value);
		}
	}

	SmtContextManager ISmtPageControl.GetSmtContextManager()
	{
		return SmtContextManager;
	}

	Control ISmtPageControl.GetPostBackHandler()
	{
		return FindControl(PostBackEventHandlerId);
	}

	string ISmtPageControl.GetDeleteScript(string param)
	{
		if (string.IsNullOrEmpty(param))
		{
			return string.Empty;
		}
		return "SmtDelete('" + param + "', '')";
	}

	string ISmtPageControl.GetDeleteWebScript(string param)
	{
		if (string.IsNullOrEmpty(param))
		{
			return string.Empty;
		}
		return "SmtDelete('" + param + "', '')";
	}

	public SMObjectList()
		: base(HtmlTextWriterTag.Div)
	{
		ULS.Initialize();
		ULS.SendTraceTag(828996151u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList ctor", null);
	}

	private void raiseGoTo(SMGoToEventArgs e)
	{
		((GoToEventHandler)base.Events[EventGoTo])?.Invoke(this, e);
	}

	private void raiseFilter(EventArgs e)
	{
		((EventHandler)base.Events[EventFilter])?.Invoke(this, e);
	}

	private void raiseRefreshNode(SMRefreshEventArgs refresh)
	{
		((GridView)(object)ObjectGridView).PageIndex = 0;
		((RefreshTreeAfterDeleteEventHandler)base.Events[EventRefresh])?.Invoke(this, refresh);
	}

	private void raiseClearRelatedContext(EventArgs e)
	{
		((ClearRelatedContextEventHandler)base.Events[EventClearRelated])?.Invoke(this, e);
	}

	private void Handle_Sorting(object sender, GridViewSortEventArgs sortEventArgs)
	{
		if (sortEventArgs.SortExpression.Equals(SortExpression))
		{
			switch (SortDirection)
			{
			case "ASC":
				SortDirection = "DESC";
				break;
			case "DESC":
				SortDirection = "ASC";
				break;
			default:
				SortDirection = "ASC";
				break;
			}
		}
		else
		{
			SortExpression = sortEventArgs.SortExpression;
			SortDirection = "ASC";
		}
		object[] data = new object[2] { sortEventArgs.SortExpression, sortEventArgs.SortDirection };
		ULS.SendTraceTag(828996152u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.Handle_Sorting: Sort Expression={0}, Direction={1}", data);
	}

	private void Handle_PageIndexChanging(object sender, GridViewPageEventArgs pageEventArguments)
	{
		PageIndex = pageEventArguments.NewPageIndex;
		GridView gridView = sender as GridView;
		int num = -1;
		int num2 = -1;
		if (gridView != null)
		{
			num = gridView.PageCount;
			num2 = gridView.Rows.Count;
		}
		object[] data = new object[4] { PageIndex, num, num2, PageSize };
		ULS.SendTraceTag(846674279u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.Handle_PageIndexChanging: page index={0}, page count={1}, row count={2}, page size={3}", data);
	}

	private void Handle_RowDataBound(object sender, GridViewRowEventArgs e)
	{
		//IL_019f: Expected O, but got Unknown
		if (!IsConfigured)
		{
			ULS.SendTraceTag(943289697u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.Handle_RowDataBound: ObjectList '{0}' was not configured", ID);
			return;
		}
		GridViewRow row = e.Row;
		int rowIndex = row.RowIndex;
		string text = null;
		string text2 = null;
		int navColumnNumber = DataSource.ColumnDefinitions.NavColumnNumber;
		checked
		{
			switch (row.RowType)
			{
			case DataControlRowType.Header:
				if (navColumnNumber > 0)
				{
					e.Row.Cells[navColumnNumber + 1].Visible = false;
				}
				break;
			case DataControlRowType.DataRow:
			{
				if (DataSource.ColumnDefinitions.Count == 1 && DataSource.ColumnDefinitions.MandatoryColumnCount == 0 && !string.IsNullOrEmpty(DataSource.ErrorInfoMessage))
				{
					return;
				}
				string id = GetId(SPHttpUtility.HtmlDecode(row.Cells[0].Text));
				int num = DataSource.ColumnDefinitions.MenuColumnNumber;
				if (num == 0 && DataSource.ColumnDefinitions.Count > 1)
				{
					num = ((DataSource.ColumnDefinitions.Count <= 2) ? 1 : 2);
				}
				if (stateobj.EnableMenu)
				{
					TableCell tableCell = row.Cells[num];
					text = tableCell.Text;
					try
					{
						text2 = MenuMarkup(text, id);
						tableCell.Text = SPHttpUtility.NoEncode(text2);
						tableCell.CssClass = "ms-vb-title";
						row.Cells.AddAt(num, tableCell);
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(946305075u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.Handle_RowDataBound: ObjectList '{0}' could not add ECB menu to row '{1}' because of '{2}'", ID, row.RowIndex, ((Exception)(object)ex2).Message);
						row.Style.Add(HtmlTextWriterStyle.Color, "red");
					}
					catch (ArgumentException ex3)
					{
						ULS.SendTraceTag(946305076u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.Handle_RowDataBound: ObjectList '{0}' could not add ECB menu to row '{1}' because of '{2}'", ID, row.RowIndex, ex3.Message);
						row.Style.Add(HtmlTextWriterStyle.Color, "red");
					}
					catch (NullReferenceException ex4)
					{
						ULS.SendTraceTag(946305077u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.Handle_RowDataBound: ObjectList '{0}' could not add ECB menu to row '{1}' because of '{2}'", ID, row.RowIndex, ex4.Message);
						row.Style.Add(HtmlTextWriterStyle.Color, "red");
					}
					catch (IOException ex5)
					{
						ULS.SendTraceTag(946305078u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.Handle_RowDataBound: ObjectList '{0}' could not add ECB menu to row '{1}' because of '{2}'", ID, row.RowIndex, ex5.Message);
						row.Style.Add(HtmlTextWriterStyle.Color, "red");
					}
					catch (DataException ex6)
					{
						ULS.SendTraceTag(946305079u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.Handle_RowDataBound: ObjectList '{0}' could not add ECB menu to row '{1}' because of '{2}'", ID, row.RowIndex, ex6.Message);
						row.Style.Add(HtmlTextWriterStyle.Color, "red");
					}
				}
				else if (Purpose == "AssetPicker" && !(stateobj is AssetPickerPictureState))
				{
					TableCell tableCell2 = row.Cells[num];
					text = string.Format(CultureInfo.InvariantCulture, "<span>{0}</span>", new object[1] { tableCell2.Text });
					id = GetId(SPHttpUtility.HtmlDecode(row.Cells[0].Text));
					text2 = text + AssetUrlHiddenMarkup(text, id);
					tableCell2.Text = SPHttpUtility.NoEncode(text2);
					row.Cells.AddAt(num, tableCell2);
				}
				if (navColumnNumber <= 0)
				{
					break;
				}
				TableCell tableCell3 = row.Cells[navColumnNumber];
				TableCell tableCell4 = row.Cells[navColumnNumber + 1];
				if (!string.IsNullOrEmpty(tableCell3.Text) && !string.IsNullOrEmpty(tableCell4.Text))
				{
					string text3 = HttpUtility.HtmlDecode(tableCell4.Text);
					if (text3.Contains("SPWeb"))
					{
						string anchorTag = getAnchorTag(text3);
						tableCell3.Text = SPHttpUtility.NoEncode(anchorTag);
						tableCell3.HorizontalAlign = HorizontalAlign.NotSet;
						row.Cells.AddAt(navColumnNumber, tableCell3);
					}
				}
				tableCell4.Visible = false;
				tableCell4.Controls.Clear();
				break;
			}
			}
			object[] data = new object[2] { rowIndex, text };
			ULS.SendTraceTag(828996153u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.Handle_RowDataBound: Row index={0}, data='{1}'", data);
		}
	}

	private void Handle_RowCreated(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.Header)
		{
			foreach (TableCell cell in e.Row.Cells)
			{
				cell.Attributes.Add("nowrap", "true");
				cell.Style.Add(HtmlTextWriterStyle.TextDecoration, "none");
			}
			createFilterUI(e.Row);
		}
		else
		{
			e.Row.EnableViewState = false;
		}
		if (e.Row.RowType == DataControlRowType.Pager)
		{
			e.Row.HorizontalAlign = HorizontalAlign.Left;
			e.Row.ID = "Pager1";
			e.Row.ToolTip = "pager";
		}
	}

	private void Handle_LoadCompleteEvent(object sender, EventArgs e)
	{
		if (IsConfigured)
		{
			return;
		}
		EnsureChildControls();
		if (SmtContext == null)
		{
			ULS.SendTraceTag(947467110u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.Handle_LoadCompleteEvent - Purpose='{0}' and SmtContext is null", Purpose);
			throw new InvalidDataException(Resources.GetFormattedString("SMUnknownState", ID));
		}
		if (string.IsNullOrEmpty(State))
		{
			State = SmtStateMap.DetermineState(this);
		}
		else
		{
			stateobj = statemap[State];
		}
		if (stateobj == null)
		{
			ULS.SendTraceTag(947467111u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.Handle_LoadCompleteEvent - Purpose='{0}' and State Object is null", Purpose);
			throw new InvalidDataException(Resources.GetFormattedString("SMUnknownState", ID));
		}
		ULS.SendTraceTag(947467112u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.Handle_LoadCompleteEvent - About to configure with Purpose='{0}' and State='{1}'", Purpose, State);
		stateobj.IsUIRightToLeft = SPContext.Current.Web.RegionalSettings.IsUIRightToLeft;
		stateobj.Configure(this);
		string text = CommonUtilities.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, CommentDialogBaseUrl);
		ObjectSerializer objectSerializer = null;
		if (!string.IsNullOrEmpty(SmtContext))
		{
			objectSerializer = ObjectSerializer.GetObjectSerializer(SmtContext);
			if (objectSerializer != null)
			{
				text = CommonUtilities.ConcatUrls(objectSerializer.Web.ServerRelativeUrl, CommentDialogBaseUrl);
			}
			SPPageContentManager.RegisterHiddenField(Page, "SmtCommentDialogUrl", SPHttpUtility.UrlPathEncode(text, false));
		}
		ObjectSerializer.LogElapsedTime("SMObjectList.Handle_LoadCompleteEvent - accumulated", startObjectListTime);
	}

	internal static string UnescapeFilter(string escapeStr)
	{
		return escapeStr.Replace("%24", "$").Replace("%3b", ";").Replace("%25", "%");
	}

	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		this.eventArgument = eventArgument;
	}

	string ICallbackEventHandler.GetCallbackResult()
	{
		return SmtInvokeCallbackEvent(eventArgument);
	}

	private string SmtInvokeCallbackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			return string.Empty;
		}
		if (eventArgument.IndexOf("__SPGridView__;", StringComparison.Ordinal) >= 0)
		{
			string text = eventArgument.Remove(eventArgument.IndexOf("__SPGridView__;", 0, StringComparison.OrdinalIgnoreCase), "__SPGridView__;".Length);
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(State))
			{
				State = SmtStateMap.DetermineState(this);
			}
			return addDistinctColumnValues(text);
		}
		string context = eventArgument;
		if (eventArgument.IndexOf(";", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			string[] array = eventArgument.Split(";".ToCharArray());
			if (array.Length != 2)
			{
				ULS.SendTraceTag(947288171u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.InvokeCallBack - unexpected callback data {0}", eventArgument);
				return string.Empty;
			}
			context = array[1];
		}
		return HandleMenuCallBack(context);
	}

	public void RaisePostBackEvent(string eventArg)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(eventArg, "eventArg");
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		char[] separator = new char[2] { CtlIdSeparator, '=' };
		string text = null;
		string[] array = eventArg.Split(separator);
		string text2 = array[0];
		string[] array2 = null;
		checked
		{
			switch (text2)
			{
			case "ViewRelated":
				ULS.SendTraceTag(1634022755u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - ViewRelatedCmd");
				ViewRelatedContext = HttpUtility.HtmlDecode(array[1]);
				break;
			case "NewItem":
				ULS.SendTraceTag(1634022756u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - NewCmd");
				break;
			case "Up":
				ULS.SendTraceTag(1634022757u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.RaisePostBackEvent - UpCmd");
				text = getParent(HttpUtility.HtmlDecode(array[1]));
				if (text != null)
				{
					SMGoToEventArgs e2 = new SMGoToEventArgs(text);
					e2.Hint = SMGoToEventArgs.Direction.Parent;
					SmtContext = text;
					raiseGoTo(e2);
				}
				break;
			case "Goto":
			{
				ULS.SendTraceTag(1634022758u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - GoToCmd");
				SMGoToEventArgs e = new SMGoToEventArgs(HttpUtility.HtmlDecode(array[1]));
				SmtContext = HttpUtility.HtmlDecode(array[1]);
				raiseGoTo(e);
				break;
			}
			case "SmtDelete":
			{
				ULS.SendTraceTag(1634022759u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.RaisePostBackEvent - DeleteCmd");
				ArrayList arrayList = null;
				string text3 = HttpUtility.HtmlDecode(Context.Request.Form["OLEcbDeleteTarget"]);
				if (!string.IsNullOrEmpty(text3))
				{
					arrayList = new ArrayList();
					arrayList.Add(text3);
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int num2 = 0; num2 < array2.Length; num2++)
					{
						array2[num2] = HttpUtility.HtmlDecode(array2[num2]);
					}
					arrayList = new ArrayList(array2);
				}
				text = SmtContext;
				if (holdsContext(arrayList))
				{
					text = getParent(SmtContext);
				}
				Delete(arrayList);
				SMRefreshEventArgs e3 = new SMRefreshEventArgs();
				e3.RefreshNodeId = text;
				raiseRefreshNode(e3);
				SMGoToEventArgs e4 = new SMGoToEventArgs(text);
				raiseGoTo(e4);
				break;
			}
			case "EcbDelete":
				ULS.SendTraceTag(1634022760u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - EcbDeleteCmd");
				if (Context.Request.Form["OLEcbDeleteTarget"] != null)
				{
					ArrayList arrayList2 = new ArrayList();
					string text3 = HttpUtility.HtmlDecode(Context.Request.Form["OLEcbDeleteTarget"]);
					ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					arrayList2.Add(text3);
					text = SmtContext;
					string parent = getParent(text3);
					if (holdsContext(arrayList2))
					{
						text = parent;
					}
					Delete(arrayList2);
					SMRefreshEventArgs e3 = new SMRefreshEventArgs();
					e3.RefreshNodeId = text3;
					raiseRefreshNode(e3);
					SMGoToEventArgs e4 = new SMGoToEventArgs(text);
					raiseGoTo(e4);
				}
				break;
			case "Copy":
				ULS.SendTraceTag(1634022761u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - CopyCmd");
				if (array[1] != null && Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int k = 0; k < array2.Length; k++)
					{
						array2[k] = SPHttpUtility.HtmlDecode(array2[k]);
					}
					string identityValue = SPHttpUtility.HtmlDecode(array[1]);
					string navigateWhenDoneUrl = SPHttpUtility.UrlKeyValueDecode(SmtContextManager.BuildRelativeUrl(identityValue, smtContextExpanded: true));
					SmtInvokeCommonOperations.Copy(array2, SPHttpUtility.HtmlDecode(array[1]), navigateWhenDoneUrl);
				}
				break;
			case "Move":
				ULS.SendTraceTag(1634022762u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - MoveCmd");
				array2 = Context.Request.Form.GetValues("SMItem");
				if (array[1] != null && array2 != null && array2.Length > 0)
				{
					for (int num3 = 0; num3 < array2.Length; num3++)
					{
						array2[num3] = SPHttpUtility.HtmlDecode(array2[num3]);
					}
					ObjectSerializer objectSerializer13 = ObjectSerializer.GetObjectSerializer(array2[0]);
					string text4 = SPHttpUtility.HtmlDecode(array[1]);
					string navigateWhenDoneUrl2 = SPHttpUtility.UrlKeyValueDecode(SmtContextManager.BuildRelativeUrl(text4, smtContextExpanded: true));
					if (objectSerializer13.Type == "Area" || objectSerializer13.Type == "SPWeb")
					{
						SmtInvokeCommonOperations.MoveWebs(array2, text4, navigateWhenDoneUrl2);
					}
					else if (objectSerializer13.Type == "SPListItem" || objectSerializer13.Type == "SPFile")
					{
						SmtInvokeCommonOperations.MoveItems(array2, text4, navigateWhenDoneUrl2);
					}
				}
				break;
			case "Filter":
				ULS.SendTraceTag(1634022763u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - FilterCmd");
				filterMode = array[1];
				if (filterMode.Equals("FilterOff"))
				{
					filterColumn = array[2];
					removeFilterParameter(filterColumn);
					DataSource.PageIndex = 0;
				}
				else if (filterMode.Equals("FilterOn"))
				{
					string[] array3 = array[2].Split(";".ToCharArray());
					filterColumn = UnescapeFilter(array3[0]);
					string filterValue = UnescapeFilter(array3[1]);
					addFilterParameter(filterColumn, filterValue);
					DataSource.PageIndex = 0;
				}
				else
				{
					filterColumn = array[2];
				}
				raiseFilter(new SMFilterEventArgs(filterColumn));
				break;
			case "Sort":
				ULS.SendTraceTag(1634022764u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - SortCmd");
				if (array.Length == 3)
				{
					SortDirection = array[1];
					SortExpression = array[2];
				}
				break;
			case "ViewSelection":
				ULS.SendTraceTag(1634022765u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.RaisePostBackEvent - ViewSelection");
				if (IsReportsViewSelected)
				{
					ResetViewOperations();
					CurrentQueryId = string.Empty;
				}
				if (array.Length > 1 && "___SmtExplictViewIndicator___" != array[1])
				{
					ListViewName = array[1];
					ExplicitViewName = string.Empty;
				}
				else if (array.Length > 2)
				{
					ListViewName = string.Empty;
					ExplicitViewName = array[2];
				}
				PageIndex = 0;
				break;
			case "Reports":
				ULS.SendTraceTag(1634022766u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.RaisePostBackEvent - Reports");
				if (array.Length > 1)
				{
					CurrentQueryId = array[1];
					ResetViewOperations();
				}
				break;
			case "SmtCheckOut":
			{
				ULS.SendTraceTag(1634022767u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.RaisePostBackEvent - CheckOutCmd");
				string text3 = Context.Request.Form["SmtCheckInOutPublishUnPublish"];
				if (string.IsNullOrEmpty(text3) && SelectionControl == "SMRadioItem")
				{
					string[] values8 = Context.Request.Form.GetValues("SMRadioItem");
					if (values8 != null && values8.Length > 0)
					{
						if (values8.Length > 1)
						{
							throw new ArgumentException("Unexpected state in postback");
						}
						text3 = values8[0];
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = HttpUtility.HtmlDecode(text3);
					ObjectSerializer objectSerializer16 = ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					objectSerializer16.CheckOut();
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int num5 = 0; num5 < array2.Length; num5++)
					{
						array2[num5] = HttpUtility.HtmlDecode(array2[num5]);
						ObjectSerializer objectSerializer17 = ObjectSerializer.GetObjectSerializer(SiteContext, array2[num5]);
						objectSerializer17.CheckOut();
					}
				}
				break;
			}
			case "SmtUndoCheckOut":
			{
				ULS.SendTraceTag(1634022768u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.RaisePostBackEvent - UndoCheckOutCmd");
				string text3 = Context.Request.Form["SmtCheckInOutPublishUnPublish"];
				if (string.IsNullOrEmpty(text3) && SelectionControl == "SMRadioItem")
				{
					string[] values2 = Context.Request.Form.GetValues("SMRadioItem");
					if (values2 != null && values2.Length > 0)
					{
						if (values2.Length > 1)
						{
							throw new ArgumentException("Unexpected state in postback");
						}
						text3 = values2[0];
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = HttpUtility.HtmlDecode(text3);
					ObjectSerializer objectSerializer3 = ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					objectSerializer3.UndoCheckOut();
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int j = 0; j < array2.Length; j++)
					{
						array2[j] = HttpUtility.HtmlDecode(array2[j]);
						ObjectSerializer objectSerializer4 = ObjectSerializer.GetObjectSerializer(SiteContext, array2[j]);
						objectSerializer4.UndoCheckOut();
					}
				}
				break;
			}
			case "SmtCheckIn":
			{
				ULS.SendTraceTag(1634022769u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.RaisePostBackEvent - CheckInCmd");
				string text3 = Context.Request.Form["SmtCheckInOutPublishUnPublish"];
				string comment = array[1];
				if (string.IsNullOrEmpty(text3) && SelectionControl == "SMRadioItem")
				{
					string[] values4 = Context.Request.Form.GetValues("SMRadioItem");
					if (values4 != null && values4.Length > 0)
					{
						if (values4.Length > 1)
						{
							throw new ArgumentException("Unexpected state in postback");
						}
						text3 = values4[0];
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = HttpUtility.HtmlDecode(text3);
					ObjectSerializer objectSerializer7 = ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					objectSerializer7.CheckIn(comment);
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int m = 0; m < array2.Length; m++)
					{
						array2[m] = HttpUtility.HtmlDecode(array2[m]);
						ObjectSerializer objectSerializer8 = ObjectSerializer.GetObjectSerializer(SiteContext, array2[m]);
						objectSerializer8.CheckIn(comment);
					}
				}
				break;
			}
			case "SmtDeny":
			{
				ULS.SendTraceTag(1634022770u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - DenyCmd");
				string text3 = Context.Request.Form["SmtCheckInOutPublishUnPublish"];
				string comment = array[1];
				if (string.IsNullOrEmpty(text3) && SelectionControl == "SMRadioItem")
				{
					string[] values5 = Context.Request.Form.GetValues("SMRadioItem");
					if (values5 != null && values5.Length > 0)
					{
						if (values5.Length > 1)
						{
							throw new ArgumentException("Unexpected state in postback");
						}
						text3 = values5[0];
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = HttpUtility.HtmlDecode(text3);
					ObjectSerializer objectSerializer9 = ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					objectSerializer9.Deny(comment, SmtContextManager.BuildSourceQuery(SmtContext, smtContextExpanded: true));
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int n = 0; n < array2.Length; n++)
					{
						array2[n] = HttpUtility.HtmlDecode(array2[n]);
						ObjectSerializer objectSerializer10 = ObjectSerializer.GetObjectSerializer(SiteContext, array2[n]);
						objectSerializer10.Deny(comment, SmtContextManager.BuildSourceQuery(SmtContext, smtContextExpanded: true));
					}
				}
				break;
			}
			case "SmtApprove":
			{
				ULS.SendTraceTag(1634022771u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - ApproveCmd");
				string text3 = Context.Request.Form["SmtCheckInOutPublishUnPublish"];
				string comment = array[1];
				if (string.IsNullOrEmpty(text3) && SelectionControl == "SMRadioItem")
				{
					string[] values7 = Context.Request.Form.GetValues("SMRadioItem");
					if (values7 != null && values7.Length > 0)
					{
						if (values7.Length > 1)
						{
							throw new ArgumentException("Unexpected state in postback");
						}
						text3 = values7[0];
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = HttpUtility.HtmlDecode(text3);
					ObjectSerializer objectSerializer14 = ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					objectSerializer14.Approve(comment, SmtContextManager.BuildSourceQuery(SmtContext, smtContextExpanded: true));
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int num4 = 0; num4 < array2.Length; num4++)
					{
						array2[num4] = HttpUtility.HtmlDecode(array2[num4]);
						ObjectSerializer objectSerializer15 = ObjectSerializer.GetObjectSerializer(SiteContext, array2[num4]);
						objectSerializer15.Approve(comment, SmtContextManager.BuildSourceQuery(SmtContext, smtContextExpanded: true));
					}
				}
				break;
			}
			case "SmtPublish":
			{
				ULS.SendTraceTag(1634022772u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMObjectList.RaisePostBackEvent - PublishCmd");
				string text3 = Context.Request.Form["SmtCheckInOutPublishUnPublish"];
				string comment = array[1];
				if (string.IsNullOrEmpty(text3) && SelectionControl == "SMRadioItem")
				{
					string[] values3 = Context.Request.Form.GetValues("SMRadioItem");
					if (values3 != null && values3.Length > 0)
					{
						if (values3.Length > 1)
						{
							throw new ArgumentException("Unexpected state in postback");
						}
						text3 = values3[0];
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = HttpUtility.HtmlDecode(text3);
					ObjectSerializer objectSerializer5 = ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					objectSerializer5.Publish(comment, SmtContextManager.BuildSourceQuery(SmtContext, smtContextExpanded: true));
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int l = 0; l < array2.Length; l++)
					{
						array2[l] = HttpUtility.HtmlDecode(array2[l]);
						ObjectSerializer objectSerializer6 = ObjectSerializer.GetObjectSerializer(SiteContext, array2[l]);
						objectSerializer6.Publish(comment, SmtContextManager.BuildSourceQuery(SmtContext, smtContextExpanded: true));
					}
				}
				break;
			}
			case "SmtUnPublish":
			{
				ULS.SendTraceTag(1634022773u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - UnpublishCmd");
				string text3 = Context.Request.Form["SmtCheckInOutPublishUnPublish"];
				string comment = array[1];
				if (string.IsNullOrEmpty(text3) && SelectionControl == "SMRadioItem")
				{
					string[] values6 = Context.Request.Form.GetValues("SMRadioItem");
					if (values6 != null && values6.Length > 0)
					{
						if (values6.Length > 1)
						{
							throw new ArgumentException("Unexpected state in postback");
						}
						text3 = values6[0];
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = HttpUtility.HtmlDecode(text3);
					ObjectSerializer objectSerializer11 = ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					objectSerializer11.UnPublish(comment);
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int num = 0; num < array2.Length; num++)
					{
						array2[num] = HttpUtility.HtmlDecode(array2[num]);
						ObjectSerializer objectSerializer12 = ObjectSerializer.GetObjectSerializer(SiteContext, array2[num]);
						objectSerializer12.UnPublish(comment);
					}
				}
				break;
			}
			case "SmtSubmitApproval":
			{
				ULS.SendTraceTag(1634022774u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.RaisePostBackEvent - SubmitApprovalCmd");
				string text3 = Context.Request.Form["SmtCheckInOutPublishUnPublish"];
				string comment = array[1];
				if (string.IsNullOrEmpty(text3) && SelectionControl == "SMRadioItem")
				{
					string[] values = Context.Request.Form.GetValues("SMRadioItem");
					if (values != null && values.Length > 0)
					{
						if (values.Length > 1)
						{
							throw new ArgumentException("Unexpected state in postback");
						}
						text3 = values[0];
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = HttpUtility.HtmlDecode(text3);
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SiteContext, text3);
					objectSerializer.SubmitForApproval(comment, SmtContextManager.BuildSourceQuery(SmtContext, smtContextExpanded: true));
				}
				else if (Context.Request.Form.GetValues("SMItem") != null)
				{
					array2 = Context.Request.Form.GetValues("SMItem");
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i] = HttpUtility.HtmlDecode(array2[i]);
						ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(SiteContext, array2[i]);
						objectSerializer2.SubmitForApproval(comment, SmtContextManager.BuildSourceQuery(SmtContext, smtContextExpanded: true));
					}
				}
				break;
			}
			}
		}
	}

	protected override void CreateChildControls()
	{
		ULS.SendTraceTag(828996194u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.CreateChildControls - begin", null);
		base.ChildControlsCreated = true;
		Controls.Clear();
		if (toolbar == null)
		{
			toolbar = new Toolbar("SiteMgmt");
			toolbar.ID = ID + "_SMToolbar1";
			toolbar.Visible = false;
			Controls.Add(toolbar);
		}
		smdsc = new SMDataSource();
		smdsc.ID = ID + "_SMDataSource1";
		if (SecondaryPurpose == "SmtViewRelatedSource")
		{
			smdsc.NewRelatedContext += smdsc_NewRelatedContext;
		}
		Controls.Add(smdsc);
		AddSelectParameter("Context", ID, "SmtContext");
		AddSelectParameter("ViewRelatedContextParam", ID, "SmtContext");
		AddSelectParameter("vrmode", ID, "IsParentPageInRelatedMode");
		AddSelectParameter("DataSourceModifications", ID, "DataSourceModificationCount");
		AddSelectParameter("DataSourcePageSize", ID, "PageSize");
		AddSelectParameter("CancelSort", ID, "CancelSortOperation");
		AddSelectParameter("CancelPaging", ID, "CancelPageOperation");
		AddSelectParameter("ShowHiddenLists", ID, "ShowHiddenLists");
		AddSelectParameter("ShowWebFolders", ID, "ShowWebFolders");
		AddSelectParameter("ShowListFolders", ID, "ShowListFolders");
		AddSelectParameter("ShowListFolders", ID, "ShowListFolders");
		AddSelectParameter("lvn", ID, "ListViewName");
		AddSelectParameter("SmtQueryParameters", ID, "SmtQueryParameters");
		grid1 = new SmtGridView();
		((GridView)(object)grid1).AutoGenerateColumns = false;
		((Control)(object)grid1).ID = ID + "_Grid1";
		AddSelectParameter("pgidx", ((Control)(object)grid1).ID, "PageIndex");
		((GridView)(object)grid1).Sorting += Handle_Sorting;
		((GridView)(object)grid1).PageIndexChanging += Handle_PageIndexChanging;
		((GridView)(object)grid1).RowDataBound += Handle_RowDataBound;
		((GridView)(object)grid1).RowCreated += Handle_RowCreated;
		((Control)(object)grid1).EnableViewState = true;
		((GridView)(object)grid1).AllowPaging = true;
		((GridView)(object)grid1).AllowSorting = true;
		((GridView)(object)grid1).AutoGenerateColumns = false;
		((Control)(object)grid1).Visible = false;
		Controls.Add((Control)(object)grid1);
		base.ChildControlsCreated = true;
		ULS.SendTraceTag(828996195u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.CreateChildControls - end", null);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ULS.SendTraceTag(828996201u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.OnInit", null);
		if (!Page.IsPostBack)
		{
			SiteContext = SPContext.GetContext(HttpContext.Current).Site;
		}
		CreateChildControls();
		statemap = SmtStateMap.GetStateMap(Purpose);
		SPPageContentManager.RegisterHiddenField(Page, "SmtSelectedItemBgColor", SelectedItemBackgroundColor);
		SPPageContentManager.RegisterHiddenField(Page, "OLEcbDeleteTarget", "");
		SPPageContentManager.RegisterHiddenField(Page, "SmtDelete", "");
		toolbarDeleteScript = string.Format(CultureInfo.InvariantCulture, "function SmtDelete( smtObjectId, control )\n{{\n    var nonwebmess = theForm.{0:S}.value;\n    var webmess = '{1:S}';\n    var proceed;\n    var selItems;\n    var sourceId = smtObjectId;\n    if(control == SiteManagerRadioSelection)\n    {{\n        smtObjectId = SmtGridSelectPivotObject();\n        sourceId = smtObjectId;\n    }}\n    else    {{\n        if(smtObjectId == null)\n        {{\n            if(1 > SmtGridGetSelectedItemCount(SiteManagerSelectItemName)) return;\n            selItems = SmtGridGetSelectedItems(SiteManagerSelectItemName); \n            sourceId = SmtPickerGetHighestTypeObjectId( selItems ); \n        }}\n    }}\n    if(sourceId.indexOf(\"SPWeb\") == 0 || sourceId.indexOf(\"Area\") == 0) \n    {{\n        proceed = confirm(webmess);\n    }}\n    else \n    {{\n\r        proceed = confirm(nonwebmess); \n    }}\n    if(proceed)\n    {{\n        if(smtObjectId != null && smtObjectId != '')\n        {{\n            theForm.{2:S}.value = smtObjectId;\n        }}\n        {3:S}\n    }}\n}}\n", "SmtDeleteOrRecycle", SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmtSiteDeleteWarning")), "OLEcbDeleteTarget", Page.ClientScript.GetPostBackEventReference(this, "SmtDelete"));
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "SmtDelete", toolbarDeleteScript);
		SPPageContentManager.RegisterHiddenField(Page, "FilterValue", "");
		SPPageContentManager.RegisterHiddenField(Page, "FilterColumn", "");
		selectedValueScript = string.Format(CultureInfo.InvariantCulture, "\r\nfunction SmtGetSelectedValue(chooserId,colname,controlid)\r\n{{ \r\n   var chooser;    var choosers = document.body.getElementsByTagName(\"select\") \r\n   for(var i=0; i<choosers.length; i++) \r\n    {{     if(choosers[i].id.indexOf(chooserId) >= 0) \r\n      {{ \r\n        chooser=choosers[i]; \r\n        break; \r\n     }} \r\n   }} \r\n   if(chooser != null)   {{\r\n        theForm.{0:S}.value = chooser.options[chooser.selectedIndex].value;\r\n        theForm.{1:S}.value = colname;\r\n        __doPostBack(controlid,'{2}');   }}\r\n}}\r\n", new object[3]
		{
			"FilterValue",
			"FilterColumn",
			"Filter" + CtlIdSeparator + "FilterOn"
		});
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "chooser", selectedValueScript);
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "SmtBookMarkSite", "function SmtBookMarkSite(url, title)\n\r{\n    if (document.all)    {\n        window.external.AddFavorite(url, title);\n        //window.open(url,'_self','',true);\n    }\n    else if (window.sidebar)     {\n        //var p = window.sidebar.addPanel(title, url, '')\n        window.open(url,'_self','');\n    }\n}\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "SmtShowLink", "function SmtShowLink(url)\n\r{\n    if (document.all)    {\n        window.open(url,'_self','',true);\n    }\n    else if (window.sidebar)     {\n        window.open(url,'_self','');\n    }\n}\n");
		string empty = string.Empty;
		empty = Page.Request.Browser.Browser.ToUpperInvariant() switch
		{
			"IE" => "dialogwidth:460px;dialogheight:300px;resizable:yes;status:no;location:no;menubar:no;help:no", 
			"FIREFOX" => "dialogwidth:460;dialogheight:300;resizable:yes", 
			_ => "width=460,height=300,resizable=yes,menubar=no,location=no,left=300,top=200,scrollbars=no,status=no", 
		};
		ecbCheckInOutScript = string.Format(CultureInfo.InvariantCulture, "function SmtCheckOut( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n    {{\n         theForm.{0:S}.value = smtObjectId; \n         if(controlid == null) controlid = '{9:S}'; \n    }}\n    __doPostBack(controlid,'{1:S}'); \n}}\nfunction SmtUndoCheckOut( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n        theForm.{0:S}.value = smtObjectId;\n        if(controlid == null) controlid = '{9:S}'; \n    }}\n   __doPostBack(controlid,'{2:S}');\n}}\nfunction SmtCheckIn( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n       theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{3:S}{10:S}' + rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtCheckIn',features,commentcb,args ); \n}}\nfunction SmtApprove( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n       theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{4:S}{10:S}'+ rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtApprove',features,commentcb,args ); \n}}\nfunction SmtPublish( smtObjectId, controlid )\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n      theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{5:S}{10:S}'+ rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtPublish',features,commentcb,args ); \n}}\nfunction SmtUnPublish( smtObjectId , controlid)\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n      theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{6:S}{10:S}'+ rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    if(confirm('{12:S}') == 0) return; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtUnpublish',features,commentcb,args ); \n}}\nfunction SmtSubmitApproval( smtObjectId, controlid )\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n      theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{7:S}{10:S}' + rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtSubmitApproval',features,commentcb,args ); \n}}\nfunction SmtDeny( smtObjectId, controlid )\n{{\n   if(smtObjectId != null && smtObjectId != '')\n   {{\n       theForm.{0:S}.value = smtObjectId;\n       if(controlid == null) controlid = '{9:S}'; \n    }}\n    var commentcb = function(rv)                    {{ \n                       if(!SmtDef(rv) || !SmtStr(rv) || rv=='cancel') return; \n                       __doPostBack(controlid,'{8:S}{10:S}' + rv); \n                    }}; \n    var features='{11:S}'; \n    var args = ''; \n    var dialogUrl = theForm.{13:S}.value; \n    commonShowModalDialog(dialogUrl+'?title=SmtDeny',features,commentcb,args ); \n}}\n", "SmtCheckInOutPublishUnPublish", "SmtCheckOut", "SmtUndoCheckOut", "SmtCheckIn", "SmtApprove", "SmtPublish", "SmtUnPublish", "SmtSubmitApproval", "SmtDeny", UniqueID, CtlIdSeparator, empty, SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmtConfirmunpublish")), "SmtCommentDialogUrl");
		SPPageContentManager.RegisterHiddenField(Page, "SmtCheckInOutPublishUnPublish", "");
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "SmtCheckInOutPublishUnPublishKey", ecbCheckInOutScript);
		Page.LoadComplete += Handle_LoadCompleteEvent;
		ObjectSerializer.LogElapsedTime("SMObjectList.OnInit - accumulated", startObjectListTime);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ObjectSerializer.LogElapsedTime("SMObjectList.OnLoad - accumulated", startObjectListTime);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ObjectSerializer.LogElapsedTime("SMObjectList.OnPreRender", startObjectListTime);
	}

	protected override void OnUnload(EventArgs e)
	{
		base.OnUnload(e);
		if (spsite != null && SPContext.Current.Site.ID != SiteContext.ID)
		{
			spsite.Close();
		}
		ObjectSerializer.LogElapsedTime("SMObjectList.OnUnload", startObjectListTime);
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		writer.AddAttribute("Purpose", Purpose);
		writer.AddAttribute("State", State);
	}

	protected override bool OnBubbleEvent(object sender, EventArgs args)
	{
		bool result = false;
		string commandName;
		if (args is CommandEventArgs e && sender is ToolbarViewSelectionDropdown && (commandName = e.CommandName) != null && commandName == "viewchanged")
		{
			ListViewName = e.CommandArgument as string;
			result = true;
		}
		return result;
	}

	private void ResetViewOperations()
	{
		DataSource.FilterExpression = string.Empty;
		DataSource.FilterParameters.Clear();
		CancelPageOperation = true;
		PageIndex = 0;
	}

	private void smdsc_NewRelatedContext(object sender, SMContextEventArgs e)
	{
		if (!(SecondaryPurpose != "SmtViewRelatedSource"))
		{
			((NewRelatedContextEventHandler)base.Events[EventRelated])?.Invoke(this, e);
		}
	}

	private void addFilterParameter(string columnName, string filterValue)
	{
		string value = Resources.GetString("SmtAll");
		string emptyString = SMFilteredDataSetHelper.emptyString;
		if (filterValue.Equals(value))
		{
			DataSource.FilterParameters.Clear();
			return;
		}
		if (filterValue.Equals(emptyString))
		{
			filterValue = string.Empty;
		}
		removeFilterParameter(columnName);
		Parameter parameter = new Parameter(columnName, TypeCode.Object, filterValue);
		DataSource.FilterParameters.Add(parameter);
	}

	private void removeFilterParameter(string columnName)
	{
		Parameter parameter = DataSource.FilterParameters[columnName];
		if (parameter != null)
		{
			DataSource.FilterParameters.Remove(parameter);
		}
	}

	private void createFilterUI(GridViewRow gridViewRow)
	{
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected O, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected O, but got Unknown
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Expected O, but got Unknown
		if (gridViewRow == null || gridViewRow.RowType != DataControlRowType.Header || DataSource.ColumnDefinitions == null)
		{
			return;
		}
		if (DataSource.ColumnDefinitions.Count != ((GridView)(object)ObjectGridView).Columns.Count)
		{
			ULS.SendTraceTag(846674281u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "this.DataSource.ColumnDefinitions.Count {0} != this.ObjectGridView.Columns.Count {1}", DataSource.ColumnDefinitions.Count, ((GridView)(object)ObjectGridView).Columns.Count);
		}
		string text = Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
		bool useAsync = true;
		base.Attributes.Add("callbackEventReference", SPHttpUtility.NoEncode(Page.ClientScript.GetCallbackEventReference(this, "'__SPGridView__;__CALLBACKARGUMENT__'", "SmtGridView_FilterCallbackHandler", "'__CALLBACKCONTEXT__'", "SmtGridView_FilterCallbackErrorHandler", useAsync)));
		base.Attributes.Add("postbackEventReference", SPHttpUtility.NoEncode(Page.ClientScript.GetPostBackEventReference(this, "Filter" + CtlIdSeparator + "FilterOn" + CtlIdSeparator + "__POSTBACKARGUMENT__")));
		base.Attributes.Add("postbackClearFilterEventReference", SPHttpUtility.NoEncode(Page.ClientScript.GetPostBackEventReference(this, "Filter" + CtlIdSeparator + "FilterOff" + CtlIdSeparator + "__POSTBACKARGUMENT__")));
		checked
		{
			for (int i = DataSource.ColumnDefinitions.MandatoryColumnCount; i < ((GridView)(object)ObjectGridView).Columns.Count; i++)
			{
				DataControlField dataControlField = ((GridView)(object)ObjectGridView).Columns[i];
				DataControlFieldHeaderCell dataControlFieldHeaderCell = (DataControlFieldHeaderCell)gridViewRow.Cells[i];
				string headerText = dataControlField.HeaderText;
				string text2 = DataSource.ColumnDefinitions[i];
				string internalName = DataSource.ColumnDefinitions.GetInternalName(text2);
				bool flag = DataSource.ColumnDefinitions.IsSortable(text2);
				if (!headerText.Equals(text2))
				{
					ULS.SendTraceTag(846674282u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "colName is {0} and externalName is {1}", headerText, text2);
				}
				if (((Control)(object)ObjectGridView).FindControl("SmtGridViewFilterMenuTemplate") == null)
				{
					MenuTemplate val = new MenuTemplate();
					((Control)(object)val).ID = "SmtGridViewFilterMenuTemplate";
					((Control)(object)ObjectGridView).Controls.Add((Control)(object)val);
					if (flag)
					{
						string text3 = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(SPUtility.ContextLayoutsFolder);
						((Control)(object)val).Controls.Add((Control)new MenuItemTemplate(SPResource.GetString(CultureInfo.CurrentCulture, "VersionsSortAscending", new object[0]), text3 + text + "/images/sortazlang.gif", Page.ClientScript.GetPostBackEventReference(this, "Sort" + CtlIdSeparator + "ASC" + CtlIdSeparator + "%FIELDNAME%")));
						((Control)(object)val).Controls.Add((Control)new MenuItemTemplate(SPResource.GetString(CultureInfo.CurrentCulture, "VersionsSortDescending", new object[0]), text3 + text + "/images/sortzalang.gif", Page.ClientScript.GetPostBackEventReference(this, "Sort" + CtlIdSeparator + "DESC" + CtlIdSeparator + "%FIELDNAME%")));
					}
				}
				Menu val2 = new Menu(text2);
				for (int j = 0; j < dataControlFieldHeaderCell.Controls.Count; j++)
				{
					Control control = dataControlFieldHeaderCell.Controls[j];
					if (control is LinkButton linkButton)
					{
						linkButton.Text = SPHttpUtility.HtmlEncode(linkButton.Text);
					}
					dataControlFieldHeaderCell.Controls.Remove(control);
					((Control)(object)val2).Controls.Add(control);
				}
				dataControlFieldHeaderCell.Controls.Add((Control)(object)val2);
				dataControlFieldHeaderCell.CssClass = "ms-vh2";
				dataControlFieldHeaderCell.Attributes.Add("nowrap", "true");
				val2.UseMaximumWidth = true;
				val2.TemplateId = "SmtGridViewFilterMenuTemplate";
				((Control)(object)val2).ID = ID + "_" + internalName;
				val2.TokenNamesAndValues.Add("FIELDDISPLAYNAME", SPHttpUtility.NoEncode(text2));
				val2.TokenNamesAndValues.Add("FIELDNAME", SPHttpUtility.NoEncode(internalName));
				val2.SuppressBubbleIfPostback = true;
				val2.CancelOnclickEvent = false;
				if (DataSource.ColumnDefinitions.IsFilterable(text2))
				{
					if (!string.IsNullOrEmpty(isFiltering(internalName)))
					{
						val2.RightImageUrl = IconStopFilter;
					}
					val2.ClientOnClickPreMenuOpen = "SPGridView_FilterPreMenuOpen('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "', '%TEMPLATECLIENTID%', '%MENUCLIENTID%', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(internalName) + "', event); ";
				}
				else
				{
					val2.ClientOnClickPreMenuOpen = "SmtGridView_ClearOldFilterValuesFromMenuTemplate('%TEMPLATECLIENTID%','%MENUCLIENTID%');";
				}
			}
		}
	}

	internal void SetReportProperties(string reportId)
	{
		if (SmtReportsList == null)
		{
			return;
		}
		bool isReportsViewSelected = false;
		if (!string.IsNullOrEmpty(reportId))
		{
			if (int.TryParse(reportId, out var result) && result >= 0)
			{
				isReportsViewSelected = configureReportParams(result);
			}
		}
		else
		{
			SmtQueryParameters = null;
		}
		IsReportsViewSelected = isReportsViewSelected;
		raiseClearRelatedContext(new EventArgs());
	}

	private static string GetUserID()
	{
		string result = string.Empty;
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			result = ((SPMember)SPContext.Current.Web.CurrentUser).ID.ToString(CultureInfo.InvariantCulture);
		}
		return result;
	}

	internal static string GetListBaseType(string listBaseType)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.FastFXMyTasksUnexperiment))
		{
			string text;
			if ((text = listBaseType) != null && text == "<Lists ServerTemplate=\"107\"/>")
			{
				if (SPContext.Current == null || SPContext.Current.Web == null)
				{
					return listBaseType;
				}
				string userID = GetUserID();
				if (string.IsNullOrEmpty(userID))
				{
					return listBaseType;
				}
				SPSiteDataQuery val = new SPSiteDataQuery();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Where><Eq><FieldRef ID=\"");
				Guid assignedTo = SPBuiltInFieldId.AssignedTo;
				stringBuilder.Append(assignedTo.ToString("B"));
				stringBuilder.Append("\" LookupId=\"TRUE\"/>");
				stringBuilder.Append("<Value Type=\"Integer\">");
				stringBuilder.Append(GetUserID());
				stringBuilder.Append("</Value></Eq></Where>");
				val.Query = stringBuilder.ToString();
				val.Webs = "<Webs Scope=\"Recursive\" />";
				val.Lists = "<Lists ServerTemplate=\"107\"/>";
				DataTable siteData = SPContext.Current.Web.GetSiteData(val);
				if (siteData.Rows.Count > 0)
				{
					return listBaseType;
				}
				return string.Empty;
			}
			return listBaseType;
		}
		return listBaseType;
	}

	private bool configureReportParams(int id)
	{
		//IL_00c2: Expected O, but got Unknown
		bool result = false;
		if (SmtReportsList == null)
		{
			return false;
		}
		try
		{
			SPListItem itemById = SmtReportsList.GetItemById(id);
			if (itemById != null)
			{
				SMQueryParams sMQueryParams = new SMQueryParams();
				sMQueryParams.QueryId = id.ToString(CultureInfo.InvariantCulture);
				sMQueryParams.IsRecursive = true;
				sMQueryParams.QueryTitle = SiteManagerUtils.ReportsListItemTitleIdOrTitle(itemById);
				sMQueryParams.QueryText = enableArithmeticSupportForXml(itemById[RootProvisioner.ReportsListQueryXmlInternalName] as string);
				sMQueryParams.ListBaseType = GetListBaseType(itemById[RootProvisioner.ReportsListBaseTypeXmlInternalName] as string);
				sMQueryParams.ViewFieldsXml = "<FieldRef Name=\"FileRef\" />";
				SmtQueryParameters = sMQueryParams;
				result = true;
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(909259370u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Smt ObjectList.configureReportParams threw ArgumentException: {0}", ex.Message);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(909259371u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Smt ObjectList.configureReportParams threw SPException: {0}", ((Exception)(object)ex3).InnerException.Message);
		}
		return result;
	}

	private static string enableArithmeticSupportForXml(string originalCamlQuery)
	{
		string value = "Today";
		if (string.IsNullOrEmpty(originalCamlQuery) || !originalCamlQuery.Contains(value))
		{
			return originalCamlQuery;
		}
		string result = originalCamlQuery;
		Regex regex = new Regex("\\s*\\[\\s*Today\\s*(.*)\\]", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		Match match = regex.Match(originalCamlQuery);
		if (match.Success)
		{
			string value2 = match.Groups[0].Value;
			char[] separator = new char[2] { '+', '-' };
			string[] array = value2.Split(separator);
			if (int.TryParse(array[checked(array.Length - 1)].TrimEnd("]".ToCharArray()), out var result2))
			{
				result = regex.Replace(originalCamlQuery, SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.UtcNow.AddDays(result2).ToLocalTime()));
			}
		}
		return result;
	}

	private string isFiltering(string columname)
	{
		foreach (Parameter filterParameter in DataSource.FilterParameters)
		{
			if (filterParameter.Name.Equals(columname))
			{
				return filterParameter.DefaultValue;
			}
		}
		return string.Empty;
	}

	private string addDistinctColumnValues(string columnName)
	{
		switch (State)
		{
		case "SmtListItemState":
		case "SmtDocLibItemState":
		case "AssetPickerDetailState":
			return GetUniqueColumnValuesForItems(columnName);
		default:
			return GetUniqueColumnValuesForContainer(columnName);
		}
	}

	private string GetUniqueColumnValuesForContainer(string columnName)
	{
		//IL_005c: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		SortedList<string, string> sortedList = new SortedList<string, string>();
		string text = isFiltering(columnName);
		if (columnName.Equals("TypeImage"))
		{
			columnName = "TypeId";
		}
		DataSourceSelectArguments arguments = new DataSourceSelectArguments();
		DataView dataView = null;
		if (!string.IsNullOrEmpty(text))
		{
			DataSource.BackupResetFilterParameters(columnName);
		}
		try
		{
			dataView = (DataView)DataSource.Select(arguments);
		}
		catch (SPQueryThrottledException ex)
		{
			SPQueryThrottledException ex2 = ex;
			ULS.SendTraceTag(1664251763u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "SiteManager Filter: Query to obtain unique values in the {0} column was throttled: {1}", columnName, ((Exception)(object)ex2).Message);
			return "__SMTThrottled__";
		}
		if (!string.IsNullOrEmpty(text))
		{
			DataSource.RestoreFilterParameters();
		}
		if (dataView == null)
		{
			return string.Empty;
		}
		DataColumn dataColumn = dataView.Table.Columns[columnName];
		if (dataColumn != null)
		{
			foreach (DataRowView item in dataView)
			{
				string text2 = item[dataColumn.Ordinal] as string;
				string text3 = item[dataColumn.Ordinal] as string;
				if (columnName.Equals("TypeId"))
				{
					text3 = ObjectSerializer.SmtObjectTypeDisplayValue(text3) + "__TypeImage" + text2;
					if (string.IsNullOrEmpty(text3))
					{
						continue;
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					if (text.Equals(text2))
					{
						text3 = "__Clear" + text3;
					}
					if (!sortedList.ContainsKey(text2))
					{
						sortedList.Add(text2, text3);
					}
				}
			}
		}
		stringBuilder.Append(DataSource.ColumnDefinitions.GetExternalName(columnName));
		foreach (string value in sortedList.Values)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(value.Replace("%", "%25").Replace(";", "%3b"));
		}
		return stringBuilder.ToString();
	}

	private string GetUniqueColumnValuesForItems(string columnName)
	{
		//IL_00fd: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		DataSourceSelectArguments arguments = new DataSourceSelectArguments();
		SMDataSource sMDataSource = new SMDataSource();
		string text = isFiltering(columnName);
		sMDataSource.SelectParameters.Add("Context", SmtContext);
		sMDataSource.SelectParameters.Add("ColumnName", columnName);
		sMDataSource.SelectParameters.Add("ViewName", ListViewName);
		sMDataSource.ViewName = "UniqueColumnView";
		sMDataSource.IsConfigured = true;
		DataView dataView = null;
		if (!string.IsNullOrEmpty(text))
		{
			foreach (Parameter filterParameter in DataSource.FilterParameters)
			{
				if (!filterParameter.Name.Equals(columnName))
				{
					sMDataSource.FilterParameters.Add(filterParameter);
				}
			}
		}
		else
		{
			sMDataSource.FilterExpression = DataSource.FilterExpression;
		}
		try
		{
			dataView = (DataView)sMDataSource.Select(arguments);
		}
		catch (SPQueryThrottledException ex)
		{
			SPQueryThrottledException ex2 = ex;
			ULS.SendTraceTag(1664251764u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "SiteManager Filter: Query to obtain unique values in the {0} column was throttled: {1}", columnName, ((Exception)(object)ex2).Message);
			return "__SMTThrottled__";
		}
		if (dataView == null)
		{
			return string.Empty;
		}
		SortedList<string, string> sortedList = new SortedList<string, string>();
		foreach (DataRowView item in dataView)
		{
			string text2 = item[1] as string;
			if (!string.IsNullOrEmpty(text2))
			{
				if (text.Equals(text2))
				{
					text2 = "__Clear" + text2;
				}
				sortedList.Add(item[0] as string, text2);
			}
		}
		stringBuilder.Append(DataSource.ColumnDefinitions.GetExternalName(columnName));
		foreach (string value in sortedList.Values)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(value.Replace("%", "%25").Replace(";", "%3b"));
		}
		return stringBuilder.ToString();
	}

	private string GenerateMenuCallBackScript(string context)
	{
		string text = SPResource.GetString(CultureInfo.CurrentCulture, "CallbackTimeout", new object[0]);
		return "MMU_CallbackPreMenuOpen('%TEMPLATECLIENTID%', '%MENUCLIENTID%', '" + Page.ClientScript.GetCallbackEventReference(this, "'" + SPHttpUtility.HtmlEncode(context) + "'", "MMU_CallbackHandler", "'__CALLBACKCONTEXT__'", "MMU_CallbackErrHandler", useAsync: true).Replace("'", "\\'") + "', 60000, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', event); ";
	}

	private string HandleMenuCallBack(string context)
	{
		if (string.IsNullOrEmpty(context))
		{
			return string.Empty;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(context);
		if (objectSerializer == null || !objectSerializer.DoesObjectExist)
		{
			return string.Empty;
		}
		string parent = objectSerializer.Parent;
		if (string.IsNullOrEmpty(parent))
		{
			return string.Empty;
		}
		ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(parent);
		SmtEcbMenu smtEcbMenu = SmtEcbMenuFactory.CreateSmtEcbMenu(NamingContainer, this, objectSerializer, objectSerializer2, "OL");
		MenuTemplate template = ((Menu)smtEcbMenu).Template;
		StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		template.RenderChildrenOnly = true;
		((Control)(object)template).RenderControl(writer);
		string empty = string.Empty;
		empty = empty + ((Menu)smtEcbMenu).DisabledMenuItemIds.Replace(Menu.AttributeListDelimiterAsString, Menu.AttributeListDelimiterEncoded) + Menu.AttributeListDelimiterAsString;
		empty = empty + ((Menu)smtEcbMenu).HiddenMenuItemIds.Replace(Menu.AttributeListDelimiterAsString, Menu.AttributeListDelimiterEncoded) + Menu.AttributeListDelimiterAsString;
		empty = empty + ((Menu)smtEcbMenu).CheckedMenuItemIds.Replace(Menu.AttributeListDelimiterAsString, Menu.AttributeListDelimiterEncoded) + Menu.AttributeListDelimiterAsString;
		empty = empty + ((Menu)smtEcbMenu).TokenValues.Replace(Menu.AttributeListDelimiterAsString, Menu.AttributeListDelimiterEncoded) + Menu.AttributeListDelimiterAsString;
		return empty + stringWriter.ToString().Replace(Menu.AttributeListDelimiterAsString, Menu.AttributeListDelimiterEncoded);
	}

	private void AddSelectParameter(string name, string id, string propertyname)
	{
		DataSource.SelectParameters.Add(new ControlParameter(name, id, propertyname));
	}

	private string getAnchorTag(string nodeIdentity)
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SiteContext, nodeIdentity);
		StringBuilder stringBuilder = new StringBuilder();
		if (objectSerializer.Type != "Area")
		{
			stringBuilder.Append(SPHttpUtility.HtmlEncode(objectSerializer.Web.Title));
			stringBuilder.Append(" > ");
		}
		stringBuilder.Append("<a Id=\"");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(nodeIdentity));
		stringBuilder.Append("\" ");
		stringBuilder.Append(GetLinkForAnchor(relatedviewMasterControl, nodeIdentity));
		stringBuilder.Append(">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(objectSerializer.Title));
		stringBuilder.Append("</a> ");
		return stringBuilder.ToString();
	}

	private string GetLinkForRelatedItem(string nodeIdentity)
	{
		if (string.IsNullOrEmpty(nodeIdentity))
		{
			return string.Empty;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SiteContext, nodeIdentity);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(" href=\"javascript:SmtEcbNavigateUrl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SmtUrlGenerator.GetNavLink(objectSerializer)));
		stringBuilder.Append("')\"");
		return stringBuilder.ToString();
	}

	public string MenuMarkup(string data, string nodeIdentity)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = data;
		string text2 = string.Empty;
		smtEcbMenu = null;
		if (!string.IsNullOrEmpty(nodeIdentity) && ObjectSerializer.IsValidContext(nodeIdentity))
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SiteContext, SPHttpUtility.HtmlDecode(nodeIdentity));
			ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(SiteContext, SmtContext);
			if (objectSerializer != null && objectSerializer.DoesObjectExist)
			{
				if (objectSerializer.Type == "SPFile" || objectSerializer.Type == "SPListItem")
				{
					smtEcbMenu = new SmtGenericCallBackEcbMenu(NamingContainer, this, objectSerializer);
					string uniqueControlId = CommonUtilities.GetUniqueControlId("EcbEnabledTreeNode");
					((Menu)smtEcbMenu).ClientIdOverride = uniqueControlId;
					((Menu)smtEcbMenu).AlignmentElementOverrideClientId = uniqueControlId + "_t";
					((Menu)smtEcbMenu).Template.UseShortId = false;
					smtEcbMenu.SetupMenuItems();
					((Menu)smtEcbMenu).ClientOnClickPreMenuOpen = GenerateMenuCallBackScript(objectSerializer.Id);
				}
				else
				{
					smtEcbMenu = SmtEcbMenuFactory.CreateSmtEcbMenu(NamingContainer, this, objectSerializer, objectSerializer2, "OL");
				}
				text2 = ((objectSerializer != null && !string.IsNullOrEmpty(objectSerializer.AutomationId)) ? objectSerializer.AutomationId : string.Empty);
				text = (string.IsNullOrEmpty(text2) ? data : SmtUrlGenerator.GetNavLink(objectSerializer));
				if (objectSerializer.Web != null && objectSerializer.Web != SPContext.Current.Web)
				{
					objectSerializer.Web.Close();
				}
			}
		}
		stringBuilder.Append("<span id=\"OL_Menu_");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(text2));
		stringBuilder.Append("\">");
		if (smtEcbMenu == null)
		{
			string text3 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(text));
			if (!string.IsNullOrEmpty(text3) && Uri.IsWellFormedUriString(text3, UriKind.RelativeOrAbsolute))
			{
				stringBuilder.Append("<a href=\"");
				stringBuilder.Append(text3);
				stringBuilder.Append("\">");
				stringBuilder.Append(data);
				stringBuilder.Append("</a> ");
			}
			else
			{
				stringBuilder.Append(data);
			}
			stringBuilder.Append("</span>");
			return stringBuilder.ToString();
		}
		stringBuilder.Append(((Menu)smtEcbMenu).PreLinkHtml);
		string nodeIdentity2 = SPHttpUtility.HtmlDecode(nodeIdentity);
		stringBuilder.Append("<a Id=\"");
		stringBuilder.Append(((Control)(object)smtEcbMenu).ClientID);
		stringBuilder.Append("\" ");
		stringBuilder.Append((State == "SmtViewRelatedState") ? GetLinkForRelatedItem(nodeIdentity2) : GetLinkForAnchor(this, nodeIdentity2));
		stringBuilder.Append(((Menu)smtEcbMenu).LinkExtraAttributes);
		stringBuilder.Append(">");
		stringBuilder.Append(data);
		stringBuilder.Append("</a> ");
		stringBuilder.Append(((Menu)smtEcbMenu).PostLinkHtml);
		stringBuilder.Append("</span>");
		return stringBuilder.ToString();
	}

	internal string AssetUrlHiddenMarkup(string data, string nodeIdentity)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<a Id=\"OL_AssetUrlDataLink_");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(nodeIdentity));
		stringBuilder.Append("\" style=\"DISPLAY: NONE; \" name=\"SMItemUrlDataLink\" ");
		stringBuilder.Append(GetAssetPickerLinkForAnchor(this, nodeIdentity));
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SiteContext, nodeIdentity);
		stringBuilder.Append(" navUrl=\"");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(SmtUrlGenerator.GetNavLink(objectSerializer)));
		stringBuilder.Append("\"");
		string value = " isContainer=\"false\"";
		if ("SPListItem" != objectSerializer.Type && "SPFile" != objectSerializer.Type)
		{
			value = " isContainer=\"true\"";
		}
		stringBuilder.Append(value);
		stringBuilder.Append(" propsUrl=\"");
		string text = string.Empty;
		if (objectSerializer.ListItem != null)
		{
			text = SmtUrlGenerator.GetListItemPropertiesLink(objectSerializer.ListItem, readOnlyView: true);
		}
		stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
		stringBuilder.Append("\"");
		stringBuilder.Append(">");
		stringBuilder.Append(data);
		stringBuilder.Append("</a> ");
		return stringBuilder.ToString();
	}

	private string GetLinkForAnchor(SMObjectList ctl, string nodeIdentity)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SiteContext, nodeIdentity);
		string text = SPHttpUtility.HtmlEncode(nodeIdentity);
		switch (objectSerializer.Type)
		{
		case "SPWeb":
			stringBuilder.Append(" href=\"javascript: ");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(ctl, "Goto" + base.IdSeparator + text));
			stringBuilder.Append("\"");
			break;
		case "Area":
			stringBuilder.Append(" href=\"javascript: ");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(ctl, "Goto" + base.IdSeparator + text));
			stringBuilder.Append("\"");
			break;
		case "SPFolder":
			stringBuilder.Append(" href=\"javascript: ");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(ctl, "Goto" + base.IdSeparator + text));
			stringBuilder.Append("\"");
			break;
		case "SPList":
			stringBuilder.Append(" href=\"javascript: ");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(ctl, "Goto" + base.IdSeparator + text));
			stringBuilder.Append("\"");
			break;
		case "SPListItem":
		case "SPFile":
			stringBuilder.Append(" href=\"javascript:SmtEcbNavigateUrl('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SmtUrlGenerator.GetNavLink(objectSerializer)));
			if (objectSerializer.Type == "SPListItem" && objectSerializer.ListItem != null && objectSerializer.ListItem.File == null && objectSerializer.ListItem.Folder == null)
			{
				stringBuilder.Append("&");
				stringBuilder.Append(ctl.SourceParameter);
			}
			stringBuilder.Append("')\"");
			break;
		}
		return stringBuilder.ToString();
	}

	private string GetAssetPickerLinkForAnchor(SMObjectList ctl, string nodeIdentity)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SiteContext, nodeIdentity);
		string text = SPHttpUtility.HtmlEncode(nodeIdentity);
		switch (objectSerializer.Type)
		{
		case "SPWeb":
			stringBuilder.Append(" href=\"javascript: ");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(ctl, "Goto" + base.IdSeparator + text));
			stringBuilder.Append("\"");
			break;
		case "Area":
			stringBuilder.Append(" href=\"javascript: ");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(ctl, "Goto" + base.IdSeparator + text));
			stringBuilder.Append("\"");
			break;
		case "SPFolder":
			stringBuilder.Append(" href=\"javascript: ");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(ctl, "Goto" + base.IdSeparator + text));
			stringBuilder.Append("\"");
			break;
		case "SPList":
			stringBuilder.Append(" href=\"javascript: ");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(ctl, "Goto" + base.IdSeparator + text));
			stringBuilder.Append("\"");
			break;
		case "SPListItem":
		case "SPFile":
			stringBuilder.Append(" href=\"javascript:SmtEcbNavigateUrl('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SmtUrlGenerator.GetNavLink(objectSerializer)));
			if (objectSerializer.Type == "SPListItem" && objectSerializer.ListItem != null && objectSerializer.ListItem.File == null)
			{
				stringBuilder.Append("&");
				stringBuilder.Append(ctl.SourceParameter);
			}
			stringBuilder.Append("')\"");
			break;
		}
		return stringBuilder.ToString();
	}

	internal string GetGotoCmdPostBackClientEvent(string nodeIdentity)
	{
		return Page.ClientScript.GetPostBackEventReference(this, "Goto" + base.IdSeparator + nodeIdentity);
	}

	internal void Configure()
	{
		if (string.IsNullOrEmpty(State))
		{
			State = SmtStateMap.DetermineState(this);
		}
		else
		{
			stateobj = statemap[State];
		}
		if (stateobj == null)
		{
			ULS.SendTraceTag(913799031u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMObjectList.Handle_LoadCompleteEvent - null state object");
			throw new InvalidDataException(Resources.GetFormattedString("SMUnknownState", ID));
		}
		stateobj.Configure(this);
	}

	private static string GetId(string inputString)
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty(inputString))
		{
			return result;
		}
		int num = inputString.IndexOf("Value=\"", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			result = inputString.Substring(num).Split("\"".ToCharArray())[1];
		}
		return result;
	}

	private void Delete(ArrayList objectIds)
	{
		ULS.SendTraceTag(896218746u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.Delete - begin", null);
		checked
		{
			if (objectIds != null)
			{
				SmtInvokeCommonOperations.DeleteList(objectIds, SiteContext);
				DataSourceModificationCount++;
				ULS.SendTraceTag(896218932u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMObjectList.Delete - end", null);
			}
		}
	}

	private static string getParent(string nodeContext)
	{
		string result = nodeContext;
		if (!string.IsNullOrEmpty(nodeContext))
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(contextSite, nodeContext);
			if (objectSerializer != null && objectSerializer.DoesObjectExist)
			{
				result = objectSerializer.Parent;
			}
		}
		return result;
	}

	private bool holdsContext(ArrayList nodes)
	{
		foreach (string node in nodes)
		{
			if (node.Equals(SmtContext))
			{
				return true;
			}
		}
		return false;
	}
}

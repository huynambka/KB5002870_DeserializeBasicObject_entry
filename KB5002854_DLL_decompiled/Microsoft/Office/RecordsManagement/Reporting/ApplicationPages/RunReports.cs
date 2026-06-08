using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Analytics.Reporting;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.RecordsManagement.Reporting.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RunReports : LayoutsPageBase, IPostBackEventHandler
{
	protected const string strCustomizeQueryPage = "CustomizeReport.aspx";

	protected const string strParamBackType = "backtype";

	protected const string strParamBackTypeList = "list";

	protected const string strParamBackTypeItem = "item";

	protected internal const string ParamReportId = "ReportId";

	protected internal const string ParamCategory = "Category";

	protected internal const string ParamItemId = "ID";

	protected internal const string ParamListId = "List";

	protected internal const string ParamWebId = "web";

	protected Label lbReportCategoryTitle;

	protected Label lbReportCategoryDescription;

	protected StyleBlock HideSideNavBoxStyles;

	private ReportingGallery m_rg;

	protected SortedList slReports;

	protected IList<Report> reports;

	protected IList<string> subcategories;

	protected SPListItem itemGoBack;

	protected SPList listGoBack;

	protected SPWeb web;

	protected string strImageBaseUrl;

	protected string strCategory;

	protected string strSubcategory;

	protected SortedList slSubcategory;

	protected Report reportCur;

	protected Hashtable htWorkflowReportNameAssociation = new Hashtable();

	protected ReportingGallery Gallery
	{
		get
		{
			if (m_rg == null)
			{
				m_rg = new ReportingGallery(web.Site);
			}
			return m_rg;
		}
	}

	protected bool IsWorkflowReport => IsReportOfType(strCategory, "Workflow");

	protected override SPBasePermissions RightsRequired => ReportCategoryRightsRequired(strCategory);

	protected override bool RequireSiteAdministrator => ReportCategoryRequiresSiteAdmin(strCategory);

	private void GetTargetListAndItem()
	{
		bool flag = string.Equals(((Page)this).Request.QueryString["backtype"], "item", StringComparison.OrdinalIgnoreCase);
		bool value = flag || string.Equals(((Page)this).Request.QueryString["backtype"], "list", StringComparison.OrdinalIgnoreCase);
		GetTargetListAndItem(((Page)this).Request, web, value, flag, out listGoBack, out itemGoBack);
	}

	internal static void GetTargetListAndItem(HttpRequest request, SPWeb web, out SPList list, out SPListItem item)
	{
		GetTargetListAndItem(request, web, null, null, out list, out item);
	}

	private static void GetTargetListAndItem(HttpRequest request, SPWeb web, bool? fHasList, bool? fHasItem, out SPList list, out SPListItem item)
	{
		GetTargetListAndItems(request, web, fHasList, fHasItem, out list, out var items);
		if (items != null)
		{
			item = items[0];
		}
		else
		{
			item = null;
		}
	}

	private static void GetTargetListAndItems(HttpRequest request, SPWeb web, bool? fHasList, bool? fHasItem, out SPList list, out IList<SPListItem> items)
	{
		list = null;
		items = null;
		string text = request.QueryString["List"];
		string text2 = request.QueryString["ID"];
		if (!fHasItem.HasValue)
		{
			fHasItem = !string.IsNullOrEmpty(text2);
		}
		if (!fHasList.HasValue)
		{
			fHasList = fHasItem == true || !string.IsNullOrEmpty(text);
		}
		if (fHasList != true)
		{
			return;
		}
		list = web.Lists[new Guid(text)];
		if (fHasItem == true)
		{
			items = new List<SPListItem>();
			string[] array = text2.Split(',');
			foreach (string s in array)
			{
				SPListItem itemById = list.GetItemById(int.Parse(s, CultureInfo.InvariantCulture));
				items.Add(itemById);
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		bool visible = false;
		((LayoutsPageBase)this).OnLoad(e);
		web = SPControl.GetContextWeb(((Control)(object)this).Context);
		strImageBaseUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/";
		strCategory = ((Page)this).Request.QueryString["Category"];
		if ((IsReportOfType(strCategory, "AnalyticsSiteCollection") && !web.UserIsSiteAdmin) || (IsReportOfType(strCategory, "AnalyticsSite") && !web.UserIsWebAdmin))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		GetTargetListAndItem();
		if (!((Page)this).IsPostBack)
		{
			Gallery.GetReportsByCategoryForUI(strCategory, web.Locale, out slReports, out reports, out subcategories);
			if (slReports == null || slReports.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			if (IsReportOfType(strCategory, "Auditing"))
			{
				lbReportCategoryTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_title2") as string, new object[1] { ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_category_audit") as string }));
				lbReportCategoryDescription.Text = SPHttpUtility.HtmlEncode(((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_description_audit") as string);
			}
			else if (IsReportOfType(strCategory, "Workflow"))
			{
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)listGoBack;
				lbReportCategoryTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_title2") as string, new object[1] { ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_category_workflow") as string }));
				lbReportCategoryDescription.Text = SPHttpUtility.HtmlEncode(((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_description_workflow") as string);
				InterpretReportsForWorkflow();
			}
			else
			{
				if (!IsReportOfTypeOrSubtype(strCategory, "Analytics"))
				{
					throw new InvalidOperationException();
				}
				string resourceKey = "reporting_description_analytics_sitecollection";
				if (IsReportOfType(strCategory, "Analytics"))
				{
					ReportBase report = CreateReport(web, AnalyticsReport.ReportIds[0].ToString());
					GenerateAndTransmitAnalyticsReport(report);
					return;
				}
				if (IsReportOfType(strCategory, "AnalyticsSite"))
				{
					((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)web;
					resourceKey = "reporting_description_analytics_site";
				}
				else if (IsReportOfType(strCategory, "AnalyticsSearch"))
				{
					visible = true;
				}
				lbReportCategoryTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_title2") as string, new object[1] { ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_category_analytics") as string }));
				lbReportCategoryDescription.Text = SPHttpUtility.HtmlEncode(((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", resourceKey) as string);
			}
		}
		if (HideSideNavBoxStyles != null)
		{
			((Control)(object)HideSideNavBoxStyles).Visible = visible;
		}
	}

	private void InterpretReportsForWorkflow()
	{
		if (slReports == null)
		{
			return;
		}
		SPWorkflowAssociationCollection workflowAssociations = listGoBack.WorkflowAssociations;
		SortedList sortedList = new SortedList();
		Hashtable hashtable = new Hashtable();
		SPWorkflowAssociation val = null;
		for (int i = 0; i < ((SPBaseCollection)workflowAssociations).Count; i++)
		{
			val = workflowAssociations[i];
			string text = hashtable[val.BaseId] as string;
			string text2 = SPHttpUtility.UrlKeyValueEncode(val.Name);
			hashtable[val.BaseId] = (string.IsNullOrEmpty(text) ? text2 : (text + "|" + text2));
			htWorkflowReportNameAssociation[text2] = val.Id;
		}
		SPContentTypeCollection contentTypes = listGoBack.ContentTypes;
		for (int j = 0; j < ((SPBaseCollection)contentTypes).Count; j++)
		{
			SPContentType val2 = contentTypes[j];
			workflowAssociations = val2.WorkflowAssociations;
			val = null;
			for (int k = 0; k < ((SPBaseCollection)workflowAssociations).Count; k++)
			{
				val = workflowAssociations[k];
				if (val.HistoryListId != Guid.Empty)
				{
					string text3 = hashtable[val.BaseId] as string;
					string text4 = SPHttpUtility.UrlKeyValueEncode(val.Name);
					string text5 = string.Format(CultureInfo.InvariantCulture, ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_WorkflowContentTypeAssociationSubcategory") as string, new object[3]
					{
						val2.Name,
						((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_WorkflowContentTypeAssociationSeparator") as string,
						text4
					});
					hashtable[val.BaseId] = (string.IsNullOrEmpty(text3) ? text5 : (text3 + "|" + text5));
					htWorkflowReportNameAssociation[text5] = val.Id;
				}
			}
		}
		SortedList sortedList2 = slReports[Guid.Empty.ToString()] as SortedList;
		if (sortedList2 != null)
		{
			slReports.Remove(Guid.Empty.ToString());
			IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!slReports.Contains(enumerator.Key.ToString()))
				{
					string text6 = enumerator.Value as string;
					string[] array = text6.Split('|');
					for (int l = 0; l < array.Length; l++)
					{
						sortedList.Add(array[l], sortedList2);
					}
				}
			}
		}
		for (int m = 0; m < slReports.Count; m++)
		{
			string g = slReports.GetKey(m) as string;
			string text7 = hashtable[new Guid(g)] as string;
			if (string.IsNullOrEmpty(text7))
			{
				continue;
			}
			SortedList sortedList3 = slReports.GetByIndex(m) as SortedList;
			if (sortedList3 != null && sortedList2 != null)
			{
				for (int n = 0; n < sortedList2.Count; n++)
				{
					sortedList3.Add(sortedList2.GetKey(n), sortedList2.GetByIndex(n));
				}
			}
			string[] array2 = text7.Split('|');
			for (int num = 0; num < array2.Length; num++)
			{
				sortedList.Add(array2[num], sortedList3);
			}
		}
		slReports = sortedList;
		reports = ReportingGallery.GetFlatReportsFromCategorizedReports(slReports, out subcategories);
	}

	void IPostBackEventHandler.RaisePostBackEvent(string strReportParams)
	{
		if (IsReportOfTypeOrSubtype(strCategory, "Analytics"))
		{
			int num = "ReportId".Length + 1;
			int num2 = strReportParams.IndexOf('&');
			string strReportId = strReportParams.Substring(num, ((num2 > 0) ? num2 : strReportParams.Length) - num);
			GenerateAndTransmitAnalyticsReport(CreateReport(web, strReportId));
		}
		else
		{
			RedirectToQueryCustomizationPage(strReportParams);
		}
	}

	private void GenerateAndTransmitAnalyticsReport(ReportBase report)
	{
		if (IsReportOfType(strCategory, "Analytics"))
		{
			GetTargetListAndItems(((Page)this).Request, web, true, true, out var _, out var items);
			foreach (SPListItem item in items)
			{
				if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)1))
				{
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
					return;
				}
			}
		}
		Hashtable query = UpdateReportQuery(web, report, ((Control)(object)this).Context, null);
		report.GenerateAndTransmitReport(query, ((Control)(object)this).Context);
	}

	private void RedirectToQueryCustomizationPage(string strReportParams)
	{
		if (string.IsNullOrEmpty(strReportParams))
		{
			throw new ArgumentNullException("strReportParams");
		}
		StringBuilder stringBuilder = new StringBuilder("CustomizeReport.aspx");
		stringBuilder.Append("?");
		stringBuilder.Append(strReportParams);
		string value = ((Page)this).Request.QueryString["IsDlg"];
		KeyValuePair<string, string>[] array = new KeyValuePair<string, string>[4]
		{
			new KeyValuePair<string, string>("Category", strCategory),
			new KeyValuePair<string, string>("List", (listGoBack != null) ? listGoBack.ID.ToString() : string.Empty),
			new KeyValuePair<string, string>("ID", (itemGoBack != null) ? ((SPItem)itemGoBack).ID.ToString(CultureInfo.InvariantCulture) : string.Empty),
			new KeyValuePair<string, string>("IsDlg", value)
		};
		KeyValuePair<string, string>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			KeyValuePair<string, string> keyValuePair = array2[i];
			if (!string.IsNullOrEmpty(keyValuePair.Value))
			{
				stringBuilder.Append('&');
				stringBuilder.Append(keyValuePair.Key);
				stringBuilder.Append('=');
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(keyValuePair.Value));
			}
		}
		SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)69, ((Control)(object)this).Context);
	}

	internal static ReportBase CreateReport(SPWeb web, string strReportId)
	{
		Guid reportId = new Guid(strReportId);
		ReportingGallery reportingGallery = new ReportingGallery(web.Site);
		return reportingGallery.GetReportById(reportId);
	}

	internal static Hashtable UpdateReportQuery(SPWeb web, ReportBase report, HttpContext context, Hashtable htQuery)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (report == null)
		{
			throw new ArgumentNullException("report");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (htQuery == null)
		{
			htQuery = report.DefaultQuery;
		}
		if (htQuery == null)
		{
			htQuery = new Hashtable();
		}
		string value = context.Request.QueryString["ID"];
		string value2 = context.Request.QueryString["List"];
		string value3 = context.Request.QueryString["web"];
		string value4 = context.Request.QueryString["AssociationId"];
		string value5 = context.Request.QueryString["Tenant"];
		string value6 = context.Request.QueryString["AppId"];
		string value7 = context.Request.QueryString["ItemUrl"];
		if (!htQuery.Contains("web"))
		{
			if (!string.IsNullOrEmpty(value3))
			{
				htQuery["web"] = value3;
			}
			else if (!(report is IReportingGalleryReport reportingGalleryReport) || !IsReportOfType(reportingGalleryReport.Category, "AnalyticsSiteCollection"))
			{
				htQuery["web"] = web.ID.ToString();
			}
		}
		if (!htQuery.Contains("List") && !string.IsNullOrEmpty(value2))
		{
			htQuery["List"] = value2;
		}
		if (!htQuery.Contains("ID") && !string.IsNullOrEmpty(value))
		{
			htQuery["ID"] = value;
		}
		if (!htQuery.Contains("AssociationId") && !string.IsNullOrEmpty(value4))
		{
			htQuery["AssociationId"] = value4;
		}
		if (!htQuery.Contains("Tenant") && !string.IsNullOrEmpty(value5))
		{
			htQuery["Tenant"] = value5;
		}
		if (!htQuery.Contains("AppId") && !string.IsNullOrEmpty(value6))
		{
			htQuery["AppId"] = value6;
		}
		if (!htQuery.Contains("ItemUrl") && !string.IsNullOrEmpty(value7))
		{
			htQuery["ItemUrl"] = value7;
		}
		return htQuery;
	}

	internal static bool IsReportOfTypeOrSubtype(string strCategory, string strType)
	{
		if (!string.IsNullOrEmpty(strCategory))
		{
			return strCategory.StartsWith(strType, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool IsReportOfType(string strCategory, string strType)
	{
		return string.Equals(strCategory, strType, StringComparison.OrdinalIgnoreCase);
	}

	internal static SPBasePermissions ReportCategoryRightsRequired(string strCategory)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions val = LayoutsPageBase.DefaultLayoutsRights;
		if (IsReportOfType(strCategory, "FilePlan"))
		{
			val = (SPBasePermissions)(val | 0x800);
		}
		else if (IsReportOfType(strCategory, "AnalyticsSite"))
		{
			val = (SPBasePermissions)(val | 0x40000000);
		}
		else if (!ReportCategoryRequiresSiteAdmin(strCategory))
		{
			val = (SPBasePermissions)(val | 1);
		}
		return val;
	}

	internal static bool ReportCategoryRequiresSiteAdmin(string strCategory)
	{
		return IsReportOfType(strCategory, "Auditing");
	}
}

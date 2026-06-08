using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Reporting.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CustomizeReport : LayoutsPageBase
{
	private class AuditReportLogData : IDisposable
	{
		private DateTime start;

		private bool status;

		private SPContext currentCtx;

		private string reportName;

		private DateTime? rangeStart;

		private DateTime? rangeEnd;

		private string eventIDs;

		private string userFilter;

		private static LogTableSchema<AuditReportLogData>[] schema = new LogTableSchema<AuditReportLogData>[13]
		{
			new LogTableSchema<AuditReportLogData>("SourceId", (Func<AuditReportLogData, string>)((AuditReportLogData data) => "AuditLogReport")),
			new LogTableSchema<AuditReportLogData>("Status", (Func<AuditReportLogData, string>)((AuditReportLogData data) => AuditOpticsUtils.Format(data.Status))),
			new LogTableSchema<AuditReportLogData>("SiteId", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.SiteId.ToString("B").ToUpper())),
			new LogTableSchema<AuditReportLogData>("UserId", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.UserId.ToString())),
			new LogTableSchema<AuditReportLogData>("TenantId", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.TenantId.ToString("B").ToUpper())),
			new LogTableSchema<AuditReportLogData>("ReportName", (Func<AuditReportLogData, string>)((AuditReportLogData data) => $"\"{data.ReportName}\"")),
			new LogTableSchema<AuditReportLogData>("RangeStart", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.RangeStart.ToString())),
			new LogTableSchema<AuditReportLogData>("RangeEnd", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.RangeEnd.ToString())),
			new LogTableSchema<AuditReportLogData>("NumberOfReports", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.NumberOfReports.ToString())),
			new LogTableSchema<AuditReportLogData>("EventIDs", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.EventIDs)),
			new LogTableSchema<AuditReportLogData>("Latency", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.Latency.ToString())),
			new LogTableSchema<AuditReportLogData>("UserFilter", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.UserFilter)),
			new LogTableSchema<AuditReportLogData>("UserLogin", (Func<AuditReportLogData, string>)((AuditReportLogData data) => data.UserName))
		};

		internal int NumberOfReports { get; set; }

		internal int Latency => (int)(DateTime.Now - start).TotalMilliseconds;

		internal bool Status
		{
			get
			{
				return status;
			}
			set
			{
				status = value;
			}
		}

		internal Guid SiteId
		{
			get
			{
				Guid result = default(Guid);
				if (currentCtx != null && currentCtx.Site != null)
				{
					return currentCtx.Site.ID;
				}
				return result;
			}
		}

		internal int UserId
		{
			get
			{
				int result = 0;
				if (currentCtx != null && currentCtx.Web != null && currentCtx.Web.CurrentUser != null)
				{
					result = ((SPMember)currentCtx.Web.CurrentUser).ID;
				}
				return result;
			}
		}

		internal string UserName
		{
			get
			{
				string result = string.Empty;
				if (currentCtx != null && currentCtx.Web != null && currentCtx.Web.CurrentUser != null && ((SPPrincipal)currentCtx.Web.CurrentUser).Name != null)
				{
					result = ((SPPrincipal)currentCtx.Web.CurrentUser).Name;
				}
				return result;
			}
		}

		internal Guid TenantId
		{
			get
			{
				Guid result = default(Guid);
				if (currentCtx != null && currentCtx.Site != null && currentCtx.Site.SiteSubscription != null)
				{
					return SPSiteSubscriptionIdentifier.op_Implicit(currentCtx.Site.SiteSubscription.Id);
				}
				return result;
			}
		}

		internal string ReportName => reportName;

		internal DateTime? RangeStart => rangeStart;

		internal DateTime? RangeEnd => rangeEnd;

		internal string EventIDs => eventIDs;

		internal string UserFilter => userFilter;

		internal AuditReportLogData(SPContext currentCtx, Hashtable query, string reportName)
		{
			status = false;
			start = DateTime.Now;
			this.currentCtx = currentCtx;
			this.reportName = reportName ?? string.Empty;
			rangeStart = query["RangeStart"] as DateTime?;
			rangeEnd = query["RangeEnd"] as DateTime?;
			SPAuditEventType[] array = query["EventIds"] as SPAuditEventType[];
			eventIDs = AuditOpticsUtils.Format<SPAuditEventType>(array);
			userFilter = ((string)query["UserLogin"]) ?? string.Empty;
		}

		public void Dispose()
		{
			UlsLogger<AuditReportLogData>.Log(this, (IEnumerable<LogTableSchema<AuditReportLogData>>)schema);
		}
	}

	protected PlaceHolder PlaceholderCtrl;

	protected Label lbTitle;

	protected Label lbDescription;

	protected Button btnOK;

	protected Button btnCancel;

	protected string strCategory;

	protected bool fAnalyticsReport;

	protected bool fAnalyticsItemReport;

	protected bool fAuditingReport;

	protected bool fFilePlanReport;

	protected bool fWorkflowReport;

	protected SPWeb web;

	protected SPList list;

	protected SPListItem item;

	protected ReportBase report;

	protected CustomQueryControl queryControl;

	protected InputFormTextBox TxtReportStorageLocation;

	internal static Guid CustomizeReportLegacyAuditKillSwitchId = new Guid("b1482e0b-a1ae-44d9-9138-417234cd9664");

	protected string SourceUrl
	{
		get
		{
			if (fFilePlanReport || fWorkflowReport)
			{
				return "listedit.aspx?List=" + list.ID.ToString();
			}
			if ((fAuditingReport && item != null) || fAnalyticsItemReport)
			{
				return Utility.GetItemEditUrl(item);
			}
			return "settings.aspx";
		}
	}

	protected override SPBasePermissions RightsRequired => RunReports.ReportCategoryRightsRequired(strCategory);

	protected override bool RequireSiteAdministrator => RunReports.ReportCategoryRequiresSiteAdmin(strCategory);

	protected override void OnLoad(EventArgs e)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(e);
		web = SPControl.GetContextWeb(((Control)(object)this).Context);
		strCategory = ((Page)this).Request.QueryString["Category"];
		if (string.IsNullOrEmpty(strCategory))
		{
			throw new InvalidOperationException();
		}
		fAnalyticsReport = RunReports.IsReportOfTypeOrSubtype(strCategory, "Analytics");
		fAnalyticsItemReport = RunReports.IsReportOfType(strCategory, "Analytics");
		fAuditingReport = RunReports.IsReportOfType(strCategory, "Auditing");
		fFilePlanReport = RunReports.IsReportOfType(strCategory, "FilePlan");
		fWorkflowReport = RunReports.IsReportOfType(strCategory, "Workflow");
		if (!fAnalyticsReport && !fAuditingReport && !fFilePlanReport && !fWorkflowReport)
		{
			throw new InvalidOperationException();
		}
		RunReports.GetTargetListAndItem(((Page)this).Request, web, out list, out item);
		if (list != null && list.HasExternalDataSource)
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "feature_not_applicable_to_virtual_list"));
		}
		if (fFilePlanReport || fWorkflowReport || fAnalyticsItemReport)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)list;
			if (!((Page)this).IsPostBack && !fAnalyticsItemReport && (int)list.BaseType == 1)
			{
				((TextBox)(object)TxtReportStorageLocation).Text = list.RootFolder.ServerRelativeUrl;
			}
		}
		else if (fAuditingReport && !((Page)this).IsPostBack)
		{
			((TextBox)(object)TxtReportStorageLocation).Text = AuditLogTrimmingReportCallout.GetAuditReportStorageLocationUrl(web.Site);
		}
		if (fFilePlanReport)
		{
			report = FilePlanReport.Create(list);
		}
		else
		{
			report = RunReports.CreateReport(web, ((Page)this).Request.QueryString["ReportId"]);
		}
		lbTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "customizereport_title2") as string, new object[1] { report.ReportName }));
		lbDescription.Text = SPHttpUtility.HtmlEncode(report.Description);
		if (report is IReportingGalleryReport { QueryBuilder: not null } reportingGalleryReport)
		{
			queryControl = (CustomQueryControl)((TemplateControl)this).LoadControl(reportingGalleryReport.QueryBuilder);
			PlaceholderCtrl.Controls.Add(queryControl);
			if (!((Page)this).IsPostBack)
			{
				queryControl.Query = report.DefaultQuery;
			}
		}
	}

	public void CancelBtn_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(SourceUrl, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	public void OKBtn_Click(object sender, EventArgs e)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string text = ((TextBox)(object)TxtReportStorageLocation).Text;
		if (string.IsNullOrEmpty(text) || !SPFolderHierarchy.TryGetFolderByUrl(web, text, out var folder) || !folder.Exists)
		{
			throw new SPException(string.Format(CultureInfo.InvariantCulture, ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_InvalidRptStgLoc") as string, new object[1] { text }));
		}
		Hashtable query = RunReports.UpdateReportQuery(web, report, ((Control)(object)this).Context, (queryControl != null) ? queryControl.Query : null);
		if (!SPKillSwitch.IsActivated(CustomizeReportLegacyAuditKillSwitchId, "12/25/2017", "Customize Report Legacy Audit Killswitch"))
		{
			SPUserEngagement.WriteLog("CustomizeReportLegacyAuditByTenantAdmin", new Dictionary<string, object> { { "reportName", report.ReportName } });
		}
		using AuditReportLogData auditReportLogData = new AuditReportLogData(SPContext.Current, query, report.DefaultReportName);
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			string strReportUrl = string.Empty;
			int num = (auditReportLogData.NumberOfReports = report.AggregateReports(query, folder, delegate(int reportNo)
			{
				string text4 = ReportBase.GenerateReportFileName(PolicyResourceManager.Ids.IDS_Null, report.DefaultReportName, DateTime.Now, reportNo);
				if (string.IsNullOrEmpty(strReportUrl))
				{
					strReportUrl = folder.Url + "/" + ReportBase.GetReportFileName(text4, report.TemplateExtension);
				}
				return text4;
			}));
			if (num == 0)
			{
				throw new ReportEmptyException();
			}
			if (num > 1)
			{
				strReportUrl = folder.Url;
			}
			string text2 = default(string);
			SPUtility.DetermineRedirectUrl(SourceUrl, (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null, ref text2);
			string text3 = string.Format(CultureInfo.InvariantCulture, "success.aspx?Msg=SaveReport&NextUrl={0}&LinkUrl={1}&LinkUrlType=Document", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(text2),
				SPHttpUtility.UrlKeyValueEncode(strReportUrl)
			});
			auditReportLogData.Status = true;
			val.End(text3, (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}

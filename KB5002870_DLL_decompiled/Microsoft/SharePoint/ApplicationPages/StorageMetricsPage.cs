using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class StorageMetricsPage : LayoutsPageBase
{
	private const string MicrosoftLegalLink = "<a href=\"https://go.microsoft.com/fwlink/?LinkId=391212\">";

	private const string MicrosoftPrivacyLink = "<a href=\"https://go.microsoft.com/fwlink/?LinkId=391214\">";

	private const string GallatinLegalLink = "<a href=\"https://go.microsoft.com/fwlink/?LinkId=391216\">";

	private const string GallatinPrivacyLink = "<a href=\"https://go.microsoft.com/fwlink/?LinkId=391215\">";

	private const string CloseAnchor = "</a>";

	protected const int MaxItemsPerPage = 25;

	protected Repeater repeaterItems;

	protected HtmlTableRow noItemsMessage;

	protected Label RootBreadCrumbLabel;

	protected Label PageInfoLabel;

	protected Label lblAvailableSiteQuota;

	protected Button btnRequestQuota;

	protected HtmlGenericControl divSiteQuotaBar;

	protected HtmlTableCell tdSiteQuotaInfoSection;

	private string tenantAdminEmail = string.Empty;

	private CultureInfo tenantWebCulture = CultureInfo.InvariantCulture;

	private string tenantPortalUrl = string.Empty;

	private string manageQuotaPageUrl = string.Empty;

	private bool tenantInfoInited;

	private SPSiteSubscription siteSubscription;

	protected SPPageStatusSetter PageStatus;

	protected int PageIndex { get; set; }

	protected int PageCount { get; set; }

	protected int ItemCount { get; set; }

	private StorageMetricsOrderByColumn OrderBy { get; set; }

	protected bool IsAscending { get; set; }

	protected string Root { get; set; }

	protected string PageName => "storman.aspx";

	protected string OrderByLinkTotalSize => GenerateOrderByLink((StorageMetricsOrderByColumn)0);

	protected string ArrowHtmlTotalSize => GetArrowHtml((StorageMetricsOrderByColumn)0);

	protected string OrderByLinkLastModified => GenerateOrderByLink((StorageMetricsOrderByColumn)1);

	protected string ArrowHtmlLastModified => GetArrowHtml((StorageMetricsOrderByColumn)1);

	private bool IsO14Mode => ((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel == 14;

	protected bool HasNextPage => PageIndex < PageCount - 1;

	protected bool HasPrevPage => PageIndex > 0;

	protected string PrevPageImagePath
	{
		get
		{
			bool flag = SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID);
			return string.Format(CultureInfo.InvariantCulture, "\"/" + SPUtility.ContextLayoutsFolder + "/images/{0}\"", new object[1] { flag ? "next.gif" : "prev.gif" });
		}
	}

	protected string NextPageImagePath
	{
		get
		{
			bool flag = SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID);
			return string.Format(CultureInfo.InvariantCulture, "\"/" + SPUtility.ContextLayoutsFolder + "/images/{0}\"", new object[1] { flag ? "prev.gif" : "next.gif" });
		}
	}

	private string GetArrowHtml(StorageMetricsOrderByColumn orderBy)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (OrderBy == orderBy)
		{
			if (IsAscending)
			{
				return "<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/sort.gif\" alt=\"" + SPResource.GetString(CultureInfo.CurrentUICulture, "VersionsSortAscending", new object[0]) + "\" border=\"0\" />";
			}
			return "<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/rsort.gif\" alt=\"" + SPResource.GetString(CultureInfo.CurrentUICulture, "VersionsSortDescending", new object[0]) + "\" border=\"0\" />";
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		if (!((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
		{
			SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Site.Url + "/" + SPUtility.ContextLayoutsFolder + "/storman.aspx", (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		OrderBy = ValidateAndGetOrderBy();
		IsAscending = (SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "Asc") ?? 0) == 1;
		PageIndex = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "Page") ?? 0;
		Root = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "root") ?? "";
		if (IsO14Mode)
		{
			ref SPPageStatusSetter pageStatus = ref PageStatus;
			Control control = FindControlRec(((Control)(object)this).Page, "PageStatus");
			pageStatus = (SPPageStatusSetter)(object)((control is SPPageStatusSetter) ? control : null);
		}
		try
		{
			ListItems();
		}
		catch (NotSupportedException ex)
		{
			if (PageStatus != null)
			{
				PageStatus.AddStatus("", ex.Message, (SPPageStatusColor)2);
			}
			if (PageInfoLabel != null)
			{
				PageInfoLabel.Text = ex.Message;
			}
			return;
		}
		if (PageStatus != null)
		{
			PageStatus.AddStatus("", SPResource.GetString("StorageMetricsFreshnessWarning2", new object[0]));
		}
		if (PageInfoLabel != null)
		{
			PageInfoLabel.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "StorageMetricsFreshnessWarning2", new object[0]);
		}
		InitSiteQuota();
	}

	private void SetSiteQuotaInfoVisibility(bool visibility)
	{
		if (tdSiteQuotaInfoSection != null)
		{
			tdSiteQuotaInfoSection.Visible = visibility;
		}
	}

	private void InitSiteQuota()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (IsO14Mode || (!((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin && !SPTenantAdmin.IsCurrentUserTenantAdministrator()))
		{
			SetSiteQuotaInfoVisibility(visibility: false);
			return;
		}
		UsageInfo usage = ((UnsecuredLayoutsPageBase)this).Site.Usage;
		SPQuota quota = ((UnsecuredLayoutsPageBase)this).Site.Quota;
		if (quota == null || quota.StorageMaximumLevel <= 0 || usage.Storage < 0)
		{
			SetSiteQuotaInfoVisibility(visibility: false);
			return;
		}
		SetSiteQuotaInfoVisibility(visibility: true);
		double num = (double)(quota.StorageMaximumLevel - usage.Storage) / 1073741824.0;
		double num2 = (double)quota.StorageMaximumLevel / 1073741824.0;
		double num3 = 100 * usage.Storage / quota.StorageMaximumLevel;
		if (num <= 0.0)
		{
			num = 0.0;
		}
		string text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "StormanQuotaInfo", new object[0]), new object[2]
		{
			num.ToString("f2", CultureInfo.CurrentCulture),
			num2.ToString("f2", CultureInfo.CurrentCulture)
		});
		lblAvailableSiteQuota.Text = text;
		lblAvailableSiteQuota.Visible = true;
		string text2;
		if (num3 < 85.0)
		{
			divSiteQuotaBar.Attributes["class"] = "ms-storman-quotabarouter ms-storman-quotabarnormalcol";
			text2 = "#649b61";
		}
		else if (num3 >= 85.0 && num3 < 100.0)
		{
			divSiteQuotaBar.Attributes["class"] = "ms-storman-quotabarouter ms-storman-quotabarwarningcol";
			text2 = "#fff19d";
		}
		else
		{
			divSiteQuotaBar.Attributes["class"] = "ms-storman-quotabarouter ms-storman-quotabarcriticalcol";
			text2 = "#d80303";
		}
		divSiteQuotaBar.Attributes["title"] = text;
		divSiteQuotaBar.Attributes["alt"] = text;
		divSiteQuotaBar.InnerHtml = "<div style='width:" + ((num3 > 100.0) ? 100.0 : num3) + "px; height:8px; border: none; background-color: " + text2 + "' alt='" + num3 + "%'></div>";
		divSiteQuotaBar.Visible = true;
		if (usage.Storage >= quota.StorageMaximumLevel && (SPPersistedObject)(object)((UnsecuredLayoutsPageBase)this).Site.WebApplication.OutboundMailServiceInstance != (SPPersistedObject)null && !string.IsNullOrEmpty(((SPServiceInstance)((UnsecuredLayoutsPageBase)this).Site.WebApplication.OutboundMailServiceInstance).Server.Address))
		{
			EnsureTenantInfo();
			if (!string.IsNullOrEmpty(tenantAdminEmail) && !string.IsNullOrEmpty(tenantPortalUrl))
			{
				btnRequestQuota.Visible = true;
				btnRequestQuota.Attributes.Add("onclick", "SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.showWaitScreenWithNoClose('" + SPResource.GetString(CultureInfo.CurrentUICulture, "StormanRequestQuotaSending", new object[0]) + "', null, null,null); " + btnRequestQuota.Attributes["onclick"] + "});");
			}
			else
			{
				btnRequestQuota.Visible = false;
			}
		}
		else
		{
			btnRequestQuota.Visible = false;
		}
	}

	private void EnsureTenantInfo()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (tenantInfoInited)
		{
			return;
		}
		try
		{
			siteSubscription = ((SPContext.Current == null) ? null : SPContext.Current.SiteSubscription);
			if (siteSubscription != null)
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						SPSite tenantAdminSite = SPUtility.GetTenantAdminSite(siteSubscription);
						SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
						settings.TryGetAdminProperty("PortalUrl", ref tenantPortalUrl);
						tenantAdminEmail = SPQuotaEmail.GetTenantAdminEmails(siteSubscription);
						if (string.IsNullOrEmpty(tenantAdminEmail))
						{
							ULS.SendTraceTag(5022562u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Configuration, (ULSTraceLevel)50, "Email addresses could not be found for the tenant admin of subscription {0} from site {1}", new object[2]
							{
								((UnsecuredLayoutsPageBase)this).Site.SiteSubscription,
								((UnsecuredLayoutsPageBase)this).Site.SiteId
							});
						}
						if (tenantAdminSite != null)
						{
							manageQuotaPageUrl = tenantAdminSite.RootWeb.Url + "/" + SPUtility.GetLayoutsFolder(tenantAdminSite.RootWeb) + "/online/SiteCollections.aspx";
							tenantWebCulture = tenantAdminSite.RootWeb.LanguageCulture;
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3768922u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Cannot get tenant information for site{0}. Exception={1}", new object[2]
			{
				((UnsecuredLayoutsPageBase)this).Site.Url,
				ex.ToString()
			});
		}
		tenantInfoInited = true;
	}

	protected void OnRequestQuotaButtonClick(object sender, EventArgs e)
	{
		if (!((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		StringBuilder stringBuilder = new StringBuilder("\r\n                function CloseResultDlg()\r\n                {\r\n                    var dlgWnd = _dlgWndTop();\r\n                    if (typeof(dlgWnd) != 'undefined' && \r\n                        dlgWnd != null &&\r\n                        typeof(dlgWnd.g_childDialog) != 'undefined' &&\r\n                        dlgWnd.g_childDialog != null)\r\n                    {\r\n                        SP.UI.ModalDialog.commonModalDialogClose(0, null);\r\n                    }\r\n                }\r\n                SP.SOD.executeFunc('sp.ui.dialog.js', \r\n                    'SP.UI.ModalDialog.showModalDialog',\r\n                    function()\r\n                    {");
		SendOverQuotaEmailToTenantAdmin();
		string value = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.ContextLayoutsFolder + "/success.aspx?SuccessText=StormanEmailSuccess";
		stringBuilder.Append(" var resultOptions = {url:'" + HttpUtility.JavaScriptStringEncode(value) + "', autoSize: true, showClose:true}; SP.UI.ModalDialog.showModalDialog(resultOptions);});");
		SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "SPStorageMetricsRequestQuota", stringBuilder.ToString());
	}

	private bool SendOverQuotaEmailToTenantAdmin()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPWorkItemCollection val = new SPWorkItemCollection(((UnsecuredLayoutsPageBase)this).Site, SPRequestMoreQuotaJobDefinition.RequestMoreQuotaWorkItemType);
			uint num = 0u;
			uint num2 = 0u;
			object obj = null;
			val.GetAllWorkItems = true;
			((UnsecuredLayoutsPageBase)this).Site.GetWorkItems(val, ref num, ref num2, ref obj);
			if (num2 == 0)
			{
				((UnsecuredLayoutsPageBase)this).Site.AddWorkItem(((UnsecuredLayoutsPageBase)this).Site.RootWeb.ID, DateTime.UtcNow, SPRequestMoreQuotaJobDefinition.RequestMoreQuotaWorkItemType, ((UnsecuredLayoutsPageBase)this).Site.RootWeb.ID, ((UnsecuredLayoutsPageBase)this).Site.SiteId, 1, false, Guid.Empty, Guid.Empty, ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID, (byte[])null, ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.Email, Guid.Empty);
			}
		});
		SPUserEngagement.WriteLog("SendOverQuotaEmailToSPOAdmin", (Dictionary<string, object>)null);
		return true;
	}

	private Control FindControlRec(Control parent, string id)
	{
		Control control = null;
		foreach (Control control2 in parent.Controls)
		{
			if (control2.ID == id)
			{
				control = control2;
				break;
			}
			control = FindControlRec(control2, id);
			if (control != null)
			{
				break;
			}
		}
		return control;
	}

	private void ListItems()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		noItemsMessage.Visible = true;
		repeaterItems.Visible = false;
		SPStorageMetricsResult storageMetrics = ((UnsecuredLayoutsPageBase)this).Site.GetStorageMetrics(Root, OrderBy, IsAscending);
		if (storageMetrics == null)
		{
			return;
		}
		if (storageMetrics.Parent != null && storageMetrics.Parent.DisplayNames != null)
		{
			SetRootBreadCrumb(storageMetrics.Parent.DisplayNames);
		}
		if (storageMetrics.Children == null || ((List<SPStorageMetricsItem>)(object)storageMetrics.Children).Count == 0)
		{
			return;
		}
		Root = storageMetrics.Parent.Url;
		noItemsMessage.Visible = false;
		repeaterItems.Visible = true;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("NameHTML", typeof(string)));
		dataTable.Columns.Add(new DataColumn("TotalSize", typeof(string)));
		dataTable.Columns.Add(new DataColumn("LastModified", typeof(string)));
		dataTable.Columns.Add(new DataColumn("VersionLink", typeof(string)));
		dataTable.Columns.Add(new DataColumn("IconHtml", typeof(string)));
		dataTable.Columns.Add(new DataColumn("PercentageParent", typeof(string)));
		dataTable.Columns.Add(new DataColumn("PercentageParentHTML", typeof(string)));
		dataTable.Columns.Add(new DataColumn("PercentageSiteQuota", typeof(string)));
		dataTable.Columns.Add(new DataColumn("PercentageSiteQuotaHTML", typeof(string)));
		ItemCount = ((List<SPStorageMetricsItem>)(object)storageMetrics.Children).Count;
		PageCount = (ItemCount - 1) / 25 + 1;
		if (PageIndex >= PageCount)
		{
			PageIndex = 0;
		}
		int num = PageIndex * 25;
		int num2 = num + 25;
		if (num2 > ItemCount)
		{
			num2 = ItemCount;
		}
		string value = SPResource.GetString(CultureInfo.CurrentUICulture, "StorageMetricsNotAvailable", new object[0]);
		long num3 = 0L;
		SPWeb val = null;
		bool flag = false;
		for (int i = num; i < num2; i++)
		{
			DataRow dataRow = dataTable.NewRow();
			SPStorageMetricsItem val2 = ((List<SPStorageMetricsItem>)(object)storageMetrics.Children)[i];
			if ((int)val2.Type == 0)
			{
				dataRow["NameHTML"] = SPHttpUtility.HtmlEncode(val2.DisplayName);
			}
			else
			{
				dataRow["NameHTML"] = "<a href=\"" + PageName + "?" + SPHttpUtility.UrlKeyValueEncode("root", val2.Url) + "\">" + SPHttpUtility.HtmlEncode(val2.DisplayName) + "</a>";
			}
			_ = val2.LastModified;
			dataRow["LastModified"] = SPUtility.FormatDate(((UnsecuredLayoutsPageBase)this).Web, val2.LastModified, (SPDateFormat)0);
			if ((int)val2.Type == 0 && val2.IsListItem)
			{
				if (val2.WebId != ((UnsecuredLayoutsPageBase)this).Web.ID)
				{
					if (val == null && !flag)
					{
						try
						{
							val = ((UnsecuredLayoutsPageBase)this).Site.OpenWeb(val2.WebId);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(8426574u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Cannot open sub web with Id {0}. Exception={1}", new object[2]
							{
								val2.WebId,
								ex.ToString()
							});
							flag = true;
						}
					}
					if (val != null)
					{
						string text = SPUrlUtility.CombineUrl(((UnsecuredLayoutsPageBase)this).Site.ServerRelativeUrl, val2.Url);
						string text2 = text.Substring(val.ServerRelativeUrl.Length + 1);
						dataRow["VersionLink"] = string.Format(CultureInfo.CurrentUICulture, "<a href=\"{0}?{1}\">{2}</a>", new object[3]
						{
							SPHttpUtility.UrlPathEncode(val.ServerRelativeUrl, false) + "/" + SPUtility.GetLayoutsFolder(val) + "/versions.aspx",
							SPHttpUtility.UrlKeyValueEncode("FileName", text2),
							SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "ButtonTextVersionHistory", new object[0]))
						});
					}
				}
				else
				{
					dataRow["VersionLink"] = string.Format(CultureInfo.CurrentUICulture, "<a href=\"{0}?{1}\">{2}</a>", new object[3]
					{
						"versions.aspx",
						SPHttpUtility.UrlKeyValueEncode("FileName", val2.Url),
						SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "ButtonTextVersionHistory", new object[0]))
					});
				}
			}
			dataRow["IconHtml"] = "<img height=\"16\" width=\"16\" border=\"0\" alt='" + SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, "Type {0}", new object[1] { ((object)val2.Type).ToString() })) + "' src='" + SPHttpUtility.UrlPathEncode(GetIconName(val2.Type), false) + "' />";
			if (!val2.TotalSize.HasValue || val2.TotalSize.Value < 0)
			{
				dataRow["TotalSize"] = value;
				dataRow["PercentageParent"] = 0;
				dataRow["PercentageParentHTML"] = value;
				dataRow["PercentageSiteQuota"] = 0;
				dataRow["PercentageSiteQuotaHTML"] = value;
			}
			else
			{
				dataRow["TotalSize"] = SPHttpUtility.HtmlEncode(SPUtility.FormatSize(val2.TotalSize.Value));
				num3 += val2.TotalSize.Value;
				double num4;
				if (storageMetrics.Parent.TotalSize.HasValue)
				{
					num4 = (double)val2.TotalSize.Value / (double)storageMetrics.Parent.TotalSize.Value;
					dataRow["PercentageParent"] = (int)(num4 * 100.0);
					dataRow["PercentageParentHTML"] = num4.ToString("P", ((UnsecuredLayoutsPageBase)this).Web.UICulture);
				}
				num4 = ((((UnsecuredLayoutsPageBase)this).Site.Quota.StorageMaximumLevel > 0) ? ((double)val2.TotalSize.Value / (double)((UnsecuredLayoutsPageBase)this).Site.Quota.StorageMaximumLevel) : 0.0);
				dataRow["PercentageSiteQuota"] = (int)(num4 * 100.0);
				dataRow["PercentageSiteQuotaHTML"] = num4.ToString("P", ((UnsecuredLayoutsPageBase)this).Web.UICulture);
			}
			dataTable.Rows.Add(dataRow);
		}
		if (!storageMetrics.Parent.TotalSize.HasValue || num3 > storageMetrics.Parent.TotalSize.Value)
		{
			for (int j = 0; j < dataTable.Rows.Count; j++)
			{
				DataRow dataRow2 = dataTable.Rows[j];
				dataRow2["PercentageParent"] = 0;
				dataRow2["PercentageParentHTML"] = value;
			}
			ULS.SendTraceTag(6150030u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "The parent folder TotalSize hasn't been recalculated by timer job. URL:[{0}]; ID:[{1}]; WebID:[{2}]", new object[3]
			{
				Root,
				storageMetrics.Parent.Id,
				storageMetrics.Parent.WebId
			});
		}
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		repeaterItems.DataSource = dataTable;
		repeaterItems.DataBind();
		if (IsO14Mode || ((UnsecuredLayoutsPageBase)this).Site.Quota.StorageMaximumLevel != 0)
		{
			return;
		}
		foreach (RepeaterItem item in repeaterItems.Items)
		{
			if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
			{
				HtmlTableCell htmlTableCell = (HtmlTableCell)item.FindControl("idSiteQuotaHtml");
				htmlTableCell.Visible = false;
				htmlTableCell = (HtmlTableCell)item.FindControl("idSiteQuota");
				htmlTableCell.Visible = false;
			}
		}
	}

	private string GetIconName(SPItemType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		string text = null;
		text = (int)type switch
		{
			0 => "doc_sp16.gif", 
			1 => "folder.gif", 
			2 => "SharePointFoundation16.png", 
			_ => "doc_sp16.gif", 
		};
		return string.Format(CultureInfo.InvariantCulture, "/" + SPUtility.ContextLayoutsFolder + "/images/{0}", new object[1] { text });
	}

	private void SetRootBreadCrumb(IEnumerable<KeyValuePair<string, string>> displayNames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		IEnumerable<KeyValuePair<string, string>> enumerable = displayNames;
		if (SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID))
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>(displayNames);
			list.Reverse();
			enumerable = list;
		}
		foreach (KeyValuePair<string, string> item in enumerable)
		{
			if (!string.IsNullOrEmpty(item.Key))
			{
				AppendBreadCrumb(item.Key, item.Value, stringBuilder);
			}
		}
		RootBreadCrumbLabel.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
	}

	private void AppendBreadCrumb(string href, string name, StringBuilder sb)
	{
		string text = "next.gif";
		if (SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID))
		{
			text = "prev.gif";
		}
		sb.Append("&nbsp;");
		sb.Append(string.Format(CultureInfo.InvariantCulture, "<img style=\"vertical-align:middle\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/{0}\" />", new object[1] { text }));
		sb.Append("&nbsp;");
		sb.Append("<a href=\"");
		sb.Append(PageName);
		sb.Append("?");
		sb.Append(SPHttpUtility.UrlKeyValueEncode("root", href));
		sb.Append("\">");
		sb.Append(SPHttpUtility.HtmlEncode(name));
		sb.Append("</a>");
	}

	private string GenerateOrderByLink(StorageMetricsOrderByColumn orderBy)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		if (OrderBy == orderBy)
		{
			return GeneratePageLink(Root, orderBy, !IsAscending, 0);
		}
		return GeneratePageLink(Root, orderBy, isAsc: false, 0);
	}

	protected string GeneratePageLink(int pageIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return GeneratePageLink(Root, OrderBy, IsAscending, pageIndex);
	}

	private string GeneratePageLink(string root, StorageMetricsOrderByColumn orderBy, bool isAsc, int pageIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(PageName);
		stringBuilder.Append("?");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("root", root));
		AppendKeyValue("OrderBy", ((int)orderBy).ToString(CultureInfo.InvariantCulture), stringBuilder);
		AppendKeyValue("Asc", isAsc ? "1" : "0", stringBuilder);
		AppendKeyValue("Page", pageIndex.ToString(CultureInfo.InvariantCulture), stringBuilder);
		return stringBuilder.ToString();
	}

	private void AppendKeyValue(string key, string value, StringBuilder sb)
	{
		sb.Append("&");
		sb.Append(key);
		sb.Append("=");
		sb.Append(value);
	}

	private StorageMetricsOrderByColumn ValidateAndGetOrderBy()
	{
		int num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "OrderBy") ?? 0;
		if (num < 0 || num >= 2)
		{
			num = 0;
		}
		return (StorageMetricsOrderByColumn)num;
	}
}

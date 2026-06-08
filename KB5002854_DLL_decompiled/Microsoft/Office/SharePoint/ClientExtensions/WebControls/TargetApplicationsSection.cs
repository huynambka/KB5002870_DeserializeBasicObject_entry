using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class TargetApplicationsSection : UserControl
{
	protected SPGridView targetApplicationGridView;

	private SecureStoreServiceApplicationProxy currentProxy;

	private string proxyName;

	private IList<TargetApplication> targetApplications;

	protected static string SelectAllTooltip => SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_SelectAllTooltip"));

	protected string ProxyName
	{
		get
		{
			if (string.IsNullOrEmpty(proxyName) && (SPPersistedObject)null != (SPPersistedObject)(object)CurrentProxy)
			{
				proxyName = SPHttpUtility.HtmlEncode(((SPPersistedObject)CurrentProxy).Name);
			}
			return proxyName;
		}
	}

	public bool IsTenantAdmin
	{
		get
		{
			return (bool)ViewState["IsPartitioned"];
		}
		set
		{
			ViewState["IsPartitioned"] = value;
		}
	}

	public SecureStoreServiceApplicationProxy CurrentProxy
	{
		get
		{
			return currentProxy;
		}
		set
		{
			currentProxy = value;
		}
	}

	protected string ManageTargetApplicationUrl
	{
		get
		{
			if (IsTenantAdmin)
			{
				return "TA_ManageTargetApplication.aspx?targetappid=";
			}
			return string.Format(CultureInfo.CurrentUICulture, "ManageTargetApplicationInstance.aspx?scenarioid=managetargetapp&appid={0}&targetappid=", new object[1] { SPHttpUtility.UrlKeyValueEncode(ServiceAppId) });
		}
	}

	protected string ManageTargetApplicationClaimUrl
	{
		get
		{
			if (IsTenantAdmin)
			{
				return string.Empty;
			}
			return string.Format(CultureInfo.CurrentUICulture, "ManageTargetApplicationClaims.aspx?&appid={0}&targetappid=", new object[1] { SPHttpUtility.UrlKeyValueEncode(ServiceAppId) });
		}
	}

	protected string ManageSSSvcApplicationUrl
	{
		get
		{
			if (IsTenantAdmin)
			{
				return "TA_ManageSSSvcApplication.aspx";
			}
			return "ManageSSSvcApplication.aspx?AppId=" + SPHttpUtility.UrlKeyValueEncode(ServiceAppId);
		}
	}

	protected static string PopupCredentialPageInMenu => "PopUpCredentialPage('%IDEncoded%', '%SAId%', false)";

	public IList<TargetApplication> TargetApplications
	{
		get
		{
			return targetApplications;
		}
		set
		{
			targetApplications = value;
		}
	}

	public string ServiceAppId
	{
		get
		{
			return ViewState["ServiceAppId"] as string;
		}
		set
		{
			ViewState["ServiceAppId"] = value;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (TargetApplications != null)
		{
			InitializeGridView();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SetupUtility.RedirectToErrorPageIfTimebombHasExpired();
		RegisterPopupPageScript();
	}

	protected void Sort(object sender, GridViewSortEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		string sortField = GetSortField(((Control)(object)targetApplicationGridView).ID);
		if (args.SortExpression != null && args.SortExpression.Equals(sortField))
		{
			string sortDirection = GetSortDirection(((Control)(object)targetApplicationGridView).ID);
			SetSortDirection(direction: (!"asc".Equals(sortDirection)) ? "asc" : "desc", id: ((Control)(object)targetApplicationGridView).ID);
		}
		else
		{
			SetSortField(((Control)(object)targetApplicationGridView).ID, args.SortExpression);
			SetSortDirection(((Control)(object)targetApplicationGridView).ID, "asc");
		}
		InitializeGridView();
	}

	protected string GetSortField(string id)
	{
		string text = ViewState["SortField" + id] as string;
		if (text == null)
		{
			text = "ID";
			SetSortField(id, text);
		}
		return text;
	}

	protected string GetSortDirection(string id)
	{
		string text = ViewState["SortDirection" + id] as string;
		if (text == null)
		{
			text = "asc";
			SetSortDirection(id, text);
		}
		return text;
	}

	protected void SetSortField(string id, string field)
	{
		ViewState.Add("SortField" + id, field);
	}

	protected void SetSortDirection(string id, string direction)
	{
		ViewState.Add("SortDirection" + id, direction);
	}

	protected void AddSortArrow(GridView gridView)
	{
		if (gridView == null)
		{
			throw new ArgumentNullException("gridView");
		}
		string sortField = GetSortField(gridView.ID);
		string sortDirection = GetSortDirection(gridView.ID);
		int num = 0;
		foreach (DataControlField column in gridView.Columns)
		{
			if (!column.SortExpression.Equals(sortField))
			{
				num++;
				continue;
			}
			break;
		}
		if (num < gridView.Columns.Count && gridView.HeaderRow != null)
		{
			Image image = new Image();
			image.Style.Add("margin-left", "2px");
			string format = Resources.ResourceManager.GetString("SSSAdmin_SortUpToolTip");
			if ("asc".Equals(sortDirection))
			{
				image.ImageUrl = "/_layouts/images/sortup.gif";
			}
			else
			{
				image.ImageUrl = "/_layouts/images/sortdown.gif";
				format = Resources.ResourceManager.GetString("SSSAdmin_SortDownToolTip", CultureInfo.CurrentUICulture);
			}
			image.AlternateText = string.Format(CultureInfo.CurrentUICulture, format, new object[1] { gridView.Columns[num].HeaderText });
			gridView.HeaderRow.Cells[num].Controls.Add(image);
		}
	}

	private void InitializeGridView()
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		Type typeFromHandle = typeof(string);
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", typeFromHandle);
		dataTable.Columns.Add("Type", typeFromHandle);
		dataTable.Columns.Add("ID", typeFromHandle);
		dataTable.Columns.Add("Index", typeFromHandle);
		dataTable.Columns.Add("IDEncoded", typeFromHandle);
		dataTable.Columns.Add("SAId", typeFromHandle);
		dataTable.Columns.Add("Url", typeFromHandle);
		dataTable.Columns.Add("PermissionUrl", typeFromHandle);
		string[] array = new string[TargetApplications.Count];
		int num = 0;
		foreach (TargetApplication targetApplication in TargetApplications)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Name"] = targetApplication.FriendlyName;
			dataRow["Type"] = SSSAdminHelper.ConvertApplicationTypeToLocString(targetApplication.Type);
			dataRow["ID"] = targetApplication.ApplicationId;
			dataRow["Index"] = num.ToString(CultureInfo.InvariantCulture);
			dataRow["IDEncoded"] = SPHttpUtility.UrlKeyValueEncode(targetApplication.ApplicationId);
			dataRow["SAId"] = ServiceAppId;
			if (IsTenantAdmin)
			{
				dataRow["Url"] = string.Format(CultureInfo.CurrentUICulture, "TA_ManageTargetApplication.aspx?TargetAppId={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(targetApplication.ApplicationId) });
				dataRow["PermissionUrl"] = string.Empty;
			}
			else
			{
				dataRow["Url"] = string.Format(CultureInfo.InvariantCulture, "ManageTargetApplicationInstance.aspx?scenarioid=managetargetapp&Mode=1&AppId={0}&TargetAppId={1}", new object[2]
				{
					SPHttpUtility.UrlKeyValueEncode(ServiceAppId),
					SPHttpUtility.UrlKeyValueEncode(targetApplication.ApplicationId)
				});
				dataRow["PermissionUrl"] = string.Format(CultureInfo.InvariantCulture, "ManageTargetApplicationClaims.aspx?AppId={0}&TargetAppId={1}", new object[2]
				{
					SPHttpUtility.UrlKeyValueEncode(ServiceAppId),
					SPHttpUtility.UrlKeyValueEncode(targetApplication.ApplicationId)
				});
			}
			dataTable.Rows.Add(dataRow);
			array[num++] = targetApplication.ApplicationId;
		}
		ViewState["TargetApplicationIds"] = array;
		DataView dataView = new DataView(dataTable);
		string sortField = GetSortField(((Control)(object)targetApplicationGridView).ID);
		string sortDirection = GetSortDirection(((Control)(object)targetApplicationGridView).ID);
		dataView.Sort = sortField + " " + sortDirection;
		dataView.ApplyDefaultSort = true;
		((BaseDataBoundControl)(object)targetApplicationGridView).DataSource = dataView;
		((Control)(object)targetApplicationGridView).DataBind();
		targetApplicationGridView.DataBoundHasBeenRaised = true;
		AddSortArrow((GridView)(object)targetApplicationGridView);
		SetSortLinkTitles((GridView)(object)targetApplicationGridView);
	}

	private static void SetSortLinkTitles(GridView gridView)
	{
		if (gridView == null)
		{
			throw new ArgumentNullException("gridView");
		}
		int num = 0;
		foreach (DataControlField column in gridView.Columns)
		{
			if (gridView.HeaderRow != null && gridView.HeaderRow.Cells[num] != null && gridView.HeaderRow.Cells[num].Controls != null)
			{
				foreach (Control control in gridView.HeaderRow.Cells[num].Controls)
				{
					if (control is WebControl webControl)
					{
						string toolTip = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_SortFieldTooltip"), new object[1] { column.HeaderText });
						webControl.ToolTip = toolTip;
					}
				}
			}
			num++;
		}
	}

	private void RegisterPopupPageScript()
	{
		StringBuilder stringBuilder = new StringBuilder(200);
		stringBuilder.Append("\r\n                <script language=\"javascript\">\r\n                //<![CDATA[\r\n                var isFromRibbon;\r\n                function PopUpCredentialPage(targetAppId, serviceAppId, fromRibbon)\r\n                {\r\n                    isFromRibbon = fromRibbon;\r\n                    SP.UI.ModalDialog.commonModalDialogOpen(\"");
		if (IsTenantAdmin)
		{
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode("TA_ManageSSSvcApplicationCredentials.aspx"));
			stringBuilder.Append("?targetappid=\" + targetAppId, SP.UI.$create_DialogOptions(), dialogCallback, null);\r\n                    }");
		}
		else
		{
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode("ManageSSSvcApplicationCredentials.aspx"));
			stringBuilder.Append("?targetappid=\" + targetAppId + \"&appid=\" + serviceAppId, SP.UI.$create_DialogOptions(), dialogCallback, null);\r\n                    }");
		}
		stringBuilder.Append("\r\n                //]]>\r\n                </script>\r\n            ");
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "__popupCredentialPage", stringBuilder.ToString());
	}

	public bool DeleteTargetApplications(string appIds, out string errorMessage)
	{
		//IL_00be: Expected O, but got Unknown
		if (string.IsNullOrEmpty(appIds))
		{
			throw new ArgumentNullException("appIds");
		}
		errorMessage = string.Empty;
		bool result = false;
		try
		{
			string[] array = appIds.Split(',');
			string[] array2 = null;
			if (ViewState["TargetApplicationIds"] == null)
			{
				errorMessage = Resources.ResourceManager.GetString("SSSAdmin_UnableToDeleteTargetApplication");
			}
			else
			{
				array2 = ViewState["TargetApplicationIds"] as string[];
				string[] array3 = array;
				foreach (string s in array3)
				{
					CurrentProxy.DeleteApplication(array2[int.Parse(s, CultureInfo.InvariantCulture)]);
				}
				TargetApplications = CurrentProxy.GetApplications();
				result = true;
			}
		}
		catch (SecureStoreException ex)
		{
			SecureStoreException ex2 = ex;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Monitorable, string.Format(CultureInfo.InvariantCulture, "Unable to delete target application(s) with indexes as {0} with errors:.{1}", new object[2]
			{
				appIds,
				((Exception)(object)ex2).Message
			}));
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_UnableToDeleteTargetApplication", CultureInfo.CurrentUICulture);
		}
		catch (FormatException ex3)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to delete target application(s) because the indexes {0} have non-integer string. The error message is: {1}", new object[2] { appIds, ex3.Message }));
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_UnableToDeleteTargetApplication", CultureInfo.CurrentUICulture);
		}
		finally
		{
			InitializeGridView();
		}
		return result;
	}
}

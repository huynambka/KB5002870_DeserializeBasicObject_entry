using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectApplicationPage : GlobalAdminPageBase
{
	private const string ApplicationUriColumn = "ApplicationUri";

	private static string DisplayNameColumn = "DisplayName";

	private static string ProxyTypeColumn = "ProxyType";

	private static string CommentsColumn = "Comments";

	private static string TermsOfServiceColumn = "TermsOfService";

	private static string ProxyColumn = "Proxy";

	protected SPGridView SharedServiceApplicationInfos;

	protected CheckBox CheckDefaultWebApplicationAssociations;

	protected Button CancelButton;

	private List<SPSharedServiceApplicationInfo> m_ApplicationInfoList;

	private int m_SelectedIndex = -1;

	internal List<SPSharedServiceApplicationInfo> ApplicationInfoList
	{
		get
		{
			if (m_ApplicationInfoList == null)
			{
				m_ApplicationInfoList = Session["SharedApplicationInfo"] as List<SPSharedServiceApplicationInfo>;
			}
			return m_ApplicationInfoList;
		}
	}

	internal int SelectedIndex => m_SelectedIndex;

	protected override void OnInit(EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((DialogMaster)Page.Master).OkButton.Click += BtnOK_Click;
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			Guid typeId = Guid.Empty;
			try
			{
				typeId = SPRequestParameterUtility.GetValue<Guid>(base.Request, "typeId");
			}
			catch (FormatException)
			{
			}
			Guid proxyId = Guid.Empty;
			try
			{
				proxyId = SPRequestParameterUtility.GetValue<Guid>(base.Request, "proxyId");
			}
			catch (FormatException)
			{
			}
			DataTable dataTable = MakeSharedServiceApplicationInfoTable(ApplicationInfoList, proxyId, typeId);
			((BaseDataBoundControl)(object)SharedServiceApplicationInfos).DataSource = dataTable;
			((Control)(object)SharedServiceApplicationInfos).DataBind();
			if (dataTable.Rows.Count == 0)
			{
				CheckDefaultWebApplicationAssociations.Visible = false;
				((DialogMaster)Page.Master).OkButton.Enabled = false;
			}
		}
		else
		{
			for (int i = 0; i < ((GridView)(object)SharedServiceApplicationInfos).Rows.Count; i++)
			{
				GridViewRow gridViewRow = ((GridView)(object)SharedServiceApplicationInfos).Rows[i];
				if (gridViewRow.RowType == DataControlRowType.DataRow)
				{
					RadioButton radioButton = gridViewRow.FindControl("radSelect") as RadioButton;
					if (radioButton.Checked)
					{
						m_SelectedIndex = i;
						break;
					}
				}
			}
		}
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "ClientCancelButtonSuppressor", "document.getElementById('CancelButton').style.display = 'none';var cancelButton = document.getElementById('CancelButton');var cancelButtonTd = cancelButton.parentElement;cancelButtonTd.style.display = 'none';");
	}

	protected void SharedServiceApplicationInfos_RowDataBound(object sender, GridViewRowEventArgs args)
	{
		if (args != null && args.Row.RowType == DataControlRowType.DataRow && args.Row.DataItem is DataRowView)
		{
			RadioButton radioButton = args.Row.FindControl("radSelect") as RadioButton;
			args.Row.Attributes.Add("onclick", "javascript:OnItemSelected(this, '" + radioButton.ClientID + "');");
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (ApplicationInfoList == null)
		{
			dictionary.Add("text", "ConnectApplication_SessionExpired");
			SPUtility.Redirect("/_admin/ServiceApplicationConnectPopup.aspx", (SPRedirectFlags)1, Context, SPDiscoveryUtility.GetQueryString(dictionary));
		}
		try
		{
			bool flag = CheckDefaultWebApplicationAssociations.Checked;
			if (0 <= SelectedIndex)
			{
				string text = ((GridView)(object)SharedServiceApplicationInfos).DataKeys[SelectedIndex].Values[ProxyColumn] as string;
				string[] array = text.Split(';');
				if (array.Length != 2)
				{
					ULS.SendTraceTag(942957428u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "SelectApplication.aspx: The value of the data key column for the selected row is invalid: {0}", new object[1] { text });
					throw new SPException(SPResource.GetString("UnknownError", new object[0]));
				}
				Uri applicationUri = ((GridView)(object)SharedServiceApplicationInfos).DataKeys[SelectedIndex].Values["ApplicationUri"] as Uri;
				if (null == applicationUri)
				{
					ULS.SendTraceTag(964327798u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "SelectApplication.aspx: ApplicationUri not found for row {0}", new object[1] { SelectedIndex });
					throw new SPException(SPResource.GetString("UnknownError", new object[0]));
				}
				SPSharedServiceApplicationInfo val = ApplicationInfoList.Find((SPSharedServiceApplicationInfo info) => info.Uri == applicationUri);
				if (val == null)
				{
					ULS.SendTraceTag(964327799u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "ServiceApplicationConnectionDetails.aspx: ApplicationInfo not found for '{0}'", new object[1] { applicationUri });
					throw new SPException(SPResource.GetString("UnknownError", new object[0]));
				}
				dictionary.Add("proxyId", array[0]);
				dictionary.Add("typeId", array[1]);
				dictionary.Add("applicationInfoUri", HttpUtility.UrlEncode(applicationUri.ToString()));
				dictionary.Add("applicationName", val.DisplayName);
				dictionary.Add("defaultConnections", flag.ToString());
				SPUtility.Redirect("/_admin/ServiceApplicationConnectionDetails.aspx", (SPRedirectFlags)1, Context, SPDiscoveryUtility.GetQueryString(dictionary));
			}
		}
		finally
		{
			Session["SharedApplicationInfo"] = null;
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		Session["SharedApplicationInfo"] = null;
		base.Response.Clear();
		base.Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
		base.Response.End();
	}

	private static DataTable MakeSharedServiceApplicationInfoTable(List<SPSharedServiceApplicationInfo> list, Guid proxyId, Guid typeId)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		AddColumnsToTable(dataTable);
		if (list != null)
		{
			foreach (SPSharedServiceApplicationInfo item in list)
			{
				Dictionary<IServiceProxyAdministration, List<Type>> supportingProxyTypes = SPDiscoveryUtility.GetSupportingProxyTypes(item, proxyId, typeId);
				foreach (IServiceProxyAdministration key in supportingProxyTypes.Keys)
				{
					foreach (Type item2 in supportingProxyTypes[key])
					{
						AddRowToTable(dataTable, item, item2, ((SPPersistedObject)(SPServiceProxy)key).Id);
					}
				}
			}
		}
		return dataTable;
	}

	private static void AddColumnsToTable(DataTable appsTable)
	{
		appsTable.Columns.Add(new DataColumn(DisplayNameColumn, typeof(string)));
		appsTable.Columns.Add(new DataColumn(ProxyTypeColumn, typeof(string)));
		appsTable.Columns.Add(new DataColumn(CommentsColumn, typeof(string)));
		appsTable.Columns.Add(new DataColumn(TermsOfServiceColumn, typeof(string)));
		appsTable.Columns.Add(new DataColumn(ProxyColumn, typeof(string)));
		appsTable.Columns.Add(new DataColumn("ApplicationUri", typeof(Uri)));
	}

	private static void AddRowToTable(DataTable table, SPSharedServiceApplicationInfo appInfo, Type proxyType, Guid proxyId)
	{
		DataRow dataRow = table.NewRow();
		dataRow[DisplayNameColumn] = appInfo.DisplayName;
		dataRow[ProxyTypeColumn] = proxyType.Name;
		dataRow[CommentsColumn] = appInfo.Comments;
		dataRow[TermsOfServiceColumn] = appInfo.TermsOfServiceUri;
		dataRow[ProxyColumn] = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[2]
		{
			proxyId.ToString(),
			proxyType.GUID.ToString()
		});
		dataRow["ApplicationUri"] = appInfo.Uri;
		table.Rows.Add(dataRow);
	}
}

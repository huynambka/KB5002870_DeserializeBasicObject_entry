using System;
using System.Data;
using System.Globalization;
using System.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Visio.Server.AdminUI;

public class VisioDataProviders : BasePage, IPostBackEventHandler
{
	protected SPGridView dataProviderGrid;

	protected MenuItemTemplate editMenuItemTemplate;

	protected MenuItemTemplate deleteMenuItemTemplate;

	private Guid serviceApplicationId;

	public void RaisePostBackEvent(string eventArgument)
	{
		if (!string.IsNullOrEmpty(eventArgument))
		{
			ValidateCanary();
			string text = SPHttpUtility.UrlKeyValueDecode(eventArgument);
			string[] array = text.Split(',');
			if (array.Length == 2)
			{
				DeleteDataProvider(new Guid(array[0]), new Guid(array[1]));
			}
		}
	}

	internal void ValidateCanary()
	{
		if (!SPUtility.ValidateFormDigest() || !((Page)(object)this).IsPostBack)
		{
			throw new SecurityException();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		((Page)(object)this).ViewStateUserKey = ((Page)(object)this).Session.SessionID;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (((Page)(object)this).Request.QueryString.Count == 0 || ((Page)(object)this).Request.QueryString["appid"] == null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)0, HttpContext.Current);
		}
		serviceApplicationId = new Guid(((Page)(object)this).Request.QueryString["appid"].ToString());
		InitializeGrid();
	}

	protected void OnClickNewTrustedDataProvider(object sender, EventArgs e)
	{
		SPUtility.Redirect(string.Format(CultureInfo.InvariantCulture, "visioadddataprovider.aspx?appid={0}", new object[1] { serviceApplicationId }), (SPRedirectFlags)0, HttpContext.Current);
	}

	private static void Redirect(Guid appid)
	{
		SPUtility.Redirect(string.Format(CultureInfo.InvariantCulture, "visiodataproviders.aspx?appid={0}", new object[1] { appid }), (SPRedirectFlags)0, HttpContext.Current);
	}

	private static TrustedDataProvider GetDataProvider(Guid appid, Guid dpid)
	{
		TrustedDataProvider trustedDataProvider = ConfigurationManagerContainer.Instance.ConfigurationManager[appid].TrustedDataProviders[dpid];
		if (trustedDataProvider == null)
		{
			Redirect(appid);
		}
		return trustedDataProvider;
	}

	private static void DeleteDataProvider(Guid appid, Guid dpid)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		CodeToRunElevated val = null;
		TrustedDataProvider dataProvider = GetDataProvider(appid, dpid);
		if (dataProvider == null)
		{
			return;
		}
		bool allowUnsafeUpdates = VisioProxyContext.CurrentWeb.AllowUnsafeUpdates;
		try
		{
			VisioProxyContext.CurrentWeb.AllowUnsafeUpdates = true;
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					ConfigurationManagerContainer.Instance.ConfigurationManager[appid].TrustedDataProviders.Remove(dpid);
					ConfigurationManagerContainer.Instance.ConfigurationManager[appid].SaveConfiguration();
					ConfigurationManagerContainer.Instance.ReInitialize();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			VisioProxyContext.CurrentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		Redirect(appid);
	}

	private void InitializeGrid()
	{
		deleteMenuItemTemplate.ClientOnClickPostBackConfirmation = StringResourceManager.GetString("ConfirmDataProviderDelete");
		deleteMenuItemTemplate.ClientOnClickUsingPostBackEventFromControl((Control)(object)this, "%APPID%,%DPID%");
		DataTable dataTable = new DataTable();
		try
		{
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add(new DataColumn("DataProviderId"));
			dataTable.Columns.Add(new DataColumn("DataProviderType"));
			dataTable.Columns.Add(new DataColumn("DataProviderTypeDescription"));
			dataTable.Columns.Add(new DataColumn("editUrl"));
			dataTable.Columns.Add(new DataColumn("appid"));
			dataTable.Columns.Add(new DataColumn("dpid"));
			foreach (TrustedDataProvider value in ConfigurationManagerContainer.Instance.ConfigurationManager[serviceApplicationId].TrustedDataProviders.Values)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["DataProviderId"] = value.DataProviderId;
				dataRow["DataProviderType"] = value.DataProviderType;
				dataRow["DataProviderTypeDescription"] = value.DataProviderTypeDescription;
				dataRow["editUrl"] = string.Format(CultureInfo.InvariantCulture, "visioeditdataprovider.aspx?appid={0}&dpid={1}", new object[2]
				{
					SPHttpUtility.UrlKeyValueEncode(serviceApplicationId),
					SPHttpUtility.UrlKeyValueEncode(value.Id)
				});
				dataRow["appid"] = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(serviceApplicationId) });
				dataRow["dpid"] = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(value.Id) });
				dataTable.Rows.Add(dataRow);
			}
			((BaseDataBoundControl)(object)dataProviderGrid).DataSource = dataTable;
			dataTable = null;
			((Control)(object)dataProviderGrid).DataBind();
		}
		finally
		{
			dataTable?.Dispose();
		}
	}
}

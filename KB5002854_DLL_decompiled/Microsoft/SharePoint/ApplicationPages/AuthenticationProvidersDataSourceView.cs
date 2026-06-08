using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AuthenticationProvidersDataSourceView : DataTableDataSourceView
{
	private SPWebApplication m_webApp;

	protected override string[] ColumnNames => new string[3] { "Zone", "ProviderName", "ZoneOrdinal" };

	protected override string DefaultSortExpression => "ZoneOrdinal ASC";

	public AuthenticationProvidersDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_webApp = AdministrationDataSourceView.GetFarmObject<SPWebApplication>(parameterValues, "WebApplicationId");
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)m_webApp == (SPPersistedObject)null)
		{
			return;
		}
		foreach (SPUrlZone key in m_webApp.IisSettings.Keys)
		{
			SPIisSettings val = m_webApp.IisSettings[key];
			string name = Enum.GetName(typeof(SPUrlZone), key);
			string zoneName = SPAlternateUrl.GetZoneName(key);
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow[((DataTableDataSourceView)this).ColumnNames[0]] = string.Format(CultureInfo.InvariantCulture, "<a id=zone{1} href=\"Authentication.aspx?WebAppId={0}&Zone={1}\" rel=sp_DialogLinkInternal><span id=zoneName_{1}>{2}</span></a>", new object[3]
			{
				SPHttpUtility.UrlKeyValueEncode(((SPPersistedObject)m_webApp).Id.ToString()),
				SPHttpUtility.UrlKeyValueEncode(name),
				SPHttpUtility.HtmlEncode(zoneName)
			});
			string text = ((!m_webApp.UseClaimsAuthentication) ? ((AuthenticationMode.Windows != val.AuthenticationMode) ? val.MembershipProviderName : "Windows") : SPResource.GetString("ClaimAuthentication_ProviderName", new object[0]));
			dataRow[((DataTableDataSourceView)this).ColumnNames[1]] = SPHttpUtility.HtmlEncode(text);
			dataRow[((DataTableDataSourceView)this).ColumnNames[2]] = ((Enum)key).ToString("d");
		}
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ManageTrustDataSourceView : DataTableDataSourceView
{
	private const string EditUrlColumnName = "EditUrl";

	private const string AccessProviderEditPageUrl = "manageservicefarmtrust.aspx?name={0}&type={1}";

	private const string DescriptionColumnName = "Description";

	private const string TrustType = "TrustType";

	private const string TrustedAccessProviderType = "TrustedAccessProvider";

	protected override string[] ColumnNames => new string[6] { "Id", "Name", "Description", "Type", "TrustType", "EditUrl" };

	protected override string DefaultSortExpression => "Name ASC";

	public ManageTrustDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPSecurityTokenServiceManager sTSManager = ManageTrust.GetSTSManager();
		List<string> list = new List<string>();
		foreach (SPTrustedAccessProvider item in (SPPersistedObjectCollection<SPTrustedAccessProvider>)(object)sTSManager.TrustedAccessProviders)
		{
			list.Add(((SPPersistedObject)item).Name);
			AddProviderIntoTable(table, ((SPPersistedObject)item).Id, ((SPPersistedObject)item).Name, ((SPTrustedProviderBase)item).Description, ManageTrust.TrustListItemType.ServiceFarmTrust);
		}
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		foreach (SPTrustedRootAuthority item2 in (SPPersistedObjectCollection<SPTrustedRootAuthority>)(object)localOrThrow.RootAuthorities)
		{
			if (!list.Contains(((SPPersistedObject)item2).Name))
			{
				AddProviderIntoTable(table, ((SPPersistedObject)item2).Id, ((SPPersistedObject)item2).Name, string.Empty, ManageTrust.TrustListItemType.RootAuthority);
			}
		}
	}

	private static void AddProviderIntoTable(DataTable table, Guid Id, string name, string description, ManageTrust.TrustListItemType itemType)
	{
		DataRow dataRow = table.NewRow();
		dataRow["Id"] = Id.ToString("D", CultureInfo.InvariantCulture);
		dataRow["Name"] = SPHttpUtility.HtmlEncode(name);
		dataRow["Description"] = description;
		if (ManageTrust.TrustListItemType.ServiceFarmTrust == itemType)
		{
			dataRow["Type"] = SPResource.GetString("ManageTrust_TrustedAccessProviderType", new object[0]);
			dataRow["EditUrl"] = string.Format(CultureInfo.InvariantCulture, "manageservicefarmtrust.aspx?name={0}&type={1}", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(name),
				"Provider"
			});
		}
		else
		{
			dataRow["Type"] = SPResource.GetString("ManageTrust_TrustedRootAuthorityType", new object[0]);
			dataRow["EditUrl"] = string.Format(CultureInfo.InvariantCulture, "manageservicefarmtrust.aspx?name={0}&type={1}", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(name),
				"Consumer"
			});
		}
		dataRow["TrustType"] = "TrustedAccessProvider";
		table.Rows.Add(dataRow);
	}
}

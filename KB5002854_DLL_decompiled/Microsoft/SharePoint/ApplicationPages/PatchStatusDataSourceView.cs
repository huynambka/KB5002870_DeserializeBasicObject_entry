using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PatchStatusDataSourceView : DataTableDataSourceView
{
	internal const string OrdinalColumnName = "Ordinal";

	internal const string SkuColumnName = "SkuName";

	internal const string ProductColumnName = "Product";

	internal const string VersionColumnName = "Version";

	private static readonly string[] s_columnNames = new string[6] { "Ordinal", "Server", "SkuName", "Product", "Version", "Status" };

	private SPProductVersions m_prodVers;

	protected string m_view;

	private bool m_needsInstall;

	private int m_patchLinkNum;

	protected override string[] ColumnNames => s_columnNames;

	internal bool NeedsInstall => m_needsInstall;

	public PatchStatusDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_view = (string)parameterValues["View"];
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPFarm local = SPFarm.Local;
		m_prodVers = SPProductVersions.GetProductVersions(local);
		m_needsInstall = false;
		Dictionary<string, SPServer> dictionary = default(Dictionary<string, SPServer>);
		List<string> list = default(List<string>);
		SPProductVersions.SortServersByName(local, ref dictionary, ref list);
		int ordinal = 1;
		foreach (string item in list)
		{
			if (string.IsNullOrEmpty(m_view) || SPUtility.StsCompareStrings(m_view, item))
			{
				SPServerProductInfo serverProductInfo = m_prodVers.GetServerProductInfo(((SPPersistedObject)dictionary[item]).Id);
				if (serverProductInfo == null || serverProductInfo.Products.Count == 0)
				{
					AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(item), null, "<b><font color=\"red\">" + SPHttpUtility.HtmlEncode(AdminUtil.GetResource("FarmServers_NotConfigured")) + "</font></b>", null, null);
					continue;
				}
				FillMissingProductData(table, serverProductInfo, ref ordinal, item);
				FillProductData(table, serverProductInfo, ref ordinal, item);
			}
		}
	}

	private void FillMissingProductData(DataTable table, SPServerProductInfo prodInfo, ref int ordinal, string serverName)
	{
		foreach (string requiredButMissingProduct in prodInfo.RequiredButMissingProducts)
		{
			m_needsInstall = true;
			AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(serverName), requiredButMissingProduct, "<b>" + SPHttpUtility.HtmlEncode(requiredButMissingProduct) + "</b>", null, "<b><font color=\"red\">" + SPHttpUtility.HtmlEncode(AdminUtil.GetResource("patchstatus_missing_required")) + "</font></b>");
		}
		foreach (string optionalMissingProduct in prodInfo.OptionalMissingProducts)
		{
			AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(serverName), optionalMissingProduct, "<b>" + SPHttpUtility.HtmlEncode(optionalMissingProduct) + "</b>", null, "<b>" + SPHttpUtility.HtmlEncode(AdminUtil.GetResource("patchstatus_missing_optional")) + "</b>");
		}
	}

	private void FillProductData(DataTable table, SPServerProductInfo prodInfo, ref int ordinal, string serverName)
	{
		List<string> products = prodInfo.Products;
		products.Sort();
		foreach (string item in products)
		{
			DataRow dataRow = AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(serverName), item, "<b>" + SPHttpUtility.HtmlEncode(item) + "</b>", null, "<b>" + SPHttpUtility.HtmlEncode(AdminUtil.GetResource("patchstatus_installed")) + "</b>");
			SPProduct singleProductInfo = prodInfo.GetSingleProductInfo(item);
			List<string> patchableUnitDisplayNames = singleProductInfo.PatchableUnitDisplayNames;
			patchableUnitDisplayNames.Sort();
			foreach (string item2 in patchableUnitDisplayNames)
			{
				List<SPPatchableUnitInfo> patchableUnitInfoByDisplayName = singleProductInfo.GetPatchableUnitInfoByDisplayName(item2);
				foreach (SPPatchableUnitInfo item3 in patchableUnitInfoByDisplayName)
				{
					if (item3.InstalledOnServer(prodInfo.ServerId))
					{
						Version version = item3.BaseVersionOnServer(prodInfo.ServerId);
						string text = SPHttpUtility.HtmlEncode(version.ToString());
						if (string.IsNullOrEmpty(item2) && 1 == patchableUnitDisplayNames.Count && 1 == patchableUnitInfoByDisplayName.Count)
						{
							dataRow["Version"] = "<b>" + text + "</b>";
						}
						else
						{
							AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(serverName), item, IndentString(SPHttpUtility.HtmlEncode(item2), 1), text, SPHttpUtility.HtmlEncode(AdminUtil.GetResource("patchstatus_installed")));
						}
						FillMissingPatchData(table, item3, ref ordinal, serverName, item);
						FillPatchData(table, item3, ref ordinal, prodInfo, item);
					}
				}
			}
			FillMissingPatchableUnitData(table, singleProductInfo, ref ordinal, serverName, item);
		}
	}

	private void FillMissingPatchableUnitData(DataTable table, SPProduct singleProd, ref int ordinal, string serverName, string skuName)
	{
		foreach (SPPatchableUnitInfo requiredButMissingPatchableUnit in singleProd.GetRequiredButMissingPatchableUnits(serverName))
		{
			m_needsInstall = true;
			AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(serverName), skuName, IndentString(SPHttpUtility.HtmlEncode(requiredButMissingPatchableUnit.DisplayName), 1), null, "<font color=\"red\">" + SPHttpUtility.HtmlEncode(AdminUtil.GetResource("patchstatus_missing_required")) + "</font>");
		}
		foreach (SPPatchableUnitInfo optionalMissingPatchableUnit in singleProd.GetOptionalMissingPatchableUnits(serverName))
		{
			AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(serverName), skuName, IndentString(SPHttpUtility.HtmlEncode(optionalMissingPatchableUnit.DisplayName), 1), null, SPHttpUtility.HtmlEncode(AdminUtil.GetResource("patchstatus_missing_optional")));
		}
	}

	private void FillMissingPatchData(DataTable table, SPPatchableUnitInfo unit, ref int ordinal, string serverName, string skuName)
	{
		List<SPPatchInfo> missingPatches = unit.GetMissingPatches(serverName);
		if (missingPatches == null || missingPatches.Count == 0)
		{
			return;
		}
		m_needsInstall = true;
		foreach (SPPatchInfo item in missingPatches)
		{
			string text = SPHttpUtility.HtmlEncode(item.PatchName);
			if (null != item.Link)
			{
				text = ConstructLink(item.Link, text);
			}
			AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(serverName), skuName, IndentString(text, 2), item.Version.ToString(), "<font color=\"red\">" + SPHttpUtility.HtmlEncode(AdminUtil.GetResource("patchstatus_missing_required")) + "</font>");
		}
	}

	private void FillPatchData(DataTable table, SPPatchableUnitInfo unit, ref int ordinal, SPServerProductInfo prodInfo, string skuName)
	{
		List<SPPatchInfo> patchesByVersion = unit.PatchesByVersion;
		Version version = unit.BaseVersionOnServer(prodInfo.ServerId);
		for (int num = patchesByVersion.Count - 1; num >= 0; num--)
		{
			SPPatchInfo val = patchesByVersion[num];
			if (val.InstalledOnServer(prodInfo.ServerId))
			{
				int flags = val.GetFlags(prodInfo.ServerId);
				if ((flags & 8) != 0)
				{
					bool flag = 0 != (flags & 0x10);
					if (!flag || !(val.Version < version))
					{
						string text = SPHttpUtility.HtmlEncode(val.PatchName);
						if (null != val.Link)
						{
							text = ConstructLink(val.Link, text);
						}
						string resourceId = (flag ? "patchstatus_superseded" : "patchstatus_installed");
						AddRow(table, ordinal++, SPHttpUtility.HtmlEncode(prodInfo.ServerName), skuName, IndentString(text, 2), val.Version.ToString(), SPHttpUtility.HtmlEncode(AdminUtil.GetResource(resourceId)));
					}
				}
			}
		}
	}

	private string ConstructLink(Uri link, string displayText)
	{
		m_patchLinkNum++;
		string text = "patchst" + m_patchLinkNum.ToString(NumberFormatInfo.InvariantInfo);
		return "<a href=\"" + link.ToString() + "\" target=\"" + text + "\">" + displayText + "</a>";
	}

	private static DataRow AddRow(DataTable table, int ordinal, string server, string skuName, string product, string version, string status)
	{
		DataRow dataRow = table.NewRow();
		table.Rows.Add(dataRow);
		dataRow["Ordinal"] = ordinal;
		dataRow["Server"] = server;
		dataRow["SkuName"] = skuName;
		dataRow["Product"] = product;
		dataRow["Version"] = version;
		dataRow["Status"] = status;
		return dataRow;
	}

	private static string IndentString(string s, int indent)
	{
		string text = "<table cellspacing=\"0\" cellpadding=\"0\">";
		string text2 = "<td width=\"" + (indent * 20).ToString(NumberFormatInfo.InvariantInfo) + "\" />";
		string text3 = "<td valign=\"top\">" + s + "</td>";
		string text4 = "</table>";
		return text + Utility.BidiConcat(text2, text3) + text4;
	}
}

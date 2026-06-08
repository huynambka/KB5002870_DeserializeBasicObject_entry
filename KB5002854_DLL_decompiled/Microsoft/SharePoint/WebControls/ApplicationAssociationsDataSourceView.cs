using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ApplicationAssociationsDataSourceView : DataTableDataSourceView
{
	private const string ApplicationColumnName = "Application";

	private const string ApplicationIdColumnName = "ApplicationId";

	private const string ProxyGroupColumnName = "ProxyGroup";

	private const string ProxyGroupIdColumnName = "ProxyGroupId";

	private const string ProxiesColumnName = "Proxies";

	private ApplicationAssociationViewType m_view;

	protected override string[] ColumnNames => new string[5] { "Application", "ApplicationId", "ProxyGroup", "ProxyGroupId", "Proxies" };

	protected override string DefaultSortExpression => "ProxyGroupId ASC";

	public ApplicationAssociationsDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	private static DataRow FillRow(DataRow row, SPServiceApplicationProxyGroup lastGroup, IDictionary webAppLinks)
	{
		if ((SPPersistedObject)(object)lastGroup == (SPPersistedObject)(object)SPServiceApplicationProxyGroup.Default)
		{
			row["ProxyGroup"] = SPHttpUtility.HtmlEncode(AdminUtil.GetResource("multipages_ProxySelection_default"));
		}
		else if (lastGroup.IsCustom)
		{
			row["ProxyGroup"] = SPHttpUtility.HtmlEncode(AdminUtil.GetResource("multipages_ProxySelection_custom"));
		}
		else
		{
			row["ProxyGroup"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)lastGroup).Name);
		}
		row["ProxyGroupId"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)lastGroup).Id.ToString());
		IEnumerable<SPServiceApplicationProxy> proxies = lastGroup.Proxies;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPServiceApplicationProxy item in proxies)
		{
			SPServiceApplication val = null;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a><br />\n", new object[2]
				{
					SPAdministrationLink.GetUrl(val.ManageLink),
					SPHttpUtility.HtmlEncode(((SPPersistedObject)item).Name)
				});
			}
			else
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}<br />\n", new object[1] { SPHttpUtility.HtmlEncode(((SPPersistedObject)item).Name) });
			}
		}
		row["Proxies"] = SPHttpUtility.NoEncode(stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		foreach (DictionaryEntry webAppLink in webAppLinks)
		{
			stringBuilder.Append((string)webAppLink.Value);
		}
		row["Application"] = stringBuilder.ToString();
		return row;
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		string value = (string)parameterValues["View"];
		if (!string.IsNullOrEmpty(value))
		{
			m_view = (ApplicationAssociationViewType)Enum.Parse(typeof(ApplicationAssociationViewType), value);
		}
		else
		{
			m_view = ApplicationAssociationViewType.WebApplications;
		}
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		Guid guid = Guid.Empty;
		SPServiceApplicationProxyGroup lastGroup = null;
		DataRow dataRow = null;
		IDictionary dictionary = new SortedList<string, SPServiceApplicationProxyGroupAssociationElement>();
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
		{
			SPWebService val = (SPWebService)(object)((item is SPWebService) ? item : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				if (ApplicationAssociationViewType.All != m_view && m_view != ApplicationAssociationViewType.WebApplications)
				{
					continue;
				}
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)val.WebApplications)
				{
					if (!item2.IsAdministrationWebApplication)
					{
						dictionary.Add(((SPPersistedObject)item2.ServiceApplicationProxyGroup).Id.ToString("N") + ((SPPersistedObject)item2).Id.ToString("N"), new SPServiceApplicationProxyGroupAssociationElement(item2));
					}
				}
			}
			else
			{
				if (ApplicationAssociationViewType.All != m_view && ApplicationAssociationViewType.ServiceApplications != m_view)
				{
					continue;
				}
				foreach (SPServiceApplication item3 in (SPPersistedObjectCollection<SPServiceApplication>)(object)item.Applications)
				{
					dictionary.Add(((SPPersistedObject)item3.ServiceApplicationProxyGroup).Id.ToString("N") + ((SPPersistedObject)item3).Id.ToString("N"), new SPServiceApplicationProxyGroupAssociationElement(item3));
				}
			}
		}
		IDictionary dictionary2 = null;
		foreach (DictionaryEntry item4 in dictionary)
		{
			if (!(item4.Value is SPServiceApplicationProxyGroupAssociationElement { ServiceApplicationProxyGroup: var serviceApplicationProxyGroup, DisplayName: var displayName, Id: var id } sPServiceApplicationProxyGroupAssociationElement))
			{
				continue;
			}
			string text = id.ToString("N");
			if (((SPPersistedObject)serviceApplicationProxyGroup).Id != guid)
			{
				if (dataRow != null)
				{
					table.Rows.Add(FillRow(dataRow, lastGroup, dictionary2));
				}
				dataRow = table.NewRow();
				dataRow["ApplicationId"] = text;
				guid = ((SPPersistedObject)serviceApplicationProxyGroup).Id;
				lastGroup = serviceApplicationProxyGroup;
				dictionary2 = new SortedList<string, string>(StringComparer.CurrentCultureIgnoreCase);
			}
			string text2 = null;
			string text3 = null;
			if (sPServiceApplicationProxyGroupAssociationElement.ElementType == SPServiceApplicationProxyGroupAssociationElementType.WebApplication)
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"#\" onclick=\"OpenForChange('{0}', 750, 500);\">{1}</a> ({2})<br />", new object[3]
				{
					SPHttpUtility.NoEncode(text),
					SPHttpUtility.HtmlEncode(sPServiceApplicationProxyGroupAssociationElement.DisplayName),
					SPHttpUtility.NoEncode(sPServiceApplicationProxyGroupAssociationElement.Url)
				});
				text3 = "0";
			}
			else
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"#\" onclick=\"OpenForChange('{0}', 750, 500);\">{1}</a><br />", new object[2]
				{
					SPHttpUtility.NoEncode(text),
					sPServiceApplicationProxyGroupAssociationElement.DisplayName
				});
				text3 = "1";
			}
			dictionary2.Add(text3 + displayName + text, text2);
		}
		if (dictionary2 != null && dictionary2.Count > 0)
		{
			table.Rows.Add(FillRow(dataRow, lastGroup, dictionary2));
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal sealed class ServiceApplicationProxiesDataSourceView : DataTableDataSourceView
{
	private SPServiceApplicationProxyGroup m_ProxyGroup;

	private List<string> m_BlackList;

	private bool m_Editable;

	private string[] m_BlackListTypes = new string[2] { "Microsoft.SharePoint.SPTopologyWebServiceApplicationProxy", "Microsoft.SharePoint.SPSubscriptionSettingsServiceApplicationProxy" };

	protected override string[] ColumnNames => new string[6] { "Id", "Name", "ProxyType", "TypeName", "Checked", "Enabled" };

	public List<string> BlockList
	{
		get
		{
			if (m_BlackList == null)
			{
				m_BlackList = new List<string>();
				string[] blackListTypes = m_BlackListTypes;
				foreach (string item in blackListTypes)
				{
					m_BlackList.Add(item);
				}
			}
			return m_BlackList;
		}
	}

	public SPServiceApplicationProxyGroup ProxyGroup
	{
		get
		{
			return m_ProxyGroup;
		}
		set
		{
			m_ProxyGroup = value;
		}
	}

	public bool Editable
	{
		get
		{
			return m_Editable;
		}
		set
		{
			m_Editable = value;
		}
	}

	protected override string DefaultSortExpression => "TypeName, Name ASC";

	public ServiceApplicationProxiesDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		string text = (string)parameterValues["ProxyId"];
		string text2 = (string)parameterValues["ApplicationId"];
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || text.Equals("default", StringComparison.OrdinalIgnoreCase))
		{
			ProxyGroup = SPServiceApplicationProxyGroup.Default;
			return;
		}
		try
		{
			ProxyGroup = (SPServiceApplicationProxyGroup)local.GetObject(new Guid(text));
		}
		catch (FormatException)
		{
			ProxyGroup = SPServiceApplicationProxyGroup.GetOrCreate(local, text2, true);
			Editable = true;
		}
		catch (ArgumentNullException)
		{
			ProxyGroup = SPServiceApplicationProxyGroup.GetOrCreate(local, text2, true);
			Editable = true;
		}
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			return;
		}
		Dictionary<Guid, SPServiceApplicationProxy> dictionary = new Dictionary<Guid, SPServiceApplicationProxy>();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)ProxyGroup)
		{
			foreach (SPServiceApplicationProxy proxy in ProxyGroup.Proxies)
			{
				dictionary[((SPPersistedObject)proxy).Id] = proxy;
			}
		}
		foreach (SPServiceProxy item in (SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies)
		{
			foreach (SPServiceApplicationProxy item2 in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)item.ApplicationProxies)
			{
				if (!BlockList.Contains(((object)item2).GetType().FullName))
				{
					DataRow dataRow = table.NewRow();
					dataRow["Id"] = ((SPPersistedObject)item2).Id.ToString("N");
					dataRow["ProxyType"] = ((object)item2).GetType().ToString();
					dataRow["Name"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)item2).DisplayName);
					dataRow["TypeName"] = ((SPPersistedObject)item2).TypeName;
					dataRow["Checked"] = (dictionary.ContainsKey(((SPPersistedObject)item2).Id) ? "True" : "False");
					dataRow["Enabled"] = (Editable ? "True" : "False");
					table.Rows.Add(dataRow);
				}
			}
		}
	}
}

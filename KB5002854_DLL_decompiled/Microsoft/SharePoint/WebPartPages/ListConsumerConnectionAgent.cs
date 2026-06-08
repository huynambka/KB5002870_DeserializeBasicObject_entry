using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ListConsumerConnectionAgent : ConnectionAgent, IConnector, IListProvider
{
	private const string m_providerInterfaceName = "ListProvider";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private string[] m_fieldNames;

	private string[] m_fieldDisplayNames;

	private ListReadyEventArgs m_listReadyEventArgs;

	private DataTable m_table;

	private PropertyDescriptorCollection m_schema;

	private IWebPartTable m_aspProviderWebPart;

	private bool m_listReadyFired;

	private bool m_partCommunicationMainCalled;

	private bool m_gotData;

	public event ListProviderInitEventHandler ListProviderInit;

	public event ListReadyEventHandler ListReady;

	public event PartialListReadyEventHandler PartialListReady;

	public ListConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
		: base(spWebPart, interfaceProperties)
	{
		base.IsAspProvider = false;
	}

	public ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		if (m_connectionAgentInterfaceProperties == null)
		{
			m_connectionAgentInterfaceProperties = new InterfaceProperties("ListProvider", "IListProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
		if (m_aspProviderWebPart != null && this.ListProviderInit != null)
		{
			ListProviderInitEventArgs e = new ListProviderInitEventArgs();
			e.FieldList = m_fieldNames;
			e.FieldDisplayList = m_fieldDisplayNames;
			this.ListProviderInit(this, e);
		}
	}

	public void PartCommunicationMain()
	{
		m_partCommunicationMainCalled = true;
		if (m_aspProviderWebPart != null && m_gotData)
		{
			FireListEvent();
		}
	}

	[ConnectionConsumer("Table", "Table")]
	public void SetConnectionInterface(IWebPartTable provider)
	{
		if (provider != null)
		{
			m_aspProviderWebPart = provider;
			m_schema = provider.Schema;
			TransformAspToSPTableSchema();
			provider.GetTableData(SetTableData);
		}
	}

	private void SetTableData(ICollection tableData)
	{
		m_table.Clear();
		if (m_schema != null && m_schema.Count > 0 && tableData != null && tableData.Count > 0)
		{
			foreach (object tableDatum in tableData)
			{
				DataRow dataRow = m_table.NewRow();
				for (int i = 0; i < m_schema.Count; i++)
				{
					dataRow[m_fieldNames[i]] = m_schema[i].GetValue(tableDatum);
				}
				m_table.Rows.Add(dataRow);
			}
		}
		m_listReadyEventArgs = new ListReadyEventArgs();
		m_listReadyEventArgs.List = m_table;
		if (m_partCommunicationMainCalled)
		{
			FireListEvent();
		}
		m_gotData = true;
	}

	private void FireListEvent()
	{
		if (this.ListReady != null && !m_listReadyFired)
		{
			this.ListReady(this, m_listReadyEventArgs);
			m_listReadyFired = true;
		}
		_ = this.PartialListReady;
	}

	private void TransformAspToSPTableSchema()
	{
		if (m_schema != null && m_schema.Count > 0)
		{
			m_table = new DataTable();
			m_table.Locale = CultureInfo.InvariantCulture;
			m_fieldNames = new string[m_schema.Count];
			m_fieldDisplayNames = new string[m_schema.Count];
			for (int i = 0; i < m_schema.Count; i++)
			{
				m_fieldNames[i] = m_schema[i].Name;
				m_fieldDisplayNames[i] = m_schema[i].DisplayName;
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = m_schema[i].PropertyType;
				dataColumn.ColumnName = m_fieldNames[i];
				dataColumn.Caption = m_fieldDisplayNames[i];
				m_table.Columns.Add(dataColumn);
			}
		}
	}
}

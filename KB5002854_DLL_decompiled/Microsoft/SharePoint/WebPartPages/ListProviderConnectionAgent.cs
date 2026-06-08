using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ListProviderConnectionAgent : ConnectionAgent, IConnector, IListConsumer, IWebPartTable
{
	private const string m_consumerInterfaceName = "ListConsumer";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private string[] m_listNames;

	private string[] m_listDisplayNames;

	private DataTable m_table;

	private DataTable m_partialTable;

	private PropertyDescriptorCollection m_schema;

	private DataView m_tableData;

	private ArrayList m_callbacks;

	private bool m_listReadyCalled;

	private bool m_partialListReadyCalled;

	PropertyDescriptorCollection IWebPartTable.Schema => m_schema;

	public ListProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
		: base(spWebPart, interfaceProperties)
	{
		base.IsAspProvider = true;
		m_callbacks = new ArrayList();
	}

	public ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		if (m_connectionAgentInterfaceProperties == null)
		{
			m_connectionAgentInterfaceProperties = new InterfaceProperties("ListConsumer", "IListConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
	}

	public void PartCommunicationMain()
	{
	}

	public void ListProviderInit(object sender, ListProviderInitEventArgs ListProviderInitEventArgs)
	{
		if (ListProviderInitEventArgs != null)
		{
			m_listNames = ListProviderInitEventArgs.FieldList;
			m_listDisplayNames = ListProviderInitEventArgs.FieldDisplayList;
			SPWebPartConnection.CreateSchemaAndTableFromStringArrays(m_listNames, m_listDisplayNames, null, out m_schema, out m_table);
			m_partialTable = m_table.Clone();
		}
	}

	public void ListReady(object sender, ListReadyEventArgs listReadyEventArgs)
	{
		m_listReadyCalled = true;
		if (m_partialListReadyCalled)
		{
			return;
		}
		if (listReadyEventArgs != null)
		{
			DataTable list = listReadyEventArgs.List;
			CopyDataTableValues(list, m_table);
		}
		if (m_table != null && m_table.Rows.Count > 0)
		{
			m_tableData = m_table.DefaultView;
		}
		if (m_callbacks == null)
		{
			return;
		}
		foreach (TableCallback callback in m_callbacks)
		{
			callback(m_tableData);
		}
		m_callbacks.Clear();
	}

	public void PartialListReady(object sender, PartialListReadyEventArgs partialListReadyEventArgs)
	{
		m_partialListReadyCalled = true;
		if (m_listReadyCalled)
		{
			return;
		}
		if (partialListReadyEventArgs != null)
		{
			DataTable list = partialListReadyEventArgs.List;
			CopyDataTableValues(list, m_table);
		}
		if (m_table != null && m_table.Rows.Count > 0)
		{
			m_tableData = m_table.DefaultView;
		}
		if (m_callbacks == null)
		{
			return;
		}
		foreach (TableCallback callback in m_callbacks)
		{
			callback(m_tableData);
		}
		m_callbacks.Clear();
	}

	private void CopyDataTableValues(DataTable source, DataTable destination)
	{
		if (destination == null)
		{
			return;
		}
		destination.Clear();
		if (source == null)
		{
			return;
		}
		int count = source.Rows.Count;
		int count2 = source.Columns.Count;
		for (int i = 0; i < count; i++)
		{
			DataRow dataRow = destination.NewRow();
			for (int j = 0; j < count2; j++)
			{
				dataRow[source.Columns[j].ColumnName] = source.Rows[i][j];
			}
			destination.Rows.Add(dataRow);
		}
	}

	[ConnectionProvider("Table", "Table")]
	public IWebPartTable GetConnectionInterface()
	{
		return this;
	}

	void IWebPartTable.GetTableData(TableCallback callback)
	{
		if (m_listReadyCalled || m_partialListReadyCalled)
		{
			callback(m_tableData);
		}
		else
		{
			m_callbacks.Add(callback);
		}
	}
}

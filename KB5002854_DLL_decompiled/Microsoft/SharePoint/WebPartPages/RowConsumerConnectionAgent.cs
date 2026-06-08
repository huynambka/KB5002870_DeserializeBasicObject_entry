using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class RowConsumerConnectionAgent : ConnectionAgent, IConnector, IRowProvider
{
	private const string m_providerInterfaceName = "RowProvider";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private string[] m_fieldNames;

	private string[] m_fieldDisplayNames;

	private RowReadyEventArgs m_rowReadyEventArgs;

	private DataTable m_table;

	private PropertyDescriptorCollection m_schema;

	private IWebPartRow m_aspProviderWebPart;

	private bool m_rowReadyFired;

	private bool m_partCommunicationMainCalled;

	private bool m_gotData;

	public event RowProviderInitEventHandler RowProviderInit;

	public event RowReadyEventHandler RowReady;

	public RowConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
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
			m_connectionAgentInterfaceProperties = new InterfaceProperties("RowProvider", "IRowProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
		if (m_aspProviderWebPart != null && this.RowProviderInit != null)
		{
			RowProviderInitEventArgs e = new RowProviderInitEventArgs();
			e.FieldList = m_fieldNames;
			e.FieldDisplayList = m_fieldDisplayNames;
			this.RowProviderInit(this, e);
		}
	}

	public void PartCommunicationMain()
	{
		m_partCommunicationMainCalled = true;
		if (m_aspProviderWebPart != null && m_gotData)
		{
			FireRowEvent();
		}
	}

	[ConnectionConsumer("Row", "Row")]
	public void SetConnectionInterface(IWebPartRow provider)
	{
		if (provider != null)
		{
			m_aspProviderWebPart = provider;
			m_schema = provider.Schema;
			TransformAspToSPRowSchema();
			provider.GetRowData(SetRowData);
		}
	}

	private void SetRowData(object rowData)
	{
		DataRow[] array = new DataRow[1];
		string empty = string.Empty;
		m_table.Clear();
		if (m_schema != null && m_schema.Count > 0 && rowData != null)
		{
			DataRow dataRow = m_table.NewRow();
			for (int i = 0; i < m_schema.Count; i++)
			{
				dataRow[m_fieldNames[i]] = m_schema[i].GetValue(rowData);
			}
			m_table.Rows.Add(dataRow);
			array[0] = m_table.Rows[0];
			empty = "Standard";
		}
		else
		{
			empty = "None";
		}
		m_rowReadyEventArgs = new RowReadyEventArgs();
		m_rowReadyEventArgs.Rows = array;
		m_rowReadyEventArgs.SelectionStatus = empty;
		if (m_partCommunicationMainCalled)
		{
			FireRowEvent();
		}
		m_gotData = true;
	}

	private void FireRowEvent()
	{
		if (this.RowReady != null && !m_rowReadyFired)
		{
			this.RowReady(this, m_rowReadyEventArgs);
			m_rowReadyFired = true;
		}
	}

	private void TransformAspToSPRowSchema()
	{
		if (m_schema != null && m_schema.Count > 0)
		{
			m_table = new DataTable();
			m_table.Locale = CultureInfo.InvariantCulture;
			m_fieldNames = new string[m_schema.Count];
			m_fieldDisplayNames = new string[m_schema.Count];
			_ = m_schema.Count;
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

using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class RowProviderConnectionAgent : ConnectionAgent, IConnector, IRowConsumer, IWebPartRow
{
	private const string m_consumerInterfaceName = "RowConsumer";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private DataTable m_table;

	private string[] m_rowNames;

	private string[] m_rowDisplayNames;

	private string m_selectionStatus = string.Empty;

	private DataRowView m_rowView;

	private PropertyDescriptorCollection m_schema;

	private ArrayList m_callbacks;

	private bool m_rowReadyCalled;

	PropertyDescriptorCollection IWebPartRow.Schema => m_schema;

	public RowProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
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
			m_connectionAgentInterfaceProperties = new InterfaceProperties("RowConsumer", "IRowConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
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

	public void RowProviderInit(object sender, RowProviderInitEventArgs RowProviderInitEventArgs)
	{
		if (RowProviderInitEventArgs != null)
		{
			m_rowNames = RowProviderInitEventArgs.FieldList;
			m_rowDisplayNames = RowProviderInitEventArgs.FieldDisplayList;
			SPWebPartConnection.CreateSchemaAndTableFromStringArrays(m_rowNames, m_rowDisplayNames, null, out m_schema, out m_table);
		}
	}

	public void RowReady(object sender, RowReadyEventArgs rowReadyEventArgs)
	{
		m_rowReadyCalled = true;
		if (rowReadyEventArgs != null && rowReadyEventArgs.Rows != null && rowReadyEventArgs.Rows.Length >= 1)
		{
			m_selectionStatus = rowReadyEventArgs.SelectionStatus;
			if (m_selectionStatus == "Standard" && m_rowNames != null && m_rowNames.Length > 0)
			{
				m_table.Clear();
				DataRow dataRow = m_table.NewRow();
				for (int i = 0; i < m_rowNames.Length; i++)
				{
					dataRow[i] = rowReadyEventArgs.Rows[0][i];
				}
				m_table.Rows.Add(dataRow);
				m_rowView = m_table.DefaultView[0];
			}
		}
		if (m_callbacks == null)
		{
			return;
		}
		foreach (RowCallback callback in m_callbacks)
		{
			callback(m_rowView);
		}
		m_callbacks.Clear();
	}

	[ConnectionProvider("Row", "Row")]
	public IWebPartRow GetConnectionInterface()
	{
		return this;
	}

	void IWebPartRow.GetRowData(RowCallback callback)
	{
		if (m_rowReadyCalled)
		{
			callback(m_rowView);
		}
		else
		{
			m_callbacks.Add(callback);
		}
	}
}

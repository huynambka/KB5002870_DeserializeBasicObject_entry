using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class CellConsumerConnectionAgent : ConnectionAgent, IConnector, ICellProvider
{
	private const string m_providerInterfaceName = "CellProvider";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private CellReadyEventArgs m_cellReadyEventArgs;

	private string m_fieldName;

	private string m_fieldDisplayName;

	private object m_fieldValue;

	private PropertyDescriptor m_schema;

	private IWebPartField m_aspProviderWebPart;

	private bool m_cellReadyFired;

	private bool m_partCommunicationMainCalled;

	private bool m_gotData;

	public event CellProviderInitEventHandler CellProviderInit;

	public event CellReadyEventHandler CellReady;

	public CellConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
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
			m_connectionAgentInterfaceProperties = new InterfaceProperties("CellProvider", "ICellProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void CellConsumerInit(object sender, CellConsumerInitEventArgs cellConsumerInitEventArgs)
	{
	}

	public void PartCommunicationInit()
	{
		if (m_aspProviderWebPart != null && this.CellProviderInit != null)
		{
			CellProviderInitEventArgs e = new CellProviderInitEventArgs();
			e.FieldName = m_fieldName;
			e.FieldDisplayName = m_fieldDisplayName;
			this.CellProviderInit(this, e);
		}
	}

	public void PartCommunicationMain()
	{
		m_partCommunicationMainCalled = true;
		if (m_aspProviderWebPart != null && m_gotData)
		{
			FireCellEvent();
		}
	}

	[ConnectionConsumer("Field", "Field")]
	public void SetConnectionInterface(IWebPartField provider)
	{
		if (provider != null)
		{
			m_aspProviderWebPart = provider;
			m_schema = m_aspProviderWebPart.Schema;
			TransformAspToSPCellSchema();
			provider.GetFieldValue(SetFieldData);
		}
	}

	private void SetFieldData(object fieldValue)
	{
		m_fieldValue = fieldValue;
		m_cellReadyEventArgs = new CellReadyEventArgs();
		m_cellReadyEventArgs.Cell = m_fieldValue;
		if (m_partCommunicationMainCalled)
		{
			FireCellEvent();
		}
		m_gotData = true;
	}

	private void FireCellEvent()
	{
		if (this.CellReady != null && !m_cellReadyFired)
		{
			this.CellReady(this, m_cellReadyEventArgs);
			m_cellReadyFired = true;
		}
	}

	private void TransformAspToSPCellSchema()
	{
		if (m_schema != null)
		{
			m_fieldName = m_schema.Name;
			m_fieldDisplayName = m_schema.DisplayName;
		}
	}
}

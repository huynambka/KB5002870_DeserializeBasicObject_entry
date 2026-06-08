using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class CellProviderConnectionAgent : ConnectionAgent, IConnector, ICellConsumer, IWebPartField
{
	private const string m_consumerInterfaceName = "CellConsumer";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private string m_fieldName = string.Empty;

	private string m_fieldDisplayName = string.Empty;

	private PropertyDescriptor m_schema;

	private object m_fieldValue;

	private ArrayList m_callbacks;

	private bool m_cellReadyCalled;

	PropertyDescriptor IWebPartField.Schema => m_schema;

	public event CellConsumerInitEventHandler CellConsumerInit;

	public CellProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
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
			m_connectionAgentInterfaceProperties = new InterfaceProperties("CellConsumer", "ICellConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
		if (this.CellConsumerInit != null)
		{
			CellConsumerInitEventArgs e = new CellConsumerInitEventArgs();
			e.FieldName = string.Empty;
			e.FieldDisplayName = string.Empty;
			this.CellConsumerInit(this, e);
		}
	}

	public void PartCommunicationMain()
	{
	}

	public void CellProviderInit(object sender, CellProviderInitEventArgs cellProviderInitEventArgs)
	{
		if (cellProviderInitEventArgs != null)
		{
			m_fieldName = cellProviderInitEventArgs.FieldName;
			m_fieldDisplayName = cellProviderInitEventArgs.FieldDisplayName;
			m_schema = TransformSPToAspCellSchema(m_fieldName, m_fieldDisplayName);
		}
	}

	public void CellReady(object sender, CellReadyEventArgs cellReadyEventArgs)
	{
		m_cellReadyCalled = true;
		if (cellReadyEventArgs.Cell != null)
		{
			m_fieldValue = cellReadyEventArgs.Cell;
		}
		if (m_callbacks == null)
		{
			return;
		}
		foreach (FieldCallback callback in m_callbacks)
		{
			callback(m_fieldValue);
		}
		m_callbacks.Clear();
	}

	[ConnectionProvider("Field", "Field")]
	public IWebPartField GetConnectionInterface()
	{
		return this;
	}

	void IWebPartField.GetFieldValue(FieldCallback callback)
	{
		if (m_cellReadyCalled)
		{
			callback(m_fieldValue);
		}
		else
		{
			m_callbacks.Add(callback);
		}
	}

	internal PropertyDescriptor TransformSPToAspCellSchema(string propertyName, string propertyDisplayName)
	{
		PropertyDescriptor result = null;
		if (propertyName != null && propertyName.Length > 0)
		{
			Attribute[] attributes = new Attribute[1]
			{
				new DisplayNameAttribute(propertyDisplayName)
			};
			result = TypeDescriptor.CreateProperty(typeof(object), propertyName, typeof(object), attributes);
		}
		return result;
	}
}

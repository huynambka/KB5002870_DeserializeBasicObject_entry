using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ParametersOutConsumerConnectionAgent : ConnectionAgent, IConnector, IParametersOutProvider
{
	private const string m_providerInterfaceName = "ParametersOutProvider";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private ParametersOutReadyEventArgs m_parametersOutReadyEventArgs;

	private IDictionary m_parametersData;

	private PropertyDescriptorCollection m_providerSchema;

	private IWebPartParameters m_aspProviderWebPart;

	private bool m_parametersOutReadyFired;

	private bool m_noParametersOutFired;

	private bool m_partCommunicationMainCalled;

	private bool m_gotData;

	public event ParametersOutProviderInitEventHandler ParametersOutProviderInit;

	public event ParametersOutReadyEventHandler ParametersOutReady;

	public event NoParametersOutEventHandler NoParametersOut;

	public ParametersOutConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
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
			m_connectionAgentInterfaceProperties = new InterfaceProperties("ParametersOutProvider", "IParametersOutProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
		if (this.ParametersOutProviderInit != null)
		{
			ParametersOutProviderInitEventArgs e = new ParametersOutProviderInitEventArgs();
			e.ParameterOutProperties = new ParameterOutProperty[m_providerSchema.Count];
			for (int i = 0; i < m_providerSchema.Count; i++)
			{
				e.ParameterOutProperties[i] = new ParameterOutProperty();
				e.ParameterOutProperties[i].Description = m_providerSchema[i].Description;
				e.ParameterOutProperties[i].ParameterDisplayName = m_providerSchema[i].DisplayName;
				e.ParameterOutProperties[i].ParameterName = m_providerSchema[i].Name;
			}
			this.ParametersOutProviderInit(this, e);
		}
	}

	public void PartCommunicationMain()
	{
		m_partCommunicationMainCalled = true;
		if (m_aspProviderWebPart != null && m_gotData)
		{
			FireParametersOutEvent();
		}
	}

	[ConnectionConsumer("ParametersOut", "ParametersOut")]
	public void SetConnectionInterface(IWebPartParameters provider)
	{
		if (provider != null)
		{
			m_aspProviderWebPart = provider;
			m_providerSchema = provider.Schema;
			provider.GetParametersData(SetParametersOutData);
		}
	}

	private void SetParametersOutData(IDictionary parametersData)
	{
		m_parametersData = parametersData;
		if (m_parametersData != null && m_parametersData.Count > 0 && m_providerSchema != null && m_providerSchema.Count > 0)
		{
			m_parametersOutReadyEventArgs = new ParametersOutReadyEventArgs();
			m_parametersOutReadyEventArgs.ParameterValues = new string[m_providerSchema.Count];
			for (int i = 0; i < m_providerSchema.Count; i++)
			{
				string text = ((m_providerSchema[i].Name == null) ? string.Empty : m_providerSchema[i].Name);
				object obj = ((text == null) ? null : m_parametersData[text]);
				string text2 = ((obj == null) ? string.Empty : obj.ToString());
				m_parametersOutReadyEventArgs.ParameterValues[i] = text2;
			}
		}
		if (m_partCommunicationMainCalled)
		{
			FireParametersOutEvent();
		}
		m_gotData = true;
	}

	private void FireParametersOutEvent()
	{
		if (m_parametersOutReadyEventArgs != null && m_parametersOutReadyEventArgs.ParameterValues.Length > 0)
		{
			if (this.ParametersOutReady != null && !m_parametersOutReadyFired)
			{
				this.ParametersOutReady(this, m_parametersOutReadyEventArgs);
				m_parametersOutReadyFired = true;
			}
		}
		else if (this.NoParametersOut != null && !m_noParametersOutFired)
		{
			this.NoParametersOut(this, new EventArgs());
			m_noParametersOutFired = true;
		}
	}
}

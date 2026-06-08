using System;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveCustomConnector : SPRemoveCmdletBase<CustomConnector>
{
	private SPCustomConnectorPipeBind m_CustomConnectorPipeBind;

	private SearchServiceApplicationPipeBind m_SearchServiceApplicationPipeBind;

	private SearchServiceApplication m_SearchApp;

	private string m_ProtocolName;

	private CustomConnector m_CustomConnector;

	protected override string ConfirmationMessage => m_ProtocolName;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SPCustomConnectorPipeBind Identity
	{
		get
		{
			return m_CustomConnectorPipeBind;
		}
		set
		{
			m_CustomConnectorPipeBind = value;
		}
	}

	[Parameter(Mandatory = true)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return m_SearchServiceApplicationPipeBind;
		}
		set
		{
			m_SearchServiceApplicationPipeBind = value;
		}
	}

	protected override void InternalValidate()
	{
		if (m_CustomConnectorPipeBind == null)
		{
			return;
		}
		m_CustomConnector = ((SPCmdletPipeBind<CustomConnector>)m_CustomConnectorPipeBind).Read();
		if (m_CustomConnector != null)
		{
			m_SearchApp = m_CustomConnector.SearchApplication;
			if ((SPPersistedObject)(object)m_SearchApp == (SPPersistedObject)null)
			{
				m_SearchApp = ((SPCmdletPipeBind<SearchServiceApplication>)m_SearchServiceApplicationPipeBind).Read();
			}
			if ((SPPersistedObject)(object)m_SearchApp == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new ArgumentException(StringResourceManager.GetStringWithCultureInfo((LocStringId)1620, CultureInfo.CurrentCulture)), (ErrorCategory)5, (object)m_SearchApp);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			m_ProtocolName = m_CustomConnector.Protocol;
		}
	}

	protected override void DeleteDataObject()
	{
		if (!string.IsNullOrEmpty(m_ProtocolName))
		{
			string text = SearchAdminUtils.GetStringProperty(m_SearchApp, "ConnectorFramework_RegisteredProtocols");
			if (string.IsNullOrEmpty(text))
			{
				text = "";
			}
			text.Split(';');
			if (!text.Contains(m_ProtocolName))
			{
				((SPCmdlet)this).WriteError((Exception)new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetStringWithCultureInfo((LocStringId)2241, CultureInfo.InvariantCulture), new object[1] { m_ProtocolName })), (ErrorCategory)5, (object)m_ProtocolName);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			int num = text.IndexOf(m_ProtocolName);
			string text2 = text.Substring(0, num);
			text2 += text.Substring(num + m_ProtocolName.Length + 1);
			SearchAdminUtils.SetStringProperty(m_SearchApp, "ConnectorFramework_ProtocolDisplayName_" + m_ProtocolName, string.Empty);
			SearchAdminUtils.SetStringProperty(m_SearchApp, "ConnectorFramework_ProtocolModelFilePath_" + m_ProtocolName, string.Empty);
			SearchAdminUtils.SetStringProperty(m_SearchApp, "ConnectorFramework_RegisteredProtocols", text2);
		}
	}
}

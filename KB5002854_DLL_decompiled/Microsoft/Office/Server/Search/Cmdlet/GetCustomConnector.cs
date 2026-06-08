using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchCrawlCustomConnector")]
internal sealed class GetCustomConnector : SPGetCmdletBase<CustomConnector>
{
	private SearchServiceApplicationPipeBind m_SearchServiceApplicationPipeBind;

	private SearchServiceApplication m_SearchApp;

	private string m_ProtocolName;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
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

	[Parameter(Mandatory = false)]
	public string Protocol
	{
		get
		{
			return m_ProtocolName;
		}
		set
		{
			m_ProtocolName = value;
		}
	}

	protected override void InternalValidate()
	{
		m_SearchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override IEnumerable<CustomConnector> RetrieveDataObjects()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		List<CustomConnector> list = new List<CustomConnector>();
		if (!string.IsNullOrEmpty(m_ProtocolName))
		{
			m_ProtocolName = m_ProtocolName.Trim();
			string stringProperty = SearchAdminUtils.GetStringProperty(m_SearchApp, "ConnectorFramework_ProtocolDisplayName_" + m_ProtocolName);
			string stringProperty2 = SearchAdminUtils.GetStringProperty(m_SearchApp, "ConnectorFramework_ProtocolModelFilePath_" + m_ProtocolName);
			list.Add(new CustomConnector(m_ProtocolName, stringProperty, stringProperty2, m_SearchApp));
		}
		else
		{
			string stringProperty3 = SearchAdminUtils.GetStringProperty(m_SearchApp, "ConnectorFramework_RegisteredProtocols");
			if (!string.IsNullOrEmpty(stringProperty3))
			{
				string[] array = stringProperty3.Split(';');
				string[] array2 = array;
				foreach (string text in array2)
				{
					string stringProperty4 = SearchAdminUtils.GetStringProperty(m_SearchApp, "ConnectorFramework_ProtocolDisplayName_" + text);
					string stringProperty5 = SearchAdminUtils.GetStringProperty(m_SearchApp, "ConnectorFramework_ProtocolModelFilePath_" + text);
					list.Add(new CustomConnector(text, stringProperty4, stringProperty5, m_SearchApp));
				}
			}
		}
		return list;
	}
}

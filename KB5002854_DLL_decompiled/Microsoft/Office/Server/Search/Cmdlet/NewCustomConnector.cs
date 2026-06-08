using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchCrawlCustomConnector", SupportsShouldProcess = true)]
internal sealed class NewCustomConnector : SPNewCmdletBase<CustomConnector>
{
	private SearchServiceApplicationPipeBind m_SearchApplication;

	private string m_Protocol;

	private string m_ConnectorName;

	private string m_ModelFilePath;

	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return m_SearchApplication;
		}
		set
		{
			m_SearchApplication = value;
		}
	}

	[Parameter(Mandatory = true)]
	public string Protocol
	{
		get
		{
			return m_Protocol;
		}
		set
		{
			m_Protocol = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return m_ConnectorName;
		}
		set
		{
			m_ConnectorName = value;
		}
	}

	[Parameter(Mandatory = true)]
	public string ModelFilePath
	{
		get
		{
			return m_ModelFilePath;
		}
		set
		{
			m_ModelFilePath = value;
		}
	}

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		Protocol = Protocol.Trim();
		if (string.IsNullOrEmpty(Name))
		{
			Name = Protocol;
		}
		else
		{
			Name = Name.Trim();
		}
		if (!((Cmdlet)this).ShouldProcess(Protocol))
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override CustomConnector CreateDataObject()
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		string text = SearchAdminUtils.GetStringProperty(searchApp, "ConnectorFramework_RegisteredProtocols");
		if (string.IsNullOrEmpty(text))
		{
			text = "";
		}
		string[] array = text.Split(';');
		string[] array2 = array;
		foreach (string a in array2)
		{
			if (string.Equals(a, Protocol))
			{
				((SPCmdlet)this).WriteError((Exception)new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo((LocStringId)2242, CultureInfo.InvariantCulture), new object[1] { m_Protocol })), (ErrorCategory)5, (object)Protocol);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		text += Protocol;
		text += ";";
		SearchAdminUtils.SetStringProperty(searchApp, "ConnectorFramework_RegisteredProtocols", text);
		SearchAdminUtils.SetStringProperty(searchApp, "ConnectorFramework_ProtocolDisplayName_" + Protocol, Name);
		SearchAdminUtils.SetStringProperty(searchApp, "ConnectorFramework_ProtocolModelFilePath_" + Protocol, ModelFilePath);
		return new CustomConnector(Protocol, Name, ModelFilePath, searchApp);
	}
}

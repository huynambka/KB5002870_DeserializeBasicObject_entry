using System;
using System.Management.Automation;
using System.Security;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchCrawlDatabase", SupportsShouldProcess = true)]
internal sealed class NewSearchCrawlDatabase : SPNewCmdletBase<CrawlStore>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public string DatabaseName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DatabaseName"];
		}
		set
		{
			((SPCmdlet)this).Fields["DatabaseName"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseServer
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DatabaseServer"];
		}
		set
		{
			((SPCmdlet)this).Fields["DatabaseServer"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseUsername { get; set; }

	[Parameter(Mandatory = false)]
	public SecureString DatabasePassword { get; set; }

	[Parameter(Mandatory = false)]
	public string FailoverDatabaseServer
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["FailoverDatabaseServer"];
		}
		set
		{
			((SPCmdlet)this).Fields["FailoverDatabaseServer"] = value;
		}
	}

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if ((DatabaseUsername != null && DatabasePassword == null) || (DatabaseUsername == null && DatabasePassword != null))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2129));
		}
	}

	protected override CrawlStore CreateDataObject()
	{
		SPDatabaseParameters val = SPDatabaseParameters.CreateParameters(DatabaseName, DatabaseServer, DatabaseUsername, DatabasePassword, FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
		ref SearchServiceApplication reference = ref searchApp;
		object obj = ((SPPersistedObject)searchApp).Clone();
		reference = (SearchServiceApplication)((obj is SearchServiceApplication) ? obj : null);
		if ((searchApp.ApplicationState & 0x10) != 0)
		{
			searchApp.ResetApplicationState((SearchApplicationState)16);
			ref SearchServiceApplication reference2 = ref searchApp;
			object obj2 = ((SPPersistedObject)searchApp).Clone();
			reference2 = (SearchServiceApplication)((obj2 is SearchServiceApplication) ? obj2 : null);
		}
		searchApp.SetApplicationState((SearchApplicationState)16);
		try
		{
			searchApp.SettingsSearchApi.PauseSearchApplication((SearchApplicationPauseReason)1);
			try
			{
				CrawlStore result = searchApp.CrawlStores.Create(val);
				if (searchApp.ActiveTopology.ComponentCount > 0)
				{
					searchApp.SearchApi.IncreaseRegistryVersion();
					searchApp.SearchApi.InstallConnectionStrings();
					searchApp.SearchApi.MountApp();
				}
				return result;
			}
			finally
			{
				searchApp.SettingsSearchApi.SetRequestToResumeSearchApplication(1, true);
			}
		}
		finally
		{
			searchApp.ResetApplicationState((SearchApplicationState)16);
		}
	}
}

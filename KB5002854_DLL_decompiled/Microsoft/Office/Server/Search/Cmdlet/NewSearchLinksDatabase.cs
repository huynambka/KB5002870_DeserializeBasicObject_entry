using System;
using System.Management.Automation;
using System.Security;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchLinksDatabase", SupportsShouldProcess = true)]
internal sealed class NewSearchLinksDatabase : SPNewCmdletBase<LinksStore>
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

	protected override LinksStore CreateDataObject()
	{
		SPDatabaseParameters val = SPDatabaseParameters.CreateParameters(DatabaseName, DatabaseServer, DatabaseUsername, DatabasePassword, FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
		return searchApp.LinksStores.Create(val);
	}
}

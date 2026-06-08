using System;
using System.Globalization;
using System.Management.Automation;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetSearchCrawlDatabase : SPSetCmdletBase<CrawlStore>
{
	private SPDatabaseParameters dbParams;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public CrawlStorePipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseServer { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseName { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseUsername { get; set; }

	[Parameter(Mandatory = false)]
	public SecureString DatabasePassword { get; set; }

	[Parameter(Mandatory = false)]
	public string FailoverDatabaseServer { get; set; }

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
		if ((DatabaseUsername != null && DatabasePassword == null) || (DatabaseUsername == null && DatabasePassword != null))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2129));
		}
		if (DatabaseServer != null || DatabaseName != null)
		{
			string text = ((DatabaseName != null) ? DatabaseName : ((SPPersistedObject)base.DataObject.Database).Name);
			dbParams = SPDatabaseParameters.CreateParameters(text, DatabaseServer, DatabaseUsername, DatabasePassword, FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (dbParams != null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3319), ((SPDatabase)base.DataObject.Database).ServiceInstance.NormalizedDataSource, ((SPPersistedObject)base.DataObject.Database).Name, dbParams.Server, dbParams.Database);
			if (!((Cmdlet)this).ShouldProcess(base.DataObject.Name, text))
			{
				return;
			}
			SPDatabaseServiceInstance val = dbParams.EnsureServiceInstance();
			SearchGathererDatabase val2 = ((SPPersistedObject)val).GetChild<SearchGathererDatabase>(dbParams.Database);
			if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
			{
				val2 = SearchGathererDatabase.CreateInstance(((SPPersistedObject)base.DataObject.SearchApplication).Farm, dbParams, (SPDatabaseValidation)2);
				((SPPersistedObject)val2).Update();
			}
			if ((int)((SPPersistedObject)val2).Status == 0)
			{
				((SearchDatabase)val2).Provision(true);
			}
			base.DataObject.Database = val2;
			SearchAdminUtils.ReprovisionServiceAfterDBMove(base.DataObject.SearchApplication);
		}
		if (FailoverDatabaseServer != null)
		{
			((SPDatabase)base.DataObject.Database).AddFailoverServiceInstance(FailoverDatabaseServer);
			((SPPersistedObject)base.DataObject.Database).Update();
		}
	}
}

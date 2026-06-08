using System;
using System.Management.Automation;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchCrawlDatabase : SPRemoveCmdletBase<CrawlStore>
{
	protected override string ConfirmationMessage => base.DataObject.Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public CrawlStorePipeBind Identity
	{
		get
		{
			return (CrawlStorePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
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
	}

	protected override void DeleteDataObject()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		object obj = ((SPPersistedObject)base.DataObject.SearchApplication).Clone();
		SearchServiceApplication val = (SearchServiceApplication)((obj is SearchServiceApplication) ? obj : null);
		if ((val.ApplicationState & 0x20) != 0)
		{
			val.ResetApplicationState((SearchApplicationState)32);
			object obj2 = ((SPPersistedObject)val).Clone();
			val = (SearchServiceApplication)((obj2 is SearchServiceApplication) ? obj2 : null);
		}
		val.SetApplicationState((SearchApplicationState)32);
		try
		{
			val.SettingsSearchApi.PauseSearchApplication((SearchApplicationPauseReason)1);
			try
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlWCSReady))
				{
					ULS.SendTraceTag(35440709u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping rebalancing crawl stores before removing database because flight CrawlWCSReady is enabled");
				}
				else
				{
					ULS.SendTraceTag(35440710u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Rebalancing crawl stores before removing database");
					CrawlStorePartitionManager val2 = new CrawlStorePartitionManager(val);
					Guid? guid = val2.BeginMovingDataOutOfCrawlStores(new Guid[1] { base.DataObject.Id }, false);
					if (guid.HasValue)
					{
						while (!val2.Completed(guid.Value))
						{
							TimeSpan timeSpan = val2.TimeToCompletion(guid.Value);
							if (timeSpan.TotalMinutes > 10.0)
							{
								timeSpan = new TimeSpan(0, 10, 0);
							}
							else if (timeSpan.TotalMinutes < 1.0)
							{
								timeSpan = new TimeSpan(0, 1, 0);
							}
							Thread.Sleep((int)timeSpan.TotalMilliseconds);
						}
					}
				}
				base.DataObject.Delete();
				if (val.ActiveTopology.ComponentCount > 0)
				{
					val.SearchApi.IncreaseRegistryVersion();
					val.SearchApi.InstallConnectionStrings();
					val.SearchApi.MountApp();
				}
			}
			finally
			{
				val.SettingsSearchApi.SetRequestToResumeSearchApplication(1, true);
			}
		}
		finally
		{
			val.ResetApplicationState((SearchApplicationState)32);
		}
	}
}

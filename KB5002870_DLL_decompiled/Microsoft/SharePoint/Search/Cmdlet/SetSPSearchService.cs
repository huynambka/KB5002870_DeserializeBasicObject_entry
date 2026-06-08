using System;
using System.Management.Automation;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Search.Administration;

namespace Microsoft.SharePoint.Search.Cmdlet;

[Cmdlet("Set", "SPSearchService")]
internal sealed class SetSPSearchService : SPSetCmdletBase<SPSearchService>
{
	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public SPSearchServicePipeBind Identity
	{
		get
		{
			return (SPSearchServicePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string CrawlAccount
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["CrawlAccount"];
		}
		set
		{
			((SPCmdlet)this).Fields["CrawlAccount"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SecureString CrawlPassword
	{
		get
		{
			return (SecureString)((SPCmdlet)this).Fields["CrawlPassword"];
		}
		set
		{
			((SPCmdlet)this).Fields["CrawlPassword"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string AddStartAddressForNonNTZone
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["AddStartAddressForNonNTZone"];
		}
		set
		{
			((SPCmdlet)this).Fields["AddStartAddressForNonNTZone"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string MaxBackupDuration
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["MaxBackupDuration"];
		}
		set
		{
			((SPCmdlet)this).Fields["MaxBackupDuration"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string PerformanceLevel
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["PerformanceLevel"];
		}
		set
		{
			((SPCmdlet)this).Fields["PerformanceLevel"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SPSearchService>)Identity).Read();
		}
		else
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2054));
			}
			base.DataObject = SPSearchService.GetService(local);
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (CrawlAccount != null)
		{
			base.DataObject.CrawlAccount = CrawlAccount;
		}
		if (CrawlPassword != null)
		{
			base.DataObject.CrawlPassword = CrawlPassword;
		}
		if (MaxBackupDuration != null)
		{
			base.DataObject.MaxBackupDuration = Convert.ToInt32(MaxBackupDuration);
		}
		if (AddStartAddressForNonNTZone != null)
		{
			base.DataObject.AddStartAddressForNonNTZone = Convert.ToBoolean(AddStartAddressForNonNTZone);
		}
		if (PerformanceLevel != null)
		{
			base.DataObject.PerformanceLevel = (SearchPerformanceLevel)Enum.Parse(typeof(SearchPerformanceLevel), PerformanceLevel, ignoreCase: true);
		}
		((SPPersistedObject)base.DataObject).Update();
	}
}

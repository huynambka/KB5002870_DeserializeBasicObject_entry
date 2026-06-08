using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("10196e7e-2590-4862-8a40-ce64bdd5c9ff")]
public sealed class ExemptUserAgent : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	[Persisted]
	private string _partialMatch;

	public override string DisplayName
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return PartialMatch;
		}
	}

	public string PartialMatch
	{
		get
		{
			return _partialMatch;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_partialMatch = value;
		}
	}

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	Guid IBackupRestore.Id
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((SPPersistedObject)this).Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			((SPPersistedObject)this).Id = value;
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((SPPersistedObject)this).Name;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			((SPPersistedObject)this).Name = value;
		}
	}

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public ExemptUserAgent()
	{
	}

	internal ExemptUserAgent(string partialMatch, SPFarm parent)
		: base(Canonicalize(partialMatch), (SPPersistedObject)(object)parent)
	{
		_partialMatch = partialMatch;
	}

	internal static string Canonicalize(string partialMatch)
	{
		return partialMatch.ToLowerInvariant();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (((object)parent.IBackupRestore).GetType() == typeof(ExemptUserAgentCollection))
		{
			SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
			val.Information.SetParameter("SPTypeName", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIExemptUserAgentType));
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		ExemptUserAgentCollection exemptUserAgents = FormsService.GetLocal().ExemptUserAgents;
		ExemptUserAgent exemptUserAgent = ((SPBackupRestoreInformation)args).Self.IBackupRestore as ExemptUserAgent;
		ExemptUserAgent exemptUserAgent2 = SPFarm.Local.GetObject(((SPPersistedObject)exemptUserAgent).Id) as ExemptUserAgent;
		if ((SPPersistedObject)(object)exemptUserAgent2 == (SPPersistedObject)null)
		{
			exemptUserAgent2 = SPFarm.Local.GetObject(((SPPersistedObject)exemptUserAgent).Name, exemptUserAgents.Parent.Id, typeof(ExemptUserAgent)) as ExemptUserAgent;
		}
		if ((SPPersistedObject)(object)exemptUserAgent2 == (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreLogItemRestoredNoLive));
			((SPPersistedChildCollection<ExemptUserAgent>)exemptUserAgents).Add(exemptUserAgent);
		}
		else
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreLogItemRestoredLive));
		}
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}

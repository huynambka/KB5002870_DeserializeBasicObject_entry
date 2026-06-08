using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("ad1e686e-bc12-42a6-a5be-1eac32eed98b")]
public sealed class ExemptUserAgentCollection : SPPersistedChildCollection<ExemptUserAgent>, IBackupRestoreConfiguration, IBackupRestore
{
	internal enum InCaseOfExistence
	{
		Ignore,
		Fail
	}

	private static readonly Guid Id = new Guid("a5f2f1ee-d9d9-4020-afea-8dd5044e69e8");

	internal SPPersistedObject Parent => ((SPPersistedObjectCollection<ExemptUserAgent>)(object)this).Parent;

	internal SPFarm Farm => ((SPPersistedObjectCollection<ExemptUserAgent>)(object)this).Parent.Farm;

	public override ExemptUserAgent this[string name]
	{
		get
		{
			ExemptUserAgent item = GetItem(name);
			if ((SPPersistedObject)(object)item == (SPPersistedObject)null)
			{
				throw new KeyNotFoundException();
			}
			return item;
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
			return true;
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
			return true;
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
			return Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIExemptUserAgentsName);
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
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

	[Obsolete("Not for public consumption. Use FormService.GetLocal().ExemptUserAgents instead.")]
	public ExemptUserAgentCollection()
		: this(SPFarm.Local)
	{
	}

	internal ExemptUserAgentCollection(SPFarm parent)
		: base((SPPersistedObject)(object)parent)
	{
	}

	public void Add(string partialExemptUserAgent)
	{
		AddInternal(partialExemptUserAgent, InCaseOfExistence.Fail);
	}

	internal void AddInternal(string partialExemptUserAgent, InCaseOfExistence inCaseOfExistence)
	{
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if ((SPPersistedObject)(object)GetItem(partialExemptUserAgent) == (SPPersistedObject)null)
		{
			base.Ensure(new ExemptUserAgent(partialExemptUserAgent, Farm));
		}
		else if (inCaseOfExistence == InCaseOfExistence.Fail)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ExemptUserAgentsErrorOnAddingExistingItem, partialExemptUserAgent);
		}
	}

	public void Remove(string partialExemptUserAgent)
	{
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if ((SPPersistedObject)(object)GetItem(partialExemptUserAgent) == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ExemptUserAgentsErrorOnRemovingNonExistingItem, partialExemptUserAgent);
		}
		base.Remove(((SPPersistedObject)((SPPersistedObjectCollection<ExemptUserAgent>)(object)this)[partialExemptUserAgent]).Id);
	}

	internal void PopulateDefaultValues()
	{
		AddInternal("MS Search", InCaseOfExistence.Ignore);
		AddInternal("msnbot", InCaseOfExistence.Ignore);
		AddInternal("Googlebot", InCaseOfExistence.Ignore);
		AddInternal("Slurp", InCaseOfExistence.Ignore);
		AddInternal("crawler", InCaseOfExistence.Ignore);
		AddInternal("MSOffice ", InCaseOfExistence.Ignore);
	}

	private ExemptUserAgent GetItem(string partialExemptUserAgent)
	{
		return ((SPPersistedObjectCollection<ExemptUserAgent>)(object)this).GetValue<ExemptUserAgent>(ExemptUserAgent.Canonicalize(partialExemptUserAgent));
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIExemptUserAgentsType));
		val.Information.SetParameter("SPDescription", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIExemptUserAgentsDescription));
		foreach (ExemptUserAgent item in (SPPersistedObjectCollection<ExemptUserAgent>)(object)this)
		{
			((IBackupRestore)item).AddBackupObjects(val);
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
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}

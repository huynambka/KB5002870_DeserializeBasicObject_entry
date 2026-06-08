using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy;

[Guid("B77CA9E0-5122-4552-AAC6-682F55A84382")]
internal class PersistedHiddenListFullSyncWorkItems : SPPersistedObject
{
	[Persisted]
	private List<Guid> termStoresImported;

	[Persisted]
	private List<Guid> serviceAppsRestored;

	[Persisted]
	private bool newDatabase;

	[Persisted]
	private List<string> currentUpdate;

	internal List<Guid> TermStoresImported
	{
		get
		{
			return termStoresImported;
		}
		set
		{
			termStoresImported = value;
		}
	}

	internal List<Guid> ServiceAppsRestored
	{
		get
		{
			return serviceAppsRestored;
		}
		set
		{
			serviceAppsRestored = value;
		}
	}

	internal List<string> CurrentUpdate
	{
		get
		{
			return currentUpdate;
		}
		set
		{
			currentUpdate = value;
		}
	}

	internal bool NewDatabase
	{
		get
		{
			return newDatabase;
		}
		set
		{
			newDatabase = value;
		}
	}

	public PersistedHiddenListFullSyncWorkItems()
	{
	}

	internal PersistedHiddenListFullSyncWorkItems(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}

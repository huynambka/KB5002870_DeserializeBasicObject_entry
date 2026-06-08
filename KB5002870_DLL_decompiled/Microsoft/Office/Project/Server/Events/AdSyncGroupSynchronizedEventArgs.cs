using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class AdSyncGroupSynchronizedEventArgs : ResUIDToDistinguishedNamePostEventArgs
{
	private Guid _PWAGroupGuid;

	private string _PWAGroupName;

	private Guid _ADGroupGuid;

	private string _ADGroupName;

	public Guid PWAGroupGuid => _PWAGroupGuid;

	public string PWAGroupName => _PWAGroupName;

	public Guid ADGroupGuid => _ADGroupGuid;

	public string ADGroupName => _ADGroupName;

	public AdSyncGroupSynchronizedEventArgs()
	{
	}

	public AdSyncGroupSynchronizedEventArgs(Guid PWAGroupGuid, string PWAGroupName, Guid ADGroupGuid, string ADGroupName, Dictionary<Guid, string> ResUIDToDistinguishedNameLookup)
		: base(ResUIDToDistinguishedNameLookup)
	{
		_PWAGroupGuid = PWAGroupGuid;
		_PWAGroupName = PWAGroupName;
		_ADGroupGuid = ADGroupGuid;
		_ADGroupName = ADGroupName;
	}
}

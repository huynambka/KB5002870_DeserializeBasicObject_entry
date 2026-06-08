using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class AdSyncERPSynchronizedEventArgs : ResUIDToDistinguishedNamePostEventArgs
{
	private Guid _ADGroupGuid;

	private string _ADGroupName;

	public Guid ADGroupGuid => _ADGroupGuid;

	public string ADGroupName => _ADGroupName;

	public AdSyncERPSynchronizedEventArgs()
	{
	}

	public AdSyncERPSynchronizedEventArgs(Guid ADGroupGuid, string ADGroupName, Dictionary<Guid, string> ResUIDToDistinguishedNameLookup)
		: base(ResUIDToDistinguishedNameLookup)
	{
		_ADGroupGuid = ADGroupGuid;
		_ADGroupName = ADGroupName;
	}
}

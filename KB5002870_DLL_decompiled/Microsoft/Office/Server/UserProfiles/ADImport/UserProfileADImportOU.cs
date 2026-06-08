using System;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal sealed class UserProfileADImportOU
{
	[Flags]
	public enum AttributeSyncState
	{
		None = 0,
		ObjectIDInSync = 2,
		ObjectIDSyncFailed = 1,
		ObjectIDSyncRequired = 8,
		PDLInSync = 0x20,
		PDLSyncFailed = 0x10,
		SyncError = 4
	}

	internal AttributeSyncState AttributeSyncStatus
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool FilterOutUnlicensed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping Mapping
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool NeedsFullImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string OU
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal UserProfileADImportOU(Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping mapping, string ou, bool filterOutUnlicensed, bool needsFullImport, AttributeSyncState attributeSyncStatus)
	{
	}
}

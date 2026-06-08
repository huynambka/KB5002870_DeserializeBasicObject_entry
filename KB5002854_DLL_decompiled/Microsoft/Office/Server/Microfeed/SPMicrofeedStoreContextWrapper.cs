using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.Microfeed;

internal class SPMicrofeedStoreContextWrapper : Microsoft.Office.Server.UserProfiles.ScopedRequestSingleton
{
	protected const string SingletonKeyName = "SPMicrofeedStoreContextWrapper";

	internal Microsoft.Office.Server.Microfeed.SPMicrofeedStore Store
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	protected override void Dispose(bool isDisposing)
	{
	}
}

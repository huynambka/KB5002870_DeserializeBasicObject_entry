using System;
using System.ComponentModel;

namespace Microsoft.Office.Server.UserProfiles.ManagementAgent;

[DesignerCategory("code")]
public class RetrieveProfileChangeDataDeltaCompletedEventArgs : AsyncCompletedEventArgs
{
	public ProfileChangeDataContainer Result
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal RetrieveProfileChangeDataDeltaCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
	{
	}
}

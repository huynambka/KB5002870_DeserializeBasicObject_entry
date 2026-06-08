using System;
using System.ComponentModel;

namespace Microsoft.Office.Server.UserProfiles.ManagementAgent;

[DesignerCategory("code")]
public class RetrieveProfileChangeDataFullCompletedEventArgs : AsyncCompletedEventArgs
{
	public ProfileChangeDataContainer Result
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal RetrieveProfileChangeDataFullCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
	{
	}
}

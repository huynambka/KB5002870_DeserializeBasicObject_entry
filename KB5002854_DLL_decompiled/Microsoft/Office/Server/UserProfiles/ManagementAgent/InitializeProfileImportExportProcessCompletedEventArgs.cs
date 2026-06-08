using System;
using System.ComponentModel;

namespace Microsoft.Office.Server.UserProfiles.ManagementAgent;

[DesignerCategory("code")]
public class InitializeProfileImportExportProcessCompletedEventArgs : AsyncCompletedEventArgs
{
	public long Result
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal InitializeProfileImportExportProcessCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
	{
	}
}

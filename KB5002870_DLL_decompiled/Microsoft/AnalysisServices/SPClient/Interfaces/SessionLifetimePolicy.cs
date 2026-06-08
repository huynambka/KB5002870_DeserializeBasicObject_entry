using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.SPClient.Interfaces;

[ComVisible(false)]
[Flags]
public enum SessionLifetimePolicy
{
	None = 0,
	CloseSessionOnDispose = 1,
	KeepActiveSessionAlive = 2,
	VersionCheckOnSave = 4
}

using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("148BD52B-A2AB-11CE-B11F-00AA00530503")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ITaskTrigger
{
	void SetTrigger([In][MarshalAs(UnmanagedType.Struct)][Out] ref TaskTrigger Trigger);

	void GetTrigger([In][MarshalAs(UnmanagedType.Struct)][Out] ref TaskTrigger Trigger);

	void GetTriggerString(out IntPtr TriggerString);
}

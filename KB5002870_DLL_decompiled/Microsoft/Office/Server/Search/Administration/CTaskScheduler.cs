using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration;

[ClassInterface(ClassInterfaceType.None)]
[ComImport]
[Guid("148BD52A-A2AB-11CE-B11F-00AA00530503")]
internal class CTaskScheduler : ITaskScheduler
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	extern void ITaskScheduler.SetTargetComputer([In][MarshalAs(UnmanagedType.LPWStr)] string Computer);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	extern void ITaskScheduler.GetTargetComputer(out IntPtr Computer);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	extern void ITaskScheduler.Enum([MarshalAs(UnmanagedType.Interface)] out IEnumWorkItems EnumWorkItems);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	extern void ITaskScheduler.Activate([In][MarshalAs(UnmanagedType.LPWStr)] string Name, [In] ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object obj);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	extern void ITaskScheduler.Delete([In][MarshalAs(UnmanagedType.LPWStr)] string Name);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	extern void ITaskScheduler.NewWorkItem([In][MarshalAs(UnmanagedType.LPWStr)] string TaskName, [In] ref Guid rclsid, [In] ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object obj);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	extern void ITaskScheduler.AddWorkItem([In][MarshalAs(UnmanagedType.LPWStr)] string TaskName, [In][MarshalAs(UnmanagedType.Interface)] ITask WorkItem);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	extern void ITaskScheduler.IsOfType([In][MarshalAs(UnmanagedType.LPWStr)] string TaskName, [In] ref Guid riid);
}

using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("ACDE3790-DB71-44DB-969D-61233ED81DB0")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IRemoteProxyAssembly
{
	[return: MarshalAs(UnmanagedType.IUnknown)]
	object CreateProxyActivityInstance([In][MarshalAs(UnmanagedType.LPWStr)] string typeName, [In][MarshalAs(UnmanagedType.Bool)] bool ignoreCase, [In][MarshalAs(UnmanagedType.LPWStr)] string xoml);

	[return: MarshalAs(UnmanagedType.IUnknown)]
	object CreateProxyControlInstance([In][MarshalAs(UnmanagedType.LPWStr)] string typeName, [In][MarshalAs(UnmanagedType.Bool)] bool ignoreCase);

	[return: MarshalAs(UnmanagedType.IUnknown)]
	Assembly GetAssembly();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetLocalPath();

	[return: MarshalAs(UnmanagedType.IUnknown)]
	Type GetProxyType([In][MarshalAs(UnmanagedType.LPWStr)] string typeName, [In][MarshalAs(UnmanagedType.Bool)] bool ignoreCase);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool HasProxyType([In][MarshalAs(UnmanagedType.LPWStr)] string typeName, [In][MarshalAs(UnmanagedType.Bool)] bool ignoreCase);
}

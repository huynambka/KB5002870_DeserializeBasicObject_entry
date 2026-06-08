using System;
using System.Globalization;
using System.Resources;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("D83314D8-DAE6-44EA-8C28-48DA9745AB2A")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IDesignTimeResourceService
{
	void Initialize([In][MarshalAs(UnmanagedType.Interface)] IGlobalResourceFileProvider provider);

	void Dispose();

	[return: MarshalAs(UnmanagedType.Interface)]
	IResourceReader GetResourceReader([In][MarshalAs(UnmanagedType.LPWStr)] string classKey, [In][MarshalAs(UnmanagedType.IUnknown)] CultureInfo info);

	[return: MarshalAs(UnmanagedType.Interface)]
	IResourceWriter GetResourceWriter([In][MarshalAs(UnmanagedType.LPWStr)] string classKey, [In][MarshalAs(UnmanagedType.IUnknown)] CultureInfo info);

	DateTime GetResourceDateTime(string classKey, CultureInfo info);
}

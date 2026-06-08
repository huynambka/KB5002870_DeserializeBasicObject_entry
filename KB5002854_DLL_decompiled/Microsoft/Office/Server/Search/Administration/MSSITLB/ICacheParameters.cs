using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("C73106C3-AC80-11D1-8DF3-00C04FB6EF4F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ICacheParameters
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetMaxInMemoryEntries([In] uint cEntries);
}

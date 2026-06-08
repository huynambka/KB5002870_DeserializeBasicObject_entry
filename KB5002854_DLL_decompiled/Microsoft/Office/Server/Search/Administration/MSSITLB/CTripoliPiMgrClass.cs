using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ClassInterface(ClassInterfaceType.None)]
[ComImport]
[Guid("0FF1CE16-002A-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FCanCreate)]
public class CTripoliPiMgrClass : IFTEPluginManager, CTripoliPiMgr
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void CreateFTEPluginInstance([In][MarshalAs(UnmanagedType.LPWStr)] string pwszProjectName, [In][MarshalAs(UnmanagedType.LPWStr)] string pwszProjectDirectory, [MarshalAs(UnmanagedType.Interface)] out IFTEPlugin ppGatherDataSink);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void InitializeFTE([In] int lComponentID, [In][MarshalAs(UnmanagedType.LPWStr)] string pwszAppName, [In][MarshalAs(UnmanagedType.LPWStr)] string pwszAppDir);
}

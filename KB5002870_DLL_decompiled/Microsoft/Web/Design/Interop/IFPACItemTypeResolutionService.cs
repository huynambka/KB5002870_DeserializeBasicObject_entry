using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("8F82E32C-14FA-4F48-AE77-DE4729880739")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFPACItemTypeResolutionService
{
	void SetSite([In][MarshalAs(UnmanagedType.Interface)] object punkVsItemTypeResolutionSite);

	void InitializeReferences([In][MarshalAs(UnmanagedType.Interface)] object punkCompilerParameters);

	void ReferenceAdded([In][MarshalAs(UnmanagedType.BStr)] string strReference);

	void ReferenceRemoved([In][MarshalAs(UnmanagedType.BStr)] string strReference);

	void ReferenceChanged([In][MarshalAs(UnmanagedType.BStr)] string strReference);

	void Reset();

	void SetRemoteAuthoringService([In][MarshalAs(UnmanagedType.IUnknown)] object service);
}

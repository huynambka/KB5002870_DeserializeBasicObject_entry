using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("90DE691C-72B8-4632-948D-1607A4542ACD")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebIntrinsicElementDesigner
{
	void Destroy();
}

using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(false)]
internal class DFWPFORMEDITMODE
{
	public const int DEFAULT = 0;

	public const int EDITENABLED = 1;

	public const int DELETEENABLED = 2;

	public const int INSERTENABLED = 4;
}

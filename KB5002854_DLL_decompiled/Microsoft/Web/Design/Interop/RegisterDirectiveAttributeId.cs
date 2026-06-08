using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(false)]
internal class RegisterDirectiveAttributeId
{
	public const int TAGPREFIX = 4096;

	public const int NAMESPACE = 4097;

	public const int ASSEMBLY = 4098;

	public const int TAGNAME = 4099;

	public const int SRC = 4100;

	private RegisterDirectiveAttributeId()
	{
	}
}

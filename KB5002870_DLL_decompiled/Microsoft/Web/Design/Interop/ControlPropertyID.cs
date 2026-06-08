using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(false)]
internal class ControlPropertyID
{
	public const int PROPID_BACKCOLOR = 4096;

	public const int PROPID_FORECOLOR = 4097;

	public const int PROPID_FONTBOLD = 4098;

	public const int PROPID_FONTITALIC = 4099;

	public const int PROPID_FONTUNDERLINE = 4100;

	public const int PROPID_FONTNAME = 4101;

	public const int PROPID_FONTSIZE = 4102;

	private ControlPropertyID()
	{
	}
}

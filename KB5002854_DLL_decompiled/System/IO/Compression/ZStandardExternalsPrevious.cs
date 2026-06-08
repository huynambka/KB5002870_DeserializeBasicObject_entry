using System.Security;

namespace System.IO.Compression;

[SuppressUnmanagedCodeSecurity]
internal sealed class ZStandardExternalsPrevious : ZStandardExternals
{
	private static ZStandardExternalsPrevious _this = new ZStandardExternalsPrevious();

	internal override string ZstandardLibraryName
	{
		get
		{
			return "libzstd_old";
		}
		set
		{
			ZstandardLibraryName = value;
		}
	}

	public static ZStandardExternalsPrevious Instance => _this;

	private ZStandardExternalsPrevious()
	{
	}
}

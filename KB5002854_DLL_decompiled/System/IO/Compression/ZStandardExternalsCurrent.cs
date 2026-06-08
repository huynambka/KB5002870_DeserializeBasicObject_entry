using System.Security;

namespace System.IO.Compression;

[SuppressUnmanagedCodeSecurity]
internal sealed class ZStandardExternalsCurrent : ZStandardExternals
{
	private static ZStandardExternalsCurrent _this = new ZStandardExternalsCurrent();

	internal override string ZstandardLibraryName
	{
		get
		{
			return "libzstd";
		}
		set
		{
			ZstandardLibraryName = value;
		}
	}

	public static ZStandardExternalsCurrent Instance => _this;

	private ZStandardExternalsCurrent()
	{
	}
}

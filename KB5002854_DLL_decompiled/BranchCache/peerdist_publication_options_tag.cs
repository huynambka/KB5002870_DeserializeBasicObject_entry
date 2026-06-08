using System.Runtime.InteropServices;

namespace BranchCache;

[StructLayout(LayoutKind.Sequential)]
internal class peerdist_publication_options_tag
{
	public int dwVersion;

	public int dwFlags;
}

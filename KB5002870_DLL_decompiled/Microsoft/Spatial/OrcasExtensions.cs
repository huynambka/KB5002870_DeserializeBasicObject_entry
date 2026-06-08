using System.Text;

namespace Microsoft.Spatial;

internal static class OrcasExtensions
{
	internal static void Clear(this StringBuilder builder)
	{
		builder.Length = 0;
		builder.Capacity = 0;
	}
}

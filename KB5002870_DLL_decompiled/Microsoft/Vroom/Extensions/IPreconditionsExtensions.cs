using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Extensions;

internal static class IPreconditionsExtensions
{
	public static string GetIfMatchETag(this IPreconditions preconditions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)preconditions, "preconditions");
		if (preconditions.IfMatch != null && !string.IsNullOrEmpty(preconditions.IfMatch.Tag))
		{
			if (!preconditions.IfMatch.Tag.StartsWith("\"{"))
			{
				return null;
			}
			return preconditions.IfMatch.Tag;
		}
		return null;
	}
}

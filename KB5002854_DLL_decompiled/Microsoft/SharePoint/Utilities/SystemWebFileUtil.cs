using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal class SystemWebFileUtil
{
	private static readonly char[] s_invalidPathChars = Path.GetInvalidPathChars();

	private static int _maxPathLength = 259;

	internal static bool IsSuspiciousPhysicalPath(string physicalPath)
	{
		if (!IsSuspiciousPhysicalPath(physicalPath, out var pathTooLong))
		{
			return false;
		}
		if (!pathTooLong)
		{
			return true;
		}
		if (physicalPath.IndexOf('/') >= 0)
		{
			return true;
		}
		string text = "\\..";
		int num = physicalPath.IndexOf(text, StringComparison.Ordinal);
		if (num >= 0 && (physicalPath.Length == num + text.Length || physicalPath[num + text.Length] == '\\'))
		{
			return true;
		}
		for (int num2 = physicalPath.LastIndexOf('\\'); num2 >= 0; num2 = physicalPath.LastIndexOf('\\', num2 - 1))
		{
			string physicalPath2 = physicalPath.Substring(0, num2);
			if (!IsSuspiciousPhysicalPath(physicalPath2, out pathTooLong))
			{
				return false;
			}
			if (!pathTooLong)
			{
				return true;
			}
		}
		return true;
	}

	internal static bool IsSuspiciousPhysicalPath(string physicalPath, out bool pathTooLong)
	{
		if (physicalPath != null && (physicalPath.Length > _maxPathLength || physicalPath.IndexOfAny(s_invalidPathChars) != -1 || (physicalPath.Length > 0 && physicalPath[0] == ':') || (physicalPath.Length > 2 && physicalPath.IndexOf(':', 2) > 0)))
		{
			pathTooLong = true;
			return true;
		}
		bool result;
		try
		{
			result = !string.IsNullOrEmpty(physicalPath) && string.Compare(physicalPath, Path.GetFullPath(physicalPath), StringComparison.OrdinalIgnoreCase) != 0;
			pathTooLong = false;
		}
		catch (PathTooLongException)
		{
			result = true;
			pathTooLong = true;
		}
		catch (NotSupportedException)
		{
			result = true;
			pathTooLong = true;
		}
		catch (ArgumentException)
		{
			result = true;
			pathTooLong = true;
		}
		return result;
	}
}

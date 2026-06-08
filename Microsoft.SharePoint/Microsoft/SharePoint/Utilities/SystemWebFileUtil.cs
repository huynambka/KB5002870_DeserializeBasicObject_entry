using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021BD RID: 8637
	internal class SystemWebFileUtil
	{
		// Token: 0x0601536B RID: 86891 RVA: 0x008290E8 File Offset: 0x008272E8
		internal static bool IsSuspiciousPhysicalPath(string physicalPath)
		{
			bool flag;
			if (!SystemWebFileUtil.IsSuspiciousPhysicalPath(physicalPath, out flag))
			{
				return false;
			}
			if (!flag)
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
			for (int i = physicalPath.LastIndexOf('\\'); i >= 0; i = physicalPath.LastIndexOf('\\', i - 1))
			{
				string text2 = physicalPath.Substring(0, i);
				if (!SystemWebFileUtil.IsSuspiciousPhysicalPath(text2, out flag))
				{
					return false;
				}
				if (!flag)
				{
					return true;
				}
			}
			return true;
		}

		// Token: 0x0601536C RID: 86892 RVA: 0x00829184 File Offset: 0x00827384
		internal static bool IsSuspiciousPhysicalPath(string physicalPath, out bool pathTooLong)
		{
			if (physicalPath != null && (physicalPath.Length > SystemWebFileUtil._maxPathLength || physicalPath.IndexOfAny(SystemWebFileUtil.s_invalidPathChars) != -1 || (physicalPath.Length > 0 && physicalPath[0] == ':') || (physicalPath.Length > 2 && physicalPath.IndexOf(':', 2) > 0)))
			{
				pathTooLong = true;
				return true;
			}
			bool flag;
			try
			{
				flag = !string.IsNullOrEmpty(physicalPath) && string.Compare(physicalPath, Path.GetFullPath(physicalPath), StringComparison.OrdinalIgnoreCase) != 0;
				pathTooLong = false;
			}
			catch (PathTooLongException)
			{
				flag = true;
				pathTooLong = true;
			}
			catch (NotSupportedException)
			{
				flag = true;
				pathTooLong = true;
			}
			catch (ArgumentException)
			{
				flag = true;
				pathTooLong = true;
			}
			return flag;
		}

		// Token: 0x0400DC5C RID: 56412
		private static readonly char[] s_invalidPathChars = Path.GetInvalidPathChars();

		// Token: 0x0400DC5D RID: 56413
		private static int _maxPathLength = 259;
	}
}

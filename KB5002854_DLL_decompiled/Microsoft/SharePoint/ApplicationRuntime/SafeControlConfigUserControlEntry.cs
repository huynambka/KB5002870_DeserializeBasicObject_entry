using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeControlConfigUserControlEntry : SafeControlConfigEntry
{
	internal const string SrcPathAttributeName = "Src";

	internal const string IncludeSubFoldersAttributeName = "IncludeSubFolders";

	private string _srcPath;

	private bool _includeSubFolders;

	private bool _includeSubFoldersAttributeSet;

	internal string SrcPath => _srcPath;

	internal bool IncludeSubFolders => _includeSubFolders;

	internal bool IncludeSubFoldersAttributeSet => _includeSubFoldersAttributeSet;

	internal SafeControlConfigUserControlEntry(string srcPath, bool includeSubFolders, bool isSafe, bool SafeForAppWeb, bool includeSubFoldersAttributeSet, bool allowRemoteDesigner, bool safeAgainstScript, bool allowPropertiesTraversal = false)
		: base(isSafe, SafeForAppWeb, allowRemoteDesigner, safeAgainstScript, allowPropertiesTraversal)
	{
		_srcPath = srcPath;
		_includeSubFolders = includeSubFolders;
		_includeSubFoldersAttributeSet = includeSubFoldersAttributeSet;
	}

	internal override SafeControlConfigEntry Clone()
	{
		return new SafeControlConfigUserControlEntry(SrcPath, IncludeSubFolders, base.IsSafe, base.SafeForAppWeb, IncludeSubFoldersAttributeSet, base.AllowRemoteDesigner, base.SafeAgainstScript, base.AllowPropertiesTraversal);
	}

	internal override void AppendConfigEntryHash(StringBuilder sb)
	{
		AppendBaseEntryHash(sb);
		sb.Append("s");
		sb.Append(_srcPath);
		sb.Append("i");
		sb.Append(_includeSubFolders ? "1" : "0");
	}

	internal static object MergeEntries(SafeControlConfigUserControlEntry entry1, SafeControlConfigUserControlEntry entry2)
	{
		SafeControlConfigUserControlEntry result = null;
		if (entry1 != null && entry2 != null && entry1.IncludeSubFolders == entry2.IncludeSubFolders && entry1.AllowRemoteDesigner == entry2.AllowRemoteDesigner && entry1.IsSafe == entry2.IsSafe && entry1.SafeForAppWeb == entry2.SafeForAppWeb && entry1.SafeAgainstScript == entry2.SafeAgainstScript && entry1.AllowPropertiesTraversal == entry2.AllowPropertiesTraversal)
		{
			result = entry1;
		}
		return result;
	}
}

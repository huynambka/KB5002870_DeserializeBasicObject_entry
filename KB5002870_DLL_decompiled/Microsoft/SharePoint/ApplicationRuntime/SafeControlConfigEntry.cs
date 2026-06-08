using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal abstract class SafeControlConfigEntry
{
	internal const string TagName = "SafeControl";

	internal const string SafeAttributeName = "Safe";

	internal const string SafeForAppWebAttributeName = "SafeForAppWeb";

	internal const string AllowRemoteDesignerAttributeName = "AllowRemoteDesigner";

	internal const string SafeAgainstScriptAttributeName = "SafeAgainstScript";

	internal const string AllowPropertiesTraversalAttributeName = "AllowPropertiesTraversal";

	private bool _isSafe;

	private bool _SafeForAppWeb;

	private bool _allowRemoteDesigner;

	private bool _safeAgainstScript;

	private bool _allowPropertiesTraversal;

	internal bool IsSafe => _isSafe;

	internal bool SafeForAppWeb => _SafeForAppWeb;

	internal bool AllowRemoteDesigner => _allowRemoteDesigner;

	internal bool SafeAgainstScript => _safeAgainstScript;

	internal bool AllowPropertiesTraversal => _allowPropertiesTraversal;

	internal SafeControlConfigEntry(bool isSafe, bool SafeForAppWeb, bool allowRemoteDesigner, bool safeAgainstScript, bool allowPropertiesTraversal = false)
	{
		_isSafe = isSafe;
		_SafeForAppWeb = SafeForAppWeb;
		_allowRemoteDesigner = allowRemoteDesigner;
		_safeAgainstScript = safeAgainstScript;
		_allowPropertiesTraversal = allowPropertiesTraversal;
	}

	internal abstract void AppendConfigEntryHash(StringBuilder sb);

	internal abstract SafeControlConfigEntry Clone();

	protected void AppendBaseEntryHash(StringBuilder sb)
	{
		sb.Append("b");
		sb.Append(IsSafe ? "1" : "0");
		sb.Append("a");
		sb.Append(AllowRemoteDesigner ? "1" : "0");
		sb.Append("c");
		sb.Append(SafeAgainstScript ? "1" : "0");
		sb.Append("d");
		sb.Append(SafeForAppWeb ? "1" : "0");
		sb.Append("e");
		sb.Append(AllowPropertiesTraversal ? "1" : "0");
	}
}

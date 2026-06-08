using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeControlConfigTypeEntry : SafeControlConfigEntry
{
	internal const string AssemblyAttributeName = "Assembly";

	internal const string NamespaceAttributeName = "Namespace";

	internal const string TypeNameAttributeName = "TypeName";

	internal const string UnsafeErrorMessageAttributeName = "UnsafeErrorMessage";

	private string _assemblyString;

	private string _namespace;

	private string _typeName;

	private string _unsafeErrorMessage;

	private string _assemblyNormalizedName;

	internal string AssemblyString => _assemblyString;

	internal string Namespace => _namespace;

	internal string TypeName => _typeName;

	internal string UnsafeErrorMessage => _unsafeErrorMessage;

	internal SafeControlConfigTypeEntry(string assemblyString, string nameSpace, string typeName, string unsafeErrorMessage, bool isSafe, bool isSafeForAppWeb, bool allowRemoteDesigner, bool safeAgainstScript, bool allowPropertiesTraversal)
		: base(isSafe, isSafeForAppWeb, allowRemoteDesigner, safeAgainstScript, allowPropertiesTraversal)
	{
		_assemblyString = assemblyString;
		_namespace = nameSpace;
		_typeName = typeName;
		_unsafeErrorMessage = unsafeErrorMessage;
	}

	internal override SafeControlConfigEntry Clone()
	{
		return new SafeControlConfigTypeEntry(AssemblyString, Namespace, TypeName, UnsafeErrorMessage, base.IsSafe, base.SafeForAppWeb, base.AllowRemoteDesigner, base.SafeAgainstScript, base.AllowPropertiesTraversal);
	}

	internal string GetAssemblyNormalizedName()
	{
		if (_assemblyNormalizedName == null)
		{
			_assemblyNormalizedName = SPAssemblyLoader.AssemblyNameFromString(_assemblyString).ToString();
		}
		return _assemblyNormalizedName;
	}

	internal override void AppendConfigEntryHash(StringBuilder sb)
	{
		AppendBaseEntryHash(sb);
		sb.Append("a");
		sb.Append(_assemblyString);
		sb.Append("n");
		sb.Append(_namespace);
		sb.Append("t");
		sb.Append(_typeName);
	}
}

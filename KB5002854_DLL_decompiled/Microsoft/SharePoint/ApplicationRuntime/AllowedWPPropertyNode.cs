namespace Microsoft.SharePoint.ApplicationRuntime;

internal class AllowedWPPropertyNode
{
	internal const string AssemblyQualifiedAttriName = "type";

	internal const string PropertyAttriName = "propertyName";

	private string m_assemblyQualifiedName;

	private string m_propertyName;

	internal string AssemblyQualifiedName => m_assemblyQualifiedName;

	internal string PropertyName => m_propertyName;

	internal AllowedWPPropertyNode(string assemblyQualifiedName, string propertyName)
	{
		m_assemblyQualifiedName = assemblyQualifiedName;
		m_propertyName = propertyName;
	}
}

namespace Microsoft.Office.Access.Services.Design;

public sealed class ObjectSourceInfo
{
	private string m_name;

	private AccessObject.DependencyType m_type;

	internal string Name => m_name;

	internal AccessObject.DependencyType Type => m_type;

	internal ObjectSourceInfo(string name, AccessObject.DependencyType type)
	{
		m_name = name;
		m_type = type;
	}
}

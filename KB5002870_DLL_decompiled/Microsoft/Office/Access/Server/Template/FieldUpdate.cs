namespace Microsoft.Office.Access.Server.Template;

internal sealed class FieldUpdate
{
	private string m_displayName;

	private string m_internalName;

	private string m_schemaXml;

	internal string DisplayName => m_displayName;

	internal string InternalName => m_internalName;

	internal string SchemaXml => m_schemaXml;

	internal FieldUpdate(string displayName, string internalName, string schemaXml)
	{
		m_displayName = displayName;
		m_internalName = internalName;
		m_schemaXml = schemaXml;
	}
}

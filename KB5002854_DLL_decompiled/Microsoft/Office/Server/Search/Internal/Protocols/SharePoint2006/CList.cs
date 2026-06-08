namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class CList
{
	public string m_strName;

	public string m_strMetadataXml;

	public sPermission3[] m_Permissions;

	public string m_strSchemaXml;

	public string m_strViewsXml;

	public void Reset()
	{
		m_strName = null;
	}
}

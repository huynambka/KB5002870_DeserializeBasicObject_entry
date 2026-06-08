namespace Microsoft.Office.Access.Server.Data.WebService;

internal class Attachment
{
	private string m_name;

	private byte[] m_data;

	internal string Name => m_name;

	internal byte[] Data => m_data;

	internal Attachment(string name, byte[] data)
	{
		m_name = name;
		m_data = data;
	}
}

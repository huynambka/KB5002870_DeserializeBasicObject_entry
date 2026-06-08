namespace Microsoft.Office.Access.Services.Design.Tables;

internal sealed class TableObjectSource
{
	private string m_name;

	internal string Name => m_name;

	internal string DisplayName => m_name;

	internal TableObjectSource(string name)
	{
		m_name = name;
	}
}

namespace Microsoft.Office.Project.Server.Data;

internal class ReadOnlySafeSqlConnectionStringBuilder
{
	private SafeSqlConnectionStringBuilder m_builder;

	public string InitialCatalog => m_builder.InitialCatalog;

	public string DataSource => m_builder.DataSource;

	public bool IntegratedSecurity => m_builder.IntegratedSecurity;

	public int ConnectTimeout => m_builder.ConnectTimeout;

	public bool AsynchronousProcessing => m_builder.AsynchronousProcessing;

	public string UserID => m_builder.UserID;

	public string Password => m_builder.Password;

	public ReadOnlySafeSqlConnectionStringBuilder(SafeSqlConnectionStringBuilder builder)
	{
		m_builder = builder;
	}
}

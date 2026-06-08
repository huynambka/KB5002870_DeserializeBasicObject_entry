using System;

namespace Microsoft.Office.Server.Metabase;

internal sealed class Metabase
{
	private static Metabase m_Local = new Metabase("localhost");

	private string m_RootServerName;

	public static Metabase Local => m_Local;

	public WebService WebService => new WebService(m_RootServerName);

	private Metabase(string serverName)
	{
		if (serverName == null)
		{
			throw new ArgumentNullException("serverName");
		}
		m_RootServerName = serverName;
	}
}

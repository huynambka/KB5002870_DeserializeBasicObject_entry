namespace Microsoft.Office.Access.Server.Application;

internal sealed class WrongEcsVersionException : ServerSession.RetryException
{
	private string m_ecsVersion;

	internal string EcsVersion => m_ecsVersion;

	internal WrongEcsVersionException(string ecsVersion, BaseServerSessionException innerException)
		: base(innerException)
	{
		m_ecsVersion = ecsVersion;
	}
}

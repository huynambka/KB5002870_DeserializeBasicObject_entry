namespace Microsoft.Office.Web.Security;

public class SandboxedProcessArgs
{
	private string m_exeName;

	private string m_exeCommandLine;

	private EnvironmentArg[] m_environmentArgs;

	public EnvironmentArg[] EnvironmentArgs
	{
		get
		{
			return m_environmentArgs;
		}
		set
		{
			m_environmentArgs = value;
		}
	}

	public string ExeCommandLine
	{
		get
		{
			return m_exeCommandLine;
		}
		set
		{
			m_exeCommandLine = value;
		}
	}

	public string ExeName
	{
		get
		{
			return m_exeName;
		}
		set
		{
			m_exeName = value;
		}
	}
}

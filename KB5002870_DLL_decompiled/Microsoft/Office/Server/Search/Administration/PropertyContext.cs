namespace Microsoft.Office.Server.Search.Administration;

internal class PropertyContext
{
	private int _iContext;

	private int _pid;

	private string _strUpdateGroup;

	public int Context => _iContext;

	public string UpdateGroup => _strUpdateGroup;

	public int Pid => _pid;

	public PropertyContext(int iContext, int pid, string strUpdateGroup)
	{
		_iContext = iContext;
		_strUpdateGroup = strUpdateGroup;
		_pid = pid;
	}
}

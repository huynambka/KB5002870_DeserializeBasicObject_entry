using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class WssWorkspaceCreatingEventArgs : PreEventArgs
{
	private Guid _projectUid;

	private Guid _wssServerUid;

	private string _wssWebAbsoluteUrl;

	private int _webTemplateLcid;

	private string _webTemplateName;

	public Guid ProjectUid => _projectUid;

	public Guid WssServerUid => _wssServerUid;

	public string WssWebAbsoluteUrl => _wssWebAbsoluteUrl;

	public int WebTemplateLcid => _webTemplateLcid;

	public string WebTemplateName => _webTemplateName;

	protected WssWorkspaceCreatingEventArgs()
	{
	}

	public WssWorkspaceCreatingEventArgs(Guid projectUid, Guid wssServerUid, string wssWebAbsoluteUrl, int webTemplateLcid, string webTemplateName)
	{
		_projectUid = projectUid;
		_wssServerUid = wssServerUid;
		_wssWebAbsoluteUrl = wssWebAbsoluteUrl;
		_webTemplateLcid = webTemplateLcid;
		_webTemplateName = webTemplateName;
	}
}

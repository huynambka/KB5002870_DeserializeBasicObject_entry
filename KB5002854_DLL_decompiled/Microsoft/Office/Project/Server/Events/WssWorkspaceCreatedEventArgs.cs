using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class WssWorkspaceCreatedEventArgs : PostEventArgs
{
	private Guid _wssServerUid;

	private string _wssWebRelativeUrl;

	private Guid _projectUid;

	private int _webTemplateLcid;

	private string _webTemplateName;

	public Guid WssServerUid => _wssServerUid;

	public string WssWebRelativeUrl => _wssWebRelativeUrl;

	public Guid ProjectUid => _projectUid;

	public int WebTemplateLcid => _webTemplateLcid;

	public string WebTemplateName => _webTemplateName;

	protected WssWorkspaceCreatedEventArgs()
	{
	}

	public WssWorkspaceCreatedEventArgs(Guid wssServerUid, string wssWebRelativeUrl, Guid projectUid, int webTemplateLcid, string webTemplateName)
	{
		_wssServerUid = wssServerUid;
		_wssWebRelativeUrl = wssWebRelativeUrl;
		_projectUid = projectUid;
		_webTemplateLcid = webTemplateLcid;
		_webTemplateName = webTemplateName;
	}
}

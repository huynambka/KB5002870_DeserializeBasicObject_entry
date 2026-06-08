using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectCreateMessage
{
	private ProjectDataSet _projectDataSet;

	private Guid _projectUid;

	private Guid _userUid;

	private string _userName;

	private bool _allowEnterpriseResources;

	private Guid _templateUid;

	public ProjectDataSet ProjectDataSet => _projectDataSet;

	public Guid projectUid => _projectUid;

	public Guid userUid => _userUid;

	public string UserName => _userName;

	public bool allowEnterpriseResources => _allowEnterpriseResources;

	public Guid TemplateUid => _templateUid;

	public ProjectCreateMessage(ProjectDataSet projectDataSet, Guid projectUid, Guid userUid, string userName)
	{
		_projectDataSet = projectDataSet;
		_projectUid = projectUid;
		_userUid = userUid;
		_userName = userName;
		_templateUid = Guid.Empty;
	}

	public ProjectCreateMessage(ProjectDataSet projectDataSet, Guid projectUid, Guid userUid, string userName, bool allowEntRes, Guid templateUid)
	{
		_projectDataSet = projectDataSet;
		_projectUid = projectUid;
		_userUid = userUid;
		_userName = userName;
		_allowEnterpriseResources = allowEntRes;
		_templateUid = templateUid;
	}
}

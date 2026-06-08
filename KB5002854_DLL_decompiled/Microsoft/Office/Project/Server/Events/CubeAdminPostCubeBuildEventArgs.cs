using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class CubeAdminPostCubeBuildEventArgs : PostEventArgs
{
	private string m_asServerName;

	private string m_asDbName;

	private Guid m_requestUID;

	public string ServerName => m_asServerName;

	public string DbName => m_asDbName;

	public Guid RequestUID => m_requestUID;

	protected CubeAdminPostCubeBuildEventArgs()
	{
	}

	public CubeAdminPostCubeBuildEventArgs(string asServerName, string asDbName, Guid requestUID)
	{
		m_asServerName = asServerName;
		m_asDbName = asDbName;
		m_requestUID = requestUID;
	}
}

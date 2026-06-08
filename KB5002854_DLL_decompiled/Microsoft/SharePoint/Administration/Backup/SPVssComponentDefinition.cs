using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPVssComponentDefinition
{
	private Guid m_id;

	private string m_name;

	private string m_path;

	private string m_desc;

	private string m_server;

	private string m_dependencyPath;

	public virtual Guid WriterId => m_id;

	public virtual string ServerName => m_server;

	public virtual string Path => m_path;

	public string ComponentName => m_name;

	public virtual string Description => m_desc;

	public virtual string DependencyPath => m_dependencyPath;

	public SPVssComponentDefinition(Guid id, string server, string path, string name, string description)
	{
		m_id = id;
		m_name = name;
		m_path = path;
		m_server = server;
		m_desc = description;
		m_dependencyPath = string.Empty;
	}

	public SPVssComponentDefinition(Guid id, string server, string path, string name, string description, string dependencyPath)
	{
		m_id = id;
		m_name = name;
		m_path = path;
		m_server = server;
		m_desc = description;
		m_dependencyPath = dependencyPath;
	}
}

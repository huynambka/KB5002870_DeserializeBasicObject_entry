using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeploymentEventArgs : EventArgs
{
	private int m_objectsProcessed;

	private int m_objectsTotal;

	private SPDeploymentStatus m_status;

	private string m_tempDirectoryPath;

	private SPImportObjectCollection m_rootObjects;

	public int ObjectsProcessed => m_objectsProcessed;

	public int ObjectsTotal => m_objectsTotal;

	public SPDeploymentStatus Status => m_status;

	public string TempDirectoryPath => m_tempDirectoryPath;

	public SPImportObjectCollection RootObjects
	{
		get
		{
			if (m_rootObjects == null)
			{
				m_rootObjects = new SPImportObjectCollection();
			}
			return m_rootObjects;
		}
	}

	public SPDeploymentEventArgs(SPDeploymentStatus status, int objectsProcessed, int objectsTotal, string tempDirectoryPath)
	{
		m_objectsTotal = objectsTotal;
		m_objectsProcessed = objectsProcessed;
		m_status = status;
		m_tempDirectoryPath = tempDirectoryPath;
	}

	public SPDeploymentEventArgs(SPDeploymentStatus status, int objectsProcessed, int objectsTotal, string tempDirectoryPath, SPImportObjectCollection rootObjects)
	{
		m_objectsTotal = objectsTotal;
		m_objectsProcessed = objectsProcessed;
		m_status = status;
		m_tempDirectoryPath = tempDirectoryPath;
		m_rootObjects = rootObjects;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRestoreEventArgs : EventArgs
{
	private SPBackupRestoreSettings m_Settings;

	private SPRestoreType m_RestoreType;

	private List<SPBackupRestoreObject> m_RestoreObjects;

	private string m_SiteUrl;

	public SPRestoreType RestoreType => m_RestoreType;

	public string SiteCollectionUrl
	{
		get
		{
			return m_SiteUrl;
		}
		internal set
		{
			m_SiteUrl = value;
		}
	}

	public ReadOnlyCollection<SPBackupRestoreObject> RestoredObjects => new ReadOnlyCollection<SPBackupRestoreObject>(m_RestoreObjects);

	public SPBackupRestoreSettings Settings => m_Settings;

	internal SPRestoreEventArgs(SPRestoreType type, SPBackupRestoreSettings settings)
	{
		m_RestoreType = type;
		m_Settings = settings;
		m_RestoreObjects = new List<SPBackupRestoreObject>();
		m_SiteUrl = string.Empty;
	}

	internal void AddItems(IDictionary list)
	{
		IDictionaryEnumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPBackupRestoreObject sPBackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
			if (sPBackupRestoreObject.IBackupRestore != null && sPBackupRestoreObject.CanRestoreIgnoreFailure)
			{
				m_RestoreObjects.Add(sPBackupRestoreObject);
			}
		}
	}
}

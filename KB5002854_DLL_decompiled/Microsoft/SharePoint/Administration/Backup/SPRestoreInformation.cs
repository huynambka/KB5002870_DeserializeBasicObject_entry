using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRestoreInformation : SPBackupRestoreInformation
{
	private bool m_HasMore;

	private bool m_ChangeIdOnRename = true;

	private bool m_Initializing = true;

	private IBackupRestore m_RestoreParent;

	private SPRestoreInformation m_RestoreParentInformation;

	public IBackupRestore ParentRestore => m_RestoreParent;

	public SPRestoreInformation ParentRestoreInformation => m_RestoreParentInformation;

	public bool Initializing
	{
		get
		{
			return m_Initializing;
		}
		internal set
		{
			m_Initializing = value;
		}
	}

	public bool HasMoreRestore => m_HasMore;

	public SPRestoreMethodType RestoreMethod => base.BackupRestore.RestoreMethod;

	public string NewName => GetParameter("SPNewName");

	public bool CanBeRenamed
	{
		get
		{
			if (!string.IsNullOrEmpty(NewName))
			{
				return !NewName.Equals(base.Self.IBackupRestore.Name);
			}
			return false;
		}
	}

	internal bool ChangeIdOnRename
	{
		get
		{
			return m_ChangeIdOnRename;
		}
		set
		{
			m_ChangeIdOnRename = value;
		}
	}

	public bool WasDifferentialBackupRequested => GetParameterAsBool("SPRequestDifferentialBackup", defaultValue: false);

	internal SPRestoreInformation(SPBackupRestore br, SPBackupRestoreObject self)
		: base(br, self)
	{
	}

	public void ChangePersistedObjectParentId(Guid parentId)
	{
		SPPersistedObject sPPersistedObject = base.Self.IBackupRestore as SPPersistedObject;
		if (sPPersistedObject != null)
		{
			sPPersistedObject.ParentId = parentId;
		}
	}

	public void Rename()
	{
		if (CanBeRenamed)
		{
			SetParameter("SPName", base.Self.IBackupRestore.Name);
			base.Self.IBackupRestore.Name = NewName;
		}
		if (!((SPRestore)base.BackupRestore).RestoreSettings.RestoreEntireFarm)
		{
			if (ChangeIdOnRename)
			{
				base.Self.IBackupRestore.Id = Guid.NewGuid();
			}
			SPPersistedObject sPPersistedObject = base.Self.IBackupRestore as SPPersistedObject;
			if (sPPersistedObject != null)
			{
				sPPersistedObject.InvalidateRowVersion();
			}
		}
	}

	internal void SetHasMoreRestore(bool value)
	{
		m_HasMore = value;
	}

	internal void SetParentRestore(IBackupRestore parent, SPRestoreInformation args)
	{
		m_RestoreParent = parent;
		m_RestoreParentInformation = args;
	}

	public void MergeSPPersistedObjectState(SPPersistedObject liveObject)
	{
		MergeSPPersistedObjectState(base.Self.Id, liveObject);
	}

	internal void MergeSPPersistedObjectState(Guid id, SPPersistedObject liveObject)
	{
		if (liveObject == null)
		{
			throw new ArgumentNullException("liveObject");
		}
		SPPersistedObject sPPersistedObject = base.Self.IBackupRestore as SPPersistedObject;
		if (!(sPPersistedObject == null))
		{
			if (liveObject.GetType().GUID != sPPersistedObject.GetType().GUID)
			{
				throw new NotSupportedException();
			}
			Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreMerging", liveObject.Id));
			string filename = ReverseFileMapping(string.Concat(id, "STATE.xml"));
			XmlDocument xmlDocument = RetrieveXml(filename);
			liveObject.SetStateXml(xmlDocument.DocumentElement.ChildNodes, isMerge: true, bResolveMissingTypes: false);
		}
	}
}

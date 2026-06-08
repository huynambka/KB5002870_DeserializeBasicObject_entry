using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CAD RID: 3245
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRestoreInformation : SPBackupRestoreInformation
	{
		// Token: 0x06008B45 RID: 35653 RVA: 0x003D6C14 File Offset: 0x003D4E14
		internal SPRestoreInformation(SPBackupRestore br, SPBackupRestoreObject self)
			: base(br, self)
		{
		}

		// Token: 0x170029B5 RID: 10677
		// (get) Token: 0x06008B46 RID: 35654 RVA: 0x003D6C2C File Offset: 0x003D4E2C
		public IBackupRestore ParentRestore
		{
			get
			{
				return this.m_RestoreParent;
			}
		}

		// Token: 0x170029B6 RID: 10678
		// (get) Token: 0x06008B47 RID: 35655 RVA: 0x003D6C34 File Offset: 0x003D4E34
		public SPRestoreInformation ParentRestoreInformation
		{
			get
			{
				return this.m_RestoreParentInformation;
			}
		}

		// Token: 0x170029B7 RID: 10679
		// (get) Token: 0x06008B48 RID: 35656 RVA: 0x003D6C3C File Offset: 0x003D4E3C
		// (set) Token: 0x06008B49 RID: 35657 RVA: 0x003D6C44 File Offset: 0x003D4E44
		public bool Initializing
		{
			get
			{
				return this.m_Initializing;
			}
			internal set
			{
				this.m_Initializing = value;
			}
		}

		// Token: 0x170029B8 RID: 10680
		// (get) Token: 0x06008B4A RID: 35658 RVA: 0x003D6C4D File Offset: 0x003D4E4D
		public bool HasMoreRestore
		{
			get
			{
				return this.m_HasMore;
			}
		}

		// Token: 0x170029B9 RID: 10681
		// (get) Token: 0x06008B4B RID: 35659 RVA: 0x003D6C55 File Offset: 0x003D4E55
		public SPRestoreMethodType RestoreMethod
		{
			get
			{
				return base.BackupRestore.RestoreMethod;
			}
		}

		// Token: 0x170029BA RID: 10682
		// (get) Token: 0x06008B4C RID: 35660 RVA: 0x003D6C62 File Offset: 0x003D4E62
		public string NewName
		{
			get
			{
				return base.GetParameter("SPNewName");
			}
		}

		// Token: 0x170029BB RID: 10683
		// (get) Token: 0x06008B4D RID: 35661 RVA: 0x003D6C6F File Offset: 0x003D4E6F
		public bool CanBeRenamed
		{
			get
			{
				return !string.IsNullOrEmpty(this.NewName) && !this.NewName.Equals(base.Self.IBackupRestore.Name);
			}
		}

		// Token: 0x170029BC RID: 10684
		// (get) Token: 0x06008B4E RID: 35662 RVA: 0x003D6C9E File Offset: 0x003D4E9E
		// (set) Token: 0x06008B4F RID: 35663 RVA: 0x003D6CA6 File Offset: 0x003D4EA6
		internal bool ChangeIdOnRename
		{
			get
			{
				return this.m_ChangeIdOnRename;
			}
			set
			{
				this.m_ChangeIdOnRename = value;
			}
		}

		// Token: 0x170029BD RID: 10685
		// (get) Token: 0x06008B50 RID: 35664 RVA: 0x003D6CAF File Offset: 0x003D4EAF
		public bool WasDifferentialBackupRequested
		{
			get
			{
				return base.GetParameterAsBool("SPRequestDifferentialBackup", false);
			}
		}

		// Token: 0x06008B51 RID: 35665 RVA: 0x003D6CC0 File Offset: 0x003D4EC0
		public void ChangePersistedObjectParentId(Guid parentId)
		{
			SPPersistedObject sppersistedObject = base.Self.IBackupRestore as SPPersistedObject;
			if (sppersistedObject != null)
			{
				sppersistedObject.ParentId = parentId;
			}
		}

		// Token: 0x06008B52 RID: 35666 RVA: 0x003D6CF0 File Offset: 0x003D4EF0
		public void Rename()
		{
			if (this.CanBeRenamed)
			{
				base.SetParameter("SPName", base.Self.IBackupRestore.Name);
				base.Self.IBackupRestore.Name = this.NewName;
			}
			if (!((SPRestore)base.BackupRestore).RestoreSettings.RestoreEntireFarm)
			{
				if (this.ChangeIdOnRename)
				{
					base.Self.IBackupRestore.Id = Guid.NewGuid();
				}
				SPPersistedObject sppersistedObject = base.Self.IBackupRestore as SPPersistedObject;
				if (sppersistedObject != null)
				{
					sppersistedObject.InvalidateRowVersion();
				}
			}
		}

		// Token: 0x06008B53 RID: 35667 RVA: 0x003D6D8A File Offset: 0x003D4F8A
		internal void SetHasMoreRestore(bool value)
		{
			this.m_HasMore = value;
		}

		// Token: 0x06008B54 RID: 35668 RVA: 0x003D6D93 File Offset: 0x003D4F93
		internal void SetParentRestore(IBackupRestore parent, SPRestoreInformation args)
		{
			this.m_RestoreParent = parent;
			this.m_RestoreParentInformation = args;
		}

		// Token: 0x06008B55 RID: 35669 RVA: 0x003D6DA3 File Offset: 0x003D4FA3
		public void MergeSPPersistedObjectState(SPPersistedObject liveObject)
		{
			this.MergeSPPersistedObjectState(base.Self.Id, liveObject);
		}

		// Token: 0x06008B56 RID: 35670 RVA: 0x003D6DB8 File Offset: 0x003D4FB8
		internal void MergeSPPersistedObjectState(Guid id, SPPersistedObject liveObject)
		{
			if (liveObject == null)
			{
				throw new ArgumentNullException("liveObject");
			}
			SPPersistedObject sppersistedObject = base.Self.IBackupRestore as SPPersistedObject;
			if (sppersistedObject == null)
			{
				return;
			}
			if (liveObject.GetType().GUID != sppersistedObject.GetType().GUID)
			{
				throw new NotSupportedException();
			}
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreMerging", new object[] { liveObject.Id }));
			string text = base.ReverseFileMapping(id + "STATE.xml");
			XmlDocument xmlDocument = base.RetrieveXml(text);
			liveObject.SetStateXml(xmlDocument.DocumentElement.ChildNodes, true, false);
		}

		// Token: 0x04004E2E RID: 20014
		private bool m_HasMore;

		// Token: 0x04004E2F RID: 20015
		private bool m_ChangeIdOnRename = true;

		// Token: 0x04004E30 RID: 20016
		private bool m_Initializing = true;

		// Token: 0x04004E31 RID: 20017
		private IBackupRestore m_RestoreParent;

		// Token: 0x04004E32 RID: 20018
		private SPRestoreInformation m_RestoreParentInformation;
	}
}

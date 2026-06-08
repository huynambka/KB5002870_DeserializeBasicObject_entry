using System;
using System.IO;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A04 RID: 2564
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSolutionCollection : SPPersistedChildCollection<SPSolution>, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x06006B72 RID: 27506 RVA: 0x0032A390 File Offset: 0x00328590
		public SPSolutionCollection()
			: base(SPFarm.Local)
		{
		}

		// Token: 0x06006B73 RID: 27507 RVA: 0x0032A3DC File Offset: 0x003285DC
		internal SPSolutionCollection(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006B74 RID: 27508 RVA: 0x0032A424 File Offset: 0x00328624
		private bool ValidateName(string name)
		{
			if (name[0] == '-')
			{
				return false;
			}
			if (name.Length > SPConstants.PersistedObjectNameMaxLength)
			{
				throw new SPException(SPResource.GetString("NameTooLong", new object[]
				{
					name,
					SPConstants.PersistedObjectNameMaxLength
				}));
			}
			Regex regex = new Regex("[\\\\/\\*\\?\"<>|]");
			return !regex.Match(name).Success;
		}

		// Token: 0x06006B75 RID: 27509 RVA: 0x0032A48E File Offset: 0x0032868E
		public SPSolution Add(string path, uint lcid)
		{
			return this.Add(path, Path.GetFileName(path), lcid);
		}

		// Token: 0x06006B76 RID: 27510 RVA: 0x0032A49E File Offset: 0x0032869E
		internal SPSolution Add(string path, string name, uint lcid)
		{
			return this.Add(path, name, lcid, false);
		}

		// Token: 0x06006B77 RID: 27511 RVA: 0x0032A4AC File Offset: 0x003286AC
		internal SPSolution Add(string path, string name, uint lcid, bool isRestore)
		{
			bool flag = false;
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (!File.Exists(path))
			{
				throw new FileNotFoundException(SPResource.GetString("SolutionFileNotFound", new object[] { path }));
			}
			if (string.IsNullOrEmpty(name))
			{
				name = Path.GetFileName(path);
			}
			name = name.ToLowerInvariant();
			if (!this.ValidateName(name))
			{
				throw new ArgumentException(SPResource.GetString("InvalidArg", new object[] { path }));
			}
			string text = Path.GetExtension(name).ToUpperInvariant();
			bool flag2 = false;
			foreach (string text2 in this.allowedExtensions)
			{
				if (text.Equals(text2))
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				throw new SPException(SPResource.GetString("SolutionExtensionNotAllowed", new object[] { name }));
			}
			if (!isRestore)
			{
				SPSolution.EnsureSolutionOperationPermission();
			}
			SPFarmSolutionPackage spfarmSolutionPackage = SPSolutionLanguagePack.CreateSolutionPackageFromFile(path, name);
			SPSolution spsolution;
			try
			{
				if (spfarmSolutionPackage.WebPartPackage)
				{
					spsolution = this[name];
				}
				else
				{
					spsolution = base[spfarmSolutionPackage.SolutionId];
				}
				if (spsolution == null)
				{
					SPFarm spfarm = (SPFarm)base.Parent;
					if (spfarmSolutionPackage.WebPartPackage)
					{
						spsolution = new SPSolution(name, spfarm);
					}
					else
					{
						spsolution = new SPSolution(name, spfarm, spfarmSolutionPackage.SolutionId);
					}
					base.Add(spsolution);
					flag = true;
				}
				try
				{
					spsolution.AddLanguagePack(spfarmSolutionPackage, path, lcid, name, isRestore);
				}
				catch (Exception)
				{
					if (flag)
					{
						spsolution.Delete();
					}
					throw;
				}
			}
			finally
			{
				SPSolutionLanguagePack.DeleteTempDir(spfarmSolutionPackage.CabFileLocation);
			}
			return spsolution;
		}

		// Token: 0x06006B78 RID: 27512 RVA: 0x0032A658 File Offset: 0x00328858
		public SPSolution Add(string path)
		{
			return this.Add(path, 0U);
		}

		// Token: 0x06006B79 RID: 27513 RVA: 0x0032A662 File Offset: 0x00328862
		public override SPSolution Add(SPSolution solution)
		{
			throw new InvalidOperationException(SPResource.GetString("SolutionCollAddNotSupported", new object[0]));
		}

		// Token: 0x06006B7A RID: 27514 RVA: 0x0032A679 File Offset: 0x00328879
		public void Remove(string name)
		{
			this.Remove(name, 0U);
		}

		// Token: 0x06006B7B RID: 27515 RVA: 0x0032A684 File Offset: 0x00328884
		public void Remove(string name, uint lcid)
		{
			SPSolution spsolution = this[name];
			if (spsolution == null)
			{
				throw new ArgumentException(SPResource.GetString("SolutionNotInStore", new object[] { name }));
			}
			spsolution.RemoveLanguagePack(lcid);
			if (spsolution.LanguagePacks.Count == 0)
			{
				spsolution.Delete();
			}
		}

		// Token: 0x06006B7C RID: 27516 RVA: 0x0032A6D8 File Offset: 0x003288D8
		public override void Remove(Guid id)
		{
			SPSolution spsolution = base[id];
			this.Remove(spsolution.Name);
		}

		// Token: 0x17001E77 RID: 7799
		// (get) Token: 0x06006B7D RID: 27517 RVA: 0x0032A6F9 File Offset: 0x003288F9
		bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001E78 RID: 7800
		// (get) Token: 0x06006B7E RID: 27518 RVA: 0x0032A6FC File Offset: 0x003288FC
		// (set) Token: 0x06006B7F RID: 27519 RVA: 0x0032A70E File Offset: 0x0032890E
		string IBackupRestore.Name
		{
			get
			{
				return SPResource.GetString("BackupSolutionCollectionName", new object[0]);
			}
			set
			{
			}
		}

		// Token: 0x17001E79 RID: 7801
		// (get) Token: 0x06006B80 RID: 27520 RVA: 0x0032A710 File Offset: 0x00328910
		// (set) Token: 0x06006B81 RID: 27521 RVA: 0x0032A718 File Offset: 0x00328918
		Guid IBackupRestore.Id
		{
			get
			{
				return this.m_BackupId;
			}
			set
			{
				this.m_BackupId = value;
			}
		}

		// Token: 0x17001E7A RID: 7802
		// (get) Token: 0x06006B82 RID: 27522 RVA: 0x0032A721 File Offset: 0x00328921
		ulong IBackupRestore.DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17001E7B RID: 7803
		// (get) Token: 0x06006B83 RID: 27523 RVA: 0x0032A725 File Offset: 0x00328925
		// (set) Token: 0x06006B84 RID: 27524 RVA: 0x0032A728 File Offset: 0x00328928
		bool IBackupRestore.CanSelectForBackup
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17001E7C RID: 7804
		// (get) Token: 0x06006B85 RID: 27525 RVA: 0x0032A72A File Offset: 0x0032892A
		bool IBackupRestore.CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001E7D RID: 7805
		// (get) Token: 0x06006B86 RID: 27526 RVA: 0x0032A72D File Offset: 0x0032892D
		// (set) Token: 0x06006B87 RID: 27527 RVA: 0x0032A730 File Offset: 0x00328930
		bool IBackupRestore.CanSelectForRestore
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x06006B88 RID: 27528 RVA: 0x0032A732 File Offset: 0x00328932
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06006B89 RID: 27529 RVA: 0x0032A735 File Offset: 0x00328935
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06006B8A RID: 27530 RVA: 0x0032A746 File Offset: 0x00328946
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06006B8B RID: 27531 RVA: 0x0032A75F File Offset: 0x0032895F
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006B8C RID: 27532 RVA: 0x0032A778 File Offset: 0x00328978
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06006B8D RID: 27533 RVA: 0x0032A77C File Offset: 0x0032897C
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 50;
			return flag;
		}

		// Token: 0x06006B8E RID: 27534 RVA: 0x0032A7A2 File Offset: 0x003289A2
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006B8F RID: 27535 RVA: 0x0032A7BC File Offset: 0x003289BC
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (base.Count == 0)
			{
				return;
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("BackupSolutionCollectionDescription", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("BackupSolutionCollectionTypeName", new object[0]));
			foreach (SPSolution spsolution in this)
			{
				((IBackupRestore)spsolution).AddBackupObjects(spbackupRestoreObject);
			}
		}

		// Token: 0x04003F56 RID: 16214
		private Guid m_BackupId = Guid.NewGuid();

		// Token: 0x04003F57 RID: 16215
		private string[] allowedExtensions = new string[] { ".CAB", ".WSP", ".WPP" };
	}
}

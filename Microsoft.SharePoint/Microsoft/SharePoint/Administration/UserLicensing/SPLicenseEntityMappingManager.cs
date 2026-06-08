using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.UserLicensing
{
	// Token: 0x02000926 RID: 2342
	[Guid("EDB4B5F7-7680-4dd2-951E-0F7E5843F47F")]
	internal sealed class SPLicenseEntityMappingManager : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x17001B6C RID: 7020
		// (get) Token: 0x06006148 RID: 24904 RVA: 0x002DF178 File Offset: 0x002DD378
		internal List<string> Licenses
		{
			get
			{
				return this.m_licenses;
			}
		}

		// Token: 0x06006149 RID: 24905 RVA: 0x002DF180 File Offset: 0x002DD380
		internal void FixupLicenseName(ref string licenseName)
		{
			if (!string.IsNullOrEmpty(licenseName))
			{
				foreach (string text in this.m_licenses)
				{
					if (text.Equals(licenseName, StringComparison.OrdinalIgnoreCase))
					{
						licenseName = text;
					}
				}
			}
		}

		// Token: 0x17001B6D RID: 7021
		// (get) Token: 0x0600614A RID: 24906 RVA: 0x002DF31C File Offset: 0x002DD51C
		internal IEnumerable<KeyValuePair<string, UserLicenseInfo>> UserLicenseInformation
		{
			get
			{
				int count = this.m_licenses.Count;
				for (int index = 0; index < count; index++)
				{
					yield return new KeyValuePair<string, UserLicenseInfo>(this.m_licenses[index], this.m_licenseInfos[index]);
				}
				yield break;
			}
		}

		// Token: 0x17001B6E RID: 7022
		// (get) Token: 0x0600614B RID: 24907 RVA: 0x002DF339 File Offset: 0x002DD539
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPLicenseEntityMappingManagerName", new object[0]);
			}
		}

		// Token: 0x0600614C RID: 24908 RVA: 0x002DF34B File Offset: 0x002DD54B
		public SPLicenseEntityMappingManager()
		{
		}

		// Token: 0x0600614D RID: 24909 RVA: 0x002DF353 File Offset: 0x002DD553
		internal SPLicenseEntityMappingManager(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
		}

		// Token: 0x0600614E RID: 24910 RVA: 0x002DF361 File Offset: 0x002DD561
		internal SPLicenseEntityMappingManager(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x0600614F RID: 24911 RVA: 0x002DF36C File Offset: 0x002DD56C
		internal List<Guid> GetAssociatedIds(List<string> licenseNames)
		{
			List<Guid> list = new List<Guid>();
			foreach (string text in licenseNames)
			{
				if (this.m_licenses.Contains(text))
				{
					list.Add(this.m_licenseInfos[this.m_licenses.IndexOf(text)].Id);
				}
			}
			return list;
		}

		// Token: 0x06006150 RID: 24912 RVA: 0x002DF3EC File Offset: 0x002DD5EC
		private void SetMappings()
		{
			this.m_licenses = new List<string>();
			this.m_licenseInfos = new List<UserLicenseInfo>();
			Dictionary<string, UserLicenseInfo> licenses = Microsoft.SharePoint.Administration.UserLicensing.Licenses.GetLicenses();
			foreach (KeyValuePair<string, UserLicenseInfo> keyValuePair in licenses)
			{
				this.m_licenses.Add(keyValuePair.Key);
				this.m_licenseInfos.Add(keyValuePair.Value);
			}
			this.m_entityToLicenseMap = this.ReverseMappings(licenses);
		}

		// Token: 0x06006151 RID: 24913 RVA: 0x002DF480 File Offset: 0x002DD680
		private Dictionary<string, int[]> ReverseMappings(Dictionary<string, UserLicenseInfo> defaultLicenses)
		{
			Dictionary<string, int[]> dictionary = new Dictionary<string, int[]>();
			int num = 0;
			int num2 = (int)Math.Ceiling((double)defaultLicenses.Count / 4.0);
			foreach (KeyValuePair<string, UserLicenseInfo> keyValuePair in defaultLicenses)
			{
				string[] entities = keyValuePair.Value.Entities;
				foreach (string text in entities)
				{
					int[] array2;
					if (dictionary.TryGetValue(text, out array2))
					{
						BitArray bitArray = new BitArray(array2);
						bitArray[num] = true;
						bitArray.CopyTo(array2, 0);
						dictionary[text] = array2;
					}
					else
					{
						array2 = new int[num2];
						BitArray bitArray2 = new BitArray(this.m_licenses.Count, false);
						bitArray2.Set(num, true);
						bitArray2.CopyTo(array2, 0);
						dictionary.Add(text, array2);
					}
				}
				num++;
			}
			return dictionary;
		}

		// Token: 0x06006152 RID: 24914 RVA: 0x002DF590 File Offset: 0x002DD790
		internal static SPLicenseEntityMappingManager EnsureDefaultSettings(SPPersistedObject parent)
		{
			SPLicenseEntityMappingManager splicenseEntityMappingManager = new SPLicenseEntityMappingManager(parent);
			splicenseEntityMappingManager.SetMappings();
			return splicenseEntityMappingManager;
		}

		// Token: 0x06006153 RID: 24915 RVA: 0x002DF5AC File Offset: 0x002DD7AC
		internal bool IsUserLicensedForEntity(List<string> userLicenses, string entity)
		{
			int[] array;
			if (this.m_entityToLicenseMap.TryGetValue(entity, out array))
			{
				BitArray bitArray = new BitArray(array);
				foreach (string text in userLicenses)
				{
					int num = this.m_licenses.IndexOf(text);
					if (num >= 0 && bitArray[num])
					{
						ULS.SendTraceTag(1353871U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "User has the license for entity {0}", new object[] { entity });
						return true;
					}
				}
				ULS.SendTraceTag(1353872U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User does not have the license for entity {0}", new object[] { entity });
				return false;
			}
			ULS.SendTraceTag(1353873U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not find entity {0}", new object[] { entity });
			return true;
		}

		// Token: 0x17001B6F RID: 7023
		// (get) Token: 0x06006154 RID: 24916 RVA: 0x002DF6A4 File Offset: 0x002DD8A4
		public bool CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001B70 RID: 7024
		// (get) Token: 0x06006155 RID: 24917 RVA: 0x002DF6A7 File Offset: 0x002DD8A7
		// (set) Token: 0x06006156 RID: 24918 RVA: 0x002DF6AA File Offset: 0x002DD8AA
		public bool CanSelectForBackup
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17001B71 RID: 7025
		// (get) Token: 0x06006157 RID: 24919 RVA: 0x002DF6AC File Offset: 0x002DD8AC
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17001B72 RID: 7026
		// (get) Token: 0x06006158 RID: 24920 RVA: 0x002DF6B0 File Offset: 0x002DD8B0
		// (set) Token: 0x06006159 RID: 24921 RVA: 0x002DF6B3 File Offset: 0x002DD8B3
		public bool CanSelectForRestore
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17001B73 RID: 7027
		// (get) Token: 0x0600615A RID: 24922 RVA: 0x002DF6B5 File Offset: 0x002DD8B5
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600615B RID: 24923 RVA: 0x002DF6B8 File Offset: 0x002DD8B8
		public bool OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x0600615C RID: 24924 RVA: 0x002DF6BB File Offset: 0x002DD8BB
		public bool OnPrepareBackup(object sender, SPBackupInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.SetParameter("SPName", this.Name);
			return true;
		}

		// Token: 0x0600615D RID: 24925 RVA: 0x002DF6DD File Offset: 0x002DD8DD
		public bool OnBackup(object sender, SPBackupInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.CurrentProgress = 50;
			return true;
		}

		// Token: 0x0600615E RID: 24926 RVA: 0x002DF6F6 File Offset: 0x002DD8F6
		public bool OnBackupComplete(object sender, SPBackupInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.CurrentProgress = 100;
			return true;
		}

		// Token: 0x0600615F RID: 24927 RVA: 0x002DF710 File Offset: 0x002DD910
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SPLicenseEntityMappingManagerType", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SPLicenseEntityMappingManagerDescription", new object[0]));
		}

		// Token: 0x06006160 RID: 24928 RVA: 0x002DF773 File Offset: 0x002DD973
		public bool OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06006161 RID: 24929 RVA: 0x002DF776 File Offset: 0x002DD976
		public bool OnRestore(object sender, SPRestoreInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06006162 RID: 24930 RVA: 0x002DF790 File Offset: 0x002DD990
		public bool OnPostRestore(object sender, SPRestoreInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			SPLicenseEntityMappingManager splicenseEntityMappingManager = null;
			if (args.Parent != null)
			{
				SPFarm spfarm = args.Parent.IBackupRestore as SPFarm;
				if (spfarm != null)
				{
					splicenseEntityMappingManager = spfarm.UserLicensableEntityMappingManager;
				}
			}
			if (splicenseEntityMappingManager != null)
			{
				splicenseEntityMappingManager.m_licenses = this.m_licenses;
				splicenseEntityMappingManager.m_licenseInfos = this.m_licenseInfos;
				splicenseEntityMappingManager.m_entityToLicenseMap = this.m_entityToLicenseMap;
				splicenseEntityMappingManager.Update();
			}
			else
			{
				this.Update();
			}
			args.CurrentProgress = 100;
			return true;
		}

		// Token: 0x04003A34 RID: 14900
		[Persisted]
		private List<string> m_licenses;

		// Token: 0x04003A35 RID: 14901
		[Persisted]
		private List<UserLicenseInfo> m_licenseInfos;

		// Token: 0x04003A36 RID: 14902
		[Persisted]
		private Dictionary<string, int[]> m_entityToLicenseMap;
	}
}

using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.Hosting;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FE2 RID: 4066
	internal class SPRootVirtualDirectory : VirtualDirectory
	{
		// Token: 0x0600A535 RID: 42293 RVA: 0x0043395B File Offset: 0x00431B5B
		internal SPRootVirtualDirectory(string virtualPath, SPVirtualDirectory databaseRoot, VirtualDirectory previousProviderDirectory)
			: base(virtualPath)
		{
			this._databaseRoot = databaseRoot;
			this._previousProviderDirectory = previousProviderDirectory;
		}

		// Token: 0x0600A536 RID: 42294 RVA: 0x00433974 File Offset: 0x00431B74
		private void AddObjectsToArray(IEnumerable items, ArrayList arrayList, bool checkExclusion, bool isExcludedPath)
		{
			if (items != null)
			{
				foreach (object obj in items)
				{
					VirtualFileBase virtualFileBase = (VirtualFileBase)obj;
					bool flag = true;
					if (checkExclusion && isExcludedPath != SPRequestModule.IsExcludedPath(virtualFileBase.VirtualPath, false))
					{
						flag = false;
					}
					if (flag)
					{
						arrayList.Add(virtualFileBase);
					}
				}
			}
		}

		// Token: 0x17003230 RID: 12848
		// (get) Token: 0x0600A537 RID: 42295 RVA: 0x004339E8 File Offset: 0x00431BE8
		public override IEnumerable Directories
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this._combinedDirectories == null)
				{
					this._combinedDirectories = new ArrayList();
					if (this._databaseRoot != null)
					{
						this.AddObjectsToArray(this._databaseRoot.Directories, this._combinedDirectories, true, false);
					}
					if (this._previousProviderDirectory != null)
					{
						this.AddObjectsToArray(this._previousProviderDirectory.Directories, this._combinedDirectories, true, true);
					}
				}
				return this._combinedDirectories;
			}
		}

		// Token: 0x17003231 RID: 12849
		// (get) Token: 0x0600A538 RID: 42296 RVA: 0x00433A50 File Offset: 0x00431C50
		public override IEnumerable Files
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this._combinedFiles == null)
				{
					this._combinedFiles = new ArrayList();
					if (this._databaseRoot != null)
					{
						this.AddObjectsToArray(this._databaseRoot.Files, this._combinedFiles, true, false);
					}
					if (this._previousProviderDirectory != null)
					{
						this.AddObjectsToArray(this._previousProviderDirectory.Files, this._combinedFiles, true, true);
					}
				}
				return this._combinedFiles;
			}
		}

		// Token: 0x17003232 RID: 12850
		// (get) Token: 0x0600A539 RID: 42297 RVA: 0x00433AB8 File Offset: 0x00431CB8
		public override IEnumerable Children
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				ArrayList arrayList = new ArrayList();
				this.AddObjectsToArray(this.Directories, arrayList, false, false);
				this.AddObjectsToArray(this.Files, arrayList, true, false);
				return arrayList;
			}
		}

		// Token: 0x04005F47 RID: 24391
		private SPVirtualDirectory _databaseRoot;

		// Token: 0x04005F48 RID: 24392
		private VirtualDirectory _previousProviderDirectory;

		// Token: 0x04005F49 RID: 24393
		private ArrayList _combinedDirectories;

		// Token: 0x04005F4A RID: 24394
		private ArrayList _combinedFiles;
	}
}

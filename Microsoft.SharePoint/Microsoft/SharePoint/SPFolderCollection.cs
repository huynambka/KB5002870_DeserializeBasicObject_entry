using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02001493 RID: 5267
	[SubsetCallableType]
	[ClientCallableType(Name = "FolderCollection", ServerTypeId = "{b6b425aa-9e17-4205-a4aa-b82c2c3f884d}", CollectionIndexerMethodClientName = "GetByUrl", CollectionCreateEntityMethodClientName = "Create", CollectionChildItemType = typeof(SPFolder), SampleUrl = "{apiroot}/web/folders", OnQueryingMethodName = "OnQuerying", OnRESTfulQueryingMethodName = "OnRESTfulQuerying")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFolderCollection : SPBaseCollection
	{
		// Token: 0x0600D587 RID: 54663 RVA: 0x00548B81 File Offset: 0x00546D81
		internal SPFolderCollection(SPWeb web, SPFolder folder)
		{
			this.m_Web = web;
			this.m_Folder = folder;
		}

		// Token: 0x1700413F RID: 16703
		// (get) Token: 0x0600D588 RID: 54664 RVA: 0x00548B97 File Offset: 0x00546D97
		internal override bool IsDirty
		{
			get
			{
				return !this.m_Folder.m_bFilesAndFoldersInited;
			}
		}

		// Token: 0x17004140 RID: 16704
		// (get) Token: 0x0600D589 RID: 54665 RVA: 0x00548BA7 File Offset: 0x00546DA7
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x17004141 RID: 16705
		// (get) Token: 0x0600D58A RID: 54666 RVA: 0x00548BAF File Offset: 0x00546DAF
		public SPFolder Folder
		{
			get
			{
				return this.m_Folder;
			}
		}

		// Token: 0x17004142 RID: 16706
		// (get) Token: 0x0600D58B RID: 54667 RVA: 0x00548BB7 File Offset: 0x00546DB7
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.m_Folder.EnsureFileFolderData();
				return this.m_Folder.m_NumberOfSubFolders;
			}
		}

		// Token: 0x0600D58C RID: 54668 RVA: 0x00548BCF File Offset: 0x00546DCF
		internal void SetParentFolderAsDirty()
		{
			this.m_Folder.m_bFilesAndFoldersInited = false;
		}

		// Token: 0x0600D58D RID: 54669 RVA: 0x00548BDD File Offset: 0x00546DDD
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600D58E RID: 54670 RVA: 0x00548BE6 File Offset: 0x00546DE6
		internal override void Undirty()
		{
			this.m_Folder.EnsureFileFolderData();
		}

		// Token: 0x17004143 RID: 16707
		public SPFolder this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return new SPFolder(this, iIndex);
			}
		}

		// Token: 0x17004144 RID: 16708
		[PoundPercentUnsafe(Message = "Use this[SPResourcePath folderPath] instead", ID = "37278bc1-ba4d-46f7-a14d-6144fa6d142c")]
		public SPFolder this[string urlOfFolder]
		{
			get
			{
				SPFolder folderByUrl = this.GetFolderByUrl(urlOfFolder);
				if (folderByUrl == null)
				{
					throw new ArgumentException();
				}
				return folderByUrl;
			}
		}

		// Token: 0x17004145 RID: 16709
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPFolder this[SPResourcePath folderPath]
		{
			get
			{
				if (folderPath == null)
				{
					throw new ArgumentNullException("folderPath");
				}
				SPFolder folderByPath = this.GetFolderByPath(folderPath);
				if (folderByPath == null)
				{
					throw new ArgumentException();
				}
				return folderByPath;
			}
		}

		// Token: 0x0600D592 RID: 54674 RVA: 0x00548C64 File Offset: 0x00546E64
		[PoundPercentUnsafe(Message = "Use GetByPath(SPResourcePath path) instead", ID = "4b859285-dd7b-43b9-866e-2ddc522e566b")]
		[ClientCallableMethod(Name = "GetByUrl", CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPFolder GetByUrl_Client(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw SPUtility.GetStandardArgumentException("url");
			}
			SPFolder folderByUrl = this.GetFolderByUrl(url);
			if (folderByUrl == null)
			{
				ULS.SendTraceTag(2216092U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The folder {0} does not exist.", new object[] { url });
				throw new DirectoryNotFoundException();
			}
			return folderByUrl;
		}

		// Token: 0x0600D593 RID: 54675 RVA: 0x00548CB8 File Offset: 0x00546EB8
		[ClientCallableMethod(Name = "GetByPath", OperationType = OperationType.Read)]
		internal SPFolder GetByPath_Client([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath path)
		{
			if (SPResourcePath.IsNullOrEmpty(path))
			{
				throw SPUtility.GetStandardArgumentException("path");
			}
			SPFolder folderByPath = this.GetFolderByPath(path);
			if (folderByPath == null)
			{
				ULS.SendTraceTag(20977039U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The folder {0} does not exist.", new object[] { path.DecodedUrl });
				throw new DirectoryNotFoundException();
			}
			return folderByPath;
		}

		// Token: 0x0600D594 RID: 54676 RVA: 0x00548D14 File Offset: 0x00546F14
		[PoundPercentUnsafe(Message = "Use GetFolderByPath(SPResourcePath path) instead", ID = "be9f9d6b-1757-4564-8cb7-d823030e7036")]
		internal SPFolder GetFolderByUrl(string urlOfFolder)
		{
			SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(urlOfFolder);
			return this.GetFolderByPath(spresourcePath);
		}

		// Token: 0x0600D595 RID: 54677 RVA: 0x00548D30 File Offset: 0x00546F30
		internal SPFolder GetFolderByPath(SPResourcePath folderPath)
		{
			SPResourcePath webRelativeUrl = this.m_Web.GetWebRelativeUrl(folderPath, this.m_Folder, true, false);
			for (int i = 0; i < this.Count; i++)
			{
				if (SPUtility.StsCompareStrings((string)this.m_Folder.m_SubFolders[0, i], SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrl)))
				{
					return new SPFolder(this, i);
				}
			}
			return null;
		}

		// Token: 0x0600D596 RID: 54678 RVA: 0x00548D90 File Offset: 0x00546F90
		[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath) instead", ID = "d874fd62-9113-478a-8779-38c4cd6387de")]
		public SPFolder Add(string url)
		{
			SPResourcePath spresourcePath = SPFolderCollection.SanitizeAddFolderUrl(url);
			string text;
			return this.AddInternalCore(spresourcePath, 0, true, Guid.Empty, out text);
		}

		// Token: 0x0600D597 RID: 54679 RVA: 0x00548DB4 File Offset: 0x00546FB4
		[ClientCallableMethod(Name = "AddUsingPath", ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
		public SPFolder Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFolderCreationInformation parameters)
		{
			if (path == null || path == SPResourcePath.EmptyPath)
			{
				throw new ArgumentNullException("path");
			}
			if (parameters == null)
			{
				parameters = new SPFolderCreationInformation();
			}
			if (parameters != null && parameters.EnsureUniqueFileName)
			{
				try
				{
					SPResourcePath webRelativeUrl = this.m_Web.GetWebRelativeUrl(path, this.m_Folder, true, false);
					int num = webRelativeUrl.DecodedUrl.LastIndexOf('/');
					if (num > 0)
					{
						string text = webRelativeUrl.DecodedUrl.Substring(0, num);
						SPFolder folder = this.m_Web.GetFolder(SPResourcePath.FromDecodedUrl(text));
						if (folder.Exists)
						{
							SPResourcePath uniqueFilename = folder.GetUniqueFilename(SPResourcePath.FromDecodedUrl(webRelativeUrl.DecodedUrl.Substring(num + 1)), SPResourcePath.FromDecodedUrl(" ("), SPResourcePath.FromDecodedUrl(")"));
							path = SPUrlUtility.CombineUrl(SPResourcePath.FromDecodedUrl(text), uniqueFilename);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(577290779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Get unique folder name failed for Folder {0} with exception {1}", new object[] { path.DecodedUrl, ex });
				}
			}
			string text2;
			return this.AddInternalCore(path, 0, parameters.Overwrite, Guid.Empty, out text2);
		}

		// Token: 0x0600D598 RID: 54680 RVA: 0x00548EE8 File Offset: 0x005470E8
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, SPFolderCreationInformation) instead", ID = "faa068c9-8cd1-40d8-b32c-44f789568551")]
		[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
		public SPFolder AddWithOverwrite(string url, bool overwrite)
		{
			SPResourcePath spresourcePath = SPFolderCollection.SanitizeAddFolderUrl(url);
			string text;
			return this.AddInternalCore(spresourcePath, 0, overwrite, Guid.Empty, out text);
		}

		// Token: 0x0600D599 RID: 54681 RVA: 0x00548F0C File Offset: 0x0054710C
		[PoundPercentUnsafe(Message = "Use AddInternalCore(SPResourcePath, int, bool, Guid, out string) instead", ID = "4c396968-a69b-4d76-9192-52469aa83f2c")]
		internal SPFolder Add(string url, bool overwrite, Guid originatorId, out string newETag)
		{
			SPResourcePath spresourcePath = SPFolderCollection.SanitizeAddFolderUrl(url);
			return this.AddInternalCore(spresourcePath, 0, overwrite, originatorId, out newETag);
		}

		// Token: 0x0600D59A RID: 54682 RVA: 0x00548F30 File Offset: 0x00547130
		[PoundPercentUnsafe(Message = "Use AddUsingPath(SPResourcePath, SPFolderCreationInformation)", ID = "fa280b7c-c3e6-4b3e-a7ea-16c875693a37")]
		[ClientCallableMethod(Name = "Create", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		[ClientCallableExceptionConstraint(FixedId = "1", Condition = "Value does not fall within the expected range.", ErrorType = typeof(ArgumentException))]
		internal SPFolder Create_Client(SPFolderEntityData parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			SPFolder spfolder = this.AddInternal(parameters.ServerRelativeUrl, 0);
			if (spfolder != null && RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(spfolder);
				spfolder.Update();
			}
			return spfolder;
		}

		// Token: 0x0600D59B RID: 54683 RVA: 0x00548F78 File Offset: 0x00547178
		[PoundPercentUnsafe(Message = "Use AddInternalCore(SPResourcePath, int, bool, Guid, out string) instead", ID = "e33f92cb-e260-4dde-9636-b2987c83ab92")]
		internal SPFolder AddInternal(string strUrl, int userId)
		{
			SPResourcePath spresourcePath = SPFolderCollection.SanitizeAddFolderUrl(strUrl);
			string text;
			return this.AddInternalCore(spresourcePath, userId, true, Guid.Empty, out text);
		}

		// Token: 0x0600D59C RID: 54684 RVA: 0x00548F9C File Offset: 0x0054719C
		internal SPFolder AddInternalCore(SPResourcePath strUrl, int userId, bool overwrite, Guid originatorId, out string newETag)
		{
			SPResourcePath webRelativeUrl = this.m_Web.GetWebRelativeUrl(strUrl, this.m_Folder, true, false);
			try
			{
				SPUtility.RecordFolderCreated();
				this.m_Web.Request.AddUrl(this.m_Web.Url, SPResourcePath.ToStorePath(webRelativeUrl), overwrite, userId, ref originatorId, out newETag);
			}
			finally
			{
				this.SetParentFolderAsDirty();
			}
			return this.m_Web.GetFolder(webRelativeUrl);
		}

		// Token: 0x0600D59D RID: 54685 RVA: 0x00549010 File Offset: 0x00547210
		public void Delete(string strUrl)
		{
			this[strUrl].Delete();
		}

		// Token: 0x0600D59E RID: 54686 RVA: 0x0054901E File Offset: 0x0054721E
		internal SPListItem GetItem(string strFolderRef)
		{
			return this.m_Folder.GetItem(strFolderRef, new string[0]);
		}

		// Token: 0x0600D59F RID: 54687 RVA: 0x00549032 File Offset: 0x00547232
		internal void OnRESTfulQuerying(RESTfulQuery query)
		{
			if (query != null && query.ShouldSelectProperty("StorageMetrics", true))
			{
				this.m_Web.IncludeStorageMetrics = true;
			}
		}

		// Token: 0x0600D5A0 RID: 54688 RVA: 0x00549051 File Offset: 0x00547251
		internal void OnQuerying(ClientQuery query, ClientQuery childItemQuery)
		{
			if (childItemQuery != null && childItemQuery.ContainsProperty("StorageMetrics"))
			{
				this.m_Web.IncludeStorageMetrics = true;
			}
		}

		// Token: 0x0600D5A1 RID: 54689 RVA: 0x00549070 File Offset: 0x00547270
		private static SPResourcePath SanitizeAddFolderUrl(string folderUrl)
		{
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(folderUrl, true);
			return SPResourcePath.FromDecodedUrl(text);
		}

		// Token: 0x040086EB RID: 34539
		private readonly SPWeb m_Web;

		// Token: 0x040086EC RID: 34540
		private readonly SPFolder m_Folder;
	}
}

using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using Cobalt.Base.IO;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x0200147C RID: 5244
	[SubsetCallableType]
	[ClientCallableType(Name = "FileCollection", ServerTypeId = "{d367b17c-170b-4691-a1e3-8bccf7686ce4}", CollectionIndexerMethodClientName = "GetByUrl", CollectionChildItemType = typeof(SPFile), SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFileCollection : SPBaseCollection
	{
		// Token: 0x0600D418 RID: 54296 RVA: 0x00541E24 File Offset: 0x00540024
		internal SPFileCollection(SPWeb web, SPFolder folder)
		{
			this.m_Web = web;
			this.m_Folder = folder;
		}

		// Token: 0x170040C2 RID: 16578
		// (get) Token: 0x0600D419 RID: 54297 RVA: 0x00541E3A File Offset: 0x0054003A
		internal override bool IsDirty
		{
			get
			{
				return !this.m_Folder.m_bFilesAndFoldersInited;
			}
		}

		// Token: 0x170040C3 RID: 16579
		// (get) Token: 0x0600D41A RID: 54298 RVA: 0x00541E4A File Offset: 0x0054004A
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x170040C4 RID: 16580
		// (get) Token: 0x0600D41B RID: 54299 RVA: 0x00541E52 File Offset: 0x00540052
		public SPFolder Folder
		{
			get
			{
				return this.m_Folder;
			}
		}

		// Token: 0x170040C5 RID: 16581
		// (get) Token: 0x0600D41C RID: 54300 RVA: 0x00541E5A File Offset: 0x0054005A
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.m_Folder.EnsureFileFolderData();
				return this.m_Folder.m_NumberOfFiles;
			}
		}

		// Token: 0x170040C6 RID: 16582
		// (get) Token: 0x0600D41D RID: 54301 RVA: 0x00541E72 File Offset: 0x00540072
		internal bool InDocumentLibrary
		{
			get
			{
				return Guid.Empty != this.DocumentLibraryId;
			}
		}

		// Token: 0x170040C7 RID: 16583
		// (get) Token: 0x0600D41E RID: 54302 RVA: 0x00541E84 File Offset: 0x00540084
		internal Guid DocumentLibraryId
		{
			get
			{
				return this.m_Folder.ContainingDocumentLibrary;
			}
		}

		// Token: 0x170040C8 RID: 16584
		// (get) Token: 0x0600D41F RID: 54303 RVA: 0x00541E91 File Offset: 0x00540091
		internal SPDocumentLibrary DocumentLibrary
		{
			get
			{
				if (this.InDocumentLibrary)
				{
					return this.Web.Lists.GetListById(this.DocumentLibraryId, true) as SPDocumentLibrary;
				}
				return null;
			}
		}

		// Token: 0x0600D420 RID: 54304 RVA: 0x00541EB9 File Offset: 0x005400B9
		internal SPListItem GetItem(string strFileRef)
		{
			return this.m_Folder.GetItem(strFileRef, new string[0]);
		}

		// Token: 0x0600D421 RID: 54305 RVA: 0x00541ECD File Offset: 0x005400CD
		internal void SetParentFolderAsDirty()
		{
			this.m_Folder.m_bFilesAndFoldersInited = false;
		}

		// Token: 0x0600D422 RID: 54306 RVA: 0x00541EDB File Offset: 0x005400DB
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600D423 RID: 54307 RVA: 0x00541EE4 File Offset: 0x005400E4
		internal override void Undirty()
		{
			this.m_Folder.EnsureFileFolderData();
		}

		// Token: 0x170040C9 RID: 16585
		public SPFile this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException("iIndex");
				}
				return new SPFile(this, iIndex);
			}
		}

		// Token: 0x170040CA RID: 16586
		public SPFile this[string urlOfFile]
		{
			get
			{
				if (string.IsNullOrEmpty(urlOfFile))
				{
					throw SPUtility.GetStandardArgumentException("urlOfFile");
				}
				SPFile fileByUrlNoThrow = this.GetFileByUrlNoThrow(urlOfFile);
				if (fileByUrlNoThrow != null)
				{
					return fileByUrlNoThrow;
				}
				throw SPUtility.GetStandardArgumentException("urlOfFile");
			}
		}

		// Token: 0x0600D426 RID: 54310 RVA: 0x00541F4C File Offset: 0x0054014C
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
		[PoundPercentUnsafe("Use GetByPath(SPResourcePath) instead", "67cc59be-4825-4f40-bcac-7a5aad56b4f3")]
		internal SPFile GetByUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw SPUtility.GetStandardArgumentException("url");
			}
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(url);
			return this.GetByPath(spresourcePath, true);
		}

		// Token: 0x0600D427 RID: 54311 RVA: 0x00541F7C File Offset: 0x0054017C
		internal SPFile GetByPath(SPResourcePath path, bool bAllowExpensiveFolderEnumeration = true)
		{
			if (SPResourcePath.IsNullOrEmpty(path))
			{
				throw SPUtility.GetStandardArgumentException("path");
			}
			SPFile fileByPathNoThrow = this.GetFileByPathNoThrow(path, bAllowExpensiveFolderEnumeration);
			if (fileByPathNoThrow != null)
			{
				return fileByPathNoThrow;
			}
			ULS.SendTraceTag(2216091U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The file {0} does not exist.", new object[] { path });
			throw new FileNotFoundException();
		}

		// Token: 0x0600D428 RID: 54312 RVA: 0x00541FD4 File Offset: 0x005401D4
		internal SPFile GetFileByUrlNoThrow(string urlOfFile)
		{
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
			return this.GetFileByPathNoThrow(spresourcePath, true);
		}

		// Token: 0x0600D429 RID: 54313 RVA: 0x00541FF0 File Offset: 0x005401F0
		internal SPFile GetFileByPathNoThrow(SPResourcePath filePath, bool bAllowExpensiveFolderEnumeration = true)
		{
			bool flag = false;
			SPResourcePath webRelativeUrl = this.Web.GetWebRelativeUrl(filePath, this.m_Folder, true, flag);
			if (!bAllowExpensiveFolderEnumeration && this.IsDirty)
			{
				ULS.SendTraceTag(37775366U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Avoiding expensive folder enumeration to return a single SPFile");
				try
				{
					SPFile file = this.Web.GetFile(webRelativeUrl);
					if (file.Exists)
					{
						return file;
					}
					goto IL_00C4;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(37775366U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Exception occurred while calling Web.GetFile: {0}", new object[] { ex.ToString() });
					goto IL_00C4;
				}
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (SPUtility.StsCompareStrings((string)this.m_Folder.m_Files[0, i], SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrl)))
				{
					return new SPFile(this, i);
				}
			}
			IL_00C4:
			return null;
		}

		// Token: 0x0600D42A RID: 54314 RVA: 0x005420D8 File Offset: 0x005402D8
		[PoundPercentUnsafe("Use GetByPathOrAddStub(SPResourcePath) instead", "20a24204-7564-4439-900c-93c115f181bc")]
		[ClientCallableMethod(Name = "GetByUrlOrAddStub", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPFile GetByUrlOrAddStub(string urlOfFile)
		{
			if (string.IsNullOrEmpty(urlOfFile))
			{
				throw SPUtility.GetStandardArgumentException("urlOfFile");
			}
			return this.GetByPathOrAddStub(SPFileCollection.SanitizeAddFileUrl(urlOfFile), false);
		}

		// Token: 0x0600D42B RID: 54315 RVA: 0x005420FA File Offset: 0x005402FA
		[ClientCallableMethod(Name = "GetByPathOrAddStub", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPFile GetByPathOrAddStub([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath pathOfFile)
		{
			if (SPResourcePath.IsNullOrEmpty(pathOfFile))
			{
				throw SPUtility.GetStandardArgumentException("pathOfFile");
			}
			return this.GetByPathOrAddStub(pathOfFile, false);
		}

		// Token: 0x0600D42C RID: 54316 RVA: 0x00542117 File Offset: 0x00540317
		[PoundPercentUnsafe("Use AddStubUsingPath(SPResourcePath) instead", "6c02b34e-a18b-40ab-add6-01c867fe7a14")]
		[ClientCallableMethod(Name = "AddStub", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPFile AddStub(string urlOfFile)
		{
			if (string.IsNullOrEmpty(urlOfFile))
			{
				throw SPUtility.GetStandardArgumentException("urlOfFile");
			}
			return this.GetByPathOrAddStub(SPFileCollection.SanitizeAddFileUrl(urlOfFile), true);
		}

		// Token: 0x0600D42D RID: 54317 RVA: 0x00542139 File Offset: 0x00540339
		internal SPFile AddStubUsingPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath pathOfFile)
		{
			return this.AddStubUsingPath(pathOfFile, null);
		}

		// Token: 0x0600D42E RID: 54318 RVA: 0x00542144 File Offset: 0x00540344
		[ClientCallableMethod(Name = "AddStubUsingPath", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPFile AddStubUsingPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath pathOfFile, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCollectionAddParameters_Client parameters)
		{
			if (SPResourcePath.IsNullOrEmpty(pathOfFile))
			{
				throw SPUtility.GetStandardArgumentException("pathOfFile");
			}
			if (parameters != null && parameters.EnsureUniqueFileName)
			{
				pathOfFile = this.Folder.GetUniqueFilename(pathOfFile, SPResourcePath.FromDecodedUrl(" ("), SPResourcePath.FromDecodedUrl(")"));
			}
			return this.GetByPathOrAddStub(pathOfFile, true);
		}

		// Token: 0x0600D42F RID: 54319 RVA: 0x0054219C File Offset: 0x0054039C
		private SPFile GetByPathOrAddStub(SPResourcePath urlOfFile, bool createMode)
		{
			SPFile spfile = null;
			try
			{
				Stream @null = Stream.Null;
				Hashtable hashtable = new Hashtable();
				hashtable.Add("vti_bitsstubfile", true);
				object obj = null;
				SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
				SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters
				{
					AutoCheckoutOnInvalidData = true,
					CheckRequiredFields = true,
					Overwrite = false,
					PropertiesArray = obj
				};
				if (!SPKillSwitch.IsActivated(SPFile.checkRequiredFieldsKillSwitch, "10/30/2017", "set the check required fields parameter correctly based on doc library and upload state"))
				{
					SPDocumentLibrary documentLibrary = this.DocumentLibrary;
					if (documentLibrary != null && !documentLibrary.ForceCheckout && createMode)
					{
						spfileCollectionAddParameters.CheckRequiredFields = false;
					}
				}
				spfile = this.Add(urlOfFile, @null, spfileCollectionAddParameters);
			}
			catch (SPException ex)
			{
				bool flag = true;
				if (ex.ErrorCode == -2130575257 || ex.ErrorCode == -2130245249)
				{
					spfile = ((ex.ErrorCode == -2130245249) ? this.GetByPath(urlOfFile, false) : this.GetByPath(urlOfFile, true));
					if (createMode)
					{
						bool flag2 = false;
						object property = spfile.GetProperty("vti_bitsstubfile");
						if (property != null)
						{
							flag2 = string.Equals(bool.TrueString, (string)property, StringComparison.OrdinalIgnoreCase);
						}
						if (flag2)
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
				if (flag)
				{
					throw;
				}
			}
			return spfile;
		}

		// Token: 0x0600D430 RID: 54320 RVA: 0x005422D8 File Offset: 0x005404D8
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ResourceUsageHints = ResourceUsageHints.LongOperation, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the Temp file")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the Temp file")]
		[ClientCallableExceptionConstraint(FixedId = "9", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "Temp file is not locked")]
		internal SPFile Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw SPUtility.GetStandardArgumentNullException("parameters");
			}
			if (parameters.Url == null)
			{
				throw SPUtility.GetStandardArgumentNullException("parameters.Url");
			}
			if (parameters.Url.Trim().Length == 0)
			{
				throw SPUtility.GetStandardArgumentException("parameters.Url");
			}
			if (parameters.Content == null && parameters.ContentStream == null)
			{
				throw SPUtility.GetStandardArgumentException("parameters.Content, parameters.ContentStream");
			}
			string url = parameters.Url;
			if (parameters.ContentStream != null)
			{
				return this.Add(url, parameters.ContentStream, parameters.Overwrite);
			}
			byte[] content = parameters.Content;
			return this.Add(url, content, parameters.Overwrite);
		}

		// Token: 0x0600D431 RID: 54321 RVA: 0x00542376 File Offset: 0x00540576
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "22043be5-0b23-42c4-9b61-1f72e3ee76d0")]
		public SPFile Add(string urlOfFile, byte[] file)
		{
			return this.Add(urlOfFile, file, false, string.Empty, false);
		}

		// Token: 0x0600D432 RID: 54322 RVA: 0x00542387 File Offset: 0x00540587
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "10e61772-10a9-4c2b-b860-1db26934497c")]
		public SPFile Add(string urlOfFile, byte[] file, Hashtable properties)
		{
			return this.Add(urlOfFile, file, properties, false);
		}

		// Token: 0x0600D433 RID: 54323 RVA: 0x00542393 File Offset: 0x00540593
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "6b7a23eb-ab7e-46c9-864d-9c897b4e229b")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public SPFile Add(string urlOfFile, Stream file, Hashtable properties)
		{
			return this.Add(urlOfFile, file, properties, false);
		}

		// Token: 0x0600D434 RID: 54324 RVA: 0x0054239F File Offset: 0x0054059F
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "0ddeba9e-e53e-456c-a84f-9d371e2b5958")]
		public SPFile Add(string urlOfFile, byte[] file, bool overwrite)
		{
			return this.Add(urlOfFile, file, overwrite, string.Empty, false);
		}

		// Token: 0x0600D435 RID: 54325 RVA: 0x005423B0 File Offset: 0x005405B0
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "7aa0d937-f635-40c3-a0ac-bdc420e1062e")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public SPFile Add(string urlOfFile, Stream file)
		{
			return this.Add(urlOfFile, file, false, string.Empty, false);
		}

		// Token: 0x0600D436 RID: 54326 RVA: 0x005423C1 File Offset: 0x005405C1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "b3b30afa-d1fb-4827-9966-74cb3767f0a1")]
		public SPFile Add(string urlOfFile, Stream file, bool overwrite)
		{
			return this.Add(urlOfFile, file, overwrite, string.Empty, false);
		}

		// Token: 0x0600D437 RID: 54327 RVA: 0x005423D2 File Offset: 0x005405D2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "727ce984-0340-40cd-85b0-fa73eff0dd4e")]
		public SPFile Add(string urlOfFile, Stream file, Hashtable properties, bool overwrite)
		{
			return this.Add(urlOfFile, file, properties, overwrite, true);
		}

		// Token: 0x0600D438 RID: 54328 RVA: 0x005423E0 File Offset: 0x005405E0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "a8532601-ea53-4405-81cf-1bc768512764")]
		public SPFile Add(string urlOfFile, Stream file, Hashtable properties, bool overwrite, bool requireWebFilePermissions)
		{
			object obj = null;
			long num = 1024L;
			if (overwrite)
			{
				num |= 1L;
			}
			long num2 = (long)((ulong)int.MinValue);
			if (!requireWebFilePermissions)
			{
				num |= num2;
			}
			SPUtility.UpdateArrayFromHashtable(ref obj, properties);
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			string text2;
			bool flag;
			SPFileInfo spfileInfo;
			SPFile spfile = this.AddStreamOrBytesInternal(spresourcePath, file, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, obj, string.Empty, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, false, Guid.Empty, Guid.Empty, out spvirusCheckStatus, out text, out text2, out flag, out spfileInfo);
			if (spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D439 RID: 54329 RVA: 0x00542478 File Offset: 0x00540678
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "49b65bd1-21ca-4b7a-8ad3-05540a6bf716")]
		public SPFile Add(string urlOfFile, byte[] file, bool overwrite, string checkInComment, bool checkRequiredFields)
		{
			long num = 0L;
			if (overwrite)
			{
				num |= 1L;
			}
			if (checkRequiredFields)
			{
				num |= 2097152L;
			}
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			SPFile spfile;
			using (Stream stream = new MemoryStream(file))
			{
				SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
				string text2;
				bool flag;
				SPFileInfo spfileInfo;
				spfile = this.AddStreamOrBytesInternal(spresourcePath, stream, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, null, checkInComment, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, false, Guid.Empty, Guid.Empty, out spvirusCheckStatus, out text, out text2, out flag, out spfileInfo);
			}
			if (spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D43A RID: 54330 RVA: 0x00542520 File Offset: 0x00540720
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "ffe400a5-caeb-4bbd-b64c-60d2597ce427")]
		public SPFile Add(string urlOfFile, byte[] file, SPFileCollectionAddParameters parameters)
		{
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
			SPFile spfile;
			using (MemoryStream memoryStream = new MemoryStream(file))
			{
				spfile = this.Add(spresourcePath, memoryStream, parameters);
			}
			return spfile;
		}

		// Token: 0x0600D43B RID: 54331 RVA: 0x00542564 File Offset: 0x00540764
		public SPFile Add(SPResourcePath filePath, byte[] file, SPFileCollectionAddParameters parameters)
		{
			if (!SPKillSwitch.IsActivated(SPFileCollection.ReuseAddStreamOverloadKillSwitchId, "8/3/2017", "SNAP_ReuseAddStreamOverload"))
			{
				using (MemoryStream memoryStream = new MemoryStream(file))
				{
					return this.Add(filePath, memoryStream, parameters);
				}
			}
			bool flag = false;
			if (parameters == null)
			{
				throw SPUtility.GetStandardArgumentNullException("parameters");
			}
			long num = 0L;
			if (parameters.Overwrite)
			{
				num |= 1L;
			}
			if (parameters.ForceRequiredCheckout)
			{
				num |= 1099511627776L;
			}
			if (parameters.CheckRequiredFields)
			{
				num |= 2097152L;
			}
			if (parameters.AutoCheckoutOnInvalidData)
			{
				num |= 268435456L;
			}
			long num2 = (long)((ulong)int.MinValue);
			if (!parameters.RequireWebFilePermissions)
			{
				num |= num2;
			}
			if (parameters.FailIfRequiredCheckout)
			{
				num |= 4L;
			}
			if (parameters.SyncUpdate)
			{
				num |= 536870912L;
			}
			if (parameters.LastModifiedTime != DateTime.MinValue)
			{
				num |= 32L;
			}
			if (parameters.PersistBITSStreamInfo)
			{
				num |= 137438953472L;
			}
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			string text2;
			SPFileInfo spfileInfo;
			SPFile spfile;
			using (Stream stream = new MemoryStream(file))
			{
				spfile = this.AddStreamOrBytesInternal(filePath, stream, -1L, null, num, null, null, 0, 0, DateTime.MinValue, parameters.LastModifiedTime, parameters.PropertiesArray, parameters.CheckInComment, parameters.FileFormatMetaInfo, null, null, parameters.LockType, parameters.LockId, parameters.LockTimeout, parameters.ValidateRequiredFields, parameters.BITSSessionId, parameters.OriginatorId, out spvirusCheckStatus, out text, out text2, out flag, out spfileInfo);
			}
			parameters.OutVirusCheckStatus = spvirusCheckStatus;
			parameters.OutVirusCheckMessage = text;
			parameters.OutETag = text2;
			parameters.OutIgnoredRequiredProperties = flag;
			parameters.OutBITSStreamInfo = (string.IsNullOrEmpty(spfileInfo.strBITSInfo) ? null : SPFileBITSStreamInfo.FromString(spfileInfo.strBITSInfo));
			if (parameters.ThrowOnVirusFound && spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D43C RID: 54332 RVA: 0x00542760 File Offset: 0x00540960
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "58ec8b94-a8e6-4bcc-8f3a-818b43d4df93")]
		public SPFile Add(string urlOfFile, byte[] file, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified)
		{
			return this.Add(urlOfFile, file, null, createdBy, modifiedBy, timeCreated, timeLastModified, true);
		}

		// Token: 0x0600D43D RID: 54333 RVA: 0x00542780 File Offset: 0x00540980
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "9ef20845-ce23-4a29-8108-50fd0c6b9eb4")]
		public SPFile Add(string urlOfFile, byte[] file, Hashtable properties, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, bool overwrite)
		{
			if (createdBy == null || modifiedBy == null)
			{
				throw SPUtility.GetStandardArgumentException("createdBy, modifiedBy");
			}
			this.ValidateUser(createdBy);
			this.ValidateUser(modifiedBy);
			string url = this.Web.Url;
			long num = 8L;
			if (overwrite)
			{
				num |= 1L;
			}
			object obj = null;
			SPUtility.UpdateArrayFromHashtable(ref obj, properties);
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			SPFile spfile;
			using (Stream stream = new MemoryStream(file))
			{
				SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
				string text2;
				bool flag;
				SPFileInfo spfileInfo;
				spfile = this.AddStreamOrBytesInternal(spresourcePath, stream, -1L, null, num, createdBy.LoginName, modifiedBy.LoginName, createdBy.ID, modifiedBy.ID, timeCreated, timeLastModified, obj, string.Empty, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, false, Guid.Empty, Guid.Empty, out spvirusCheckStatus, out text, out text2, out flag, out spfileInfo);
			}
			if (spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D43E RID: 54334 RVA: 0x00542868 File Offset: 0x00540A68
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "7a04aebe-a964-4a73-8fbf-614987f34ffe")]
		public SPFile Add(string urlOfFile, Stream file, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified)
		{
			return this.Add(urlOfFile, file, null, createdBy, modifiedBy, timeCreated, timeLastModified, string.Empty, true);
		}

		// Token: 0x0600D43F RID: 54335 RVA: 0x0054288C File Offset: 0x00540A8C
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "1aef8101-0199-4507-9e85-acfc6e9ac143")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public SPFile Add(string urlOfFile, Stream file, Hashtable properties, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, string checkInComment, bool overwrite)
		{
			return this.Add(urlOfFile, file, properties, createdBy, modifiedBy, timeCreated, timeLastModified, checkInComment, overwrite, true);
		}

		// Token: 0x0600D440 RID: 54336 RVA: 0x005428B0 File Offset: 0x00540AB0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, Hashtable, SPUser, SPUser, DateTime, DateTime, string, bool, bool) instead", ID = "1ed9564f-4356-4adf-8ee8-5620d35c70e5")]
		public SPFile Add(string urlOfFile, Stream file, Hashtable properties, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, string checkInComment, bool overwrite, bool requireWebFilePermissions)
		{
			if (createdBy == null || modifiedBy == null)
			{
				throw SPUtility.GetStandardArgumentException("createdBy, modifiedBy");
			}
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
			return this.Add(spresourcePath, file, properties, createdBy, modifiedBy, timeCreated, timeLastModified, checkInComment, overwrite, requireWebFilePermissions);
		}

		// Token: 0x0600D441 RID: 54337 RVA: 0x005428F0 File Offset: 0x00540AF0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPFile Add(SPResourcePath filePath, Stream file, Hashtable properties, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, string checkInComment, bool overwrite, bool requireWebFilePermissions)
		{
			if (createdBy == null || modifiedBy == null)
			{
				throw SPUtility.GetStandardArgumentException("createdBy, modifiedBy");
			}
			object obj = null;
			long num = 1024L;
			if (overwrite)
			{
				num |= 1L;
			}
			long num2 = (long)((ulong)int.MinValue);
			if (!requireWebFilePermissions)
			{
				num |= num2;
			}
			SPUtility.UpdateArrayFromHashtable(ref obj, properties);
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			string text2;
			SPFile spfile = this.AddStreamInternal(filePath, file, null, true, false, false, false, false, null, createdBy, modifiedBy, timeCreated, timeLastModified, obj, checkInComment, overwrite, null, null, false, out spvirusCheckStatus, out text, out text2);
			if (spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D442 RID: 54338 RVA: 0x00542977 File Offset: 0x00540B77
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, SPFileCollectionAddWithTemplateParameters) instead", ID = "db224b88-eeda-4182-af22-63437924c944")]
		[ClientCallableMethod(Name = "AddTemplateFile", ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
		public SPFile Add([ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.NotNull, Value = "The urlOfFile must not be null")] [ClientCallableConstraint(FixedId = "b", Type = ClientCallableConstraintType.NotEmpty, Value = "The urlOfFile must not be empty")] string urlOfFile, [ClientCallableConstraint(FixedId = "c", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Expression = "{1} == TemplateFileType.StandardPage || {1} == TemplateFileType.WikiPage || {1} == TemplateFileType.FormPage || {1} == TemplateFileType.ClientSidePage", Value = "The templateFileType must be Standard or Wiki or Form or ClientSidePage")] SPTemplateFileType templateFileType)
		{
			return this.Add(SPResourcePath.FromLegacyUrl(urlOfFile), new SPFileCollectionAddWithTemplateParameters(templateFileType));
		}

		// Token: 0x0600D443 RID: 54339 RVA: 0x0054298C File Offset: 0x00540B8C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public SPFile Add(SPResourcePath urlOfFile, SPFileCollectionAddWithTemplateParameters parameters)
		{
			if (SPResourcePath.IsNullOrEmpty(urlOfFile))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(859204468U, ULSCat.msoulscat_WSS_Files, "urlOfFile", typeof(ArgumentNullException));
			}
			if (parameters == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(21594627U, ULSCat.msoulscat_WSS_Files, "parameters", typeof(ArgumentNullException));
			}
			if (!urlOfFile.DecodedUrl.StartsWith("/"))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(21594628U, ULSCat.msoulscat_WSS_Files, "targetFilePath", typeof(ArgumentException), "ServerRelativeUrlRequired", new object[] { "targetFilePath" });
			}
			return this.AddGhostedCore(urlOfFile, parameters);
		}

		// Token: 0x0600D444 RID: 54340 RVA: 0x00542A30 File Offset: 0x00540C30
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "e0fcb3f5-6044-4863-9e51-93cadb3f6b1a")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public SPFile Add(string urlOfFile, Stream file, SPFileCollectionAddParameters parameters)
		{
			if (parameters == null)
			{
				throw SPUtility.GetStandardArgumentNullException("parameters");
			}
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
			return this.Add(spresourcePath, file, parameters);
		}

		// Token: 0x0600D445 RID: 54341 RVA: 0x00542A5C File Offset: 0x00540C5C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public SPFile Add(SPResourcePath filePath, Stream file, SPFileCollectionAddParameters parameters)
		{
			if (parameters == null)
			{
				throw SPUtility.GetStandardArgumentNullException("parameters");
			}
			long num = 0L;
			if (parameters.Overwrite)
			{
				num |= 1L;
			}
			if (parameters.ForceRequiredCheckout)
			{
				num |= 1099511627776L;
			}
			if (parameters.CheckRequiredFields)
			{
				num |= 2097152L;
			}
			if (parameters.AutoCheckoutOnInvalidData)
			{
				num |= 268435456L;
			}
			if (parameters.CreateParentFolder)
			{
				num |= 2L;
			}
			long num2 = (long)((ulong)int.MinValue);
			if (!parameters.RequireWebFilePermissions)
			{
				num |= num2;
			}
			if (parameters.FailIfRequiredCheckout)
			{
				num |= 4L;
			}
			if (parameters.SyncUpdate)
			{
				num |= 536870912L;
			}
			if (parameters.TimeCreated != DateTime.MinValue)
			{
				num |= 64L;
			}
			if (parameters.LastModifiedTime != DateTime.MinValue)
			{
				num |= 32L;
			}
			if (parameters.PersistBITSStreamInfo)
			{
				num |= 137438953472L;
			}
			if (parameters.DemoteProperties)
			{
				num |= 1024L;
			}
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			string text2;
			bool flag;
			SPFileInfo spfileInfo;
			SPFile spfile = this.AddStreamOrBytesInternal(filePath, file, parameters.FileSizeToSave, parameters.FileStreamManager, num, null, null, 0, 0, parameters.TimeCreated, parameters.LastModifiedTime, parameters.PropertiesArray, parameters.CheckInComment, parameters.FileFormatMetaInfo, null, null, parameters.LockType, parameters.LockId, parameters.LockTimeout, parameters.ValidateRequiredFields, parameters.BITSSessionId, parameters.OriginatorId, out spvirusCheckStatus, out text, out text2, out flag, out spfileInfo);
			if (parameters.TimeCreated != DateTime.MinValue)
			{
				ULS.SendTraceTag(18494560U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Created file with timeCreated: SiteId={0}, DocId={1}, TimeCreated={2}, TimeLastModifed={3}.", new object[]
				{
					spfile.SiteId,
					spfile.NewDocId,
					parameters.TimeCreated.ToString(),
					parameters.LastModifiedTime.ToString()
				});
			}
			parameters.OutVirusCheckStatus = spvirusCheckStatus;
			parameters.OutVirusCheckMessage = text;
			parameters.OutETag = text2;
			parameters.OutIgnoredRequiredProperties = flag;
			parameters.OutBITSStreamInfo = (string.IsNullOrEmpty(spfileInfo.strBITSInfo) ? null : SPFileBITSStreamInfo.FromString(spfileInfo.strBITSInfo));
			if (parameters.ThrowOnVirusFound && spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D446 RID: 54342 RVA: 0x00542CB0 File Offset: 0x00540EB0
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "6de3c1f4-e7b2-4e7e-9692-9bb25ef00376")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public SPFile Add(string urlOfFile, Stream file, bool overwrite, string checkInComment, bool checkRequiredFields)
		{
			long num = 0L;
			if (overwrite)
			{
				num |= 1L;
			}
			if (checkRequiredFields)
			{
				num |= 2097152L;
			}
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			string text2;
			bool flag;
			SPFileInfo spfileInfo;
			SPFile spfile = this.AddStreamOrBytesInternal(spresourcePath, file, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, null, checkInComment, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, false, Guid.Empty, Guid.Empty, out spvirusCheckStatus, out text, out text2, out flag, out spfileInfo);
			if (spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D447 RID: 54343 RVA: 0x00542D30 File Offset: 0x00540F30
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "8b1e9f14-c95a-4ee5-80d7-73ccc09d810e")]
		public SPFile Add(string urlOfFile, Stream file, bool overwrite, bool checkRequiredFields, Stream fileFormatMetaInfo, out string etagNew)
		{
			long num = 0L;
			if (overwrite)
			{
				num |= 1L;
			}
			if (checkRequiredFields)
			{
				num |= 2097152L;
			}
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			bool flag;
			SPFileInfo spfileInfo;
			SPFile spfile = this.AddStreamOrBytesInternal(spresourcePath, file, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, null, null, fileFormatMetaInfo, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, false, Guid.Empty, Guid.Empty, out spvirusCheckStatus, out text, out etagNew, out flag, out spfileInfo);
			if (spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D448 RID: 54344 RVA: 0x00542DB0 File Offset: 0x00540FB0
		[ClientCallable(IsBeta = true)]
		internal SPFile AddUsingPath([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCollectionAddParameters_Client parameters, Stream contentStream)
		{
			if (path == null)
			{
				throw SPUtility.GetStandardArgumentNullException("path");
			}
			SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
			if (parameters != null)
			{
				spfileCollectionAddParameters.Overwrite = parameters.Overwrite;
				if (parameters.EnsureUniqueFileName)
				{
					path = this.Folder.GetUniqueFilename(path, SPResourcePath.FromDecodedUrl(" ("), SPResourcePath.FromDecodedUrl(")"));
				}
			}
			return this.Add(path, contentStream, spfileCollectionAddParameters);
		}

		// Token: 0x0600D449 RID: 54345 RVA: 0x00542E1C File Offset: 0x0054101C
		[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "4c8472f4-e2ed-4e70-8cb7-f3b000a77e1a")]
		public SPFile Add(string urlOfFile, byte[] file, Hashtable properties, bool overwrite)
		{
			object obj = null;
			long num = 1024L;
			if (overwrite)
			{
				num |= 1L;
			}
			SPUtility.UpdateArrayFromHashtable(ref obj, properties);
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			SPFile spfile;
			using (Stream stream = new MemoryStream(file))
			{
				SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
				string text2;
				bool flag;
				SPFileInfo spfileInfo;
				spfile = this.AddStreamOrBytesInternal(spresourcePath, stream, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, obj, string.Empty, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, false, Guid.Empty, Guid.Empty, out spvirusCheckStatus, out text, out text2, out flag, out spfileInfo);
			}
			if (spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(text);
			}
			return spfile;
		}

		// Token: 0x0600D44A RID: 54346 RVA: 0x00542EC8 File Offset: 0x005410C8
		[PoundPercentUnsafe("Use AddStreamInternal(SPResourcePath, Stream, SPFileStreamManager, ...) instead", "c6a0d9c3-d7fc-4479-b173-3a73da5414f5")]
		internal SPFile AddStreamInternal(string urlOfFile, Stream stream, SPFileStreamManager spfmgr, bool bIsMigrate, bool bIsPublish, bool bcheckRequiredProps, bool bAutoCheckoutOnInvalidData, bool bForceCreateVersion, string lockIdMatch, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, object varProperties, string checkinComment, bool bOverwrite, Stream formatMetadata, string etagToMatch, bool bSyncUpdate, out SPVirusCheckStatus virusCheckStatus, out string virusCheckMessage, out string etagNew)
		{
			this.ValidateUser(createdBy);
			this.ValidateUser(modifiedBy);
			SPResourcePath spresourcePath = SPFileCollection.SanitizeAddFileUrl(urlOfFile);
			return this.AddStreamInternal(spresourcePath, stream, spfmgr, bIsMigrate, bIsPublish, bcheckRequiredProps, bAutoCheckoutOnInvalidData, bForceCreateVersion, lockIdMatch, createdBy, modifiedBy, timeCreated, timeLastModified, varProperties, checkinComment, bOverwrite, formatMetadata, etagToMatch, bSyncUpdate, out virusCheckStatus, out virusCheckMessage, out etagNew);
		}

		// Token: 0x0600D44B RID: 54347 RVA: 0x00542F1C File Offset: 0x0054111C
		internal SPFile AddStreamInternal(SPResourcePath filePath, Stream stream, SPFileStreamManager spfmgr, bool bIsMigrate, bool bIsPublish, bool bcheckRequiredProps, bool bAutoCheckoutOnInvalidData, bool bForceCreateVersion, string lockIdMatch, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, object varProperties, string checkinComment, bool bOverwrite, Stream formatMetadata, string etagToMatch, bool bSyncUpdate, out SPVirusCheckStatus virusCheckStatus, out string virusCheckMessage, out string etagNew)
		{
			string url = this.Web.Url;
			long num = 0L;
			if (bOverwrite)
			{
				num |= 1L;
			}
			if (bIsMigrate)
			{
				num |= 8L;
				if (bIsPublish)
				{
					num |= 16L;
				}
			}
			else
			{
				if (bcheckRequiredProps)
				{
					num |= 2097152L;
				}
				if (bAutoCheckoutOnInvalidData)
				{
					num |= 268435456L;
				}
			}
			if (bForceCreateVersion)
			{
				num |= 4096L;
			}
			if (bSyncUpdate)
			{
				num |= 536870912L;
			}
			this.ValidateUser(createdBy);
			this.ValidateUser(modifiedBy);
			string text = null;
			int num2 = 0;
			if (createdBy != null)
			{
				text = createdBy.LoginName;
				num2 = createdBy.ID;
			}
			string text2 = null;
			int num3 = 0;
			if (modifiedBy != null)
			{
				text2 = modifiedBy.LoginName;
				num3 = modifiedBy.ID;
			}
			bool flag;
			SPFileInfo spfileInfo;
			return this.AddStreamOrBytesInternal(filePath, stream, -1L, spfmgr, num, text, text2, num2, num3, timeCreated, timeLastModified, varProperties, checkinComment, formatMetadata, lockIdMatch, etagToMatch, SPFile.SPLockType.None, null, TimeSpan.Zero, false, Guid.Empty, Guid.Empty, out virusCheckStatus, out virusCheckMessage, out etagNew, out flag, out spfileInfo);
		}

		// Token: 0x0600D44C RID: 54348 RVA: 0x00543010 File Offset: 0x00541210
		private SPFile AddStreamOrBytesInternal(SPResourcePath urlOfFile, Stream file, long fileSizeToSave, SPFileStreamManager spmgr, long fileOpt, string createdBy, string modifiedBy, int createdByID, int modifiedByID, DateTime timeCreated, DateTime timeLastModified, object varProperties, string checkInComment, Stream formatMetadata, string lockIdMatch, string etagToMatch, SPFile.SPLockType lockType, string lockId, TimeSpan lockTimeout, bool validateRequiredFields, Guid bitsSessionId, Guid originatorId, out SPVirusCheckStatus virusCheckStatus, out string virusCheckMessage, out string etagNew, out bool ignoredRequiredProps, out SPFileInfo fileProps)
		{
			bool flag = false;
			SPResourcePath webRelativeUrl = this.Web.GetWebRelativeUrl(urlOfFile, this.m_Folder, true, flag);
			SPFileStream spfileStream = null;
			SPFileStream spfileStream2 = null;
			ignoredRequiredProps = false;
			SPFile spfile = null;
			int num = -1;
			if (file == null && spmgr == null)
			{
				throw SPUtility.GetStandardArgumentNullException("file");
			}
			if (checkInComment == null)
			{
				checkInComment = string.Empty;
			}
			string text = this.Web.Url + '/' + SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrl);
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(text))
			{
				bool flag2 = false;
				byte b;
				try
				{
					Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes lockBytes = null;
					long num2 = -1L;
					if (file != null)
					{
						flag2 = SPFile.CloneStreamIfNeeded(this.Web, file, fileSizeToSave, out spfileStream);
						if (flag2)
						{
							lockBytes = spfileStream.LockBytes;
							num2 = spfileStream.Length;
						}
						else
						{
							Bytes bytes = new BytesFromStream(file);
							lockBytes = new LockBytesFromBytes(bytes);
							num2 = bytes.Length;
						}
					}
					bool flag3 = formatMetadata == null;
					if (flag3)
					{
						spfileStream2 = null;
					}
					else
					{
						spfileStream2 = SPFile.CloneUnknownStreamToSPFileStream(this.Web, formatMetadata);
					}
					if ((fileOpt & 1L) == 0L)
					{
						fileOpt |= 70368744177664L;
					}
					SPFileSaveParams spfileSaveParams = default(SPFileSaveParams);
					spfileSaveParams.PutFileOpt = fileOpt;
					spfileSaveParams.bstrCreatedBy = createdBy;
					spfileSaveParams.bstrModifiedBy = modifiedBy;
					spfileSaveParams.iCreatedByID = createdByID;
					spfileSaveParams.iModifiedByID = modifiedByID;
					spfileSaveParams.varTimeCreated = (ulong)timeCreated.Ticks;
					spfileSaveParams.varTimeLastModified = (ulong)timeLastModified.Ticks;
					spfileSaveParams.varProperties = varProperties;
					spfileSaveParams.bstrCheckinComment = checkInComment;
					spfileSaveParams.bstrLockIdMatch = lockIdMatch;
					spfileSaveParams.bstrEtagToMatch = etagToMatch;
					spfileSaveParams.lockType = (int)lockType;
					spfileSaveParams.lockId = lockId;
					spfileSaveParams.minutes = (int)lockTimeout.TotalMinutes;
					spfileSaveParams.fRefreshLock = 0;
					spfileSaveParams.bValidateReqFields = (validateRequiredFields ? 1 : 0);
					spfileSaveParams.gNewDocId = Guid.Empty;
					spfileSaveParams.PartitionsToDelete = null;
					spfileSaveParams.FileFragmentPartitionsToDelete = null;
					spfileSaveParams.FileFragmentIdToCheck = -1L;
					spfileSaveParams.PartitionIdToCheck = byte.MaxValue;
					spfileSaveParams.virusStatus = 0;
					spfileSaveParams.VirusVendorId = 0;
					spfileSaveParams.BITSSessionId = bitsSessionId;
					spfileSaveParams.OriginatorId = originatorId;
					uint num3;
					int num4;
					this.Web.Request.PutFile(this.Web.Url, SPResourcePath.ToStorePath(webRelativeUrl), (file != null) ? lockBytes : null, (file != null) ? num2 : spmgr.OutputLength, spmgr, (spfileStream2 == null) ? null : spfileStream2.LockBytes, spfileSaveParams, out fileProps, out num3, out virusCheckMessage, out etagNew, out b, out num4, out num);
					ignoredRequiredProps = num4 != 0;
					virusCheckStatus = (SPVirusCheckStatus)num3;
					PerfFileTransfer perfFileTransfer = new PerfFileTransfer(true, num2, fileOpt, flag2, flag3);
					SPSimpleUsageEventLog.WriteLog(perfFileTransfer);
				}
				catch (Exception ex)
				{
					SPFile spfile2 = null;
					try
					{
						spfile2 = this.Web.GetFile(webRelativeUrl);
					}
					catch (Exception)
					{
						spfile2 = null;
					}
					SPException ex2 = ex as SPException;
					if (ex2 != null && (ex2.ErrorCode == -2147023080 || ex2.ErrorCode == -2130239147 || ex2.ErrorCode == -2130245277 || ex2.ErrorCode == -2130575282))
					{
						SPUtility.SetupOverQuotaWorkItem(this.Web);
						ULS.SendTraceTag(5637528U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SpFileCollection created over quota work item for web {0}", new object[] { this.Web.ID });
					}
					else
					{
						ULS.SendTraceTag(5898644U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex.ToString() });
					}
					ULS.PerfmonIncrement(PCID.SPFileCollectionAddFail, 1L);
					if (spfile2 != null && spfile2.Exists)
					{
						throw spfile2.MakeException(ex);
					}
					throw;
				}
				finally
				{
					if (spfileStream != null)
					{
						spfileStream.Close();
					}
					if (spfileStream2 != null)
					{
						spfileStream2.Close();
					}
					this.SetParentFolderAsDirty();
				}
				ULS.PerfmonIncrement(PCID.SPFileCollectionAddSuccess, 1L);
				spfile = this.Web.GetFile(webRelativeUrl, b);
				if (!SPKillSwitch.IsActivated(new Guid("644D41B0-3A97-4BBB-8B19-C3FC5B817D94"), "3/26/2018", "SNAP_CachePropsForAuditing"))
				{
					if (num != -1)
					{
						spfile.PrincipalCount = num;
					}
					spfile.UniqueId = fileProps.docId;
				}
			}
			SPFile.WriteFileActivityLog(spfile, SharePointAuditOperation.FileUploaded, null, null, null, default(Guid), default(Guid), false, 0L);
			return spfile;
		}

		// Token: 0x0600D44D RID: 54349 RVA: 0x0054348C File Offset: 0x0054168C
		[PoundPercentUnsafe("Use AddGhosted(string, SPFileCollectionAddWithTemplateParameters) instead", "BC6D300A-BD88-4EC6-AE0C-3764F981AC1C")]
		internal SPFile AddGhosted(string sourceFilePath, string targetFilePath, bool bIsPublishing)
		{
			this.ValidateAddGhostedParams(targetFilePath);
			SPFileCollectionAddWithTemplateParameters spfileCollectionAddWithTemplateParameters = new SPFileCollectionAddWithTemplateParameters(sourceFilePath);
			spfileCollectionAddWithTemplateParameters.ForcePublish = bIsPublishing;
			return this.AddGhostedCore(SPResourcePath.FromLegacyUrl(targetFilePath), spfileCollectionAddWithTemplateParameters);
		}

		// Token: 0x0600D44E RID: 54350 RVA: 0x005434BC File Offset: 0x005416BC
		private void ValidateAddGhostedParams(string targetFilePath)
		{
			if (string.IsNullOrEmpty(targetFilePath))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(859204474U, ULSCat.msoulscat_WSS_Files, "targetFilePath", typeof(ArgumentNullException));
			}
			if (!targetFilePath.StartsWith("/"))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(859204706U, ULSCat.msoulscat_WSS_Files, "targetFilePath", typeof(ArgumentException), "ServerRelativeUrlRequired", new object[] { "targetFilePath" });
			}
		}

		// Token: 0x0600D44F RID: 54351 RVA: 0x00543530 File Offset: 0x00541730
		internal SPFile AddGhosted(string sourceFilePath, SPResourcePath targetFilePath, bool bIsPublishing)
		{
			this.ValidateAddGhostedParams(SPResourcePath.ToDecodedUrl(targetFilePath));
			return this.AddGhostedCore(targetFilePath, new SPFileCollectionAddWithTemplateParameters(sourceFilePath)
			{
				ForcePublish = bIsPublishing
			});
		}

		// Token: 0x0600D450 RID: 54352 RVA: 0x00543560 File Offset: 0x00541760
		private SPFile AddGhostedCore(SPResourcePath targetFilePath, SPFileCollectionAddWithTemplateParameters parameters)
		{
			long num = 0L;
			Guid guid = Guid.NewGuid();
			if (parameters == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(859204472U, ULSCat.msoulscat_WSS_Files, "parameters", typeof(ArgumentNullException));
			}
			if (this.Folder == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(859204712U, ULSCat.msoulscat_WSS_Files, "CantCreateSPFileWithoutSPFolder", new object[] { SPResourcePath.ToDecodedUrl(targetFilePath) });
			}
			if (parameters.ForceRequiredCheckout)
			{
				num |= 1099511627776L;
			}
			bool flag = this.InDocumentLibrary;
			Guid guid2;
			if (flag)
			{
				guid2 = this.Folder.ContainingDocumentLibrary;
				string text = this.Folder.ParentList.RootFolder + "/" + "Forms";
				if (SPUtility.StsCompareStrings(this.Folder.Url, text) || SPUtility.StsStartsWith(this.Folder.Url, text + "/"))
				{
					flag = false;
				}
			}
			else
			{
				if (this.Folder.ParentList == null)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(859204713U, ULSCat.msoulscat_WSS_Files, "CantCreateSPFileWithTemplateWithoutList", new object[] { SPResourcePath.ToDecodedUrl(targetFilePath) });
				}
				guid2 = this.Folder.ParentList.ID;
			}
			if (guid2.Equals(Guid.Empty))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(859204714U, ULSCat.msoulscat_WSS_Files, "CantCreateSPFileWithTemplateWithoutList", new object[] { SPResourcePath.ToDecodedUrl(targetFilePath) });
			}
			ULS.SendTraceTag(2020434538U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Attempting to create ghosted file: source: {0}, target: {1}, list: {2}", new object[]
			{
				parameters.TemplateFilePath,
				SPResourcePath.ToDecodedUrl(targetFilePath),
				guid2.ToString("B")
			});
			try
			{
				SPResourcePath webRelativeUrlFromUrl = this.Web.GetWebRelativeUrlFromUrl(targetFilePath, true, false);
				this.Web.Request.SetGhostedFile(parameters.TemplateFilePath, (byte)this.Web.Site.CompatibilityLevel, 0, ref guid2, ref guid, 0, 0, null, SPResourcePath.ToDecodedUrl(targetFilePath), SPResourcePath.ToDecodedUrl(webRelativeUrlFromUrl), flag, false, parameters.ForcePublish, null, num);
			}
			catch (SPException ex)
			{
				if (SPWin32ErrorHelper.HresultFromWin32(80U) == (uint)ex.ErrorCode)
				{
					SPUtility.TraceMessageFromResourceWithTraceTag(964326245U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "DataFileExists", new object[] { targetFilePath });
				}
				throw;
			}
			finally
			{
				this.SetParentFolderAsDirty();
			}
			return new SPFile(this.Web, guid);
		}

		// Token: 0x0600D451 RID: 54353 RVA: 0x005437CC File Offset: 0x005419CC
		public void Delete(string urlOfFile)
		{
			this[urlOfFile].Delete();
		}

		// Token: 0x0600D452 RID: 54354 RVA: 0x005437DA File Offset: 0x005419DA
		private void ValidateUser(SPUser user)
		{
			if (user != null && user.SiteId != this.Web.Site.ID)
			{
				throw SPUtility.GetStandardArgumentException("user");
			}
		}

		// Token: 0x0600D453 RID: 54355 RVA: 0x00543808 File Offset: 0x00541A08
		private static SPResourcePath SanitizeAddFileUrl(string fileUrl)
		{
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(fileUrl, true);
			return SPResourcePath.FromDecodedUrl(text);
		}

		// Token: 0x0400867A RID: 34426
		private readonly SPWeb m_Web;

		// Token: 0x0400867B RID: 34427
		private readonly SPFolder m_Folder;

		// Token: 0x0400867C RID: 34428
		private static Guid ReuseAddStreamOverloadKillSwitchId = new Guid("ce93799a-563c-44c4-ae20-0a34b7bdb4e0");
	}
}

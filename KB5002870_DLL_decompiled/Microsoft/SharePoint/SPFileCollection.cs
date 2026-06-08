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

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileCollection", ServerTypeId = "{d367b17c-170b-4691-a1e3-8bccf7686ce4}", CollectionIndexerMethodClientName = "GetByUrl", CollectionChildItemType = typeof(SPFile), SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFileCollection : SPBaseCollection
{
	private readonly SPWeb m_Web;

	private readonly SPFolder m_Folder;

	private static Guid ReuseAddStreamOverloadKillSwitchId = new Guid("ce93799a-563c-44c4-ae20-0a34b7bdb4e0");

	internal override bool IsDirty => !m_Folder.m_bFilesAndFoldersInited;

	public SPWeb Web => m_Web;

	public SPFolder Folder => m_Folder;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			m_Folder.EnsureFileFolderData();
			return m_Folder.m_NumberOfFiles;
		}
	}

	internal bool InDocumentLibrary => Guid.Empty != DocumentLibraryId;

	internal Guid DocumentLibraryId => m_Folder.ContainingDocumentLibrary;

	internal SPDocumentLibrary DocumentLibrary
	{
		get
		{
			if (InDocumentLibrary)
			{
				return Web.Lists.GetListById(DocumentLibraryId, bThrowException: true) as SPDocumentLibrary;
			}
			return null;
		}
	}

	public SPFile this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException("iIndex");
			}
			return new SPFile(this, iIndex);
		}
	}

	public SPFile this[string urlOfFile]
	{
		get
		{
			if (string.IsNullOrEmpty(urlOfFile))
			{
				throw SPUtility.GetStandardArgumentException("urlOfFile");
			}
			SPFile fileByUrlNoThrow = GetFileByUrlNoThrow(urlOfFile);
			if (fileByUrlNoThrow != null)
			{
				return fileByUrlNoThrow;
			}
			throw SPUtility.GetStandardArgumentException("urlOfFile");
		}
	}

	internal SPFileCollection(SPWeb web, SPFolder folder)
	{
		m_Web = web;
		m_Folder = folder;
	}

	internal SPListItem GetItem(string strFileRef)
	{
		return m_Folder.GetItem(strFileRef);
	}

	internal void SetParentFolderAsDirty()
	{
		m_Folder.m_bFilesAndFoldersInited = false;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		m_Folder.EnsureFileFolderData();
	}

	[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
	[PoundPercentUnsafe("Use GetByPath(SPResourcePath) instead", "67cc59be-4825-4f40-bcac-7a5aad56b4f3")]
	internal SPFile GetByUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw SPUtility.GetStandardArgumentException("url");
		}
		SPResourcePath path = SanitizeAddFileUrl(url);
		return GetByPath(path);
	}

	internal SPFile GetByPath(SPResourcePath path, bool bAllowExpensiveFolderEnumeration = true)
	{
		if (SPResourcePath.IsNullOrEmpty(path))
		{
			throw SPUtility.GetStandardArgumentException("path");
		}
		SPFile fileByPathNoThrow = GetFileByPathNoThrow(path, bAllowExpensiveFolderEnumeration);
		if (fileByPathNoThrow != null)
		{
			return fileByPathNoThrow;
		}
		ULS.SendTraceTag(2216091u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The file {0} does not exist.", path);
		throw new FileNotFoundException();
	}

	internal SPFile GetFileByUrlNoThrow(string urlOfFile)
	{
		SPResourcePath filePath = SanitizeAddFileUrl(urlOfFile);
		return GetFileByPathNoThrow(filePath);
	}

	internal SPFile GetFileByPathNoThrow(SPResourcePath filePath, bool bAllowExpensiveFolderEnumeration = true)
	{
		bool canonicalizeUrl = false;
		SPResourcePath webRelativeUrl = Web.GetWebRelativeUrl(filePath, m_Folder, includeQueryString: true, canonicalizeUrl);
		if (!bAllowExpensiveFolderEnumeration && IsDirty)
		{
			ULS.SendTraceTag(37775366u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Avoiding expensive folder enumeration to return a single SPFile");
			try
			{
				SPFile file = Web.GetFile(webRelativeUrl);
				if (file.Exists)
				{
					return file;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(37775366u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Exception occurred while calling Web.GetFile: {0}", ex.ToString());
			}
		}
		else
		{
			for (int i = 0; i < Count; i++)
			{
				if (SPUtility.StsCompareStrings((string)m_Folder.m_Files[0, i], SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrl)))
				{
					return new SPFile(this, i);
				}
			}
		}
		return null;
	}

	[ClientCallableMethod(Name = "GetByUrlOrAddStub", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[PoundPercentUnsafe("Use GetByPathOrAddStub(SPResourcePath) instead", "20a24204-7564-4439-900c-93c115f181bc")]
	internal SPFile GetByUrlOrAddStub(string urlOfFile)
	{
		if (string.IsNullOrEmpty(urlOfFile))
		{
			throw SPUtility.GetStandardArgumentException("urlOfFile");
		}
		return GetByPathOrAddStub(SanitizeAddFileUrl(urlOfFile), createMode: false);
	}

	[ClientCallableMethod(Name = "GetByPathOrAddStub", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPFile GetByPathOrAddStub([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath pathOfFile)
	{
		if (SPResourcePath.IsNullOrEmpty(pathOfFile))
		{
			throw SPUtility.GetStandardArgumentException("pathOfFile");
		}
		return GetByPathOrAddStub(pathOfFile, createMode: false);
	}

	[ClientCallableMethod(Name = "AddStub", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[PoundPercentUnsafe("Use AddStubUsingPath(SPResourcePath) instead", "6c02b34e-a18b-40ab-add6-01c867fe7a14")]
	internal SPFile AddStub(string urlOfFile)
	{
		if (string.IsNullOrEmpty(urlOfFile))
		{
			throw SPUtility.GetStandardArgumentException("urlOfFile");
		}
		return GetByPathOrAddStub(SanitizeAddFileUrl(urlOfFile), createMode: true);
	}

	internal SPFile AddStubUsingPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath pathOfFile)
	{
		return AddStubUsingPath(pathOfFile, null);
	}

	[ClientCallableMethod(Name = "AddStubUsingPath", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPFile AddStubUsingPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath pathOfFile, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCollectionAddParameters_Client parameters)
	{
		if (SPResourcePath.IsNullOrEmpty(pathOfFile))
		{
			throw SPUtility.GetStandardArgumentException("pathOfFile");
		}
		if (parameters != null && parameters.EnsureUniqueFileName)
		{
			pathOfFile = Folder.GetUniqueFilename(pathOfFile, SPResourcePath.FromDecodedUrl(" ("), SPResourcePath.FromDecodedUrl(")"));
		}
		return GetByPathOrAddStub(pathOfFile, createMode: true);
	}

	private SPFile GetByPathOrAddStub(SPResourcePath urlOfFile, bool createMode)
	{
		SPFile sPFile = null;
		try
		{
			Stream file = Stream.Null;
			Hashtable hashtable = new Hashtable();
			hashtable.Add("vti_bitsstubfile", true);
			object o = null;
			SPUtility.UpdateArrayFromHashtable(ref o, hashtable);
			SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
			sPFileCollectionAddParameters.AutoCheckoutOnInvalidData = true;
			sPFileCollectionAddParameters.CheckRequiredFields = true;
			sPFileCollectionAddParameters.Overwrite = false;
			sPFileCollectionAddParameters.PropertiesArray = o;
			SPFileCollectionAddParameters sPFileCollectionAddParameters2 = sPFileCollectionAddParameters;
			if (!SPKillSwitch.IsActivated(SPFile.checkRequiredFieldsKillSwitch, "10/30/2017", "set the check required fields parameter correctly based on doc library and upload state"))
			{
				SPDocumentLibrary documentLibrary = DocumentLibrary;
				if (documentLibrary != null && !documentLibrary.ForceCheckout && createMode)
				{
					sPFileCollectionAddParameters2.CheckRequiredFields = false;
				}
			}
			sPFile = Add(urlOfFile, file, sPFileCollectionAddParameters2);
		}
		catch (SPException ex)
		{
			bool flag = true;
			if (ex.ErrorCode == -2130575257 || ex.ErrorCode == -2130245249)
			{
				sPFile = ((ex.ErrorCode == -2130245249) ? GetByPath(urlOfFile, bAllowExpensiveFolderEnumeration: false) : GetByPath(urlOfFile));
				if (createMode)
				{
					bool flag2 = false;
					object property = sPFile.GetProperty("vti_bitsstubfile");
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
		return sPFile;
	}

	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the Temp file")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the Temp file")]
	[ClientCallableExceptionConstraint(FixedId = "9", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "Temp file is not locked")]
	[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ResourceUsageHints = ResourceUsageHints.LongOperation, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPFile Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCreationInformation parameters)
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
			return Add(url, parameters.ContentStream, parameters.Overwrite);
		}
		byte[] content = parameters.Content;
		return Add(url, content, parameters.Overwrite);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "22043be5-0b23-42c4-9b61-1f72e3ee76d0")]
	public SPFile Add(string urlOfFile, byte[] file)
	{
		return Add(urlOfFile, file, overwrite: false, string.Empty, checkRequiredFields: false);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "10e61772-10a9-4c2b-b860-1db26934497c")]
	public SPFile Add(string urlOfFile, byte[] file, Hashtable properties)
	{
		return Add(urlOfFile, file, properties, overwrite: false);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "6b7a23eb-ab7e-46c9-864d-9c897b4e229b")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file, Hashtable properties)
	{
		return Add(urlOfFile, file, properties, overwrite: false);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "0ddeba9e-e53e-456c-a84f-9d371e2b5958")]
	public SPFile Add(string urlOfFile, byte[] file, bool overwrite)
	{
		return Add(urlOfFile, file, overwrite, string.Empty, checkRequiredFields: false);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "7aa0d937-f635-40c3-a0ac-bdc420e1062e")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file)
	{
		return Add(urlOfFile, file, overwrite: false, string.Empty, checkRequiredFields: false);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "b3b30afa-d1fb-4827-9966-74cb3767f0a1")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file, bool overwrite)
	{
		return Add(urlOfFile, file, overwrite, string.Empty, checkRequiredFields: false);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "727ce984-0340-40cd-85b0-fa73eff0dd4e")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file, Hashtable properties, bool overwrite)
	{
		return Add(urlOfFile, file, properties, overwrite, requireWebFilePermissions: true);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "a8532601-ea53-4405-81cf-1bc768512764")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPFile Add(string urlOfFile, Stream file, Hashtable properties, bool overwrite, bool requireWebFilePermissions)
	{
		object o = null;
		long num = 1024L;
		if (overwrite)
		{
			num |= 1;
		}
		long num2 = 2147483648L;
		if (!requireWebFilePermissions)
		{
			num |= num2;
		}
		SPUtility.UpdateArrayFromHashtable(ref o, properties);
		SPResourcePath urlOfFile2 = SanitizeAddFileUrl(urlOfFile);
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		string etagNew;
		bool ignoredRequiredProps;
		SPFileInfo fileProps;
		SPFile result = AddStreamOrBytesInternal(urlOfFile2, file, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, o, string.Empty, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, validateRequiredFields: false, Guid.Empty, Guid.Empty, out virusCheckStatus, out virusCheckMessage, out etagNew, out ignoredRequiredProps, out fileProps);
		if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "49b65bd1-21ca-4b7a-8ad3-05540a6bf716")]
	public SPFile Add(string urlOfFile, byte[] file, bool overwrite, string checkInComment, bool checkRequiredFields)
	{
		long num = 0L;
		if (overwrite)
		{
			num |= 1;
		}
		if (checkRequiredFields)
		{
			num |= 0x200000;
		}
		SPFile result;
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		using (Stream file2 = new MemoryStream(file))
		{
			SPResourcePath urlOfFile2 = SanitizeAddFileUrl(urlOfFile);
			result = AddStreamOrBytesInternal(urlOfFile2, file2, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, null, checkInComment, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, validateRequiredFields: false, Guid.Empty, Guid.Empty, out virusCheckStatus, out virusCheckMessage, out var _, out var _, out var _);
		}
		if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "ffe400a5-caeb-4bbd-b64c-60d2597ce427")]
	public SPFile Add(string urlOfFile, byte[] file, SPFileCollectionAddParameters parameters)
	{
		SPResourcePath filePath = SanitizeAddFileUrl(urlOfFile);
		using MemoryStream file2 = new MemoryStream(file);
		return Add(filePath, file2, parameters);
	}

	public SPFile Add(SPResourcePath filePath, byte[] file, SPFileCollectionAddParameters parameters)
	{
		if (!SPKillSwitch.IsActivated(ReuseAddStreamOverloadKillSwitchId, "8/3/2017", "SNAP_ReuseAddStreamOverload"))
		{
			using (MemoryStream file2 = new MemoryStream(file))
			{
				return Add(filePath, file2, parameters);
			}
		}
		bool ignoredRequiredProps = false;
		if (parameters == null)
		{
			throw SPUtility.GetStandardArgumentNullException("parameters");
		}
		long num = 0L;
		if (parameters.Overwrite)
		{
			num |= 1;
		}
		if (parameters.ForceRequiredCheckout)
		{
			num |= 0x10000000000L;
		}
		if (parameters.CheckRequiredFields)
		{
			num |= 0x200000;
		}
		if (parameters.AutoCheckoutOnInvalidData)
		{
			num |= 0x10000000;
		}
		long num2 = 2147483648L;
		if (!parameters.RequireWebFilePermissions)
		{
			num |= num2;
		}
		if (parameters.FailIfRequiredCheckout)
		{
			num |= 4;
		}
		if (parameters.SyncUpdate)
		{
			num |= 0x20000000;
		}
		if (parameters.LastModifiedTime != DateTime.MinValue)
		{
			num |= 0x20;
		}
		if (parameters.PersistBITSStreamInfo)
		{
			num |= 0x2000000000L;
		}
		SPFile result;
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		string etagNew;
		SPFileInfo fileProps;
		using (Stream file3 = new MemoryStream(file))
		{
			result = AddStreamOrBytesInternal(filePath, file3, -1L, null, num, null, null, 0, 0, DateTime.MinValue, parameters.LastModifiedTime, parameters.PropertiesArray, parameters.CheckInComment, parameters.FileFormatMetaInfo, null, null, parameters.LockType, parameters.LockId, parameters.LockTimeout, parameters.ValidateRequiredFields, parameters.BITSSessionId, parameters.OriginatorId, out virusCheckStatus, out virusCheckMessage, out etagNew, out ignoredRequiredProps, out fileProps);
		}
		parameters.OutVirusCheckStatus = virusCheckStatus;
		parameters.OutVirusCheckMessage = virusCheckMessage;
		parameters.OutETag = etagNew;
		parameters.OutIgnoredRequiredProperties = ignoredRequiredProps;
		parameters.OutBITSStreamInfo = (string.IsNullOrEmpty(fileProps.strBITSInfo) ? null : SPFileBITSStreamInfo.FromString(fileProps.strBITSInfo));
		if (parameters.ThrowOnVirusFound && virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "58ec8b94-a8e6-4bcc-8f3a-818b43d4df93")]
	public SPFile Add(string urlOfFile, byte[] file, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified)
	{
		return Add(urlOfFile, file, null, createdBy, modifiedBy, timeCreated, timeLastModified, overwrite: true);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "9ef20845-ce23-4a29-8108-50fd0c6b9eb4")]
	public SPFile Add(string urlOfFile, byte[] file, Hashtable properties, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, bool overwrite)
	{
		if (createdBy == null || modifiedBy == null)
		{
			throw SPUtility.GetStandardArgumentException("createdBy, modifiedBy");
		}
		ValidateUser(createdBy);
		ValidateUser(modifiedBy);
		_ = Web.Url;
		long num = 8L;
		if (overwrite)
		{
			num |= 1;
		}
		object o = null;
		SPUtility.UpdateArrayFromHashtable(ref o, properties);
		SPFile result;
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		using (Stream file2 = new MemoryStream(file))
		{
			SPResourcePath urlOfFile2 = SanitizeAddFileUrl(urlOfFile);
			result = AddStreamOrBytesInternal(urlOfFile2, file2, -1L, null, num, createdBy.LoginName, modifiedBy.LoginName, createdBy.ID, modifiedBy.ID, timeCreated, timeLastModified, o, string.Empty, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, validateRequiredFields: false, Guid.Empty, Guid.Empty, out virusCheckStatus, out virusCheckMessage, out var _, out var _, out var _);
		}
		if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "7a04aebe-a964-4a73-8fbf-614987f34ffe")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified)
	{
		return Add(urlOfFile, file, null, createdBy, modifiedBy, timeCreated, timeLastModified, string.Empty, overwrite: true);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "1aef8101-0199-4507-9e85-acfc6e9ac143")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file, Hashtable properties, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, string checkInComment, bool overwrite)
	{
		return Add(urlOfFile, file, properties, createdBy, modifiedBy, timeCreated, timeLastModified, checkInComment, overwrite, requireWebFilePermissions: true);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, Hashtable, SPUser, SPUser, DateTime, DateTime, string, bool, bool) instead", ID = "1ed9564f-4356-4adf-8ee8-5620d35c70e5")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPFile Add(string urlOfFile, Stream file, Hashtable properties, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, string checkInComment, bool overwrite, bool requireWebFilePermissions)
	{
		if (createdBy == null || modifiedBy == null)
		{
			throw SPUtility.GetStandardArgumentException("createdBy, modifiedBy");
		}
		SPResourcePath filePath = SanitizeAddFileUrl(urlOfFile);
		return Add(filePath, file, properties, createdBy, modifiedBy, timeCreated, timeLastModified, checkInComment, overwrite, requireWebFilePermissions);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPFile Add(SPResourcePath filePath, Stream file, Hashtable properties, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, string checkInComment, bool overwrite, bool requireWebFilePermissions)
	{
		if (createdBy == null || modifiedBy == null)
		{
			throw SPUtility.GetStandardArgumentException("createdBy, modifiedBy");
		}
		object o = null;
		long num = 1024L;
		if (overwrite)
		{
			num |= 1;
		}
		long num2 = 2147483648L;
		if (!requireWebFilePermissions)
		{
			num |= num2;
		}
		SPUtility.UpdateArrayFromHashtable(ref o, properties);
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		string etagNew;
		SPFile result = AddStreamInternal(filePath, file, null, bIsMigrate: true, bIsPublish: false, bcheckRequiredProps: false, bAutoCheckoutOnInvalidData: false, bForceCreateVersion: false, null, createdBy, modifiedBy, timeCreated, timeLastModified, o, checkInComment, overwrite, null, null, bSyncUpdate: false, out virusCheckStatus, out virusCheckMessage, out etagNew);
		if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return result;
	}

	[ClientCallableMethod(Name = "AddTemplateFile", ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, SPFileCollectionAddWithTemplateParameters) instead", ID = "db224b88-eeda-4182-af22-63437924c944")]
	public SPFile Add([ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.NotNull, Value = "The urlOfFile must not be null")][ClientCallableConstraint(FixedId = "b", Type = ClientCallableConstraintType.NotEmpty, Value = "The urlOfFile must not be empty")] string urlOfFile, [ClientCallableConstraint(FixedId = "c", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Expression = "{1} == TemplateFileType.StandardPage || {1} == TemplateFileType.WikiPage || {1} == TemplateFileType.FormPage || {1} == TemplateFileType.ClientSidePage", Value = "The templateFileType must be Standard or Wiki or Form or ClientSidePage")] SPTemplateFileType templateFileType)
	{
		return Add(SPResourcePath.FromLegacyUrl(urlOfFile), new SPFileCollectionAddWithTemplateParameters(templateFileType));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(SPResourcePath urlOfFile, SPFileCollectionAddWithTemplateParameters parameters)
	{
		if (SPResourcePath.IsNullOrEmpty(urlOfFile))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(859204468u, ULSCat.msoulscat_WSS_Files, "urlOfFile", typeof(ArgumentNullException));
		}
		if (parameters == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(21594627u, ULSCat.msoulscat_WSS_Files, "parameters", typeof(ArgumentNullException));
		}
		if (!urlOfFile.DecodedUrl.StartsWith("/"))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(21594628u, ULSCat.msoulscat_WSS_Files, "targetFilePath", typeof(ArgumentException), "ServerRelativeUrlRequired", "targetFilePath");
		}
		return AddGhostedCore(urlOfFile, parameters);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "e0fcb3f5-6044-4863-9e51-93cadb3f6b1a")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file, SPFileCollectionAddParameters parameters)
	{
		if (parameters == null)
		{
			throw SPUtility.GetStandardArgumentNullException("parameters");
		}
		SPResourcePath filePath = SanitizeAddFileUrl(urlOfFile);
		return Add(filePath, file, parameters);
	}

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
			num |= 1;
		}
		if (parameters.ForceRequiredCheckout)
		{
			num |= 0x10000000000L;
		}
		if (parameters.CheckRequiredFields)
		{
			num |= 0x200000;
		}
		if (parameters.AutoCheckoutOnInvalidData)
		{
			num |= 0x10000000;
		}
		if (parameters.CreateParentFolder)
		{
			num |= 2;
		}
		long num2 = 2147483648L;
		if (!parameters.RequireWebFilePermissions)
		{
			num |= num2;
		}
		if (parameters.FailIfRequiredCheckout)
		{
			num |= 4;
		}
		if (parameters.SyncUpdate)
		{
			num |= 0x20000000;
		}
		if (parameters.TimeCreated != DateTime.MinValue)
		{
			num |= 0x40;
		}
		if (parameters.LastModifiedTime != DateTime.MinValue)
		{
			num |= 0x20;
		}
		if (parameters.PersistBITSStreamInfo)
		{
			num |= 0x2000000000L;
		}
		if (parameters.DemoteProperties)
		{
			num |= 0x400;
		}
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		string etagNew;
		bool ignoredRequiredProps;
		SPFileInfo fileProps;
		SPFile sPFile = AddStreamOrBytesInternal(filePath, file, parameters.FileSizeToSave, parameters.FileStreamManager, num, null, null, 0, 0, parameters.TimeCreated, parameters.LastModifiedTime, parameters.PropertiesArray, parameters.CheckInComment, parameters.FileFormatMetaInfo, null, null, parameters.LockType, parameters.LockId, parameters.LockTimeout, parameters.ValidateRequiredFields, parameters.BITSSessionId, parameters.OriginatorId, out virusCheckStatus, out virusCheckMessage, out etagNew, out ignoredRequiredProps, out fileProps);
		if (parameters.TimeCreated != DateTime.MinValue)
		{
			ULS.SendTraceTag(18494560u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Created file with timeCreated: SiteId={0}, DocId={1}, TimeCreated={2}, TimeLastModifed={3}.", sPFile.SiteId, sPFile.NewDocId, parameters.TimeCreated.ToString(), parameters.LastModifiedTime.ToString());
		}
		parameters.OutVirusCheckStatus = virusCheckStatus;
		parameters.OutVirusCheckMessage = virusCheckMessage;
		parameters.OutETag = etagNew;
		parameters.OutIgnoredRequiredProperties = ignoredRequiredProps;
		parameters.OutBITSStreamInfo = (string.IsNullOrEmpty(fileProps.strBITSInfo) ? null : SPFileBITSStreamInfo.FromString(fileProps.strBITSInfo));
		if (parameters.ThrowOnVirusFound && virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return sPFile;
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "6de3c1f4-e7b2-4e7e-9692-9bb25ef00376")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file, bool overwrite, string checkInComment, bool checkRequiredFields)
	{
		long num = 0L;
		if (overwrite)
		{
			num |= 1;
		}
		if (checkRequiredFields)
		{
			num |= 0x200000;
		}
		SPResourcePath urlOfFile2 = SanitizeAddFileUrl(urlOfFile);
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		string etagNew;
		bool ignoredRequiredProps;
		SPFileInfo fileProps;
		SPFile result = AddStreamOrBytesInternal(urlOfFile2, file, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, null, checkInComment, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, validateRequiredFields: false, Guid.Empty, Guid.Empty, out virusCheckStatus, out virusCheckMessage, out etagNew, out ignoredRequiredProps, out fileProps);
		if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "8b1e9f14-c95a-4ee5-80d7-73ccc09d810e")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public SPFile Add(string urlOfFile, Stream file, bool overwrite, bool checkRequiredFields, Stream fileFormatMetaInfo, out string etagNew)
	{
		long num = 0L;
		if (overwrite)
		{
			num |= 1;
		}
		if (checkRequiredFields)
		{
			num |= 0x200000;
		}
		SPResourcePath urlOfFile2 = SanitizeAddFileUrl(urlOfFile);
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		bool ignoredRequiredProps;
		SPFileInfo fileProps;
		SPFile result = AddStreamOrBytesInternal(urlOfFile2, file, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, null, null, fileFormatMetaInfo, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, validateRequiredFields: false, Guid.Empty, Guid.Empty, out virusCheckStatus, out virusCheckMessage, out etagNew, out ignoredRequiredProps, out fileProps);
		if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return result;
	}

	[ClientCallable(IsBeta = true)]
	internal SPFile AddUsingPath([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCollectionAddParameters_Client parameters, Stream contentStream)
	{
		if (path == null)
		{
			throw SPUtility.GetStandardArgumentNullException("path");
		}
		SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
		if (parameters != null)
		{
			sPFileCollectionAddParameters.Overwrite = parameters.Overwrite;
			if (parameters.EnsureUniqueFileName)
			{
				path = Folder.GetUniqueFilename(path, SPResourcePath.FromDecodedUrl(" ("), SPResourcePath.FromDecodedUrl(")"));
			}
		}
		return Add(path, contentStream, sPFileCollectionAddParameters);
	}

	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, Stream, SPFileCollectionAddParameters) instead", ID = "4c8472f4-e2ed-4e70-8cb7-f3b000a77e1a")]
	public SPFile Add(string urlOfFile, byte[] file, Hashtable properties, bool overwrite)
	{
		object o = null;
		long num = 1024L;
		if (overwrite)
		{
			num |= 1;
		}
		SPUtility.UpdateArrayFromHashtable(ref o, properties);
		SPFile result;
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		using (Stream file2 = new MemoryStream(file))
		{
			SPResourcePath urlOfFile2 = SanitizeAddFileUrl(urlOfFile);
			result = AddStreamOrBytesInternal(urlOfFile2, file2, -1L, null, num, null, null, 0, 0, DateTime.MinValue, DateTime.MinValue, o, string.Empty, null, null, null, SPFile.SPLockType.None, null, TimeSpan.Zero, validateRequiredFields: false, Guid.Empty, Guid.Empty, out virusCheckStatus, out virusCheckMessage, out var _, out var _, out var _);
		}
		if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
		{
			throw new SPException(virusCheckMessage);
		}
		return result;
	}

	[PoundPercentUnsafe("Use AddStreamInternal(SPResourcePath, Stream, SPFileStreamManager, ...) instead", "c6a0d9c3-d7fc-4479-b173-3a73da5414f5")]
	internal SPFile AddStreamInternal(string urlOfFile, Stream stream, SPFileStreamManager spfmgr, bool bIsMigrate, bool bIsPublish, bool bcheckRequiredProps, bool bAutoCheckoutOnInvalidData, bool bForceCreateVersion, string lockIdMatch, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, object varProperties, string checkinComment, bool bOverwrite, Stream formatMetadata, string etagToMatch, bool bSyncUpdate, out SPVirusCheckStatus virusCheckStatus, out string virusCheckMessage, out string etagNew)
	{
		ValidateUser(createdBy);
		ValidateUser(modifiedBy);
		SPResourcePath filePath = SanitizeAddFileUrl(urlOfFile);
		return AddStreamInternal(filePath, stream, spfmgr, bIsMigrate, bIsPublish, bcheckRequiredProps, bAutoCheckoutOnInvalidData, bForceCreateVersion, lockIdMatch, createdBy, modifiedBy, timeCreated, timeLastModified, varProperties, checkinComment, bOverwrite, formatMetadata, etagToMatch, bSyncUpdate, out virusCheckStatus, out virusCheckMessage, out etagNew);
	}

	internal SPFile AddStreamInternal(SPResourcePath filePath, Stream stream, SPFileStreamManager spfmgr, bool bIsMigrate, bool bIsPublish, bool bcheckRequiredProps, bool bAutoCheckoutOnInvalidData, bool bForceCreateVersion, string lockIdMatch, SPUser createdBy, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, object varProperties, string checkinComment, bool bOverwrite, Stream formatMetadata, string etagToMatch, bool bSyncUpdate, out SPVirusCheckStatus virusCheckStatus, out string virusCheckMessage, out string etagNew)
	{
		_ = Web.Url;
		long num = 0L;
		if (bOverwrite)
		{
			num |= 1;
		}
		if (bIsMigrate)
		{
			num |= 8;
			if (bIsPublish)
			{
				num |= 0x10;
			}
		}
		else
		{
			if (bcheckRequiredProps)
			{
				num |= 0x200000;
			}
			if (bAutoCheckoutOnInvalidData)
			{
				num |= 0x10000000;
			}
		}
		if (bForceCreateVersion)
		{
			num |= 0x1000;
		}
		if (bSyncUpdate)
		{
			num |= 0x20000000;
		}
		ValidateUser(createdBy);
		ValidateUser(modifiedBy);
		string createdBy2 = null;
		int createdByID = 0;
		if (createdBy != null)
		{
			createdBy2 = createdBy.LoginName;
			createdByID = createdBy.ID;
		}
		string modifiedBy2 = null;
		int modifiedByID = 0;
		if (modifiedBy != null)
		{
			modifiedBy2 = modifiedBy.LoginName;
			modifiedByID = modifiedBy.ID;
		}
		bool ignoredRequiredProps;
		SPFileInfo fileProps;
		return AddStreamOrBytesInternal(filePath, stream, -1L, spfmgr, num, createdBy2, modifiedBy2, createdByID, modifiedByID, timeCreated, timeLastModified, varProperties, checkinComment, formatMetadata, lockIdMatch, etagToMatch, SPFile.SPLockType.None, null, TimeSpan.Zero, validateRequiredFields: false, Guid.Empty, Guid.Empty, out virusCheckStatus, out virusCheckMessage, out etagNew, out ignoredRequiredProps, out fileProps);
	}

	private SPFile AddStreamOrBytesInternal(SPResourcePath urlOfFile, Stream file, long fileSizeToSave, SPFileStreamManager spmgr, long fileOpt, string createdBy, string modifiedBy, int createdByID, int modifiedByID, DateTime timeCreated, DateTime timeLastModified, object varProperties, string checkInComment, Stream formatMetadata, string lockIdMatch, string etagToMatch, SPFile.SPLockType lockType, string lockId, TimeSpan lockTimeout, bool validateRequiredFields, Guid bitsSessionId, Guid originatorId, out SPVirusCheckStatus virusCheckStatus, out string virusCheckMessage, out string etagNew, out bool ignoredRequiredProps, out SPFileInfo fileProps)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		bool canonicalizeUrl = false;
		SPResourcePath webRelativeUrl = Web.GetWebRelativeUrl(urlOfFile, m_Folder, includeQueryString: true, canonicalizeUrl);
		SPFileStream outStream = null;
		SPFileStream sPFileStream = null;
		ignoredRequiredProps = false;
		SPFile sPFile = null;
		int pcNonLimitedPrincipals = -1;
		if (file == null && spmgr == null)
		{
			throw SPUtility.GetStandardArgumentNullException("file");
		}
		if (checkInComment == null)
		{
			checkInComment = string.Empty;
		}
		string objectId = Web.Url + '/' + SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrl);
		using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(objectId))
		{
			bool flag = false;
			byte piLevel;
			try
			{
				ILockBytes lockBytes = null;
				long num = -1L;
				if (file != null)
				{
					flag = SPFile.CloneStreamIfNeeded(Web, file, fileSizeToSave, out outStream);
					if (flag)
					{
						lockBytes = outStream.LockBytes;
						num = outStream.Length;
					}
					else
					{
						Bytes bytes = new BytesFromStream(file);
						lockBytes = new LockBytesFromBytes(bytes);
						num = bytes.Length;
					}
				}
				bool flag2 = formatMetadata == null;
				sPFileStream = ((!flag2) ? SPFile.CloneUnknownStreamToSPFileStream(Web, formatMetadata) : null);
				if ((fileOpt & 1) == 0)
				{
					fileOpt |= 0x400000000000L;
				}
				SPFileSaveParams sfsp = new SPFileSaveParams
				{
					PutFileOpt = fileOpt,
					bstrCreatedBy = createdBy,
					bstrModifiedBy = modifiedBy,
					iCreatedByID = createdByID,
					iModifiedByID = modifiedByID,
					varTimeCreated = (ulong)timeCreated.Ticks,
					varTimeLastModified = (ulong)timeLastModified.Ticks,
					varProperties = varProperties,
					bstrCheckinComment = checkInComment,
					bstrLockIdMatch = lockIdMatch,
					bstrEtagToMatch = etagToMatch,
					lockType = (int)lockType,
					lockId = lockId,
					minutes = (int)lockTimeout.TotalMinutes,
					fRefreshLock = 0,
					bValidateReqFields = (validateRequiredFields ? 1 : 0),
					gNewDocId = Guid.Empty,
					PartitionsToDelete = null,
					FileFragmentPartitionsToDelete = null,
					FileFragmentIdToCheck = -1L,
					PartitionIdToCheck = byte.MaxValue,
					virusStatus = 0,
					VirusVendorId = 0,
					BITSSessionId = bitsSessionId,
					OriginatorId = originatorId
				};
				Web.Request.PutFile(Web.Url, SPResourcePath.ToStorePath(webRelativeUrl), (file != null) ? lockBytes : null, (file != null) ? num : spmgr.OutputLength, spmgr, sPFileStream?.LockBytes, sfsp, out fileProps, out var pdwVirusCheckStatus, out virusCheckMessage, out etagNew, out piLevel, out var pbIgnoredReqProps, out pcNonLimitedPrincipals);
				ignoredRequiredProps = pbIgnoredReqProps != 0;
				virusCheckStatus = (SPVirusCheckStatus)pdwVirusCheckStatus;
				PerfFileTransfer usageEvent = new PerfFileTransfer(pIsUpload: true, num, fileOpt, flag, flag2);
				SPSimpleUsageEventLog.WriteLog(usageEvent);
			}
			catch (Exception ex)
			{
				SPFile sPFile2 = null;
				try
				{
					sPFile2 = Web.GetFile(webRelativeUrl);
				}
				catch (Exception)
				{
					sPFile2 = null;
				}
				if (ex is SPException ex3 && (ex3.ErrorCode == -2147023080 || ex3.ErrorCode == -2130239147 || ex3.ErrorCode == -2130245277 || ex3.ErrorCode == -2130575282))
				{
					SPUtility.SetupOverQuotaWorkItem(Web);
					ULS.SendTraceTag(5637528u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SpFileCollection created over quota work item for web {0}", Web.ID);
				}
				else
				{
					ULS.SendTraceTag(5898644u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Exception : {0}", ex.ToString());
				}
				ULS.PerfmonIncrement(PCID.SPFileCollectionAddFail, 1L);
				if (sPFile2 != null && sPFile2.Exists)
				{
					throw sPFile2.MakeException(ex);
				}
				throw;
			}
			finally
			{
				outStream?.Close();
				sPFileStream?.Close();
				SetParentFolderAsDirty();
			}
			ULS.PerfmonIncrement(PCID.SPFileCollectionAddSuccess, 1L);
			sPFile = Web.GetFile(webRelativeUrl, piLevel);
			if (!SPKillSwitch.IsActivated(new Guid("644D41B0-3A97-4BBB-8B19-C3FC5B817D94"), "3/26/2018", "SNAP_CachePropsForAuditing"))
			{
				if (pcNonLimitedPrincipals != -1)
				{
					sPFile.PrincipalCount = pcNonLimitedPrincipals;
				}
				sPFile.UniqueId = fileProps.docId;
			}
		}
		SPFile.WriteFileActivityLog(sPFile, SharePointAuditOperation.FileUploaded, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
		return sPFile;
	}

	[PoundPercentUnsafe("Use AddGhosted(string, SPFileCollectionAddWithTemplateParameters) instead", "BC6D300A-BD88-4EC6-AE0C-3764F981AC1C")]
	internal SPFile AddGhosted(string sourceFilePath, string targetFilePath, bool bIsPublishing)
	{
		ValidateAddGhostedParams(targetFilePath);
		SPFileCollectionAddWithTemplateParameters sPFileCollectionAddWithTemplateParameters = new SPFileCollectionAddWithTemplateParameters(sourceFilePath);
		sPFileCollectionAddWithTemplateParameters.ForcePublish = bIsPublishing;
		return AddGhostedCore(SPResourcePath.FromLegacyUrl(targetFilePath), sPFileCollectionAddWithTemplateParameters);
	}

	private void ValidateAddGhostedParams(string targetFilePath)
	{
		if (string.IsNullOrEmpty(targetFilePath))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(859204474u, ULSCat.msoulscat_WSS_Files, "targetFilePath", typeof(ArgumentNullException));
		}
		if (!targetFilePath.StartsWith("/"))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(859204706u, ULSCat.msoulscat_WSS_Files, "targetFilePath", typeof(ArgumentException), "ServerRelativeUrlRequired", "targetFilePath");
		}
	}

	internal SPFile AddGhosted(string sourceFilePath, SPResourcePath targetFilePath, bool bIsPublishing)
	{
		ValidateAddGhostedParams(SPResourcePath.ToDecodedUrl(targetFilePath));
		SPFileCollectionAddWithTemplateParameters sPFileCollectionAddWithTemplateParameters = new SPFileCollectionAddWithTemplateParameters(sourceFilePath);
		sPFileCollectionAddWithTemplateParameters.ForcePublish = bIsPublishing;
		return AddGhostedCore(targetFilePath, sPFileCollectionAddWithTemplateParameters);
	}

	private SPFile AddGhostedCore(SPResourcePath targetFilePath, SPFileCollectionAddWithTemplateParameters parameters)
	{
		long num = 0L;
		bool flag = false;
		Guid pguidDocId = Guid.NewGuid();
		if (parameters == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(859204472u, ULSCat.msoulscat_WSS_Files, "parameters", typeof(ArgumentNullException));
		}
		if (Folder == null)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(859204712u, ULSCat.msoulscat_WSS_Files, "CantCreateSPFileWithoutSPFolder", SPResourcePath.ToDecodedUrl(targetFilePath));
		}
		if (parameters.ForceRequiredCheckout)
		{
			num |= 0x10000000000L;
		}
		flag = InDocumentLibrary;
		Guid pguidListId;
		if (flag)
		{
			pguidListId = Folder.ContainingDocumentLibrary;
			string text = string.Concat(Folder.ParentList.RootFolder, "/", "Forms");
			if (SPUtility.StsCompareStrings(Folder.Url, text) || SPUtility.StsStartsWith(Folder.Url, text + "/"))
			{
				flag = false;
			}
		}
		else
		{
			if (Folder.ParentList == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(859204713u, ULSCat.msoulscat_WSS_Files, "CantCreateSPFileWithTemplateWithoutList", SPResourcePath.ToDecodedUrl(targetFilePath));
			}
			pguidListId = Folder.ParentList.ID;
		}
		if (pguidListId.Equals(Guid.Empty))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(859204714u, ULSCat.msoulscat_WSS_Files, "CantCreateSPFileWithTemplateWithoutList", SPResourcePath.ToDecodedUrl(targetFilePath));
		}
		ULS.SendTraceTag(2020434538u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Attempting to create ghosted file: source: {0}, target: {1}, list: {2}", parameters.TemplateFilePath, SPResourcePath.ToDecodedUrl(targetFilePath), pguidListId.ToString("B"));
		try
		{
			SPResourcePath webRelativeUrlFromUrl = Web.GetWebRelativeUrlFromUrl(targetFilePath, includeQueryString: true, canonicalizeUrl: false);
			Web.Request.SetGhostedFile(parameters.TemplateFilePath, (byte)Web.Site.CompatibilityLevel, 0, ref pguidListId, ref pguidDocId, 0, 0, null, SPResourcePath.ToDecodedUrl(targetFilePath), SPResourcePath.ToDecodedUrl(webRelativeUrlFromUrl), flag, isMigration: false, parameters.ForcePublish, null, num);
		}
		catch (SPException ex)
		{
			if (SPWin32ErrorHelper.HresultFromWin32(80u) == (uint)ex.ErrorCode)
			{
				SPUtility.TraceMessageFromResourceWithTraceTag(964326245u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "DataFileExists", targetFilePath);
			}
			throw;
		}
		finally
		{
			SetParentFolderAsDirty();
		}
		return new SPFile(Web, pguidDocId);
	}

	public void Delete(string urlOfFile)
	{
		this[urlOfFile].Delete();
	}

	private void ValidateUser(SPUser user)
	{
		if (user != null && user.SiteId != Web.Site.ID)
		{
			throw SPUtility.GetStandardArgumentException("user");
		}
	}

	private static SPResourcePath SanitizeAddFileUrl(string fileUrl)
	{
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(fileUrl, includeQueryString: true);
		return SPResourcePath.FromDecodedUrl(path);
	}
}

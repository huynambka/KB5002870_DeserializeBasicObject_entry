using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FolderCollection", ServerTypeId = "{b6b425aa-9e17-4205-a4aa-b82c2c3f884d}", CollectionIndexerMethodClientName = "GetByUrl", CollectionCreateEntityMethodClientName = "Create", CollectionChildItemType = typeof(SPFolder), SampleUrl = "{apiroot}/web/folders", OnQueryingMethodName = "OnQuerying", OnRESTfulQueryingMethodName = "OnRESTfulQuerying")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFolderCollection : SPBaseCollection
{
	private readonly SPWeb m_Web;

	private readonly SPFolder m_Folder;

	internal override bool IsDirty => !m_Folder.m_bFilesAndFoldersInited;

	public SPWeb Web => m_Web;

	public SPFolder Folder => m_Folder;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			m_Folder.EnsureFileFolderData();
			return m_Folder.m_NumberOfSubFolders;
		}
	}

	public SPFolder this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new SPFolder(this, iIndex);
		}
	}

	[PoundPercentUnsafe(Message = "Use this[SPResourcePath folderPath] instead", ID = "37278bc1-ba4d-46f7-a14d-6144fa6d142c")]
	public SPFolder this[string urlOfFolder]
	{
		get
		{
			SPFolder folderByUrl = GetFolderByUrl(urlOfFolder);
			if (folderByUrl == null)
			{
				throw new ArgumentException();
			}
			return folderByUrl;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPFolder this[SPResourcePath folderPath]
	{
		get
		{
			if (folderPath == null)
			{
				throw new ArgumentNullException("folderPath");
			}
			SPFolder folderByPath = GetFolderByPath(folderPath);
			if (folderByPath == null)
			{
				throw new ArgumentException();
			}
			return folderByPath;
		}
	}

	internal SPFolderCollection(SPWeb web, SPFolder folder)
	{
		m_Web = web;
		m_Folder = folder;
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

	[ClientCallableMethod(Name = "GetByUrl", CacheReturnValue = true, OperationType = OperationType.Read)]
	[PoundPercentUnsafe(Message = "Use GetByPath(SPResourcePath path) instead", ID = "4b859285-dd7b-43b9-866e-2ddc522e566b")]
	internal SPFolder GetByUrl_Client(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw SPUtility.GetStandardArgumentException("url");
		}
		SPFolder folderByUrl = GetFolderByUrl(url);
		if (folderByUrl == null)
		{
			ULS.SendTraceTag(2216092u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The folder {0} does not exist.", url);
			throw new DirectoryNotFoundException();
		}
		return folderByUrl;
	}

	[ClientCallableMethod(Name = "GetByPath", OperationType = OperationType.Read)]
	internal SPFolder GetByPath_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path)
	{
		if (SPResourcePath.IsNullOrEmpty(path))
		{
			throw SPUtility.GetStandardArgumentException("path");
		}
		SPFolder folderByPath = GetFolderByPath(path);
		if (folderByPath == null)
		{
			ULS.SendTraceTag(20977039u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The folder {0} does not exist.", path.DecodedUrl);
			throw new DirectoryNotFoundException();
		}
		return folderByPath;
	}

	[PoundPercentUnsafe(Message = "Use GetFolderByPath(SPResourcePath path) instead", ID = "be9f9d6b-1757-4564-8cb7-d823030e7036")]
	internal SPFolder GetFolderByUrl(string urlOfFolder)
	{
		SPResourcePath folderPath = SPResourcePath.FromNonCanonicalUrl(urlOfFolder);
		return GetFolderByPath(folderPath);
	}

	internal SPFolder GetFolderByPath(SPResourcePath folderPath)
	{
		SPResourcePath webRelativeUrl = m_Web.GetWebRelativeUrl(folderPath, m_Folder, includeQueryString: true, canonicalizeUrl: false);
		for (int i = 0; i < Count; i++)
		{
			if (SPUtility.StsCompareStrings((string)m_Folder.m_SubFolders[0, i], SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrl)))
			{
				return new SPFolder(this, i);
			}
		}
		return null;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath) instead", ID = "d874fd62-9113-478a-8779-38c4cd6387de")]
	public SPFolder Add(string url)
	{
		SPResourcePath strUrl = SanitizeAddFolderUrl(url);
		string newETag;
		return AddInternalCore(strUrl, 0, overwrite: true, Guid.Empty, out newETag);
	}

	[ClientCallableMethod(Name = "AddUsingPath", ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
	public SPFolder Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFolderCreationInformation parameters)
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
				SPResourcePath webRelativeUrl = m_Web.GetWebRelativeUrl(path, m_Folder, includeQueryString: true, canonicalizeUrl: false);
				int num = webRelativeUrl.DecodedUrl.LastIndexOf('/');
				if (num > 0)
				{
					string path2 = webRelativeUrl.DecodedUrl.Substring(0, num);
					SPFolder folder = m_Web.GetFolder(SPResourcePath.FromDecodedUrl(path2));
					if (folder.Exists)
					{
						SPResourcePath uniqueFilename = folder.GetUniqueFilename(SPResourcePath.FromDecodedUrl(webRelativeUrl.DecodedUrl.Substring(num + 1)), SPResourcePath.FromDecodedUrl(" ("), SPResourcePath.FromDecodedUrl(")"));
						path = SPUrlUtility.CombineUrl(SPResourcePath.FromDecodedUrl(path2), uniqueFilename);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(577290779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Get unique folder name failed for Folder {0} with exception {1}", path.DecodedUrl, ex);
			}
		}
		string newETag;
		return AddInternalCore(path, 0, parameters.Overwrite, Guid.Empty, out newETag);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
	[PoundPercentUnsafe(Message = "Use Add(SPResourcePath, SPFolderCreationInformation) instead", ID = "faa068c9-8cd1-40d8-b32c-44f789568551")]
	public SPFolder AddWithOverwrite(string url, bool overwrite)
	{
		SPResourcePath strUrl = SanitizeAddFolderUrl(url);
		string newETag;
		return AddInternalCore(strUrl, 0, overwrite, Guid.Empty, out newETag);
	}

	[PoundPercentUnsafe(Message = "Use AddInternalCore(SPResourcePath, int, bool, Guid, out string) instead", ID = "4c396968-a69b-4d76-9192-52469aa83f2c")]
	internal SPFolder Add(string url, bool overwrite, Guid originatorId, out string newETag)
	{
		SPResourcePath strUrl = SanitizeAddFolderUrl(url);
		return AddInternalCore(strUrl, 0, overwrite, originatorId, out newETag);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", Condition = "Value does not fall within the expected range.", ErrorType = typeof(ArgumentException))]
	[ClientCallableMethod(Name = "Create", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	[PoundPercentUnsafe(Message = "Use AddUsingPath(SPResourcePath, SPFolderCreationInformation)", ID = "fa280b7c-c3e6-4b3e-a7ea-16c875693a37")]
	internal SPFolder Create_Client(SPFolderEntityData parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPFolder sPFolder = AddInternal(parameters.ServerRelativeUrl, 0);
		if (sPFolder != null && RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(sPFolder);
			sPFolder.Update();
		}
		return sPFolder;
	}

	[PoundPercentUnsafe(Message = "Use AddInternalCore(SPResourcePath, int, bool, Guid, out string) instead", ID = "e33f92cb-e260-4dde-9636-b2987c83ab92")]
	internal SPFolder AddInternal(string strUrl, int userId)
	{
		SPResourcePath strUrl2 = SanitizeAddFolderUrl(strUrl);
		string newETag;
		return AddInternalCore(strUrl2, userId, overwrite: true, Guid.Empty, out newETag);
	}

	internal SPFolder AddInternalCore(SPResourcePath strUrl, int userId, bool overwrite, Guid originatorId, out string newETag)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath webRelativeUrl = m_Web.GetWebRelativeUrl(strUrl, m_Folder, includeQueryString: true, canonicalizeUrl: false);
		try
		{
			SPUtility.RecordFolderCreated();
			m_Web.Request.AddUrl(m_Web.Url, SPResourcePath.ToStorePath(webRelativeUrl), overwrite, userId, ref originatorId, out newETag);
		}
		finally
		{
			SetParentFolderAsDirty();
		}
		return m_Web.GetFolder(webRelativeUrl);
	}

	public void Delete(string strUrl)
	{
		this[strUrl].Delete();
	}

	internal SPListItem GetItem(string strFolderRef)
	{
		return m_Folder.GetItem(strFolderRef);
	}

	internal void OnRESTfulQuerying(RESTfulQuery query)
	{
		if (query != null && query.ShouldSelectProperty("StorageMetrics", excludeFromDefaultRetrieval: true))
		{
			m_Web.IncludeStorageMetrics = true;
		}
	}

	internal void OnQuerying(ClientQuery query, ClientQuery childItemQuery)
	{
		if (childItemQuery != null && childItemQuery.ContainsProperty("StorageMetrics"))
		{
			m_Web.IncludeStorageMetrics = true;
		}
	}

	private static SPResourcePath SanitizeAddFolderUrl(string folderUrl)
	{
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(folderUrl, includeQueryString: true);
		return SPResourcePath.FromDecodedUrl(path);
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "90366C27-5188-4C96-A96A-3BDB213E9FA2", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(FileSystemItem), CollectionCreateEntityMethodClientName = "CreateObject", CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal sealed class ItemEntitySet : IEnumerable<FileSystemItem>, IEnumerable
{
	private readonly Drive m_drive;

	private string m_folderUrl;

	private string m_folderId;

	private FileSystemItemIdType m_idType;

	private ItemReference m_parentItem;

	private SPFolder m_folder;

	private static readonly Guid ExcludeTempFilesFromEnumerationKillSwitch = new Guid("33FC4836-4112-46A5-B1E7-124D34B82A2E");

	internal ItemReference ParentItem => m_parentItem;

	internal SPList List { get; private set; }

	internal string FolderUrl => m_folderUrl;

	internal bool IsChildren { get; set; }

	internal ItemEntitySet(Drive drive, SPList list, string folderUrl, string folderId, FileSystemItemIdType idType, ItemReference parentItem, SPFolder folder)
	{
		m_drive = drive;
		List = list;
		m_folderId = folderId;
		m_folderUrl = folderUrl;
		m_idType = idType;
		m_folder = folder;
		if (parentItem == null)
		{
			ULS.SendTraceTag(7647817u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ItemEntitySet constructor throw ArguementNullExcpetion");
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "'parentItem' is null");
		}
		m_parentItem = parentItem;
	}

	public IEnumerator<FileSystemItem> GetEnumerator()
	{
		return Enumerable.Empty<FileSystemItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public FileSystemItem GetById(string id)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		using (ComponentTracer.Create(ComponentId.Fsv2GetItemById, "GetById", "d:\\dbs\\el\\zlt\\dev\\spdx\\fsv2\\core\\FileSystemItemEntitySet.cs", 142))
		{
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemEntitySetGetByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(7647818u), TaggingUtilities.ReserveTag(7647819u), TaggingUtilities.ReserveTag(7647820u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				FileSystemItem fileSystemItem = FileServiceHelper.GetFileSystemItem(m_drive, List, List.RootFolder.ServerRelativeUrl, id, FileSystemItemIdType.CompositeId);
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return fileSystemItem;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ItemEntitySetGetByIdMonitoringData, e, val);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "getByPath", RequiredRight = ResourceRight.None)]
	public FileSystemItem GetByPath(string path)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemEntitySetGetByPathMonitoringData.APIName, TaggingUtilities.ReserveTag(7647822u), TaggingUtilities.ReserveTag(7647823u), TaggingUtilities.ReserveTag(7647824u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (path.Length != 1 || path != FileServiceConstants.FileItemRootPath)
			{
				path = FileServiceHelper.ServerFileRename(m_drive, path);
				FileServiceHelper.ValidateItemRelativeName(m_drive, path);
			}
			FileSystemItem fileSystemItem = null;
			try
			{
				fileSystemItem = FileServiceHelper.GetFileSystemItem(m_drive, List, (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AppDataKillSwitch, "02/27/2018", "AppDataKillSwitch")) ? FolderUrl : List.RootFolder.ServerRelativeUrl, path, FileSystemItemIdType.Path);
			}
			catch (ItemNotFoundFileServiceException ex)
			{
				if (RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
				{
					switch (restRequestProcessor.HttpMethod)
					{
					case "POST":
						if (!restRequestProcessor.Headers.ContainsKey("X-AllowPostToNewItem") || restRequestProcessor.Headers["X-AllowPostToNewItem"] == null)
						{
							break;
						}
						goto case "PATCH";
					case "PATCH":
					case "PUT":
						if (ex.NotFoundDueToCollationCollision)
						{
							throw new NameAlreadyExistsFileServiceException(MonitoringDataProvider.ItemEntitySetGetByPathMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified item name is incompatible with a similar name on an existing item.");
						}
						fileSystemItem = new FileSystemItem(m_drive, this, path);
						break;
					}
				}
				if (fileSystemItem == null)
				{
					throw;
				}
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return fileSystemItem;
		}
		catch (Exception e)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ItemEntitySetGetByPathMonitoringData, e, val);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "getByIdThenPath", RequiredRight = ResourceRight.None)]
	public FileSystemItem GetByIdThenPath(string id, string path)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemEntitySetGetByIdThenPathMonitoringData.APIName, TaggingUtilities.ReserveTag(8999897u), TaggingUtilities.ReserveTag(8999898u), TaggingUtilities.ReserveTag(8999899u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string path2 = path;
			FileSystemItem byId = GetById(id);
			if (byId.ParentReference != null && byId.ParentReference.Path != null)
			{
				path2 = SPUrlUtility.CombineUrl(new string[3]
				{
					byId.ParentReference.Path,
					byId.NameInternal,
					path
				});
			}
			FileSystemItem byPath = GetByPath(FileServiceHelper.ConvertAbsolutePathToSPPath(path2));
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return byPath;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ItemEntitySetGetByIdThenPathMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public FileSystemItem CreateObject(FileSystemItemInformation parameters)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		Stream stream = null;
		Dictionary<string, object> dictionary = null;
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemEntitySetCreateObjectMonitoringData.APIName, TaggingUtilities.ReserveTag(7647826u), TaggingUtilities.ReserveTag(7647827u), TaggingUtilities.ReserveTag(7647828u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			try
			{
				bool overwrite = false;
				bool rename = false;
				if (parameters.NameConflictBehavior != null)
				{
					dictionary = FileServiceHelper.AddMonitorProperty(dictionary, Tuple.Create("conflictBehavior", parameters.NameConflictBehavior));
					FileServiceHelper.ParseNameConflictBehavior(parameters.NameConflictBehavior, ref overwrite, ref rename);
				}
				if (FeatureHelper.Instance.IsKilled(FileServiceConstants.RenameKillSwitch, "03/21/2018", "RenameKillSwitch") && rename)
				{
					parameters.Name = FileServiceHelper.GetNextAvailableName(parameters.Name, m_folder);
				}
				if (parameters.SourceUrl != null)
				{
					if (!DataUri.IsDataUri(parameters.SourceUrl))
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.ItemPatchObjectMonitoringData, exposeMessageToClient: true, isExpected: true, null, "@content.sourceUrl can only contain a data uri.");
					}
					stream = new MemoryStream(new DataUri(parameters.SourceUrl).Data);
				}
				FileServiceHelper.ValidateCreationInformation(m_drive, parameters, out var itemTypeName);
				SPFolder folder = List.ParentWeb.GetFolder(FileServiceHelper.ConvertPathToResourcePath(m_folderUrl));
				FileSystemItem result = FileServiceHelper.CreateFileOrFolder(m_drive, folder, parameters.Name, overwrite, rename, itemTypeName, List, folder.Url, stream);
				((SPReliabilityMonitorBase)val).Success(dictionary);
				return result;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ItemEntitySetCreateObjectMonitoringData, e, val, dictionary);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
					stream = null;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public FileSystemItem Add(string path, string nameConflict, string type, Stream content)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemEntitySetAddMonitoringData.APIName, TaggingUtilities.ReserveTag(7647830u), TaggingUtilities.ReserveTag(7647831u), TaggingUtilities.ReserveTag(7647832u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			Dictionary<string, object> dictionary = null;
			try
			{
				bool overwrite = false;
				bool rename = false;
				if (nameConflict != null)
				{
					dictionary = FileServiceHelper.AddMonitorProperty(dictionary, Tuple.Create("conflictBehavior", nameConflict));
					FileServiceHelper.ParseNameConflictBehavior(nameConflict, ref overwrite, ref rename);
				}
				FileServiceHelper.ValidatePath(path);
				SPFolder folder = List.ParentWeb.GetFolder(FileServiceHelper.ConvertPathToResourcePath(m_folderUrl));
				string leafName;
				SPFolder val2 = FileServiceHelper.EnsureParentFolder(folder, path, List, out leafName);
				if (FeatureHelper.Instance.IsKilled(FileServiceConstants.RenameKillSwitch, "03/21/2018", "RenameKillSwitch") && rename)
				{
					leafName = FileServiceHelper.GetNextAvailableName(leafName, val2);
				}
				FileSystemItem result = FileServiceHelper.CreateFileOrFolder(m_drive, val2, leafName, overwrite, rename, type, List, val2.Url, content);
				if (RESTfulOperationContext.Current != null)
				{
					RESTfulOperationContext.Current.StatusCode = HttpStatusCode.Created;
				}
				((SPReliabilityMonitorBase)val).Success(dictionary);
				return result;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ItemEntitySetAddMonitoringData, e, val, dictionary);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal RESTfulQueryResult<FileSystemItem> GetRESTfulQueryResult(RESTfulQuery query)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Invalid comparison between Unknown and I4
		if (!IsChildren)
		{
			throw new InvalidRequestFileServiceException(null);
		}
		SPListItemCollection listItems = FileServiceHelper.GetListItems(query, List, this);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (SPListItem item2 in (SPBaseCollection)listItems)
		{
			SPListItem item = item2;
			FileServiceHelper.InitalizeLoginNameToIdMap(dictionary, item, "Author_x005f_Name");
			FileServiceHelper.InitalizeLoginNameToIdMap(dictionary, item, "Editor_x005f_Name");
		}
		FileServiceHelper.LoadLoginNameDirectoryIDMap(dictionary);
		List<FileSystemItem> list = new List<FileSystemItem>();
		bool flag = !FeatureHelper.Instance.IsKilled(ExcludeTempFilesFromEnumerationKillSwitch, "20160818", "ExcludeTempFilesFromEnumerationKillSwitch");
		NameValueCollection serverVariables = HttpContext.Current.Request.ServerVariables;
		bool flag2 = serverVariables["Filter"] != null && serverVariables["Filter"].ToString().IndexOf("folder ne null", StringComparison.OrdinalIgnoreCase) >= 0;
		foreach (SPListItem item3 in (SPBaseCollection)listItems)
		{
			SPListItem val = item3;
			if ((!flag || !val.Properties.ContainsKey("vti_bitsstubfile") || !string.Equals("TRUE", (string)val.Properties["vti_bitsstubfile"], StringComparison.OrdinalIgnoreCase) || val.Name == null || (!val.Name.StartsWith(FileServiceConstants.TempFilePrefix, StringComparison.OrdinalIgnoreCase) && !val.Name.StartsWith(FileServiceConstants.CompactTempFilePrefix, StringComparison.OrdinalIgnoreCase))) && (!flag2 || ((int)val.FileSystemObjectType == 1 && !(val.ProgId == "OneNote.Notebook"))))
			{
				FileSystemItem fileSystemItem = FileServiceHelper.FileSystemItemFromListItem(m_drive, List, val, FileServiceHelper.GetStandardId(val, m_idType, m_folderId), isRoot: false, this);
				fileSystemItem.AssignUserDirectoryIdsFromMap(dictionary);
				list.Add(fileSystemItem);
			}
		}
		FileServiceHelper.EnqueueForDisposalOnRequestEnd(list, "GetRESTfulQueryResult");
		RESTfulQueryResult<FileSystemItem> rESTfulQueryResult = new RESTfulQueryResult<FileSystemItem>(list);
		if (listItems.ListItemCollectionPosition != null && !string.IsNullOrEmpty(listItems.ListItemCollectionPosition.PagingInfo))
		{
			string text = null;
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseCamlQueryBuilderToEncodePagingTokenKillSwitch, "20180116", "UseCamlQueryBuilderToEncodePagingTokenKillSwitch"))
			{
				text = CamlQueryBuilder.EncodePagingToken(listItems.ListItemCollectionPosition);
			}
			else
			{
				SPListItemCollectionPosition listItemCollectionPosition = listItems.ListItemCollectionPosition;
				text = listItemCollectionPosition.PagingInfo;
				ListDictionary pagingDict = listItemCollectionPosition.PagingDict;
				if (pagingDict.Contains("p_FileDirRef"))
				{
					pagingDict.Remove("p_FileDirRef");
				}
				if (pagingDict.Contains("RootFolder"))
				{
					pagingDict.Remove("RootFolder");
				}
				text = SPHttpUtility.Base64UrlEncode(listItemCollectionPosition.SerializePagingInfo());
			}
			if (HttpContext.Current.Request.ServerVariables["IsExpandChildrenRequest"] == "false")
			{
				rESTfulQueryResult.NextPageSkipToken = text;
			}
			else
			{
				rESTfulQueryResult.NextLink = new Uri(UrlHelper.GenerateChildrenNextLink(m_drive, text, ParentItem.Id, flag2));
			}
		}
		return rESTfulQueryResult;
	}
}

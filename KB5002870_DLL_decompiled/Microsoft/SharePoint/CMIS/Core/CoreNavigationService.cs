using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public sealed class CoreNavigationService : CoreServiceBase
{
	private CoreNavigationService()
	{
	}

	public static cmisObjectInFolderListType GetChildren(SPWeb web, SPList list, string folderId, string filter, string orderBy, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, string renditionFilter, bool? includePathSegments, int? maxItems, int? skipCount, cmisExtensionType extension, out Dictionary<cmisObjectType, SPListItem> helperDict)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("folderId", folderId);
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		SPFolder folderByID = CoreServiceBase.GetFolderByID(list, folderId);
		if (folderByID.Item != null)
		{
			CoreServiceHelper.CheckFilter(filter, orderBy, folderByID.Item);
		}
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		CoreServiceHelper.CheckRenditionFilter(renditionFilter);
		bool hasMoreItems = false;
		cmisObjectInFolderType[] children = GetChildren(web, list, folderByID, filter, includeAllowableActions, includeRelationships, maxItems, skipCount, orderBy, includePathSegments, out hasMoreItems, out helperDict);
		cmisObjectInFolderListType val = new cmisObjectInFolderListType();
		val.objects = children;
		val.hasMoreItems = hasMoreItems;
		val.numItems = folderByID.ItemCount;
		return val;
	}

	private static cmisObjectInFolderType[] GetChildren(SPWeb web, SPList list, string folderId, string filter, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, int? maxItems, int? skipCount, string orderBy, bool? includePathSegment, out bool hasMoreItems, out Dictionary<cmisObjectType, SPListItem> helperDict)
	{
		SPFolder folderByID = CoreServiceBase.GetFolderByID(list, folderId);
		if (folderByID.Item != null)
		{
			CoreServiceHelper.CheckFilter(filter, orderBy, folderByID.Item);
		}
		return GetChildren(web, list, folderByID, filter, includeAllowableActions, includeRelationships, maxItems, skipCount, orderBy, includePathSegment, out hasMoreItems, out helperDict);
	}

	private static cmisObjectInFolderType[] GetChildren(SPWeb web, SPList list, SPFolder folder, string filter, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, int? maxItems, int? skipCount, string orderBy, bool? includePathSegment, out bool hasMoreItems, out Dictionary<cmisObjectType, SPListItem> helperDict)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredParameter<SPFolder>("folderId", folder);
		helperDict = new Dictionary<cmisObjectType, SPListItem>();
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		checked
		{
			uint num = (uint)CoreServiceBase.GetInteger(maxItems, CMISParameterInteger.MaxItems);
			bool myIncludeAllowableAction = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
			bool myIncludeACL = CoreServiceBase.GetBool(null, CMISParameterBool.IncludeACL);
			if (list.ItemCount == 0)
			{
				ULS.SendTraceTag(373193u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CoreServiceBase.GetResourceString("ThereIsNoChildren") + list.Title);
				hasMoreItems = false;
				return (cmisObjectInFolderType[])(object)new cmisObjectInFolderType[0];
			}
			uint num2 = (uint)CoreServiceBase.GetInteger(skipCount, CMISParameterInteger.SkipCount);
			if (num2 >= list.ItemCount)
			{
				ULS.SendTraceTag(373194u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CoreServiceBase.GetResourceString("ThereIsNoMoreChildren"));
				hasMoreItems = false;
				return (cmisObjectInFolderType[])(object)new cmisObjectInFolderType[0];
			}
			if (!CoreServiceHelper.TrySplitOrderBy(orderBy, out var orderBySpecified, out var orderByFieldName, out var ascending))
			{
				ULS.SendTraceTag(373195u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreNavigationService::GetChildren - InvalidOrderByParameter:'{0}'.Throwing exception.", (orderBy != null) ? orderBy : "NULL");
				throw new InvalidArgumentException("orderby", CoreServiceBase.GetResourceString("OrderByParamIsNotValid"));
			}
			if (orderBySpecified)
			{
				SPListItem item = CoreServiceHelper.TryGetRandomSPListItem(list);
				CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(item);
				orderByFieldName = cmisPropertyContainer.GetSPFieldName(orderByFieldName);
			}
			SPQuery val = new SPQuery();
			val.Folder = folder;
			SetCAMLQueryOrderBy(val, orderByFieldName, ascending);
			val.RowLimit = num2 + num + 1;
			val.IncludePermissions = true;
			bool includePathSegment2 = CoreServiceBase.GetBool(includePathSegment, CMISParameterBool.IncludePathSegment);
			SPListItemCollection items = list.GetItems(val);
			List<SPListItem> list2 = new List<SPListItem>();
			for (uint num3 = num2; num3 < ((SPBaseCollection)items).Count; num3++)
			{
				list2.Add(items[(int)num3]);
			}
			cmisObjectInFolderType[] array = WrapListItemsIntoCmisObjectInFolderType(web, filter, list2.ToArray(), myIncludeAllowableAction, myIncludeACL, includePathSegment2);
			if (array.Length == num + 1)
			{
				List<cmisObjectInFolderType> list3 = new List<cmisObjectInFolderType>();
				list3.AddRange(array);
				list3.RemoveAt(list3.Count - 1);
				array = list3.ToArray();
				hasMoreItems = true;
			}
			else
			{
				hasMoreItems = false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				helperDict.Add(array[i].@object, list2[i]);
			}
			return array;
		}
	}

	private static cmisObjectInFolderType[] WrapListItemsIntoCmisObjectInFolderType(SPWeb web, string filter, object[] itemCollection, bool myIncludeAllowableAction, bool myIncludeACL, bool includePathSegment)
	{
		List<cmisObjectInFolderType> list = new List<cmisObjectInFolderType>();
		foreach (object obj in itemCollection)
		{
			SPListItemVersion val = (SPListItemVersion)((obj is SPListItemVersion) ? obj : null);
			SPFolder val2 = (SPFolder)((obj is SPFolder) ? obj : null);
			SPListItem val3 = (SPListItem)((obj is SPListItem) ? obj : null);
			if (val3 != null && val == null && val2 == null)
			{
				if (val3.File != null)
				{
					val = val3.Versions[0];
				}
				else if (val3.Folder != null)
				{
					val2 = val3.Folder;
				}
			}
			cmisObjectInFolderType val4 = CoreServiceHelper.WrapSPListItemIntoCMISObjectInFolderType(web, val, val != null, val2, val2 != null, filter, myIncludeAllowableAction, myIncludeACL, includePathSegment);
			if (val4 != null)
			{
				list.Add(val4);
			}
		}
		return list.ToArray();
	}

	public static cmisObjectInFolderContainerType[] GetDescendants(SPWeb web, string repositoryId, string folderId, int? depth, string filter, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, string renditionFilter, bool? includePathSegments, cmisExtensionType extension)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373196u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetDescendants - The method is not supported. Throwing exception.");
		throw new NotSupportedException();
	}

	public static cmisObjectParentsType[] GetObjectParents(SPWeb web, SPList list, string objectId, string filter, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, string renditionFilter, bool? includeRelativePathSegment, cmisExtensionType extension, out Dictionary<cmisObjectParentsType, SPFolder> helperDict)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId, CoreServiceBase.GetResourceString("ObjectIdParameterIsEmpty"));
		helperDict = new Dictionary<cmisObjectParentsType, SPFolder>();
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		CoreServiceHelper.CheckRenditionFilter(renditionFilter);
		if (string.Equals(objectId, "-1", StringComparison.OrdinalIgnoreCase))
		{
			return (cmisObjectParentsType[])(object)new cmisObjectParentsType[0];
		}
		SPListItem sPListItemByCmisObjectId = CoreServiceBase.GetSPListItemByCmisObjectId(list, objectId, mustLatestVersion: false);
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		CoreServiceHelper.CheckFilter(filter, null, sPListItemByCmisObjectId);
		SPFolder parentFolder;
		if ((int)sPListItemByCmisObjectId.FileSystemObjectType == 1)
		{
			parentFolder = sPListItemByCmisObjectId.Folder.ParentFolder;
		}
		else
		{
			if (sPListItemByCmisObjectId.File == null)
			{
				ULS.SendTraceTag(373197u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreNavigationService::GetObjectparents - Object is not fileable. ObjectId='{0}'", (objectId != null) ? objectId : "NULL");
				throw new ConstraintException(CMISResourcesHelper.GetResourceString("CmisObjectIsNotFileable"));
			}
			parentFolder = sPListItemByCmisObjectId.File.ParentFolder;
		}
		bool includeAllowableAction = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
		bool includeACL = CoreServiceBase.GetBool(null, CMISParameterBool.IncludeACL);
		bool flag = CoreServiceBase.GetBool(includeRelativePathSegment, CMISParameterBool.IncludePathSegment);
		cmisObjectParentsType val = new cmisObjectParentsType();
		if (CoreServiceHelper.IsRootFolder(parentFolder))
		{
			val.@object = CoreServiceHelper.WrapSPListRootFolderIntoCMISObject(web, list, filter, includeAllowableAction, includeACL);
		}
		else
		{
			cmisObjectInFolderType val2 = CoreServiceHelper.WrapSPListItemIntoCMISObjectInFolderType(web, null, itemVersionSpecified: false, parentFolder, folderSpecified: true, filter, includeAllowableAction, includeACL, includePathSegment: false);
			val.@object = val2.@object;
		}
		if (flag)
		{
			if (sPListItemByCmisObjectId.File == null)
			{
				val.relativePathSegment = CoreServiceHelper.GetSPListItemPathSegment(null, versionSpecified: false, sPListItemByCmisObjectId.Folder, folderSpecified: true);
			}
			else
			{
				val.relativePathSegment = CoreServiceHelper.GetSPListItemPathSegment(sPListItemByCmisObjectId.Versions[0], versionSpecified: true, null, folderSpecified: false);
			}
		}
		helperDict.Add(val, parentFolder);
		return (cmisObjectParentsType[])(object)new cmisObjectParentsType[1] { val };
	}

	public static cmisObjectInFolderContainerType[] GetFolderTree(SPWeb web, SPList list, string folderId, int? depth, string filter, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, string renditionFilter, bool? includePathSegments, cmisExtensionType extension, out Dictionary<cmisObjectInFolderType, SPListItem> helperDict)
	{
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("folderId", folderId);
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		CoreServiceHelper.CheckRenditionFilter(renditionFilter);
		SPFolder folderByID = CoreServiceBase.GetFolderByID(list, folderId);
		if (folderByID.Item != null)
		{
			CoreServiceHelper.CheckFilter(filter, null, folderByID.Item);
		}
		int integer = CoreServiceBase.GetInteger(depth, CMISParameterInteger.FolderDepth);
		bool includeAllowableActions2 = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
		bool includePathSegment = CoreServiceBase.GetBool(includePathSegments, CMISParameterBool.IncludePathSegment);
		return GetFolderTree(web, list, folderId, filter, integer, includeAllowableActions2, includePathSegment, out helperDict);
	}

	public static cmisObjectType GetFolderParent(SPWeb web, SPList list, string folderId, string filter, cmisExtensionType extension, out SPFolder parentFolder)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("folderId", folderId);
		SPFolder folderByID = CoreServiceBase.GetFolderByID(list, folderId);
		if (folderByID.Item != null)
		{
			CoreServiceHelper.CheckFilter(filter, null, folderByID.Item);
		}
		if (CoreServiceHelper.IsRootFolder(folderByID))
		{
			ULS.SendTraceTag(373198u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetFolderParent - GetFolderParent called for root folder. Throwing exeption.");
			throw new InvalidArgumentException("folderId", (string)null);
		}
		parentFolder = folderByID.ParentFolder;
		bool includeAllowableAction = CoreServiceBase.GetBool(null, CMISParameterBool.IncludeAllowableActions);
		bool includeACL = CoreServiceBase.GetBool(null, CMISParameterBool.IncludeACL);
		cmisObjectType val = new cmisObjectType();
		if (parentFolder.Item != null)
		{
			return CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, null, itemVersionSpecified: false, parentFolder, folderSpecified: true, filter, includeAllowableAction, includeACL);
		}
		return CoreServiceHelper.WrapSPListRootFolderIntoCMISObject(web, list, filter, includeAllowableAction, includeACL);
	}

	public static cmisObjectListType GetCheckedOutDocs(SPWeb web, SPList list, string folderId, string filter, string orderby, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, string renditionFilter, int? maxItems, int? skipCount, cmisExtensionType extension, out Dictionary<cmisObjectType, SPListItem> helperDict)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		CoreServiceHelper.CheckRenditionFilter(renditionFilter);
		helperDict = new Dictionary<cmisObjectType, SPListItem>();
		cmisObjectListType val = new cmisObjectListType();
		val.hasMoreItems = false;
		SPQuery val2 = new SPQuery();
		if (string.IsNullOrEmpty(folderId))
		{
			val2.ViewAttributes = "Scope=\"Recursive\"";
		}
		else
		{
			SPFolder folderByID = CoreServiceBase.GetFolderByID(list, folderId);
			if (folderByID.Item != null)
			{
				CoreServiceHelper.CheckFilter(filter, orderby, folderByID.Item);
			}
			val2.Folder = folderByID;
		}
		if (!CoreServiceHelper.TrySplitOrderBy(orderby, out var orderBySpecified, out var orderByFieldName, out var ascending))
		{
			ULS.SendTraceTag(373199u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreNavigationService::GetCheckedOutDocs - orderbY parameter is invalid: '{0}'. Throwing exception.", (orderby != null) ? orderby : "NULL");
			throw new InvalidArgumentException("orderby", CoreServiceBase.GetResourceString("OrderByParamIsNotValid"));
		}
		if (orderBySpecified)
		{
			CmisPropertyContainer defaultInstance = CmisPropertyContainer.GetDefaultInstance(list);
			orderByFieldName = defaultInstance.GetSPFieldName(orderByFieldName);
		}
		string query = (orderBySpecified ? string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                                                                    <Eq> \r\n                                                                        <FieldRef Name='CheckoutUser' LookupId='TRUE' /> \r\n                                                                        <Value Type='Lookup'>{0}</Value> \r\n                                                                    </Eq>\r\n                                                                </Where>\r\n                                                                <OrderBy>\r\n                                                                    <FieldRef Name='{1}' Ascending='{2}' />\r\n                                                                </OrderBy>", new object[3]
		{
			((SPMember)web.CurrentUser).ID,
			orderByFieldName,
			ascending ? "TRUE" : "FALSE"
		}) : string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                                                                    <Eq> \r\n                                                                        <FieldRef Name='CheckoutUser' LookupId='TRUE' /> \r\n                                                                        <Value Type='Lookup'>{0}</Value> \r\n                                                                    </Eq>\r\n                                                                </Where>", new object[1] { ((SPMember)web.CurrentUser).ID }));
		val2.Query = query;
		List<SPListItem> list2 = new List<SPListItem>();
		int integer = CoreServiceBase.GetInteger(skipCount, CMISParameterInteger.SkipCount);
		int integer2 = CoreServiceBase.GetInteger(maxItems, CMISParameterInteger.MaxItems);
		int num = 0;
		SPListItemCollection items = list.GetItems(val2);
		checked
		{
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val3 = item;
				if (!((SPSecurableObject)val3).DoesUserHavePermissions((SPBasePermissions)1))
				{
					continue;
				}
				if (num < integer)
				{
					num++;
					continue;
				}
				list2.Add(val3);
				if (list2.Count <= integer2)
				{
					continue;
				}
				list2.RemoveAt(list2.Count - 1);
				val.hasMoreItems = true;
				break;
			}
			List<cmisObjectType> list3 = new List<cmisObjectType>();
			bool includeAllowableAction = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
			bool includeACL = CoreServiceBase.GetBool(null, CMISParameterBool.IncludeACL);
			foreach (SPListItem item2 in list2)
			{
				SPListItemVersion val4 = null;
				SPFolder val5 = null;
				if (item2.File != null)
				{
					val4 = item2.Versions[0];
				}
				else if (item2.Folder != null)
				{
					val5 = item2.Folder;
				}
				cmisObjectType val6 = CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, val4, val4 != null, val5, val5 != null, filter, includeAllowableAction, includeACL);
				InnerLogicErrorException.Assert(val6 != null);
				list3.Add(val6);
				helperDict.Add(val6, item2);
			}
			val.objects = list3.ToArray();
			val.numItems = list3.Count;
			return val;
		}
	}

	private static void SetCAMLQueryOrderBy(SPQuery query, string orderBy, bool ascending)
	{
		if (orderBy != null)
		{
			string query2 = string.Format(CultureInfo.InvariantCulture, "<OrderBy><FieldRef Name=\"{0}\" Ascending=\"{1}\" /></OrderBy>", new object[2]
			{
				orderBy,
				ascending ? "TRUE" : "FALSE"
			});
			query.Query = query2;
		}
	}

	private static cmisObjectInFolderType[] GetAllChildren(SPWeb web, SPList list, string folderId, string filter, bool includeAllowableActions, enumIncludeRelationships includeRelationships, string orderBy, bool includePathSegment, out Dictionary<cmisObjectType, SPListItem> helperDict)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		List<cmisObjectInFolderType> list2 = new List<cmisObjectInFolderType>();
		bool hasMoreItems;
		cmisObjectInFolderType[] children = GetChildren(web, list, folderId, filter, includeAllowableActions, includeRelationships, null, null, orderBy, includePathSegment, out hasMoreItems, out helperDict);
		if (children == null || children.Length == 0)
		{
			return list2.ToArray();
		}
		while (hasMoreItems)
		{
			InnerLogicErrorException.Assert(children != null);
			list2.AddRange(children);
			children = GetChildren(web, list, folderId, filter, includeAllowableActions, includeRelationships, null, list2.Count, orderBy, includePathSegment, out hasMoreItems, out var helperDict2);
			helperDict = CoreServiceHelper.MergeDictionary(helperDict, helperDict2);
		}
		if (children != null && children.Length > 0)
		{
			list2.AddRange(children);
		}
		return list2.ToArray();
	}

	private static cmisObjectInFolderType[] GetAllChildrenOfTypeFolder(SPWeb web, SPFolder folder, string filter, bool includeAllowableActions, bool includePathSegment, out Dictionary<cmisObjectInFolderType, SPListItem> helperDict)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		List<cmisObjectInFolderType> list = new List<cmisObjectInFolderType>();
		helperDict = new Dictionary<cmisObjectInFolderType, SPListItem>();
		bool includeACL = CoreServiceBase.GetBool(null, CMISParameterBool.IncludeACL);
		foreach (SPFolder item in (SPBaseCollection)folder.SubFolders)
		{
			SPFolder val = item;
			if (val.Item == null)
			{
				ULS.SendTraceTag(373200u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisFolderItemIsNull") + val.Name);
				continue;
			}
			cmisObjectInFolderType val2 = CoreServiceHelper.WrapSPListItemIntoCMISObjectInFolderType(web, null, itemVersionSpecified: false, val, folderSpecified: true, filter, includeAllowableActions, includeACL, includePathSegment);
			helperDict.Add(val2, val.Item);
			list.Add(val2);
		}
		return list.ToArray();
	}

	private static cmisObjectInFolderContainerType[] GetFolderTree(SPWeb web, SPList list, string folderId, string filter, int myDepth, bool includeAllowableActions, bool includePathSegment, out Dictionary<cmisObjectInFolderType, SPListItem> helperDict)
	{
		List<cmisObjectInFolderContainerType> list2 = new List<cmisObjectInFolderContainerType>();
		SPFolder folderByID = CoreServiceBase.GetFolderByID(list, folderId);
		cmisObjectInFolderType[] allChildrenOfTypeFolder = GetAllChildrenOfTypeFolder(web, folderByID, filter, includeAllowableActions, includePathSegment, out helperDict);
		if (allChildrenOfTypeFolder == null)
		{
			return list2.ToArray();
		}
		list2.AddRange(CoreServiceHelper.WrapObjectInFolderToContainer(allChildrenOfTypeFolder));
		if (myDepth == 1 || list2.Count == 0)
		{
			return list2.ToArray();
		}
		List<cmisObjectInFolderContainerType> list3 = new List<cmisObjectInFolderContainerType>();
		List<cmisObjectInFolderContainerType> list4 = new List<cmisObjectInFolderContainerType>();
		list4.AddRange(list2);
		for (int i = 1; i < myDepth; i = checked(i + 1))
		{
			if (list4.Count == 0)
			{
				break;
			}
			foreach (cmisObjectInFolderContainerType item in list4)
			{
				SPListItem val = helperDict[item.objectInFolder];
				Dictionary<cmisObjectInFolderType, SPListItem> helperDict2;
				cmisObjectInFolderType[] allChildrenOfTypeFolder2 = GetAllChildrenOfTypeFolder(web, val.Folder, filter, includeAllowableActions, includePathSegment, out helperDict2);
				if (allChildrenOfTypeFolder2 != null && allChildrenOfTypeFolder2.Length != 0)
				{
					helperDict = CoreServiceHelper.MergeDictionary(helperDict, helperDict2);
					cmisObjectInFolderContainerType[] array = CoreServiceHelper.WrapObjectInFolderToContainer(allChildrenOfTypeFolder2);
					list3.AddRange(array);
					item.children = array;
				}
			}
			list4.Clear();
			list4.AddRange(list3);
			list3.Clear();
		}
		return list2.ToArray();
	}
}

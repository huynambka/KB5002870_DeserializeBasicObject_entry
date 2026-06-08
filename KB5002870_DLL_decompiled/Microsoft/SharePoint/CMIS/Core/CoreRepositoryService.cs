using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CMIS.Core;

public sealed class CoreRepositoryService : CoreServiceBase
{
	private const string UrlPart = "/_vti_bin/cmis/soap/RepositoryService.asmx?repositoryId=<";

	private CoreRepositoryService()
	{
	}

	public static cmisRepositoryEntryType[] GetAllRepositories(SPWeb web)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		IList<cmisRepositoryEntryType> list = new List<cmisRepositoryEntryType>();
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)4097);
		foreach (SPList item in (SPBaseCollection)web.Lists)
		{
			SPList val = item;
			if (CoreServiceBase.IsValidRepository(val))
			{
				cmisRepositoryEntryType val2 = new cmisRepositoryEntryType();
				val2.repositoryId = val.ID.ToString();
				val2.repositoryName = val.Title;
				list.Add(val2);
			}
		}
		return list.ToArray();
	}

	public static cmisRepositoryInfoType GetRepositoryInfo(SPWeb web, string repositoryId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Invalid comparison between Unknown and I4
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		cmisRepositoryInfoType val = new cmisRepositoryInfoType();
		val.repositoryName = listById.Title;
		val.repositoryId = listById.ID.ToString();
		val.repositoryDescription = listById.Description;
		val.vendorName = "Microsoft Corporation";
		SPBaseType val2 = (SPBaseType)2;
		Assembly assembly = Assembly.GetAssembly(((object)val2).GetType());
		string[] array = assembly.FullName.Split(',');
		string productVersion = null;
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('=');
			if (array3.Length == 2 && string.Equals(array3[0].Trim(), "version", StringComparison.OrdinalIgnoreCase))
			{
				productVersion = array3[1];
				break;
			}
		}
		val.productVersion = productVersion;
		val.productName = "Office SharePoint Server";
		val.rootFolderId = "-1";
		val.cmisVersionSupported = 1.0m.ToString(CultureInfo.InvariantCulture);
		val.latestChangeLogToken = CoreServiceHelper.ConvertSPChangeTokenToCMIS(listById.CurrentChangeToken, listById.LastItemModifiedDate);
		CoreServiceHelper.PeekListContentType(listById, out var hasDocumentType, out var hasFolderType);
		List<string> list = new List<string>();
		if (hasDocumentType)
		{
			list.Add("cmis:document");
		}
		if (hasFolderType)
		{
			list.Add("cmis:folder");
		}
		val.changesOnType = list.ToArray();
		val.changesIncomplete = true;
		val.changesIncompleteSpecified = true;
		val.thinClientURI = Uri.EscapeUriString(SPUtility.ConcatUrls(listById.ParentWeb.Url, listById.DefaultViewUrl));
		LoadCapabilities(val);
		if ((int)val.capabilities.capabilityACL == 2)
		{
			val.aclCapability = GetAclCapability(web);
		}
		return val;
	}

	public static cmisTypeDefinitionListType GetTypeChildren(SPWeb web, string repositoryId, string typeId, bool? includePropertyDefinitions, int? maxItems, int? skipCount, cmisExtensionType extension, out Dictionary<string, SPContentType> helperDict)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		bool flag = CoreServiceBase.GetBool(includePropertyDefinitions, CMISParameterBool.IncludeProperties);
		int integer = CoreServiceBase.GetInteger(skipCount, CMISParameterInteger.SkipCount);
		int integer2 = CoreServiceBase.GetInteger(maxItems, CMISParameterInteger.MaxItems);
		typeId = CoreServiceHelper.ConvertCMISTypeToSPType(listById, typeId);
		bool hasMoreItems;
		int numItems;
		cmisTypeDefinitionType[] array = GetTypeChildren(listById, typeId, flag, integer, integer2, out hasMoreItems, out numItems, out helperDict);
		if (string.IsNullOrEmpty(typeId))
		{
			array = EnsureDocumentAndFolderTypesExist(listById, array, flag);
		}
		cmisTypeDefinitionListType val = new cmisTypeDefinitionListType();
		val.types = array;
		val.hasMoreItems = hasMoreItems;
		val.numItems = numItems;
		return val;
	}

	private static cmisTypeContainer[] WrapIntoTypeContainer(cmisTypeDefinitionType[] children)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		List<cmisTypeContainer> list = new List<cmisTypeContainer>();
		foreach (cmisTypeDefinitionType type in children)
		{
			cmisTypeContainer val = new cmisTypeContainer();
			val.type = type;
			list.Add(val);
		}
		return list.ToArray();
	}

	private static SPContentType[] GetOldestChildren(SPList list, ref Dictionary<SPContentType, int> allDescendants)
	{
		if (allDescendants == null || allDescendants.Count == 0)
		{
			return null;
		}
		Dictionary<SPContentType, int> dictionary = new Dictionary<SPContentType, int>();
		checked
		{
			for (int i = 0; i < allDescendants.Count; i++)
			{
				KeyValuePair<SPContentType, int> keyValuePair = allDescendants.ElementAt(i);
				for (int j = 0; j < allDescendants.Count; j++)
				{
					if (i != j)
					{
						KeyValuePair<SPContentType, int> keyValuePair2 = allDescendants.ElementAt(j);
						if (CoreServiceHelper.IsContentTypeDescendant(list, keyValuePair.Key, keyValuePair2.Key, out var _) && !dictionary.ContainsKey(keyValuePair2.Key))
						{
							dictionary.Add(keyValuePair2.Key, keyValuePair2.Value);
						}
					}
				}
			}
			List<SPContentType> list2 = new List<SPContentType>();
			foreach (SPContentType key in allDescendants.Keys)
			{
				if (!dictionary.ContainsKey(key))
				{
					list2.Add(key);
				}
			}
			allDescendants = dictionary;
			return list2.ToArray();
		}
	}

	private static cmisTypeContainer[] WrapIntoTypeContainer(SPList list, SPContentType[] contentTypes, bool includePropertyDefinitions)
	{
		if (contentTypes == null || contentTypes.Length == 0)
		{
			return null;
		}
		List<cmisTypeDefinitionType> list2 = new List<cmisTypeDefinitionType>();
		foreach (SPContentType ctype in contentTypes)
		{
			list2.Add(WrapContentTypeIntoCmisTypeDefinition(list, ctype, includePropertyDefinitions));
		}
		return WrapIntoTypeContainer(list2.ToArray());
	}

	private static Dictionary<SPContentType, int> GetAllDescendantContentType(SPList list, string typeId, int depth)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		Dictionary<SPContentType, int> dictionary = new Dictionary<SPContentType, int>();
		if (string.IsNullOrEmpty(typeId))
		{
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val = item;
				if (IsDocumentType(list, val) || IsFolderType(list, val))
				{
					dictionary.Add(val, -1);
				}
			}
		}
		else
		{
			SPContentType sPContentType = GetSPContentType(list, typeId);
			if (sPContentType != null)
			{
				int descendantGenerationNumber = 0;
				foreach (SPContentType item2 in (SPBaseCollection)list.ContentTypes)
				{
					SPContentType val2 = item2;
					if ((IsDocumentType(list, val2) || IsFolderType(list, val2)) && !val2.Hidden && CoreServiceHelper.IsContentTypeDescendant(list, sPContentType, val2, out descendantGenerationNumber) && descendantGenerationNumber <= depth && descendantGenerationNumber != 0)
					{
						dictionary.Add(val2, descendantGenerationNumber);
					}
				}
			}
		}
		return dictionary;
	}

	private static cmisTypeContainer[] GetOldestChildren(SPList list, string typeId, int depth, bool includePropertyDefinitions, out Dictionary<string, SPContentType> helperDict)
	{
		helperDict = new Dictionary<string, SPContentType>();
		typeId = CoreServiceHelper.ConvertCMISTypeToSPType(list, typeId);
		Dictionary<SPContentType, int> allDescendants = GetAllDescendantContentType(list, typeId, depth);
		SPContentType[] oldestChildren = GetOldestChildren(list, ref allDescendants);
		cmisTypeContainer[] array = WrapIntoTypeContainer(list, oldestChildren, includePropertyDefinitions);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				helperDict.Add(array[i].type.id, oldestChildren[i]);
			}
		}
		return array;
	}

	private static void GetTypeDescendants(SPList list, string parentTypeId, cmisTypeContainer[] typeConainers, int totalDepth, ref int usedDepth, bool includePropertyDefinitions, out Dictionary<string, SPContentType> helperDict)
	{
		helperDict = new Dictionary<string, SPContentType>();
		parentTypeId = CoreServiceHelper.ConvertCMISTypeToSPType(list, parentTypeId);
		checked
		{
			foreach (cmisTypeContainer val in typeConainers)
			{
				int descendantGenerationNumber = usedDepth;
				if (string.IsNullOrEmpty(parentTypeId))
				{
					descendantGenerationNumber++;
				}
				else
				{
					InnerLogicErrorException.Assert(CoreServiceHelper.IsContentTypeDescendant(list, parentTypeId, val.type.id, out descendantGenerationNumber) && descendantGenerationNumber > 0);
				}
				if (descendantGenerationNumber < totalDepth)
				{
					int depth = totalDepth - descendantGenerationNumber;
					val.children = GetOldestChildren(list, val.type.id, depth, includePropertyDefinitions, out var helperDict2);
					helperDict = CoreServiceHelper.MergeDictionary(helperDict, helperDict2);
					if (val.children != null && val.children.Length != 0)
					{
						GetTypeDescendants(list, parentTypeId, val.children, totalDepth, ref descendantGenerationNumber, includePropertyDefinitions, out helperDict2);
						helperDict = CoreServiceHelper.MergeDictionary(helperDict, helperDict2);
					}
				}
			}
		}
	}

	public static cmisTypeContainer[] GetTypeDescendants(SPWeb web, string repositoryId, string typeId, int? depth, bool? includePropertyDefinitions, cmisExtensionType extension, out Dictionary<string, SPContentType> helperDict)
	{
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		helperDict = new Dictionary<string, SPContentType>();
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		int integer = CoreServiceBase.GetInteger(depth, CMISParameterInteger.TypeDepth);
		bool includePropertyDefinitions2 = CoreServiceBase.GetBool(includePropertyDefinitions, CMISParameterBool.ReturnPropertyDefinition);
		typeId = CoreServiceHelper.ConvertCMISTypeToSPType(listById, typeId);
		List<cmisTypeContainer> list = new List<cmisTypeContainer>();
		Dictionary<string, SPContentType> helperDict2 = null;
		cmisTypeContainer[] array = GetOldestChildren(listById, typeId, integer, includePropertyDefinitions2, out helperDict2);
		if (array == null)
		{
			array = (cmisTypeContainer[])(object)new cmisTypeContainer[0];
		}
		if (string.IsNullOrEmpty(typeId))
		{
			array = EnsureDocumentAndFolderTypesExist(listById, array, includePropertyDefinitions2, out helperDict2);
		}
		helperDict = CoreServiceHelper.MergeDictionary(helperDict, helperDict2);
		if (array.Length == 0)
		{
			return list.ToArray();
		}
		int usedDepth = 0;
		GetTypeDescendants(listById, typeId, array, integer, ref usedDepth, includePropertyDefinitions2, out helperDict2);
		helperDict = CoreServiceHelper.MergeDictionary(helperDict, helperDict2);
		list.AddRange(array);
		return list.ToArray();
	}

	private unsafe static cmisTypeContainer[] EnsureDocumentAndFolderTypesExist(SPList list, cmisTypeContainer[] children, bool includePropertyDefinitions, out Dictionary<string, SPContentType> tempHelperDict)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			ULS.SendTraceTag(1667206u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Error - list is null in EnsureDocumentAndFolderTypesExist");
			throw new ArgumentNullException("list");
		}
		if (children == null)
		{
			ULS.SendTraceTag(1667207u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Error - children is null in EnsureDocumentAndFolderTypesExist");
			throw new ArgumentNullException("children");
		}
		List<cmisTypeContainer> list2 = children.ToList();
		cmisTypeContainer val = null;
		cmisTypeContainer val2 = null;
		tempHelperDict = new Dictionary<string, SPContentType>();
		SPContentTypeId val4 = default(SPContentTypeId);
		foreach (cmisTypeContainer val3 in children)
		{
			if (string.Equals(val3.type.id, "cmis:document", StringComparison.OrdinalIgnoreCase))
			{
				val = val3;
				list2.Remove(val3);
				tempHelperDict.Add(val.type.id, CoreServiceHelper.GetSPBaseContentType(list, SPBuiltInContentTypeId.Document, fallbackToWeb: false));
				continue;
			}
			if (string.Equals(val3.type.id, "cmis:folder", StringComparison.OrdinalIgnoreCase))
			{
				val2 = val3;
				list2.Remove(val3);
				tempHelperDict.Add(val2.type.id, CoreServiceHelper.GetSPBaseContentType(list, SPBuiltInContentTypeId.Folder, fallbackToWeb: false));
				continue;
			}
			((SPContentTypeId)(ref val4))._002Ector(val3.type.id);
			if (CoreServiceHelper.IsContentTypeDescendant(list, "0x0101", ((object)(*(SPContentTypeId*)(&val4))/*cast due to .constrained prefix*/).ToString(), out var descendantGenerationNumber))
			{
				list2.Remove(val3);
			}
			else if (CoreServiceHelper.IsContentTypeDescendant(list, "0x0120", ((object)(*(SPContentTypeId*)(&val4))/*cast due to .constrained prefix*/).ToString(), out descendantGenerationNumber))
			{
				list2.Remove(val3);
			}
		}
		if (val == null)
		{
			SPContentType val5 = list.ParentWeb.AvailableContentTypes[SPBuiltInContentTypeId.Document];
			val = WrapIntoTypeContainer((cmisTypeDefinitionType[])(object)new cmisTypeDefinitionType[1] { WrapContentTypeIntoCmisTypeDefinition(list, val5, includePropertyDefinitions) })[0];
			tempHelperDict.Add(val.type.id, val5);
		}
		if (val2 == null)
		{
			SPContentType val6 = list.ParentWeb.AvailableContentTypes[SPBuiltInContentTypeId.Folder];
			val2 = WrapIntoTypeContainer((cmisTypeDefinitionType[])(object)new cmisTypeDefinitionType[1] { WrapContentTypeIntoCmisTypeDefinition(list, val6, includePropertyDefinitions) })[0];
			tempHelperDict.Add(val2.type.id, val6);
		}
		list2.Add(val);
		list2.Add(val2);
		return list2.ToArray();
	}

	private unsafe static cmisTypeDefinitionType[] EnsureDocumentAndFolderTypesExist(SPList list, cmisTypeDefinitionType[] children, bool includePropertyDefinitions)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			ULS.SendTraceTag(1667208u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Error - list is null in EnsureDocumentAndFolderTypesExist");
			throw new ArgumentNullException("list");
		}
		if (children == null)
		{
			ULS.SendTraceTag(1667209u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Error - children is null in EnsureDocumentAndFolderTypesExist");
			throw new ArgumentNullException("children");
		}
		List<cmisTypeDefinitionType> list2 = children.ToList();
		cmisTypeDefinitionType val = null;
		cmisTypeDefinitionType val2 = null;
		SPContentTypeId val4 = default(SPContentTypeId);
		foreach (cmisTypeDefinitionType val3 in children)
		{
			if (string.Equals(val3.id, "cmis:document", StringComparison.OrdinalIgnoreCase))
			{
				val = val3;
				list2.Remove(val3);
				continue;
			}
			if (string.Equals(val3.id, "cmis:folder", StringComparison.OrdinalIgnoreCase))
			{
				val2 = val3;
				list2.Remove(val3);
				continue;
			}
			((SPContentTypeId)(ref val4))._002Ector(val3.id);
			if (CoreServiceHelper.IsContentTypeDescendant(list, "0x0101", ((object)(*(SPContentTypeId*)(&val4))/*cast due to .constrained prefix*/).ToString(), out var descendantGenerationNumber))
			{
				list2.Remove(val3);
			}
			else if (CoreServiceHelper.IsContentTypeDescendant(list, "0x0120", ((object)(*(SPContentTypeId*)(&val4))/*cast due to .constrained prefix*/).ToString(), out descendantGenerationNumber))
			{
				list2.Remove(val3);
			}
		}
		if (val == null)
		{
			val = WrapContentTypeIntoCmisTypeDefinition(list, list.ParentWeb.AvailableContentTypes[SPBuiltInContentTypeId.Document], includePropertyDefinitions);
		}
		if (val2 == null)
		{
			val2 = WrapContentTypeIntoCmisTypeDefinition(list, list.ParentWeb.AvailableContentTypes[SPBuiltInContentTypeId.Folder], includePropertyDefinitions);
		}
		list2.Add(val);
		list2.Add(val2);
		return list2.ToArray();
	}

	public static cmisTypeDefinitionType GetTypeDefinition(SPWeb web, SPList list, string typeId, cmisExtensionType extension, out Dictionary<string, SPContentType> helperDict)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("typeId", typeId);
		helperDict = new Dictionary<string, SPContentType>();
		typeId = CoreServiceHelper.ConvertCMISTypeToSPType(list, typeId);
		SPContentType sPContentType = GetSPContentType(list, typeId);
		if (!CoreServiceHelper.IsContentTypeDescendant(list, "0x0120", ((object)sPContentType.Id/*cast due to .constrained prefix*/).ToString(), out var descendantGenerationNumber) && !CoreServiceHelper.IsContentTypeDescendant(list, "0x0101", ((object)sPContentType.Id/*cast due to .constrained prefix*/).ToString(), out descendantGenerationNumber))
		{
			SPContentType sPDocumentContentType = CoreServiceHelper.GetSPDocumentContentType(list);
			if (sPDocumentContentType == null || !((object)sPDocumentContentType.Id/*cast due to .constrained prefix*/).Equals((object)sPContentType.Id))
			{
				SPContentType sPFolderContentType = CoreServiceHelper.GetSPFolderContentType(list);
				if (sPFolderContentType == null || !((object)sPFolderContentType.Id/*cast due to .constrained prefix*/).Equals((object)sPContentType.Id))
				{
					ULS.SendTraceTag(373455u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreRepositoryService::GetTypeDefinition() - content type is not supported. Throwing.");
					throw new NotSupportedException(CMISResourcesHelper.GetResourceString("CmisContentTypeIsNotSupported"));
				}
			}
		}
		cmisTypeDefinitionType val = WrapContentTypeIntoCmisTypeDefinition(list, sPContentType, includeProperties: true);
		helperDict.Add(val.id, sPContentType);
		return val;
	}

	private static SPContentType GetSPContentType(SPList list, string typeId)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = null;
		try
		{
			SPContentTypeId val2 = default(SPContentTypeId);
			((SPContentTypeId)(ref val2))._002Ector(typeId);
			val = list.ContentTypes[val2];
			if (val == null)
			{
				SPContentTypeCollection availableContentTypes = list.ParentWeb.AvailableContentTypes;
				val = availableContentTypes[val2];
				if (val == null || (!((object)val.Id/*cast due to .constrained prefix*/).Equals((object)SPBuiltInContentTypeId.Document) && !((object)val.Id/*cast due to .constrained prefix*/).Equals((object)SPBuiltInContentTypeId.Folder)))
				{
					val = null;
					ULS.SendTraceTag(373457u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreRepositoryService::GetSPContentType() - object not found. Throwing.");
					throw new ObjectNotFoundException();
				}
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(373458u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			throw new InvalidArgumentException("typeId", ex.Message);
		}
		if (val == null)
		{
			ULS.SendTraceTag(373459u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisContentTypeIsNull"));
			ULS.SendTraceTag(373460u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreRepositoryService::GetSpContentType() - content type is null. Throwing.");
			throw new ObjectNotFoundException();
		}
		return val;
	}

	private static cmisTypeDefinitionType[] GetTypeChildren(SPList list, string typeId, bool myIncludeProperties, int mySkipCount, int myMaxItems, out bool hasMoreItems, out int numItems, out Dictionary<string, SPContentType> helperDict)
	{
		hasMoreItems = false;
		helperDict = new Dictionary<string, SPContentType>();
		numItems = 0;
		List<cmisTypeDefinitionType> list2 = new List<cmisTypeDefinitionType>();
		if (!string.IsNullOrEmpty(typeId))
		{
			GetSPContentType(list, typeId);
		}
		int integer = CoreServiceBase.GetInteger((int?)null, CMISParameterInteger.TypeDepth);
		Dictionary<string, SPContentType> helperDict2;
		cmisTypeContainer[] oldestChildren = GetOldestChildren(list, typeId, integer, myIncludeProperties, out helperDict2);
		if (oldestChildren == null)
		{
			return null;
		}
		numItems = oldestChildren.Length;
		int num = 0;
		checked
		{
			for (int i = 0; i < oldestChildren.Length; i++)
			{
				if (num < mySkipCount)
				{
					num++;
					continue;
				}
				if (list2.Count < myMaxItems)
				{
					cmisTypeDefinitionType type = oldestChildren[i].type;
					list2.Add(type);
					helperDict.Add(type.id, helperDict2[type.id]);
					continue;
				}
				hasMoreItems = true;
				break;
			}
			return list2.ToArray();
		}
	}

	private static cmisTypeDefinitionType[] GetTypeChildrenOfAll(SPList list, string typeId, bool myIncludeProperties, out Dictionary<string, SPContentType> helperDict)
	{
		helperDict = new Dictionary<string, SPContentType>();
		List<cmisTypeDefinitionType> list2 = new List<cmisTypeDefinitionType>();
		int? value = null;
		bool hasMoreItems = true;
		while (hasMoreItems)
		{
			list2.AddRange(GetTypeChildren(list, typeId, myIncludeProperties, 0, CoreServiceBase.GetInteger(value, CMISParameterInteger.MaxItems), out hasMoreItems, out var _, out helperDict));
		}
		return list2.ToArray();
	}

	private static List<cmisPropertyDefinitionType> GetCommonTypePropertyDefinition(SPList list, SPContentType contentType, bool isBaseType, HashSet<string> savedPropertyDefinition)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected O, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected O, but got Unknown
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Expected O, but got Unknown
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Expected O, but got Unknown
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected O, but got Unknown
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Expected O, but got Unknown
		List<cmisPropertyDefinitionType> list2 = new List<cmisPropertyDefinitionType>();
		CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(null);
		cmisPropertyStringDefinitionType val = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val).queryable = true;
		string queryName = (((cmisPropertyDefinitionType)val).id = enumPropertiesDocument.name.ToString());
		((cmisPropertyDefinitionType)val).queryName = queryName;
		((cmisPropertyDefinitionType)val).localName = cmisPropertyContainer.GetLocalNameByQueryName(enumPropertiesDocument.name.ToString());
		((cmisPropertyDefinitionType)val).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val).localName);
		((cmisPropertyDefinitionType)val).required = true;
		((cmisPropertyDefinitionType)val).updatability = (enumUpdatability)((!list.ForceCheckout || IsFolderDescendant(list, contentType)) ? 1 : 2);
		((cmisPropertyDefinitionType)val).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val).orderable = true;
		((cmisPropertyDefinitionType)val).openChoice = false;
		((cmisPropertyDefinitionType)val).openChoiceSpecified = true;
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val);
		cmisPropertyIdDefinitionType val2 = new cmisPropertyIdDefinitionType();
		((cmisPropertyDefinitionType)val2).required = false;
		((cmisPropertyDefinitionType)val2).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val2).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val2).propertyType = (enumPropertyType)1;
		((cmisPropertyDefinitionType)val2).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val2).updatability = (enumUpdatability)0;
		val2.choice = null;
		((cmisPropertyDefinitionType)val2).openChoice = false;
		((cmisPropertyDefinitionType)val2).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val2).queryable = false;
		string id = (((cmisPropertyDefinitionType)val2).queryName = enumPropertiesDocument.objectId.ToString());
		((cmisPropertyDefinitionType)val2).id = id;
		((cmisPropertyDefinitionType)val2).localName = cmisPropertyContainer.GetLocalNameByQueryName(enumPropertiesDocument.objectId.ToString());
		((cmisPropertyDefinitionType)val2).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val2).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val2).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val2).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val2);
		cmisPropertyIdDefinitionType val3 = new cmisPropertyIdDefinitionType();
		((cmisPropertyDefinitionType)val3).required = false;
		((cmisPropertyDefinitionType)val3).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val3).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val3).propertyType = (enumPropertyType)1;
		((cmisPropertyDefinitionType)val3).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val3).updatability = (enumUpdatability)0;
		val3.choice = null;
		((cmisPropertyDefinitionType)val3).openChoice = false;
		((cmisPropertyDefinitionType)val3).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val3).queryable = false;
		string id2 = (((cmisPropertyDefinitionType)val3).queryName = enumPropertiesDocument.baseTypeId.ToString());
		((cmisPropertyDefinitionType)val3).id = id2;
		((cmisPropertyDefinitionType)val3).localName = cmisPropertyContainer.GetLocalNameByQueryName(enumPropertiesDocument.baseTypeId.ToString());
		((cmisPropertyDefinitionType)val3).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val3).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val3).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val3).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val3);
		cmisPropertyIdDefinitionType val4 = new cmisPropertyIdDefinitionType();
		((cmisPropertyDefinitionType)val4).required = true;
		((cmisPropertyDefinitionType)val4).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val4).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val4).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val4).updatability = (enumUpdatability)3;
		val4.choice = null;
		((cmisPropertyDefinitionType)val4).openChoice = false;
		((cmisPropertyDefinitionType)val4).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val4).propertyType = (enumPropertyType)1;
		((cmisPropertyDefinitionType)val4).queryable = false;
		string id3 = (((cmisPropertyDefinitionType)val4).queryName = enumPropertiesDocument.objectTypeId.ToString());
		((cmisPropertyDefinitionType)val4).id = id3;
		((cmisPropertyDefinitionType)val4).localName = cmisPropertyContainer.GetLocalNameByQueryName(enumPropertiesDocument.objectTypeId.ToString());
		((cmisPropertyDefinitionType)val4).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val4).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val4).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val4).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val4);
		cmisPropertyStringDefinitionType val5 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val5).required = false;
		((cmisPropertyDefinitionType)val5).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val5).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val5).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val5).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val5).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val5).updatability = (enumUpdatability)0;
		val5.choice = null;
		((cmisPropertyDefinitionType)val5).openChoice = false;
		((cmisPropertyDefinitionType)val5).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val5).queryable = true;
		((cmisPropertyDefinitionType)val5).orderable = true;
		string id4 = (((cmisPropertyDefinitionType)val5).queryName = enumPropertiesDocument.createdBy.ToString());
		((cmisPropertyDefinitionType)val5).id = id4;
		((cmisPropertyDefinitionType)val5).localName = cmisPropertyContainer.GetLocalNameByQueryName(enumPropertiesDocument.createdBy.ToString());
		((cmisPropertyDefinitionType)val5).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val5).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val5).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val5).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val5);
		cmisPropertyDateTimeDefinitionType val6 = new cmisPropertyDateTimeDefinitionType();
		((cmisPropertyDefinitionType)val6).required = false;
		((cmisPropertyDefinitionType)val6).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val6).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val6).propertyType = (enumPropertyType)3;
		((cmisPropertyDefinitionType)val6).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val6).updatability = (enumUpdatability)0;
		val6.choice = null;
		((cmisPropertyDefinitionType)val6).openChoice = false;
		((cmisPropertyDefinitionType)val6).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val6).queryable = true;
		((cmisPropertyDefinitionType)val6).orderable = true;
		string id5 = (((cmisPropertyDefinitionType)val6).queryName = enumPropertiesDocument.creationDate.ToString());
		((cmisPropertyDefinitionType)val6).id = id5;
		((cmisPropertyDefinitionType)val6).localName = cmisPropertyContainer.GetLocalNameByQueryName(enumPropertiesDocument.creationDate.ToString());
		((cmisPropertyDefinitionType)val6).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val6).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val6).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val6).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val6);
		cmisPropertyStringDefinitionType val7 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val7).required = false;
		((cmisPropertyDefinitionType)val7).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val7).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val7).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val7).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val7).updatability = (enumUpdatability)0;
		val7.choice = null;
		((cmisPropertyDefinitionType)val7).openChoice = false;
		((cmisPropertyDefinitionType)val7).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val7).queryable = true;
		((cmisPropertyDefinitionType)val7).orderable = true;
		string id6 = (((cmisPropertyDefinitionType)val7).queryName = enumPropertiesDocument.lastModifiedBy.ToString());
		((cmisPropertyDefinitionType)val7).id = id6;
		((cmisPropertyDefinitionType)val7).localName = cmisPropertyContainer.GetLocalNameByQueryName(enumPropertiesDocument.lastModifiedBy.ToString());
		((cmisPropertyDefinitionType)val7).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val7).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val7).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val7).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val7);
		cmisPropertyDateTimeDefinitionType val8 = new cmisPropertyDateTimeDefinitionType();
		((cmisPropertyDefinitionType)val8).required = false;
		((cmisPropertyDefinitionType)val8).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val8).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val8).propertyType = (enumPropertyType)3;
		((cmisPropertyDefinitionType)val8).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val8).updatability = (enumUpdatability)0;
		val8.choice = null;
		((cmisPropertyDefinitionType)val8).openChoice = false;
		((cmisPropertyDefinitionType)val8).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val8).queryable = true;
		((cmisPropertyDefinitionType)val8).orderable = true;
		string id7 = (((cmisPropertyDefinitionType)val8).queryName = enumPropertiesDocument.lastModificationDate.ToString());
		((cmisPropertyDefinitionType)val8).id = id7;
		((cmisPropertyDefinitionType)val8).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val8).queryName);
		((cmisPropertyDefinitionType)val8).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val8).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val8).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val8).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val8);
		cmisPropertyStringDefinitionType val9 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val9).required = false;
		((cmisPropertyDefinitionType)val9).inherited = !isBaseType;
		((cmisPropertyDefinitionType)val9).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val9).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val9).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val9).updatability = (enumUpdatability)0;
		val9.choice = null;
		((cmisPropertyDefinitionType)val9).openChoice = false;
		((cmisPropertyDefinitionType)val9).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val9).queryable = false;
		string id8 = (((cmisPropertyDefinitionType)val9).queryName = enumPropertiesDocument.changeToken.ToString());
		((cmisPropertyDefinitionType)val9).id = id8;
		((cmisPropertyDefinitionType)val9).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val9).queryName);
		((cmisPropertyDefinitionType)val9).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val9).localName);
		((cmisPropertyDefinitionType)val9).orderable = false;
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val9).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val9).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val9);
		return list2;
	}

	private static List<cmisPropertyDefinitionType> GetDocumentTypePropertyDefinition(SPList list, SPContentType contentType, bool isBaseDocumentType, HashSet<string> savedPropertyDefinition)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected O, but got Unknown
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Expected O, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Expected O, but got Unknown
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Expected O, but got Unknown
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Expected O, but got Unknown
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Expected O, but got Unknown
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Expected O, but got Unknown
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Expected O, but got Unknown
		//IL_0900: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Expected O, but got Unknown
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Expected O, but got Unknown
		List<cmisPropertyDefinitionType> list2 = new List<cmisPropertyDefinitionType>();
		CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(null);
		list2.AddRange(GetCommonTypePropertyDefinition(list, contentType, isBaseDocumentType, savedPropertyDefinition));
		cmisPropertyBooleanDefinitionType val = new cmisPropertyBooleanDefinitionType();
		((cmisPropertyDefinitionType)val).required = false;
		((cmisPropertyDefinitionType)val).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val).propertyType = (enumPropertyType)0;
		((cmisPropertyDefinitionType)val).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val).updatability = (enumUpdatability)0;
		val.choice = null;
		((cmisPropertyDefinitionType)val).openChoice = false;
		((cmisPropertyDefinitionType)val).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val).queryable = false;
		string id = (((cmisPropertyDefinitionType)val).queryName = enumPropertiesDocument.isImmutable.ToString());
		((cmisPropertyDefinitionType)val).id = id;
		((cmisPropertyDefinitionType)val).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val).queryName);
		((cmisPropertyDefinitionType)val).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val);
		cmisPropertyBooleanDefinitionType val2 = new cmisPropertyBooleanDefinitionType();
		((cmisPropertyDefinitionType)val2).required = false;
		((cmisPropertyDefinitionType)val2).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val2).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val2).propertyType = (enumPropertyType)0;
		((cmisPropertyDefinitionType)val2).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val2).updatability = (enumUpdatability)0;
		val2.choice = null;
		((cmisPropertyDefinitionType)val2).openChoice = false;
		((cmisPropertyDefinitionType)val2).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val2).queryable = false;
		string id2 = (((cmisPropertyDefinitionType)val2).queryName = enumPropertiesDocument.isLatestVersion.ToString());
		((cmisPropertyDefinitionType)val2).id = id2;
		((cmisPropertyDefinitionType)val2).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val2).queryName);
		((cmisPropertyDefinitionType)val2).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val2).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val2).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val2).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val2);
		cmisPropertyBooleanDefinitionType val3 = new cmisPropertyBooleanDefinitionType();
		((cmisPropertyDefinitionType)val3).required = false;
		((cmisPropertyDefinitionType)val3).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val3).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val3).propertyType = (enumPropertyType)0;
		((cmisPropertyDefinitionType)val3).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val3).updatability = (enumUpdatability)0;
		val3.choice = null;
		((cmisPropertyDefinitionType)val3).openChoice = false;
		((cmisPropertyDefinitionType)val3).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val3).queryable = false;
		string id3 = (((cmisPropertyDefinitionType)val3).queryName = enumPropertiesDocument.isMajorVersion.ToString());
		((cmisPropertyDefinitionType)val3).id = id3;
		((cmisPropertyDefinitionType)val3).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val3).queryName);
		((cmisPropertyDefinitionType)val3).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val3).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val3).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val3).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val3);
		cmisPropertyBooleanDefinitionType val4 = new cmisPropertyBooleanDefinitionType();
		((cmisPropertyDefinitionType)val4).required = false;
		((cmisPropertyDefinitionType)val4).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val4).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val4).propertyType = (enumPropertyType)0;
		((cmisPropertyDefinitionType)val4).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val4).updatability = (enumUpdatability)0;
		val4.choice = null;
		((cmisPropertyDefinitionType)val4).openChoice = false;
		((cmisPropertyDefinitionType)val4).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val4).queryable = false;
		string id4 = (((cmisPropertyDefinitionType)val4).queryName = enumPropertiesDocument.isLatestMajorVersion.ToString());
		((cmisPropertyDefinitionType)val4).id = id4;
		((cmisPropertyDefinitionType)val4).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val4).queryName);
		((cmisPropertyDefinitionType)val4).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val4).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val4).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val4).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val4);
		cmisPropertyStringDefinitionType val5 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val5).required = false;
		((cmisPropertyDefinitionType)val5).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val5).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val5).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val5).updatability = (enumUpdatability)0;
		val5.choice = null;
		((cmisPropertyDefinitionType)val5).openChoice = false;
		((cmisPropertyDefinitionType)val5).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val5).queryable = false;
		string id5 = (((cmisPropertyDefinitionType)val5).queryName = enumPropertiesDocument.versionLabel.ToString());
		((cmisPropertyDefinitionType)val5).id = id5;
		((cmisPropertyDefinitionType)val5).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val5).queryName);
		((cmisPropertyDefinitionType)val5).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val5).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val5).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val5).displayName);
		list2.Add((cmisPropertyDefinitionType)(object)val5);
		cmisPropertyIdDefinitionType val6 = new cmisPropertyIdDefinitionType();
		((cmisPropertyDefinitionType)val6).required = false;
		((cmisPropertyDefinitionType)val6).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val6).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val6).propertyType = (enumPropertyType)1;
		((cmisPropertyDefinitionType)val6).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val6).updatability = (enumUpdatability)0;
		val6.choice = null;
		((cmisPropertyDefinitionType)val6).openChoice = false;
		((cmisPropertyDefinitionType)val6).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val6).queryable = false;
		string id6 = (((cmisPropertyDefinitionType)val6).queryName = enumPropertiesDocument.versionSeriesId.ToString());
		((cmisPropertyDefinitionType)val6).id = id6;
		((cmisPropertyDefinitionType)val6).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val6).queryName);
		((cmisPropertyDefinitionType)val6).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val6).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val6).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val6).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val6);
		cmisPropertyBooleanDefinitionType val7 = new cmisPropertyBooleanDefinitionType();
		((cmisPropertyDefinitionType)val7).required = false;
		((cmisPropertyDefinitionType)val7).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val7).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val7).propertyType = (enumPropertyType)0;
		((cmisPropertyDefinitionType)val7).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val7).updatability = (enumUpdatability)0;
		val7.choice = null;
		((cmisPropertyDefinitionType)val7).openChoice = false;
		((cmisPropertyDefinitionType)val7).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val7).queryable = false;
		string id7 = (((cmisPropertyDefinitionType)val7).queryName = enumPropertiesDocument.isVersionSeriesCheckedOut.ToString());
		((cmisPropertyDefinitionType)val7).id = id7;
		((cmisPropertyDefinitionType)val7).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val7).queryName);
		((cmisPropertyDefinitionType)val7).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val7).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val7).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val7).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val7);
		cmisPropertyStringDefinitionType val8 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val8).required = false;
		((cmisPropertyDefinitionType)val8).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val8).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val8).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val8).updatability = (enumUpdatability)0;
		val8.choice = null;
		((cmisPropertyDefinitionType)val8).openChoice = false;
		((cmisPropertyDefinitionType)val8).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val8).queryable = true;
		string id8 = (((cmisPropertyDefinitionType)val8).queryName = enumPropertiesDocument.versionSeriesCheckedOutBy.ToString());
		((cmisPropertyDefinitionType)val8).id = id8;
		((cmisPropertyDefinitionType)val8).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val8).queryName);
		((cmisPropertyDefinitionType)val8).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val8).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val8).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val8).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val8);
		cmisPropertyIdDefinitionType val9 = new cmisPropertyIdDefinitionType();
		((cmisPropertyDefinitionType)val9).required = false;
		((cmisPropertyDefinitionType)val9).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val9).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val9).propertyType = (enumPropertyType)1;
		((cmisPropertyDefinitionType)val9).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val9).updatability = (enumUpdatability)0;
		val9.choice = null;
		((cmisPropertyDefinitionType)val9).openChoice = false;
		((cmisPropertyDefinitionType)val9).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val9).queryable = false;
		string id9 = (((cmisPropertyDefinitionType)val9).queryName = enumPropertiesDocument.versionSeriesCheckedOutId.ToString());
		((cmisPropertyDefinitionType)val9).id = id9;
		((cmisPropertyDefinitionType)val9).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val9).queryName);
		((cmisPropertyDefinitionType)val9).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val9).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val9).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val9).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val9);
		cmisPropertyStringDefinitionType val10 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val10).required = false;
		((cmisPropertyDefinitionType)val10).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val10).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val10).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val10).updatability = (enumUpdatability)0;
		val10.choice = null;
		((cmisPropertyDefinitionType)val10).openChoice = false;
		((cmisPropertyDefinitionType)val10).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val10).queryable = false;
		string id10 = (((cmisPropertyDefinitionType)val10).queryName = enumPropertiesDocument.checkinComment.ToString());
		((cmisPropertyDefinitionType)val10).id = id10;
		((cmisPropertyDefinitionType)val10).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val10).queryName);
		((cmisPropertyDefinitionType)val10).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val10).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val10).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val10).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val10);
		cmisPropertyIntegerDefinitionType val11 = new cmisPropertyIntegerDefinitionType();
		((cmisPropertyDefinitionType)val11).required = false;
		((cmisPropertyDefinitionType)val11).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val11).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val11).propertyType = (enumPropertyType)2;
		((cmisPropertyDefinitionType)val11).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val11).updatability = (enumUpdatability)0;
		val11.choice = null;
		((cmisPropertyDefinitionType)val11).openChoice = false;
		((cmisPropertyDefinitionType)val11).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val11).queryable = true;
		string id11 = (((cmisPropertyDefinitionType)val11).queryName = enumPropertiesDocument.contentStreamLength.ToString());
		((cmisPropertyDefinitionType)val11).id = id11;
		((cmisPropertyDefinitionType)val11).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val11).queryName);
		((cmisPropertyDefinitionType)val11).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val11).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val11).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val11).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val11);
		cmisPropertyStringDefinitionType val12 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val12).required = false;
		((cmisPropertyDefinitionType)val12).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val12).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val12).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val12).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val12).updatability = (enumUpdatability)0;
		val12.choice = null;
		((cmisPropertyDefinitionType)val12).openChoice = false;
		((cmisPropertyDefinitionType)val12).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val12).queryable = false;
		string id12 = (((cmisPropertyDefinitionType)val12).queryName = enumPropertiesDocument.contentStreamMimeType.ToString());
		((cmisPropertyDefinitionType)val12).id = id12;
		((cmisPropertyDefinitionType)val12).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val12).queryName);
		((cmisPropertyDefinitionType)val12).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val12).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val12).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val12).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val12);
		cmisPropertyStringDefinitionType val13 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val13).required = false;
		((cmisPropertyDefinitionType)val13).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val13).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val13).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val13).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val13).openChoice = false;
		((cmisPropertyDefinitionType)val13).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val13).queryable = true;
		string id13 = (((cmisPropertyDefinitionType)val13).queryName = enumPropertiesDocument.contentStreamFileName.ToString());
		((cmisPropertyDefinitionType)val13).id = id13;
		((cmisPropertyDefinitionType)val13).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val13).queryName);
		((cmisPropertyDefinitionType)val13).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val13).localName);
		((cmisPropertyDefinitionType)val13).orderable = true;
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val13).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val13).queryName);
		savedPropertyDefinition.Add("Name");
		list2.Add((cmisPropertyDefinitionType)(object)val13);
		cmisPropertyIdDefinitionType val14 = new cmisPropertyIdDefinitionType();
		((cmisPropertyDefinitionType)val14).required = false;
		((cmisPropertyDefinitionType)val14).inherited = !isBaseDocumentType;
		((cmisPropertyDefinitionType)val14).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val14).propertyType = (enumPropertyType)1;
		((cmisPropertyDefinitionType)val14).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val14).updatability = (enumUpdatability)0;
		val14.choice = null;
		((cmisPropertyDefinitionType)val14).openChoice = false;
		((cmisPropertyDefinitionType)val14).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val14).queryable = false;
		string id14 = (((cmisPropertyDefinitionType)val14).queryName = enumPropertiesDocument.contentStreamId.ToString());
		((cmisPropertyDefinitionType)val14).id = id14;
		((cmisPropertyDefinitionType)val14).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val14).queryName);
		((cmisPropertyDefinitionType)val14).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val14).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val14).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val14).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val14);
		return list2;
	}

	private static List<cmisPropertyDefinitionType> GetFolderTypePropertyDefinition(SPList list, SPContentType contentType, bool isBaseFolderType, HashSet<string> savedPropertyDefinition)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		List<cmisPropertyDefinitionType> list2 = new List<cmisPropertyDefinitionType>();
		CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(null);
		list2.AddRange(GetCommonTypePropertyDefinition(list, contentType, isBaseFolderType, savedPropertyDefinition));
		cmisPropertyIdDefinitionType val = new cmisPropertyIdDefinitionType();
		((cmisPropertyDefinitionType)val).required = false;
		((cmisPropertyDefinitionType)val).inherited = !isBaseFolderType;
		((cmisPropertyDefinitionType)val).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val).propertyType = (enumPropertyType)1;
		((cmisPropertyDefinitionType)val).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val).updatability = (enumUpdatability)0;
		val.choice = null;
		((cmisPropertyDefinitionType)val).openChoice = false;
		((cmisPropertyDefinitionType)val).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val).queryable = false;
		string id = (((cmisPropertyDefinitionType)val).queryName = enumPropertiesFolder.parentId.ToString());
		((cmisPropertyDefinitionType)val).id = id;
		((cmisPropertyDefinitionType)val).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val).queryName);
		((cmisPropertyDefinitionType)val).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val);
		cmisPropertyStringDefinitionType val2 = new cmisPropertyStringDefinitionType();
		((cmisPropertyDefinitionType)val2).required = false;
		((cmisPropertyDefinitionType)val2).inherited = !isBaseFolderType;
		((cmisPropertyDefinitionType)val2).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val2).propertyType = (enumPropertyType)6;
		((cmisPropertyDefinitionType)val2).cardinality = (enumCardinality)0;
		((cmisPropertyDefinitionType)val2).updatability = (enumUpdatability)0;
		val2.choice = null;
		((cmisPropertyDefinitionType)val2).openChoice = false;
		((cmisPropertyDefinitionType)val2).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val2).queryable = false;
		string id2 = (((cmisPropertyDefinitionType)val2).queryName = enumPropertiesFolder.path.ToString());
		((cmisPropertyDefinitionType)val2).id = id2;
		((cmisPropertyDefinitionType)val2).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val2).queryName);
		((cmisPropertyDefinitionType)val2).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val2).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val2).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val2).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val2);
		cmisPropertyIdDefinitionType val3 = new cmisPropertyIdDefinitionType();
		((cmisPropertyDefinitionType)val3).required = false;
		((cmisPropertyDefinitionType)val3).inherited = !isBaseFolderType;
		((cmisPropertyDefinitionType)val3).inheritedSpecified = true;
		((cmisPropertyDefinitionType)val3).propertyType = (enumPropertyType)1;
		((cmisPropertyDefinitionType)val3).cardinality = (enumCardinality)1;
		((cmisPropertyDefinitionType)val3).updatability = (enumUpdatability)0;
		val3.choice = null;
		((cmisPropertyDefinitionType)val3).openChoice = false;
		((cmisPropertyDefinitionType)val3).openChoiceSpecified = true;
		((cmisPropertyDefinitionType)val3).queryable = false;
		string id3 = (((cmisPropertyDefinitionType)val3).queryName = enumPropertiesFolder.allowedChildObjectTypeIds.ToString());
		((cmisPropertyDefinitionType)val3).id = id3;
		((cmisPropertyDefinitionType)val3).localName = cmisPropertyContainer.GetLocalNameByQueryName(((cmisPropertyDefinitionType)val3).queryName);
		((cmisPropertyDefinitionType)val3).displayName = CmisPropertyContainerOfVersion.GetDisplayNameByLocalName(contentType, ((cmisPropertyDefinitionType)val3).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val3).localName);
		savedPropertyDefinition.Add(((cmisPropertyDefinitionType)val3).queryName);
		list2.Add((cmisPropertyDefinitionType)(object)val3);
		return list2;
	}

	private static cmisTypeDefinitionType WrapContentTypeIntoCmisTypeDefinition(SPList list, SPContentType ctype, bool includeProperties)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		if (ctype == null)
		{
			return null;
		}
		bool flag = IsFolderType(list, ctype);
		cmisTypeDefinitionType val2;
		if (flag)
		{
			ULS.SendTraceTag(373461u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CoreServiceBase.GetResourceString("IsFolderBasedTypeIsTrue"));
			cmisTypeFolderDefinitionType val = new cmisTypeFolderDefinitionType();
			((cmisTypeDefinitionType)val).id = CoreServiceHelper.WrapContentTypeIdIntoCmisId(list, ctype, flag);
			if (((cmisTypeDefinitionType)val).id == "cmis:folder")
			{
				((cmisTypeDefinitionType)val).queryName = "cmis:folder";
			}
			else
			{
				((cmisTypeDefinitionType)val).queryName = StringHelper.MakeBNFCompliant(ctype.Name);
			}
			((cmisTypeDefinitionType)val).baseId = "cmis:folder";
			val2 = (cmisTypeDefinitionType)(object)val;
		}
		else
		{
			if (!IsDocumentType(list, ctype))
			{
				return null;
			}
			ULS.SendTraceTag(373462u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CoreServiceBase.GetResourceString("IsFolderBasedTypeIsFalse"));
			cmisTypeDocumentDefinitionType val3 = new cmisTypeDocumentDefinitionType();
			((cmisTypeDefinitionType)val3).id = CoreServiceHelper.WrapContentTypeIdIntoCmisId(list, ctype, flag);
			if (((cmisTypeDefinitionType)val3).id == "cmis:document")
			{
				((cmisTypeDefinitionType)val3).queryName = "cmis:document";
			}
			else
			{
				((cmisTypeDefinitionType)val3).queryName = StringHelper.MakeBNFCompliant(ctype.Name);
			}
			((cmisTypeDefinitionType)val3).baseId = "cmis:document";
			val3.versionable = list.EnableVersioning;
			if (CoreServiceHelper.IsContentTypeDescendant(list, "0x0101", ((object)ctype.Id/*cast due to .constrained prefix*/).ToString(), out var _))
			{
				val3.contentStreamAllowed = (enumContentStreamAllowed)2;
			}
			else
			{
				val3.contentStreamAllowed = (enumContentStreamAllowed)0;
			}
			val2 = (cmisTypeDefinitionType)(object)val3;
		}
		LoadBaseTypeInfo(list, val2, ctype);
		if (includeProperties)
		{
			List<cmisPropertyDefinitionType> list2 = new List<cmisPropertyDefinitionType>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (flag)
			{
				List<cmisPropertyDefinitionType> folderTypePropertyDefinition = GetFolderTypePropertyDefinition(list, ctype, val2.id == "cmis:folder", hashSet);
				list2.AddRange(folderTypePropertyDefinition);
			}
			else
			{
				List<cmisPropertyDefinitionType> documentTypePropertyDefinition = GetDocumentTypePropertyDefinition(list, ctype, val2.id == "cmis:document", hashSet);
				list2.AddRange(documentTypePropertyDefinition);
			}
			foreach (SPField item in (SPBaseCollection)ctype.Fields)
			{
				SPField val4 = item;
				if (val4.Hidden)
				{
					ULS.SendTraceTag(373463u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CMISResourcesHelper.GetResourceString("CmisPropertyIsHidden") + val4.Title);
				}
				else if (!string.Equals(val4.StaticName, "Created_x0020_By", StringComparison.OrdinalIgnoreCase) && !string.Equals(val4.StaticName, "Modified_x0020_By", StringComparison.OrdinalIgnoreCase) && !CoreServiceHelper.IsContainedInFilter(val4.StaticName, hashSet) && !CoreServiceHelper.IsContainedInFilter(val4.Title, hashSet) && !isRedundantTypeDefinition(val4))
				{
					cmisPropertyDefinitionType val5 = LoadTypeDefinitionProperties(list, ctype, val4);
					if (val5 == null)
					{
						ULS.SendTraceTag(373464u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotLoadTypeDefProperty") + val4.Title);
					}
					else
					{
						list2.Add(val5);
					}
				}
			}
			val2.Items = list2.ToArray();
		}
		return val2;
	}

	internal static bool IsBaseContentType(SPList list, SPContentType contentType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		SPContentType sPDocumentContentType = CoreServiceHelper.GetSPDocumentContentType(list);
		if (sPDocumentContentType != null && string.Equals(((object)sPDocumentContentType.Id/*cast due to .constrained prefix*/).ToString(), ((object)contentType.Id/*cast due to .constrained prefix*/).ToString(), StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		SPContentType sPFolderContentType = CoreServiceHelper.GetSPFolderContentType(list);
		if (sPFolderContentType != null && string.Equals(((object)sPFolderContentType.Id/*cast due to .constrained prefix*/).ToString(), ((object)contentType.Id/*cast due to .constrained prefix*/).ToString(), StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static bool IsBaseContentType(cmisTypeDefinitionType ctype)
	{
		return string.Equals(ctype.baseId, ctype.id, StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsFolderDescendant(SPList list, SPContentType ctype)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (ctype == null)
		{
			return false;
		}
		int descendantGenerationNumber = 0;
		return CoreServiceHelper.IsContentTypeDescendant(list, "0x0120", ((object)ctype.Id/*cast due to .constrained prefix*/).ToString(), out descendantGenerationNumber);
	}

	private static bool IsDocumentDescendant(SPList list, SPContentType ctype)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (ctype == null)
		{
			return false;
		}
		int descendantGenerationNumber = 0;
		return CoreServiceHelper.IsContentTypeDescendant(list, "0x0101", ((object)ctype.Id/*cast due to .constrained prefix*/).ToString(), out descendantGenerationNumber);
	}

	internal static bool IsFolderType(SPList list, SPContentType ctype)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (ctype == null)
		{
			return false;
		}
		if (!IsFolderDescendant(list, ctype))
		{
			return string.Compare(((object)ctype.Id/*cast due to .constrained prefix*/).ToString(), "0x0120", StringComparison.OrdinalIgnoreCase) == 0;
		}
		return true;
	}

	internal static bool IsFolderType(cmisTypeDefinitionType ctype)
	{
		return string.Equals(ctype.baseId, "cmis:folder", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsDocumentType(SPList list, SPContentType ctype)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (ctype == null)
		{
			return false;
		}
		if (!IsDocumentDescendant(list, ctype))
		{
			return string.Compare(((object)ctype.Id/*cast due to .constrained prefix*/).ToString(), "0x0101", StringComparison.OrdinalIgnoreCase) == 0;
		}
		return true;
	}

	internal static bool IsDocumentType(cmisTypeDefinitionType ctype)
	{
		return string.Equals(ctype.baseId, "cmis:document", StringComparison.OrdinalIgnoreCase);
	}

	private static void LoadBaseTypeInfo(SPList list, cmisTypeDefinitionType typeDef, SPContentType contentType)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		typeDef.displayName = contentType.Name;
		typeDef.description = contentType.Description;
		typeDef.creatable = true;
		typeDef.fileable = true;
		typeDef.queryable = true;
		typeDef.includedInSupertypeQuery = true;
		typeDef.controllableACL = true;
		typeDef.controllablePolicy = false;
		typeDef.parentId = null;
		typeDef.localName = contentType.Name;
		typeDef.localNamespace = string.Empty;
		if (IsBaseContentType(list, contentType))
		{
			typeDef.parentId = "";
		}
		else
		{
			InnerLogicErrorException.Assert(IsFolderDescendant(list, contentType) || IsDocumentDescendant(list, contentType));
			SPContentType parent = contentType.Parent;
			while (typeDef.parentId == null)
			{
				if (IsDocumentType(list, parent.Parent))
				{
					typeDef.parentId = "cmis:document";
					break;
				}
				if (IsFolderType(list, parent.Parent))
				{
					typeDef.parentId = "cmis:folder";
					break;
				}
				foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
				{
					SPContentType val = item;
					if (string.Equals(((object)val.Parent.Id/*cast due to .constrained prefix*/).ToString(), ((object)parent.Parent.Id/*cast due to .constrained prefix*/).ToString(), StringComparison.OrdinalIgnoreCase))
					{
						typeDef.parentId = CoreServiceHelper.ConvertSPTypeToCMISType(list, ((object)val.Id/*cast due to .constrained prefix*/).ToString());
						break;
					}
				}
				parent = parent.Parent;
			}
		}
		if (CoreServiceHelper.IsContentTypeDescendant(list, "0x0101", ((object)contentType.Id/*cast due to .constrained prefix*/).ToString(), out var _))
		{
			typeDef.fulltextIndexed = true;
		}
		else
		{
			typeDef.fulltextIndexed = false;
		}
	}

	private static void LoadCapabilities(cmisRepositoryInfoType repository)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		repository.capabilities = new cmisRepositoryCapabilitiesType();
		repository.capabilities.capabilityJoin = (enumCapabilityJoin)0;
		repository.capabilities.capabilityMultifiling = false;
		repository.capabilities.capabilityPWCSearchable = true;
		repository.capabilities.capabilityPWCUpdatable = true;
		repository.capabilities.capabilityQuery = (enumCapabilityQuery)3;
		repository.capabilities.capabilityUnfiling = false;
		repository.capabilities.capabilityVersionSpecificFiling = false;
		repository.capabilities.capabilityAllVersionsSearchable = false;
		if (((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)33554432))
		{
			repository.capabilities.capabilityACL = (enumCapabilityACL)2;
		}
		else
		{
			repository.capabilities.capabilityACL = (enumCapabilityACL)0;
		}
		repository.capabilities.capabilityChanges = (enumCapabilityChanges)1;
		repository.capabilities.capabilityContentStreamUpdatability = (enumCapabilityContentStreamUpdates)0;
		repository.capabilities.capabilityGetDescendants = false;
		repository.capabilities.capabilityGetFolderTree = true;
		repository.capabilities.capabilityRenditions = (enumCapabilityRendition)0;
		repository.capabilities.capabilityVersionSpecificFiling = false;
	}

	private static bool IsPropertyInherited(SPList list, SPContentType ctype, SPField field)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		SPContentType parent = ctype.Parent;
		if (ctype.Id == parent.Id)
		{
			return false;
		}
		string sPDocumentContentTypeId = CoreServiceHelper.GetSPDocumentContentTypeId(list);
		if (sPDocumentContentTypeId == null || sPDocumentContentTypeId.Equals(((object)ctype.Id/*cast due to .constrained prefix*/).ToString()))
		{
			return false;
		}
		string sPFolderContentTypeId = CoreServiceHelper.GetSPFolderContentTypeId(list);
		if (sPFolderContentTypeId == null || sPFolderContentTypeId.Equals(((object)ctype.Id/*cast due to .constrained prefix*/).ToString()))
		{
			return false;
		}
		if (ctype.Fields.ContainsField(field.StaticName))
		{
			return parent.Fields.ContainsField(field.StaticName);
		}
		return false;
	}

	private static bool LoadTypeDefinitionBasePropeties(cmisPropertyDefinitionType propDef, SPList lst, SPContentType ctype, SPField field)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		propDef.displayName = field.Title;
		string text = (propDef.queryName = field.StaticName);
		string id = (propDef.localName = text);
		propDef.id = id;
		propDef.description = field.Description;
		propDef.cardinality = (enumCardinality)((int)field.Type == 15);
		propDef.inherited = IsPropertyInherited(lst, ctype, field);
		propDef.required = field.Required;
		propDef.inheritedSpecified = true;
		propDef.queryable = field.Filterable;
		propDef.orderable = field.Sortable;
		propDef.updatability = (enumUpdatability)((!field.ReadOnlyField) ? ((!lst.ForceCheckout || IsFolderDescendant(lst, ctype)) ? 1 : 2) : 0);
		if ((int)field.Type == 6 || (int)field.Type == 15)
		{
			cmisPropertyStringDefinitionType val = (cmisPropertyStringDefinitionType)propDef;
			string schemaXml = field.SchemaXml;
			XmlDocument xmlDocument = new XmlDocument();
			using (StringReader input = new StringReader(schemaXml))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			string value = CoreServiceHelper.TryGetXmlElementAttribute(xmlDocument, "Field", "FillInChoice");
			propDef.openChoice = false;
			propDef.openChoiceSpecified = true;
			if (bool.TryParse(value, out var result))
			{
				propDef.openChoice = result;
				propDef.openChoiceSpecified = true;
			}
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("CHOICE");
			List<cmisChoiceString> list = new List<cmisChoiceString>();
			cmisChoiceString val2 = null;
			foreach (XmlNode item in elementsByTagName)
			{
				val2 = new cmisChoiceString();
				val2.value = new string[1] { item.InnerText };
				((cmisChoice)val2).displayName = item.InnerText;
				list.Add(val2);
			}
			val.choice = list.ToArray();
		}
		return true;
	}

	private static cmisPropertyDefinitionType LoadTypeDefinitionProperties(SPList lst, SPContentType ctype, SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected O, but got Unknown
		SPFieldType type = field.Type;
		cmisPropertyDefinitionType val = new cmisPropertyDefinitionType();
		SPFieldType val2 = type;
		switch (val2 - 1)
		{
		case 0:
		{
			cmisPropertyIntegerDefinitionType val9 = new cmisPropertyIntegerDefinitionType();
			((cmisPropertyDefinitionType)val9).propertyType = (enumPropertyType)2;
			int result = 0;
			if (int.TryParse(field.GetProperty("Min"), out result))
			{
				val9.minValue = result.ToString(CultureInfo.InvariantCulture);
			}
			if (int.TryParse(field.GetProperty("Max"), out result))
			{
				val9.maxValue = result.ToString(CultureInfo.InvariantCulture);
			}
			if (int.TryParse(field.GetProperty("Default"), out result))
			{
				val9.maxValue = result.ToString(CultureInfo.InvariantCulture);
			}
			val = (cmisPropertyDefinitionType)(object)val9;
			break;
		}
		case 8:
		case 9:
		{
			cmisPropertyDecimalDefinitionType val5 = new cmisPropertyDecimalDefinitionType();
			((cmisPropertyDefinitionType)val5).propertyType = (enumPropertyType)4;
			decimal result2 = 0m;
			if (decimal.TryParse(field.GetProperty("Min"), out result2))
			{
				val5.minValue = result2;
			}
			if (decimal.TryParse(field.GetProperty("Max"), out result2))
			{
				val5.maxValue = result2;
			}
			if (decimal.TryParse(field.GetProperty("Default"), out result2))
			{
				val5.maxValue = result2;
			}
			val = (cmisPropertyDefinitionType)(object)val5;
			break;
		}
		case 7:
		{
			cmisPropertyBooleanDefinitionType val8 = new cmisPropertyBooleanDefinitionType();
			((cmisPropertyDefinitionType)val8).propertyType = (enumPropertyType)0;
			string defaultValue = field.DefaultValue;
			bool result4 = false;
			if (bool.TryParse(defaultValue, out result4))
			{
				val8.defaultValue.value = new bool[1] { result4 };
			}
			val = (cmisPropertyDefinitionType)(object)val8;
			break;
		}
		case 3:
		{
			string defaultValue = field.DefaultValue;
			cmisPropertyDateTimeDefinitionType val6 = new cmisPropertyDateTimeDefinitionType();
			((cmisPropertyDefinitionType)val6).propertyType = (enumPropertyType)3;
			DateTime result3 = lst.ParentWeb.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			if (DateTime.TryParse(defaultValue, out result3))
			{
				cmisPropertyDateTime val7 = new cmisPropertyDateTime();
				((cmisProperty)val7).localName = "DefaultDateTime";
				((cmisProperty)val7).displayName = "DefaultDateTime";
				val7.value = new DateTime[1] { result3 };
				val6.defaultValue = val7;
			}
			val = (cmisPropertyDefinitionType)(object)val6;
			break;
		}
		case 10:
		{
			cmisPropertyUriDefinitionType val10 = new cmisPropertyUriDefinitionType();
			((cmisPropertyDefinitionType)val10).propertyType = (enumPropertyType)7;
			val = (cmisPropertyDefinitionType)(object)val10;
			break;
		}
		default:
		{
			cmisPropertyStringDefinitionType val3 = new cmisPropertyStringDefinitionType();
			((cmisPropertyDefinitionType)val3).propertyType = (enumPropertyType)6;
			string property = field.GetProperty("MaxLength");
			if (int.TryParse(property, out var result))
			{
				val3.maxLength = result.ToString(CultureInfo.InvariantCulture);
			}
			string defaultValue = field.DefaultValue;
			if (!string.IsNullOrEmpty(defaultValue))
			{
				cmisPropertyString val4 = new cmisPropertyString();
				((cmisProperty)val4).localName = "Default";
				((cmisProperty)val4).displayName = "Default";
				((cmisProperty)val4).queryName = "Default";
				val4.value = new string[1] { defaultValue };
				val3.defaultValue = val4;
			}
			val = (cmisPropertyDefinitionType)(object)val3;
			break;
		}
		}
		LoadTypeDefinitionBasePropeties(val, lst, ctype, field);
		return val;
	}

	private static bool isRedundantTypeDefinition(SPField typeField)
	{
		string[] array = new string[1] { "ContentType" };
		string[] array2 = array;
		foreach (string a in array2)
		{
			if (string.Equals(a, typeField.StaticName, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static cmisACLCapabilityType GetAclCapability(SPWeb web)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		cmisACLCapabilityType val = new cmisACLCapabilityType();
		List<cmisPermissionDefinition> list = new List<cmisPermissionDefinition>();
		Dictionary<SPBasePermissions, List<cmisPermissionDefinition>> dictionary = new Dictionary<SPBasePermissions, List<cmisPermissionDefinition>>();
		foreach (SPBasePermissions mappedSPBasePermission in PermissionsMap.GetMappedSPBasePermissions())
		{
			if (!dictionary.ContainsKey(mappedSPBasePermission))
			{
				dictionary[mappedSPBasePermission] = new List<cmisPermissionDefinition>();
			}
		}
		Dictionary<int, SPRoleDefinition> dictionary2 = new Dictionary<int, SPRoleDefinition>(CoreServiceHelper.NumberOfRolesMappingToCmisBasicPermissions);
		cmisPermissionDefinition val2 = null;
		foreach (SPRoleDefinition item in (SPBaseCollection)web.RoleDefinitions)
		{
			SPRoleDefinition val3 = item;
			if (!CoreServiceHelper.DoesMatchCmisBasicPermission(val3))
			{
				continue;
			}
			val2 = new cmisPermissionDefinition();
			val2.permission = val3.Name;
			val2.description = val3.Description;
			list.Add(val2);
			dictionary2[checked(list.Count - 1)] = val3;
			foreach (SPBasePermissions key in dictionary.Keys)
			{
				if ((SPBasePermissions)(val3.BasePermissions & key) == key)
				{
					dictionary[key].Add(val2);
				}
			}
		}
		val.supportedPermissions = (enumSupportedPermissions)((dictionary2.Count != CoreServiceHelper.NumberOfRolesMappingToCmisBasicPermissions) ? 1 : 2);
		if ((int)val.supportedPermissions == 2)
		{
			foreach (int key2 in dictionary2.Keys)
			{
				val2 = list[key2];
				val2.permission = CoreServiceHelper.GetCmisPermissionName(dictionary2[key2]);
			}
		}
		val.permissions = list.ToArray();
		val.propagation = (enumACLPropagation)0;
		val.mapping = GetPermissionMapping(dictionary);
		return val;
	}

	private static cmisPermissionMapping[] GetPermissionMapping(Dictionary<SPBasePermissions, List<cmisPermissionDefinition>> basePermissionsToCmisPermissionMap)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		List<cmisPermissionMapping> list = new List<cmisPermissionMapping>();
		cmisPermissionMapping val = null;
		List<cmisPermissionDefinition> list2 = null;
		foreach (enumAllowableActionsKey item in PermissionsMap.GeAlloweableActionsKeys())
		{
			list2 = basePermissionsToCmisPermissionMap[PermissionsMap.GetRequiredPermission(item)];
			val = new cmisPermissionMapping();
			val.key = item;
			val.permission = new string[list2.Count];
			for (int i = 0; i < list2.Count; i = checked(i + 1))
			{
				val.permission[i] = list2[i].permission;
			}
			list.Add(val);
		}
		return list.ToArray();
	}
}

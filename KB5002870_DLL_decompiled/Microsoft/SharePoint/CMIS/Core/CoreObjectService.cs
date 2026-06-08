using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CMIS.Core;

public sealed class CoreObjectService : CoreServiceBase
{
	private CoreObjectService()
	{
	}

	public static string CreateDocumentFromSource(SPWeb web, string repositoryId, string sourceId, cmisPropertiesType properties, string folderId, enumVersioningState? versioningState, string[] policies, cmisAccessControlListType addACEs, cmisAccessControlListType removeACEs, ref cmisExtensionType extension)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredStringParameter("sourceId", sourceId);
		CoreServiceHelper.CheckRequiredStringParameter("folderId", folderId);
		CoreServiceHelper.CheckPolicies(policies);
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		if (!listById.EnableVersioning && versioningState.HasValue && (int)versioningState.Value != 0)
		{
			versioningState = (enumVersioningState)0;
		}
		SPListItem listItem = CoreServiceBase.GetSPListItemVersion(listById, sourceId, "sourceId").ListItem;
		SPFolder folderByID = CoreServiceBase.GetFolderByID(listById, folderId);
		if (properties == null || properties.Items == null)
		{
			if (string.Equals(listItem.File.ParentFolder.ServerRelativeUrl, folderByID.ServerRelativeUrl))
			{
				ULS.SendTraceTag(373202u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectservice::CreateDocumentFromSource - file name not unique. FolderID='{0}'. Throwing exception.", (folderId != null) ? folderId : "NULL");
				throw new InvalidArgumentException("targetFolder", CMISResourcesHelper.GetResourceString("CmisNameCannotSameAsSourceFile"));
			}
		}
		else
		{
			CoreServiceHelper.EnsureLocalName(listById, properties.Items);
		}
		cmisPropertiesType properties2 = GetProperties(web, listById, sourceId, null, extension);
		Dictionary<string, cmisProperty> dictionary = new Dictionary<string, cmisProperty>();
		cmisProperty[] items = properties2.Items;
		foreach (cmisProperty val in items)
		{
			if (CmisPropertyContainer.GetDefaultInstance(listById).IsUpdatable(val.queryName) && !dictionary.ContainsKey(val.localName.ToLowerInvariant()))
			{
				dictionary.Add(val.localName.ToLowerInvariant(), val);
			}
		}
		if (properties != null && properties.Items != null)
		{
			cmisProperty[] items2 = properties.Items;
			foreach (cmisProperty val2 in items2)
			{
				if (dictionary.ContainsKey(val2.localName.ToLowerInvariant()))
				{
					dictionary[val2.localName.ToLowerInvariant()] = val2;
				}
				else
				{
					dictionary.Add(val2.localName.ToLowerInvariant(), val2);
				}
			}
		}
		properties2.Items = dictionary.Values.ToArray();
		cmisContentStreamType contentStream = GetContentStream(web, repositoryId, sourceId, null, null, null, extension);
		try
		{
			CoreServiceHelper.GetValueFromCmisExtension(ref extension, "AllowThrowException", "False");
			return CreateDocument(web, repositoryId, properties2, folderId, contentStream, versioningState, policies, addACEs, removeACEs, ref extension);
		}
		finally
		{
			((IDisposable)contentStream)?.Dispose();
		}
	}

	public static cmisObjectType GetObject(SPWeb web, SPList list, string objectId, string filter, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, string renditionFilter, bool? includePolicyIds, bool? includeACL, cmisExtensionType extension)
	{
		//IL_00a7: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		CoreServiceHelper.CheckRenditionFilter(renditionFilter);
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		CoreServiceHelper.CheckIncludePolicyIds(includePolicyIds);
		bool includeAllowableAction = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
		bool includeACL2 = CoreServiceBase.GetBool(includeACL, CMISParameterBool.IncludeACL);
		cmisObjectType val = null;
		if (CoreServiceHelper.IsRootFolderId(objectId))
		{
			return CoreServiceHelper.WrapSPListRootFolderIntoCMISObject(web, list, filter, includeAllowableAction, includeACL2);
		}
		if (CoreServiceBase.IsFileVersionObjectId(objectId))
		{
			SPListItemVersion sPListItemVersion = CoreServiceBase.GetSPListItemVersion(list, objectId, "objectId");
			CoreServiceHelper.CheckFilter(filter, null, sPListItemVersion.ListItem);
			return CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, sPListItemVersion, itemVersionSpecified: true, null, folderSpecified: false, filter, includeAllowableAction, includeACL2);
		}
		SPFolder val2 = null;
		try
		{
			val2 = CoreServiceBase.GetSPFolderWithCheckConstraint(list, objectId);
		}
		catch (ConstraintException ex)
		{
			ConstraintException ex2 = ex;
			ULS.SendTraceTag(373203u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetObject - Caught exception:'{0}'.", ((object)ex2).ToString());
			throw new InvalidArgumentException("objectId", ((Exception)(object)ex2).Message, (Exception)(object)ex2);
		}
		CoreServiceHelper.CheckFilter(filter, null, val2.Item);
		return CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, null, itemVersionSpecified: false, val2, folderSpecified: true, filter, includeAllowableAction, includeACL2);
	}

	public static cmisObjectType GetObjectByPath(SPWeb web, SPList list, string path, string filter, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, string renditionFilter, bool? includePolicyIds, bool? includeACL, cmisExtensionType extension, out string objectId)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("path", path);
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		if (!path.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373204u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetObjectByPath - Path is invalid:'{0}'. Throwing exception.", (path != null) ? path : "NULL");
			throw new InvalidArgumentException("path", (string)null);
		}
		CoreServiceHelper.CheckRenditionFilter(renditionFilter);
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		CoreServiceHelper.CheckIncludePolicyIds(includePolicyIds);
		string text = SPUrlUtility.CombineUrl(list.RootFolder.ServerRelativeUrl, path);
		SPListItem val = null;
		try
		{
			val = web.GetListItem(text);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(373205u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetObjectByPath - caught exception '{0}'.", ex.ToString());
			ULS.SendTraceTag(373206u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "{0}. myPath='{1}'.", CMISResourcesHelper.GetResourceString("CmisFolderIsNotFound"), (text != null) ? text : "NULL");
			throw new ObjectNotFoundException();
		}
		catch (PathTooLongException ex2)
		{
			ULS.SendTraceTag(373207u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetObjectByPath - caught exception '{0}'.", ex2.ToString());
			throw new InvalidArgumentException("path", ex2.Message, (Exception)ex2);
		}
		if (val == null)
		{
			objectId = "-1";
		}
		else
		{
			objectId = ((SPItem)val).ID.ToString(CultureInfo.InvariantCulture);
			CoreServiceHelper.CheckFilter(filter, null, val);
		}
		bool includeAllowableAction = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
		bool includeACL2 = CoreServiceBase.GetBool(includeACL, CMISParameterBool.IncludeACL);
		cmisObjectType val2 = null;
		if (val == null)
		{
			return CoreServiceHelper.WrapSPListRootFolderIntoCMISObject(web, list, filter, includeAllowableAction, includeACL2);
		}
		return CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, val.Versions[0], val.File != null, val.Folder, val.Folder != null, filter, includeAllowableAction, includeACL2);
	}

	public static string CreateDocument(SPWeb web, string repositoryId, cmisPropertiesType properties, string folderId, cmisContentStreamType contentStream, enumVersioningState? versioningState, string[] policies, cmisAccessControlListType addACEs, cmisAccessControlListType removeACEs, ref cmisExtensionType extension)
	{
		//IL_028d: Expected O, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Expected I4, but got Unknown
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredParameter<cmisPropertiesType>("properties", properties);
		CoreServiceHelper.CheckRequiredStringParameter("folderId", folderId);
		CoreServiceHelper.CheckPolicies(policies);
		CoreServiceHelper.CheckContentStream("contentStream", contentStream);
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		CoreServiceHelper.CheckObjectIdNotExist(properties);
		if (listById.EnableVersioning)
		{
			if (!versioningState.HasValue)
			{
				versioningState = (enumVersioningState)3;
			}
			else if ((int)versioningState.Value == 0)
			{
				ULS.SendTraceTag(373208u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateDocument - A valid versioningState must be provided for versioned repositories. List.EnableVersioning='{0}'; versioningState='{1}'.", (listById != null) ? listById.EnableVersioning.ToString() : "NULL", versioningState.HasValue ? versioningState.ToString() : "NULL");
				throw new ConstraintException(CMISResourcesHelper.GetResourceString("CmisVersioningIsNotEnabled"));
			}
		}
		else if (versioningState.HasValue && (int)versioningState.Value != 0)
		{
			versioningState = (enumVersioningState)0;
		}
		SPFolder folderByID = CoreServiceBase.GetFolderByID(listById, folderId);
		CoreServiceHelper.EnsureLocalName(listById, properties.Items);
		CoreServiceHelper.MergeNameAndContentStreamFileName(listById, properties, contentStream);
		if (properties == null || properties.Items == null)
		{
			ULS.SendTraceTag(373209u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateDocument - Local name is not present.");
			throw new InvalidArgumentException("properties", CMISResourcesHelper.GetResourceString("CmisLocalNameMustBeSpecified"));
		}
		cmisProperty cmisPropertyItemByLocalName = CoreServiceHelper.GetCmisPropertyItemByLocalName(listById, properties.Items, "FileLeafRef");
		cmisPropertyString val = (cmisPropertyString)(object)((cmisPropertyItemByLocalName is cmisPropertyString) ? cmisPropertyItemByLocalName : null);
		if (val == null || val.value == null || val.value.Length != 1)
		{
			ULS.SendTraceTag(373210u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateDocument - Local name is not valid. PropertyName='{0}'. #Elements='{1}'", (val != null && val.value != null) ? string.Join(";", val.value) : "NULL", (val != null && val.value != null) ? val.value.Length.ToString(CultureInfo.InvariantCulture) : "NULL");
			throw new ConstraintException(CMISResourcesHelper.GetResourceString("CmisLocalNameMustBeSpecified"));
		}
		CoreServiceHelper.EnsureFileExtensionIsSafe(web, val.value[0]);
		string text = val.value[0];
		if (string.IsNullOrEmpty(text) || text.Contains('/') || text.Contains('\\'))
		{
			ULS.SendTraceTag(373211u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateDocument - Name is invalid. Name='{0}'.", (text != null) ? text : "NULL");
			throw new InvalidArgumentException("properties/FileLeafRef", (string)null);
		}
		SPFile val2 = null;
		web.AllowUnsafeUpdates = true;
		try
		{
			val2 = folderByID.Files.Add(text, contentStream.RawStream);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(373214u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateDocument - Caught exception:'{0}'.", ((object)ex2).ToString());
			throw new NameConstraintViolationException(((Exception)(object)ex2).Message);
		}
		bool flag = false;
		try
		{
			object valueFromCmisExtension = CoreServiceHelper.GetValueFromCmisExtension(ref extension, "AllowThrowException", "True");
			bool allowThrowException = bool.Parse(valueFromCmisExtension.ToString());
			UpdateListItemProperties(web, val2.Item, properties, allowThrowException, isCreatingObject: true);
			if (addACEs != null || removeACEs != null)
			{
				CoreACLService.ApplyACL(web, val2.Item, listItemSpecified: true, null, listSpecified: false, addACEs, removeACEs, null, extension);
			}
			if (versioningState.HasValue)
			{
				enumVersioningState value = versioningState.Value;
				switch ((int)value)
				{
				case 1:
					if (val2.CheckedOutByUser == null)
					{
						val2.CheckOut();
					}
					break;
				case 3:
					if (listById.EnableMinorVersions)
					{
						if (val2.CheckedOutByUser == null)
						{
							val2.CheckOut();
						}
						val2.CheckIn(string.Empty, (SPCheckinType)1);
					}
					break;
				}
			}
			bool flag2 = false;
			try
			{
				flag2 = val2.CheckedOutByUser != null;
			}
			catch (FileNotFoundException ex3)
			{
				ULS.SendTraceTag(373215u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateDocument - Caught exception:'{0}'.", ex3.ToString());
				flag2 = false;
			}
			if ((!versioningState.HasValue || (int)versioningState.Value == 0) && flag2)
			{
				val2.CheckIn(string.Empty);
			}
			flag = true;
		}
		finally
		{
			if (!flag)
			{
				ULS.SendTraceTag(373216u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CMISResourcesHelper.GetResourceString("CmisCreateDocumentFromSourceFailed"));
				val2.Delete();
			}
		}
		SPListItem sPListItemBySPID = CoreServiceBase.GetSPListItemBySPID(listById, ((SPItem)val2.Item).ID.ToString(CultureInfo.InvariantCulture));
		checked
		{
			if (sPListItemBySPID.File.CheckedOutByUser != null)
			{
				for (int num = ((SPBaseCollection)sPListItemBySPID.Versions).Count - 1; num > 1; num--)
				{
					sPListItemBySPID.Versions[num].Delete();
				}
			}
			else
			{
				for (int num2 = ((SPBaseCollection)sPListItemBySPID.Versions).Count - 1; num2 > 0; num2--)
				{
					sPListItemBySPID.Versions[num2].Delete();
				}
			}
			return CoreServiceBase.GetCMISObjectId(sPListItemBySPID);
		}
	}

	public static string CreateFolder(SPWeb web, string repositoryId, cmisPropertiesType properties, string folderId, string[] policies, cmisAccessControlListType addACEs, cmisAccessControlListType removeACEs, ref cmisExtensionType extension)
	{
		//IL_0172: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredParameter<cmisPropertiesType>("properties", properties);
		CoreServiceHelper.CheckRequiredStringParameter("folderId", folderId);
		CoreServiceHelper.CheckPolicies(policies);
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		CoreServiceHelper.CheckObjectIdNotExist(properties);
		SPFolder folderByID = CoreServiceBase.GetFolderByID(listById, folderId);
		CoreServiceHelper.EnsureLocalName(listById, properties.Items);
		if (properties == null || properties.Items == null)
		{
			ULS.SendTraceTag(373217u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateFolder - Properties re not specified.");
			throw new InvalidArgumentException("properties", (string)null);
		}
		SPListItem item = null;
		string localNameByQueryName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(item, enumPropertiesFolder.name.ToString());
		cmisProperty cmisPropertyItemByLocalName = CoreServiceHelper.GetCmisPropertyItemByLocalName(listById, properties.Items, localNameByQueryName);
		cmisPropertyString val = (cmisPropertyString)(object)((cmisPropertyItemByLocalName is cmisPropertyString) ? cmisPropertyItemByLocalName : null);
		if (val == null || val.value == null || val.value.Length != 1)
		{
			ULS.SendTraceTag(373218u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateFolder - Local name is not valid. PropertyName='{0}'. #Elements='{1}'", (val != null && val.value != null) ? string.Join(";", val.value) : "NULL", (val != null && val.value != null) ? val.value.Length.ToString(CultureInfo.InvariantCulture) : "NULL");
			throw new ConstraintException(CMISResourcesHelper.GetResourceString("CmisLocalNameMustBeSpecified"));
		}
		string text = val.value[0];
		CoreServiceHelper.EnsureFileExtensionIsSafe(web, text);
		SPFolder val2 = null;
		web.AllowUnsafeUpdates = true;
		try
		{
			val2 = folderByID.SubFolders.Add(text);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(373249u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::CreateFolder - caught exception '{0}'.", ((object)ex2).ToString());
			throw new InvalidArgumentException("properties", ((Exception)(object)ex2).Message, (Exception)(object)ex2);
		}
		val2.Update();
		bool flag = true;
		try
		{
			object valueFromCmisExtension = CoreServiceHelper.GetValueFromCmisExtension(ref extension, "AllowThrowException", "True");
			bool allowThrowException = bool.Parse(valueFromCmisExtension.ToString());
			CoreServiceHelper.RemoveCmisPropertyItem(ref properties, "Name");
			UpdateListItemProperties(web, val2.Item, properties, allowThrowException, isCreatingObject: true);
			if (addACEs != null || removeACEs != null)
			{
				CoreACLService.ApplyACL(web, val2.Item, listItemSpecified: true, null, listSpecified: false, addACEs, removeACEs, null, extension);
			}
			flag = false;
		}
		finally
		{
			if (flag)
			{
				val2.Delete();
			}
		}
		SPListItem sPListItemBySPID = CoreServiceBase.GetSPListItemBySPID(listById, ((SPItem)val2.Item).ID.ToString(CultureInfo.InvariantCulture));
		return CoreServiceBase.GetCMISObjectId(sPListItemBySPID);
	}

	public static cmisAllowableActionsType GetAllowableActions(SPWeb web, string repositoryId, string objectId, cmisExtensionType extension)
	{
		//IL_0047: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		cmisAllowableActionsType val = null;
		SPListItemVersion val2 = null;
		SPFolder val3 = null;
		if (CoreServiceBase.IsFileVersionObjectId(objectId))
		{
			val2 = CoreServiceBase.GetSPListItemVersion(listById, objectId, "objectId");
		}
		else
		{
			try
			{
				val3 = CoreServiceBase.GetSPFolderWithCheckConstraint(listById, objectId);
			}
			catch (ConstraintException ex)
			{
				ConstraintException ex2 = ex;
				ULS.SendTraceTag(373250u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectservice::GetAllowableActions - caught exception:'{0}'. ObjectId='{1}'.", ((object)ex2).ToString(), (objectId != null) ? objectId : "NULL");
				throw new InvalidArgumentException("objectId", ((Exception)(object)ex2).Message, (Exception)(object)ex2);
			}
		}
		return CoreServiceHelper.GetAllowableActions(web, val2, val2 != null, val3, val3 != null);
	}

	public static void UpdateProperties(SPWeb web, SPList list, ref string objectId, ref string changeToken, cmisPropertiesType properties, ref cmisExtensionType extension)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		CoreServiceHelper.CheckRequiredParameter<cmisPropertiesType>("properties", properties);
		if (string.Equals(objectId, "-1", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373251u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::UpdateProperties - Called on root folder. Throwing.");
			throw new InvalidArgumentException("objectId", CMISResourcesHelper.GetResourceString("CmisRootFolderIsNotAllowedToUpdate"));
		}
		SPListItem sPListItemByCmisObjectId = CoreServiceBase.GetSPListItemByCmisObjectId(list, objectId, mustLatestVersion: true);
		CoreServiceHelper.CheckChangeToken(sPListItemByCmisObjectId, changeToken);
		CoreServiceHelper.EnsureLocalName(list, properties.Items);
		cmisProperty cmisPropertyItemByLocalName = CoreServiceHelper.GetCmisPropertyItemByLocalName(list, properties.Items, "FileLeafRef");
		cmisPropertyString val = (cmisPropertyString)(object)((cmisPropertyItemByLocalName is cmisPropertyString) ? cmisPropertyItemByLocalName : null);
		if (val != null && val.value != null && val.value.Length == 1)
		{
			CoreServiceHelper.EnsureFileExtensionIsSafe(web, sPListItemByCmisObjectId);
			CoreServiceHelper.EnsureFileExtensionIsSafe(web, val.value[0]);
		}
		object valueFromCmisExtension = CoreServiceHelper.GetValueFromCmisExtension(ref extension, "AllowThrowException", "True");
		bool allowThrowException = bool.Parse(valueFromCmisExtension.ToString());
		UpdateListItemProperties(web, sPListItemByCmisObjectId, properties, allowThrowException);
		CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(sPListItemByCmisObjectId);
		ICmisProperty cmisPropertyByQueryName = cmisPropertyContainer.GetCmisPropertyByQueryName("Modified");
		cmisPropertyByQueryName.TargetListItem = sPListItemByCmisObjectId;
		string text = cmisPropertyByQueryName.GetValue()[0] as string;
		changeToken = text;
		string itemID = objectId.Split('-')[0];
		sPListItemByCmisObjectId = CoreServiceBase.GetSPListItemBySPID(list, itemID);
		objectId = CoreServiceBase.GetCMISObjectId(sPListItemByCmisObjectId);
	}

	public static void MoveObject(SPWeb web, string repositoryId, ref string objectId, string targetFolderId, string sourceFolderId, ref cmisExtensionType extension)
	{
		//IL_0126: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected O, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		CoreServiceHelper.CheckRequiredStringParameter("targetFolderId", targetFolderId);
		CoreServiceHelper.CheckRequiredStringParameter("sourceFolderId", sourceFolderId);
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		SPListItem sPListItemByCmisObjectId = CoreServiceBase.GetSPListItemByCmisObjectId(listById, objectId, mustLatestVersion: true);
		SPFolder sPFolderWithCheckConstraint = CoreServiceBase.GetSPFolderWithCheckConstraint(listById, sourceFolderId);
		SPFolder val = ((sPListItemByCmisObjectId.File != null) ? sPListItemByCmisObjectId.File.ParentFolder : sPListItemByCmisObjectId.Folder.ParentFolder);
		if (!string.Equals(sPFolderWithCheckConstraint.ServerRelativeUrl, val.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373252u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::MoveObject - Source Folder id is invalid. sourceFolderId='{0}',", (sourceFolderId != null) ? sourceFolderId : "NULL");
			throw new InvalidArgumentException("sourceFolderId", CMISResourcesHelper.GetResourceString("CmisSourceFolderIdIsInvalid"));
		}
		SPFolder folderByID = CoreServiceBase.GetFolderByID(listById, targetFolderId);
		web.AllowUnsafeUpdates = true;
		if (sPListItemByCmisObjectId.File != null)
		{
			string text = folderByID.Url.TrimEnd('/') + "/" + sPListItemByCmisObjectId.File.Name;
			try
			{
				sPListItemByCmisObjectId.File.MoveTo(text);
			}
			catch (SPFileCheckOutException ex)
			{
				SPFileCheckOutException ex2 = ex;
				ULS.SendTraceTag(373253u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::MoveObject - caught exception '{0}'.", ((object)ex2).ToString());
				throw new VersioningException();
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(373254u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::MoveObject - caught exception '{0}'.", ((object)ex4).ToString());
				throw new NameConstraintViolationException();
			}
		}
		else
		{
			if (sPListItemByCmisObjectId.Folder == null)
			{
				ULS.SendTraceTag(373256u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::MoveObject - don't know how to move the item item.File and item.Folder both null.");
				ULS.SendTraceTag(373257u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisSPListItemCannotBeMoved"));
				throw new NotSupportedException();
			}
			string text2 = folderByID.Url.TrimEnd('/') + "/" + sPListItemByCmisObjectId.Folder.Name;
			try
			{
				sPListItemByCmisObjectId.Folder.MoveTo(text2);
			}
			catch (SPException ex5)
			{
				SPException ex6 = ex5;
				ULS.SendTraceTag(373255u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::MoveObject - caught exception '{0}'.", ((object)ex6).ToString());
				throw new NameConstraintViolationException();
			}
		}
		objectId = CoreServiceBase.GetCMISObjectId(sPListItemByCmisObjectId);
	}

	public static void DeleteObject(SPWeb web, string repositoryId, string objectId, bool? allVersions, ref cmisExtensionType extension)
	{
		//IL_0121: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		if (string.Equals(objectId, "-1", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373258u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::DeleteObject - called for root folder. Throwing.");
			throw new ConstraintException(CMISResourcesHelper.GetResourceString("CmisCannotDeleteRootFolder"));
		}
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		SPListItem sPListItemByCmisObjectId = CoreServiceBase.GetSPListItemByCmisObjectId(listById, objectId, mustLatestVersion: false);
		if (sPListItemByCmisObjectId.Folder != null && sPListItemByCmisObjectId.Folder.ItemCount > 0)
		{
			ULS.SendTraceTag(373259u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::DeleteObject - Unable to delete the folder as it is non-empty. Folder='{0}', NumberItems='{1}'.", (objectId != null) ? objectId : "NULL", ((SPBaseCollection)sPListItemByCmisObjectId.Folder.Files).Count.ToString(CultureInfo.InvariantCulture));
			throw new ConstraintException(CoreServiceBase.GetResourceString("TheFolderCannotBeDeleted"));
		}
		bool flag = CoreServiceBase.GetBool(allVersions, CMISParameterBool.AllVersions);
		web.AllowUnsafeUpdates = true;
		try
		{
			if (flag || !listById.EnableVersioning || sPListItemByCmisObjectId.Folder != null || ((SPBaseCollection)sPListItemByCmisObjectId.Versions).Count <= 1)
			{
				((SPItem)sPListItemByCmisObjectId).Delete();
				return;
			}
			SPListItemVersion sPListItemVersion = CoreServiceBase.GetSPListItemVersion(listById, objectId, "objectId");
			try
			{
				sPListItemVersion.Delete();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(406737u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::DeleteObject - version.Delete() thrown exception='{0}'.", ((object)ex2).ToString());
				throw new ConstraintException(((Exception)(object)ex2).Message, (Exception)(object)ex2);
			}
		}
		catch (SPFileCheckOutException ex3)
		{
			SPFileCheckOutException ex4 = ex3;
			ULS.SendTraceTag(373260u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::DeleteObject - caught exception='{0}'.", ((object)ex4).ToString());
			throw new VersioningException();
		}
		catch (SPException ex5)
		{
			SPException ex6 = ex5;
			ULS.SendTraceTag(373261u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::DeleteObject - caught exception='{0}'.", ((object)ex6).ToString());
			throw new ConstraintException();
		}
	}

	public static deleteTreeResponseFailedToDelete DeleteTree(SPWeb web, SPList list, string folderId, bool? allVersions, enumUnfileObject? unfileObject, bool? continueOnFailure, cmisExtensionType extension)
	{
		//IL_0063: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("folderId", folderId);
		if (string.Equals(folderId, "-1", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373262u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::DeleteTree - called for root folder. Throwing.");
			throw new InvalidArgumentException("folderId", CMISResourcesHelper.GetResourceString("CmisCannotDeleteRootFolder"));
		}
		CoreServiceHelper.CheckUnfileObject(unfileObject);
		SPFolder val = null;
		try
		{
			val = CoreServiceBase.GetFolderByID(list, folderId);
		}
		catch (ConstraintException ex)
		{
			ConstraintException ex2 = ex;
			ULS.SendTraceTag(373263u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::DeleteTree - caught exception '{0}'.", ((object)ex2).ToString());
			throw new InvalidArgumentException("folderId", (string)null, (Exception)(object)ex2);
		}
		bool flag = CoreServiceBase.GetBool(continueOnFailure, CMISParameterBool.ContinueOnFailure);
		web.AllowUnsafeUpdates = true;
		if (flag)
		{
			DeleteFolderRecursively(val, flag);
		}
		else
		{
			try
			{
				DeleteFolderRecursively(val, flag);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(373264u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::DeleteTree - caught exception '{0}'.", ((object)ex4).ToString());
			}
		}
		string[] objectIds = new string[0];
		if (val.Exists)
		{
			objectIds = GetItemIdRecursively(val);
		}
		deleteTreeResponseFailedToDelete val2 = new deleteTreeResponseFailedToDelete();
		val2.objectIds = objectIds;
		return val2;
	}

	public static void SetContentStream(SPWeb web, SPList list, ref string documentId, bool? overwriteFlag, ref string changeToken, cmisContentStreamType contentStream, ref cmisExtensionType extension)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", documentId);
		CoreServiceHelper.CheckContentStream("contentStream", contentStream);
		bool flag = CoreServiceBase.GetBool(overwriteFlag, CMISParameterBool.OverwriteFlag);
		if (!flag)
		{
			ULS.SendTraceTag(373265u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::SetContentStream - Invalid Ovewrite flag='{0}'. Throwing.", flag.ToString());
			throw new InvalidArgumentException("overwriteFlag", CMISResourcesHelper.GetResourceString("CmisNotSupportOverwriteFlagToBeFalse"));
		}
		SPFile fileByID = CoreServiceBase.GetFileByID(list, documentId);
		CoreServiceHelper.CheckChangeToken(fileByID.Item, changeToken);
		CoreServiceHelper.EnsureFileExtensionIsSafe(web, fileByID.Name);
		web.AllowUnsafeUpdates = true;
		try
		{
			fileByID.SaveBinary(contentStream.RawStream);
		}
		catch (ArgumentOutOfRangeException ex)
		{
			ULS.SendTraceTag(373266u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::SetContentStream - caught exception '{0}'.", ex.ToString());
			throw new InvalidArgumentException("contentStream", ex.Message, (Exception)ex);
		}
		fileByID.Update();
		if (!string.IsNullOrEmpty(contentStream.filename))
		{
			SPListItem sPListItemBySPID = CoreServiceBase.GetSPListItemBySPID(list, ((SPItem)fileByID.Item).ID.ToString(CultureInfo.InvariantCulture));
			CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(sPListItemBySPID);
			ICmisProperty cmisPropertyByQueryName = cmisPropertyContainer.GetCmisPropertyByQueryName(enumPropertiesDocument.contentStreamFileName.ToString());
			cmisPropertyByQueryName.OriginalCmisObject = (cmisProperty)new cmisPropertyString();
			cmisPropertyByQueryName.OriginalCmisObject.queryName = enumPropertiesDocument.contentStreamFileName.ToString();
			((cmisPropertyString)cmisPropertyByQueryName.OriginalCmisObject).value = new string[1] { contentStream.filename };
			cmisPropertyByQueryName.Update();
			((SPItem)sPListItemBySPID).Update();
		}
		documentId = CoreServiceBase.GetCMISObjectId(fileByID.Item);
	}

	public static cmisPropertiesType GetProperties(SPWeb web, SPList list, string objectId, string filter, cmisExtensionType extension)
	{
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		cmisObjectType val = GetObject(web, list, objectId, filter, false, null, null, false, false, extension);
		return val.properties;
	}

	public static cmisContentStreamType GetContentStream(SPWeb web, string repositoryId, string objectId, string streamId, int? offset, int? length, cmisExtensionType extension)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		if (!string.IsNullOrEmpty(streamId))
		{
			ULS.SendTraceTag(373267u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetContentStream - StreamId='{0}' is invalid. Throwing.", (streamId != null) ? streamId : "NULL");
			throw new InvalidArgumentException("streamId", CMISResourcesHelper.GetResourceString("CmisStreamIdIsNotSupported"));
		}
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		cmisContentStreamType val = new cmisContentStreamType();
		try
		{
			SPListItemVersion sPListItemVersion = CoreServiceBase.GetSPListItemVersion(listById, objectId, "objectId");
			val.filename = sPListItemVersion["FileLeafRef"].ToString();
			val.mimeType = CoreServiceHelper.GetMimeTypeFromExtension(val.filename);
			SPFileVersion sPFileVersion = GetSPFileVersion(listById, objectId);
			if (sPFileVersion != null)
			{
				val.SetRawStream(sPFileVersion.OpenBinaryStream(), true);
			}
			else
			{
				val.SetRawStream(sPListItemVersion.ListItem.File.OpenBinaryStream(), true);
			}
		}
		catch
		{
			val.Dispose();
			throw;
		}
		return val;
	}

	internal static SPFileVersion GetSPFileVersion(SPList list, string documentId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		KeyValuePair<string, string> keyValuePair = CoreServiceBase.SplitCmisObjectId(documentId);
		SPListItem sPListItemBySPID = CoreServiceBase.GetSPListItemBySPID(list, keyValuePair.Key);
		if (sPListItemBySPID.File == null)
		{
			ULS.SendTraceTag(373268u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetSPFileVersion - Item's file is null. DocumentId='{0}'. Throwing.", (documentId != null) ? documentId : "NULL");
			throw new ConstraintException();
		}
		if (!int.TryParse(keyValuePair.Value, out var result))
		{
			ULS.SendTraceTag(373269u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::GetSPFileVersion - Unable to parse versionId='{0}'. Throwing.", (keyValuePair.Value != null) ? keyValuePair.Value : "NULL");
			throw new InvalidArgumentException("objectId", CMISResourcesHelper.GetResourceString("CmisDocumentIdFormatIsWrong"));
		}
		return sPListItemBySPID.File.Versions.GetVersionFromID(result);
	}

	private static void UpdateListItemProperties(SPWeb web, SPListItem item, cmisPropertiesType cmisProperty, bool allowThrowException)
	{
		UpdateListItemProperties(web, item, cmisProperty, allowThrowException, isCreatingObject: false);
	}

	private static void UpdateListItemProperties(SPWeb web, SPListItem item, cmisPropertiesType cmisProperty, bool allowThrowException, bool isCreatingObject)
	{
		//IL_0060: Expected O, but got Unknown
		//IL_0150: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		web.AllowUnsafeUpdates = true;
		CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(item);
		CoreServiceHelper.MergeNameAndContentStreamFileName(item.ParentList, cmisProperty, null);
		bool flag = false;
		cmisProperty[] items = cmisProperty.Items;
		foreach (cmisProperty val in items)
		{
			try
			{
				ICmisProperty cmisPropertyByLocalName = cmisPropertyContainer.GetCmisPropertyByLocalName(val.localName, val);
				cmisPropertyByLocalName.OriginalCmisObject = val;
				cmisPropertyByLocalName.TargetListItem = item;
				cmisPropertyByLocalName.Update(isCreatingObject);
				flag = true;
			}
			catch (InvalidArgumentException ex)
			{
				InvalidArgumentException ex2 = ex;
				ULS.SendTraceTag(373270u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::UpdateListItemProperties - Failed to update property:'{0}'. Re-throw='{1}'. Caught exception:'{2}'.", (val != null && val.localName != null) ? val.localName : "NULL", allowThrowException.ToString(), ((object)ex2).ToString());
				if (allowThrowException)
				{
					throw;
				}
			}
			catch (ArgumentException ex3)
			{
				ULS.SendTraceTag(373271u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::UpdateListItemProperties - Failed to update property:'{0}'. Re-throw='{1}'. Caught exception:'{2}'.", (val != null && val.localName != null) ? val.localName : "NULL", allowThrowException.ToString(), ex3.ToString());
				if (allowThrowException)
				{
					throw new InvalidArgumentException("properties", ex3.Message, (Exception)ex3);
				}
			}
		}
		if (!flag)
		{
			return;
		}
		try
		{
			if (isCreatingObject)
			{
				item.UpdateOverwriteVersion();
			}
			else
			{
				((SPItem)item).Update();
			}
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			ULS.SendTraceTag(373272u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreObjectService::UpdateListItemProperties - item.Update() failed. Caught exception:'{0}'.", ((object)ex5).ToString());
			throw new InvalidArgumentException("properties", ((Exception)(object)ex5).Message, (Exception)(object)ex5);
		}
	}

	private static string[] GetItemIdRecursively(SPFolder folder)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		List<string> list = new List<string>();
		if (folder.Item == null)
		{
			list.Add("-1");
		}
		else
		{
			list.Add(((SPItem)folder.Item).ID.ToString(CultureInfo.InvariantCulture));
		}
		foreach (SPFile item in (SPBaseCollection)folder.Files)
		{
			SPFile val = item;
			list.Add(((SPItem)val.Item).ID.ToString(CultureInfo.InvariantCulture));
		}
		foreach (SPFolder item2 in (SPBaseCollection)folder.SubFolders)
		{
			SPFolder folder2 = item2;
			list.AddRange(GetItemIdRecursively(folder2));
		}
		return list.ToArray();
	}

	private static void DeleteFolderRecursively(SPFolder folder, bool continueOnFailure)
	{
		//IL_004c: Expected O, but got Unknown
		//IL_00ec: Expected O, but got Unknown
		SPFolder[] array = ((IEnumerable)folder.SubFolders).Cast<SPFolder>().ToArray();
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				DeleteFolderRecursively(array[i], continueOnFailure);
			}
			SPFile[] array2 = ((IEnumerable)folder.Files).Cast<SPFile>().ToArray();
			if (continueOnFailure)
			{
				for (int j = 0; j < array2.Length; j++)
				{
					try
					{
						array2[j].Delete();
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(373273u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex2).ToString());
					}
				}
			}
			else
			{
				for (int k = 0; k < array2.Length; k++)
				{
					array2[k].Delete();
				}
			}
			bool flag = false;
			folder.Update();
			if (folder.Item == null)
			{
				flag = false;
			}
			else if (continueOnFailure)
			{
				if (((SPBaseCollection)folder.Files).Count == 0 && ((SPBaseCollection)folder.SubFolders).Count == 0)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			if (continueOnFailure)
			{
				try
				{
					folder.Delete();
					return;
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					ULS.SendTraceTag(373274u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex4).ToString());
					return;
				}
			}
			folder.Delete();
		}
	}
}

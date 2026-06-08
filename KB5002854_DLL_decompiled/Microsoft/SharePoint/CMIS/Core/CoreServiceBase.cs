using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CoreServiceBase
{
	protected CoreServiceBase()
	{
	}

	internal static void CheckFeature(SPWeb web)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			ULS.SendTraceTag(373465u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::CheckFeature() - web is null. Throwing.");
			throw new NotSupportedException(GetResourceString("FeatureNotActivated"));
		}
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (web.Features[new Guid("1FCE0577-1F58-4fc2-A996-6C4BCF59EEED")] == null)
			{
				ULS.SendTraceTag(373466u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::CheckFeature() - feature not activated. Throwing.");
				throw new NotSupportedException(GetResourceString("FeatureNotActivated"));
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(373467u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			throw new PermissionDeniedException(ex.Message, (Exception)ex);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static int GetInteger(int? value, CMISParameterInteger parameterType)
	{
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		switch (parameterType)
		{
		case CMISParameterInteger.Offset:
			num = ((value.HasValue && value.Value != -1) ? value.Value : 0);
			if (num < 0)
			{
				string text = CMISResourcesHelper.GetResourceString("CmisOffsetValueIs") + value;
				ULS.SendTraceTag(373468u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OffsetValue='{0}'. Throwing.", value.HasValue ? value.ToString() : "NULL");
				throw new InvalidArgumentException(parameterType.ToString(), text);
			}
			break;
		case CMISParameterInteger.Length:
			num = ((value.HasValue && value.Value != -1 && value.Value != 0) ? value.Value : int.MaxValue);
			if (num < 0)
			{
				string text = CMISResourcesHelper.GetResourceString("CmisLengthValueIs") + value;
				ULS.SendTraceTag(373469u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "LengthValue='{0}'. Throwing.", value.HasValue ? value.ToString() : "NULL");
				throw new InvalidArgumentException(parameterType.ToString(), text);
			}
			break;
		case CMISParameterInteger.SkipCount:
			num = (value.HasValue ? value.Value : 0);
			if (num < 0)
			{
				string text = GetResourceString("SkipCountValueIs") + value;
				ULS.SendTraceTag(373470u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SkipCount='{0}'. Throwing.", value.HasValue ? value.ToString() : "NULL");
				throw new InvalidArgumentException(parameterType.ToString(), text);
			}
			break;
		case CMISParameterInteger.MaxItems:
			num = ((!value.HasValue) ? (-1) : value.Value);
			if (num == 0 || num < -1)
			{
				string text = GetResourceString("MaxItemsValueIs") + value;
				ULS.SendTraceTag(373471u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "MaxItemsValue='{0}'. Throwing.", value.HasValue ? value.ToString() : "NULL");
				throw new InvalidArgumentException(parameterType.ToString(), text);
			}
			if (num == -1)
			{
				num = 1000;
			}
			if (num > 2000)
			{
				num = 2000;
			}
			break;
		case CMISParameterInteger.FolderDepth:
			if (value.HasValue)
			{
				if (value == -1)
				{
					num = int.MaxValue;
					break;
				}
				if (value <= 0)
				{
					string text = GetResourceString("DepthValueIs") + value;
					ULS.SendTraceTag(373472u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FolderDepthValue='{0}'. Throwing.", value.HasValue ? value.ToString() : "NULL");
					throw new InvalidArgumentException(parameterType.ToString(), text);
				}
				num = value.Value;
			}
			else
			{
				num = 2;
			}
			break;
		case CMISParameterInteger.TypeDepth:
			if (value.HasValue)
			{
				if (value == -1)
				{
					num = int.MaxValue;
					break;
				}
				if (value <= 0)
				{
					string text = GetResourceString("DepthValueIs") + value;
					ULS.SendTraceTag(373473u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "DepthValue='{0}'. Throwing.", value.HasValue ? value.ToString() : "NULL");
					throw new InvalidArgumentException(parameterType.ToString(), text);
				}
				num = value.Value;
			}
			else
			{
				num = int.MaxValue;
			}
			break;
		default:
			ULS.SendTraceTag(373474u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Unexpected parameter type='{0}'. Throwing.", parameterType.ToString());
			InnerLogicErrorException.Assert(false);
			break;
		}
		return num;
	}

	internal static int GetInteger(string value, CMISParameterInteger parameterType)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int? value2;
		if (string.IsNullOrEmpty(value))
		{
			value2 = null;
		}
		else
		{
			if (!int.TryParse(value, out var result))
			{
				string text = "Cannot parse integer value from " + value;
				ULS.SendTraceTag(373475u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Cannot parse integer value from='{0}'. Throwing.", (value != null) ? value : "NULL");
				throw new InvalidArgumentException(parameterType.ToString(), text);
			}
			value2 = result;
		}
		return GetInteger(value2, parameterType);
	}

	public static string GetCMISObjectId(SPListItemVersion itemVersion)
	{
		if (itemVersion == null)
		{
			ULS.SendTraceTag(373504u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetCMISObjectID() - itemVersion is null. Throwing.");
			throw new ArgumentNullException("itemVersion");
		}
		SPListItem listItem = itemVersion.ListItem;
		if (listItem.File != null)
		{
			return ((SPItem)listItem).ID.ToString(CultureInfo.InvariantCulture) + '-' + itemVersion.VersionId.ToString(CultureInfo.InvariantCulture);
		}
		return GetCMISObjectId(listItem);
	}

	public static string GetCMISObjectId(SPListItem item)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			ULS.SendTraceTag(373505u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetCMISObjectId() - item is null. Throwing.");
			throw new ArgumentNullException("item");
		}
		string text = null;
		if ((int)item.FileSystemObjectType == 0)
		{
			SPListItemVersion val = item.Versions[0];
			InnerLogicErrorException.Assert(val != null);
			return ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture) + '-' + val.VersionId.ToString(CultureInfo.InvariantCulture);
		}
		if ((int)item.FileSystemObjectType == 1)
		{
			return ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture);
		}
		ULS.SendTraceTag(373506u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetCMISObjectId() - item is neither document nor folder. Throwing.");
		throw new InvalidArgumentException(string.Empty, CMISResourcesHelper.GetResourceString("CmisItemIsNeitherDocumentNorFolder"));
	}

	internal static SPFile GetLatestFileVersion(SPList list, string documentId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		SPListItem sPListItemBySPID = GetSPListItemBySPID(list, SplitCmisObjectId(documentId).Key);
		if (sPListItemBySPID.File == null)
		{
			ULS.SendTraceTag(373507u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetLatestFileVersion() - ite.File is null. Throwing.");
			throw new ConstraintException();
		}
		return sPListItemBySPID.File;
	}

	internal static void EnsureLatestFileVersion(SPList list, string documentId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (!list.EnableVersioning)
		{
			return;
		}
		KeyValuePair<string, string> keyValuePair = SplitCmisObjectId(documentId);
		SPListItem sPListItemBySPID = GetSPListItemBySPID(list, keyValuePair.Key);
		if (sPListItemBySPID.File == null)
		{
			ULS.SendTraceTag(1667210u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::EnsureLatestFileVersion() - item.File is null. Throwing.");
			throw new ConstraintException();
		}
		string text = sPListItemBySPID.Versions[0].VersionId.ToString(CultureInfo.InvariantCulture);
		if (string.IsNullOrEmpty(text) || string.Equals(text, keyValuePair.Value, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		int result = 0;
		if (!int.TryParse(keyValuePair.Value, out result))
		{
			ULS.SendTraceTag(373508u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetLatestFileVersion() - cannot parse version '{0}'. Throwing.", (keyValuePair.Value != null) ? keyValuePair.Value : "NULL");
			throw new InvalidArgumentException("objectId", (string)null);
		}
		SPListItemVersion versionFromID = sPListItemBySPID.Versions.GetVersionFromID(result);
		if (versionFromID == null)
		{
			ULS.SendTraceTag(1667211u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::EnsureLatestFileVersion() - version is null. Throwing.");
			throw new ObjectNotFoundException();
		}
		ULS.SendTraceTag(1667212u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::EnsureLatestFileVersion() - Operation not allowed. Throwing.");
		throw new ConstraintException(CMISResourcesHelper.GetResourceString("CmisOperationNotAllowedOnThisVersionObject"));
	}

	internal static KeyValuePair<string, string> SplitCmisObjectId(string documentId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(documentId))
		{
			ULS.SendTraceTag(373511u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "DocumentId is null or empty. Throwing.");
			throw new InvalidArgumentException("documentId", (string)null);
		}
		if (!documentId.Contains('-'))
		{
			ULS.SendTraceTag(373512u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::SplitCmisObjectId() - Id '{0}' does not contain CmisDocumentIdSplitter. Throwing.", (documentId != null) ? documentId : "NULL");
			throw new InvalidArgumentException("documentId", CMISResourcesHelper.GetResourceString("CmisDocumentIdFormatIsWrong"));
		}
		string[] array = documentId.Split(new char[1] { '-' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			ULS.SendTraceTag(373513u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisDocumentIdSplitterSplitCmisObjectd() - Id '{0}' does not contain 2 parts. Throwing.", (documentId != null) ? documentId : "NULL");
			throw new InvalidArgumentException("documentId", CMISResourcesHelper.GetResourceString("CmisDocumentIdFormatIsWrong"));
		}
		return new KeyValuePair<string, string>(array[0], array[1]);
	}

	public static SPListItemVersion GetSPListItemVersion(SPList list, string cmisObjectId, string parameterName)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		KeyValuePair<string, string> keyValuePair = SplitCmisObjectId(cmisObjectId);
		SPListItem sPListItemBySPID = GetSPListItemBySPID(list, keyValuePair.Key);
		if (sPListItemBySPID.File == null)
		{
			ULS.SendTraceTag(373514u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSpListItemVersion() - item.File is null. Throwing.");
			throw new ConstraintException();
		}
		if (!int.TryParse(keyValuePair.Value, out var result))
		{
			ULS.SendTraceTag(373515u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSPListItemVersion() - cannot parse version '{0}'. Throwing.", (keyValuePair.Value != null) ? keyValuePair.Value : "NULL");
			throw new InvalidArgumentException(parameterName, CMISResourcesHelper.GetResourceString("CmisDocumentIdFormatIsWrong"));
		}
		SPListItemVersion versionFromID = sPListItemBySPID.Versions.GetVersionFromID(result);
		if (versionFromID == null)
		{
			ULS.SendTraceTag(373516u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSPListItemVersion() - version is null. Throwing.");
			throw new ObjectNotFoundException();
		}
		return versionFromID;
	}

	internal static SPFolder GetSPFolderWithCheckConstraint(SPList list, string folderId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (string.Equals("-1", folderId, StringComparison.OrdinalIgnoreCase))
		{
			return list.RootFolder;
		}
		SPListItem sPListItemBySPID = GetSPListItemBySPID(list, folderId);
		if (sPListItemBySPID.Folder == null)
		{
			ULS.SendTraceTag(373517u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSpFolderWithCheckConstraint() - item.Folder is null. Throwing.");
			throw new ConstraintException();
		}
		return sPListItemBySPID.Folder;
	}

	internal static SPListItem GetSPListItemByCmisObjectId(SPList list, string objectId, bool mustLatestVersion)
	{
		SPListItemVersion itemVersion;
		return GetSPListItemByCmisObjectId(list, objectId, mustLatestVersion, out itemVersion);
	}

	internal static SPListItem GetSPListItemByCmisObjectId(SPList list, string objectId, bool mustLatestVersion, out SPListItemVersion itemVersion)
	{
		//IL_0093: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		itemVersion = null;
		if (string.IsNullOrEmpty(objectId))
		{
			ULS.SendTraceTag(373518u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSpListItemByCmisObjectId() - objectId is null or empty. Throwing.");
			throw new InvalidArgumentException("objectId", (string)null);
		}
		SPListItem val = null;
		if (objectId.Contains('-'))
		{
			itemVersion = GetSPListItemVersion(list, objectId, "objectId");
			if (mustLatestVersion && !itemVersion.IsCurrentVersion)
			{
				ULS.SendTraceTag(373519u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSpListItemByCmisObjectId() - objec is not current version. Throwing.");
				throw new VersioningException(CMISResourcesHelper.GetResourceString("CmisTheObjectIsNotCurrentVersion"));
			}
			return itemVersion.ListItem;
		}
		try
		{
			return GetSPFolderWithCheckConstraint(list, objectId).Item;
		}
		catch (ConstraintException ex)
		{
			ConstraintException ex2 = ex;
			ULS.SendTraceTag(373520u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex2).ToString());
			throw new InvalidArgumentException("objectId", ((Exception)(object)ex2).Message, (Exception)(object)ex2);
		}
	}

	internal static SPListItem GetSPListItemBySPID(SPList list, string itemID)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			ULS.SendTraceTag(373521u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSPListItemBySPID() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		if (itemID == null)
		{
			ULS.SendTraceTag(373522u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSPListItemBySPID() - itemID is null. Throwing.");
			throw new InvalidArgumentException("itemID", (string)null);
		}
		itemID = StringHelper.TrimString(itemID);
		if (!int.TryParse(itemID, out var result))
		{
			ULS.SendTraceTag(373523u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSPListItemBySPID() - cannot parse itemId '{0}'. Throwing.", (itemID != null) ? itemID : "NULL");
			throw new InvalidArgumentException("itemID", GetResourceString("ItemIdIsInvalid") + itemID);
		}
		SPListItem val = null;
		try
		{
			val = list.GetItemById(result);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(373524u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			throw new ObjectNotFoundException(ex.Message);
		}
		if (val.File == null && val.Folder == null)
		{
			ULS.SendTraceTag(373525u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetSpListItemBySPID() - item.File and item.Folder are nul. Throwing.");
			throw new InvalidArgumentException("itemID", GetResourceString("SPListItemIsNeitherSPFileNorSPFolder") + itemID);
		}
		return val;
	}

	public static SPFolder GetFolderByID(SPList list, string folderID)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			ULS.SendTraceTag(373526u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetFolderByID - list is null. Throwing exception.");
			throw new ArgumentNullException("list");
		}
		if (folderID == null)
		{
			ULS.SendTraceTag(373527u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetFolderByID - folderID is null. Throwing exception.");
			throw new InvalidArgumentException("folderId", (string)null);
		}
		SPFolder val = null;
		if (CoreServiceHelper.IsRootFolderId(folderID))
		{
			return list.RootFolder;
		}
		SPListItem sPListItemBySPID = GetSPListItemBySPID(list, folderID);
		if (sPListItemBySPID == null)
		{
			throw new ObjectNotFoundException();
		}
		if (sPListItemBySPID.Folder == null)
		{
			ULS.SendTraceTag(373528u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetFolderByID - The list item with this id is not of type folder. FolderId='{0}'; ListID='{1}'. Throwing exception.", folderID, list.ID);
			throw new InvalidArgumentException("folderId", (string)null);
		}
		return sPListItemBySPID.Folder;
	}

	internal static SPWeb GetCurrentWeb(out bool fromContext)
	{
		fromContext = true;
		SPWeb web = SPContext.Current.Web;
		CheckFeature(web);
		return web;
	}

	internal static string GetCurrentWebUrl(SPWeb web)
	{
		if (web == null)
		{
			ULS.SendTraceTag(373529u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceBase::GetCurrentWebUrl() - Web is null. Throwing.");
			throw new ArgumentNullException("web");
		}
		return Uri.EscapeUriString(web.Url.Trim('/'));
	}

	internal static bool IsValidRepository(SPList lst)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Invalid comparison between Unknown and I4
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Invalid comparison between Unknown and I4
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected I4, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Invalid comparison between Unknown and I4
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Invalid comparison between Unknown and I4
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Invalid comparison between Unknown and I4
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected I4, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected I4, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected I4, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected I4, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Invalid comparison between Unknown and I4
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Invalid comparison between Unknown and I4
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected I4, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected I4, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Invalid comparison between Unknown and I4
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Invalid comparison between Unknown and I4
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected O, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		if (lst.IsPrivate || lst.Hidden || (int)lst.BaseType != 1 || (lst is SPDocumentLibrary && ((SPDocumentLibrary)lst).IsCatalog))
		{
			return false;
		}
		SPListTemplateType baseTemplate = lst.BaseTemplate;
		if ((int)baseTemplate <= 303)
		{
			if ((int)baseTemplate <= 160)
			{
				switch (baseTemplate - -1)
				{
				case 0:
				case 1:
					goto IL_024e;
				}
				switch (baseTemplate - 100)
				{
				default:
					if ((int)baseTemplate == 160)
					{
						break;
					}
					goto IL_0250;
				case 0:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 10:
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 16:
				case 17:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 23:
				case 24:
				case 30:
				case 40:
				case 50:
					break;
				case 1:
				case 9:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 31:
				case 32:
				case 33:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 41:
				case 42:
				case 43:
				case 44:
				case 45:
				case 46:
				case 47:
				case 48:
				case 49:
					goto IL_0250;
				}
			}
			else if ((int)baseTemplate <= 175)
			{
				if ((int)baseTemplate != 171 && (int)baseTemplate != 175)
				{
					goto IL_0250;
				}
			}
			else
			{
				switch (baseTemplate - 200)
				{
				default:
					switch (baseTemplate - 301)
					{
					case 0:
					case 1:
					case 2:
						break;
					default:
						goto IL_0250;
					}
					break;
				case 0:
				case 1:
				case 2:
				case 4:
				case 7:
				case 10:
				case 11:
				case 12:
					break;
				case 3:
				case 5:
				case 6:
				case 8:
				case 9:
					goto IL_0250;
				}
			}
		}
		else if ((int)baseTemplate <= 600)
		{
			if ((int)baseTemplate <= 421)
			{
				switch (baseTemplate - 402)
				{
				case 0:
				case 1:
				case 2:
				case 3:
					goto IL_024e;
				}
				switch (baseTemplate - 420)
				{
				case 0:
				case 1:
					break;
				default:
					goto IL_0250;
				}
			}
			else if ((int)baseTemplate != 499 && (int)baseTemplate != 600)
			{
				goto IL_0250;
			}
		}
		else if ((int)baseTemplate <= 1100)
		{
			if ((int)baseTemplate != 850 && (int)baseTemplate != 1100)
			{
				goto IL_0250;
			}
		}
		else if ((int)baseTemplate != 1200)
		{
			switch (baseTemplate - 1220)
			{
			case 0:
			case 1:
				break;
			default:
				goto IL_0250;
			}
		}
		goto IL_024e;
		IL_0250:
		bool flag = false;
		foreach (SPContentType item in (SPBaseCollection)lst.ContentTypes)
		{
			SPContentType val = item;
			SPContentTypeId id = val.Id;
			if (!((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.Folder))
			{
				SPContentTypeId id2 = val.Id;
				if (!((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.Document))
				{
					flag = true;
					break;
				}
			}
		}
		return !flag;
		IL_024e:
		return false;
	}

	internal static SPList GetListById(SPWeb web, string listId)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		InnerLogicErrorException.Assert(web != null);
		if (string.IsNullOrEmpty(listId))
		{
			ULS.SendTraceTag(373530u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "List id is empty. Throwing.");
			throw new InvalidArgumentException("repositoryId", GetResourceString("ListIDIsEmpty"));
		}
		Guid empty = Guid.Empty;
		try
		{
			empty = new Guid(listId);
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(373531u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			throw new InvalidArgumentException("repositoryId", ex.Message, (Exception)ex);
		}
		SPList val = null;
		try
		{
			val = web.Lists[empty];
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(373532u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex3).ToString());
			string resourceString = GetResourceString("ListNotFound");
			throw new ObjectNotFoundException(resourceString);
		}
		if (!IsValidRepository(val))
		{
			string resourceString2 = GetResourceString("ListNotFound");
			throw new ObjectNotFoundException(resourceString2);
		}
		return val;
	}

	internal static bool GetDefaultBool(CMISParameterBool parameterType)
	{
		return parameterType switch
		{
			CMISParameterBool.OverwriteFlag => true, 
			CMISParameterBool.Major => false, 
			CMISParameterBool.IncludePathSegment => true, 
			CMISParameterBool.OnlyBasicPermissions => true, 
			_ => false, 
		};
	}

	internal static bool GetBool(bool? value, CMISParameterBool parameterType)
	{
		if (!value.HasValue)
		{
			return GetDefaultBool(parameterType);
		}
		return value.Value;
	}

	internal static string GetResourceString(string key)
	{
		return CMISResourcesHelper.GetResourceString(key);
	}

	public static bool IsFileVersionObjectId(string objectId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(objectId))
		{
			ULS.SendTraceTag(373533u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Objectd is null or empty. Throwing.");
			throw new InvalidArgumentException("objectId", (string)null);
		}
		if (string.Equals(objectId, "-1", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (objectId.Contains('-'))
		{
			return true;
		}
		return false;
	}

	public static SPFile GetFileByID(SPList list, string cmisObjectID)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SPFile val = null;
		SPListItem sPListItemByCmisObjectId = GetSPListItemByCmisObjectId(list, cmisObjectID, mustLatestVersion: true);
		if (sPListItemByCmisObjectId == null || sPListItemByCmisObjectId.File == null)
		{
			ULS.SendTraceTag(373534u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Item is nt of type file. Throwing.");
			throw new InvalidArgumentException("documentId", CMISResourcesHelper.GetResourceString("CmisItemIsNotOfTypeFile"));
		}
		return sPListItemByCmisObjectId.File;
	}
}

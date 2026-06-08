using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public sealed class CoreVersioningService : CoreServiceBase
{
	public static bool CheckOut(SPWeb web, SPList list, ref string documentId, ref cmisExtensionType extension)
	{
		//IL_005c: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", documentId);
		if (web == null)
		{
			ULS.SendTraceTag(373717u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::CheckOut() - web is null. Throwing.");
			throw new ArgumentNullException("web");
		}
		CoreServiceBase.EnsureLatestFileVersion(list, documentId);
		SPFile latestFileVersion = CoreServiceBase.GetLatestFileVersion(list, documentId);
		web.AllowUnsafeUpdates = true;
		try
		{
			latestFileVersion.CheckOut();
		}
		catch (SPFileCheckOutException ex)
		{
			SPFileCheckOutException ex2 = ex;
			ULS.SendTraceTag(373719u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex2).ToString());
			throw new VersioningException(((Exception)(object)ex2).Message);
		}
		documentId = CoreServiceBase.GetCMISObjectId(latestFileVersion.Item);
		return true;
	}

	public static void CancelCheckOut(SPWeb web, string repositoryId, string documentId, ref cmisExtensionType extension)
	{
		//IL_00e9: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", documentId);
		if (web == null)
		{
			ULS.SendTraceTag(373720u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::CancelCheckout() - web is null. Throwing.");
			throw new ArgumentNullException("web");
		}
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		CoreServiceBase.EnsureLatestFileVersion(listById, documentId);
		SPFile latestFileVersion = CoreServiceBase.GetLatestFileVersion(listById, documentId);
		if (latestFileVersion == null)
		{
			ULS.SendTraceTag(373722u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisItemIsNotOfTypeFile"));
			ULS.SendTraceTag(373723u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::CancelCheckout() - file is null. Throwing.");
			throw new InvalidArgumentException("objectId", CMISResourcesHelper.GetResourceString("CmisItemIsNotOfTypeFile"));
		}
		if (latestFileVersion.CheckedOutByUser == null)
		{
			ULS.SendTraceTag(373724u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisFileCannotCancelCheckout"));
			ULS.SendTraceTag(373725u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::CancelCheckout() - file.ChecedoutByUser is null. Throwing.");
			throw new VersioningException();
		}
		web.AllowUnsafeUpdates = true;
		try
		{
			latestFileVersion.UndoCheckOut();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(373726u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex2).ToString());
			throw new VersioningException(((Exception)(object)ex2).Message);
		}
	}

	public static void CheckIn(SPWeb web, SPList list, ref string documentId, bool? major, cmisPropertiesType properties, cmisContentStreamType contentStream, string checkinComment, string[] policies, cmisAccessControlListType addACEs, cmisAccessControlListType removeACEs, ref cmisExtensionType extension)
	{
		//IL_0164: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", documentId);
		if (web == null)
		{
			ULS.SendTraceTag(373727u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::CheckIn() - web is null. Throwing.");
			throw new ArgumentNullException("web");
		}
		CoreServiceHelper.CheckPolicies(policies);
		CoreServiceBase.EnsureLatestFileVersion(list, documentId);
		SPFile latestFileVersion = CoreServiceBase.GetLatestFileVersion(list, documentId);
		if (latestFileVersion == null)
		{
			ULS.SendTraceTag(373729u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisItemIsNotOfTypeFile"));
			ULS.SendTraceTag(373730u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::CheckIn() - file is null. Throwing.");
			throw new InvalidArgumentException("objectId", CMISResourcesHelper.GetResourceString("CmisItemIsNotOfTypeFile"));
		}
		if (latestFileVersion.CheckedOutByUser == null)
		{
			ULS.SendTraceTag(373731u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisFileCannotCheckIn"));
			ULS.SendTraceTag(373760u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::CheckIn() - file.CheckedOutByUser is null. Throwing.");
			throw new VersioningException();
		}
		CoreServiceHelper.MergeNameAndContentStreamFileName(list, properties, contentStream);
		if (properties != null && properties.Items != null)
		{
			string changeToken = null;
			CoreObjectService.UpdateProperties(web, list, ref documentId, ref changeToken, properties, ref extension);
		}
		SPListItem item;
		if (contentStream != null)
		{
			bool? overwriteFlag = null;
			string changeToken2 = null;
			CoreObjectService.SetContentStream(web, list, ref documentId, overwriteFlag, ref changeToken2, contentStream, ref extension);
			latestFileVersion = CoreServiceBase.GetLatestFileVersion(list, documentId);
			item = latestFileVersion.Item;
		}
		web.AllowUnsafeUpdates = true;
		bool flag = CoreServiceBase.GetBool(major, CMISParameterBool.Major);
		try
		{
			latestFileVersion.CheckIn(checkinComment, (SPCheckinType)(flag ? 1 : 0));
			latestFileVersion = CoreServiceBase.GetLatestFileVersion(list, documentId);
			item = latestFileVersion.Item;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(373761u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex2).ToString());
			throw new VersioningException(((Exception)(object)ex2).Message);
		}
		if (addACEs != null || removeACEs != null)
		{
			CoreACLService.ApplyACL(web, item, listItemSpecified: true, null, listSpecified: false, addACEs, removeACEs, null, extension);
		}
		documentId = CoreServiceBase.GetCMISObjectId(item);
	}

	public static cmisPropertiesType GetPropertiesOfLatestVersion(SPWeb web, SPList list, string objectId, bool major, string filter, cmisExtensionType extension, out SPListItemVersion sharepointItemVersion)
	{
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		sharepointItemVersion = null;
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		SPListItem sPListItemBySPID = CoreServiceBase.GetSPListItemBySPID(list, objectId);
		CoreServiceHelper.CheckFilter(filter, null, sPListItemBySPID);
		sharepointItemVersion = sPListItemBySPID.Versions[0];
		if (major)
		{
			sharepointItemVersion = CoreServiceHelper.GetLatestMajorVersion(sPListItemBySPID);
		}
		bool includeACL = false;
		bool includeAllowableAction = CoreServiceBase.GetBool(null, CMISParameterBool.IncludeAllowableActions);
		cmisObjectType val = CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, sharepointItemVersion, itemVersionSpecified: true, null, folderSpecified: false, filter, includeAllowableAction, includeACL);
		return val.properties;
	}

	public static cmisObjectType[] GetAllVersions(SPWeb web, SPList list, string objectId, string filter, bool? includeAllowableActions, cmisExtensionType extension, out Dictionary<cmisObjectType, SPListItemVersion> helperDict)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		helperDict = new Dictionary<cmisObjectType, SPListItemVersion>();
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		SPListItem sPListItemBySPID = CoreServiceBase.GetSPListItemBySPID(list, objectId);
		if (sPListItemBySPID.File == null)
		{
			ULS.SendTraceTag(373762u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::GetAllVersions() - item.File is null. Throwing.");
			throw new InvalidArgumentException("objectId", (string)null);
		}
		CoreServiceHelper.CheckFilter(filter, null, sPListItemBySPID);
		bool includeAllowableAction = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
		List<cmisObjectType> list2 = new List<cmisObjectType>();
		foreach (SPListItemVersion item in (SPBaseCollection)sPListItemBySPID.Versions)
		{
			SPListItemVersion val = item;
			cmisObjectType val2 = CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, val, itemVersionSpecified: true, null, folderSpecified: false, filter, includeAllowableAction, includeACL: false);
			helperDict.Add(val2, val);
			list2.Add(val2);
		}
		return list2.ToArray();
	}

	public static cmisObjectType GetObjectOfLatestVersion(SPWeb web, SPList list, string objectId, string filter, bool? major, bool? includeAllowableActions, enumIncludeRelationships? includeRelationships, string renditionFilter, bool? includePolicyIds, bool? includeACL, cmisExtensionType extension, out SPListItemVersion sharepointItemVersion)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		sharepointItemVersion = null;
		if (string.Equals(filter, "*", StringComparison.OrdinalIgnoreCase))
		{
			filter = null;
		}
		CoreServiceHelper.CheckIncludeRelationships(includeRelationships);
		CoreServiceHelper.CheckRenditionFilter(renditionFilter);
		CoreServiceHelper.CheckIncludePolicyIds(includePolicyIds);
		bool includeAllowableAction = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
		bool includeACL2 = CoreServiceBase.GetBool(includeACL, CMISParameterBool.IncludeACL);
		bool flag = CoreServiceBase.GetBool(major, CMISParameterBool.Major);
		SPListItem sPListItemBySPID = CoreServiceBase.GetSPListItemBySPID(list, objectId);
		if (sPListItemBySPID.File == null)
		{
			ULS.SendTraceTag(373763u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreVersioningService::GetObjectOfLatestVersion() - item.File is null. Throwing.");
			throw new InvalidArgumentException("objectId", (string)null);
		}
		CoreServiceHelper.CheckFilter(filter, null, sPListItemBySPID);
		sharepointItemVersion = sPListItemBySPID.Versions[0];
		if (flag)
		{
			sharepointItemVersion = CoreServiceHelper.GetLatestMajorVersion(sPListItemBySPID);
		}
		return CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, sharepointItemVersion, itemVersionSpecified: true, null, folderSpecified: false, filter, includeAllowableAction, includeACL2);
	}
}

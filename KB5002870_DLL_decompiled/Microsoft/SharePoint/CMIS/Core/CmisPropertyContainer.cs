using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyContainer : CmisPropertyContainerOfVersion
{
	private SPListItem targetListItemField;

	private SPList targetListField;

	private static HashSet<string> readonlyProperties;

	protected SPListItem TargetListItem
	{
		get
		{
			return targetListItemField;
		}
		set
		{
			targetListItemField = value;
			base.TargetListItemVersion = null;
			if (targetListItemField != null && targetListItemField.File != null)
			{
				base.TargetListItemVersion = targetListItemField.Versions[0];
			}
		}
	}

	protected SPList targetList
	{
		get
		{
			return targetListField;
		}
		set
		{
			targetListField = value;
		}
	}

	public static CmisPropertyContainer GetDefaultInstance(SPList list)
	{
		return new CmisPropertyContainer(list, null);
	}

	public SPFieldType GetSPFieldTypeByLocalName(string localName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return CmisPropertyContainerOfVersion.GetSPFieldTypeByLocalName(TargetListItem, localName);
	}

	public string GetSPFieldName(string cmisPropertyName)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		SPFieldCollection val = null;
		if (TargetListItem != null)
		{
			val = ((SPItem)TargetListItem).Fields;
		}
		if (val == null && base.TargetListItemVersion != null)
		{
			val = ((SPItem)base.TargetListItemVersion.ListItem).Fields;
		}
		if (val == null && targetList != null)
		{
			val = targetList.Fields;
		}
		if (val == null)
		{
			ULS.SendTraceTag(1115205u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyContainer::GetDPFieldName() - TargetListItem & TargetList are both null. Throwing.");
			throw new NullReferenceException(CMISResourcesHelper.GetResourceString("CmisTargetListItemAndTargetListIsNull"));
		}
		string result = null;
		if (definitionSet.ContainsKey(cmisPropertyName))
		{
			if (definitionSet[cmisPropertyName] is ICmisPropertyReadable)
			{
				ULS.SendTraceTag(373834u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyContainer::GetSPFieldName() - property '{0}' is not supported. Throwing.", (cmisPropertyName != null) ? cmisPropertyName : "NULL");
				throw new InvalidArgumentException(cmisPropertyName, CMISResourcesHelper.GetResourceString("CmisFieldNameIsNotSupported") + cmisPropertyName);
			}
			string fieldName = definitionSet[cmisPropertyName].ToString();
			SPField val2 = CoreServiceHelper.TryGetSPField(val, fieldName, throwException: false);
			if (val2 != null)
			{
				result = val2.StaticName;
			}
			else
			{
				ULS.SendTraceTag(373833u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetSPFieldNameOf") + cmisPropertyName);
			}
		}
		else
		{
			SPField val3 = CoreServiceHelper.TryGetSPField(val, cmisPropertyName, throwException: false);
			if (val3 != null)
			{
				result = val3.StaticName;
			}
			else
			{
				ULS.SendTraceTag(373835u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetSPFieldNameOf") + cmisPropertyName);
			}
		}
		return result;
	}

	internal bool IsUpdatable(string queryName)
	{
		if (readonlyProperties.Contains(queryName))
		{
			return false;
		}
		string item = ((TargetListItem != null || targetList == null) ? CmisPropertyContainerOfVersion.GetLocalNameByQueryName(TargetListItem, queryName) : CmisPropertyContainerOfVersion.GetLocalNameByQueryName(targetList, queryName));
		if (readonlyProperties.Contains(item))
		{
			return false;
		}
		SPField val = null;
		if (TargetListItem != null)
		{
			val = CoreServiceHelper.TryGetSPField(TargetListItem, queryName, throwException: false);
		}
		else if (targetList != null)
		{
			val = CoreServiceHelper.TryGetSPField(targetList, queryName, throwException: false);
		}
		if (val != null)
		{
			return !val.ReadOnlyField;
		}
		return true;
	}

	internal void EnsureIsUpdatableByQueryName(string queryName, bool isCreatingObject)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if ((!isCreatingObject || !string.Equals(queryName, enumPropertiesDocument.objectTypeId, StringComparison.OrdinalIgnoreCase)) && !IsUpdatable(queryName))
		{
			ULS.SendTraceTag(373836u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisPropertyIsReadonly"));
			ULS.SendTraceTag(373837u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyContainer::EnsureIsUpdatableByQueryName() - property '{0}' is not upatable. Throwing.", (queryName != null) ? queryName : "NULL");
			throw new UpdateConflictException();
		}
	}

	static CmisPropertyContainer()
	{
		readonlyProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		readonlyProperties.Add(enumPropertiesDocument.objectId.ToString());
		readonlyProperties.Add(enumPropertiesDocument.baseTypeId.ToString());
		readonlyProperties.Add(enumPropertiesDocument.objectTypeId.ToString());
		readonlyProperties.Add(enumPropertiesDocument.createdBy.ToString());
		readonlyProperties.Add(enumPropertiesDocument.creationDate.ToString());
		readonlyProperties.Add(enumPropertiesDocument.lastModifiedBy.ToString());
		readonlyProperties.Add(enumPropertiesDocument.lastModificationDate.ToString());
		readonlyProperties.Add(enumPropertiesDocument.changeToken.ToString());
		readonlyProperties.Add(enumPropertiesDocument.isImmutable.ToString());
		readonlyProperties.Add(enumPropertiesDocument.isLatestVersion.ToString());
		readonlyProperties.Add(enumPropertiesDocument.isMajorVersion.ToString());
		readonlyProperties.Add(enumPropertiesDocument.isLatestMajorVersion.ToString());
		readonlyProperties.Add(enumPropertiesDocument.versionLabel.ToString());
		readonlyProperties.Add(enumPropertiesDocument.versionSeriesId.ToString());
		readonlyProperties.Add(enumPropertiesDocument.versionSeriesCheckedOutBy.ToString());
		readonlyProperties.Add(enumPropertiesDocument.versionSeriesCheckedOutId.ToString());
		readonlyProperties.Add(enumPropertiesDocument.checkinComment.ToString());
		readonlyProperties.Add(enumPropertiesDocument.contentStreamLength.ToString());
		readonlyProperties.Add(enumPropertiesDocument.contentStreamMimeType.ToString());
		readonlyProperties.Add(enumPropertiesFolder.parentId.ToString());
		readonlyProperties.Add(enumPropertiesFolder.allowedChildObjectTypeIds.ToString());
		readonlyProperties.Add(enumPropertiesDocument.isVersionSeriesCheckedOut.ToString());
		readonlyProperties.Add(enumPropertiesFolder.path.ToString());
		readonlyProperties.Add("Modified_x0020_By");
		readonlyProperties.Add("Created_x0020_By");
		readonlyProperties.Add("File_x0020_Size");
		readonlyProperties.Add("ID");
		readonlyProperties.Add("Created");
		readonlyProperties.Add("Author");
		readonlyProperties.Add("Modified");
		readonlyProperties.Add("Modified By");
		readonlyProperties.Add("Editor");
		readonlyProperties.Add("_ModerationStatus");
		readonlyProperties.Add("Approval Status");
		readonlyProperties.Add("Last_x0020_Modified");
		readonlyProperties.Add("Created_x0020_Date");
		readonlyProperties.Add("GUID");
		readonlyProperties.Add("ServerUrl");
		readonlyProperties.Add("Server Relative URL");
		readonlyProperties.Add("EncodedAbsUrl");
		readonlyProperties.Add("Encoded Absolute URL");
		readonlyProperties.Add("BaseName");
		readonlyProperties.Add("_CopySource");
		readonlyProperties.Add("_CheckinComment");
		readonlyProperties.Add("CheckedOutTitle");
		readonlyProperties.Add("LinkCheckedOutTitle");
		readonlyProperties.Add("CheckoutUser");
	}

	public CmisPropertyContainer(SPList list, SPListItem item)
		: base(null)
	{
		targetList = list;
		definitionSet = new Hashtable(StringComparer.OrdinalIgnoreCase);
		TargetListItem = item;
		definitionSet.Add(enumPropertiesDocument.name.ToString(), "FileLeafRef");
		definitionSet.Add(enumPropertiesDocument.objectId.ToString(), new CmisPropertyOfObjectID(item));
		definitionSet.Add(enumPropertiesDocument.baseTypeId.ToString(), new CmisPropertyOfBaseTypeId(item));
		definitionSet.Add(enumPropertiesDocument.objectTypeId.ToString(), new CmisPropertyOfObjectTypeID(item));
		definitionSet.Add(enumPropertiesDocument.createdBy.ToString(), "Author");
		definitionSet.Add(enumPropertiesDocument.creationDate.ToString(), "Created");
		definitionSet.Add(enumPropertiesDocument.lastModifiedBy.ToString(), "Editor");
		definitionSet.Add(enumPropertiesDocument.lastModificationDate.ToString(), "Modified");
		definitionSet.Add(enumPropertiesDocument.changeToken.ToString(), "Modified");
		definitionSet.Add(enumPropertiesDocument.isImmutable.ToString(), new CmisPropertyOfIsImmutable(item));
		definitionSet.Add(enumPropertiesDocument.isLatestVersion.ToString(), new CmisPropertyOfIsLatestVersion(item));
		definitionSet.Add(enumPropertiesDocument.isMajorVersion.ToString(), new CmisPropertyOfIsMajorVersion(item));
		definitionSet.Add(enumPropertiesDocument.isLatestMajorVersion.ToString(), new CmisPropertyOfIsLatestMajorVersion(item));
		definitionSet.Add(enumPropertiesDocument.versionLabel.ToString(), new CmisPropertyOfVersionLabel(item));
		definitionSet.Add(enumPropertiesDocument.versionSeriesId.ToString(), new CmisPropertyOfVersionSeriesId(item));
		definitionSet.Add(enumPropertiesDocument.versionSeriesCheckedOutBy.ToString(), "CheckedOutTitle");
		definitionSet.Add(enumPropertiesDocument.versionSeriesCheckedOutId.ToString(), new CmisPropertyOfVersionSeriesCheckedoutId(item));
		definitionSet.Add(enumPropertiesDocument.checkinComment.ToString(), new CmisPropertyOfCheckinComment(item));
		definitionSet.Add(enumPropertiesDocument.contentStreamLength.ToString(), "File_x0020_Size");
		definitionSet.Add(enumPropertiesDocument.contentStreamMimeType.ToString(), new CmisPropertyOfContentStreamMimeType(item));
		definitionSet.Add(enumPropertiesDocument.contentStreamFileName.ToString(), "FileLeafRef");
		definitionSet.Add(enumPropertiesFolder.parentId.ToString(), new CmisPropertyOfParentId(item));
		definitionSet.Add(enumPropertiesFolder.allowedChildObjectTypeIds.ToString(), new CmisPropertyOfAllowedChildObjectTypeIds(item));
		definitionSet.Add(enumPropertiesDocument.isVersionSeriesCheckedOut.ToString(), new CmisPropertyOfIsVersionSeriesCheckedOut(item));
		definitionSet.Add(enumPropertiesFolder.path.ToString(), new CmisPropertyOfPath(item));
		definitionSet.Add(enumPropertiesDocument.contentStreamId.ToString(), new CmisPropertyOfContentStreamId(item));
	}

	public CmisPropertyContainer(SPListItem item)
		: this(null, item)
	{
	}

	public ICmisProperty GetCmisPropertyByLocalName(string localName, cmisProperty helperProperty)
	{
		string queryNameByLocalName = CmisPropertyContainerOfVersion.GetQueryNameByLocalName(localName, helperProperty);
		return GetCmisPropertyByQueryName(queryNameByLocalName);
	}

	public ICmisProperty GetCmisPropertyByQueryName(string queryName)
	{
		if (string.IsNullOrEmpty(queryName))
		{
			ULS.SendTraceTag(373838u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisPropertyNameIsNull"));
			ULS.SendTraceTag(373839u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyContainer::GetCmisPropertyByQueryName() - queryName is null. Throwing.");
			throw new ArgumentNullException(queryName);
		}
		if (definitionSet.Contains(queryName))
		{
			if (definitionSet[queryName] is ICmisProperty)
			{
				ICmisProperty cmisProperty = definitionSet[queryName] as ICmisProperty;
				cmisProperty.TargetListItem = TargetListItem;
				return cmisProperty;
			}
			InnerLogicErrorException.Assert(definitionSet[queryName] is string);
			CmisPropertyOfDefault cmisPropertyOfDefault = new CmisPropertyOfDefault((string)definitionSet[queryName], queryName, null);
			cmisPropertyOfDefault.TargetListItem = TargetListItem;
			return cmisPropertyOfDefault;
		}
		string localNameByQueryName = GetLocalNameByQueryName(queryName);
		CmisPropertyOfDefault cmisPropertyOfDefault2 = new CmisPropertyOfDefault(localNameByQueryName, queryName, null);
		cmisPropertyOfDefault2.TargetListItem = TargetListItem;
		return cmisPropertyOfDefault2;
	}

	public override cmisPropertyUri GetCmisPropertyUri(string queryName)
	{
		if (!string.IsNullOrEmpty(queryName) && base.TargetListItemVersion != null)
		{
			return base.GetCmisPropertyUri(queryName);
		}
		ICmisProperty cmisPropertyByQueryName = GetCmisPropertyByQueryName(queryName);
		cmisPropertyByQueryName.TargetListItem = TargetListItem;
		return base.GetCmisPropertyUri(cmisPropertyByQueryName);
	}

	public override cmisPropertyString GetCmisPropertyString(string queryName, bool shouldValueBeHidden)
	{
		if (!string.IsNullOrEmpty(queryName) && base.TargetListItemVersion != null)
		{
			return base.GetCmisPropertyString(queryName, shouldValueBeHidden);
		}
		ICmisProperty cmisPropertyByQueryName = GetCmisPropertyByQueryName(queryName);
		cmisPropertyByQueryName.TargetListItem = TargetListItem;
		return base.GetCmisPropertyString(cmisPropertyByQueryName, shouldValueBeHidden);
	}

	public override cmisPropertyBoolean GetCmisPropertyBool(string queryName)
	{
		if (!string.IsNullOrEmpty(queryName) && base.TargetListItemVersion != null)
		{
			return base.GetCmisPropertyBool(queryName);
		}
		ICmisProperty cmisPropertyByQueryName = GetCmisPropertyByQueryName(queryName);
		cmisPropertyByQueryName.TargetListItem = TargetListItem;
		return base.GetCmisPropertyBool(cmisPropertyByQueryName);
	}

	public override cmisPropertyDateTime GetCmisPropertyDateTime(string queryName)
	{
		if (!string.IsNullOrEmpty(queryName) && base.TargetListItemVersion != null)
		{
			return base.GetCmisPropertyDateTime(queryName);
		}
		ICmisProperty cmisPropertyByQueryName = GetCmisPropertyByQueryName(queryName);
		cmisPropertyByQueryName.TargetListItem = TargetListItem;
		return base.GetCmisPropertyDateTime(cmisPropertyByQueryName);
	}

	public override cmisPropertyDecimal GetCmisPropertyDecimal(string queryName)
	{
		if (!string.IsNullOrEmpty(queryName) && base.TargetListItemVersion != null)
		{
			return base.GetCmisPropertyDecimal(queryName);
		}
		ICmisProperty cmisPropertyByQueryName = GetCmisPropertyByQueryName(queryName);
		cmisPropertyByQueryName.TargetListItem = TargetListItem;
		return base.GetCmisPropertyDecimal(cmisPropertyByQueryName);
	}

	public override cmisPropertyId GetCmisPropertyId(string queryName)
	{
		if (!string.IsNullOrEmpty(queryName) && base.TargetListItemVersion != null)
		{
			return base.GetCmisPropertyId(queryName);
		}
		ICmisProperty cmisPropertyByQueryName = GetCmisPropertyByQueryName(queryName);
		cmisPropertyByQueryName.TargetListItem = TargetListItem;
		return base.GetCmisPropertyId(cmisPropertyByQueryName);
	}

	public override cmisPropertyInteger GetCmisPropertyInteger(string queryName)
	{
		if (!string.IsNullOrEmpty(queryName) && base.TargetListItemVersion != null)
		{
			return base.GetCmisPropertyInteger(queryName);
		}
		ICmisProperty cmisPropertyByQueryName = GetCmisPropertyByQueryName(queryName);
		cmisPropertyByQueryName.TargetListItem = TargetListItem;
		return base.GetCmisPropertyInteger(cmisPropertyByQueryName);
	}
}

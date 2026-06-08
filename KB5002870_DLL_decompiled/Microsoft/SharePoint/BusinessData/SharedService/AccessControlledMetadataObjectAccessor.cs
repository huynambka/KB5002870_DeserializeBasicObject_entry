using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class AccessControlledMetadataObjectAccessor : MetadataObjectAccessor
{
	protected internal virtual IAccessControlList GetAccessControlList(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		return GetAccessControlList(metadataObjectStruct, null, fallback: true, dbSessionWrapper);
	}

	protected internal virtual IAccessControlList GetAccessControlList(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, DbSessionWrapper dbSessionWrapper)
	{
		metadataObjectStruct = GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(metadataObjectStruct, dbSessionWrapper);
		IndividuallySecurableMetadataObjectAccessor individuallySecurableMetadataObjectAccessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
		return individuallySecurableMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper);
	}

	public virtual AccessControlEntryStruct[] GetAccessControlEntriesExternal(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper);
			if (!accessControlList.AccessCheck((BdcRights)2))
			{
				ULS.SendTraceTag(1731226226u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)metadataObjectStruct.GetType(), metadataObjectStruct.Name));
				throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
			}
		}
		return GetAccessControlEntries(metadataObjectStruct, settingId, fallback, dbSessionWrapper);
	}

	public virtual AccessControlEntryStruct[] GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		MetadataObjectStruct nearestIndividuallySecurableMetadataObjectAncestorForMetadataObject = GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(metadataObjectStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAccessControlEntriesForMetadataObject", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, nearestIndividuallySecurableMetadataObjectAncestorForMetadataObject.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Fallback", DbType.Boolean, fallback, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		IList<AccessControlEntryStruct> list = new List<AccessControlEntryStruct>(5);
		using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
		{
			ULS.SendTraceTag(962999091u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reading ACEs from Database");
			while (dataReader.Read())
			{
				if ((long)dataReader["Rights"] < 0)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcAccessControlList_InvalidRightsMask")));
				}
				list.Add(new AccessControlEntryStruct((string)dataReader["IdentityName"], (string)dataReader["DisplayName"], (dataReader["RawSid"] != DBNull.Value) ? ((byte[])dataReader["RawSid"]) : null, Convert.ToUInt64((long)dataReader["Rights"])));
				ULS.SendTraceTag(962999092u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Constructing SharePoint Foundation ACE with Identity '" + (string)dataReader["IdentityName"] + "' and Rights '" + ((object)(BdcRights)Convert.ToUInt64((long)dataReader["Rights"])).ToString() + "'");
			}
		}
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -2)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[1] { nearestIndividuallySecurableMetadataObjectAncestorForMetadataObject.Id }), null, "Id=" + nearestIndividuallySecurableMetadataObjectAncestorForMetadataObject.Id);
		}
		AccessControlEntryStruct[] array = new AccessControlEntryStruct[list.Count];
		list.CopyTo(array, 0);
		return array;
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct.Accessor is AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor && !accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226227u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper), (MemberInfo)accessControlledMetadataObjectAccessor.MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}
		return metadataObjectStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct.Accessor is AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor && !accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226228u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper), (MemberInfo)accessControlledMetadataObjectAccessor.MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}
	}

	protected abstract MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper);

	protected virtual void WriteXmlSecurity(XmlWriter xmlWriter, PackageContents packageContents)
	{
	}

	internal bool HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, string settingId, bool fallBack, DbSessionWrapper dbSessionWrapper)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return GetAccessControlList(metadataObjectStruct, settingId, fallBack, dbSessionWrapper).AccessCheck(rights);
	}
}

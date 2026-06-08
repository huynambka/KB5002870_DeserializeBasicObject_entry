using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class MetadataObjectAccessor
{
	private Random randomGenerator = new Random();

	protected internal virtual Type MetadataObjectType => typeof(IMetadataObject);

	public abstract MetadataObjectStruct GetMetadataObjectById(uint metadataObjectId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper);

	internal MetadataObjectStruct GetMetadataObjectById(uint metadataObjectId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById(metadataObjectId, performErrorCheck: true, partitionId, dbSessionWrapper);
	}

	internal static MetadataObjectConstants.MetadataObjectType GetVerifiedType(uint metadataObjectId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetTypeById", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Result", DbType.Int32, 0, ParameterDirection.ReturnValue, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (MetadataObjectConstants.MetadataObjectType)((IDbDataParameter)dbCommand.Parameters["@Result"]).Value;
	}

	public LocalizedNameStruct[] GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged, DbSessionWrapper dbSessionWrapper)
	{
		return GetAllLocalizedNames(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, settingId, merged, dbSessionWrapper);
	}

	public static LocalizedNameStruct[] GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectId < 1)
		{
			throw new ArgumentOutOfRangeException("metadataObjectId");
		}
		ULS.SendTraceTag(962999671u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAllLocalizedNames for object with Id " + metadataObjectId);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand(merged ? "proc_ar_GetAllMergedLocalizedNamesForMetadataObjectWithCount" : "proc_ar_GetAllLocalizedNamesForMetadataObjectWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		dataReader.Read();
		LocalizedNameStruct[] array = new LocalizedNameStruct[(int)dataReader[0]];
		dataReader.NextResult();
		int num = 0;
		while (dataReader.Read())
		{
			object obj = dataReader["SettingId"];
			array[num] = new LocalizedNameStruct(Convert.ToUInt32((int)dataReader["Id"]), Convert.ToUInt32((int)dataReader["LCID"]), (string)dataReader["LocalizedName"], (obj != DBNull.Value) ? ((string)obj) : null);
			num++;
		}
		return array;
	}

	public static ICollection<string> GetAllSlices(uint metadataObjectId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(1651193188u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling sproc to get all slices.");
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAllSlicesForMetadataObjectId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
		List<string> list = new List<string>();
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		while (dataReader.Read())
		{
			object obj = dataReader["SettingId"];
			string item = ((obj != DBNull.Value) ? ((string)obj) : null);
			list.Add(item);
		}
		return list;
	}

	public PropertyStruct[] GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged, DbSessionWrapper dbSessionWrapper)
	{
		return GetAllProperties(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, settingId, merged, dbSessionWrapper);
	}

	public static PropertyStruct[] GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged, DbSessionWrapper dbSessionWrapper)
	{
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectId < 1)
		{
			throw new ArgumentOutOfRangeException("metadataObjectId");
		}
		ULS.SendTraceTag(962999672u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAllProperties for object with Id " + metadataObjectId);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand(merged ? "proc_ar_GetMergedPropertiesForMetadataObject" : "proc_ar_GetPropertiesForMetadataObject", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		IList<PropertyStruct> list = new List<PropertyStruct>(5);
		using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
		{
			while (dataReader.Read())
			{
				string name = (string)dataReader["Name"];
				object obj = dataReader["Value"];
				object obj2 = dataReader["SettingId"];
				if (obj == DBNull.Value)
				{
					obj = null;
				}
				else
				{
					try
					{
						obj = SqlVariantFormatter.FromSqlVariant(obj);
					}
					catch (SerializationException)
					{
						throw;
					}
				}
				if (!merged || obj != null)
				{
					list.Add(new PropertyStruct(metadataObjectId, name, obj?.GetType().FullName, obj, (obj2 != DBNull.Value) ? ((string)obj2) : null, fromDB: true));
				}
			}
		}
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(typeof(MetadataObject), "Id=" + metadataObjectId);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), typeof(MetadataObject));
		case 0:
		{
			PropertyStruct[] array = new PropertyStruct[list.Count];
			list.CopyTo(array, 0);
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				switch (GetVerifiedType(metadataObjectId, dbSessionWrapper))
				{
				case MetadataObjectConstants.MetadataObjectType.LobSystem:
				{
					LobSystemStruct lobSystemStruct = new LobSystemStruct(metadataObjectId, null, isCached: false, 0, (SystemType)1, partitionId);
					if (!LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
					{
						ULS.SendTraceTag(1718838321u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[2] { "LobSystem", lobSystemStruct.Name }));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
					}
					break;
				}
				case MetadataObjectConstants.MetadataObjectType.LobSystemInstance:
				{
					LobSystemInstanceStruct lobSystemInstanceStruct = (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.GetMetadataObjectById(metadataObjectId, partitionId, dbSessionWrapper);
					if (!LobSystemInstanceAccessor.Value.GetAccessControlList(lobSystemInstanceStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
					{
						ULS.SendTraceTag(1718838322u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[2] { "LobSystemInstance", lobSystemInstanceStruct.Name }));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
					}
					break;
				}
				}
			}
			return array;
		}
		}
	}

	protected T GetMetadataObjectById<T>(uint metadataObjectId, bool performErrorCheck, Guid partitionId, string sproc, DbSessionWrapper dbSessionWrapper) where T : MetadataObjectStruct
	{
		if (metadataObjectId == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectId");
		}
		ULS.SendTraceTag(962999673u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetMetadataObjectById with Id " + metadataObjectId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand(sproc, dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		T[] array = CreateTStructs<T>(dbSessionWrapper, cmd, withCount: false, partitionId);
		if (array.Length == 1)
		{
			T result = array[0];
			result.AssertParentCorrect();
			return result;
		}
		if (performErrorCheck)
		{
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { metadataObjectId.ToString(CultureInfo.CurrentCulture) }));
		}
		return null;
	}

	public abstract MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper);

	protected void CheckCreateAccess(MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (parentStruct.Accessor is AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor && !accessControlledMetadataObjectAccessor.GetAccessControlList(parentStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226467u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(parentStruct, dbSessionWrapper), (MemberInfo)accessControlledMetadataObjectAccessor.MetadataObjectType, parentStruct.Name));
			throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, parentStruct.Name, ExceptionHelper.Instance);
		}
	}

	protected void CheckCreateAccess(MetadataObjectStruct parentStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (parentStruct.Accessor is AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor && !accessControlledMetadataObjectAccessor.GetAccessControlList(parentStruct, settingId, fallback: true, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226468u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(parentStruct, dbSessionWrapper), (MemberInfo)accessControlledMetadataObjectAccessor.MetadataObjectType, parentStruct.Name));
			throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, parentStruct.Name, ExceptionHelper.Instance);
		}
	}

	protected virtual MetadataObjectStruct PostCreate(IDbCommand cmd, int limit, MetadataObjectStruct currentStruct, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
	{
		int num = (int)((IDbDataParameter)cmd.Parameters["@ErrorCode"]).Value;
		uint num2 = 0u;
		switch (num)
		{
		case 0:
			num2 = Convert.ToUInt32((int)((IDbDataParameter)cmd.Parameters["@CreatedId"]).Value);
			return GetMetadataObjectById(num2, parentStruct.PartitionId, dbSessionWrapper);
		case -1:
			throw new DuplicateMetadataObjectException(currentStruct.Name, "name", MetadataObjectType);
		case -7:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_CannotAlterMetadataOfAnActiveEntity"), new object[2] { MetadataObjectType.Name, currentStruct.Name }));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_ExceededMetadataObjectLimit"), new object[3]
			{
				limit,
				MetadataObjectType.Name,
				parentStruct.Accessor.MetadataObjectType.Name
			}), MetadataObjectType, limit);
		case -2:
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_InvalidReferenceMetadataObjectCreation"), new object[2] { MetadataObjectType.Name, currentStruct.Name }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		}
	}

	public abstract MetadataObjectStruct Update(MetadataObjectStruct metadataObject, DbSessionWrapper dbSessionWrapper);

	protected virtual void PostUpdate(IDbCommand cmd, int limit, MetadataObjectStruct updateStruct, string parentStructName, DbSessionWrapper dbSessionWrapper)
	{
		int num = (int)((IDbDataParameter)cmd.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case 0:
			updateStruct.ObjectVersion = (int)((IDbDataParameter)cmd.Parameters["@Version"]).Value;
			break;
		case -1:
			throw new DuplicateMetadataObjectException(updateStruct.Name, "Name", MetadataObjectType);
		case -2:
			throw new MetadataObjectNotFoundException(MetadataObjectType, "Id=" + updateStruct.Id);
		case -4:
			throw new InvalidMetadataObjectException(updateStruct.Id, updateStruct.Name, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), MetadataObjectType);
		case -6:
			throw new ConcurrentModificationException(updateStruct.Id, MetadataObjectType);
		case -7:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_CannotAlterMetadataOfAnActiveEntity"), new object[2] { MetadataObjectType.Name, updateStruct.Name }));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_ExceededMetadataObjectLimit"), new object[3] { limit, MetadataObjectType.Name, parentStructName }), MetadataObjectType, limit);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		}
	}

	public abstract void Delete(MetadataObjectStruct metadataObject, DbSessionWrapper dbSessionWrapper);

	protected virtual void PostDelete(IDbCommand cmd, MetadataObjectStruct deleteStruct, DbSessionWrapper dbSessionWrapper)
	{
		int num = (int)((IDbDataParameter)cmd.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFound"), new object[3]
			{
				MetadataObjectType.Name,
				deleteStruct.Name,
				deleteStruct.Id.ToString(CultureInfo.CurrentCulture)
			}), MetadataObjectType, "Id=" + deleteStruct.Id.ToString(CultureInfo.CurrentCulture));
		case -5:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_UndeletedChild"), new object[3] { MetadataObjectType.Name, deleteStruct.Name, deleteStruct.Id }));
		case -6:
			throw new ConcurrentModificationException(deleteStruct.Id, MetadataObjectType);
		case -7:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_CannotAlterMetadataOfAnActiveEntity"), new object[2] { MetadataObjectType.Name, deleteStruct.Name }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		case 0:
			break;
		}
	}

	protected internal virtual void CreateCommon(IDbCommand cmd, MetadataObjectStruct rawValues)
	{
		if (string.IsNullOrEmpty(rawValues.Name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[2] { MetadataObjectType.Name, "name" }));
		}
		if (rawValues.Name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[2] { MetadataObjectType.Name, "name" }));
		}
		DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, rawValues.Name, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsCached", DbType.Boolean, rawValues.IsCached, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, rawValues.PartitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@CreatedId", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
	}

	protected internal virtual void UpdateCommon(IDbCommand cmd, MetadataObjectStruct metadataObjectStruct)
	{
		DbObjectFactory.Value.CreateProviderDataParameter("@Id", DbType.Int32, metadataObjectStruct.Id, cmd);
		if (string.IsNullOrEmpty(metadataObjectStruct.Name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[2] { MetadataObjectType.Name, "metadataObjectStruct.Name" }));
		}
		if (metadataObjectStruct.Name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[2] { MetadataObjectType.Name, "metadataObjectStruct.Name" }));
		}
		DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, metadataObjectStruct.Name, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsCached", DbType.Boolean, metadataObjectStruct.IsCached, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, metadataObjectStruct.ObjectVersion, ParameterDirection.InputOutput, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
	}

	protected internal virtual void DeleteCommon(IDbCommand cmd, MetadataObjectStruct metadataObjectStruct)
	{
		DbObjectFactory.Value.CreateProviderDataParameter("@Id", DbType.Int32, metadataObjectStruct.Id, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, metadataObjectStruct.ObjectVersion, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
	}

	internal void SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
		IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, fallback: true, dbSessionWrapper);
		if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226469u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}
		SaveLocalizedNameInternal(metadataObjectStruct, lcid, name, settingId, dbSessionWrapper);
		if (settingId == null)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}
	}

	internal void SaveLocalizedNameInternal(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_AddOrInsertLocalizedNameForMetadataObjectId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@LocalizedName", DbType.String, name, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, lcid, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num != 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedName_InvalidOperation"), num, name, lcid, metadataObjectStruct.Id));
		}
	}

	internal void ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
		IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, fallback: true, dbSessionWrapper);
		if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226470u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}
		ClearLocalizedNamesInternal(metadataObjectStruct, settingId, dbSessionWrapper);
		if (settingId != null)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}
	}

	internal void ClearLocalizedNamesInternal(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteLocalizedNamesByMetadataObjectId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, settingId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(MetadataObjectType, "Id=" + metadataObjectStruct.Id);
		case 0:
			return;
		}
		throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
	}

	internal void RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
		IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, fallback: true, dbSessionWrapper);
		if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226471u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}
		RemoveLocalizedNameInternal(metadataObjectStruct, lcid, settingId, dbSessionWrapper);
		if (settingId == null)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}
	}

	internal void RemoveLocalizedNameInternal(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteLocalizedNameForMetadataObjectByLCID", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, lcid, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedNameCollectionAdmin_LocNameNotFound"), new object[3] { lcid, metadataObjectStruct.Name, metadataObjectStruct.Id }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		case 0:
			break;
		}
	}

	internal void SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (propertyStruct == null)
		{
			throw new ArgumentNullException("propertyStruct");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
		IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, propertyStruct.SettingId, fallback: true, dbSessionWrapper);
		if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226472u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}
		SavePropertyInternal(metadataObjectStruct, propertyStruct, dbSessionWrapper);
		if (propertyStruct.SettingId == null)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}
	}

	private static void ThrowIfDisallowedProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct, DbSessionWrapper dbSessionWrapper)
	{
		BdcServiceApplication serviceApplication = dbSessionWrapper.ServiceApplication;
		SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions(serviceApplication);
		switch (partitionOptions)
		{
		case SPPartitionOptions.UnPartitioned:
			if (serviceApplication.RevertToSelfAllowed)
			{
				break;
			}
			goto case SPPartitionOptions.UniquePartitionPerSubscription;
		case SPPartitionOptions.UniquePartitionPerSubscription:
		{
			object value = propertyStruct.GetValue();
			string value2 = null;
			if (value != null)
			{
				value2 = value.ToString().Trim();
			}
			if (string.IsNullOrEmpty(value2))
			{
				break;
			}
			switch (propertyStruct.Name)
			{
			case "WebServiceAuthenticationMode":
				if (HttpAuthenticationMode.RevertToSelf == (HttpAuthenticationMode)Enum.Parse(typeof(HttpAuthenticationMode), value2))
				{
					ULS.SendTraceTag(1718630705u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, GetRevertToSelfErrorMessage(partitionOptions), new object[3]
					{
						metadataObjectStruct.Name,
						"WebServiceAuthenticationMode",
						HttpAuthenticationMode.RevertToSelf.ToString()
					}));
				}
				break;
			case "WcfAuthenticationMode":
				if (WcfAuthenticationMode.RevertToSelf == (WcfAuthenticationMode)Enum.Parse(typeof(WcfAuthenticationMode), value2))
				{
					ULS.SendTraceTag(1718630706u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, GetRevertToSelfErrorMessage(partitionOptions), new object[3]
					{
						metadataObjectStruct.Name,
						"WcfAuthenticationMode",
						WcfAuthenticationMode.RevertToSelf.ToString()
					}));
				}
				break;
			case "AuthenticationMode":
				if (DbAuthenticationMode.RevertToSelf == (DbAuthenticationMode)Enum.Parse(typeof(DbAuthenticationMode), value2))
				{
					ULS.SendTraceTag(1718630707u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, GetRevertToSelfErrorMessage(partitionOptions), new object[3]
					{
						metadataObjectStruct.Name,
						"AuthenticationMode",
						DbAuthenticationMode.RevertToSelf.ToString()
					}));
				}
				break;
			case "ODataServiceAuthenticationMode":
				if (ODataAuthenticationMode.RevertToSelf == (ODataAuthenticationMode)Enum.Parse(typeof(ODataAuthenticationMode), value2))
				{
					ULS.SendTraceTag(84193u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, GetRevertToSelfErrorMessage(partitionOptions), new object[3]
					{
						metadataObjectStruct.Name,
						"ODataServiceAuthenticationMode",
						ODataAuthenticationMode.RevertToSelf.ToString()
					}));
				}
				break;
			case "WsdlFetchAuthenticationMode":
				if (HttpAuthenticationMode.RevertToSelf == (HttpAuthenticationMode)Enum.Parse(typeof(HttpAuthenticationMode), value2))
				{
					ULS.SendTraceTag(1718630708u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, GetRevertToSelfErrorMessage(partitionOptions), new object[3]
					{
						metadataObjectStruct.Name,
						"WsdlFetchAuthenticationMode",
						HttpAuthenticationMode.RevertToSelf.ToString()
					}));
				}
				if (WcfAuthenticationMode.RevertToSelf == (WcfAuthenticationMode)Enum.Parse(typeof(WcfAuthenticationMode), value2))
				{
					ULS.SendTraceTag(1718630709u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, GetRevertToSelfErrorMessage(partitionOptions), new object[3]
					{
						metadataObjectStruct.Name,
						"WsdlFetchAuthenticationMode",
						WcfAuthenticationMode.RevertToSelf.ToString()
					}));
				}
				break;
			}
			break;
		}
		}
	}

	private static string GetRevertToSelfErrorMessage(SPPartitionOptions options)
	{
		return options switch
		{
			SPPartitionOptions.UniquePartitionPerSubscription => Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Property_InvalidAuthenticationModeForTenant"), 
			SPPartitionOptions.UnPartitioned => Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Property_InvalidAuthenticationModeForUnpartitioned"), 
			_ => throw new InvalidOperationException(), 
		};
	}

	internal void SavePropertyInternal(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct, DbSessionWrapper dbSessionWrapper)
	{
		object serializableForm = propertyStruct.SerializableForm;
		if (serializableForm != null)
		{
			try
			{
				serializableForm = SqlVariantFormatter.ToSqlVariant(serializableForm);
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Property_cs0"));
			}
		}
		else
		{
			serializableForm = DBNull.Value;
		}
		ThrowIfDisallowedProperty(metadataObjectStruct, propertyStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_AddOrInsertPropertyForMetadataObjectId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, propertyStruct.Name, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Value", DbType.Object, serializableForm, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (propertyStruct.SettingId != null) ? ((IConvertible)propertyStruct.SettingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case 0:
			ULS.SendTraceTag(962999674u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Created property " + propertyStruct.Name + "=" + propertyStruct.GetValue());
			break;
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Property_ExceededMetaDataObjectLimitException"), new object[1] { 50 }));
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Property_MetaDataObjectNotFoundException"), new object[1] { metadataObjectStruct.Id }));
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Property_InvalidOperationException"), new object[3] { num, propertyStruct.Name, serializableForm }));
		}
	}

	internal void ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
		IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, fallback: true, dbSessionWrapper);
		if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226473u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}
		ClearPropertiesInternal(metadataObjectStruct, settingId, dbSessionWrapper);
		if (settingId == null)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}
	}

	internal void ClearPropertiesInternal(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeletePropertiesById", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, settingId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(MetadataObjectType, "Id=" + metadataObjectStruct.Id);
		case 0:
			return;
		}
		throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
	}

	internal void RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "Property" }), "name");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
		IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, settingId, fallback: true, dbSessionWrapper);
		if (accessControlledMetadataObjectAccessor != null && !accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226474u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}
		RemovePropertyInternal(metadataObjectStruct, name, settingId, dbSessionWrapper);
		if (settingId == null)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}
	}

	internal void RemovePropertyInternal(MetadataObjectStruct metadataObjectStruct, string name, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeletePropertyForMetadataObjectId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PropertyCollectionAdmin_PropertyNotFound"), new object[3] { name, metadataObjectStruct.Name, metadataObjectStruct.Id }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		case 0:
			break;
		}
	}

	protected virtual void ReadXmlProperties(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (sliced)
		{
			IList<KeyValuePair<KeyValuePair<string, object>, string>> list = MetadataObjectParser.ReadAllSlicedPropertyTriplets(xmlReader, parseContext, metadataObjectStruct.Name, metadataObjectStruct.GetType());
			{
				foreach (KeyValuePair<KeyValuePair<string, object>, string> item in list)
				{
					string key = item.Key.Key;
					object value = item.Key.Value;
					string value2 = item.Value;
					SavePropertyInternal(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, key, null, value, value2), dbSessionWrapper);
				}
				return;
			}
		}
		PropertyStruct[] allProperties = GetAllProperties(metadataObjectStruct, settingId, merged: false, dbSessionWrapper);
		IDictionary dictionary = new HybridDictionary();
		PropertyStruct[] array = allProperties;
		foreach (PropertyStruct propertyStruct in array)
		{
			dictionary[propertyStruct.Name] = propertyStruct.GetValue();
		}
		MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, (packageContents & PackageContents.Properties) == PackageContents.Properties, dictionary, metadataObjectStruct.Name, metadataObjectStruct.GetType());
		if (dictionary.Count <= 0 || (packageContents & PackageContents.Properties) != PackageContents.Properties)
		{
			return;
		}
		foreach (DictionaryEntry item2 in dictionary)
		{
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				SavePropertyInternal(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, (string)item2.Key, null, item2.Value, settingId), dbSessionWrapper);
			}
			else
			{
				SaveProperty(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, (string)item2.Key, null, item2.Value, settingId), dbSessionWrapper);
			}
		}
	}

	protected virtual void ReadXmlLocalizedNames(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext context, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (sliced)
		{
			IList<KeyValuePair<KeyValuePair<int, string>, string>> list = MetadataObjectParser.ReadAllSlicedLocalizedNameTriplets(xmlReader, context);
			{
				foreach (KeyValuePair<KeyValuePair<int, string>, string> item in list)
				{
					int key = item.Key.Key;
					string value = item.Key.Value;
					string value2 = item.Value;
					SaveLocalizedNameInternal(metadataObjectStruct, Convert.ToUInt32(key), value, value2, dbSessionWrapper);
				}
				return;
			}
		}
		LocalizedNameStruct[] allLocalizedNames = GetAllLocalizedNames(metadataObjectStruct, settingId, merged: false, dbSessionWrapper);
		IDictionary dictionary = new HybridDictionary();
		LocalizedNameStruct[] array = allLocalizedNames;
		foreach (LocalizedNameStruct localizedNameStruct in array)
		{
			dictionary[localizedNameStruct.LCID] = localizedNameStruct.Value;
		}
		MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames, dictionary);
		if (dictionary.Count <= 0 || (packageContents & PackageContents.LocalizedNames) != PackageContents.LocalizedNames)
		{
			return;
		}
		foreach (DictionaryEntry item2 in dictionary)
		{
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				SaveLocalizedNameInternal(metadataObjectStruct, Convert.ToUInt32(item2.Key, CultureInfo.InvariantCulture), (string)item2.Value, settingId, dbSessionWrapper);
			}
			else
			{
				SaveLocalizedName(metadataObjectStruct, Convert.ToUInt32(item2.Key, CultureInfo.InvariantCulture), (string)item2.Value, settingId, dbSessionWrapper);
			}
		}
	}

	protected virtual void ReadResources(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		ReadXmlLocalizedNames(metadataObjectStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
		ReadXmlProperties(metadataObjectStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
	}

	public abstract MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper);

	public abstract MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced);

	internal abstract MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced);

	protected virtual void WriteXmlProperties(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, string settingId, bool merge, DbSessionWrapper dbSessionWrapper, bool sliced, PackageContents packageContents)
	{
		if (sliced)
		{
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			bool flag = false;
			foreach (string allSlice in GetAllSlices(metadataObjectStruct.Id, dbSessionWrapper))
			{
				IDictionary<string, object> dictionary = new Dictionary<string, object>();
				PropertyStruct[] allProperties = GetAllProperties(metadataObjectStruct, allSlice, merge && !sliced, dbSessionWrapper);
				foreach (PropertyStruct propertyStruct in allProperties)
				{
					if (propertyStruct.GetValue() != null)
					{
						dictionary[propertyStruct.Name] = propertyStruct.GetValue();
					}
				}
				if (dictionary.Count <= 0)
				{
					continue;
				}
				if (!flag)
				{
					xmlWriter.WriteStartElement("Properties", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
					flag = true;
				}
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					xmlWriter.WriteStartElement("Property");
					xmlWriter.WriteAttributeString("Name", item.Key);
					if (allSlice != null)
					{
						xmlWriter.WriteAttributeString("Slice", allSlice);
					}
					object value = item.Value;
					if (value is long || value is int || value is short || value is byte || value is bool || value is double || value is DateTime || value is decimal || value is float || value is string || value is ushort || value is uint || value is ulong || value is Guid || value is char || value is Enum || value is sbyte)
					{
						if (value is Enum)
						{
							if (value.GetType().Assembly.FullName.Equals(Assembly.GetExecutingAssembly().FullName))
							{
								xmlWriter.WriteAttributeString("Type", item.Value.GetType().FullName);
							}
							else
							{
								xmlWriter.WriteAttributeString("Type", item.Value.GetType().AssemblyQualifiedName);
							}
						}
						else
						{
							xmlWriter.WriteAttributeString("Type", item.Value.GetType().FullName);
						}
					}
					else
					{
						xmlWriter.WriteAttributeString("Type", "System.Object");
					}
					if (value is DateTime)
					{
						xmlWriter.WriteString(((DateTime)value).ToUniversalTime().ToString("u", DateTimeFormatInfo.InvariantInfo));
					}
					else if (value is bool)
					{
						xmlWriter.WriteString(XmlConvert.ToString((bool)value));
					}
					else if (!(value is long) && !(value is int) && !(value is short) && !(value is byte) && !(value is bool) && !(value is double) && !(value is DateTime) && !(value is decimal) && !(value is float) && !(value is string) && !(value is Enum) && !(value is Guid) && !(value is char))
					{
						if (value is ushort || value is uint || value is ulong || value is sbyte)
						{
							xmlWriter.WriteValue(value);
						}
						else
						{
							value = SqlVariantFormatter.ToSqlVariant(value);
							string text = Convert.ToBase64String((byte[])value);
							xmlWriter.WriteString(text);
						}
					}
					else if (value is Enum || value is char || value is Guid)
					{
						xmlWriter.WriteString(value.ToString());
					}
					else
					{
						xmlWriter.WriteValue(value);
					}
					xmlWriter.WriteEndElement();
				}
			}
			if (flag)
			{
				xmlWriter.WriteEndElement();
			}
			return;
		}
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		bool flag2 = false;
		PropertyStruct[] allProperties2 = GetAllProperties(metadataObjectStruct, settingId, merge, dbSessionWrapper);
		foreach (PropertyStruct propertyStruct2 in allProperties2)
		{
			if (propertyStruct2.GetValue() == null)
			{
				continue;
			}
			if (!flag2)
			{
				xmlWriter.WriteStartElement("Properties", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
				flag2 = true;
			}
			xmlWriter.WriteStartElement("Property");
			xmlWriter.WriteAttributeString("Name", propertyStruct2.Name);
			object value2 = propertyStruct2.GetValue();
			if (value2 is long || value2 is int || value2 is short || value2 is byte || value2 is bool || value2 is double || value2 is DateTime || value2 is decimal || value2 is float || value2 is string || value2 is ushort || value2 is uint || value2 is ulong || value2 is Guid || value2 is char || value2 is Enum || value2 is sbyte)
			{
				if (value2 is Enum)
				{
					if (value2.GetType().Assembly.FullName.Equals(Assembly.GetExecutingAssembly().FullName))
					{
						xmlWriter.WriteAttributeString("Type", value2.GetType().FullName);
					}
					else
					{
						xmlWriter.WriteAttributeString("Type", value2.GetType().AssemblyQualifiedName);
					}
				}
				else
				{
					xmlWriter.WriteAttributeString("Type", value2.GetType().FullName);
				}
			}
			else
			{
				xmlWriter.WriteAttributeString("Type", "System.Object");
			}
			DateTime? dateTime = value2 as DateTime?;
			if (dateTime.HasValue)
			{
				xmlWriter.WriteString(dateTime.Value.ToUniversalTime().ToString("u", DateTimeFormatInfo.InvariantInfo));
			}
			else
			{
				bool? flag4;
				bool? flag3 = (flag4 = value2 as bool?);
				if (flag3.HasValue)
				{
					xmlWriter.WriteString(XmlConvert.ToString(flag4.Value));
				}
				else if (!(value2 is long) && !(value2 is int) && !(value2 is short) && !(value2 is byte) && !(value2 is bool) && !(value2 is double) && !(value2 is DateTime) && !(value2 is decimal) && !(value2 is float) && !(value2 is string) && !(value2 is Enum) && !(value2 is Guid) && !(value2 is char))
				{
					if (value2 is ushort || value2 is uint || value2 is ulong || value2 is sbyte)
					{
						xmlWriter.WriteValue(value2);
					}
					else
					{
						value2 = SqlVariantFormatter.ToSqlVariant(value2);
						string text2 = Convert.ToBase64String((byte[])value2);
						xmlWriter.WriteString(text2);
					}
				}
				else if (value2 is Enum || value2 is char || value2 is Guid)
				{
					xmlWriter.WriteString(value2.ToString());
				}
				else
				{
					xmlWriter.WriteValue(value2);
				}
			}
			xmlWriter.WriteEndElement();
		}
		if (flag2)
		{
			xmlWriter.WriteEndElement();
		}
	}

	private void WriteXmlLocalizedNamesSliced(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, DbSessionWrapper dbSessionWrapper, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		bool flag = false;
		foreach (string allSlice in GetAllSlices(metadataObjectStruct.Id, dbSessionWrapper))
		{
			IDictionary<uint, LocalizedNameStruct> dictionary = new Dictionary<uint, LocalizedNameStruct>();
			LocalizedNameStruct[] allLocalizedNames = GetAllLocalizedNames(metadataObjectStruct, allSlice, merged: false, dbSessionWrapper);
			foreach (LocalizedNameStruct localizedNameStruct in allLocalizedNames)
			{
				dictionary[localizedNameStruct.LCID] = localizedNameStruct;
			}
			if ((!dictionary.ContainsKey(0u) || dictionary.Count <= 1) && (dictionary.ContainsKey(0u) || dictionary.Count <= 0))
			{
				continue;
			}
			if (!flag)
			{
				xmlWriter.WriteStartElement("LocalizedDisplayNames", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
				flag = true;
			}
			foreach (LocalizedNameStruct value in dictionary.Values)
			{
				if (value.LCID != 0)
				{
					xmlWriter.WriteStartElement("LocalizedDisplayName");
					xmlWriter.WriteAttributeString("LCID", value.LCID.ToString(NumberFormatInfo.InvariantInfo));
					if (allSlice != null)
					{
						xmlWriter.WriteAttributeString("Slice", allSlice);
					}
					xmlWriter.WriteString(value.Value);
					xmlWriter.WriteEndElement();
				}
			}
		}
		if (flag)
		{
			xmlWriter.WriteEndElement();
		}
	}

	private void WriteXmlLocalizedNamesUnsliced(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, string settingId, bool merge, DbSessionWrapper dbSessionWrapper, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		IDictionary<uint, LocalizedNameStruct> dictionary = new Dictionary<uint, LocalizedNameStruct>();
		LocalizedNameStruct[] allLocalizedNames = GetAllLocalizedNames(metadataObjectStruct, settingId, merge, dbSessionWrapper);
		foreach (LocalizedNameStruct localizedNameStruct in allLocalizedNames)
		{
			dictionary[localizedNameStruct.LCID] = localizedNameStruct;
		}
		if ((!dictionary.ContainsKey(0u) || dictionary.Count <= 1) && (dictionary.ContainsKey(0u) || dictionary.Count <= 0))
		{
			return;
		}
		xmlWriter.WriteStartElement("LocalizedDisplayNames", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
		foreach (LocalizedNameStruct value in dictionary.Values)
		{
			if (value.LCID != 0)
			{
				xmlWriter.WriteStartElement("LocalizedDisplayName");
				xmlWriter.WriteAttributeString("LCID", value.LCID.ToString(NumberFormatInfo.InvariantInfo));
				xmlWriter.WriteString(value.Value);
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
	}

	protected virtual void WriteXmlLocalizedNames(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, string settingId, bool merge, DbSessionWrapper dbSessionWrapper, bool sliced, PackageContents packageContents)
	{
		if (sliced)
		{
			WriteXmlLocalizedNamesSliced(metadataObjectStruct, xmlWriter, dbSessionWrapper, packageContents);
		}
		else
		{
			WriteXmlLocalizedNamesUnsliced(metadataObjectStruct, xmlWriter, settingId, merge, dbSessionWrapper, packageContents);
		}
	}

	public virtual void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		xmlWriter.WriteAttributeString("Name", metadataObjectStruct.Name);
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			LocalizedNameStruct[] allLocalizedNames = GetAllLocalizedNames(metadataObjectStruct, null, merged: false, dbSessionWrapper);
			string text = null;
			LocalizedNameStruct[] array = allLocalizedNames;
			foreach (LocalizedNameStruct localizedNameStruct in array)
			{
				if (localizedNameStruct.LCID == 0)
				{
					text = localizedNameStruct.Value;
				}
			}
			if (text != null && !text.Equals(metadataObjectStruct.DefaultDisplayName))
			{
				xmlWriter.WriteAttributeString("DefaultDisplayName", text);
			}
			if (!metadataObjectStruct.IsCached)
			{
				xmlWriter.WriteAttributeString("IsCached", XmlConvert.ToString(metadataObjectStruct.IsCached));
			}
		}
		if ((packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames)
		{
			WriteXmlLocalizedNames(metadataObjectStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
		}
		if ((packageContents & PackageContents.Properties) == PackageContents.Properties)
		{
			WriteXmlProperties(metadataObjectStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
		}
	}

	protected internal virtual T[] CreateTStructs<T>(DbSessionWrapper dbSessionWrapper, IDbCommand cmd, bool withCount, Guid partitionIdToCheck) where T : MetadataObjectStruct
	{
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(cmd);
		T[] array = null;
		if (withCount)
		{
			dataReader.Read();
			array = new T[(int)dataReader[0]];
			dataReader.NextResult();
			FillTStructs(array, partitionIdToCheck, dataReader);
		}
		else
		{
			IList<T> list = FillTList<T>(partitionIdToCheck, dataReader);
			array = new T[list.Count];
			list.CopyTo(array, 0);
		}
		return array;
	}

	private void FillTStructs<T>(T[] arrayToFill, Guid partitionIdToCheck, IDataReader reader) where T : MetadataObjectStruct
	{
		int num = 0;
		while (reader.Read())
		{
			if (partitionIdToCheck.Equals(reader["PartitionId"]))
			{
				arrayToFill[num] = (T)CreateStruct();
				FillStruct(arrayToFill[num], reader);
			}
			num++;
		}
	}

	private IList<T> FillTList<T>(Guid partitionIdToCheck, IDataReader reader) where T : MetadataObjectStruct
	{
		IList<T> list = new List<T>();
		int num = 0;
		while (reader.Read())
		{
			list.Add((T)CreateStruct());
			FillStruct(list[num], reader);
			num++;
		}
		return list;
	}

	protected internal abstract MetadataObjectStruct CreateStruct();

	protected internal virtual void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		metadataObjectStruct.Id = Convert.ToUInt32((int)reader["Id"]);
		metadataObjectStruct.Name = (string)reader["Name"];
		metadataObjectStruct.IsCached = (bool)reader["IsCached"];
		metadataObjectStruct.ObjectVersion = (int)reader["Version"];
		metadataObjectStruct.PartitionId = (Guid)reader["PartitionId"];
	}

	protected LobSystemStruct GetLobSystemStructForParameterStruct(ParameterStruct parameterStruct, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemForParameterId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, parameterStruct.Id, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, parameterStruct.PartitionId, cmd);
		LobSystemStruct[] array = LobSystemAccessor.Value.CreateTStructs<LobSystemStruct>(dbSessionWrapper, cmd, withCount: false, parameterStruct.PartitionId);
		return array[0];
	}

	protected LobSystemStruct GetLobSystemStructForTypeDescriptorStruct(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemForTypeDescriptorId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, typeDescriptorStruct.Id, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, typeDescriptorStruct.PartitionId, cmd);
		LobSystemStruct[] array = LobSystemAccessor.Value.CreateTStructs<LobSystemStruct>(dbSessionWrapper, cmd, withCount: false, typeDescriptorStruct.PartitionId);
		return array[0];
	}

	protected internal void InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector lines, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (dbSessionWrapper.ServiceDatabase == null)
		{
			dbSessionWrapper = dbSessionWrapper.ServiceApplication.GetCachingDatabaseSessionWrapper();
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_BumpCacheInvalidationCounters", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@CacheLines", DbType.Int64, lines, dbCommand);
		long num = DateTime.Now.Ticks & 0xFFFFFFFFFFFF000L;
		int num2 = randomGenerator.Next(4094);
		DbObjectFactory.Value.CreateProviderDataParameter("@LastModified", DbType.Int64, num | (uint)num2, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class EntityAccessor : DataClassAccessor
{
	private static EntityAccessor value;

	private static object syncRoot = new object();

	public new static EntityAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new EntityAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IEntity);

	protected EntityAccessor()
	{
	}

	public EntityStruct GetEntityWithNameAndNamespace(string @namespace, string name, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (@namespace == null)
		{
			throw new ArgumentNullException("wildcardedNamespace");
		}
		if (name == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		if (name != null && name.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		if (@namespace != null && @namespace.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		ULS.SendTraceTag(962999649u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntityWithNameAndNamespace for Name '{0}' and Namespace '{1}'", name, @namespace);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntityWithNameAndNamespace", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Namespace", DbType.String, @namespace, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		EntityStruct[] array = CreateTStructs<EntityStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
		if (array.Length == 0)
		{
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNameSpaceAndNameNotFound"), new object[2] { @namespace, name }));
		}
		return array[0];
	}

	public EntityStruct GetEntityWithNameAndNamespaceAndVersion(string @namespace, string name, Version version, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (@namespace == null)
		{
			throw new ArgumentNullException("wildcardedNamespace");
		}
		if (name == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		if (name != null && name.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		if (@namespace != null && @namespace.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		if (version == null)
		{
			throw new ArgumentNullException("version");
		}
		ULS.SendTraceTag(962999650u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntityWithNameAndNamespaceAndVersion for Name '{0}' and Namespace '{1}' and Version '{2}'", name, @namespace, version.ToString());
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntityWithNameAndNamespaceAndVersion", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Namespace", DbType.String, @namespace, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@MajorVersion", DbType.Int32, version.Major, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@MinorVersion", DbType.Int32, version.Minor, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@BuildVersion", DbType.Int32, version.Build, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@RevisionVersion", DbType.Int32, version.Revision, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		EntityStruct[] array = CreateTStructs<EntityStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
		if (array.Length == 0)
		{
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNotFoundError"), new object[3]
			{
				@namespace,
				name,
				version.ToString()
			}));
		}
		return array[0];
	}

	public EntityStruct[] GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (lobSystemId == 0)
		{
			throw new ArgumentOutOfRangeException("lobSystemId");
		}
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesForSystemWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<EntityStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public EntityStruct[] GetEntitiesLikeNameAndNamespace(string wildcardedNamespace, string wildcardedName, int callerCultureLcid, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (wildcardedNamespace == null)
		{
			throw new ArgumentNullException("wildcardedNamespace");
		}
		if (wildcardedName == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		if (wildcardedName != null && wildcardedName.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		if (wildcardedNamespace != null && wildcardedNamespace.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		ULS.SendTraceTag(962999651u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntitiesByNameAndNamespace for Name '{0}' and Namespace '{1}'", wildcardedName, wildcardedNamespace);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesLikeNameAndNamespace", dbSessionWrapper);
		string text = Util.FixupWildcardedString(wildcardedName, DbObjectFactory.Value.WildcardCharacter, DbObjectFactory.Value.WildcardEscapeSequence).ToUpper(MetadataObjectConstants.MetadataObjectNameCultureInfo);
		DbObjectFactory.Value.CreateProviderDataParameter("@WildcardedName", DbType.String, text, cmd);
		string text2 = Util.FixupWildcardedString(wildcardedNamespace, DbObjectFactory.Value.WildcardCharacter, DbObjectFactory.Value.WildcardEscapeSequence).ToUpper(MetadataObjectConstants.MetadataObjectNameCultureInfo);
		DbObjectFactory.Value.CreateProviderDataParameter("@WildcardedNamespace", DbType.String, text2, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, callerCultureLcid, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<EntityStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public EntityStruct[] GetEntitiesReferencedByModelId(uint metadataObjectId, EntityConstants.EntitiesInModelQuery mode, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectId == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectId");
		}
		ULS.SendTraceTag(962999652u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntitiesReferencedByModelId for Entity with Id {0}", metadataObjectId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesReferencedByModelId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Mode", DbType.Byte, mode, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<EntityStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
	}

	public EntityStruct[] GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (associationId == 0)
		{
			throw new ArgumentOutOfRangeException("associationId");
		}
		ULS.SendTraceTag(962999653u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntitiesForAssociationAndRole for Association with Id {0} and Role {1}", associationId, role);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesForAssociationAndRoleWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@AssociationId", DbType.Int32, associationId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityRole", DbType.Boolean, role, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<EntityStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
	}

	public void SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		if (actionName == null)
		{
			throw new ArgumentNullException("actionName");
		}
		ULS.SendTraceTag(962999654u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling SetDefaultActionForEntity for Entity with Id " + entityStruct.Id);
		if (!GetAccessControlList(entityStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226417u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(GetAccessControlList(entityStruct, dbSessionWrapper), (MemberInfo)MetadataObjectType, entityStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, entityStruct.Name, ExceptionHelper.Instance);
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetDefaultAction", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActionName", DbType.String, actionName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		IDbDataParameter dbDataParameter = DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)dbDataParameter.Value;
		if (num == -2)
		{
			throw new MetadataObjectNotFoundException(ActionAccessor.Value.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { entityStruct.Id.ToString(CultureInfo.CurrentCulture) }));
		}
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.EntityObjectCache, entityStruct.PartitionId, dbSessionWrapper);
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint entityId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<EntityStruct>(entityId, performErrorCheck, partitionId, "proc_ar_GetEntityById", dbSessionWrapper);
	}

	public void GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (associationId == 0)
		{
			throw new ArgumentOutOfRangeException("associationId");
		}
		ULS.SendTraceTag(1668312118u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntityNamesForAssociationAndRole for Association with Id {0} and Role {1}", associationId, role);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntityNamesForAssociationAndRole", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@AssociationId", DbType.Int32, associationId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityRole", DbType.Boolean, role, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
		{
			while (dataReader.Read())
			{
				list.Add((string)dataReader["Namespace"]);
				list2.Add((string)dataReader["Name"]);
			}
		}
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -2)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[1] { associationId }), null, "Id=" + associationId);
		}
		namespaces = list.ToArray();
		names = list2.ToArray();
	}

	public ActivationErrorRecordStruct[] BulkSwitchActiveOrValidate(ref EntityStruct[] entityStructs, bool validate, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		if (entityStructs == null)
		{
			throw new ArgumentNullException("entityStructs");
		}
		if (entityStructs.Length <= 0)
		{
			throw new ArgumentOutOfRangeException("entityStructs");
		}
		if (modelStruct != null && !modelStruct.PartitionId.Equals(entityStructs[0].PartitionId))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_BadModel"), "modelStruct");
		}
		if (!validate)
		{
			EntityStruct[] array = entityStructs;
			foreach (EntityStruct entityStruct in array)
			{
				AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = entityStruct.Accessor as AccessControlledMetadataObjectAccessor;
				if (!accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
				{
					ULS.SendTraceTag(1731226418u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper), (MemberInfo)accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name));
					throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name, ExceptionHelper.Instance);
				}
				EntityStruct[] entitiesLikeNameAndNamespace = GetEntitiesLikeNameAndNamespace(Util.EscapeWildcards(entityStruct.Namespace), Util.EscapeWildcards(entityStruct.Name), CultureInfo.CurrentCulture.LCID, activeOnly: true, entityStruct.PartitionId, dbSessionWrapper);
				if (entitiesLikeNameAndNamespace.Length > 0 && !accessControlledMetadataObjectAccessor.GetAccessControlList(entitiesLikeNameAndNamespace[0], dbSessionWrapper).AccessCheck((BdcRights)2))
				{
					ULS.SendTraceTag(1731226419u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(entitiesLikeNameAndNamespace[0], dbSessionWrapper), (MemberInfo)accessControlledMetadataObjectAccessor.MetadataObjectType, entitiesLikeNameAndNamespace[0].Name));
					throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, entitiesLikeNameAndNamespace[0].Name, ExceptionHelper.Instance);
				}
			}
		}
		return BulkSwitchActiveOrValidateInternal(ref entityStructs, validate, modelStruct, dbSessionWrapper);
	}

	internal ActivationErrorRecordStruct[] BulkSwitchActiveOrValidateInternal(ref EntityStruct[] entityStructs, bool validate, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStructs == null)
		{
			throw new ArgumentNullException("entityStructs");
		}
		if (entityStructs.Length <= 0)
		{
			throw new ArgumentOutOfRangeException("entityStructs");
		}
		if (modelStruct != null && !modelStruct.PartitionId.Equals(entityStructs[0].PartitionId))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_BadModel"), "modelStruct");
		}
		StringBuilder stringBuilder = new StringBuilder();
		EntityStruct[] array = entityStructs;
		foreach (EntityStruct entityStruct in array)
		{
			stringBuilder.Append(entityStruct.Id.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append('-');
			stringBuilder.Append(entityStruct.ObjectVersion.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(',');
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_BulkSwitchActive", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityIdList", DbType.AnsiString, stringBuilder.ToString(), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@UniqueSessionId", DbType.Guid, Guid.NewGuid(), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, entityStructs[0].PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Mode", DbType.Boolean, validate, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ModelId", DbType.Int32, (modelStruct != null) ? ((object)modelStruct.Id) : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorEntityId", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@UpdatedEntityIdList", DbType.AnsiString, DBNull.Value, ParameterDirection.Output, dbCommand).Size = 8000;
		List<ActivationErrorRecordStruct> list = new List<ActivationErrorRecordStruct>(5);
		using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
		{
			while (dataReader.Read())
			{
				list.Add(new ActivationErrorRecordStruct(dataReader));
			}
		}
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -999:
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_NonEntitySpecific"));
		default:
		{
			int num2 = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorEntityId"]).Value;
			EntityStruct entityStruct2 = null;
			EntityStruct[] array2 = entityStructs;
			foreach (EntityStruct entityStruct3 in array2)
			{
				if (entityStruct3.Id == num2)
				{
					entityStruct2 = entityStruct3;
					break;
				}
			}
			HandleActivationErrors(entityStruct2, num);
			break;
		}
		case 0:
			break;
		}
		if (!validate)
		{
			string text = (string)((IDbDataParameter)dbCommand.Parameters["@UpdatedEntityIdList"]).Value;
			int num3 = 0;
			string[] array3 = text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array3)
			{
				string[] array4 = text2.Split('-');
				entityStructs[num3].Active = true;
				entityStructs[num3].ObjectVersion = int.Parse(array4[1], CultureInfo.InvariantCulture);
				num3++;
			}
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, entityStructs[0].PartitionId, dbSessionWrapper);
		}
		return list.ToArray();
	}

	public virtual EntityStruct Activate(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = entityStruct.Accessor as AccessControlledMetadataObjectAccessor;
		if (!accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226420u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper), (MemberInfo)accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name));
			throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name, ExceptionHelper.Instance);
		}
		int num = ActivateInternal(entityStruct, dbSessionWrapper);
		if (num != 0)
		{
			HandleActivationErrors(entityStruct, num);
		}
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, entityStruct.PartitionId, dbSessionWrapper);
		return entityStruct;
	}

	internal static int ActivateInternal(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_ActivateEntity", dbSessionWrapper);
		SetupActivationSprocParameters(entityStruct, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		entityStruct.ObjectVersion = (int)((IDbDataParameter)dbCommand.Parameters["@Version"]).Value;
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == 0)
		{
			entityStruct.Active = true;
		}
		return num;
	}

	public virtual EntityStruct Deactivate(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = entityStruct.Accessor as AccessControlledMetadataObjectAccessor;
		if (!accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226421u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper), (MemberInfo)accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name));
			throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name, ExceptionHelper.Instance);
		}
		int num = DeactivateInternal(entityStruct, dbSessionWrapper);
		if (num != 0)
		{
			HandleActivationErrors(entityStruct, num);
		}
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, entityStruct.PartitionId, dbSessionWrapper);
		return entityStruct;
	}

	internal static int DeactivateInternal(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeactivateEntity", dbSessionWrapper);
		SetupActivationSprocParameters(entityStruct, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		entityStruct.ObjectVersion = (int)((IDbDataParameter)dbCommand.Parameters["@Version"]).Value;
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == 0)
		{
			entityStruct.Active = false;
		}
		return num;
	}

	private static void SetupActivationSprocParameters(EntityStruct entityStruct, IDbCommand cmd)
	{
		DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, entityStruct.Name, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Namespace", DbType.String, entityStruct.Namespace, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, entityStruct.PartitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@MajorVersion", DbType.Int32, entityStruct.Version.Major, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@MinorVersion", DbType.Int32, entityStruct.Version.Minor, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@BuildVersion", DbType.Int32, entityStruct.Version.Build, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@RevisionVersion", DbType.Int32, entityStruct.Version.Revision, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@UniqueSessionId", DbType.Guid, Guid.NewGuid(), cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, entityStruct.ObjectVersion, ParameterDirection.InputOutput, cmd);
	}

	protected void HandleActivationErrors(EntityStruct entityStruct, int errorCode)
	{
		switch (errorCode)
		{
		case -2:
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByNameAndNamespace"), new object[2] { entityStruct.Name, entityStruct.Namespace }));
		case -999:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_Generic"), new object[3]
			{
				entityStruct.Name,
				entityStruct.Namespace,
				entityStruct.Version.ToString()
			}));
		case -1009:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_AlreadyActive"), new object[3]
			{
				entityStruct.Name,
				entityStruct.Namespace,
				entityStruct.Version.ToString()
			}));
		case -1010:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_AlreadyInactive"), new object[3]
			{
				entityStruct.Name,
				entityStruct.Namespace,
				entityStruct.Version.ToString()
			}));
		case -6:
			throw new ConcurrentModificationException(entityStruct.Id, MetadataObjectType);
		case -1002:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_ActiveEntityAlreadyExists"), new object[3]
			{
				entityStruct.Name,
				entityStruct.Namespace,
				entityStruct.Version.ToString()
			}));
		case -1006:
		case -1001:
		case -1000:
			throw new InvalidProgramException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SwitchActiveUnexpectedError"), new object[1] { errorCode }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { errorCode }), MetadataObjectType);
		}
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
	{
		throw new InvalidProgramException();
	}

	public virtual EntityStruct Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		CheckCreateAccess(lobSystemStruct, dbSessionWrapper);
		EntityStruct result = CreateInternal(rawValues, lobSystemStruct, modelStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private EntityStruct CreateInternal(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (string.IsNullOrEmpty(rawValues.Namespace))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_BadNamespace"), new object[1] { "Entity" }), "namespace");
		}
		if (rawValues.Namespace.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_NamespaceTooLong"), new object[1] { "Entity" }), "namespace");
		}
		if (rawValues.Version == null)
		{
			throw new ArgumentNullException("rawValues.Version");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateEntity", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@Namespace", DbType.String, rawValues.Namespace, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ModelId", DbType.Int32, (modelStruct != null) ? ((object)modelStruct.Id) : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@EstimatedInstanceCount", DbType.Int32, rawValues.EstimatedInstanceCount, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@CacheUsage", DbType.Byte, rawValues.CacheUsage, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MajorVersion", DbType.Int32, rawValues.Version.Major, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MinorVersion", DbType.Int32, rawValues.Version.Minor, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@BuildVersion", DbType.Int32, rawValues.Version.Build, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@RevisionVersion", DbType.Int32, rawValues.Version.Revision, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (EntityStruct)PostCreate(dbCommand, 500, rawValues, lobSystemStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		EntityStruct entityStruct = metadataObjectStruct as EntityStruct;
		base.Update((MetadataObjectStruct)entityStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateEntityById", dbSessionWrapper);
		UpdateCommon(dbCommand, entityStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@Namespace", DbType.String, entityStruct.Namespace, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, entityStruct.LobSystemId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@EstimatedInstanceCount", DbType.Int32, entityStruct.EstimatedInstanceCount, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@CacheUsage", DbType.Byte, entityStruct.CacheUsage, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MajorVersion", DbType.Int32, entityStruct.Version.Major, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MinorVersion", DbType.Int32, entityStruct.Version.Minor, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@BuildVersion", DbType.Int32, entityStruct.Version.Build, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@RevisionVersion", DbType.Int32, entityStruct.Version.Revision, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -1007)
		{
			EntityStruct entityStruct2 = (EntityStruct)Value.GetMetadataObjectById(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityUpdate_NameChangeCollidesWithUnboundEntity"), entityStruct2.Name, entityStruct2.Namespace, entityStruct.Name, entityStruct.Namespace));
		}
		PostUpdate(dbCommand, 500, entityStruct, "LobSystem", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.EntityObjectCache, entityStruct.PartitionId, dbSessionWrapper);
		return entityStruct;
	}

	public void DeleteNoCascade(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		Delete(entityStruct, dbSessionWrapper, cascade: false);
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		EntityStruct entityStruct = metadataObjectStruct as EntityStruct;
		Delete(entityStruct, dbSessionWrapper, cascade: true);
	}

	private void Delete(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper, bool cascade)
	{
		base.Delete((MetadataObjectStruct)entityStruct, dbSessionWrapper);
		DeleteInternal(entityStruct, dbSessionWrapper, cascade);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.ActionObjectCache | MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, entityStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		DeleteInternal(entityStruct, dbSessionWrapper, cascade: true);
	}

	internal void DeleteInternal(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper, bool cascade)
	{
		//IL_01a7: Expected O, but got Unknown
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		if (entityStruct.Active)
		{
			entityStruct = Deactivate(entityStruct, dbSessionWrapper);
		}
		ActionStruct[] actionsForEntity = ActionAccessor.Value.GetActionsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		foreach (ActionStruct actionStruct in actionsForEntity)
		{
			ActionAccessor.Value.DeleteInternal(actionStruct, dbSessionWrapper);
		}
		MethodStruct[] methodsForDataClass = MethodAccessor.Value.GetMethodsForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		foreach (MethodStruct metadataObject in methodsForDataClass)
		{
			MethodAccessor.Value.Delete(metadataObject, dbSessionWrapper);
		}
		IdentifierStruct[] identifiersForEntity = IdentifierAccessor.Value.GetIdentifiersForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		foreach (IdentifierStruct identifierStruct in identifiersForEntity)
		{
			IdentifierAccessor.Value.DeleteInternal((IdentifierStruct)IdentifierAccessor.Value.GetMetadataObjectById(identifierStruct.Id, identifierStruct.PartitionId, dbSessionWrapper), allowDeleteOnActiveEntity: true, dbSessionWrapper);
		}
		AssociationGroupStruct[] associationGroupsForEntity = AssociationGroupAccessor.Value.GetAssociationGroupsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		foreach (AssociationGroupStruct associationGroupStruct in associationGroupsForEntity)
		{
			AssociationGroupAccessor.Value.DeleteInternal(associationGroupStruct, dbSessionWrapper);
		}
		uint lobSystemId = entityStruct.LobSystemId;
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteEntityById", dbSessionWrapper);
		DeleteCommon(dbCommand, entityStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, entityStruct, dbSessionWrapper);
		if (cascade && LobSystemAccessor.Value.GetEntityCount(lobSystemId, entityStruct.PartitionId, dbSessionWrapper) == 0)
		{
			MetadataObjectStruct metadataObjectById = LobSystemAccessor.Value.GetMetadataObjectById(lobSystemId, entityStruct.PartitionId, dbSessionWrapper);
			try
			{
				LobSystemAccessor.Value.Delete(metadataObjectById, dbSessionWrapper);
			}
			catch (AccessDeniedException ex)
			{
				AccessDeniedException ex2 = ex;
				ULS.SendTraceTag(1702115637u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Did not have permissions to delete LobSystem named {0} with Id {1}. Error text was: {2}", metadataObjectById, lobSystemId, ((object)ex2).ToString());
			}
		}
	}

	public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct metadataObjectStruct = EntityParser.MergeXml(xmlReader, parseContext, (string @namespace, string name, Version version) => GetEntityWithNameAndNamespaceAndVersion(@namespace, name, version, lobSystemStruct.PartitionId, dbSessionWrapper), delegate(EntityStruct entityStruct)
		{
			ReadResources(entityStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		}, (EntityStruct entityStruct) => (IdentifierStruct)IdentifierAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, entityStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (EntityStruct entityStruct) => (MethodStruct)MethodAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, entityStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (EntityStruct entityStruct) => (AssociationGroupStruct)AssociationGroupAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, entityStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (EntityStruct entityStruct) => (ActionStruct)ActionAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, entityStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), packageContents);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

	public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		CheckCreateAccess(lobSystemStruct, dbSessionWrapper);
		EntityStruct entityStruct = ReadXmlInternal(xmlReader, parseContext, packageContents, lobSystemStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced) as EntityStruct;
		if (entityStruct != null)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, entityStruct.PartitionId, dbSessionWrapper);
		}
		return entityStruct;
	}

	internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		return EntityParser.ReadXml(xmlReader, parseContext, (string @namespace, string name, string displayName, bool isCached, Version version, uint estimatedInstanceCount, CacheUsage cacheUsage) => CreateEntityWrapper(new EntityStruct(0u, name, isCached, 0, lobSystemStruct.PartitionId, @namespace, estimatedInstanceCount, cacheUsage, null, version, active: false, lobSystemStruct.Id, 0u), displayName, lobSystemStruct as LobSystemStruct, dbSessionWrapper, parseContext), delegate(EntityStruct entityStruct)
		{
			ReadResources(entityStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		}, (EntityStruct entityStruct) => (IdentifierStruct)IdentifierAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (EntityStruct entityStruct) => (MethodStruct)MethodAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (EntityStruct entityStruct) => (AssociationGroupStruct)AssociationGroupAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (EntityStruct entityStruct) => (ActionStruct)ActionAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), packageContents);
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		EntityStruct entityStruct = metadataObjectStruct as EntityStruct;
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		xmlWriter.WriteStartElement("Entity", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
		xmlWriter.WriteAttributeString("Namespace", entityStruct.Namespace);
		xmlWriter.WriteAttributeString("Version", entityStruct.Version.ToString());
		if ((int)entityStruct.CacheUsage != 0)
		{
			xmlWriter.WriteAttributeString("DefaultOperationMode", ((object)entityStruct.CacheUsage).ToString());
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("EstimatedInstanceCount", entityStruct.EstimatedInstanceCount.ToString(NumberFormatInfo.InvariantInfo));
		}
		base.WriteXml((MetadataObjectStruct)entityStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		IdentifierStruct[] identifiersForEntity = IdentifierAccessor.Value.GetIdentifiersForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		if (identifiersForEntity.Length > 0)
		{
			xmlWriter.WriteStartElement("Identifiers");
			IdentifierStruct[] array = identifiersForEntity;
			foreach (IdentifierStruct metadataObjectStruct2 in array)
			{
				IdentifierAccessor.Value.WriteXml(metadataObjectStruct2, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		MethodStruct[] methodsForDataClass = MethodAccessor.Value.GetMethodsForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		if (methodsForDataClass.Length > 0)
		{
			xmlWriter.WriteStartElement("Methods");
			MethodStruct[] array2 = methodsForDataClass;
			foreach (MethodStruct metadataObjectStruct3 in array2)
			{
				MethodAccessor.Value.WriteXml(metadataObjectStruct3, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		AssociationGroupStruct[] associationGroupsForEntity = AssociationGroupAccessor.Value.GetAssociationGroupsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		if (associationGroupsForEntity.Length > 0)
		{
			xmlWriter.WriteStartElement("AssociationGroups");
			AssociationGroupStruct[] array3 = associationGroupsForEntity;
			foreach (AssociationGroupStruct metadataObjectStruct4 in array3)
			{
				AssociationGroupAccessor.Value.WriteXml(metadataObjectStruct4, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		ActionStruct[] actionsForEntity = ActionAccessor.Value.GetActionsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		if (actionsForEntity.Length > 0)
		{
			xmlWriter.WriteStartElement("Actions");
			ActionStruct[] array4 = actionsForEntity;
			foreach (ActionStruct metadataObjectStruct5 in array4)
			{
				ActionAccessor.Value.WriteXml(metadataObjectStruct5, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new EntityStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		base.FillStruct(metadataObjectStruct, reader);
		EntityStruct entityStruct = metadataObjectStruct as EntityStruct;
		entityStruct.EstimatedInstanceCount = Convert.ToUInt32((int)reader["EstimatedInstanceCount"]);
		entityStruct.CacheUsage = (CacheUsage)Enum.ToObject(typeof(CacheUsage), (int)reader["CacheUsage"]);
	}

	private EntityStruct CreateEntityWrapper(EntityStruct rawValues, string displayName, LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper, ParseContext parseContext)
	{
		try
		{
			EntityStruct entityStruct = CreateInternal(rawValues, lobSystemStruct, null, dbSessionWrapper);
			SaveLocalizedNameInternal(entityStruct, 0u, (displayName != null) ? displayName : string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[2] { rawValues.Namespace, rawValues.Name }), null, dbSessionWrapper);
			parseContext.AddEntityStruct(entityStruct);
			return entityStruct;
		}
		catch (DuplicateMetadataObjectException)
		{
			EntityStruct entityWithNameAndNamespaceAndVersion = GetEntityWithNameAndNamespaceAndVersion(rawValues.Namespace, rawValues.Name, rawValues.Version, rawValues.PartitionId, dbSessionWrapper);
			LobSystemStruct lobSystemStruct2 = (LobSystemStruct)LobSystemAccessor.Value.GetMetadataObjectById(entityWithNameAndNamespaceAndVersion.LobSystemId, entityWithNameAndNamespaceAndVersion.PartitionId, dbSessionWrapper);
			if (lobSystemStruct2.Name.Equals(lobSystemStruct.Name))
			{
				parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_EntityAlreadyExists"), new object[3] { rawValues.Namespace, rawValues.Name, rawValues.Version }));
				parseContext.AddEntityStruct(entityWithNameAndNamespaceAndVersion);
				return null;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_EntityAlreadyExistsInDifferentLobSystem"), lobSystemStruct2.Name, rawValues.Namespace, rawValues.Name, rawValues.Version, lobSystemStruct.Name), parseContext);
		}
	}
}

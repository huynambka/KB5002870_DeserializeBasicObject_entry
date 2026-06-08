using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003882 RID: 14466
	internal class EntityAccessor : DataClassAccessor
	{
		// Token: 0x06021738 RID: 137016 RVA: 0x00BA33D7 File Offset: 0x00BA15D7
		protected EntityAccessor()
		{
		}

		// Token: 0x1700A88A RID: 43146
		// (get) Token: 0x06021739 RID: 137017 RVA: 0x00BA33E0 File Offset: 0x00BA15E0
		public new static EntityAccessor Value
		{
			get
			{
				if (EntityAccessor.value == null)
				{
					lock (EntityAccessor.syncRoot)
					{
						if (EntityAccessor.value == null)
						{
							EntityAccessor.value = new EntityAccessor();
						}
					}
				}
				return EntityAccessor.value;
			}
		}

		// Token: 0x0602173A RID: 137018 RVA: 0x00BA3438 File Offset: 0x00BA1638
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
			ULS.SendTraceTag(962999649U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntityWithNameAndNamespace for Name '{0}' and Namespace '{1}'", new object[] { name, @namespace });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntityWithNameAndNamespace", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Namespace", DbType.String, @namespace, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			EntityStruct[] array = this.CreateTStructs<EntityStruct>(dbSessionWrapper, dbCommand, false, partitionId);
			if (array.Length == 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNameSpaceAndNameNotFound"), new object[] { @namespace, name }));
			}
			return array[0];
		}

		// Token: 0x0602173B RID: 137019 RVA: 0x00BA3570 File Offset: 0x00BA1770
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
			ULS.SendTraceTag(962999650U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntityWithNameAndNamespaceAndVersion for Name '{0}' and Namespace '{1}' and Version '{2}'", new object[]
			{
				name,
				@namespace,
				version.ToString()
			});
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntityWithNameAndNamespaceAndVersion", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Namespace", DbType.String, @namespace, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MajorVersion", DbType.Int32, version.Major, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MinorVersion", DbType.Int32, version.Minor, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@BuildVersion", DbType.Int32, version.Build, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@RevisionVersion", DbType.Int32, version.Revision, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			EntityStruct[] array = this.CreateTStructs<EntityStruct>(dbSessionWrapper, dbCommand, false, partitionId);
			if (array.Length == 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNotFoundError"), new object[]
				{
					@namespace,
					name,
					version.ToString()
				}));
			}
			return array[0];
		}

		// Token: 0x0602173C RID: 137020 RVA: 0x00BA3748 File Offset: 0x00BA1948
		public EntityStruct[] GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemId == 0U)
			{
				throw new ArgumentOutOfRangeException("lobSystemId");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesForSystemWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<EntityStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x0602173D RID: 137021 RVA: 0x00BA37CC File Offset: 0x00BA19CC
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
			ULS.SendTraceTag(962999651U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntitiesByNameAndNamespace for Name '{0}' and Namespace '{1}'", new object[] { wildcardedName, wildcardedNamespace });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesLikeNameAndNamespace", dbSessionWrapper);
			string text = Microsoft.SharePoint.BusinessData.Infrastructure.Util.FixupWildcardedString(wildcardedName, DbObjectFactory.Value.WildcardCharacter, DbObjectFactory.Value.WildcardEscapeSequence).ToUpper(MetadataObjectConstants.MetadataObjectNameCultureInfo);
			DbObjectFactory.Value.CreateProviderDataParameter("@WildcardedName", DbType.String, text, dbCommand);
			string text2 = Microsoft.SharePoint.BusinessData.Infrastructure.Util.FixupWildcardedString(wildcardedNamespace, DbObjectFactory.Value.WildcardCharacter, DbObjectFactory.Value.WildcardEscapeSequence).ToUpper(MetadataObjectConstants.MetadataObjectNameCultureInfo);
			DbObjectFactory.Value.CreateProviderDataParameter("@WildcardedNamespace", DbType.String, text2, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, callerCultureLcid, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<EntityStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x0602173E RID: 137022 RVA: 0x00BA3944 File Offset: 0x00BA1B44
		public EntityStruct[] GetEntitiesReferencedByModelId(uint metadataObjectId, EntityConstants.EntitiesInModelQuery mode, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectId == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectId");
			}
			ULS.SendTraceTag(962999652U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntitiesReferencedByModelId for Entity with Id {0}", new object[] { metadataObjectId });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesReferencedByModelId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Mode", DbType.Byte, mode, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<EntityStruct>(dbSessionWrapper, dbCommand, false, partitionId);
		}

		// Token: 0x0602173F RID: 137023 RVA: 0x00BA3A08 File Offset: 0x00BA1C08
		public EntityStruct[] GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (associationId == 0U)
			{
				throw new ArgumentOutOfRangeException("associationId");
			}
			ULS.SendTraceTag(962999653U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntitiesForAssociationAndRole for Association with Id {0} and Role {1}", new object[] { associationId, role });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetEntitiesForAssociationAndRoleWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@AssociationId", DbType.Int32, associationId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityRole", DbType.Boolean, role, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<EntityStruct>(dbSessionWrapper, dbCommand, false, partitionId);
		}

		// Token: 0x06021740 RID: 137024 RVA: 0x00BA3AD4 File Offset: 0x00BA1CD4
		public void SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (actionName == null)
			{
				throw new ArgumentNullException("actionName");
			}
			ULS.SendTraceTag(962999654U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling SetDefaultActionForEntity for Entity with Id " + entityStruct.Id);
			if (!this.GetAccessControlList(entityStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226417U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(this.GetAccessControlList(entityStruct, dbSessionWrapper), this.MetadataObjectType, entityStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, entityStruct.Name, ExceptionHelper.Instance);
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
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(ActionAccessor.Value.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { entityStruct.Id.ToString(CultureInfo.CurrentCulture) }));
			}
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.EntityObjectCache, entityStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021741 RID: 137025 RVA: 0x00BA3C5E File Offset: 0x00BA1E5E
		public override MetadataObjectStruct GetMetadataObjectById(uint entityId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<EntityStruct>(entityId, performErrorCheck, partitionId, "proc_ar_GetEntityById", dbSessionWrapper);
		}

		// Token: 0x06021742 RID: 137026 RVA: 0x00BA3C70 File Offset: 0x00BA1E70
		public void GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (associationId == 0U)
			{
				throw new ArgumentOutOfRangeException("associationId");
			}
			ULS.SendTraceTag(1668312118U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetEntityNamesForAssociationAndRole for Association with Id {0} and Role {1}", new object[] { associationId, role });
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
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[] { associationId }), null, "Id=" + associationId);
			}
			namespaces = list.ToArray();
			names = list2.ToArray();
		}

		// Token: 0x06021743 RID: 137027 RVA: 0x00BA3E18 File Offset: 0x00BA2018
		public ActivationErrorRecordStruct[] BulkSwitchActiveOrValidate(ref EntityStruct[] entityStructs, bool validate, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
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
			if (!validate)
			{
				foreach (EntityStruct entityStruct in entityStructs)
				{
					AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = entityStruct.Accessor as AccessControlledMetadataObjectAccessor;
					if (!accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
					{
						ULS.SendTraceTag(1731226418U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper), accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name));
						throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name, ExceptionHelper.Instance);
					}
					EntityStruct[] entitiesLikeNameAndNamespace = this.GetEntitiesLikeNameAndNamespace(Microsoft.SharePoint.BusinessData.Infrastructure.Util.EscapeWildcards(entityStruct.Namespace), Microsoft.SharePoint.BusinessData.Infrastructure.Util.EscapeWildcards(entityStruct.Name), CultureInfo.CurrentCulture.LCID, true, entityStruct.PartitionId, dbSessionWrapper);
					if (entitiesLikeNameAndNamespace.Length > 0 && !accessControlledMetadataObjectAccessor.GetAccessControlList(entitiesLikeNameAndNamespace[0], dbSessionWrapper).AccessCheck(BdcRights.Edit))
					{
						ULS.SendTraceTag(1731226419U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(entitiesLikeNameAndNamespace[0], dbSessionWrapper), accessControlledMetadataObjectAccessor.MetadataObjectType, entitiesLikeNameAndNamespace[0].Name));
						throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, entitiesLikeNameAndNamespace[0].Name, ExceptionHelper.Instance);
					}
				}
			}
			return this.BulkSwitchActiveOrValidateInternal(ref entityStructs, validate, modelStruct, dbSessionWrapper);
		}

		// Token: 0x06021744 RID: 137028 RVA: 0x00BA3FA4 File Offset: 0x00BA21A4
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
			foreach (EntityStruct entityStruct in entityStructs)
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
			DbObjectFactory.Value.CreateProviderDataParameter("@ModelId", DbType.Int32, (modelStruct != null) ? modelStruct.Id : DBNull.Value, dbCommand);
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
			if (num != 0)
			{
				if (num == -999)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_NonEntitySpecific"));
				}
				int num2 = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorEntityId"]).Value;
				EntityStruct entityStruct2 = null;
				foreach (EntityStruct entityStruct3 in entityStructs)
				{
					if ((ulong)entityStruct3.Id == (ulong)((long)num2))
					{
						entityStruct2 = entityStruct3;
						break;
					}
				}
				this.HandleActivationErrors(entityStruct2, num);
			}
			if (!validate)
			{
				string text = (string)((IDbDataParameter)dbCommand.Parameters["@UpdatedEntityIdList"]).Value;
				int num3 = 0;
				foreach (string text2 in text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
				{
					string[] array4 = text2.Split(new char[] { '-' });
					entityStructs[num3].Active = true;
					entityStructs[num3].ObjectVersion = int.Parse(array4[1], CultureInfo.InvariantCulture);
					num3++;
				}
				base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, entityStructs[0].PartitionId, dbSessionWrapper);
			}
			return list.ToArray();
		}

		// Token: 0x06021745 RID: 137029 RVA: 0x00BA4318 File Offset: 0x00BA2518
		public virtual EntityStruct Activate(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = entityStruct.Accessor as AccessControlledMetadataObjectAccessor;
			if (!accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226420U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper), accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name));
				throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name, ExceptionHelper.Instance);
			}
			int num = EntityAccessor.ActivateInternal(entityStruct, dbSessionWrapper);
			if (num != 0)
			{
				this.HandleActivationErrors(entityStruct, num);
			}
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, entityStruct.PartitionId, dbSessionWrapper);
			return entityStruct;
		}

		// Token: 0x06021746 RID: 137030 RVA: 0x00BA43BC File Offset: 0x00BA25BC
		internal static int ActivateInternal(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_ActivateEntity", dbSessionWrapper);
			EntityAccessor.SetupActivationSprocParameters(entityStruct, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			entityStruct.ObjectVersion = (int)((IDbDataParameter)dbCommand.Parameters["@Version"]).Value;
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				entityStruct.Active = true;
			}
			return num;
		}

		// Token: 0x06021747 RID: 137031 RVA: 0x00BA4448 File Offset: 0x00BA2648
		public virtual EntityStruct Deactivate(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = entityStruct.Accessor as AccessControlledMetadataObjectAccessor;
			if (!accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226421U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(entityStruct, dbSessionWrapper), accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name));
				throw new AccessDeniedException(accessControlledMetadataObjectAccessor.MetadataObjectType, entityStruct.Name, ExceptionHelper.Instance);
			}
			int num = EntityAccessor.DeactivateInternal(entityStruct, dbSessionWrapper);
			if (num != 0)
			{
				this.HandleActivationErrors(entityStruct, num);
			}
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, entityStruct.PartitionId, dbSessionWrapper);
			return entityStruct;
		}

		// Token: 0x06021748 RID: 137032 RVA: 0x00BA44EC File Offset: 0x00BA26EC
		internal static int DeactivateInternal(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeactivateEntity", dbSessionWrapper);
			EntityAccessor.SetupActivationSprocParameters(entityStruct, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			entityStruct.ObjectVersion = (int)((IDbDataParameter)dbCommand.Parameters["@Version"]).Value;
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				entityStruct.Active = false;
			}
			return num;
		}

		// Token: 0x06021749 RID: 137033 RVA: 0x00BA4578 File Offset: 0x00BA2778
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

		// Token: 0x0602174A RID: 137034 RVA: 0x00BA46B8 File Offset: 0x00BA28B8
		protected void HandleActivationErrors(EntityStruct entityStruct, int errorCode)
		{
			if (errorCode == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByNameAndNamespace"), new object[] { entityStruct.Name, entityStruct.Namespace }));
			}
			if (errorCode == -999)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_Generic"), new object[]
				{
					entityStruct.Name,
					entityStruct.Namespace,
					entityStruct.Version.ToString()
				}));
			}
			if (errorCode == -1009)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_AlreadyActive"), new object[]
				{
					entityStruct.Name,
					entityStruct.Namespace,
					entityStruct.Version.ToString()
				}));
			}
			if (errorCode == -1010)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_AlreadyInactive"), new object[]
				{
					entityStruct.Name,
					entityStruct.Namespace,
					entityStruct.Version.ToString()
				}));
			}
			if (errorCode == -6)
			{
				throw new ConcurrentModificationException(entityStruct.Id, this.MetadataObjectType);
			}
			if (errorCode == -1002)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_ActiveEntityAlreadyExists"), new object[]
				{
					entityStruct.Name,
					entityStruct.Namespace,
					entityStruct.Version.ToString()
				}));
			}
			if (errorCode == -1001 || errorCode == -1000 || errorCode == -1006)
			{
				throw new InvalidProgramException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SwitchActiveUnexpectedError"), new object[] { errorCode }));
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { errorCode }), this.MetadataObjectType);
		}

		// Token: 0x0602174B RID: 137035 RVA: 0x00BA48E4 File Offset: 0x00BA2AE4
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x0602174C RID: 137036 RVA: 0x00BA48EC File Offset: 0x00BA2AEC
		public virtual EntityStruct Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			base.CheckCreateAccess(lobSystemStruct, dbSessionWrapper);
			EntityStruct entityStruct = this.CreateInternal(rawValues, lobSystemStruct, modelStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return entityStruct;
		}

		// Token: 0x0602174D RID: 137037 RVA: 0x00BA4934 File Offset: 0x00BA2B34
		private EntityStruct CreateInternal(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (string.IsNullOrEmpty(rawValues.Namespace))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_BadNamespace"), new object[] { "Entity" }), "namespace");
			}
			if (rawValues.Namespace.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_NamespaceTooLong"), new object[] { "Entity" }), "namespace");
			}
			if (rawValues.Version == null)
			{
				throw new ArgumentNullException("rawValues.Version");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateEntity", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@Namespace", DbType.String, rawValues.Namespace, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ModelId", DbType.Int32, (modelStruct != null) ? modelStruct.Id : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@EstimatedInstanceCount", DbType.Int32, rawValues.EstimatedInstanceCount, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@CacheUsage", DbType.Byte, rawValues.CacheUsage, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MajorVersion", DbType.Int32, rawValues.Version.Major, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MinorVersion", DbType.Int32, rawValues.Version.Minor, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@BuildVersion", DbType.Int32, rawValues.Version.Build, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@RevisionVersion", DbType.Int32, rawValues.Version.Revision, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (EntityStruct)this.PostCreate(dbCommand, 500, rawValues, lobSystemStruct, dbSessionWrapper);
		}

		// Token: 0x0602174E RID: 137038 RVA: 0x00BA4B4C File Offset: 0x00BA2D4C
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			EntityStruct entityStruct = metadataObjectStruct as EntityStruct;
			base.Update(entityStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateEntityById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, entityStruct);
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
				EntityStruct entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityUpdate_NameChangeCollidesWithUnboundEntity"), new object[] { entityStruct2.Name, entityStruct2.Namespace, entityStruct.Name, entityStruct.Namespace }));
			}
			this.PostUpdate(dbCommand, 500, entityStruct, "LobSystem", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.EntityObjectCache, entityStruct.PartitionId, dbSessionWrapper);
			return entityStruct;
		}

		// Token: 0x0602174F RID: 137039 RVA: 0x00BA4D4E File Offset: 0x00BA2F4E
		public void DeleteNoCascade(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			this.Delete(entityStruct, dbSessionWrapper, false);
		}

		// Token: 0x06021750 RID: 137040 RVA: 0x00BA4D68 File Offset: 0x00BA2F68
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			EntityStruct entityStruct = metadataObjectStruct as EntityStruct;
			this.Delete(entityStruct, dbSessionWrapper, true);
		}

		// Token: 0x06021751 RID: 137041 RVA: 0x00BA4D93 File Offset: 0x00BA2F93
		private void Delete(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper, bool cascade)
		{
			base.Delete(entityStruct, dbSessionWrapper);
			this.DeleteInternal(entityStruct, dbSessionWrapper, cascade);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.ActionObjectCache | MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, entityStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021752 RID: 137042 RVA: 0x00BA4DBC File Offset: 0x00BA2FBC
		internal void DeleteInternal(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			this.DeleteInternal(entityStruct, dbSessionWrapper, true);
		}

		// Token: 0x06021753 RID: 137043 RVA: 0x00BA4DC8 File Offset: 0x00BA2FC8
		internal void DeleteInternal(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper, bool cascade)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (entityStruct.Active)
			{
				entityStruct = this.Deactivate(entityStruct, dbSessionWrapper);
			}
			foreach (ActionStruct actionStruct in ActionAccessor.Value.GetActionsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper))
			{
				ActionAccessor.Value.DeleteInternal(actionStruct, dbSessionWrapper);
			}
			foreach (MethodStruct methodStruct in MethodAccessor.Value.GetMethodsForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper))
			{
				MethodAccessor.Value.Delete(methodStruct, dbSessionWrapper);
			}
			foreach (IdentifierStruct identifierStruct in IdentifierAccessor.Value.GetIdentifiersForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper))
			{
				IdentifierAccessor.Value.DeleteInternal((IdentifierStruct)IdentifierAccessor.Value.GetMetadataObjectById(identifierStruct.Id, identifierStruct.PartitionId, dbSessionWrapper), true, dbSessionWrapper);
			}
			foreach (AssociationGroupStruct associationGroupStruct in AssociationGroupAccessor.Value.GetAssociationGroupsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper))
			{
				AssociationGroupAccessor.Value.DeleteInternal(associationGroupStruct, dbSessionWrapper);
			}
			uint lobSystemId = entityStruct.LobSystemId;
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteEntityById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, entityStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, entityStruct, dbSessionWrapper);
			if (cascade && LobSystemAccessor.Value.GetEntityCount(lobSystemId, entityStruct.PartitionId, dbSessionWrapper) == 0)
			{
				MetadataObjectStruct metadataObjectById = LobSystemAccessor.Value.GetMetadataObjectById(lobSystemId, entityStruct.PartitionId, dbSessionWrapper);
				try
				{
					LobSystemAccessor.Value.Delete(metadataObjectById, dbSessionWrapper);
				}
				catch (AccessDeniedException ex)
				{
					ULS.SendTraceTag(1702115637U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Did not have permissions to delete LobSystem named {0} with Id {1}. Error text was: {2}", new object[]
					{
						metadataObjectById,
						lobSystemId,
						ex.ToString()
					});
				}
			}
		}

		// Token: 0x06021754 RID: 137044 RVA: 0x00BA5144 File Offset: 0x00BA3344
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
			MetadataObjectStruct metadataObjectStruct = EntityParser.MergeXml<EntityStruct, IdentifierStruct, MethodStruct, AssociationGroupStruct, ActionStruct>(xmlReader, parseContext, (string @namespace, string name, Version version) => this.GetEntityWithNameAndNamespaceAndVersion(@namespace, name, version, lobSystemStruct.PartitionId, dbSessionWrapper), delegate(EntityStruct entityStruct)
			{
				this.ReadResources(entityStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			}, (EntityStruct entityStruct) => (IdentifierStruct)IdentifierAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, entityStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (EntityStruct entityStruct) => (MethodStruct)MethodAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, entityStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (EntityStruct entityStruct) => (AssociationGroupStruct)AssociationGroupAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, entityStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (EntityStruct entityStruct) => (ActionStruct)ActionAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, entityStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), packageContents);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021755 RID: 137045 RVA: 0x00BA5278 File Offset: 0x00BA3478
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
			base.CheckCreateAccess(lobSystemStruct, dbSessionWrapper);
			EntityStruct entityStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, lobSystemStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced) as EntityStruct;
			if (entityStruct != null)
			{
				base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, entityStruct.PartitionId, dbSessionWrapper);
			}
			return entityStruct;
		}

		// Token: 0x06021756 RID: 137046 RVA: 0x00BA54D4 File Offset: 0x00BA36D4
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			return EntityParser.ReadXml<EntityStruct, IdentifierStruct, MethodStruct, AssociationGroupStruct, ActionStruct>(xmlReader, parseContext, (string @namespace, string name, string displayName, bool isCached, Version version, uint estimatedInstanceCount, CacheUsage cacheUsage) => this.CreateEntityWrapper(new EntityStruct(0U, name, isCached, 0, lobSystemStruct.PartitionId, @namespace, estimatedInstanceCount, cacheUsage, null, version, false, lobSystemStruct.Id, 0U), displayName, lobSystemStruct as LobSystemStruct, dbSessionWrapper, parseContext), delegate(EntityStruct entityStruct)
			{
				this.ReadResources(entityStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			}, (EntityStruct entityStruct) => (IdentifierStruct)IdentifierAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (EntityStruct entityStruct) => (MethodStruct)MethodAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (EntityStruct entityStruct) => (AssociationGroupStruct)AssociationGroupAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (EntityStruct entityStruct) => (ActionStruct)ActionAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), packageContents);
		}

		// Token: 0x06021757 RID: 137047 RVA: 0x00BA558C File Offset: 0x00BA378C
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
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
			if (entityStruct.CacheUsage != CacheUsage.Default)
			{
				xmlWriter.WriteAttributeString("DefaultOperationMode", entityStruct.CacheUsage.ToString());
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlWriter.WriteAttributeString("EstimatedInstanceCount", entityStruct.EstimatedInstanceCount.ToString(NumberFormatInfo.InvariantInfo));
			}
			base.WriteXml(entityStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			IdentifierStruct[] identifiersForEntity = IdentifierAccessor.Value.GetIdentifiersForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			if (identifiersForEntity.Length > 0)
			{
				xmlWriter.WriteStartElement("Identifiers");
				foreach (IdentifierStruct identifierStruct in identifiersForEntity)
				{
					IdentifierAccessor.Value.WriteXml(identifierStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			MethodStruct[] methodsForDataClass = MethodAccessor.Value.GetMethodsForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			if (methodsForDataClass.Length > 0)
			{
				xmlWriter.WriteStartElement("Methods");
				foreach (MethodStruct methodStruct in methodsForDataClass)
				{
					MethodAccessor.Value.WriteXml(methodStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			AssociationGroupStruct[] associationGroupsForEntity = AssociationGroupAccessor.Value.GetAssociationGroupsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			if (associationGroupsForEntity.Length > 0)
			{
				xmlWriter.WriteStartElement("AssociationGroups");
				foreach (AssociationGroupStruct associationGroupStruct in associationGroupsForEntity)
				{
					AssociationGroupAccessor.Value.WriteXml(associationGroupStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			ActionStruct[] actionsForEntity = ActionAccessor.Value.GetActionsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			if (actionsForEntity.Length > 0)
			{
				xmlWriter.WriteStartElement("Actions");
				foreach (ActionStruct actionStruct in actionsForEntity)
				{
					ActionAccessor.Value.WriteXml(actionStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x06021758 RID: 137048 RVA: 0x00BA580B File Offset: 0x00BA3A0B
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new EntityStruct();
		}

		// Token: 0x06021759 RID: 137049 RVA: 0x00BA5814 File Offset: 0x00BA3A14
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			EntityStruct entityStruct = metadataObjectStruct as EntityStruct;
			entityStruct.EstimatedInstanceCount = Convert.ToUInt32((int)reader["EstimatedInstanceCount"]);
			entityStruct.CacheUsage = (CacheUsage)Enum.ToObject(typeof(CacheUsage), (int)reader["CacheUsage"]);
		}

		// Token: 0x0602175A RID: 137050 RVA: 0x00BA5878 File Offset: 0x00BA3A78
		private EntityStruct CreateEntityWrapper(EntityStruct rawValues, string displayName, LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper, ParseContext parseContext)
		{
			EntityStruct entityStruct2;
			try
			{
				EntityStruct entityStruct = this.CreateInternal(rawValues, lobSystemStruct, null, dbSessionWrapper);
				base.SaveLocalizedNameInternal(entityStruct, 0U, (displayName != null) ? displayName : string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[] { rawValues.Namespace, rawValues.Name }), null, dbSessionWrapper);
				parseContext.AddEntityStruct(entityStruct);
				entityStruct2 = entityStruct;
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.DuplicateMetadataObjectException)
			{
				EntityStruct entityWithNameAndNamespaceAndVersion = this.GetEntityWithNameAndNamespaceAndVersion(rawValues.Namespace, rawValues.Name, rawValues.Version, rawValues.PartitionId, dbSessionWrapper);
				LobSystemStruct lobSystemStruct2 = (LobSystemStruct)LobSystemAccessor.Value.GetMetadataObjectById(entityWithNameAndNamespaceAndVersion.LobSystemId, entityWithNameAndNamespaceAndVersion.PartitionId, dbSessionWrapper);
				if (!lobSystemStruct2.Name.Equals(lobSystemStruct.Name))
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_EntityAlreadyExistsInDifferentLobSystem"), new object[] { lobSystemStruct2.Name, rawValues.Namespace, rawValues.Name, rawValues.Version, lobSystemStruct.Name }), parseContext);
				}
				parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_EntityAlreadyExists"), new object[] { rawValues.Namespace, rawValues.Name, rawValues.Version }));
				parseContext.AddEntityStruct(entityWithNameAndNamespaceAndVersion);
				entityStruct2 = null;
			}
			return entityStruct2;
		}

		// Token: 0x1700A88B RID: 43147
		// (get) Token: 0x0602175B RID: 137051 RVA: 0x00BA5A00 File Offset: 0x00BA3C00
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IEntity);
			}
		}

		// Token: 0x0401B02C RID: 110636
		private static EntityAccessor value;

		// Token: 0x0401B02D RID: 110637
		private static object syncRoot = new object();
	}
}

using System;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200386B RID: 14443
	internal class AssociationGroupAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x0602155A RID: 136538 RVA: 0x00B955B2 File Offset: 0x00B937B2
		protected AssociationGroupAccessor()
		{
		}

		// Token: 0x1700A864 RID: 43108
		// (get) Token: 0x0602155B RID: 136539 RVA: 0x00B955BC File Offset: 0x00B937BC
		public static AssociationGroupAccessor Value
		{
			get
			{
				if (AssociationGroupAccessor.value == null)
				{
					lock (AssociationGroupAccessor.syncRoot)
					{
						if (AssociationGroupAccessor.value == null)
						{
							AssociationGroupAccessor.value = new AssociationGroupAccessor();
						}
					}
				}
				return AssociationGroupAccessor.value;
			}
		}

		// Token: 0x0602155C RID: 136540 RVA: 0x00B95614 File Offset: 0x00B93814
		public AssociationGroupStruct[] GetAssociationGroupsForEntity(uint entityId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(1647866231U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationGroupsForEntity for Entity with Id '{0}'", new object[] { entityId });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationGroupsForEntityWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			AssociationGroupStruct[] array = this.CreateTStructs<AssociationGroupStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			foreach (AssociationGroupStruct associationGroupStruct in array)
			{
				this.AugmentStruct(associationGroupStruct, dbSessionWrapper);
			}
			return array;
		}

		// Token: 0x0602155D RID: 136541 RVA: 0x00B956BC File Offset: 0x00B938BC
		public AssociationReferenceStruct[] GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (associationGroupId == 0U)
			{
				throw new ArgumentOutOfRangeException("associationGroupId");
			}
			ULS.SendTraceTag(1647866232U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationReferencesForAssociationGroup for AssociationGroup with Id '{0}'", new object[] { associationGroupId });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationReferencesForAssociationGroupWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@AssociationGroupId", DbType.Int32, associationGroupId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			AssociationReferenceStruct[] array2;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				dataReader.Read();
				AssociationReferenceStruct[] array = new AssociationReferenceStruct[(int)dataReader[0]];
				dataReader.NextResult();
				int num = 0;
				while (dataReader.Read())
				{
					object obj = dataReader["AssociationId"];
					string text = dataReader["_AssociationName"] as string;
					string text2 = dataReader["_AssociationEntityName"] as string;
					string text3 = dataReader["_AssociationEntityNamespace"] as string;
					array[num] = new AssociationReferenceStruct(Convert.ToUInt32((int)dataReader["Id"]), Convert.ToUInt32((int)dataReader["AssociationGroupId"]), (int)dataReader["Version"], (obj != DBNull.Value) ? Convert.ToUInt32(obj, CultureInfo.InvariantCulture) : 0U, text2, text3, text, (bool)dataReader["IsReverse"], (Guid)dataReader["PartitionId"]);
					num++;
				}
				array2 = array;
			}
			return array2;
		}

		// Token: 0x0602155E RID: 136542 RVA: 0x00B95868 File Offset: 0x00B93A68
		public AssociationGroupStruct AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (associationGroupStruct == null)
			{
				throw new ArgumentNullException("associationGroupStruct");
			}
			if (associationReferenceStruct == null)
			{
				throw new ArgumentNullException("associationReferenceStruct");
			}
			ULS.SendTraceTag(1647866233U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling AddAssociationReferenceToAssociationGroup to AssociationGroup with Id '{0}'", new object[] { associationGroupStruct.Id });
			IAccessControlList accessControlList = this.GetAccessControlList(associationGroupStruct, dbSessionWrapper);
			if (!accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226230U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, associationGroupStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, associationGroupStruct.Name, ExceptionHelper.Instance);
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateAssociationReference", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationName", DbType.String, associationReferenceStruct._AssociationName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationEntityName", DbType.String, associationReferenceStruct._EntityName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationEntityNamespace", DbType.String, associationReferenceStruct._EntityNamespace, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsReverse", DbType.Boolean, associationReferenceStruct.IsReverse, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@AssociationGroupId", DbType.Int32, associationGroupStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, associationGroupStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, associationGroupStruct.ObjectVersion, ParameterDirection.InputOutput, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@CreatedId", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				associationGroupStruct.ObjectVersion = (int)((IDbDataParameter)dbCommand.Parameters["@Version"]).Value;
				associationReferenceStruct.Id = Convert.ToUInt32((int)((IDbDataParameter)dbCommand.Parameters["@CreatedId"]).Value);
				associationReferenceStruct.AssociationGroupId = associationReferenceStruct.Id;
				return associationGroupStruct;
			}
			if (num == -1)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.DuplicateMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_AssociationGroupAlreadyContainsReference"), new object[] { associationReferenceStruct._AssociationName, associationReferenceStruct._EntityName, associationReferenceStruct._EntityNamespace }));
			}
			if (num == -7)
			{
				throw new InvalidOperationException();
			}
			if (num == -3)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.ExceededMetadataObjectLimitException(typeof(AssociationReference), 20);
			}
			if (num == -6)
			{
				throw new ConcurrentModificationException(associationGroupStruct.Id, this.MetadataObjectType);
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
		}

		// Token: 0x0602155F RID: 136543 RVA: 0x00B95B64 File Offset: 0x00B93D64
		public void DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (associationReferenceStruct == null)
			{
				throw new ArgumentNullException("associationReferenceStruct");
			}
			ULS.SendTraceTag(1647866234U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling DeleteAssociationReferenceFromAssociationGroup to AssociationGroup with Id '{0}'", new object[] { associationReferenceStruct.AssociationGroupId });
			AssociationGroupStruct associationGroupStruct = (AssociationGroupStruct)base.GetMetadataObjectById(associationReferenceStruct.AssociationGroupId, partitionId, dbSessionWrapper);
			AssociationReferenceStruct[] associationReferencesForAssociationGroup = this.GetAssociationReferencesForAssociationGroup(associationGroupStruct.Id, partitionId, dbSessionWrapper);
			bool flag = false;
			foreach (AssociationReferenceStruct associationReferenceStruct2 in associationReferencesForAssociationGroup)
			{
				if (associationReferenceStruct2.Id == associationReferenceStruct.Id)
				{
					flag = true;
				}
			}
			IAccessControlList accessControlList = this.GetAccessControlList(associationGroupStruct, dbSessionWrapper);
			if (!flag || !accessControlList.AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226231U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, this.MetadataObjectType, associationGroupStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, associationGroupStruct.Name, ExceptionHelper.Instance);
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteAssociationReferenceById", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@Id", DbType.Int32, associationReferenceStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, associationReferenceStruct.AssociationGroupObjectVersion, ParameterDirection.InputOutput, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				return;
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
		}

		// Token: 0x06021560 RID: 136544 RVA: 0x00B95D40 File Offset: 0x00B93F40
		public override MetadataObjectStruct GetMetadataObjectById(uint associationGroupId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			AssociationGroupStruct metadataObjectById = base.GetMetadataObjectById<AssociationGroupStruct>(associationGroupId, performErrorCheck, partitionId, "proc_ar_GetAssociationGroupById", dbSessionWrapper);
			if (metadataObjectById != null)
			{
				this.AugmentStruct(metadataObjectById, dbSessionWrapper);
			}
			return metadataObjectById;
		}

		// Token: 0x06021561 RID: 136545 RVA: 0x00B95D6C File Offset: 0x00B93F6C
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			base.CheckCreateAccess(entityStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as AssociationGroupStruct, entityStruct as EntityStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021562 RID: 136546 RVA: 0x00B95DBC File Offset: 0x00B93FBC
		private AssociationGroupStruct CreateInternal(AssociationGroupStruct rawValues, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateAssociationGroup", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (AssociationGroupStruct)this.PostCreate(dbCommand, 100, rawValues, entityStruct, dbSessionWrapper);
		}

		// Token: 0x06021563 RID: 136547 RVA: 0x00B95E28 File Offset: 0x00B94028
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
			base.Update(associationGroupStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateAssociationGroupById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, associationGroupStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, associationGroupStruct.EntityId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 100, associationGroupStruct, "Entity", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache, associationGroupStruct.PartitionId, dbSessionWrapper);
			return associationGroupStruct;
		}

		// Token: 0x06021564 RID: 136548 RVA: 0x00B95EB8 File Offset: 0x00B940B8
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
			base.Delete(associationGroupStruct, dbSessionWrapper);
			this.DeleteInternal(associationGroupStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, associationGroupStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021565 RID: 136549 RVA: 0x00B95F00 File Offset: 0x00B94100
		internal void DeleteInternal(AssociationGroupStruct associationGroupStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (associationGroupStruct == null)
			{
				throw new ArgumentNullException("associationGroupStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteAssociationGroupById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, associationGroupStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, associationGroupStruct, dbSessionWrapper);
		}

		// Token: 0x06021566 RID: 136550 RVA: 0x00B95FD8 File Offset: 0x00B941D8
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct entityStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = AssociationGroupParser.MergeXml<AssociationGroupStruct>(xmlReader, parseContext, delegate(string name)
			{
				foreach (AssociationGroupStruct associationGroupStruct2 in this.GetAssociationGroupsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper))
				{
					if (associationGroupStruct2.Name.Equals(name))
					{
						return associationGroupStruct2;
					}
				}
				return null;
			}, delegate(AssociationGroupStruct associationGroupStruct)
			{
				this.ReadResources(associationGroupStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			}, packageContents);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021567 RID: 136551 RVA: 0x00B960CC File Offset: 0x00B942CC
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct entityStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			base.CheckCreateAccess(entityStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021568 RID: 136552 RVA: 0x00B962FC File Offset: 0x00B944FC
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct entityStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return AssociationGroupParser.ReadXml<AssociationGroupStruct>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached)
			{
				AssociationGroupStruct associationGroupStruct2 = this.CreateInternal(new AssociationGroupStruct(0U, name, isCached, 0, entityStruct.Id, new uint[0], new string[0], new string[0], new string[0], entityStruct.PartitionId), entityStruct as EntityStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(associationGroupStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return associationGroupStruct2;
			}, delegate(AssociationGroupStruct associationGroupStruct, string entityName, string entityNamespace, string associationName, bool isReverse)
			{
				AssociationReferenceStruct associationReferenceStruct = new AssociationReferenceStruct(0U, associationGroupStruct.Id, associationGroupStruct.ObjectVersion, 0U, entityName, entityNamespace, associationName, isReverse, associationGroupStruct.PartitionId);
				associationGroupStruct = this.AddAssociationReferenceToAssociationGroup(associationGroupStruct, ref associationReferenceStruct, dbSessionWrapper);
				string[] array = new string[associationGroupStruct.AssociationNames.Length + 1];
				string[] array2 = new string[associationGroupStruct.AssociationEntityNames.Length + 1];
				string[] array3 = new string[associationGroupStruct.AssociationEntityNamespaces.Length + 1];
				associationGroupStruct.AssociationNames.CopyTo(array, 0);
				associationGroupStruct.AssociationEntityNames.CopyTo(array2, 0);
				associationGroupStruct.AssociationEntityNamespaces.CopyTo(array3, 0);
				array[array.Length - 1] = associationName;
				array2[array2.Length - 1] = entityName;
				array3[array3.Length - 1] = entityNamespace;
				associationGroupStruct.AssociationNames = array;
				associationGroupStruct.AssociationEntityNames = array2;
				associationGroupStruct.AssociationEntityNamespaces = array3;
				return associationGroupStruct;
			}, delegate(out string entityName, out string entityNamespace)
			{
				entityName = entityStruct.Name;
				entityNamespace = ((EntityStruct)entityStruct).Namespace;
			}, delegate(AssociationGroupStruct associationGroupStruct)
			{
				this.ReadResources(associationGroupStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			});
		}

		// Token: 0x06021569 RID: 136553 RVA: 0x00B963E8 File Offset: 0x00B945E8
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			xmlWriter.WriteStartElement("AssociationGroup");
			PackageContents packageContents2 = packageContents & PackageContents.Model;
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				AssociationReferenceStruct[] associationReferencesForAssociationGroup = this.GetAssociationReferencesForAssociationGroup(associationGroupStruct.Id, associationGroupStruct.PartitionId, dbSessionWrapper);
				foreach (AssociationReferenceStruct associationReferenceStruct in associationReferencesForAssociationGroup)
				{
					xmlWriter.WriteStartElement("AssociationReference");
					xmlWriter.WriteAttributeString("AssociationName", associationReferenceStruct._AssociationName);
					xmlWriter.WriteAttributeString("Reverse", XmlConvert.ToString(associationReferenceStruct.IsReverse));
					xmlWriter.WriteAttributeString("EntityNamespace", associationReferenceStruct._EntityNamespace);
					xmlWriter.WriteAttributeString("EntityName", associationReferenceStruct._EntityName);
					xmlWriter.WriteEndElement();
				}
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x0602156A RID: 136554 RVA: 0x00B964D1 File Offset: 0x00B946D1
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new AssociationGroupStruct();
		}

		// Token: 0x0602156B RID: 136555 RVA: 0x00B964D8 File Offset: 0x00B946D8
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
			associationGroupStruct.EntityId = Convert.ToUInt32((int)reader["EntityId"]);
		}

		// Token: 0x0602156C RID: 136556 RVA: 0x00B96510 File Offset: 0x00B94710
		protected virtual void AugmentStruct(AssociationGroupStruct associationGroupStruct, DbSessionWrapper dbSessionWrapper)
		{
			AssociationReferenceStruct[] associationReferencesForAssociationGroup = this.GetAssociationReferencesForAssociationGroup(associationGroupStruct.Id, associationGroupStruct.PartitionId, dbSessionWrapper);
			associationGroupStruct.AssociationIds = new uint[associationReferencesForAssociationGroup.Length];
			associationGroupStruct.AssociationNames = new string[associationReferencesForAssociationGroup.Length];
			associationGroupStruct.AssociationEntityNames = new string[associationReferencesForAssociationGroup.Length];
			associationGroupStruct.AssociationEntityNamespaces = new string[associationReferencesForAssociationGroup.Length];
			for (int i = 0; i < associationReferencesForAssociationGroup.Length; i++)
			{
				associationGroupStruct.AssociationNames[i] = associationReferencesForAssociationGroup[i]._AssociationName;
				associationGroupStruct.AssociationEntityNames[i] = associationReferencesForAssociationGroup[i]._EntityName;
				associationGroupStruct.AssociationEntityNamespaces[i] = associationReferencesForAssociationGroup[i]._EntityNamespace;
			}
		}

		// Token: 0x0602156D RID: 136557 RVA: 0x00B965A8 File Offset: 0x00B947A8
		protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				metadataObjectStruct.ResolveParent(dbSessionWrapper);
			}
			AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
			return EntityAccessor.Value.GetMetadataObjectById(associationGroupStruct.EntityId, associationGroupStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x1700A865 RID: 43109
		// (get) Token: 0x0602156E RID: 136558 RVA: 0x00B965E1 File Offset: 0x00B947E1
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IAssociationGroup);
			}
		}

		// Token: 0x0401AFCC RID: 110540
		private static AssociationGroupAccessor value;

		// Token: 0x0401AFCD RID: 110541
		private static object syncRoot = new object();
	}
}

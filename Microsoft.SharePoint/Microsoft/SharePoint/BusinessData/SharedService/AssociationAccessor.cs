using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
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
	// Token: 0x02003869 RID: 14441
	internal class AssociationAccessor : MethodInstanceAccessor
	{
		// Token: 0x06021542 RID: 136514 RVA: 0x00B93B77 File Offset: 0x00B91D77
		protected AssociationAccessor()
		{
		}

		// Token: 0x1700A862 RID: 43106
		// (get) Token: 0x06021543 RID: 136515 RVA: 0x00B93B80 File Offset: 0x00B91D80
		public new static AssociationAccessor Value
		{
			get
			{
				if (AssociationAccessor.value == null)
				{
					lock (AssociationAccessor.syncRoot)
					{
						if (AssociationAccessor.value == null)
						{
							AssociationAccessor.value = new AssociationAccessor();
						}
					}
				}
				return AssociationAccessor.value;
			}
		}

		// Token: 0x06021544 RID: 136516 RVA: 0x00B93BD8 File Offset: 0x00B91DD8
		public AssociationStruct[] GetAssociationsForDataClass(uint dataClassId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (dataClassId == 0U)
			{
				throw new ArgumentOutOfRangeException("dataClassId");
			}
			ULS.SendTraceTag(962999138U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationsForDataClass for DataClass with Id " + dataClassId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationsForDataClassWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, dataClassId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			AssociationStruct[] array = this.CreateTStructs<AssociationStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			foreach (AssociationStruct associationStruct in array)
			{
				this.AugmentStruct(associationStruct, dbSessionWrapper);
			}
			return array;
		}

		// Token: 0x06021545 RID: 136517 RVA: 0x00B93C84 File Offset: 0x00B91E84
		public AssociationStruct[] GetAssociationsForMethod(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (methodId == 0U)
			{
				throw new ArgumentOutOfRangeException("methodId");
			}
			ULS.SendTraceTag(962999139U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationsForMethod for Method with Id " + methodId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationsForMethodWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			AssociationStruct[] array = this.CreateTStructs<AssociationStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			foreach (AssociationStruct associationStruct in array)
			{
				this.AugmentStruct(associationStruct, dbSessionWrapper);
			}
			return array;
		}

		// Token: 0x06021546 RID: 136518 RVA: 0x00B93D30 File Offset: 0x00B91F30
		public AssociationStruct[] GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (entityId == 0U)
			{
				throw new ArgumentOutOfRangeException("entityId");
			}
			if (role != 1 && role != 0)
			{
				throw new ArgumentOutOfRangeException("role");
			}
			ULS.SendTraceTag(962999140U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new object[] { "Calling GetAssociationsForEntityAndRole for Entity with Id ", entityId, " and Role ", role }));
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationsForEntityAndRoleWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityRole", DbType.Byte, role, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Byte, activeOnly, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			AssociationStruct[] array = this.CreateTStructs<AssociationStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			foreach (AssociationStruct associationStruct in array)
			{
				this.AugmentStruct(associationStruct, dbSessionWrapper);
			}
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[] { entityId }), null, "Id=" + entityId);
			}
			return array;
		}

		// Token: 0x06021547 RID: 136519 RVA: 0x00B93ED0 File Offset: 0x00B920D0
		public AssociationMemberStruct[] GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (associationId == 0U)
			{
				throw new ArgumentOutOfRangeException("associationId");
			}
			if (role != 1 && role != 0)
			{
				throw new ArgumentOutOfRangeException("role");
			}
			ULS.SendTraceTag(962999141U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new object[] { "Calling GetAssociationMembersInRole for Association with Id ", associationId, " and Role d", role }));
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationMembersInRoleWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@AssociationId", DbType.Int32, associationId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityRole", DbType.Byte, role, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			AssociationMemberStruct[] array2;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				dataReader.Read();
				AssociationMemberStruct[] array = new AssociationMemberStruct[(int)dataReader[0]];
				dataReader.NextResult();
				int num = 0;
				while (dataReader.Read())
				{
					object obj = dataReader["_EntityName"];
					object obj2 = dataReader["_EntityNamespace"];
					object obj3 = dataReader["EntityId"];
					array[num] = new AssociationMemberStruct(associationId, (obj3 != DBNull.Value) ? Convert.ToUInt32((int)obj3) : 0U, role, (obj != DBNull.Value) ? ((string)obj) : null, (obj2 != DBNull.Value) ? ((string)obj2) : null, (Guid)dataReader["PartitionId"]);
					num++;
				}
				if (array.Length < 1)
				{
					throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { associationId.ToString(CultureInfo.CurrentCulture) }));
				}
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06021548 RID: 136520 RVA: 0x00B940C4 File Offset: 0x00B922C4
		public override MetadataObjectStruct GetMetadataObjectById(uint associationId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			AssociationStruct metadataObjectById = base.GetMetadataObjectById<AssociationStruct>(associationId, performErrorCheck, partitionId, "proc_ar_GetAssociationById", dbSessionWrapper);
			if (metadataObjectById != null)
			{
				if (metadataObjectById.MethodInstanceType != MethodInstanceType.AssociationNavigator && metadataObjectById.MethodInstanceType != MethodInstanceType.Associator && metadataObjectById.MethodInstanceType != MethodInstanceType.Disassociator && metadataObjectById.MethodInstanceType != MethodInstanceType.BulkAssociatedIdEnumerator && metadataObjectById.MethodInstanceType != MethodInstanceType.BulkAssociationNavigator)
				{
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(associationId, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), "MethodInstanceType", this.MetadataObjectType);
				}
				this.AugmentStruct(metadataObjectById, dbSessionWrapper);
			}
			return metadataObjectById;
		}

		// Token: 0x06021549 RID: 136521 RVA: 0x00B94144 File Offset: 0x00B92344
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			MethodStruct methodStruct2 = methodStruct as MethodStruct;
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
			base.CheckCreateAccess(entityStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as AssociationStruct, methodStruct2, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x0602154A RID: 136522 RVA: 0x00B941B4 File Offset: 0x00B923B4
		private AssociationStruct CreateInternal(AssociationStruct rawValues, MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (rawValues.DestinationEntityName == null)
			{
				throw new ArgumentNullException("rawValues.DestinationEntityName");
			}
			if (rawValues.DestinationEntityNamespace == null)
			{
				throw new ArgumentNullException("rawValues.DestinationEntityNamespace");
			}
			if (rawValues.SourceEntityNames == null)
			{
				throw new ArgumentNullException("rawValues.SourceEntityNames");
			}
			if (rawValues.SourceEntityNamespaces == null)
			{
				throw new ArgumentNullException("rawValues.SourceEntityNamespaces");
			}
			if (rawValues.SourceEntityNames.Length < 1)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_NSourceEntities"), "rawValues.SourceEntityNames");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateAssociation", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(rawValues.DestinationEntityNamespace.Replace("\\", "\\\\").Replace(",", "\\,"));
			stringBuilder.Append(",");
			stringBuilder.Append(rawValues.DestinationEntityName.Replace("\\", "\\\\").Replace(",", "\\,"));
			StringBuilder stringBuilder2 = new StringBuilder();
			for (int i = 0; i < rawValues.SourceEntityNames.Length; i++)
			{
				stringBuilder2.Append(rawValues.SourceEntityNamespaces[i].Replace("\\", "\\\\").Replace(",", "\\,"));
				stringBuilder2.Append(",");
				stringBuilder2.Append(rawValues.SourceEntityNames[i].Replace("\\", "\\\\").Replace(",", "\\,"));
				stringBuilder2.Append(",");
			}
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ReturnTypeDescriptorId", DbType.Int32, (rawValues.ReturnTypeDescriptorId != 0U) ? rawValues.ReturnTypeDescriptorId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Byte, rawValues.MethodInstanceType, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SourceEntities", DbType.String, stringBuilder2.ToString(), dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@DestinationEntity", DbType.String, stringBuilder.ToString(), dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			EntityStruct entityStruct = null;
			ParameterStruct parameterStruct = null;
			if (num != 0)
			{
				entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				if (rawValues.ReturnTypeDescriptorId != 0U)
				{
					TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(rawValues.ReturnTypeDescriptorId, methodStruct.PartitionId, dbSessionWrapper);
					parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
				}
			}
			if (num == -300)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_DuplicateSourceEntity"));
			}
			if (num == -203)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadReturnTypeDescriptor"), new object[]
				{
					rawValues.Name,
					Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown")
				}), "rawValues.ReturnTypeDescriptorId");
			}
			if (num == -204)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), "rawValues.ReturnTypeDescriptorId");
			}
			if (num == -206)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MissingReturnTypeDescriptor"), new object[]
				{
					rawValues.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}), "rawValues.ReturnTypeDescriptorId");
			}
			if (num == -217)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_NoInputParameter"), new object[]
				{
					rawValues.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}), rawValues.Id, rawValues.Name, "MethodInstanceType", this.MetadataObjectType);
			}
			if (num == -207)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldBeCollection"), new object[]
				{
					rawValues.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}), "rawValues.ReturnTypeDescriptorId");
			}
			if (num == -208)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldNotBeCollection"), new object[]
				{
					rawValues.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}), "rawValues.ReturnTypeDescriptorId");
			}
			if (num == -212)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorParameterRootTypeDescriptorShouldBeCollection"), new object[]
				{
					parameterStruct.Name,
					methodStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}), "rawValues.ReturnTypeDescriptorId");
			}
			return (AssociationStruct)this.PostCreate(dbCommand, 15, rawValues, methodStruct, dbSessionWrapper);
		}

		// Token: 0x0602154B RID: 136523 RVA: 0x00B94774 File Offset: 0x00B92974
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AssociationStruct associationStruct = metadataObjectStruct as AssociationStruct;
			base.Update(associationStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateAssociationById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, associationStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, associationStruct.MethodId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ReturnTypeDescriptorId", DbType.Int32, (associationStruct.ReturnTypeDescriptorId != 0U) ? associationStruct.ReturnTypeDescriptorId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Int32, associationStruct.MethodInstanceType, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 15, associationStruct, "Method", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationObjectCache, associationStruct.PartitionId, dbSessionWrapper);
			return associationStruct;
		}

		// Token: 0x0602154C RID: 136524 RVA: 0x00B9484C File Offset: 0x00B92A4C
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AssociationStruct associationStruct = metadataObjectStruct as AssociationStruct;
			base.CheckCreateAccess(associationStruct, dbSessionWrapper);
			this.DeleteInternal(associationStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, associationStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x0602154D RID: 136525 RVA: 0x00B94894 File Offset: 0x00B92A94
		internal void DeleteInternal(AssociationStruct associationStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (associationStruct == null)
			{
				throw new ArgumentNullException("associationStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteAssociationById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, associationStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, associationStruct, dbSessionWrapper);
		}

		// Token: 0x0602154E RID: 136526 RVA: 0x00B9496C File Offset: 0x00B92B6C
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct methodStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = AssociationParser.MergeXml<AssociationStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (AssociationStruct associationStruct2 in this.GetAssociationsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
				{
					if (associationStruct2.Name.Equals(name))
					{
						return associationStruct2;
					}
				}
				return null;
			}, delegate(AssociationStruct associationStruct)
			{
				this.ReadResources(associationStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			});
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x0602154F RID: 136527 RVA: 0x00B94A60 File Offset: 0x00B92C60
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct methodStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			base.CheckCreateAccess(methodStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021550 RID: 136528 RVA: 0x00B94D18 File Offset: 0x00B92F18
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct methodStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return AssociationParser.ReadXml<AssociationStruct, TypeDescriptorStruct, EntityStruct, ParserEntityReference, ParameterStruct>(xmlReader, parseContext, packageContents, (string entityName, string entityNamespace) => new ParserEntityReference
			{
				Name = entityName,
				Namespace = entityNamespace
			}, delegate(string returnParameterName)
			{
				foreach (ParameterStruct parameterStruct in ParameterAccessor.Value.GetParametersForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
				{
					if (parameterStruct.Name.Equals(returnParameterName))
					{
						return parameterStruct;
					}
				}
				return null;
			}, delegate(string returnTypeDescriptorName, ParameterStruct returnParameter)
			{
				if (string.IsNullOrEmpty(returnTypeDescriptorName))
				{
					return TypeDescriptorAccessor.Value.GetRootTypeDescriptorForParameter(returnParameter.Id, returnParameter.PartitionId, dbSessionWrapper);
				}
				if (returnTypeDescriptorName[0] == '\0')
				{
					returnTypeDescriptorName = returnTypeDescriptorName.Substring(1);
					TypeDescriptorStruct[] typeDescriptorsByNameAndLevelForParameter = TypeDescriptorAccessor.Value.GetTypeDescriptorsByNameAndLevelForParameter(returnParameter.Id, returnTypeDescriptorName, 0, returnParameter.PartitionId, dbSessionWrapper);
					return typeDescriptorsByNameAndLevelForParameter[0];
				}
				return TypeDescriptorAccessor.Value.GetTypeDescriptorForDottedPath(returnParameter.Id, returnTypeDescriptorName, returnParameter.PartitionId, dbSessionWrapper);
			}, delegate(string name, string displayName, bool isCached, MethodInstanceType miType, TypeDescriptorStruct returnTypeDescriptor, ParserEntityReference destination, ParserEntityReference[] sources)
			{
				IList<string> list = new List<string>(5);
				IList<string> list2 = new List<string>(5);
				foreach (ParserEntityReference parserEntityReference in sources)
				{
					list.Add(parserEntityReference.Name);
					list2.Add(parserEntityReference.Namespace);
				}
				string[] array = new string[list.Count];
				string[] array2 = new string[list2.Count];
				list.CopyTo(array, 0);
				list2.CopyTo(array2, 0);
				AssociationStruct associationStruct = this.CreateInternal(new AssociationStruct(0U, name, isCached, 0, miType, false, methodStruct.Id, (returnTypeDescriptor != null) ? returnTypeDescriptor.Id : 0U, array, array2, destination.Name, destination.Namespace, 0U, methodStruct.PartitionId), methodStruct as MethodStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(associationStruct, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return associationStruct;
			}, delegate(AssociationStruct association, IDictionary locNames, IDictionary props, IAccessControlList acl)
			{
				this.AppendLocalizedDisplayNamesPropertiesAndSecurityInternal(association, locNames, props, acl, parseContext, packageContents, dbSessionWrapper);
			});
		}

		// Token: 0x06021551 RID: 136529 RVA: 0x00B94E08 File Offset: 0x00B93008
		private void AppendLocalizedDisplayNamesPropertiesAndSecurityInternal(AssociationStruct associationStruct, IDictionary readLocalizedNames, IDictionary readProperties, IAccessControlList acl, ParseContext context, PackageContents packageContents, DbSessionWrapper dbSessionWrapper)
		{
			LocalizedNameStruct[] allLocalizedNames = base.GetAllLocalizedNames(associationStruct, null, false, dbSessionWrapper);
			IDictionary<int, string> dictionary = new Dictionary<int, string>();
			foreach (LocalizedNameStruct localizedNameStruct in allLocalizedNames)
			{
				dictionary[Convert.ToInt32(localizedNameStruct.LCID)] = localizedNameStruct.Value;
			}
			PropertyStruct[] allProperties = base.GetAllProperties(associationStruct, null, false, dbSessionWrapper);
			IDictionary<string, object> dictionary2 = new Dictionary<string, object>();
			foreach (PropertyStruct propertyStruct in allProperties)
			{
				dictionary2[propertyStruct.Name] = propertyStruct.GetValue();
			}
			if ((packageContents & PackageContents.Properties) == PackageContents.Properties)
			{
				foreach (object obj in readProperties)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionary2.ContainsKey((string)dictionaryEntry.Key))
					{
						context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PropertyCollectionAdmin_Exists"), new object[]
						{
							dictionaryEntry.Key,
							(dictionaryEntry.Value != null) ? dictionaryEntry.Value.ToString() : "null",
							associationStruct.Name
						}));
					}
					base.SavePropertyInternal(associationStruct, new PropertyStruct(associationStruct.Id, (string)dictionaryEntry.Key, null, dictionaryEntry.Value, null), dbSessionWrapper);
				}
			}
			if ((packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames)
			{
				foreach (object obj2 in readLocalizedNames)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					if (dictionary.ContainsKey((int)dictionaryEntry2.Key))
					{
						context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedNameCollectionAdmin_Exists"), new object[] { dictionaryEntry2.Key, dictionaryEntry2.Value }));
					}
					base.SaveLocalizedNameInternal(associationStruct, Convert.ToUInt32(dictionaryEntry2.Key, CultureInfo.InvariantCulture), (string)dictionaryEntry2.Value, null, dbSessionWrapper);
				}
			}
			if ((packageContents & PackageContents.Permissions) == PackageContents.Permissions && acl != null)
			{
				((BdcAccessControlList)acl).SaveAs(associationStruct, null, dbSessionWrapper);
			}
		}

		// Token: 0x06021552 RID: 136530 RVA: 0x00B95080 File Offset: 0x00B93280
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AssociationStruct associationStruct = metadataObjectStruct as AssociationStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("Association", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			xmlWriter.WriteAttributeString("Name", associationStruct.Name);
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlWriter.WriteAttributeString("Type", associationStruct.MethodInstanceType.ToString());
				if (associationStruct.ReturnTypeDescriptorId != 0U)
				{
					TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(associationStruct.ReturnTypeDescriptorId, associationStruct.PartitionId, dbSessionWrapper);
					ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					xmlWriter.WriteAttributeString("ReturnParameterName", parameterStruct.Name);
					if (typeDescriptorStruct.ParentTypeDescriptorId != 0U)
					{
						string text = "";
						TypeDescriptorStruct typeDescriptorStruct2 = typeDescriptorStruct;
						TypeDescriptorStruct typeDescriptorStruct3;
						do
						{
							typeDescriptorStruct3 = ((typeDescriptorStruct2.ParentTypeDescriptorId == 0U) ? null : ((TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(typeDescriptorStruct2.ParentTypeDescriptorId, typeDescriptorStruct2.PartitionId, dbSessionWrapper)));
							if (typeDescriptorStruct3 != null && (short)(typeDescriptorStruct3.Flags & TypeDescriptorFlags.IsCollection) == 8)
							{
								if (text.Length == 0)
								{
									text = "[0]";
								}
								else if (text[0] == '[')
								{
									text = string.Format(CultureInfo.InvariantCulture, "[0]{0}", new object[] { text });
								}
								else
								{
									text = string.Format(CultureInfo.InvariantCulture, "[0].{0}", new object[] { text });
								}
							}
							else
							{
								string text2 = Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(typeDescriptorStruct2.Name);
								if (text.Length == 0)
								{
									text = text2;
								}
								else if (text[0] == '[')
								{
									text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[] { text2, text });
								}
								else
								{
									text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[] { text2, text });
								}
							}
							typeDescriptorStruct2 = typeDescriptorStruct3;
						}
						while (typeDescriptorStruct3 != null);
						xmlWriter.WriteAttributeString("ReturnTypeDescriptorPath", text);
					}
				}
				LocalizedNameStruct[] allLocalizedNames = base.GetAllLocalizedNames(associationStruct, null, false, dbSessionWrapper);
				string text3 = null;
				foreach (LocalizedNameStruct localizedNameStruct in allLocalizedNames)
				{
					if (localizedNameStruct.LCID == 0U)
					{
						text3 = localizedNameStruct.Value;
					}
				}
				if (text3 != null && !text3.Equals(associationStruct.Name))
				{
					xmlWriter.WriteAttributeString("DefaultDisplayName", text3);
				}
				if (!associationStruct.IsCached)
				{
					xmlWriter.WriteAttributeString("IsCached", XmlConvert.ToString(associationStruct.IsCached));
				}
			}
			if ((packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames)
			{
				base.WriteXmlLocalizedNames(associationStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
			}
			if ((packageContents & PackageContents.Properties) == PackageContents.Properties)
			{
				base.WriteXmlProperties(associationStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
			}
			if ((packageContents & PackageContents.Permissions) == PackageContents.Permissions)
			{
				base.WriteXmlSecurity(associationStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				for (int j = 0; j < associationStruct.SourceEntityNames.Length; j++)
				{
					xmlWriter.WriteStartElement("SourceEntity");
					xmlWriter.WriteAttributeString("Namespace", associationStruct.SourceEntityNamespaces[j]);
					xmlWriter.WriteAttributeString("Name", associationStruct.SourceEntityNames[j]);
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteStartElement("DestinationEntity");
				xmlWriter.WriteAttributeString("Namespace", associationStruct.DestinationEntityNamespace);
				xmlWriter.WriteAttributeString("Name", associationStruct.DestinationEntityName);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x06021553 RID: 136531 RVA: 0x00B95418 File Offset: 0x00B93618
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new AssociationStruct();
		}

		// Token: 0x06021554 RID: 136532 RVA: 0x00B95420 File Offset: 0x00B93620
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			AssociationStruct associationStruct = metadataObjectStruct as AssociationStruct;
			object obj = reader["AssociationGroupId"];
			associationStruct.AssociationGroupId = ((obj != DBNull.Value) ? Convert.ToUInt32(obj, CultureInfo.InvariantCulture) : 0U);
		}

		// Token: 0x06021555 RID: 136533 RVA: 0x00B95464 File Offset: 0x00B93664
		protected virtual void AugmentStruct(AssociationStruct associationStruct, DbSessionWrapper dbSessionWrapper)
		{
			AssociationMemberStruct[] associationMembersInRole = this.GetAssociationMembersInRole(associationStruct.Id, 0, associationStruct.PartitionId, dbSessionWrapper);
			AssociationMemberStruct[] associationMembersInRole2 = this.GetAssociationMembersInRole(associationStruct.Id, 1, associationStruct.PartitionId, dbSessionWrapper);
			associationStruct.SourceEntityNames = new string[associationMembersInRole.Length];
			associationStruct.SourceEntityNamespaces = new string[associationMembersInRole.Length];
			for (int i = 0; i < associationStruct.SourceEntityNames.Length; i++)
			{
				if (associationMembersInRole[i].EntityId == 0U)
				{
					associationStruct.SourceEntityNames[i] = associationMembersInRole[i]._EntityName;
					associationStruct.SourceEntityNamespaces[i] = associationMembersInRole[i]._EntityNamespace;
				}
				else
				{
					EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(associationMembersInRole[i].EntityId, associationStruct.PartitionId, dbSessionWrapper);
					associationStruct.SourceEntityNames[i] = entityStruct.Name;
					associationStruct.SourceEntityNamespaces[i] = entityStruct.Namespace;
				}
			}
			if (associationMembersInRole2[0].EntityId == 0U)
			{
				associationStruct.DestinationEntityName = associationMembersInRole2[0]._EntityName;
				associationStruct.DestinationEntityNamespace = associationMembersInRole2[0]._EntityNamespace;
				return;
			}
			EntityStruct entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(associationMembersInRole2[0].EntityId, associationStruct.PartitionId, dbSessionWrapper);
			associationStruct.DestinationEntityName = entityStruct2.Name;
			associationStruct.DestinationEntityNamespace = entityStruct2.Namespace;
		}

		// Token: 0x1700A863 RID: 43107
		// (get) Token: 0x06021556 RID: 136534 RVA: 0x00B95592 File Offset: 0x00B93792
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IAssociation);
			}
		}

		// Token: 0x0401AFC7 RID: 110535
		private static AssociationAccessor value;

		// Token: 0x0401AFC8 RID: 110536
		private static object syncRoot = new object();
	}
}

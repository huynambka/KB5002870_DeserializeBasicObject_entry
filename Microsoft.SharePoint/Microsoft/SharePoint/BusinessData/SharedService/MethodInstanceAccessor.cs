using System;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003868 RID: 14440
	internal class MethodInstanceAccessor : IndividuallySecurableMetadataObjectAccessor
	{
		// Token: 0x0602152E RID: 136494 RVA: 0x00B92185 File Offset: 0x00B90385
		protected MethodInstanceAccessor()
		{
		}

		// Token: 0x1700A860 RID: 43104
		// (get) Token: 0x0602152F RID: 136495 RVA: 0x00B92190 File Offset: 0x00B90390
		public static MethodInstanceAccessor Value
		{
			get
			{
				if (MethodInstanceAccessor.value == null)
				{
					lock (MethodInstanceAccessor.syncRoot)
					{
						if (MethodInstanceAccessor.value == null)
						{
							MethodInstanceAccessor.value = new MethodInstanceAccessor();
						}
					}
				}
				return MethodInstanceAccessor.value;
			}
		}

		// Token: 0x06021530 RID: 136496 RVA: 0x00B921E8 File Offset: 0x00B903E8
		public MethodInstanceStruct[] GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (dataClassId == 0U)
			{
				throw new ArgumentOutOfRangeException("dataClassId");
			}
			ULS.SendTraceTag(962999857U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetMethodInstancesForDataClass for DataClass with Id " + dataClassId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetMethodInstancesForDataClassWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, dataClassId, dbCommand);
			MethodInstanceStruct[] array = this.CreateTStructs<MethodInstanceStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			AssociationStruct[] associationsForDataClass = AssociationAccessor.Value.GetAssociationsForDataClass(dataClassId, partitionId, dbSessionWrapper);
			MethodInstanceStruct[] array2 = new MethodInstanceStruct[array.Length + associationsForDataClass.Length];
			array.CopyTo(array2, 0);
			associationsForDataClass.CopyTo(array2, array.Length);
			return array2;
		}

		// Token: 0x06021531 RID: 136497 RVA: 0x00B922A0 File Offset: 0x00B904A0
		public MethodInstanceStruct[] GetMethodInstancesForMethod(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (methodId == 0U)
			{
				throw new ArgumentOutOfRangeException("methodId");
			}
			ULS.SendTraceTag(962999858U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetMethodInstancesForMethod for Method with Id " + methodId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetMethodInstancesForMethodWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodId, dbCommand);
			MethodInstanceStruct[] array = this.CreateTStructs<MethodInstanceStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			AssociationStruct[] associationsForMethod = AssociationAccessor.Value.GetAssociationsForMethod(methodId, partitionId, dbSessionWrapper);
			MethodInstanceStruct[] array2 = new MethodInstanceStruct[array.Length + associationsForMethod.Length];
			array.CopyTo(array2, 0);
			associationsForMethod.CopyTo(array2, array.Length);
			return array2;
		}

		// Token: 0x06021532 RID: 136498 RVA: 0x00B92358 File Offset: 0x00B90558
		public bool CheckPathInMethodInstances(uint dataClassId, string dottedPath, Guid partitionId, MethodInstanceType type, out uint methodInstanceId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(1714842425U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling CheckPathInMethodInstances for DataClass with Id {0} for path {1} for partitionId {2} for methodinstances of type {3}", new object[] { dataClassId, dottedPath, partitionId, type });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CheckPathInMethodInstances", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@DottedPath", DbType.String, dottedPath, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, dataClassId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Byte, type, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@FoundMethodInstanceId", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = Convert.ToInt32(((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value, CultureInfo.InvariantCulture);
			if (num == 0)
			{
				methodInstanceId = Convert.ToUInt32(((IDbDataParameter)dbCommand.Parameters["@FoundMethodInstanceId"]).Value, CultureInfo.InvariantCulture);
				return methodInstanceId > 0U;
			}
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(typeof(IEntity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[] { "Id", dataClassId }));
			}
			TypeDescriptorAccessor.HandleDotNotationErrors(dottedPath, num);
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
		}

		// Token: 0x06021533 RID: 136499 RVA: 0x00B9252C File Offset: 0x00B9072C
		public override MetadataObjectStruct GetMetadataObjectById(uint methodInstanceId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			MetadataObjectStruct metadataObjectById = base.GetMetadataObjectById<MethodInstanceStruct>(methodInstanceId, false, partitionId, "proc_ar_GetMethodInstanceById", dbSessionWrapper);
			if (metadataObjectById != null)
			{
				return metadataObjectById;
			}
			MetadataObjectStruct metadataObjectById2;
			try
			{
				metadataObjectById2 = AssociationAccessor.Value.GetMetadataObjectById(methodInstanceId, performErrorCheck, partitionId, dbSessionWrapper);
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { methodInstanceId.ToString(CultureInfo.CurrentCulture) }));
			}
			return metadataObjectById2;
		}

		// Token: 0x06021534 RID: 136500 RVA: 0x00B925B0 File Offset: 0x00B907B0
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new MethodInstanceStruct();
		}

		// Token: 0x06021535 RID: 136501 RVA: 0x00B925B8 File Offset: 0x00B907B8
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			base.CheckCreateAccess(methodStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as MethodInstanceStruct, methodStruct as MethodStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021536 RID: 136502 RVA: 0x00B92604 File Offset: 0x00B90804
		private MetadataObjectStruct CreateInternal(MethodInstanceStruct rawValues, MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			ParameterStruct parameterStruct = null;
			if (rawValues.ReturnTypeDescriptorId != 0U)
			{
				TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(rawValues.ReturnTypeDescriptorId, methodStruct.PartitionId, dbSessionWrapper);
				parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
				if (parameterStruct.Direction == DirectionType.In)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), "rawValues.ReturnTypeDescriptorId");
				}
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateMethodInstance", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ReturnTypeDescriptorId", DbType.Int32, (rawValues.ReturnTypeDescriptorId != 0U) ? rawValues.ReturnTypeDescriptorId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Byte, rawValues.MethodInstanceType, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsDefault", DbType.Boolean, rawValues.IsDefault, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			EntityStruct entityStruct = null;
			if (num != 0)
			{
				entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			}
			if (num == -202 || num == -205 || num == -209 || num == -210 || num == -211 || num == -216)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MethodInstanceTypeExists"), new object[]
				{
					rawValues.MethodInstanceType.ToString(),
					entityStruct.Name,
					entityStruct.Id
				}));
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
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_NoInputParameter"), new object[]
				{
					rawValues.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}));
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
			if (num == -214)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_StreamAccessorReturnTypeDescriptorNotChildless"), new object[]
				{
					rawValues.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}), "rawValues.ReturnTypeDescriptorId");
			}
			if (num == -213)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_StreamAccessorReturnTypeDescriptorNotOnlyChild"), new object[]
				{
					rawValues.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}), "rawValues.ReturnTypeDescriptorId");
			}
			if (num == -215)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_IncorrectTimestampFilters"), new object[]
				{
					rawValues.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					rawValues.MethodInstanceType.ToString()
				}), "rawValues.ReturnTypeDescriptorId");
			}
			return this.PostCreate(dbCommand, 15, rawValues, methodStruct, dbSessionWrapper);
		}

		// Token: 0x06021537 RID: 136503 RVA: 0x00B92BD0 File Offset: 0x00B90DD0
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			MethodInstanceStruct methodInstanceStruct = metadataObjectStruct as MethodInstanceStruct;
			base.Update(methodInstanceStruct, dbSessionWrapper);
			ParameterStruct parameterStruct = null;
			if (methodInstanceStruct.ReturnTypeDescriptorId != 0U)
			{
				TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.PartitionId, dbSessionWrapper);
				parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateMethodInstanceById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, methodInstanceStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@ReturnTypeDescriptorId", DbType.Int32, (methodInstanceStruct.ReturnTypeDescriptorId != 0U) ? methodInstanceStruct.ReturnTypeDescriptorId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsDefault", DbType.Boolean, methodInstanceStruct.IsDefault, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Byte, methodInstanceStruct.MethodInstanceType, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 15, methodInstanceStruct, "Method", dbSessionWrapper);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			EntityStruct entityStruct = null;
			MethodStruct methodStruct = null;
			if (num != 0)
			{
				methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(methodInstanceStruct.MethodId, methodInstanceStruct.PartitionId, dbSessionWrapper);
				entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodInstanceStruct.Id, methodInstanceStruct.PartitionId, dbSessionWrapper);
			}
			if (num == -202 || num == -205 || num == -209 || num == -210 || num == -211 || num == -216)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MethodInstanceTypeExists"), new object[]
				{
					methodInstanceStruct.MethodInstanceType.ToString(),
					entityStruct.Name,
					entityStruct.Id
				}));
			}
			if (num == -203)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadReturnTypeDescriptor"), new object[] { methodInstanceStruct.Name, methodInstanceStruct.Id }), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", this.MetadataObjectType);
			}
			if (num == -217)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_NoInputParameter"), new object[]
				{
					methodInstanceStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					methodInstanceStruct.MethodInstanceType.ToString()
				}), methodInstanceStruct.Id, methodInstanceStruct.Name, "MethodInstanceType", this.MetadataObjectType);
			}
			if (num == -204)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", this.MetadataObjectType);
			}
			if (num == -206)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MissingReturnTypeDescriptor"), new object[]
				{
					methodInstanceStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					methodInstanceStruct.MethodInstanceType.ToString()
				}), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", this.MetadataObjectType);
			}
			if (num == -207)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldBeCollection"), new object[]
				{
					methodInstanceStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					methodInstanceStruct.MethodInstanceType.ToString()
				}), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", this.MetadataObjectType);
			}
			if (num == -208)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldNotBeCollection"), new object[]
				{
					methodInstanceStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					methodInstanceStruct.MethodInstanceType.ToString()
				}), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", this.MetadataObjectType);
			}
			if (num == -212)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorParameterRootTypeDescriptorShouldBeCollection"), new object[]
				{
					parameterStruct.Name,
					methodStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					methodInstanceStruct.MethodInstanceType.ToString()
				}), parameterStruct.Id, parameterStruct.Name, "RootTypeDescriptor", ParameterAccessor.Value.MetadataObjectType);
			}
			if (num == -214)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_StreamAccessorReturnTypeDescriptorNotChildless"), new object[]
				{
					methodInstanceStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					methodInstanceStruct.MethodInstanceType.ToString()
				}), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", this.MetadataObjectType);
			}
			if (num == -213)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_StreamAccessorReturnTypeDescriptorNotOnlyChild"), new object[]
				{
					methodInstanceStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					methodInstanceStruct.MethodInstanceType.ToString()
				}), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", this.MetadataObjectType);
			}
			if (num == -215)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_IncorrectTimestampFilters"), new object[]
				{
					methodInstanceStruct.Name,
					entityStruct.Name,
					entityStruct.Namespace,
					methodInstanceStruct.MethodInstanceType.ToString()
				}), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", this.MetadataObjectType);
			}
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache, methodInstanceStruct.PartitionId, dbSessionWrapper);
			return methodInstanceStruct;
		}

		// Token: 0x06021538 RID: 136504 RVA: 0x00B93274 File Offset: 0x00B91474
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			MethodInstanceStruct methodInstanceStruct = metadataObjectStruct as MethodInstanceStruct;
			base.Delete(methodInstanceStruct, dbSessionWrapper);
			this.DeleteInternal(methodInstanceStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache, methodInstanceStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021539 RID: 136505 RVA: 0x00B932BC File Offset: 0x00B914BC
		internal void DeleteInternal(MethodInstanceStruct methodInstanceStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodInstanceStruct == null)
			{
				throw new ArgumentNullException("methodInstanceStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteMethodInstanceById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, methodInstanceStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, methodInstanceStruct, dbSessionWrapper);
		}

		// Token: 0x0602153A RID: 136506 RVA: 0x00B93394 File Offset: 0x00B91594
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
			MetadataObjectStruct metadataObjectStruct = MethodInstanceParser.MergeXml<MethodInstanceStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (MethodInstanceStruct methodInstanceStruct2 in this.GetMethodInstancesForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
				{
					if (methodInstanceStruct2.Name.Equals(name))
					{
						return methodInstanceStruct2;
					}
				}
				return null;
			}, delegate(MethodInstanceStruct methodInstanceStruct)
			{
				this.ReadResources(methodInstanceStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			});
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x0602153B RID: 136507 RVA: 0x00B93488 File Offset: 0x00B91688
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
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x0602153C RID: 136508 RVA: 0x00B93708 File Offset: 0x00B91908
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
			return MethodInstanceParser.ReadXml<MethodInstanceStruct, ParameterStruct, TypeDescriptorStruct>(xmlReader, parseContext, packageContents, delegate(string returnParameterName)
			{
				foreach (ParameterStruct parameterStruct in ParameterAccessor.Value.GetParametersForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
				{
					if (parameterStruct.Name.Equals(returnParameterName))
					{
						return parameterStruct;
					}
				}
				return null;
			}, delegate(string returnTypeDescriptorName, ParameterStruct returnParameterStruct)
			{
				if (string.IsNullOrEmpty(returnTypeDescriptorName))
				{
					return TypeDescriptorAccessor.Value.GetRootTypeDescriptorForParameter(returnParameterStruct.Id, returnParameterStruct.PartitionId, dbSessionWrapper);
				}
				if (returnTypeDescriptorName[0] == '\0')
				{
					returnTypeDescriptorName = returnTypeDescriptorName.Substring(1);
					TypeDescriptorStruct[] typeDescriptorsByNameAndLevelForParameter = TypeDescriptorAccessor.Value.GetTypeDescriptorsByNameAndLevelForParameter(returnParameterStruct.Id, returnTypeDescriptorName, 0, returnParameterStruct.PartitionId, dbSessionWrapper);
					return typeDescriptorsByNameAndLevelForParameter[0];
				}
				return TypeDescriptorAccessor.Value.GetTypeDescriptorForDottedPath(returnParameterStruct.Id, returnTypeDescriptorName, returnParameterStruct.PartitionId, dbSessionWrapper);
			}, delegate(string name, string displayName, bool isCached, TypeDescriptorStruct returnTypeDescriptorStruct, MethodInstanceType miType, bool isDefault)
			{
				MethodInstanceStruct methodInstanceStruct2 = (MethodInstanceStruct)this.CreateInternal(new MethodInstanceStruct(0U, name, isCached, 0, miType, isDefault, methodStruct.Id, (returnTypeDescriptorStruct != null) ? returnTypeDescriptorStruct.Id : 0U, methodStruct.PartitionId), methodStruct as MethodStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(methodInstanceStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return methodInstanceStruct2;
			}, delegate(MethodInstanceStruct methodInstanceStruct)
			{
				this.ReadResources(methodInstanceStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			}, delegate
			{
				FilterDescriptorStruct[] filterDescriptorsForMethod = FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
				foreach (FilterDescriptorStruct filterDescriptorStruct in filterDescriptorsForMethod)
				{
					if (filterDescriptorStruct.FilterType == FilterType.Limit)
					{
						return true;
					}
				}
				return false;
			});
		}

		// Token: 0x0602153D RID: 136509 RVA: 0x00B93800 File Offset: 0x00B91A00
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			MethodInstanceStruct methodInstanceStruct = metadataObjectStruct as MethodInstanceStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("MethodInstance", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlWriter.WriteAttributeString("Type", methodInstanceStruct.MethodInstanceType.ToString());
				if (methodInstanceStruct.ReturnTypeDescriptorId != 0U)
				{
					TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.PartitionId, dbSessionWrapper);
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
								string text2 = Util.EscapeDotNotationPath(typeDescriptorStruct2.Name);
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
					if (methodInstanceStruct.IsDefault)
					{
						xmlWriter.WriteAttributeString("Default", XmlConvert.ToString(methodInstanceStruct.IsDefault));
					}
				}
			}
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			xmlWriter.WriteEndElement();
		}

		// Token: 0x0602153E RID: 136510 RVA: 0x00B93A5C File Offset: 0x00B91C5C
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			MethodInstanceStruct methodInstanceStruct = metadataObjectStruct as MethodInstanceStruct;
			methodInstanceStruct.MethodId = Convert.ToUInt32((int)reader["MethodId"], CultureInfo.InvariantCulture);
			if (Enum.IsDefined(typeof(MethodInstanceType), Convert.ToInt32(reader["Type"], CultureInfo.InvariantCulture)))
			{
				methodInstanceStruct.MethodInstanceType = (MethodInstanceType)Enum.ToObject(typeof(MethodInstanceType), (byte)reader["Type"]);
				methodInstanceStruct.ReturnTypeDescriptorId = ((reader["ReturnTypeDescriptorId"] != DBNull.Value) ? Convert.ToUInt32((int)reader["ReturnTypeDescriptorId"]) : 0U);
				methodInstanceStruct.IsDefault = (bool)reader["IsDefault"];
				return;
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(metadataObjectStruct.Id, metadataObjectStruct.Name, "MethodInstanceType", this.MetadataObjectType);
		}

		// Token: 0x0602153F RID: 136511 RVA: 0x00B93B57 File Offset: 0x00B91D57
		protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			return new MetadataObjectStruct[0];
		}

		// Token: 0x1700A861 RID: 43105
		// (get) Token: 0x06021540 RID: 136512 RVA: 0x00B93B5F File Offset: 0x00B91D5F
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IMethodInstance);
			}
		}

		// Token: 0x0401AFC5 RID: 110533
		private static MethodInstanceAccessor value;

		// Token: 0x0401AFC6 RID: 110534
		private static object syncRoot = new object();
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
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
	// Token: 0x0200388D RID: 14477
	internal class TypeDescriptorAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x06021802 RID: 137218 RVA: 0x00BAC5E2 File Offset: 0x00BAA7E2
		protected TypeDescriptorAccessor()
		{
		}

		// Token: 0x1700A89B RID: 43163
		// (get) Token: 0x06021803 RID: 137219 RVA: 0x00BAC5EC File Offset: 0x00BAA7EC
		public static TypeDescriptorAccessor Value
		{
			get
			{
				if (TypeDescriptorAccessor.value == null)
				{
					lock (TypeDescriptorAccessor.syncRoot)
					{
						if (TypeDescriptorAccessor.value == null)
						{
							TypeDescriptorAccessor.value = new TypeDescriptorAccessor();
						}
					}
				}
				return TypeDescriptorAccessor.value;
			}
		}

		// Token: 0x06021804 RID: 137220 RVA: 0x00BAC644 File Offset: 0x00BAA844
		public TypeDescriptorStruct[] GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
		{
			IList<TypeDescriptorStruct> list = new List<TypeDescriptorStruct>(5);
			if ((short)(typeDescriptorStruct.Flags & (TypeDescriptorFlags)16384) == 16384)
			{
				this.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct, list, 0U, dbSessionWrapper);
			}
			TypeDescriptorStruct[] array = new TypeDescriptorStruct[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06021805 RID: 137221 RVA: 0x00BAC68C File Offset: 0x00BAA88C
		protected void GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct root, IList<TypeDescriptorStruct> collector, uint recursionLevel, DbSessionWrapper dbSessionWrapper)
		{
			if (recursionLevel > 20U)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MaxTypeDescriptorNestingLevel_Exceeded"), new object[] { root.Id, 20U }));
			}
			if ((short)(root.Flags & (TypeDescriptorFlags)16384) != 16384)
			{
				return;
			}
			if (root.IdentifierId != 0U || (root.IdentifierReferenceName != null && root.IdentifierReferenceEntityName != null && root.IdentifierReferenceEntityNamespace != null))
			{
				collector.Add(root);
			}
			foreach (TypeDescriptorStruct typeDescriptorStruct in this.GetChildTypeDescriptorsForTypeDescriptor(root.Id, root.PartitionId, dbSessionWrapper))
			{
				if ((short)(typeDescriptorStruct.Flags & (TypeDescriptorFlags)16384) != 16384)
				{
					this.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct, collector, recursionLevel + 1U, dbSessionWrapper);
				}
			}
		}

		// Token: 0x06021806 RID: 137222 RVA: 0x00BAC764 File Offset: 0x00BAA964
		public TypeDescriptorStruct[] GetFieldTypeDescriptorsByMethodInstance(string methodInstanceName, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodInstanceName == null)
			{
				throw new ArgumentNullException("methodInstanceName");
			}
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			ULS.SendTraceTag(962999860U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new string[] { "Calling GetFieldTypeDescriptorsForMethodInstance with MethodInstanceName ", methodInstanceName, " on Entity with Name ", entityStruct.Name, " and Namespace ", entityStruct.Namespace }));
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetViewByMethodInstance", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodInstanceName", DbType.String, methodInstanceName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, entityStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			TypeDescriptorStruct[] array = this.CreateTStructs<TypeDescriptorStruct>(dbSessionWrapper, dbCommand, false, entityStruct.PartitionId);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -200)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldTypeDescriptorCollection_Sql_200"), new object[] { entityStruct.Name, entityStruct.Namespace }), MethodInstanceAccessor.Value.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[] { "MethodInstance.Name", methodInstanceName }));
			}
			if (num == -201)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldTypeDescriptorCollection_Sql_201"), new object[] { "MethodInstance.Name", methodInstanceName, entityStruct.Name, entityStruct.Namespace }));
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
			return array;
		}

		// Token: 0x06021807 RID: 137223 RVA: 0x00BAC994 File Offset: 0x00BAAB94
		public TypeDescriptorStruct GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999862U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetRootTypeDescriptorForParameter for Parameter with Id " + parameterId);
			if (parameterId == 0U)
			{
				throw new ArgumentOutOfRangeException("parameterId");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetRootTypeDescriptorForParameter", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, parameterId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			TypeDescriptorStruct typeDescriptorStruct2;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				int num = Convert.ToInt32(((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value, CultureInfo.InvariantCulture);
				if (num == -2)
				{
					throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { parameterId.ToString(CultureInfo.CurrentCulture) }));
				}
				if (num != 0)
				{
					throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
				}
				bool flag = dataReader.Read();
				if (flag)
				{
					TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)this.CreateStruct();
					this.FillStruct(typeDescriptorStruct, dataReader);
					typeDescriptorStruct2 = typeDescriptorStruct;
				}
				else
				{
					typeDescriptorStruct2 = null;
				}
			}
			return typeDescriptorStruct2;
		}

		// Token: 0x06021808 RID: 137224 RVA: 0x00BACB20 File Offset: 0x00BAAD20
		public TypeDescriptorStruct[] GetChildTypeDescriptorsForTypeDescriptor(uint typeDescriptorId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (typeDescriptorId == 0U)
			{
				throw new ArgumentOutOfRangeException("typeDescriptorId");
			}
			ULS.SendTraceTag(962999863U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetChildTypeDescriptorsForTypeDescriptor for TypeDescriptor with Id " + typeDescriptorId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetChildTypeDescriptorsForTypeDescriptorWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@ParentTypeDescriptorId", DbType.Int32, typeDescriptorId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<TypeDescriptorStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x06021809 RID: 137225 RVA: 0x00BACBAC File Offset: 0x00BAADAC
		public TypeDescriptorStruct GetTypeDescriptorForDottedPath(uint parentId, string dottedPath, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (parentId == 0U)
			{
				throw new ArgumentOutOfRangeException("parentId");
			}
			if (string.IsNullOrEmpty(dottedPath))
			{
				throw new ArgumentNullException("dottedPath");
			}
			ULS.SendTraceTag(1714842465U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetTypeDescriptorForDottedPath for TypeDescriptor or Parameter with Id " + parentId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetTypeDescriptorForDottedPath", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@ParentTypeDescriptorOrParameterId", DbType.Int32, parentId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@DottedPath", DbType.String, dottedPath, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			TypeDescriptorStruct typeDescriptorStruct2;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				int num = Convert.ToInt32(((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value, CultureInfo.InvariantCulture);
				if (num != 0)
				{
					TypeDescriptorAccessor.HandleDotNotationErrors(dottedPath, num);
					throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
				}
				bool flag = dataReader.Read();
				if (!flag)
				{
					throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[] { "DottedPath=", dottedPath }));
				}
				TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)this.CreateStruct();
				this.FillStruct(typeDescriptorStruct, dataReader);
				typeDescriptorStruct2 = typeDescriptorStruct;
			}
			return typeDescriptorStruct2;
		}

		// Token: 0x0602180A RID: 137226 RVA: 0x00BACD5C File Offset: 0x00BAAF5C
		internal static void HandleDotNotationErrors(string dottedPath, int errorCode)
		{
			if (errorCode > 0)
			{
				return;
			}
			int num = -errorCode % 100;
			int num2 = -errorCode / 100;
			if (num == 1)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TypeDescriptorMismatch"), new object[] { dottedPath.Substring(0, num2) }));
			}
			if (num == 2)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEscapeChar"), new object[]
				{
					dottedPath,
					dottedPath[num2 - 1],
					num2 - 1
				}));
			}
			if (num == 3)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_IndexerInvalidFollow"), new object[]
				{
					dottedPath,
					dottedPath[num2 - 1],
					num2 - 1
				}));
			}
			if (num == 4)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_CharacterInIndexer"), new object[]
				{
					dottedPath,
					dottedPath[num2 - 1],
					num2 - 1
				}));
			}
			if (num == 5)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ZeroLengthToken"), new object[]
				{
					dottedPath,
					num2 - 1
				}));
			}
			if (num == 7)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEnd"), new object[]
				{
					dottedPath,
					dottedPath[dottedPath.Length - 1]
				}));
			}
			if (num == 8)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TypeDescriptorMismatch"), new object[] { dottedPath.Substring(0, num2) }));
			}
			if (num == 9)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TypeDescriptorMismatch"), new object[] { dottedPath.Substring(0, num2) }));
			}
		}

		// Token: 0x0602180B RID: 137227 RVA: 0x00BACF98 File Offset: 0x00BAB198
		public TypeDescriptorStruct[] GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (filterDescriptorId == 0U)
			{
				throw new ArgumentOutOfRangeException("filterDescriptorId");
			}
			ULS.SendTraceTag(962999864U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetChildTypeDescriptorsForFilterDescriptor for FilterDescriptor with Id " + filterDescriptorId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetTypeDescriptorsForFilterDescriptorWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@FilterDescriptorId", DbType.Int32, filterDescriptorId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<TypeDescriptorStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x0602180C RID: 137228 RVA: 0x00BAD024 File Offset: 0x00BAB224
		public TypeDescriptorStruct[] GetTypeDescriptorsByNameAndLevelForParameter(uint parameterId, string name, int level, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999865U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new object[] { "Calling GetTypeDescriptorsByNameAndLevelForParameter for Name ", name, " and Parameter with Id ", parameterId }));
			if (parameterId == 0U)
			{
				throw new ArgumentOutOfRangeException("parameterId");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (level < 0)
			{
				throw new ArgumentOutOfRangeException("level");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetTypeDescriptorsByNameAndParameter", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, parameterId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Name", DbType.String, name, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			TypeDescriptorStruct[] array = this.CreateTStructs<TypeDescriptorStruct>(dbSessionWrapper, dbCommand, false, partitionId);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[] { parameterId }), null, "Id=" + parameterId);
			}
			return array;
		}

		// Token: 0x0602180D RID: 137229 RVA: 0x00BAD180 File Offset: 0x00BAB380
		public uint GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
		{
			uint num = 0U;
			for (uint num2 = typeDescriptorStruct.ParentTypeDescriptorId; num2 != 0U; num2 = typeDescriptorStruct.ParentTypeDescriptorId)
			{
				num += 1U;
				typeDescriptorStruct = (TypeDescriptorStruct)base.GetMetadataObjectById(typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			}
			return num;
		}

		// Token: 0x0602180E RID: 137230 RVA: 0x00BAD1C1 File Offset: 0x00BAB3C1
		public override MetadataObjectStruct GetMetadataObjectById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<TypeDescriptorStruct>(typeDescriptorId, performErrorCheck, partitionId, "proc_ar_GetTypeDescriptorById", dbSessionWrapper);
		}

		// Token: 0x0602180F RID: 137231 RVA: 0x00BAD1D4 File Offset: 0x00BAB3D4
		public DefaultValueStruct[] GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (typeDescriptorId == 0U)
			{
				throw new ArgumentOutOfRangeException("typeDescriptorId");
			}
			ULS.SendTraceTag(962999905U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetDefaultValuesForTypeDescriptor for TypeDescriptor with Id " + typeDescriptorId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetDefaultValuesForTypeDescriptor", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@TypeDescriptorId", DbType.Int32, typeDescriptorId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			IList<DefaultValueStruct> list = new List<DefaultValueStruct>();
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				int num = 0;
				while (dataReader.Read())
				{
					try
					{
						list.Add(new DefaultValueStruct(typeDescriptorId, Convert.ToUInt32((int)dataReader["MethodInstanceId"]), (string)dataReader["MethodInstanceName"], SqlVariantFormatter.FromSqlVariant(dataReader["Value"])));
					}
					catch (SerializationException)
					{
						TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)this.GetMetadataObjectById(typeDescriptorId, true, partitionId, dbSessionWrapper);
						throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadDefaultValue"), new object[] { typeDescriptorStruct.Name, typeDescriptorStruct.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "DefaultValue", this.MetadataObjectType);
					}
					num++;
				}
			}
			int num2 = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num2 == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { typeDescriptorId.ToString(CultureInfo.CurrentCulture) }));
			}
			if (num2 != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num2 }), this.MetadataObjectType);
			}
			DefaultValueStruct[] array = new DefaultValueStruct[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06021810 RID: 137232 RVA: 0x00BAD428 File Offset: 0x00BAB628
		public void SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (defaultValueStruct == null)
			{
				throw new ArgumentNullException("defaultValueStruct");
			}
			string text = defaultValueStruct.SerializableForm as string;
			if (text != null && text.Length > 8000)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueTooLong"), "defaultValue");
			}
			TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)base.GetMetadataObjectById(defaultValueStruct.TypeDescriptorId, partitionId, dbSessionWrapper);
			if (!this.GetAccessControlList(typeDescriptorStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226476U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(this.GetAccessControlList(typeDescriptorStruct, dbSessionWrapper), this.MetadataObjectType, typeDescriptorStruct.Name));
				throw new AccessDeniedException(this.MetadataObjectType, typeDescriptorStruct.Name, ExceptionHelper.Instance);
			}
			this.SetDefaultValuesForTypeDescriptorInternal(defaultValueStruct, partitionId, dbSessionWrapper);
		}

		// Token: 0x06021811 RID: 137233 RVA: 0x00BAD4E8 File Offset: 0x00BAB6E8
		internal void SetDefaultValuesForTypeDescriptorInternal(DefaultValueStruct defaultValueStruct, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (defaultValueStruct == null)
			{
				throw new ArgumentNullException("defaultValueStruct");
			}
			string text = defaultValueStruct.SerializableForm as string;
			if (text != null && text.Length > 8000)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueTooLong"), "defaultValue");
			}
			TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)base.GetMetadataObjectById(defaultValueStruct.TypeDescriptorId, partitionId, dbSessionWrapper);
			object obj = defaultValueStruct.SerializableForm;
			ULS.SendTraceTag(962999906U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new object[]
			{
				"Calling SetDefaultValuesForTypeDescriptor for TypeDescriptor with Id ",
				defaultValueStruct.TypeDescriptorId,
				" and MethodInstance with Id ",
				defaultValueStruct.MethodInstanceId,
				" and value ",
				string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { obj })
			}));
			if (obj != null && obj != DBNull.Value)
			{
				obj = SqlVariantFormatter.ToSqlVariant(obj);
			}
			else
			{
				obj = DBNull.Value;
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetDefaultValuesForTypeDescriptor", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@TypeDescriptorId", DbType.Int32, defaultValueStruct.TypeDescriptorId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodInstanceId", DbType.Int32, defaultValueStruct.MethodInstanceId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Value", DbType.Object, (obj != null) ? obj : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				ULS.SendTraceTag(962999907U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Created default value '" + string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { obj }) + "'");
				return;
			}
			if (num == -600)
			{
				MetadataObjectStruct metadataObjectById = MethodInstanceAccessor.Value.GetMetadataObjectById(defaultValueStruct.MethodInstanceId, partitionId, dbSessionWrapper);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueInvalid"), new object[] { typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById.Name, metadataObjectById.Id }));
			}
			if (num == -3)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_ExceededMetadataObjectLimit"), new object[] { 15, "DefaultValue", "TypeDescriptor" }), this.MetadataObjectType, 15);
			}
			if (num == -2)
			{
				MetadataObjectStruct metadataObjectById2 = MethodInstanceAccessor.Value.GetMetadataObjectById(defaultValueStruct.MethodInstanceId, partitionId, dbSessionWrapper);
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueCantBeAdded"), new object[] { typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById2.Name, defaultValueStruct.MethodInstanceId }), this.MetadataObjectType, "Id=" + typeDescriptorStruct.Id);
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
		}

		// Token: 0x06021812 RID: 137234 RVA: 0x00BAD88C File Offset: 0x00BABA8C
		public void DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (typeDescriptorId == 0U)
			{
				throw new ArgumentOutOfRangeException("typeDescriptorId");
			}
			if (methodInstanceId == 0U)
			{
				throw new ArgumentOutOfRangeException("methodInstanceId");
			}
			MetadataObjectStruct metadataObjectById = base.GetMetadataObjectById(typeDescriptorId, partitionId, dbSessionWrapper);
			if (!this.GetAccessControlList(metadataObjectById, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226477U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(this.GetAccessControlList(metadataObjectById, dbSessionWrapper), this.MetadataObjectType, metadataObjectById.Name));
				throw new AccessDeniedException(this.MetadataObjectType, metadataObjectById.Name, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962999908U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new object[] { "Calling DeleteDefaultValuesForTypeDescriptor for TypeDescriptor with Id ", typeDescriptorId, " and MethodInstance with Id ", methodInstanceId }));
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteDefaultValue", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@TypeDescriptorId", DbType.Int32, typeDescriptorId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodInstanceId", DbType.Int32, methodInstanceId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, typeDescriptorId, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				ULS.SendTraceTag(962999909U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new object[] { "Deleted default value for TypeDescriptor with Id ", typeDescriptorId, " and MethodInstance with Id ", methodInstanceId }));
				return;
			}
			if (num == -2)
			{
				MetadataObjectStruct metadataObjectById2 = MethodInstanceAccessor.Value.GetMetadataObjectById(methodInstanceId, partitionId, dbSessionWrapper);
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueCantBeAdded"), new object[] { metadataObjectById.Name, metadataObjectById.Id, metadataObjectById2.Name, methodInstanceId }), this.MetadataObjectType, "Id=" + metadataObjectById.Id);
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
		}

		// Token: 0x06021813 RID: 137235 RVA: 0x00BADB03 File Offset: 0x00BABD03
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x06021814 RID: 137236 RVA: 0x00BADB0C File Offset: 0x00BABD0C
		public TypeDescriptorStruct Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
		{
			if (parameterStruct == null)
			{
				throw new ArgumentNullException("parameterStruct");
			}
			base.CheckCreateAccess(parameterStruct, dbSessionWrapper);
			TypeDescriptorStruct typeDescriptorStruct = this.CreateInternal(rawValues, parentTypeDescriptorStruct, parameterStruct, bdcServiceApplication, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return typeDescriptorStruct;
		}

		// Token: 0x06021815 RID: 137237 RVA: 0x00BADB54 File Offset: 0x00BABD54
		private ITypeReflector GetTypeReflector(ParameterStruct ps, DbSessionWrapper dbSessionWrapper)
		{
			return (ITypeReflector)Activator.CreateInstance(Type.GetType(ParameterAccessor.Value.GetTypeReflectorTypeNameForParameter(ps, dbSessionWrapper), true), true);
		}

		// Token: 0x06021816 RID: 137238 RVA: 0x00BADB80 File Offset: 0x00BABD80
		private TypeDescriptorStruct CreateInternal(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
		{
			if (parameterStruct == null)
			{
				throw new ArgumentNullException("parameterStruct");
			}
			if (string.IsNullOrEmpty(rawValues.TypeName))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadTypeName"), "rawValues.TypeName");
			}
			if (rawValues.TypeName.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeNameTooLong"), "rawValues.TypeName");
			}
			if (rawValues.LobName != null && rawValues.LobName.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "TypeDescriptor" }), "rawValues.LobName");
			}
			if (parentTypeDescriptorStruct != null)
			{
				MetadataObjectStruct metadataObjectById = ParameterAccessor.Value.GetMetadataObjectById(parentTypeDescriptorStruct.ParameterId, parentTypeDescriptorStruct.PartitionId, dbSessionWrapper);
				if (metadataObjectById.Id != parameterStruct.Id)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ParentFromSameParameter"), new object[]
					{
						parentTypeDescriptorStruct.Name,
						parentTypeDescriptorStruct.Id,
						rawValues.Name,
						Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown")
					}), "rawValues.ParentTypeDescriptorId");
				}
			}
			LobSystemStruct lobSystemStructForParameterStruct = base.GetLobSystemStructForParameterStruct(parameterStruct, dbSessionWrapper);
			if (lobSystemStructForParameterStruct.SystemType != SystemType.DotNetAssembly)
			{
				ITypeReflector typeReflector = this.GetTypeReflector(parameterStruct, dbSessionWrapper);
				try
				{
					ILobSystemStruct lobSystemStruct = new ApplicationServerLobSystemStruct(lobSystemStructForParameterStruct, Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStructForParameterStruct, dbSessionWrapper), true), null, bdcServiceApplication);
					typeReflector.ResolveDotNetType(rawValues.TypeName, lobSystemStruct);
				}
				catch (TypeLoadException ex)
				{
					MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
					EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeLoadDetailed"), new object[] { rawValues.TypeName, parameterStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace }), ex);
				}
				catch (FileNotFoundException ex2)
				{
					MethodStruct methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
					EntityStruct entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileNotFoundDetailed"), new object[] { rawValues.TypeName, parameterStruct.Name, methodStruct2.Name, entityStruct2.Name, entityStruct2.Namespace }), ex2);
				}
				catch (FileLoadException ex3)
				{
					MethodStruct methodStruct3 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
					EntityStruct entityStruct3 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct3.EntityId, methodStruct3.PartitionId, dbSessionWrapper);
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileLoadDetailed"), new object[] { rawValues.TypeName, parameterStruct.Name, methodStruct3.Name, entityStruct3.Name, entityStruct3.Namespace }), ex3);
				}
			}
			if (string.IsNullOrEmpty(rawValues.LobName))
			{
				rawValues.LobName = rawValues.Name;
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateTypeDescriptor", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@TypeName", DbType.String, rawValues.TypeName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LobName", DbType.String, rawValues.LobName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Flags", DbType.Int16, rawValues.Flags, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ParameterId", DbType.Int32, rawValues.ParameterId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@FilterDescriptorId", DbType.Int32, (rawValues.FilterDescriptorId != 0U) ? rawValues.FilterDescriptorId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ParentTypeDescriptorId", DbType.Int32, (parentTypeDescriptorStruct != null) ? parentTypeDescriptorStruct.Id : DBNull.Value, dbCommand);
			this.ConstructIdentifierParameters(dbCommand, rawValues);
			this.ConstructAssociationParameters(dbCommand, rawValues);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -302)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_MultipleRoots"), new object[]
				{
					rawValues.Name,
					Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
					parameterStruct.Name,
					parameterStruct.Id
				}), "rawValues.ParentTypeDescriptorId");
			}
			if (num == -303)
			{
				MetadataObjectStruct metadataObjectById2 = FilterDescriptorAccessor.Value.GetMetadataObjectById(rawValues.FilterDescriptorId, rawValues.PartitionId, dbSessionWrapper);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptor"), new object[] { metadataObjectById2.Name, metadataObjectById2.Id }), "rawValues.FilterDescriptorId");
			}
			if (num == -305)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ConsecutiveIsCollections"), new object[]
				{
					rawValues.Name,
					Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
					parameterStruct.Name,
					parameterStruct.Id
				}), "rawValues.Flags");
			}
			if (num == -306)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), new object[]
				{
					rawValues.Name,
					Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
					parameterStruct.Name,
					parameterStruct.Id
				}), "rawValues.Flags");
			}
			if (num == -3)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_ExceededMetadataObjectLimit"), new object[] { 20, "TypeDescriptor", "FilterDescriptor" }), this.MetadataObjectType, 20);
			}
			if (num == -309)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ReadonlyTypeDescriptorOnInParameter"), new object[]
				{
					rawValues.Name,
					Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
					parameterStruct.Name,
					parameterStruct.Id
				}), "rawValues.Flags");
			}
			return (TypeDescriptorStruct)this.PostCreate(dbCommand, 300, rawValues, (parentTypeDescriptorStruct != null) ? parentTypeDescriptorStruct : parameterStruct, dbSessionWrapper);
		}

		// Token: 0x06021817 RID: 137239 RVA: 0x00BAE2FC File Offset: 0x00BAC4FC
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
			base.Update(typeDescriptorStruct, dbSessionWrapper);
			this.UpdateInternal(typeDescriptorStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			return typeDescriptorStruct;
		}

		// Token: 0x06021818 RID: 137240 RVA: 0x00BAE344 File Offset: 0x00BAC544
		private void UpdateInternal(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateTypeDescriptorById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, typeDescriptorStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@TypeName", DbType.String, typeDescriptorStruct.TypeName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LobName", DbType.String, typeDescriptorStruct.LobName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Rules", DbType.String, typeDescriptorStruct.SerializedRules, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Flags", DbType.Int16, typeDescriptorStruct.Flags, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@FilterDescriptorId", DbType.Int32, (typeDescriptorStruct.FilterDescriptorId != 0U) ? typeDescriptorStruct.FilterDescriptorId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ParentTypeDescriptorId", DbType.Int32, (typeDescriptorStruct.ParentTypeDescriptorId != 0U) ? typeDescriptorStruct.ParentTypeDescriptorId : DBNull.Value, dbCommand);
			this.ConstructIdentifierParameters(dbCommand, typeDescriptorStruct);
			this.ConstructAssociationParameters(dbCommand, typeDescriptorStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@ContainsFilterDescriptor", DbType.Boolean, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ContainsIdentifier", DbType.Boolean, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ContainsReadOnly", DbType.Boolean, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ChildrenContainRules", DbType.Boolean, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				typeDescriptorStruct.ContainsFilterDescriptor = (bool)((IDbDataParameter)dbCommand.Parameters["@ContainsFilterDescriptor"]).Value;
				typeDescriptorStruct.ContainsIdentifier = (bool)((IDbDataParameter)dbCommand.Parameters["@ContainsIdentifier"]).Value;
				typeDescriptorStruct.ContainsReadOnly = (bool)((IDbDataParameter)dbCommand.Parameters["@ContainsReadOnly"]).Value;
				typeDescriptorStruct.ChildrenContainRules = (bool)((IDbDataParameter)dbCommand.Parameters["@ChildrenContainRules"]).Value;
			}
			else
			{
				if (num == -302)
				{
					MetadataObjectStruct metadataObjectById = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_MultipleRoots"), new object[] { typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById.Name, metadataObjectById.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Flags", this.MetadataObjectType);
				}
				if (num == -305)
				{
					MetadataObjectStruct metadataObjectById2 = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ConsecutiveIsCollections"), new object[] { typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById2.Name, metadataObjectById2.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Flags", this.MetadataObjectType);
				}
				if (num == -306)
				{
					MetadataObjectStruct metadataObjectById3 = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), new object[] { typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById3.Name, metadataObjectById3.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Flags", this.MetadataObjectType);
				}
				if (num == -303)
				{
					MetadataObjectStruct metadataObjectById4 = FilterDescriptorAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptor"), new object[] { metadataObjectById4.Name, metadataObjectById4.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "FilterDescriptor", this.MetadataObjectType);
				}
				if (num == -304)
				{
					MetadataObjectStruct metadataObjectById5 = base.GetMetadataObjectById(typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ParentFromSameParameter"), new object[] { metadataObjectById5.Name, metadataObjectById5.Id, typeDescriptorStruct.Name, typeDescriptorStruct.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Parent", this.MetadataObjectType);
				}
				if (num == -300)
				{
					MetadataObjectStruct metadataObjectById6 = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_NestDepth"), new object[] { typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById6.Name, metadataObjectById6.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Parent", this.MetadataObjectType);
				}
				if (num == -309)
				{
					MetadataObjectStruct metadataObjectById7 = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ReadonlyTypeDescriptorOnInParameter"), new object[] { typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById7.Name, metadataObjectById7.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Flags", this.MetadataObjectType);
				}
			}
			this.PostUpdate(dbCommand, 20, typeDescriptorStruct, "FilterDescriptor", dbSessionWrapper);
		}

		// Token: 0x06021819 RID: 137241 RVA: 0x00BAE978 File Offset: 0x00BACB78
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
			base.Delete(typeDescriptorStruct, dbSessionWrapper);
			this.DeleteInternal(typeDescriptorStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x0602181A RID: 137242 RVA: 0x00BAE9C0 File Offset: 0x00BACBC0
		internal void DeleteInternal(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (typeDescriptorStruct == null)
			{
				throw new ArgumentNullException("typeDescriptorStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteTypeDescriptorById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, typeDescriptorStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, typeDescriptorStruct, dbSessionWrapper);
		}

		// Token: 0x0602181B RID: 137243 RVA: 0x00BAEA04 File Offset: 0x00BACC04
		internal void ConstructIdentifierParameters(IDbCommand cmd, TypeDescriptorStruct rawValues)
		{
			DbObjectFactory.Value.CreateProviderDataParameter("@IdentifierId", DbType.Int32, (rawValues.IdentifierId != 0U) ? rawValues.IdentifierId : DBNull.Value, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@_IdentifierName", DbType.String, (rawValues.IdentifierId == 0U) ? rawValues.IdentifierReferenceName : DBNull.Value, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@_IdentifierEntityName", DbType.String, (rawValues.IdentifierId == 0U) ? rawValues.IdentifierReferenceEntityName : DBNull.Value, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@_IdentifierEntityNamespace", DbType.String, (rawValues.IdentifierId == 0U) ? rawValues.IdentifierReferenceEntityNamespace : DBNull.Value, cmd);
		}

		// Token: 0x0602181C RID: 137244 RVA: 0x00BAEAB8 File Offset: 0x00BACCB8
		internal void ConstructAssociationParameters(IDbCommand cmd, TypeDescriptorStruct rawValues)
		{
			DbObjectFactory.Value.CreateProviderDataParameter("@AssociationId", DbType.Int32, (rawValues.AssociationId != 0U) ? rawValues.AssociationId : DBNull.Value, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationName", DbType.String, (rawValues.AssociationId == 0U) ? rawValues.AssociationReferenceName : DBNull.Value, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationEntityName", DbType.String, (rawValues.AssociationId == 0U) ? rawValues.AssociationReferenceEntityName : DBNull.Value, cmd);
			DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationEntityNamespace", DbType.String, (rawValues.AssociationId == 0U) ? rawValues.AssociationReferenceEntityNamespace : DBNull.Value, cmd);
		}

		// Token: 0x0602181D RID: 137245 RVA: 0x00BAEB6A File Offset: 0x00BACD6A
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct typeDescriptorStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x0602181E RID: 137246 RVA: 0x00BAECB4 File Offset: 0x00BACEB4
		public TypeDescriptorStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parent, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parameterStruct == null)
			{
				throw new ArgumentNullException("parameterStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			TypeDescriptorStruct typeDescriptorStruct3 = TypeDescriptorParser.MergeXml<ParameterStruct, TypeDescriptorStruct>(xmlReader, parseContext, packageContents, parameterStruct, parent, (string name) => this.GetRootTypeDescriptorForParameter(parameterStruct.Id, parameterStruct.PartitionId, dbSessionWrapper), delegate(string name)
			{
				foreach (TypeDescriptorStruct typeDescriptorStruct2 in this.GetChildTypeDescriptorsForTypeDescriptor(parent.Id, parent.PartitionId, dbSessionWrapper))
				{
					if (typeDescriptorStruct2.Name.Equals(name))
					{
						return typeDescriptorStruct2;
					}
				}
				return null;
			}, delegate(TypeDescriptorStruct typeDescriptorStruct, IList<InterpretedRule> rules)
			{
				this.ReadResources(typeDescriptorStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
				this.ReadXmlDefaultValues(typeDescriptorStruct, xmlReader, parseContext, parameterStruct, settingId, bdcServiceApplication, dbSessionWrapper, packageContents);
			}, (ParameterStruct parameterStruct3, TypeDescriptorStruct parent3) => TypeDescriptorAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, parameterStruct3, parent3, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, typeDescriptorStruct3.PartitionId, dbSessionWrapper);
			return typeDescriptorStruct3;
		}

		// Token: 0x0602181F RID: 137247 RVA: 0x00BAEDE1 File Offset: 0x00BACFE1
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct typeDescriptorStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x06021820 RID: 137248 RVA: 0x00BAEDE8 File Offset: 0x00BACFE8
		public TypeDescriptorStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parent, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parameterStruct == null)
			{
				throw new ArgumentNullException("parameterStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (bdcServiceApplication == null)
			{
				throw new ArgumentNullException("bdcServiceApplication");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			base.CheckCreateAccess(parameterStruct, dbSessionWrapper);
			TypeDescriptorStruct typeDescriptorStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, parameterStruct, parent, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			return typeDescriptorStruct;
		}

		// Token: 0x06021821 RID: 137249 RVA: 0x00BAEE8A File Offset: 0x00BAD08A
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct typeDescriptorStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x06021822 RID: 137250 RVA: 0x00BAF480 File Offset: 0x00BAD680
		internal TypeDescriptorStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parent, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parameterStruct == null)
			{
				throw new ArgumentNullException("parameterStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (bdcServiceApplication == null)
			{
				throw new ArgumentNullException("bdcServiceApplication");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return TypeDescriptorParser.ReadXml<ParameterStruct, TypeDescriptorStruct, ParserIdentifierReference, FilterDescriptorStruct, ParserAssociationReference, ParserEntityReference>(xmlReader, parseContext, packageContents, parameterStruct, parent, (string identifierEntityNamespace, string identifierEntityName) => ParserEntityReference.Create(identifierEntityNamespace, identifierEntityName, parameterStruct, dbSessionWrapper), (string identifierName, ParserEntityReference entityReference) => new ParserIdentifierReference
			{
				EntityReference = entityReference,
				IdentifierName = identifierName
			}, delegate(string filterDescriptorName, ParameterStruct parameterStruct2)
			{
				MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct2.MethodId, parameterStruct2.PartitionId, dbSessionWrapper);
				foreach (FilterDescriptorStruct filterDescriptorStruct in FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
				{
					if (filterDescriptorStruct.Name.Equals(filterDescriptorName))
					{
						return filterDescriptorStruct;
					}
				}
				EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptorName"), new object[] { filterDescriptorName, parameterStruct2.Name, methodStruct.Name, entityStruct.Namespace }));
			}, (string associationEntityNamespace, string associationEntityName) => ParserEntityReference.Create(associationEntityNamespace, associationEntityName, parameterStruct, dbSessionWrapper), (string foreignIdentifierAssociationName, ParserEntityReference associationEntityReference) => new ParserAssociationReference
			{
				AssociationName = foreignIdentifierAssociationName,
				EntityReference = associationEntityReference
			}, delegate(string name, string displayName, bool isCached, string typeName, string accessorName, TypeDescriptorFlags flags, ParserIdentifierReference identifierReference, FilterDescriptorStruct filterDescriptor, ParserAssociationReference associationReference)
			{
				TypeDescriptorStruct typeDescriptorStruct2 = new TypeDescriptorStruct(0U, name, isCached, 0, typeName, accessorName, flags, false, false, false, parameterStruct.Id, 0U, (filterDescriptor != null) ? filterDescriptor.Id : 0U, 0U, 0U, (associationReference != null) ? associationReference.AssociationName : null, (associationReference != null) ? associationReference.EntityReference.Name : null, (associationReference != null) ? associationReference.EntityReference.Namespace : null, (identifierReference != null) ? identifierReference.IdentifierName : null, (identifierReference != null) ? identifierReference.EntityReference.Name : null, (identifierReference != null) ? identifierReference.EntityReference.Namespace : null, parameterStruct.PartitionId);
				typeDescriptorStruct2 = this.CreateInternal(typeDescriptorStruct2, parent, parameterStruct, bdcServiceApplication, dbSessionWrapper);
				this.SaveLocalizedNameInternal(typeDescriptorStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return typeDescriptorStruct2;
			}, delegate(TypeDescriptorStruct typeDescriptorStruct, IList<InterpretedRule> rules)
			{
				this.ReadResources(typeDescriptorStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
				this.ReadXmlInterpretation(typeDescriptorStruct, xmlReader, parseContext, parameterStruct, rules, null, bdcServiceApplication, dbSessionWrapper, packageContents);
				this.ReadXmlDefaultValues(typeDescriptorStruct, xmlReader, parseContext, parameterStruct, null, bdcServiceApplication, dbSessionWrapper, packageContents);
			}, (ParameterStruct parameter3, TypeDescriptorStruct parent3) => TypeDescriptorAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, parameter3, parent3, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), delegate(IList<InterpretedRule> rules, TypeDescriptorStruct td)
			{
				string text = td.TypeName;
				string typeName = td.TypeName;
				Type type = Type.GetType(typeName);
				MethodStruct methodStruct2 = null;
				EntityStruct entityStruct2 = null;
				int num = 0;
				bool flag = false;
				bool flag2 = true;
				do
				{
					if (flag2 && (type == typeof(DateTime) || type == typeof(DateTime?)))
					{
						if (rules.Count <= num || rules[num].GetType() != typeof(DateTimeNormalize))
						{
							rules.Insert(num, new DateTimeNormalize(DateTimeKind.Utc));
							flag = true;
						}
						flag2 = false;
					}
					if (num < rules.Count)
					{
						text = typeName;
						if (type != null && !rules[num].CanApplyToType(type))
						{
							if (methodStruct2 == null)
							{
								methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
								entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
							}
							parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_RuleTypeMismatch"), new object[] { td.Name, parameterStruct.Name, methodStruct2.Name, entityStruct2.Name, entityStruct2.Namespace, num, type.FullName }));
						}
						rules[num].ApplyToTypeName(ref typeName);
						type = Type.GetType(typeName);
						if (text != typeName)
						{
							flag2 = true;
						}
					}
				}
				while (num++ < rules.Count);
				if (flag)
				{
					if (methodStruct2 == null)
					{
						methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
						entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
					}
					parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DateTimeHasNoRules"), new object[] { td.Name, parameterStruct.Name, methodStruct2.Name, entityStruct2.Name, entityStruct2.Namespace }));
				}
				if (rules.Count > 0)
				{
					td.SerializedRules = InterpretedRule.SerializeAll(rules);
					if (!string.IsNullOrEmpty(td.SerializedRules))
					{
						this.UpdateInternal(td, dbSessionWrapper);
					}
				}
				return td;
			});
		}

		// Token: 0x06021823 RID: 137251 RVA: 0x00BAF608 File Offset: 0x00BAD808
		protected virtual void ReadXmlInterpretation(TypeDescriptorStruct typeDescriptorStruct, XmlReader xmlReader, ParseContext parseContext, ParameterStruct parameterStruct, IList<InterpretedRule> rules, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, PackageContents packageContents)
		{
			LobSystemStruct lobSystemStructForTypeDescriptorStruct = base.GetLobSystemStructForTypeDescriptorStruct(typeDescriptorStruct, dbSessionWrapper);
			ILobSystemStruct lobSystemStruct = new ApplicationServerLobSystemStruct(lobSystemStructForTypeDescriptorStruct, Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStructForTypeDescriptorStruct, dbSessionWrapper), true), null, bdcServiceApplication);
			TypeDescriptorParser.ReadXmlInterpretation<TypeDescriptorStruct>(xmlReader, parseContext, typeDescriptorStruct, lobSystemStruct, rules, packageContents);
		}

		// Token: 0x06021824 RID: 137252 RVA: 0x00BAF6EC File Offset: 0x00BAD8EC
		protected virtual void ReadXmlDefaultValues(TypeDescriptorStruct typeDescriptorStruct, XmlReader xmlReader, ParseContext parseContext, ParameterStruct parameterStruct, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, PackageContents packageContents)
		{
			TypeDescriptorParser.ReadXmlDefaultValues<TypeDescriptorStruct>(xmlReader, parseContext, typeDescriptorStruct, delegate(string typeName, TypeDescriptorStruct typeDescriptorStruct2)
			{
				LobSystemStruct lobSystemStructForTypeDescriptorStruct = this.GetLobSystemStructForTypeDescriptorStruct(typeDescriptorStruct, dbSessionWrapper);
				ILobSystemStruct lobSystemStruct = new ApplicationServerLobSystemStruct(lobSystemStructForTypeDescriptorStruct, Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStructForTypeDescriptorStruct, dbSessionWrapper), true), null, bdcServiceApplication);
				ParameterStruct parameterStruct2 = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct2.ParameterId, typeDescriptorStruct2.PartitionId, dbSessionWrapper);
				return ((ITypeReflector)Activator.CreateInstance(Type.GetType(ParameterAccessor.Value.GetTypeReflectorTypeNameForParameter(parameterStruct2, dbSessionWrapper), true), true)).ResolveDotNetType(typeName, lobSystemStruct);
			}, packageContents);
		}

		// Token: 0x06021825 RID: 137253 RVA: 0x00BAF738 File Offset: 0x00BAD938
		protected override void ReadXmlProperties(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext context, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			base.ReadXmlProperties(metadataObjectStruct, xmlReader, context, packageContents, settingId, dbSessionWrapper, sliced);
			TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
			if (typeDescriptorStruct.IdentifierId != 0U || (typeDescriptorStruct.IdentifierReferenceEntityName != null && typeDescriptorStruct.IdentifierReferenceEntityNamespace != null && typeDescriptorStruct.IdentifierReferenceName != null))
			{
				TypeDescriptorStruct typeDescriptorStruct2 = typeDescriptorStruct;
				while (typeDescriptorStruct2 != null && (short)(typeDescriptorStruct2.Flags & TypeDescriptorFlags.IsCollection) != 8)
				{
					PropertyStruct[] allProperties = base.GetAllProperties(typeDescriptorStruct2, null, false, dbSessionWrapper);
					foreach (PropertyStruct propertyStruct in allProperties)
					{
						if (propertyStruct.Name.Equals("FormatString", StringComparison.Ordinal) || propertyStruct.Name.Equals("RendererDefinition", StringComparison.Ordinal))
						{
							ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
							MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
							EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
							context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IdTdWithComplexFormatting"), new object[] { typeDescriptorStruct.Name, parameterStruct.Name, methodStruct.Name, entityStruct.Name }));
						}
					}
					typeDescriptorStruct2 = ((typeDescriptorStruct2.ParentTypeDescriptorId != 0U) ? ((TypeDescriptorStruct)base.GetMetadataObjectById(typeDescriptorStruct2.ParentTypeDescriptorId, typeDescriptorStruct2.PartitionId, dbSessionWrapper)) : null);
				}
			}
		}

		// Token: 0x06021826 RID: 137254 RVA: 0x00BAF8D0 File Offset: 0x00BADAD0
		internal void WriteXml(TypeDescriptorStruct typeDescriptorStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (typeDescriptorStruct == null)
			{
				throw new ArgumentNullException("typeDescriptorStruct");
			}
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			xmlWriter.WriteStartElement("TypeDescriptor", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlWriter.WriteAttributeString("TypeName", typeDescriptorStruct.TypeName);
				if (!typeDescriptorStruct.Name.Equals(typeDescriptorStruct.LobName))
				{
					xmlWriter.WriteAttributeString("LobName", typeDescriptorStruct.LobName);
				}
				if ((typeDescriptorStruct.Flags & TypeDescriptorFlags.IsCollection) == TypeDescriptorFlags.IsCollection)
				{
					xmlWriter.WriteAttributeString("IsCollection", "true");
				}
				if ((typeDescriptorStruct.Flags & TypeDescriptorFlags.CreatorField) == TypeDescriptorFlags.CreatorField)
				{
					xmlWriter.WriteAttributeString("CreatorField", "true");
				}
				if ((typeDescriptorStruct.Flags & TypeDescriptorFlags.UpdaterField) == TypeDescriptorFlags.UpdaterField)
				{
					xmlWriter.WriteAttributeString("UpdaterField", "true");
				}
				if ((typeDescriptorStruct.Flags & TypeDescriptorFlags.PreUpdaterField) == TypeDescriptorFlags.PreUpdaterField)
				{
					xmlWriter.WriteAttributeString("PreUpdaterField", "true");
				}
				if ((typeDescriptorStruct.Flags & TypeDescriptorFlags.ReadOnly) == TypeDescriptorFlags.ReadOnly)
				{
					xmlWriter.WriteAttributeString("ReadOnly", "true");
				}
				if ((typeDescriptorStruct.Flags & TypeDescriptorFlags.IsSortInput) == TypeDescriptorFlags.IsSortInput)
				{
					xmlWriter.WriteAttributeString("IsSortInput", "true");
				}
				if ((typeDescriptorStruct.Flags & TypeDescriptorFlags.Significant) != TypeDescriptorFlags.Significant)
				{
					xmlWriter.WriteAttributeString("Significant", "false");
				}
				if (typeDescriptorStruct.IdentifierReferenceName != null && typeDescriptorStruct.IdentifierReferenceEntityName != null && typeDescriptorStruct.IdentifierReferenceEntityNamespace != null)
				{
					if (typeDescriptorStruct.IdentifierReferenceEntityName != entityStruct.Name || typeDescriptorStruct.IdentifierReferenceEntityNamespace != entityStruct.Namespace)
					{
						xmlWriter.WriteAttributeString("IdentifierEntityName", typeDescriptorStruct.IdentifierReferenceEntityName);
						xmlWriter.WriteAttributeString("IdentifierEntityNamespace", typeDescriptorStruct.IdentifierReferenceEntityNamespace);
					}
					xmlWriter.WriteAttributeString("IdentifierName", typeDescriptorStruct.IdentifierReferenceName);
				}
				else if (typeDescriptorStruct.IdentifierId != 0U)
				{
					IdentifierStruct identifierStruct = (IdentifierStruct)IdentifierAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.IdentifierId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					EntityStruct entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(identifierStruct.EntityId, identifierStruct.PartitionId, dbSessionWrapper);
					xmlWriter.WriteAttributeString("IdentifierName", identifierStruct.Name);
					if (entityStruct2.Name != entityStruct.Name || entityStruct2.Namespace != entityStruct.Namespace)
					{
						xmlWriter.WriteAttributeString("IdentifierEntityName", entityStruct2.Name);
						xmlWriter.WriteAttributeString("IdentifierEntityNamespace", entityStruct2.Namespace);
					}
				}
				if (typeDescriptorStruct.AssociationReferenceName != null && typeDescriptorStruct.AssociationReferenceEntityName != null && typeDescriptorStruct.AssociationReferenceEntityNamespace != null)
				{
					xmlWriter.WriteAttributeString("ForeignIdentifierAssociationName", typeDescriptorStruct.AssociationReferenceName);
					if (typeDescriptorStruct.AssociationReferenceEntityName != entityStruct.Name || typeDescriptorStruct.AssociationReferenceEntityNamespace != entityStruct.Namespace)
					{
						xmlWriter.WriteAttributeString("ForeignIdentifierAssociationEntityName", typeDescriptorStruct.AssociationReferenceEntityName);
						xmlWriter.WriteAttributeString("ForeignIdentifierAssociationEntityNamespace", typeDescriptorStruct.AssociationReferenceEntityNamespace);
					}
				}
				else if (typeDescriptorStruct.AssociationId != 0U)
				{
					AssociationStruct associationStruct = (AssociationStruct)AssociationAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.AssociationId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					MethodStruct methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(associationStruct.MethodId, associationStruct.PartitionId, dbSessionWrapper);
					EntityStruct entityStruct3 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
					xmlWriter.WriteAttributeString("ForeignIdentifierAssociationName", associationStruct.Name);
					if (entityStruct3.Name != entityStruct.Name || entityStruct3.Namespace != entityStruct.Namespace)
					{
						xmlWriter.WriteAttributeString("ForeignIdentifierAssociationEntityName", entityStruct3.Name);
						xmlWriter.WriteAttributeString("ForeignIdentifierAssociationEntityNamespace", entityStruct3.Namespace);
					}
				}
				if (typeDescriptorStruct.FilterDescriptorId != 0U)
				{
					MetadataObjectStruct metadataObjectById = FilterDescriptorAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					xmlWriter.WriteAttributeString("AssociatedFilter", metadataObjectById.Name);
				}
			}
			base.WriteXml(typeDescriptorStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				this.WriteXmlInterpretation(typeDescriptorStruct, xmlWriter, settingId, bdcServiceApplication, dbSessionWrapper);
				this.WriteXmlDefaultValues(typeDescriptorStruct, xmlWriter, settingId, bdcServiceApplication, dbSessionWrapper);
			}
			TypeDescriptorStruct[] childTypeDescriptorsForTypeDescriptor = this.GetChildTypeDescriptorsForTypeDescriptor(typeDescriptorStruct.Id, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			if (childTypeDescriptorsForTypeDescriptor.Length > 0)
			{
				xmlWriter.WriteStartElement("TypeDescriptors");
				foreach (TypeDescriptorStruct typeDescriptorStruct2 in childTypeDescriptorsForTypeDescriptor)
				{
					this.WriteXml(typeDescriptorStruct2, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x06021827 RID: 137255 RVA: 0x00BAFDB8 File Offset: 0x00BADFB8
		protected virtual void WriteXmlDefaultValues(TypeDescriptorStruct typeDescriptorStruct, XmlWriter xmlWriter, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
		{
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if (typeDescriptorStruct == null)
			{
				throw new ArgumentNullException("typeDescriptorStruct");
			}
			if (bdcServiceApplication == null)
			{
				throw new ArgumentNullException("bdcServiceApplication");
			}
			DefaultValueStruct[] defaultValuesForTypeDescriptor = this.GetDefaultValuesForTypeDescriptor(typeDescriptorStruct.Id, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			if (defaultValuesForTypeDescriptor.Length > 0)
			{
				xmlWriter.WriteStartElement("DefaultValues");
				foreach (DefaultValueStruct defaultValueStruct in defaultValuesForTypeDescriptor)
				{
					xmlWriter.WriteStartElement("DefaultValue");
					xmlWriter.WriteAttributeString("MethodInstanceName", defaultValueStruct.MethodInstanceName);
					object obj = this.ExtractDefaultValue(defaultValueStruct, typeDescriptorStruct, bdcServiceApplication, dbSessionWrapper);
					if (obj == null)
					{
						xmlWriter.WriteAttributeString("Type", "System.Object");
						xmlWriter.WriteAttributeString("nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
					}
					else
					{
						DateTime? dateTime = obj as DateTime?;
						bool? flag = ((dateTime != null) ? null : (obj as bool?));
						bool flag2 = obj is Enum;
						bool flag3 = obj is Guid || obj is char;
						if (obj is long || obj is int || obj is short || obj is byte || flag != null || obj is double || dateTime != null || obj is decimal || obj is float || obj is string || obj is ushort || obj is uint || obj is ulong || flag3 || flag2 || obj is sbyte)
						{
							if (flag2)
							{
								if (obj.GetType().Assembly.FullName.Equals(Assembly.GetExecutingAssembly().FullName))
								{
									xmlWriter.WriteAttributeString("Type", obj.GetType().FullName);
								}
								else if (string.IsNullOrEmpty(obj.GetType().Assembly.Location))
								{
									ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
									MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
									EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
									LobSystemStruct lobSystemStruct = (LobSystemStruct)LobSystemAccessor.Value.GetMetadataObjectById(entityStruct.LobSystemId, entityStruct.PartitionId, dbSessionWrapper);
									xmlWriter.WriteAttributeString("Type", string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[]
									{
										obj.GetType().FullName,
										lobSystemStruct.Name
									}));
								}
								else
								{
									xmlWriter.WriteAttributeString("Type", obj.GetType().AssemblyQualifiedName);
								}
							}
							else
							{
								xmlWriter.WriteAttributeString("Type", obj.GetType().FullName);
							}
							if (dateTime != null)
							{
								xmlWriter.WriteString(dateTime.Value.ToUniversalTime().ToString("u", DateTimeFormatInfo.InvariantInfo));
							}
							else if (flag != null)
							{
								xmlWriter.WriteString(XmlConvert.ToString(flag.Value));
							}
							else if (flag2 || flag3)
							{
								xmlWriter.WriteString(obj.ToString());
							}
							else
							{
								xmlWriter.WriteValue(obj);
							}
						}
						else
						{
							xmlWriter.WriteAttributeString("Type", "System.Object");
							if (obj.GetType().IsSerializable)
							{
								obj = SqlVariantFormatter.ToSqlVariant(obj);
								string text = Convert.ToBase64String((byte[])obj);
								xmlWriter.WriteString(text);
							}
						}
					}
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x06021828 RID: 137256 RVA: 0x00BB0168 File Offset: 0x00BAE368
		protected virtual void WriteXmlInterpretation(TypeDescriptorStruct typeDescriptorStruct, XmlWriter xmlWriter, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
		{
			if (!string.IsNullOrEmpty(typeDescriptorStruct.SerializedRules))
			{
				InterpretedRule[] array = InterpretedRule.DeserializeAll(typeDescriptorStruct.SerializedRules);
				xmlWriter.WriteStartElement("Interpretation");
				foreach (InterpretedRule interpretedRule in array)
				{
					xmlWriter.WriteStartElement(interpretedRule.RuleName);
					foreach (KeyValuePair<string, string> keyValuePair in interpretedRule.GetConfiguration())
					{
						xmlWriter.WriteAttributeString(keyValuePair.Key, keyValuePair.Value);
					}
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x06021829 RID: 137257 RVA: 0x00BB0220 File Offset: 0x00BAE420
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new TypeDescriptorStruct();
		}

		// Token: 0x0602182A RID: 137258 RVA: 0x00BB0228 File Offset: 0x00BAE428
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
			typeDescriptorStruct.ParameterId = Convert.ToUInt32((int)reader["ParameterId"], CultureInfo.InvariantCulture);
			object obj = reader["ParentTypeDescriptorId"];
			typeDescriptorStruct.ParentTypeDescriptorId = ((obj != DBNull.Value) ? Convert.ToUInt32(obj, CultureInfo.InvariantCulture) : 0U);
			typeDescriptorStruct.TypeName = (string)reader["TypeName"];
			typeDescriptorStruct.LobName = (string)reader["LobName"];
			typeDescriptorStruct.ContainsIdentifier = (bool)reader["ContainsIdentifier"];
			object obj2 = reader["Rules"];
			typeDescriptorStruct.SerializedRules = ((obj2 != DBNull.Value) ? ((string)obj2) : null);
			typeDescriptorStruct.ChildrenContainRules = (bool)reader["ChildrenContainRules"];
			object obj3 = reader["_IdentifierName"];
			typeDescriptorStruct.IdentifierReferenceName = ((obj3 != DBNull.Value) ? ((string)obj3) : null);
			object obj4 = reader["_IdentifierEntityName"];
			typeDescriptorStruct.IdentifierReferenceEntityName = ((obj4 != DBNull.Value) ? ((string)obj4) : null);
			object obj5 = reader["_IdentifierEntityNamespace"];
			typeDescriptorStruct.IdentifierReferenceEntityNamespace = ((obj5 != DBNull.Value) ? ((string)obj5) : null);
			typeDescriptorStruct.ContainsFilterDescriptor = (bool)reader["ContainsFilterDescriptor"];
			object obj6 = reader["FilterDescriptorId"];
			typeDescriptorStruct.FilterDescriptorId = ((obj6 != DBNull.Value) ? Convert.ToUInt32((int)obj6, CultureInfo.InvariantCulture) : 0U);
			object obj7 = reader["IdentifierId"];
			typeDescriptorStruct.IdentifierId = ((obj7 != DBNull.Value) ? Convert.ToUInt32((int)obj7, CultureInfo.InvariantCulture) : 0U);
			object obj8 = reader["AssociationId"];
			typeDescriptorStruct.AssociationId = ((obj8 != DBNull.Value) ? Convert.ToUInt32((int)obj8, CultureInfo.InvariantCulture) : 0U);
			typeDescriptorStruct.ContainsReadOnly = (bool)reader["ContainsReadOnly"];
			typeDescriptorStruct.Flags = (TypeDescriptorFlags)reader["Flags"];
			object obj9 = reader["_AssociationName"];
			typeDescriptorStruct.AssociationReferenceName = ((obj9 != DBNull.Value) ? ((string)obj9) : null);
			object obj10 = reader["_AssociationEntityName"];
			typeDescriptorStruct.AssociationReferenceEntityName = ((obj10 != DBNull.Value) ? ((string)obj10) : null);
			object obj11 = reader["_AssociationEntityNamespace"];
			typeDescriptorStruct.AssociationReferenceEntityNamespace = ((obj11 != DBNull.Value) ? ((string)obj11) : null);
		}

		// Token: 0x0602182B RID: 137259 RVA: 0x00BB04D0 File Offset: 0x00BAE6D0
		protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				metadataObjectStruct.ResolveParent(dbSessionWrapper);
			}
			TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
			ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			return MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x1700A89C RID: 43164
		// (get) Token: 0x0602182C RID: 137260 RVA: 0x00BB0526 File Offset: 0x00BAE726
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(ITypeDescriptor);
			}
		}

		// Token: 0x0602182D RID: 137261 RVA: 0x00BB0534 File Offset: 0x00BAE734
		private object ExtractDefaultValue(DefaultValueStruct defaultValueStruct, TypeDescriptorStruct typeDescriptorStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
		{
			ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			ITypeReflector typeReflector = (ITypeReflector)Activator.CreateInstance(Type.GetType(ParameterAccessor.Value.GetTypeReflectorTypeNameForParameter(parameterStruct, dbSessionWrapper), true), true);
			LobSystemStruct lobSystemStructForTypeDescriptorStruct = base.GetLobSystemStructForTypeDescriptorStruct(typeDescriptorStruct, dbSessionWrapper);
			ILobSystemStruct lobSystemStruct = new ApplicationServerLobSystemStruct(lobSystemStructForTypeDescriptorStruct, Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStructForTypeDescriptorStruct, dbSessionWrapper), true), null, bdcServiceApplication);
			InterpretedRule[] array = InterpretedRule.DeserializeAll(typeDescriptorStruct.SerializedRules);
			if (array != null)
			{
				foreach (InterpretedRule interpretedRule in array)
				{
					interpretedRule.Initialize(lobSystemStruct);
				}
			}
			return defaultValueStruct.GetValue(typeReflector, lobSystemStruct, array);
		}

		// Token: 0x0401B042 RID: 110658
		private static TypeDescriptorAccessor value;

		// Token: 0x0401B043 RID: 110659
		private static object syncRoot = new object();
	}
}

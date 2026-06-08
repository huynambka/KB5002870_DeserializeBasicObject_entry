using System;
using System.Data;
using System.Globalization;
using System.IO;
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
	// Token: 0x0200388B RID: 14475
	internal class ParameterAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x060217E7 RID: 137191 RVA: 0x00BAB391 File Offset: 0x00BA9591
		protected ParameterAccessor()
		{
		}

		// Token: 0x1700A898 RID: 43160
		// (get) Token: 0x060217E8 RID: 137192 RVA: 0x00BAB39C File Offset: 0x00BA959C
		public static ParameterAccessor Value
		{
			get
			{
				if (ParameterAccessor.value == null)
				{
					lock (ParameterAccessor.syncRoot)
					{
						if (ParameterAccessor.value == null)
						{
							ParameterAccessor.value = new ParameterAccessor();
						}
					}
				}
				return ParameterAccessor.value;
			}
		}

		// Token: 0x060217E9 RID: 137193 RVA: 0x00BAB3F4 File Offset: 0x00BA95F4
		public ParameterStruct[] GetParametersForMethod(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999859U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetParametersForMethod for Method with Id " + methodId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetParametersForMethodWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<ParameterStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x060217EA RID: 137194 RVA: 0x00BAB470 File Offset: 0x00BA9670
		public bool IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (parameterId == 0U)
			{
				throw new ArgumentOutOfRangeException("parameterId");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_IsParameterReferencedByMethodInstance", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, parameterId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			bool flag;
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
				flag = dataReader.Read();
			}
			return flag;
		}

		// Token: 0x060217EB RID: 137195 RVA: 0x00BAB5B8 File Offset: 0x00BA97B8
		public string GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (parameterStruct == null)
			{
				throw new ArgumentNullException("parameterStruct");
			}
			if (parameterStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("ParameterStruct.Id");
			}
			PropertyStruct[] allProperties = base.GetAllProperties(parameterStruct, null, false, dbSessionWrapper);
			Type type = null;
			try
			{
				object obj = null;
				foreach (PropertyStruct propertyStruct in allProperties)
				{
					if (propertyStruct.Name == "TypeReflectorTypeName")
					{
						obj = propertyStruct.GetValue();
						break;
					}
				}
				if (obj != null)
				{
					string text = obj as string;
					if (obj == null)
					{
						throw new InvalidOperationException("Type Mismatch on TypeReflectorType property");
					}
					type = Type.GetType(text, true);
					if (!typeof(ITypeReflector).IsAssignableFrom(type))
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadSubclassSysUtil"), "typeReflectorTypeName");
					}
				}
			}
			catch (TypeLoadException ex)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeLoad"), "typeReflectorTypeName", ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileNotFound"), "typeReflectorTypeName", ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileLoad"), "typeReflectorTypeName", ex3);
			}
			if (type == null)
			{
				MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				LobSystemStruct lobSystemStruct = (LobSystemStruct)LobSystemAccessor.Value.GetMetadataObjectById(entityStruct.LobSystemId, entityStruct.PartitionId, dbSessionWrapper);
				ITypeReflector defaultTypeReflector = ((ISystemUtility)Activator.CreateInstance(Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper), true), true)).DefaultTypeReflector;
				if (defaultTypeReflector != null)
				{
					type = defaultTypeReflector.GetType();
					return type.FullName;
				}
			}
			if (type == null)
			{
				type = typeof(DotNetTypeReflector);
				return type.FullName;
			}
			return type.AssemblyQualifiedName;
		}

		// Token: 0x060217EC RID: 137196 RVA: 0x00BAB7C4 File Offset: 0x00BA99C4
		public override MetadataObjectStruct GetMetadataObjectById(uint parameterId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<ParameterStruct>(parameterId, performErrorCheck, partitionId, "proc_ar_GetParameterById", dbSessionWrapper);
		}

		// Token: 0x060217ED RID: 137197 RVA: 0x00BAB7D8 File Offset: 0x00BA99D8
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			base.CheckCreateAccess(methodStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as ParameterStruct, methodStruct as MethodStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217EE RID: 137198 RVA: 0x00BAB824 File Offset: 0x00BA9A24
		private ParameterStruct CreateInternal(ParameterStruct rawValues, MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (!Enum.IsDefined(typeof(DirectionType), rawValues.Direction))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_DirectionInvalidException"), "direction");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateParameter", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Direction", DbType.Byte, rawValues.Direction, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -100)
			{
				EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_MultipleReturnParameters"), new object[] { methodStruct.Name, entityStruct.Name, entityStruct.Namespace }), "rawValues.Direction");
			}
			return (ParameterStruct)this.PostCreate(dbCommand, 255, rawValues, methodStruct, dbSessionWrapper);
		}

		// Token: 0x060217EF RID: 137199 RVA: 0x00BAB970 File Offset: 0x00BA9B70
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
			base.Update(parameterStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateParameterById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, parameterStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@Direction", DbType.Byte, parameterStruct.Direction, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@OrdinalNumber", DbType.Byte, parameterStruct.OrdinalNumber, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 255, parameterStruct, "Method", dbSessionWrapper);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -100)
			{
				MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_MultipleReturnParametersObjectException"), new object[] { methodStruct.Name, entityStruct.Name, entityStruct.Namespace }), parameterStruct.Id, parameterStruct.Name, "DirectionType", this.MetadataObjectType);
			}
			if (num == -103)
			{
				MethodStruct methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_ReadonlyTypeDescriptorOnInParameter"), new object[] { methodStruct2.Name, entityStruct2.Name, entityStruct2.Namespace }), parameterStruct.Id, parameterStruct.Name, "DirectionType", this.MetadataObjectType);
			}
			if (num == -102)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_DirectionIsInWhenUsedAsReturnParameter"), new object[] { parameterStruct.Id }));
			}
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ParameterObjectCache, parameterStruct.PartitionId, dbSessionWrapper);
			return parameterStruct;
		}

		// Token: 0x060217F0 RID: 137200 RVA: 0x00BABBC4 File Offset: 0x00BA9DC4
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
			base.Delete(parameterStruct, dbSessionWrapper);
			this.DeleteInternal(parameterStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ParameterObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache, parameterStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x060217F1 RID: 137201 RVA: 0x00BABC0C File Offset: 0x00BA9E0C
		internal void DeleteInternal(ParameterStruct parameterStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (parameterStruct == null)
			{
				throw new ArgumentNullException("parameterStruct");
			}
			TypeDescriptorStruct rootTypeDescriptorForParameter = TypeDescriptorAccessor.Value.GetRootTypeDescriptorForParameter(parameterStruct.Id, parameterStruct.PartitionId, dbSessionWrapper);
			if (rootTypeDescriptorForParameter != null)
			{
				TypeDescriptorAccessor.Value.DeleteInternal(rootTypeDescriptorForParameter, dbSessionWrapper);
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteParameterById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, parameterStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, parameterStruct, dbSessionWrapper);
		}

		// Token: 0x060217F2 RID: 137202 RVA: 0x00BABD50 File Offset: 0x00BA9F50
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
			MetadataObjectStruct metadataObjectStruct = ParameterParser.MergeXml<ParameterStruct, TypeDescriptorStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (ParameterStruct parameterStruct2 in this.GetParametersForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
				{
					if (parameterStruct2.Name.Equals(name))
					{
						return parameterStruct2;
					}
				}
				return null;
			}, delegate(ParameterStruct parameterStruct)
			{
				this.ReadResources(parameterStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			}, (ParameterStruct parameterStruct) => TypeDescriptorAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, parameterStruct, null, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217F3 RID: 137203 RVA: 0x00BABE60 File Offset: 0x00BAA060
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
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217F4 RID: 137204 RVA: 0x00BABFD0 File Offset: 0x00BAA1D0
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
			return ParameterParser.ReadXml<ParameterStruct, TypeDescriptorStruct>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, DirectionType directionType)
			{
				ParameterStruct parameterStruct2 = this.CreateInternal(new ParameterStruct(0U, name, isCached, 0, 0, directionType, methodStruct.Id, 0U, methodStruct.PartitionId), methodStruct as MethodStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(parameterStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return parameterStruct2;
			}, delegate(ParameterStruct parameterStruct)
			{
				this.ReadResources(parameterStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			}, (ParameterStruct parameterStruct) => TypeDescriptorAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, parameterStruct, null, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced));
		}

		// Token: 0x060217F5 RID: 137205 RVA: 0x00BAC0C0 File Offset: 0x00BAA2C0
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("Parameter", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlWriter.WriteAttributeString("Direction", parameterStruct.Direction.ToString());
			}
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			TypeDescriptorStruct rootTypeDescriptorForParameter = TypeDescriptorAccessor.Value.GetRootTypeDescriptorForParameter(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
			if (rootTypeDescriptorForParameter != null)
			{
				TypeDescriptorAccessor.Value.WriteXml(rootTypeDescriptorForParameter, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x060217F6 RID: 137206 RVA: 0x00BAC192 File Offset: 0x00BAA392
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new ParameterStruct();
		}

		// Token: 0x060217F7 RID: 137207 RVA: 0x00BAC19C File Offset: 0x00BAA39C
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
			byte b = (byte)reader["Direction"];
			if (!Enum.IsDefined(typeof(DirectionType), (int)b))
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(Convert.ToUInt32((int)reader["Id"]), (string)reader["Name"], "Direction", typeof(ParameterStruct));
			}
			parameterStruct.MethodId = Convert.ToUInt32((int)reader["MethodId"]);
			parameterStruct.OrdinalNumber = (byte)reader["OrdinalNumber"];
			parameterStruct.Direction = (DirectionType)Enum.ToObject(typeof(DirectionType), b);
			object obj = reader["RootTypeDescriptorId"];
			parameterStruct.RootTypeDescriptorId = ((obj != DBNull.Value) ? Convert.ToUInt32(obj, CultureInfo.InvariantCulture) : 0U);
		}

		// Token: 0x060217F8 RID: 137208 RVA: 0x00BAC290 File Offset: 0x00BAA490
		protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				metadataObjectStruct.ResolveParent(dbSessionWrapper);
			}
			ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
			return MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x1700A899 RID: 43161
		// (get) Token: 0x060217F9 RID: 137209 RVA: 0x00BAC2C9 File Offset: 0x00BAA4C9
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IParameter);
			}
		}

		// Token: 0x0401B03E RID: 110654
		private static ParameterAccessor value;

		// Token: 0x0401B03F RID: 110655
		private static object syncRoot = new object();
	}
}

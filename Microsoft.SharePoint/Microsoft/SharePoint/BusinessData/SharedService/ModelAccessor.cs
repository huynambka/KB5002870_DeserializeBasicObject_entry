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
	// Token: 0x0200388A RID: 14474
	internal class ModelAccessor : IndividuallySecurableMetadataObjectAccessor
	{
		// Token: 0x060217CC RID: 137164 RVA: 0x00BAA4A9 File Offset: 0x00BA86A9
		protected ModelAccessor()
		{
		}

		// Token: 0x1700A896 RID: 43158
		// (get) Token: 0x060217CD RID: 137165 RVA: 0x00BAA4B4 File Offset: 0x00BA86B4
		public static ModelAccessor Value
		{
			get
			{
				if (ModelAccessor.value == null)
				{
					lock (ModelAccessor.syncRoot)
					{
						if (ModelAccessor.value == null)
						{
							ModelAccessor.value = new ModelAccessor();
						}
					}
				}
				return ModelAccessor.value;
			}
		}

		// Token: 0x060217CE RID: 137166 RVA: 0x00BAA50C File Offset: 0x00BA870C
		public ModelStruct[] GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return this.GetModelsByName(wildcardedName, true, callerCultureLcid, partitionId, dbSessionWrapper);
		}

		// Token: 0x060217CF RID: 137167 RVA: 0x00BAA51C File Offset: 0x00BA871C
		public ModelStruct GetModelByName(string name, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ModelStruct[] modelsByName = this.GetModelsByName(name, false, -1, partitionId, dbSessionWrapper);
			if (modelsByName.Length == 1)
			{
				return modelsByName[0];
			}
			ULS.SendTraceTag(2471690U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Cannot find Model with Name = '{0}'.", new object[] { name }));
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ModelNameNotFound"), new object[] { name }));
		}

		// Token: 0x060217D0 RID: 137168 RVA: 0x00BAA59C File Offset: 0x00BA879C
		private ModelStruct[] GetModelsByName(string input, bool useWildcardedName, int callerCultureLcid, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (input == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			if (input != null && input.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetModelsByName", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@UseWildcard", DbType.Boolean, useWildcardedName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, callerCultureLcid, dbCommand);
			object obj = input;
			if (useWildcardedName)
			{
				obj = ((input != null) ? Microsoft.SharePoint.BusinessData.Infrastructure.Util.FixupWildcardedString(input, DbObjectFactory.Value.WildcardCharacter, DbObjectFactory.Value.WildcardEscapeSequence).ToUpper(MetadataObjectConstants.MetadataObjectNameCultureInfo) : DBNull.Value);
			}
			DbObjectFactory.Value.CreateProviderDataParameter("@ModelName", DbType.String, obj, dbCommand);
			return this.CreateTStructs<ModelStruct>(dbSessionWrapper, dbCommand, false, partitionId);
		}

		// Token: 0x060217D1 RID: 137169 RVA: 0x00BAA68D File Offset: 0x00BA888D
		public override MetadataObjectStruct GetMetadataObjectById(uint modelId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<ModelStruct>(modelId, performErrorCheck, partitionId, "proc_ar_GetModelById", dbSessionWrapper);
		}

		// Token: 0x060217D2 RID: 137170 RVA: 0x00BAA6A0 File Offset: 0x00BA88A0
		public ModelStruct[] GetModelsByEntityId(uint entityId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (entityId == 0U)
			{
				throw new ArgumentOutOfRangeException("entityId");
			}
			ULS.SendTraceTag(1664642102U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetModelsByEntityId with Id " + entityId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetModelsByEntityId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, entityId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<ModelStruct>(dbSessionWrapper, dbCommand, false, partitionId);
		}

		// Token: 0x060217D3 RID: 137171 RVA: 0x00BAA72C File Offset: 0x00BA892C
		public void AddEntityToModel(ModelStruct modelStruct, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (modelStruct == null)
			{
				throw new ArgumentNullException("modelStruct");
			}
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (!modelStruct.PartitionId.Equals(entityStruct.PartitionId))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_PartitionMismatch"), "entityStruct.PartitionId");
			}
			base.CheckCreateAccess(modelStruct, dbSessionWrapper);
			this.AddEntityToModelInternal(modelStruct, entityStruct, dbSessionWrapper);
		}

		// Token: 0x060217D4 RID: 137172 RVA: 0x00BAA798 File Offset: 0x00BA8998
		internal void AddEntityToModelInternal(ModelStruct modelStruct, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_AddEntity", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@ModelId", DbType.Int32, modelStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, entityStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, modelStruct.PartitionId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_ModelOrEntityNotFound"), new object[] { modelStruct.Id, entityStruct.Id }));
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
		}

		// Token: 0x060217D5 RID: 137173 RVA: 0x00BAA8D4 File Offset: 0x00BA8AD4
		public void RemoveEntityFromModel(ModelStruct modelStruct, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (modelStruct == null)
			{
				throw new ArgumentNullException("modelStruct");
			}
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (!modelStruct.PartitionId.Equals(entityStruct.PartitionId))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_PartitionMismatch"), "entityStruct.PartitionId");
			}
			base.CheckCreateAccess(modelStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_RemoveEntity", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@ModelId", DbType.Int32, modelStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, entityStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, modelStruct.PartitionId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_EntityNotInModel"), new object[] { entityStruct.Name, entityStruct.Namespace, modelStruct.Name }));
			}
			if (num != 0)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
		}

		// Token: 0x060217D6 RID: 137174 RVA: 0x00BAAA64 File Offset: 0x00BA8C64
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct applicationRegistryStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (applicationRegistryStruct == null)
			{
				throw new ArgumentNullException("applicationRegistryStruct");
			}
			base.CheckCreateAccess(applicationRegistryStruct, dbSessionWrapper);
			return this.CreateInternal(rawValues as ModelStruct, applicationRegistryStruct, dbSessionWrapper);
		}

		// Token: 0x060217D7 RID: 137175 RVA: 0x00BAAA98 File Offset: 0x00BA8C98
		private ModelStruct CreateInternal(ModelStruct rawValues, MetadataObjectStruct applicationRegistryStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (applicationRegistryStruct == null)
			{
				throw new ArgumentNullException("applicationRegistryStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateModel", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (ModelStruct)this.PostCreate(dbCommand, 0, rawValues, applicationRegistryStruct, dbSessionWrapper);
		}

		// Token: 0x060217D8 RID: 137176 RVA: 0x00BAAAE4 File Offset: 0x00BA8CE4
		public override MetadataObjectStruct Update(MetadataObjectStruct modelStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (modelStruct == null)
			{
				throw new ArgumentNullException("modelStruct");
			}
			base.Update(modelStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateModelById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, modelStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 0, modelStruct, "ApplicationRegistry", dbSessionWrapper);
			return modelStruct;
		}

		// Token: 0x060217D9 RID: 137177 RVA: 0x00BAAB38 File Offset: 0x00BA8D38
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ModelStruct modelStruct = metadataObjectStruct as ModelStruct;
			base.Delete(modelStruct, dbSessionWrapper);
			this.DeleteInternal(modelStruct, true, dbSessionWrapper);
		}

		// Token: 0x060217DA RID: 137178 RVA: 0x00BAAB6B File Offset: 0x00BA8D6B
		public void DeleteNoCascade(ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (modelStruct == null)
			{
				throw new ArgumentNullException("modelStruct");
			}
			base.Delete(modelStruct, dbSessionWrapper);
			this.DeleteInternal(modelStruct, false, dbSessionWrapper);
		}

		// Token: 0x060217DB RID: 137179 RVA: 0x00BAAB8C File Offset: 0x00BA8D8C
		internal void DeleteInternal(ModelStruct modelStruct, bool cascadeDelete, DbSessionWrapper dbSessionWrapper)
		{
			if (modelStruct == null)
			{
				throw new ArgumentNullException("modelStruct");
			}
			bool flag = false;
			if (cascadeDelete)
			{
				foreach (LobSystemStruct lobSystemStruct in LobSystemAccessor.Value.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelStruct.Id, LobSystemConstants.LobSystemsInModelQuery.OwnedLobSystemsInModel, modelStruct.PartitionId, dbSessionWrapper))
				{
					if (!LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
					{
						ULS.SendTraceTag(1731226475U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper), this.MetadataObjectType, lobSystemStruct.Name));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ModelAdmin_ChildLobSystemsPreventDelete"), new object[] { modelStruct.Name, lobSystemStruct.Name }), this.MetadataObjectType, lobSystemStruct.Name, ExceptionHelper.Instance);
					}
				}
				foreach (EntityStruct entityStruct in EntityAccessor.Value.GetEntitiesReferencedByModelId(modelStruct.Id, EntityConstants.EntitiesInModelQuery.OwnedEntitiesInModel, false, modelStruct.PartitionId, dbSessionWrapper))
				{
					EntityAccessor.Value.Delete(entityStruct, dbSessionWrapper);
					flag = true;
				}
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteModelById", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@AllowOrphanedEntities", DbType.Boolean, !cascadeDelete, dbCommand);
			this.DeleteCommon(dbCommand, modelStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, modelStruct, dbSessionWrapper);
			if (flag)
			{
				base.InvalidateDistributedCache((MetadataObjectConstants.CacheLineSelector)((ulong)(-1013969863)), modelStruct.PartitionId, dbSessionWrapper);
			}
		}

		// Token: 0x060217DC RID: 137180 RVA: 0x00BAADCC File Offset: 0x00BA8FCC
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (applicationRegistryStruct == null)
			{
				throw new ArgumentNullException("applicationRegistryStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			return ModelParser.MergeXml<ModelStruct, LobSystemStruct>(xmlReader, parseContext, packageContents, (string name) => this.GetModelByName(name, applicationRegistryStruct.PartitionId, dbSessionWrapper), delegate(ModelStruct modelStruct)
			{
				this.ReadResources(modelStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			}, delegate(ModelStruct modelStruct)
			{
				if ((packageContents & PackageContents.Model) != PackageContents.Model)
				{
					return (LobSystemStruct)LobSystemAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, applicationRegistryStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper);
				}
				throw new InvalidProgramException();
			});
		}

		// Token: 0x060217DD RID: 137181 RVA: 0x00BAAEBC File Offset: 0x00BA90BC
		public ModelStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced, bool updateModel)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (applicationRegistryStruct == null)
			{
				throw new ArgumentNullException("applicationRegistryStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			base.CheckCreateAccess(applicationRegistryStruct, dbSessionWrapper);
			return this.ReadXmlInternal(xmlReader, parseContext, packageContents, applicationRegistryStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced, updateModel);
		}

		// Token: 0x060217DE RID: 137182 RVA: 0x00BAAF35 File Offset: 0x00BA9135
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x060217DF RID: 137183 RVA: 0x00BAB0DC File Offset: 0x00BA92DC
		private ModelStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced, bool updateModel)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (applicationRegistryStruct == null)
			{
				throw new ArgumentNullException("applicationRegistryStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			ModelStruct modelStruct3 = ModelParser.ReadXml<ModelStruct, LobSystemStruct>(xmlReader, parseContext, packageContents, delegate(string name, bool isCached)
			{
				ModelStruct modelStruct2 = null;
				try
				{
					modelStruct2 = this.GetModelByName(name, applicationRegistryStruct.PartitionId, dbSessionWrapper);
				}
				catch (Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException)
				{
				}
				if (modelStruct2 == null)
				{
					if (!updateModel)
					{
						return this.CreateInternal(new ModelStruct(0U, name, isCached, 0, applicationRegistryStruct.PartitionId), applicationRegistryStruct, dbSessionWrapper);
					}
					ULS.SendTraceTag(2471691U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Cannot find Model with Name = '{0}'.", new object[] { name }));
					throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ModelNameNotFound"), new object[] { name }));
				}
				else
				{
					if (updateModel)
					{
						return modelStruct2;
					}
					throw new Microsoft.SharePoint.BusinessData.Administration.DuplicateMetadataObjectException(modelStruct2.Name, "name", this.MetadataObjectType);
				}
			}, delegate(ModelStruct modelStruct)
			{
				this.ReadResources(modelStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			}, delegate(ModelStruct modelStruct)
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					return (LobSystemStruct)LobSystemAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, applicationRegistryStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
				}
				throw new InvalidProgramException();
			});
			if (!updateModel)
			{
				foreach (EntityStruct entityStruct in parseContext.GetParsedEntityStructs())
				{
					ModelAccessor.Value.AddEntityToModelInternal(modelStruct3, entityStruct, dbSessionWrapper);
				}
			}
			return modelStruct3;
		}

		// Token: 0x060217E0 RID: 137184 RVA: 0x00BAB230 File Offset: 0x00BA9430
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x060217E1 RID: 137185 RVA: 0x00BAB238 File Offset: 0x00BA9438
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ModelStruct modelStruct = metadataObjectStruct as ModelStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("Model", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlWriter.WriteAttributeString("schemaLocation", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog BDCMetadata.xsd");
			}
			else
			{
				xmlWriter.WriteAttributeString("schemaLocation", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources BDCMetadataResource.xsd");
			}
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			LobSystemStruct[] lobSystemsReferencedByEntitiesAssociatedWithModel = LobSystemAccessor.Value.GetLobSystemsReferencedByEntitiesAssociatedWithModel(metadataObjectStruct.Id, LobSystemConstants.LobSystemsInModelQuery.AllLobSystemsInModel, metadataObjectStruct.PartitionId, dbSessionWrapper);
			if (lobSystemsReferencedByEntitiesAssociatedWithModel.Length > 0)
			{
				xmlWriter.WriteStartElement("LobSystems");
				foreach (LobSystemStruct lobSystemStruct in lobSystemsReferencedByEntitiesAssociatedWithModel)
				{
					LobSystemAccessor.Value.WriteXml(lobSystemStruct, xmlWriter, packageContents, modelStruct, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x060217E2 RID: 137186 RVA: 0x00BAB360 File Offset: 0x00BA9560
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new ModelStruct();
		}

		// Token: 0x060217E3 RID: 137187 RVA: 0x00BAB367 File Offset: 0x00BA9567
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
		}

		// Token: 0x060217E4 RID: 137188 RVA: 0x00BAB371 File Offset: 0x00BA9571
		protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			return new EntityStruct[0];
		}

		// Token: 0x1700A897 RID: 43159
		// (get) Token: 0x060217E5 RID: 137189 RVA: 0x00BAB379 File Offset: 0x00BA9579
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IMetadataObject);
			}
		}

		// Token: 0x0401B03C RID: 110652
		private static ModelAccessor value;

		// Token: 0x0401B03D RID: 110653
		private static object syncRoot = new object();
	}
}

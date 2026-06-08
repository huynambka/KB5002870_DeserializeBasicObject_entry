using System;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class ModelAccessor : IndividuallySecurableMetadataObjectAccessor
{
	private static ModelAccessor value;

	private static object syncRoot = new object();

	public static ModelAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new ModelAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IMetadataObject);

	protected ModelAccessor()
	{
	}

	public ModelStruct[] GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetModelsByName(wildcardedName, useWildcardedName: true, callerCultureLcid, partitionId, dbSessionWrapper);
	}

	public ModelStruct GetModelByName(string name, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ModelStruct[] modelsByName = GetModelsByName(name, useWildcardedName: false, -1, partitionId, dbSessionWrapper);
		if (modelsByName.Length == 1)
		{
			return modelsByName[0];
		}
		ULS.SendTraceTag(2471690u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Cannot find Model with Name = '{0}'.", new object[1] { name }));
		throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ModelNameNotFound"), new object[1] { name }));
	}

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
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetModelsByName", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@UseWildcard", DbType.Boolean, useWildcardedName, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@LCID", DbType.Int32, callerCultureLcid, cmd);
		object obj = input;
		if (useWildcardedName)
		{
			obj = ((input != null) ? ((IConvertible)Util.FixupWildcardedString(input, DbObjectFactory.Value.WildcardCharacter, DbObjectFactory.Value.WildcardEscapeSequence).ToUpper(MetadataObjectConstants.MetadataObjectNameCultureInfo)) : ((IConvertible)DBNull.Value));
		}
		DbObjectFactory.Value.CreateProviderDataParameter("@ModelName", DbType.String, obj, cmd);
		return CreateTStructs<ModelStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint modelId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<ModelStruct>(modelId, performErrorCheck, partitionId, "proc_ar_GetModelById", dbSessionWrapper);
	}

	public ModelStruct[] GetModelsByEntityId(uint entityId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		ULS.SendTraceTag(1664642102u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetModelsByEntityId with Id " + entityId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetModelsByEntityId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, entityId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<ModelStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
	}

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
		CheckCreateAccess(modelStruct, dbSessionWrapper);
		AddEntityToModelInternal(modelStruct, entityStruct, dbSessionWrapper);
	}

	internal void AddEntityToModelInternal(ModelStruct modelStruct, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_AddEntity", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@ModelId", DbType.Int32, modelStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, entityStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, modelStruct.PartitionId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_ModelOrEntityNotFound"), new object[2] { modelStruct.Id, entityStruct.Id }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		case 0:
			break;
		}
	}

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
		CheckCreateAccess(modelStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_RemoveEntity", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@ModelId", DbType.Int32, modelStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, entityStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, modelStruct.PartitionId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_EntityNotInModel"), new object[3] { entityStruct.Name, entityStruct.Namespace, modelStruct.Name }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		case 0:
			break;
		}
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct applicationRegistryStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (applicationRegistryStruct == null)
		{
			throw new ArgumentNullException("applicationRegistryStruct");
		}
		CheckCreateAccess(applicationRegistryStruct, dbSessionWrapper);
		return CreateInternal(rawValues as ModelStruct, applicationRegistryStruct, dbSessionWrapper);
	}

	private ModelStruct CreateInternal(ModelStruct rawValues, MetadataObjectStruct applicationRegistryStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (applicationRegistryStruct == null)
		{
			throw new ArgumentNullException("applicationRegistryStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateModel", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (ModelStruct)PostCreate(dbCommand, 0, rawValues, applicationRegistryStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct modelStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (modelStruct == null)
		{
			throw new ArgumentNullException("modelStruct");
		}
		base.Update(modelStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateModelById", dbSessionWrapper);
		UpdateCommon(dbCommand, modelStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 0, modelStruct, "ApplicationRegistry", dbSessionWrapper);
		return modelStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ModelStruct modelStruct = metadataObjectStruct as ModelStruct;
		base.Delete((MetadataObjectStruct)modelStruct, dbSessionWrapper);
		DeleteInternal(modelStruct, cascadeDelete: true, dbSessionWrapper);
	}

	public void DeleteNoCascade(ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (modelStruct == null)
		{
			throw new ArgumentNullException("modelStruct");
		}
		base.Delete((MetadataObjectStruct)modelStruct, dbSessionWrapper);
		DeleteInternal(modelStruct, cascadeDelete: false, dbSessionWrapper);
	}

	internal void DeleteInternal(ModelStruct modelStruct, bool cascadeDelete, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (modelStruct == null)
		{
			throw new ArgumentNullException("modelStruct");
		}
		bool flag = false;
		if (cascadeDelete)
		{
			LobSystemStruct[] lobSystemsReferencedByEntitiesAssociatedWithModel = LobSystemAccessor.Value.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelStruct.Id, LobSystemConstants.LobSystemsInModelQuery.OwnedLobSystemsInModel, modelStruct.PartitionId, dbSessionWrapper);
			foreach (LobSystemStruct lobSystemStruct in lobSystemsReferencedByEntitiesAssociatedWithModel)
			{
				if (!LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
				{
					ULS.SendTraceTag(1731226475u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper), (MemberInfo)MetadataObjectType, lobSystemStruct.Name));
					throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ModelAdmin_ChildLobSystemsPreventDelete"), new object[2] { modelStruct.Name, lobSystemStruct.Name }), MetadataObjectType, lobSystemStruct.Name, ExceptionHelper.Instance);
				}
			}
			EntityStruct[] entitiesReferencedByModelId = EntityAccessor.Value.GetEntitiesReferencedByModelId(modelStruct.Id, EntityConstants.EntitiesInModelQuery.OwnedEntitiesInModel, activeOnly: false, modelStruct.PartitionId, dbSessionWrapper);
			foreach (EntityStruct metadataObject in entitiesReferencedByModelId)
			{
				EntityAccessor.Value.Delete(metadataObject, dbSessionWrapper);
				flag = true;
			}
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteModelById", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@AllowOrphanedEntities", DbType.Boolean, !cascadeDelete, dbCommand);
		DeleteCommon(dbCommand, modelStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, modelStruct, dbSessionWrapper);
		if (flag)
		{
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.ActionObjectCache | MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache, modelStruct.PartitionId, dbSessionWrapper);
		}
	}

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
		return ModelParser.MergeXml(xmlReader, parseContext, packageContents, (string name) => GetModelByName(name, applicationRegistryStruct.PartitionId, dbSessionWrapper), delegate(ModelStruct modelStruct)
		{
			ReadResources(modelStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		}, delegate
		{
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				return (LobSystemStruct)LobSystemAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, applicationRegistryStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper);
			}
			throw new InvalidProgramException();
		});
	}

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
		CheckCreateAccess(applicationRegistryStruct, dbSessionWrapper);
		return ReadXmlInternal(xmlReader, parseContext, packageContents, applicationRegistryStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced, updateModel);
	}

	public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		throw new InvalidProgramException();
	}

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
		ModelStruct modelStruct = ModelParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, bool isCached)
		{
			ModelStruct modelStruct2 = null;
			try
			{
				modelStruct2 = GetModelByName(name, applicationRegistryStruct.PartitionId, dbSessionWrapper);
			}
			catch (MetadataObjectNotFoundException)
			{
			}
			if (modelStruct2 == null)
			{
				if (!updateModel)
				{
					return CreateInternal(new ModelStruct(0u, name, isCached, 0, applicationRegistryStruct.PartitionId), applicationRegistryStruct, dbSessionWrapper);
				}
				ULS.SendTraceTag(2471691u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Cannot find Model with Name = '{0}'.", new object[1] { name }));
				throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ModelNameNotFound"), new object[1] { name }));
			}
			if (updateModel)
			{
				return modelStruct2;
			}
			throw new DuplicateMetadataObjectException(modelStruct2.Name, "name", MetadataObjectType);
		}, delegate(ModelStruct metadataObjectStruct)
		{
			ReadResources(metadataObjectStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		}, delegate
		{
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				return (LobSystemStruct)LobSystemAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, applicationRegistryStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			}
			throw new InvalidProgramException();
		});
		if (!updateModel)
		{
			foreach (EntityStruct parsedEntityStruct in parseContext.GetParsedEntityStructs())
			{
				Value.AddEntityToModelInternal(modelStruct, parsedEntityStruct, dbSessionWrapper);
			}
		}
		return modelStruct;
	}

	internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		throw new InvalidProgramException();
	}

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
			LobSystemStruct[] array = lobSystemsReferencedByEntitiesAssociatedWithModel;
			foreach (LobSystemStruct metadataObjectStruct2 in array)
			{
				LobSystemAccessor.Value.WriteXml(metadataObjectStruct2, xmlWriter, packageContents, modelStruct, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new ModelStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
	}

	protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		return new EntityStruct[0];
	}
}

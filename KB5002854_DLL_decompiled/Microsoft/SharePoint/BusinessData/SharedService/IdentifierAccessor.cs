using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class IdentifierAccessor : AccessControlledMetadataObjectAccessor
{
	private static IdentifierAccessor value;

	private static object syncRoot = new object();

	public static IdentifierAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new IdentifierAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IIdentifier);

	protected IdentifierAccessor()
	{
	}

	public IdentifierStruct[] GetIdentifiersForEntity(uint entityId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999656u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetIdentifiersForEntity for Entity with Id " + entityId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetIdentifiersForEntityWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<IdentifierStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint identifierId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<IdentifierStruct>(identifierId, performErrorCheck, partitionId, "proc_ar_GetIdentifierById", dbSessionWrapper);
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		CheckCreateAccess(entityStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as IdentifierStruct, entityStruct as EntityStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private IdentifierStruct CreateInternal(IdentifierStruct rawValues, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		if (string.IsNullOrEmpty(rawValues.TypeName))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_BadTypeName"), "rawValues.TypeName");
		}
		if (rawValues.TypeName.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeNameTooLong"), "rawValues.TypeName");
		}
		try
		{
			Type type = Type.GetType(rawValues.TypeName, throwOnError: false);
			if (!(type == typeof(short)) && !(type == typeof(int)) && !(type == typeof(long)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(string)) && !(type == typeof(bool)) && !(type == typeof(DateTime)) && !(type == typeof(float)) && !(type == typeof(double)) && !(type == typeof(decimal)) && !(type == typeof(char)) && !(type == typeof(byte)) && !(type == typeof(sbyte)) && !(type == typeof(Guid)) && !(type == typeof(TimeSpan)))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_PrimitivesOnly"), new object[1] { rawValues.TypeName }), "rawValues.TypeName");
			}
			rawValues.TypeName = type.FullName;
		}
		catch (TypeLoadException innerException)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeLoad"), "rawValues.TypeName", innerException);
		}
		catch (FileNotFoundException innerException2)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeFileNotFound"), "rawValues.TypeName", innerException2);
		}
		catch (FileLoadException innerException3)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeFileLoad"), "rawValues.TypeName", innerException3);
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateIdentifier", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@TypeName", DbType.String, rawValues.TypeName, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (IdentifierStruct)PostCreate(dbCommand, 20, rawValues, entityStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
		base.Update((MetadataObjectStruct)identifierStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateIdentifierById", dbSessionWrapper);
		UpdateCommon(dbCommand, identifierStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@TypeName", DbType.String, identifierStruct.TypeName, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 20, identifierStruct, "Entity", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache, identifierStruct.PartitionId, dbSessionWrapper);
		return identifierStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
		base.Delete((MetadataObjectStruct)identifierStruct, dbSessionWrapper);
		DeleteInternal(identifierStruct, allowDeleteOnActiveEntity: false, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache, identifierStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(IdentifierStruct identifierStruct, bool allowDeleteOnActiveEntity, DbSessionWrapper dbSessionWrapper)
	{
		if (identifierStruct == null)
		{
			throw new ArgumentNullException("identifierStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteIdentifierById", dbSessionWrapper);
		DeleteCommon(dbCommand, identifierStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@DeleteActiveReferences", DbType.Boolean, allowDeleteOnActiveEntity, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, identifierStruct, dbSessionWrapper);
	}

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
		MetadataObjectStruct metadataObjectStruct = IdentifierParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			IdentifierStruct[] identifiersForEntity = GetIdentifiersForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			foreach (IdentifierStruct identifierStruct in identifiersForEntity)
			{
				if (identifierStruct.Name.Equals(name))
				{
					return identifierStruct;
				}
			}
			return (IdentifierStruct)null;
		}, delegate(IdentifierStruct identifierStruct)
		{
			ReadResources(identifierStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		});
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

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
		CheckCreateAccess(entityStruct, dbSessionWrapper);
		MetadataObjectStruct metadataObjectStruct = ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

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
		return IdentifierParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, string typeName)
		{
			IdentifierStruct identifierStruct = CreateInternal(new IdentifierStruct(0u, name, isCached, 0, typeName, 0, entityStruct.Id, entityStruct.PartitionId), entityStruct as EntityStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(identifierStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return identifierStruct;
		}, delegate(IdentifierStruct identifierStruct)
		{
			ReadResources(identifierStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		});
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		xmlWriter.WriteStartElement("Identifier", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			Type type = Type.GetType(identifierStruct.TypeName, throwOnError: true);
			xmlWriter.WriteAttributeString("TypeName", Util.IsPrimitive(type) ? type.FullName : type.AssemblyQualifiedName);
		}
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new IdentifierStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
		identifierStruct.TypeName = (string)reader["TypeName"];
		identifierStruct.EntityId = Convert.ToUInt32((int)reader["EntityId"]);
		identifierStruct.OrdinalNumber = (byte)reader["OrdinalNumber"];
	}

	protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			metadataObjectStruct.ResolveParent(dbSessionWrapper);
		}
		IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
		return EntityAccessor.Value.GetMetadataObjectById(identifierStruct.EntityId, identifierStruct.PartitionId, dbSessionWrapper);
	}
}

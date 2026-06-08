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

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class AssociationAccessor : MethodInstanceAccessor
{
	private static AssociationAccessor value;

	private static object syncRoot = new object();

	public new static AssociationAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new AssociationAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IAssociation);

	protected AssociationAccessor()
	{
	}

	public AssociationStruct[] GetAssociationsForDataClass(uint dataClassId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (dataClassId == 0)
		{
			throw new ArgumentOutOfRangeException("dataClassId");
		}
		ULS.SendTraceTag(962999138u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationsForDataClass for DataClass with Id " + dataClassId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationsForDataClassWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, dataClassId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		AssociationStruct[] array = CreateTStructs<AssociationStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
		AssociationStruct[] array2 = array;
		foreach (AssociationStruct associationStruct in array2)
		{
			AugmentStruct(associationStruct, dbSessionWrapper);
		}
		return array;
	}

	public AssociationStruct[] GetAssociationsForMethod(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (methodId == 0)
		{
			throw new ArgumentOutOfRangeException("methodId");
		}
		ULS.SendTraceTag(962999139u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationsForMethod for Method with Id " + methodId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationsForMethodWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		AssociationStruct[] array = CreateTStructs<AssociationStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
		AssociationStruct[] array2 = array;
		foreach (AssociationStruct associationStruct in array2)
		{
			AugmentStruct(associationStruct, dbSessionWrapper);
		}
		return array;
	}

	public AssociationStruct[] GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		if (role != 1 && role != 0)
		{
			throw new ArgumentOutOfRangeException("role");
		}
		ULS.SendTraceTag(962999140u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationsForEntityAndRole for Entity with Id " + entityId + " and Role " + role);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationsForEntityAndRoleWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityRole", DbType.Byte, role, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Byte, activeOnly, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		AssociationStruct[] array = CreateTStructs<AssociationStruct>(dbSessionWrapper, dbCommand, withCount: true, partitionId);
		AssociationStruct[] array2 = array;
		foreach (AssociationStruct associationStruct in array2)
		{
			AugmentStruct(associationStruct, dbSessionWrapper);
		}
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -2)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[1] { entityId }), null, "Id=" + entityId);
		}
		return array;
	}

	public AssociationMemberStruct[] GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (associationId == 0)
		{
			throw new ArgumentOutOfRangeException("associationId");
		}
		if (role != 1 && role != 0)
		{
			throw new ArgumentOutOfRangeException("role");
		}
		ULS.SendTraceTag(962999141u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationMembersInRole for Association with Id " + associationId + " and Role d" + role);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationMembersInRoleWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@AssociationId", DbType.Int32, associationId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityRole", DbType.Byte, role, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		dataReader.Read();
		AssociationMemberStruct[] array = new AssociationMemberStruct[(int)dataReader[0]];
		dataReader.NextResult();
		int num = 0;
		while (dataReader.Read())
		{
			object obj = dataReader["_EntityName"];
			object obj2 = dataReader["_EntityNamespace"];
			object obj3 = dataReader["EntityId"];
			array[num] = new AssociationMemberStruct(associationId, (obj3 != DBNull.Value) ? Convert.ToUInt32((int)obj3) : 0u, role, (obj != DBNull.Value) ? ((string)obj) : null, (obj2 != DBNull.Value) ? ((string)obj2) : null, (Guid)dataReader["PartitionId"]);
			num++;
		}
		if (array.Length >= 1)
		{
			return array;
		}
		throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { associationId.ToString(CultureInfo.CurrentCulture) }));
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint associationId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		AssociationStruct metadataObjectById = GetMetadataObjectById<AssociationStruct>(associationId, performErrorCheck, partitionId, "proc_ar_GetAssociationById", dbSessionWrapper);
		if (metadataObjectById != null)
		{
			if ((int)metadataObjectById.MethodInstanceType != 13 && (int)metadataObjectById.MethodInstanceType != 14 && (int)metadataObjectById.MethodInstanceType != 15 && (int)metadataObjectById.MethodInstanceType != 22 && (int)metadataObjectById.MethodInstanceType != 23)
			{
				throw new InvalidMetadataObjectException(associationId, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), "MethodInstanceType", MetadataObjectType);
			}
			AugmentStruct(metadataObjectById, dbSessionWrapper);
		}
		return metadataObjectById;
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (methodStruct == null)
		{
			throw new ArgumentNullException("methodStruct");
		}
		MethodStruct methodStruct2 = methodStruct as MethodStruct;
		EntityStruct parentStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
		CheckCreateAccess(parentStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as AssociationStruct, methodStruct2, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private AssociationStruct CreateInternal(AssociationStruct rawValues, MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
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
		CreateCommon(dbCommand, rawValues);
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
		DbObjectFactory.Value.CreateProviderDataParameter("@ReturnTypeDescriptorId", DbType.Int32, (rawValues.ReturnTypeDescriptorId != 0) ? ((object)rawValues.ReturnTypeDescriptorId) : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Byte, rawValues.MethodInstanceType, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SourceEntities", DbType.String, stringBuilder2.ToString(), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@DestinationEntity", DbType.String, stringBuilder.ToString(), dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		EntityStruct entityStruct = null;
		TypeDescriptorStruct typeDescriptorStruct = null;
		ParameterStruct parameterStruct = null;
		if (num != 0)
		{
			entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			if (rawValues.ReturnTypeDescriptorId != 0)
			{
				typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(rawValues.ReturnTypeDescriptorId, methodStruct.PartitionId, dbSessionWrapper);
				parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			}
		}
		return num switch
		{
			-300 => throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_DuplicateSourceEntity")), 
			-203 => throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadReturnTypeDescriptor"), new object[2]
			{
				rawValues.Name,
				Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown")
			}), "rawValues.ReturnTypeDescriptorId"), 
			-204 => throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), "rawValues.ReturnTypeDescriptorId"), 
			-206 => throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MissingReturnTypeDescriptor"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId"), 
			-217 => throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_NoInputParameter"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), rawValues.Id, rawValues.Name, "MethodInstanceType", MetadataObjectType), 
			-207 => throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldBeCollection"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId"), 
			-208 => throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldNotBeCollection"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId"), 
			-212 => throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorParameterRootTypeDescriptorShouldBeCollection"), parameterStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId"), 
			_ => (AssociationStruct)PostCreate(dbCommand, 15, rawValues, methodStruct, dbSessionWrapper), 
		};
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AssociationStruct associationStruct = metadataObjectStruct as AssociationStruct;
		base.Update((MetadataObjectStruct)associationStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateAssociationById", dbSessionWrapper);
		UpdateCommon(dbCommand, associationStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, associationStruct.MethodId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ReturnTypeDescriptorId", DbType.Int32, (associationStruct.ReturnTypeDescriptorId != 0) ? ((object)associationStruct.ReturnTypeDescriptorId) : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Int32, associationStruct.MethodInstanceType, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 15, associationStruct, "Method", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationObjectCache, associationStruct.PartitionId, dbSessionWrapper);
		return associationStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AssociationStruct associationStruct = metadataObjectStruct as AssociationStruct;
		CheckCreateAccess(associationStruct, dbSessionWrapper);
		DeleteInternal(associationStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, associationStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(AssociationStruct associationStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (associationStruct == null)
		{
			throw new ArgumentNullException("associationStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteAssociationById", dbSessionWrapper);
		DeleteCommon(dbCommand, associationStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, associationStruct, dbSessionWrapper);
	}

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
		MetadataObjectStruct metadataObjectStruct = AssociationParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			AssociationStruct[] associationsForMethod = GetAssociationsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
			foreach (AssociationStruct associationStruct in associationsForMethod)
			{
				if (associationStruct.Name.Equals(name))
				{
					return associationStruct;
				}
			}
			return (AssociationStruct)null;
		}, delegate(AssociationStruct associationStruct)
		{
			ReadResources(associationStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		});
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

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
		CheckCreateAccess(methodStruct, dbSessionWrapper);
		MetadataObjectStruct metadataObjectStruct = ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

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
			ParameterStruct[] parametersForMethod = ParameterAccessor.Value.GetParametersForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
			foreach (ParameterStruct parameterStruct in parametersForMethod)
			{
				if (parameterStruct.Name.Equals(returnParameterName))
				{
					return parameterStruct;
				}
			}
			return (ParameterStruct)null;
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
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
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
			AssociationStruct associationStruct = CreateInternal(new AssociationStruct(0u, name, isCached, 0, miType, isDefault: false, methodStruct.Id, returnTypeDescriptor?.Id ?? 0, array, array2, destination.Name, destination.Namespace, 0u, methodStruct.PartitionId), methodStruct as MethodStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(associationStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return associationStruct;
		}, delegate(AssociationStruct association, IDictionary locNames, IDictionary props, IAccessControlList acl)
		{
			AppendLocalizedDisplayNamesPropertiesAndSecurityInternal(association, locNames, props, acl, parseContext, packageContents, dbSessionWrapper);
		});
	}

	private void AppendLocalizedDisplayNamesPropertiesAndSecurityInternal(AssociationStruct associationStruct, IDictionary readLocalizedNames, IDictionary readProperties, IAccessControlList acl, ParseContext context, PackageContents packageContents, DbSessionWrapper dbSessionWrapper)
	{
		LocalizedNameStruct[] allLocalizedNames = GetAllLocalizedNames(associationStruct, null, merged: false, dbSessionWrapper);
		IDictionary<int, string> dictionary = new Dictionary<int, string>();
		LocalizedNameStruct[] array = allLocalizedNames;
		foreach (LocalizedNameStruct localizedNameStruct in array)
		{
			dictionary[Convert.ToInt32(localizedNameStruct.LCID)] = localizedNameStruct.Value;
		}
		PropertyStruct[] allProperties = GetAllProperties(associationStruct, null, merged: false, dbSessionWrapper);
		IDictionary<string, object> dictionary2 = new Dictionary<string, object>();
		PropertyStruct[] array2 = allProperties;
		foreach (PropertyStruct propertyStruct in array2)
		{
			dictionary2[propertyStruct.Name] = propertyStruct.GetValue();
		}
		if ((packageContents & PackageContents.Properties) == PackageContents.Properties)
		{
			foreach (DictionaryEntry readProperty in readProperties)
			{
				if (dictionary2.ContainsKey((string)readProperty.Key))
				{
					context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PropertyCollectionAdmin_Exists"), new object[3]
					{
						readProperty.Key,
						(readProperty.Value != null) ? readProperty.Value.ToString() : "null",
						associationStruct.Name
					}));
				}
				SavePropertyInternal(associationStruct, new PropertyStruct(associationStruct.Id, (string)readProperty.Key, null, readProperty.Value, null), dbSessionWrapper);
			}
		}
		if ((packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames)
		{
			foreach (DictionaryEntry readLocalizedName in readLocalizedNames)
			{
				if (dictionary.ContainsKey((int)readLocalizedName.Key))
				{
					context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedNameCollectionAdmin_Exists"), new object[2] { readLocalizedName.Key, readLocalizedName.Value }));
				}
				SaveLocalizedNameInternal(associationStruct, Convert.ToUInt32(readLocalizedName.Key, CultureInfo.InvariantCulture), (string)readLocalizedName.Value, null, dbSessionWrapper);
			}
		}
		if ((packageContents & PackageContents.Permissions) == PackageContents.Permissions && acl != null)
		{
			((BdcAccessControlList)(object)acl).SaveAs(associationStruct, null, dbSessionWrapper);
		}
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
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
			xmlWriter.WriteAttributeString("Type", ((object)associationStruct.MethodInstanceType).ToString());
			if (associationStruct.ReturnTypeDescriptorId != 0)
			{
				TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(associationStruct.ReturnTypeDescriptorId, associationStruct.PartitionId, dbSessionWrapper);
				ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
				xmlWriter.WriteAttributeString("ReturnParameterName", parameterStruct.Name);
				if (typeDescriptorStruct.ParentTypeDescriptorId != 0)
				{
					string text = "";
					TypeDescriptorStruct typeDescriptorStruct2 = typeDescriptorStruct;
					TypeDescriptorStruct typeDescriptorStruct3 = null;
					do
					{
						typeDescriptorStruct3 = ((typeDescriptorStruct2.ParentTypeDescriptorId == 0) ? null : ((TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(typeDescriptorStruct2.ParentTypeDescriptorId, typeDescriptorStruct2.PartitionId, dbSessionWrapper)));
						if (typeDescriptorStruct3 != null && (short)(typeDescriptorStruct3.Flags & 8) == 8)
						{
							text = ((text.Length == 0) ? "[0]" : ((text[0] != '[') ? string.Format(CultureInfo.InvariantCulture, "[0].{0}", new object[1] { text }) : string.Format(CultureInfo.InvariantCulture, "[0]{0}", new object[1] { text })));
						}
						else
						{
							string text2 = Util.EscapeDotNotationPath(typeDescriptorStruct2.Name);
							text = ((text.Length == 0) ? text2 : ((text[0] != '[') ? string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text2, text }) : string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text2, text })));
						}
						typeDescriptorStruct2 = typeDescriptorStruct3;
					}
					while (typeDescriptorStruct3 != null);
					xmlWriter.WriteAttributeString("ReturnTypeDescriptorPath", text);
				}
			}
			LocalizedNameStruct[] allLocalizedNames = GetAllLocalizedNames(associationStruct, null, merged: false, dbSessionWrapper);
			string text3 = null;
			LocalizedNameStruct[] array = allLocalizedNames;
			foreach (LocalizedNameStruct localizedNameStruct in array)
			{
				if (localizedNameStruct.LCID == 0)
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

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new AssociationStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		AssociationStruct associationStruct = metadataObjectStruct as AssociationStruct;
		object obj = reader["AssociationGroupId"];
		associationStruct.AssociationGroupId = ((obj != DBNull.Value) ? Convert.ToUInt32(obj, CultureInfo.InvariantCulture) : 0u);
	}

	protected virtual void AugmentStruct(AssociationStruct associationStruct, DbSessionWrapper dbSessionWrapper)
	{
		AssociationMemberStruct[] associationMembersInRole = GetAssociationMembersInRole(associationStruct.Id, 0, associationStruct.PartitionId, dbSessionWrapper);
		AssociationMemberStruct[] associationMembersInRole2 = GetAssociationMembersInRole(associationStruct.Id, 1, associationStruct.PartitionId, dbSessionWrapper);
		associationStruct.SourceEntityNames = new string[associationMembersInRole.Length];
		associationStruct.SourceEntityNamespaces = new string[associationMembersInRole.Length];
		for (int i = 0; i < associationStruct.SourceEntityNames.Length; i++)
		{
			if (associationMembersInRole[i].EntityId == 0)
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
		if (associationMembersInRole2[0].EntityId == 0)
		{
			associationStruct.DestinationEntityName = associationMembersInRole2[0]._EntityName;
			associationStruct.DestinationEntityNamespace = associationMembersInRole2[0]._EntityNamespace;
		}
		else
		{
			EntityStruct entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(associationMembersInRole2[0].EntityId, associationStruct.PartitionId, dbSessionWrapper);
			associationStruct.DestinationEntityName = entityStruct2.Name;
			associationStruct.DestinationEntityNamespace = entityStruct2.Namespace;
		}
	}
}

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

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class ParameterAccessor : AccessControlledMetadataObjectAccessor
{
	private static ParameterAccessor value;

	private static object syncRoot = new object();

	public static ParameterAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new ParameterAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IParameter);

	protected ParameterAccessor()
	{
	}

	public ParameterStruct[] GetParametersForMethod(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999859u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetParametersForMethod for Method with Id " + methodId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetParametersForMethodWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<ParameterStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public bool IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (parameterId == 0)
		{
			throw new ArgumentOutOfRangeException("parameterId");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_IsParameterReferencedByMethodInstance", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, parameterId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		int num = Convert.ToInt32(((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value, CultureInfo.InvariantCulture);
		return num switch
		{
			-2 => throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { parameterId.ToString(CultureInfo.CurrentCulture) })), 
			0 => dataReader.Read(), 
			_ => throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType), 
		};
	}

	public string GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		if (parameterStruct == null)
		{
			throw new ArgumentNullException("parameterStruct");
		}
		if (parameterStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("ParameterStruct.Id");
		}
		PropertyStruct[] allProperties = GetAllProperties(parameterStruct, null, merged: false, dbSessionWrapper);
		Type type = null;
		try
		{
			object obj = null;
			PropertyStruct[] array = allProperties;
			foreach (PropertyStruct propertyStruct in array)
			{
				if (propertyStruct.Name == "TypeReflectorTypeName")
				{
					obj = propertyStruct.GetValue();
					break;
				}
			}
			if (obj != null)
			{
				string typeName = obj as string;
				if (obj == null)
				{
					throw new InvalidOperationException("Type Mismatch on TypeReflectorType property");
				}
				type = Type.GetType(typeName, throwOnError: true);
				if (!typeof(ITypeReflector).IsAssignableFrom(type))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadSubclassSysUtil"), "typeReflectorTypeName");
				}
			}
		}
		catch (TypeLoadException innerException)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeLoad"), "typeReflectorTypeName", innerException);
		}
		catch (FileNotFoundException innerException2)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileNotFound"), "typeReflectorTypeName", innerException2);
		}
		catch (FileLoadException innerException3)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileLoad"), "typeReflectorTypeName", innerException3);
		}
		if (type == null)
		{
			MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			LobSystemStruct lobSystemStruct = (LobSystemStruct)LobSystemAccessor.Value.GetMetadataObjectById(entityStruct.LobSystemId, entityStruct.PartitionId, dbSessionWrapper);
			ITypeReflector defaultTypeReflector = ((ISystemUtility)Activator.CreateInstance(Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, dbSessionWrapper), throwOnError: true), nonPublic: true)).DefaultTypeReflector;
			if (defaultTypeReflector != null)
			{
				type = ((object)defaultTypeReflector).GetType();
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

	public override MetadataObjectStruct GetMetadataObjectById(uint parameterId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<ParameterStruct>(parameterId, performErrorCheck, partitionId, "proc_ar_GetParameterById", dbSessionWrapper);
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (methodStruct == null)
		{
			throw new ArgumentNullException("methodStruct");
		}
		CheckCreateAccess(methodStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as ParameterStruct, methodStruct as MethodStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private ParameterStruct CreateInternal(ParameterStruct rawValues, MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (methodStruct == null)
		{
			throw new ArgumentNullException("methodStruct");
		}
		if (!Enum.IsDefined(typeof(DirectionType), rawValues.Direction))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_DirectionInvalidException"), "direction");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateParameter", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Direction", DbType.Byte, rawValues.Direction, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -100)
		{
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_MultipleReturnParameters"), new object[3] { methodStruct.Name, entityStruct.Name, entityStruct.Namespace }), "rawValues.Direction");
		}
		return (ParameterStruct)PostCreate(dbCommand, 255, rawValues, methodStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
		base.Update((MetadataObjectStruct)parameterStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateParameterById", dbSessionWrapper);
		UpdateCommon(dbCommand, parameterStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@Direction", DbType.Byte, parameterStruct.Direction, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@OrdinalNumber", DbType.Byte, parameterStruct.OrdinalNumber, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 255, parameterStruct, "Method", dbSessionWrapper);
		switch ((int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value)
		{
		case -100:
		{
			MethodStruct methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
			EntityStruct entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_MultipleReturnParametersObjectException"), new object[3] { methodStruct2.Name, entityStruct2.Name, entityStruct2.Namespace }), parameterStruct.Id, parameterStruct.Name, "DirectionType", MetadataObjectType);
		}
		case -103:
		{
			MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_ReadonlyTypeDescriptorOnInParameter"), new object[3] { methodStruct.Name, entityStruct.Name, entityStruct.Namespace }), parameterStruct.Id, parameterStruct.Name, "DirectionType", MetadataObjectType);
		}
		case -102:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_DirectionIsInWhenUsedAsReturnParameter"), new object[1] { parameterStruct.Id }));
		default:
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ParameterObjectCache, parameterStruct.PartitionId, dbSessionWrapper);
			return parameterStruct;
		}
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
		base.Delete((MetadataObjectStruct)parameterStruct, dbSessionWrapper);
		DeleteInternal(parameterStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ParameterObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache, parameterStruct.PartitionId, dbSessionWrapper);
	}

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
		DeleteCommon(dbCommand, parameterStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, parameterStruct, dbSessionWrapper);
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
		MetadataObjectStruct metadataObjectStruct = ParameterParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			ParameterStruct[] parametersForMethod = GetParametersForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
			foreach (ParameterStruct parameterStruct in parametersForMethod)
			{
				if (parameterStruct.Name.Equals(name))
				{
					return parameterStruct;
				}
			}
			return (ParameterStruct)null;
		}, delegate(ParameterStruct parameterStruct)
		{
			ReadResources(parameterStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		}, (ParameterStruct parameterStruct) => TypeDescriptorAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, parameterStruct, null, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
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
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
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
		return ParameterParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, DirectionType directionType)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			ParameterStruct parameterStruct = CreateInternal(new ParameterStruct(0u, name, isCached, 0, 0, directionType, methodStruct.Id, 0u, methodStruct.PartitionId), methodStruct as MethodStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(parameterStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return parameterStruct;
		}, delegate(ParameterStruct parameterStruct)
		{
			ReadResources(parameterStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		}, (ParameterStruct parameterStruct) => TypeDescriptorAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, parameterStruct, null, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced));
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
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
			xmlWriter.WriteAttributeString("Direction", ((object)parameterStruct.Direction).ToString());
		}
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		TypeDescriptorStruct rootTypeDescriptorForParameter = TypeDescriptorAccessor.Value.GetRootTypeDescriptorForParameter(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
		if (rootTypeDescriptorForParameter != null)
		{
			TypeDescriptorAccessor.Value.WriteXml(rootTypeDescriptorForParameter, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		}
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new ParameterStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		base.FillStruct(metadataObjectStruct, reader);
		ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
		byte b = (byte)reader["Direction"];
		if (!Enum.IsDefined(typeof(DirectionType), (int)b))
		{
			throw new InvalidMetadataObjectException(Convert.ToUInt32((int)reader["Id"]), (string)reader["Name"], "Direction", typeof(ParameterStruct));
		}
		parameterStruct.MethodId = Convert.ToUInt32((int)reader["MethodId"]);
		parameterStruct.OrdinalNumber = (byte)reader["OrdinalNumber"];
		parameterStruct.Direction = (DirectionType)Enum.ToObject(typeof(DirectionType), b);
		object obj = reader["RootTypeDescriptorId"];
		parameterStruct.RootTypeDescriptorId = ((obj != DBNull.Value) ? Convert.ToUInt32(obj, CultureInfo.InvariantCulture) : 0u);
	}

	protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			metadataObjectStruct.ResolveParent(dbSessionWrapper);
		}
		ParameterStruct parameterStruct = metadataObjectStruct as ParameterStruct;
		return MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
	}
}

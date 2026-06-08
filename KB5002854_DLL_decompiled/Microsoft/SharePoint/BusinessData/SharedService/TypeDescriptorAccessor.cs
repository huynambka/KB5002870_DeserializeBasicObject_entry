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

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class TypeDescriptorAccessor : AccessControlledMetadataObjectAccessor
{
	private static TypeDescriptorAccessor value;

	private static object syncRoot = new object();

	public static TypeDescriptorAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new TypeDescriptorAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(ITypeDescriptor);

	protected TypeDescriptorAccessor()
	{
	}

	public TypeDescriptorStruct[] GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		IList<TypeDescriptorStruct> list = new List<TypeDescriptorStruct>(5);
		if ((short)(typeDescriptorStruct.Flags & 0x4000) == 16384)
		{
			GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct, list, 0u, dbSessionWrapper);
		}
		TypeDescriptorStruct[] array = new TypeDescriptorStruct[list.Count];
		list.CopyTo(array, 0);
		return array;
	}

	protected void GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct root, IList<TypeDescriptorStruct> collector, uint recursionLevel, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (recursionLevel > 20)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MaxTypeDescriptorNestingLevel_Exceeded"), new object[2] { root.Id, 20u }));
		}
		if ((short)(root.Flags & 0x4000) != 16384)
		{
			return;
		}
		if (root.IdentifierId != 0 || (root.IdentifierReferenceName != null && root.IdentifierReferenceEntityName != null && root.IdentifierReferenceEntityNamespace != null))
		{
			collector.Add(root);
		}
		TypeDescriptorStruct[] childTypeDescriptorsForTypeDescriptor = GetChildTypeDescriptorsForTypeDescriptor(root.Id, root.PartitionId, dbSessionWrapper);
		foreach (TypeDescriptorStruct typeDescriptorStruct in childTypeDescriptorsForTypeDescriptor)
		{
			if ((short)(typeDescriptorStruct.Flags & 0x4000) != 16384)
			{
				GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct, collector, recursionLevel + 1, dbSessionWrapper);
			}
		}
	}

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
		ULS.SendTraceTag(962999860u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetFieldTypeDescriptorsForMethodInstance with MethodInstanceName " + methodInstanceName + " on Entity with Name " + entityStruct.Name + " and Namespace " + entityStruct.Namespace);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetViewByMethodInstance", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodInstanceName", DbType.String, methodInstanceName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, entityStruct.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		TypeDescriptorStruct[] array = CreateTStructs<TypeDescriptorStruct>(dbSessionWrapper, dbCommand, withCount: false, entityStruct.PartitionId);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		return num switch
		{
			-200 => throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldTypeDescriptorCollection_Sql_200"), new object[2] { entityStruct.Name, entityStruct.Namespace }), MethodInstanceAccessor.Value.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2] { "MethodInstance.Name", methodInstanceName })), 
			-201 => throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldTypeDescriptorCollection_Sql_201"), "MethodInstance.Name", methodInstanceName, entityStruct.Name, entityStruct.Namespace)), 
			0 => array, 
			_ => throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType), 
		};
	}

	public TypeDescriptorStruct GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999862u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetRootTypeDescriptorForParameter for Parameter with Id " + parameterId);
		if (parameterId == 0)
		{
			throw new ArgumentOutOfRangeException("parameterId");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetRootTypeDescriptorForParameter", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, parameterId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		int num = Convert.ToInt32(((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value, CultureInfo.InvariantCulture);
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { parameterId.ToString(CultureInfo.CurrentCulture) }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		case 0:
			if (dataReader.Read())
			{
				TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)CreateStruct();
				FillStruct(typeDescriptorStruct, dataReader);
				return typeDescriptorStruct;
			}
			return null;
		}
	}

	public TypeDescriptorStruct[] GetChildTypeDescriptorsForTypeDescriptor(uint typeDescriptorId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (typeDescriptorId == 0)
		{
			throw new ArgumentOutOfRangeException("typeDescriptorId");
		}
		ULS.SendTraceTag(962999863u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetChildTypeDescriptorsForTypeDescriptor for TypeDescriptor with Id " + typeDescriptorId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetChildTypeDescriptorsForTypeDescriptorWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@ParentTypeDescriptorId", DbType.Int32, typeDescriptorId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<TypeDescriptorStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public TypeDescriptorStruct GetTypeDescriptorForDottedPath(uint parentId, string dottedPath, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (parentId == 0)
		{
			throw new ArgumentOutOfRangeException("parentId");
		}
		if (string.IsNullOrEmpty(dottedPath))
		{
			throw new ArgumentNullException("dottedPath");
		}
		ULS.SendTraceTag(1714842465u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetTypeDescriptorForDottedPath for TypeDescriptor or Parameter with Id " + parentId);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetTypeDescriptorForDottedPath", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@ParentTypeDescriptorOrParameterId", DbType.Int32, parentId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@DottedPath", DbType.String, dottedPath, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		int num = Convert.ToInt32(((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value, CultureInfo.InvariantCulture);
		if (num != 0)
		{
			HandleDotNotationErrors(dottedPath, num);
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		}
		if (dataReader.Read())
		{
			TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)CreateStruct();
			FillStruct(typeDescriptorStruct, dataReader);
			return typeDescriptorStruct;
		}
		throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2] { "DottedPath=", dottedPath }));
	}

	internal static void HandleDotNotationErrors(string dottedPath, int errorCode)
	{
		if (errorCode <= 0)
		{
			int num = -errorCode % 100;
			int num2 = -errorCode / 100;
			switch (num)
			{
			case 1:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TypeDescriptorMismatch"), new object[1] { dottedPath.Substring(0, num2) }));
			case 2:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEscapeChar"), new object[3]
				{
					dottedPath,
					dottedPath[num2 - 1],
					num2 - 1
				}));
			case 3:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_IndexerInvalidFollow"), new object[3]
				{
					dottedPath,
					dottedPath[num2 - 1],
					num2 - 1
				}));
			case 4:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_CharacterInIndexer"), new object[3]
				{
					dottedPath,
					dottedPath[num2 - 1],
					num2 - 1
				}));
			case 5:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ZeroLengthToken"), new object[2]
				{
					dottedPath,
					num2 - 1
				}));
			case 7:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEnd"), new object[2]
				{
					dottedPath,
					dottedPath[dottedPath.Length - 1]
				}));
			case 8:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TypeDescriptorMismatch"), new object[1] { dottedPath.Substring(0, num2) }));
			case 9:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TypeDescriptorMismatch"), new object[1] { dottedPath.Substring(0, num2) }));
			}
		}
	}

	public TypeDescriptorStruct[] GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (filterDescriptorId == 0)
		{
			throw new ArgumentOutOfRangeException("filterDescriptorId");
		}
		ULS.SendTraceTag(962999864u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetChildTypeDescriptorsForFilterDescriptor for FilterDescriptor with Id " + filterDescriptorId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetTypeDescriptorsForFilterDescriptorWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@FilterDescriptorId", DbType.Int32, filterDescriptorId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<TypeDescriptorStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public TypeDescriptorStruct[] GetTypeDescriptorsByNameAndLevelForParameter(uint parameterId, string name, int level, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999865u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetTypeDescriptorsByNameAndLevelForParameter for Name " + name + " and Parameter with Id " + parameterId);
		if (parameterId == 0)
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
		TypeDescriptorStruct[] result = CreateTStructs<TypeDescriptorStruct>(dbSessionWrapper, dbCommand, withCount: false, partitionId);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -2)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[1] { parameterId }), null, "Id=" + parameterId);
		}
		return result;
	}

	public uint GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
	{
		uint num = 0u;
		for (uint parentTypeDescriptorId = typeDescriptorStruct.ParentTypeDescriptorId; parentTypeDescriptorId != 0; parentTypeDescriptorId = typeDescriptorStruct.ParentTypeDescriptorId)
		{
			num++;
			typeDescriptorStruct = (TypeDescriptorStruct)GetMetadataObjectById(typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		}
		return num;
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<TypeDescriptorStruct>(typeDescriptorId, performErrorCheck, partitionId, "proc_ar_GetTypeDescriptorById", dbSessionWrapper);
	}

	public DefaultValueStruct[] GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (typeDescriptorId == 0)
		{
			throw new ArgumentOutOfRangeException("typeDescriptorId");
		}
		ULS.SendTraceTag(962999905u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetDefaultValuesForTypeDescriptor for TypeDescriptor with Id " + typeDescriptorId);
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
					TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)GetMetadataObjectById(typeDescriptorId, performErrorCheck: true, partitionId, dbSessionWrapper);
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadDefaultValue"), new object[2] { typeDescriptorStruct.Name, typeDescriptorStruct.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "DefaultValue", MetadataObjectType);
				}
				num++;
			}
		}
		int num2 = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num2)
		{
		case -2:
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { typeDescriptorId.ToString(CultureInfo.CurrentCulture) }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num2 }), MetadataObjectType);
		case 0:
		{
			DefaultValueStruct[] array = new DefaultValueStruct[list.Count];
			list.CopyTo(array, 0);
			return array;
		}
		}
	}

	public void SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (defaultValueStruct == null)
		{
			throw new ArgumentNullException("defaultValueStruct");
		}
		if (defaultValueStruct.SerializableForm is string { Length: >8000 })
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueTooLong"), "defaultValue");
		}
		TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)GetMetadataObjectById(defaultValueStruct.TypeDescriptorId, partitionId, dbSessionWrapper);
		if (!GetAccessControlList(typeDescriptorStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226476u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(GetAccessControlList(typeDescriptorStruct, dbSessionWrapper), (MemberInfo)MetadataObjectType, typeDescriptorStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, typeDescriptorStruct.Name, ExceptionHelper.Instance);
		}
		SetDefaultValuesForTypeDescriptorInternal(defaultValueStruct, partitionId, dbSessionWrapper);
	}

	internal void SetDefaultValuesForTypeDescriptorInternal(DefaultValueStruct defaultValueStruct, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (defaultValueStruct == null)
		{
			throw new ArgumentNullException("defaultValueStruct");
		}
		if (defaultValueStruct.SerializableForm is string { Length: >8000 })
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueTooLong"), "defaultValue");
		}
		TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)GetMetadataObjectById(defaultValueStruct.TypeDescriptorId, partitionId, dbSessionWrapper);
		object serializableForm = defaultValueStruct.SerializableForm;
		ULS.SendTraceTag(962999906u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling SetDefaultValuesForTypeDescriptor for TypeDescriptor with Id " + defaultValueStruct.TypeDescriptorId + " and MethodInstance with Id " + defaultValueStruct.MethodInstanceId + " and value " + string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { serializableForm }));
		serializableForm = ((serializableForm == null || serializableForm == DBNull.Value) ? DBNull.Value : SqlVariantFormatter.ToSqlVariant(serializableForm));
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetDefaultValuesForTypeDescriptor", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@TypeDescriptorId", DbType.Int32, defaultValueStruct.TypeDescriptorId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodInstanceId", DbType.Int32, defaultValueStruct.MethodInstanceId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Value", DbType.Object, (serializableForm != null) ? serializableForm : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case 0:
			ULS.SendTraceTag(962999907u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Created default value '" + string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { serializableForm }) + "'");
			break;
		case -600:
		{
			MetadataObjectStruct metadataObjectById2 = MethodInstanceAccessor.Value.GetMetadataObjectById(defaultValueStruct.MethodInstanceId, partitionId, dbSessionWrapper);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueInvalid"), typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById2.Name, metadataObjectById2.Id));
		}
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_ExceededMetadataObjectLimit"), new object[3] { 15, "DefaultValue", "TypeDescriptor" }), MetadataObjectType, 15);
		case -2:
		{
			MetadataObjectStruct metadataObjectById = MethodInstanceAccessor.Value.GetMetadataObjectById(defaultValueStruct.MethodInstanceId, partitionId, dbSessionWrapper);
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueCantBeAdded"), typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById.Name, defaultValueStruct.MethodInstanceId), MetadataObjectType, "Id=" + typeDescriptorStruct.Id);
		}
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		}
	}

	public void DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (typeDescriptorId == 0)
		{
			throw new ArgumentOutOfRangeException("typeDescriptorId");
		}
		if (methodInstanceId == 0)
		{
			throw new ArgumentOutOfRangeException("methodInstanceId");
		}
		MetadataObjectStruct metadataObjectById = GetMetadataObjectById(typeDescriptorId, partitionId, dbSessionWrapper);
		if (!GetAccessControlList(metadataObjectById, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226477u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(GetAccessControlList(metadataObjectById, dbSessionWrapper), (MemberInfo)MetadataObjectType, metadataObjectById.Name));
			throw new AccessDeniedException(MetadataObjectType, metadataObjectById.Name, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962999908u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling DeleteDefaultValuesForTypeDescriptor for TypeDescriptor with Id " + typeDescriptorId + " and MethodInstance with Id " + methodInstanceId);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteDefaultValue", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@TypeDescriptorId", DbType.Int32, typeDescriptorId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodInstanceId", DbType.Int32, methodInstanceId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, typeDescriptorId, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case 0:
			ULS.SendTraceTag(962999909u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Deleted default value for TypeDescriptor with Id " + typeDescriptorId + " and MethodInstance with Id " + methodInstanceId);
			break;
		case -2:
		{
			MetadataObjectStruct metadataObjectById2 = MethodInstanceAccessor.Value.GetMetadataObjectById(methodInstanceId, partitionId, dbSessionWrapper);
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DefaultValueCantBeAdded"), metadataObjectById.Name, metadataObjectById.Id, metadataObjectById2.Name, methodInstanceId), MetadataObjectType, "Id=" + metadataObjectById.Id);
		}
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		}
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
	{
		throw new InvalidProgramException();
	}

	public TypeDescriptorStruct Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
	{
		if (parameterStruct == null)
		{
			throw new ArgumentNullException("parameterStruct");
		}
		CheckCreateAccess(parameterStruct, dbSessionWrapper);
		TypeDescriptorStruct result = CreateInternal(rawValues, parentTypeDescriptorStruct, parameterStruct, bdcServiceApplication, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private ITypeReflector GetTypeReflector(ParameterStruct ps, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		return (ITypeReflector)Activator.CreateInstance(Type.GetType(ParameterAccessor.Value.GetTypeReflectorTypeNameForParameter(ps, dbSessionWrapper), throwOnError: true), nonPublic: true);
	}

	private TypeDescriptorStruct CreateInternal(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Invalid comparison between Unknown and I4
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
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
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "TypeDescriptor" }), "rawValues.LobName");
		}
		if (parentTypeDescriptorStruct != null)
		{
			MetadataObjectStruct metadataObjectById = ParameterAccessor.Value.GetMetadataObjectById(parentTypeDescriptorStruct.ParameterId, parentTypeDescriptorStruct.PartitionId, dbSessionWrapper);
			if (metadataObjectById.Id != parameterStruct.Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ParentFromSameParameter"), parentTypeDescriptorStruct.Name, parentTypeDescriptorStruct.Id, rawValues.Name, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown")), "rawValues.ParentTypeDescriptorId");
			}
		}
		LobSystemStruct lobSystemStructForParameterStruct = GetLobSystemStructForParameterStruct(parameterStruct, dbSessionWrapper);
		if ((int)lobSystemStructForParameterStruct.SystemType != 9)
		{
			ITypeReflector typeReflector = GetTypeReflector(parameterStruct, dbSessionWrapper);
			try
			{
				ILobSystemStruct val = (ILobSystemStruct)(object)new ApplicationServerLobSystemStruct(lobSystemStructForParameterStruct, Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStructForParameterStruct, dbSessionWrapper), throwOnError: true), null, bdcServiceApplication);
				typeReflector.ResolveDotNetType(rawValues.TypeName, val);
			}
			catch (TypeLoadException innerException)
			{
				MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeLoadDetailed"), rawValues.TypeName, parameterStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace), innerException);
			}
			catch (FileNotFoundException innerException2)
			{
				MethodStruct methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct2 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileNotFoundDetailed"), rawValues.TypeName, parameterStruct.Name, methodStruct2.Name, entityStruct2.Name, entityStruct2.Namespace), innerException2);
			}
			catch (FileLoadException innerException3)
			{
				MethodStruct methodStruct3 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct3 = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct3.EntityId, methodStruct3.PartitionId, dbSessionWrapper);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileLoadDetailed"), rawValues.TypeName, parameterStruct.Name, methodStruct3.Name, entityStruct3.Name, entityStruct3.Namespace), innerException3);
			}
		}
		if (string.IsNullOrEmpty(rawValues.LobName))
		{
			rawValues.LobName = rawValues.Name;
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateTypeDescriptor", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@TypeName", DbType.String, rawValues.TypeName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@LobName", DbType.String, rawValues.LobName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Flags", DbType.Int16, rawValues.Flags, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ParameterId", DbType.Int32, rawValues.ParameterId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@FilterDescriptorId", DbType.Int32, (rawValues.FilterDescriptorId != 0) ? ((object)rawValues.FilterDescriptorId) : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ParentTypeDescriptorId", DbType.Int32, (parentTypeDescriptorStruct != null) ? ((object)parentTypeDescriptorStruct.Id) : DBNull.Value, dbCommand);
		ConstructIdentifierParameters(dbCommand, rawValues);
		ConstructAssociationParameters(dbCommand, rawValues);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		switch ((int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value)
		{
		case -302:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_MultipleRoots"), rawValues.Name, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), parameterStruct.Name, parameterStruct.Id), "rawValues.ParentTypeDescriptorId");
		case -303:
		{
			MetadataObjectStruct metadataObjectById2 = FilterDescriptorAccessor.Value.GetMetadataObjectById(rawValues.FilterDescriptorId, rawValues.PartitionId, dbSessionWrapper);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptor"), new object[2] { metadataObjectById2.Name, metadataObjectById2.Id }), "rawValues.FilterDescriptorId");
		}
		case -305:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ConsecutiveIsCollections"), rawValues.Name, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), parameterStruct.Name, parameterStruct.Id), "rawValues.Flags");
		case -306:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), rawValues.Name, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), parameterStruct.Name, parameterStruct.Id), "rawValues.Flags");
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_ExceededMetadataObjectLimit"), new object[3] { 20, "TypeDescriptor", "FilterDescriptor" }), MetadataObjectType, 20);
		case -309:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ReadonlyTypeDescriptorOnInParameter"), rawValues.Name, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), parameterStruct.Name, parameterStruct.Id), "rawValues.Flags");
		default:
			return (TypeDescriptorStruct)PostCreate(dbCommand, 300, rawValues, (parentTypeDescriptorStruct != null) ? ((MetadataObjectStruct)parentTypeDescriptorStruct) : ((MetadataObjectStruct)parameterStruct), dbSessionWrapper);
		}
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
		base.Update((MetadataObjectStruct)typeDescriptorStruct, dbSessionWrapper);
		UpdateInternal(typeDescriptorStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		return typeDescriptorStruct;
	}

	private void UpdateInternal(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateTypeDescriptorById", dbSessionWrapper);
		UpdateCommon(dbCommand, typeDescriptorStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@TypeName", DbType.String, typeDescriptorStruct.TypeName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@LobName", DbType.String, typeDescriptorStruct.LobName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Rules", DbType.String, typeDescriptorStruct.SerializedRules, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Flags", DbType.Int16, typeDescriptorStruct.Flags, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@FilterDescriptorId", DbType.Int32, (typeDescriptorStruct.FilterDescriptorId != 0) ? ((object)typeDescriptorStruct.FilterDescriptorId) : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ParentTypeDescriptorId", DbType.Int32, (typeDescriptorStruct.ParentTypeDescriptorId != 0) ? ((object)typeDescriptorStruct.ParentTypeDescriptorId) : DBNull.Value, dbCommand);
		ConstructIdentifierParameters(dbCommand, typeDescriptorStruct);
		ConstructAssociationParameters(dbCommand, typeDescriptorStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@ContainsFilterDescriptor", DbType.Boolean, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ContainsIdentifier", DbType.Boolean, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ContainsReadOnly", DbType.Boolean, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ChildrenContainRules", DbType.Boolean, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		switch ((int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value)
		{
		case 0:
			typeDescriptorStruct.ContainsFilterDescriptor = (bool)((IDbDataParameter)dbCommand.Parameters["@ContainsFilterDescriptor"]).Value;
			typeDescriptorStruct.ContainsIdentifier = (bool)((IDbDataParameter)dbCommand.Parameters["@ContainsIdentifier"]).Value;
			typeDescriptorStruct.ContainsReadOnly = (bool)((IDbDataParameter)dbCommand.Parameters["@ContainsReadOnly"]).Value;
			typeDescriptorStruct.ChildrenContainRules = (bool)((IDbDataParameter)dbCommand.Parameters["@ChildrenContainRules"]).Value;
			break;
		case -302:
		{
			MetadataObjectStruct metadataObjectById7 = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_MultipleRoots"), typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById7.Name, metadataObjectById7.Id), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Flags", MetadataObjectType);
		}
		case -305:
		{
			MetadataObjectStruct metadataObjectById6 = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ConsecutiveIsCollections"), typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById6.Name, metadataObjectById6.Id), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Flags", MetadataObjectType);
		}
		case -306:
		{
			MetadataObjectStruct metadataObjectById5 = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById5.Name, metadataObjectById5.Id), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Flags", MetadataObjectType);
		}
		case -303:
		{
			MetadataObjectStruct metadataObjectById4 = FilterDescriptorAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptor"), new object[2] { metadataObjectById4.Name, metadataObjectById4.Id }), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "FilterDescriptor", MetadataObjectType);
		}
		case -304:
		{
			MetadataObjectStruct metadataObjectById3 = GetMetadataObjectById(typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ParentFromSameParameter"), metadataObjectById3.Name, metadataObjectById3.Id, typeDescriptorStruct.Name, typeDescriptorStruct.Id), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Parent", MetadataObjectType);
		}
		case -300:
		{
			MetadataObjectStruct metadataObjectById2 = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_NestDepth"), typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById2.Name, metadataObjectById2.Id), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Parent", MetadataObjectType);
		}
		case -309:
		{
			MetadataObjectStruct metadataObjectById = ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ReadonlyTypeDescriptorOnInParameter"), typeDescriptorStruct.Name, typeDescriptorStruct.Id, metadataObjectById.Name, metadataObjectById.Id), typeDescriptorStruct.Id, typeDescriptorStruct.Name, "Flags", MetadataObjectType);
		}
		}
		PostUpdate(dbCommand, 20, typeDescriptorStruct, "FilterDescriptor", dbSessionWrapper);
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
		base.Delete((MetadataObjectStruct)typeDescriptorStruct, dbSessionWrapper);
		DeleteInternal(typeDescriptorStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, typeDescriptorStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(TypeDescriptorStruct typeDescriptorStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (typeDescriptorStruct == null)
		{
			throw new ArgumentNullException("typeDescriptorStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteTypeDescriptorById", dbSessionWrapper);
		DeleteCommon(dbCommand, typeDescriptorStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, typeDescriptorStruct, dbSessionWrapper);
	}

	internal void ConstructIdentifierParameters(IDbCommand cmd, TypeDescriptorStruct rawValues)
	{
		DbObjectFactory.Value.CreateProviderDataParameter("@IdentifierId", DbType.Int32, (rawValues.IdentifierId != 0) ? ((object)rawValues.IdentifierId) : DBNull.Value, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@_IdentifierName", DbType.String, (rawValues.IdentifierId == 0) ? ((IConvertible)rawValues.IdentifierReferenceName) : ((IConvertible)DBNull.Value), cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@_IdentifierEntityName", DbType.String, (rawValues.IdentifierId == 0) ? ((IConvertible)rawValues.IdentifierReferenceEntityName) : ((IConvertible)DBNull.Value), cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@_IdentifierEntityNamespace", DbType.String, (rawValues.IdentifierId == 0) ? ((IConvertible)rawValues.IdentifierReferenceEntityNamespace) : ((IConvertible)DBNull.Value), cmd);
	}

	internal void ConstructAssociationParameters(IDbCommand cmd, TypeDescriptorStruct rawValues)
	{
		DbObjectFactory.Value.CreateProviderDataParameter("@AssociationId", DbType.Int32, (rawValues.AssociationId != 0) ? ((object)rawValues.AssociationId) : DBNull.Value, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationName", DbType.String, (rawValues.AssociationId == 0) ? ((IConvertible)rawValues.AssociationReferenceName) : ((IConvertible)DBNull.Value), cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationEntityName", DbType.String, (rawValues.AssociationId == 0) ? ((IConvertible)rawValues.AssociationReferenceEntityName) : ((IConvertible)DBNull.Value), cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationEntityNamespace", DbType.String, (rawValues.AssociationId == 0) ? ((IConvertible)rawValues.AssociationReferenceEntityNamespace) : ((IConvertible)DBNull.Value), cmd);
	}

	public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct typeDescriptorStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
	{
		throw new InvalidProgramException();
	}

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
		TypeDescriptorStruct typeDescriptorStruct = TypeDescriptorParser.MergeXml(xmlReader, parseContext, packageContents, parameterStruct, parent, (string name) => GetRootTypeDescriptorForParameter(parameterStruct.Id, parameterStruct.PartitionId, dbSessionWrapper), delegate(string name)
		{
			TypeDescriptorStruct[] childTypeDescriptorsForTypeDescriptor = GetChildTypeDescriptorsForTypeDescriptor(parent.Id, parent.PartitionId, dbSessionWrapper);
			foreach (TypeDescriptorStruct typeDescriptorStruct2 in childTypeDescriptorsForTypeDescriptor)
			{
				if (typeDescriptorStruct2.Name.Equals(name))
				{
					return typeDescriptorStruct2;
				}
			}
			return (TypeDescriptorStruct)null;
		}, delegate(TypeDescriptorStruct typeDescriptorStruct2, IList<InterpretedRule> rules)
		{
			ReadResources(typeDescriptorStruct2, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
			ReadXmlDefaultValues(typeDescriptorStruct2, xmlReader, parseContext, parameterStruct, settingId, bdcServiceApplication, dbSessionWrapper, packageContents);
		}, (ParameterStruct parameterStruct2, TypeDescriptorStruct parent2) => Value.MergeXml(xmlReader, parseContext, packageContents, parameterStruct2, parent2, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		return typeDescriptorStruct;
	}

	public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct typeDescriptorStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		throw new InvalidProgramException();
	}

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
		CheckCreateAccess(parameterStruct, dbSessionWrapper);
		TypeDescriptorStruct typeDescriptorStruct = ReadXmlInternal(xmlReader, parseContext, packageContents, parameterStruct, parent, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		return typeDescriptorStruct;
	}

	internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct typeDescriptorStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		throw new InvalidProgramException();
	}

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
		return TypeDescriptorParser.ReadXml(xmlReader, parseContext, packageContents, parameterStruct, parent, (string identifierEntityNamespace, string identifierEntityName) => ParserEntityReference.Create(identifierEntityNamespace, identifierEntityName, parameterStruct, dbSessionWrapper), (string identifierName, ParserEntityReference entityReference) => new ParserIdentifierReference
		{
			EntityReference = entityReference,
			IdentifierName = identifierName
		}, delegate(string filterDescriptorName, ParameterStruct parameterStruct2)
		{
			MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct2.MethodId, parameterStruct2.PartitionId, dbSessionWrapper);
			FilterDescriptorStruct[] filterDescriptorsForMethod = FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
			foreach (FilterDescriptorStruct filterDescriptorStruct in filterDescriptorsForMethod)
			{
				if (filterDescriptorStruct.Name.Equals(filterDescriptorName))
				{
					return filterDescriptorStruct;
				}
			}
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptorName"), filterDescriptorName, parameterStruct2.Name, methodStruct.Name, entityStruct.Namespace));
		}, (string associationEntityNamespace, string associationEntityName) => ParserEntityReference.Create(associationEntityNamespace, associationEntityName, parameterStruct, dbSessionWrapper), (string foreignIdentifierAssociationName, ParserEntityReference associationEntityReference) => new ParserAssociationReference
		{
			AssociationName = foreignIdentifierAssociationName,
			EntityReference = associationEntityReference
		}, delegate(string name, string displayName, bool isCached, string typeName, string accessorName, TypeDescriptorFlags flags, ParserIdentifierReference identifierReference, FilterDescriptorStruct filterDescriptor, ParserAssociationReference associationReference)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			TypeDescriptorStruct rawValues = new TypeDescriptorStruct(0u, name, isCached, 0, typeName, accessorName, flags, containsIdentifier: false, containsFilterDescriptor: false, containsReadOnly: false, parameterStruct.Id, 0u, filterDescriptor?.Id ?? 0, 0u, 0u, associationReference?.AssociationName, associationReference?.EntityReference.Name, associationReference?.EntityReference.Namespace, identifierReference?.IdentifierName, identifierReference?.EntityReference.Name, identifierReference?.EntityReference.Namespace, parameterStruct.PartitionId);
			rawValues = CreateInternal(rawValues, parent, parameterStruct, bdcServiceApplication, dbSessionWrapper);
			SaveLocalizedNameInternal(rawValues, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return rawValues;
		}, delegate(TypeDescriptorStruct typeDescriptorStruct, IList<InterpretedRule> rules)
		{
			ReadResources(typeDescriptorStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			ReadXmlInterpretation(typeDescriptorStruct, xmlReader, parseContext, parameterStruct, rules, null, bdcServiceApplication, dbSessionWrapper, packageContents);
			ReadXmlDefaultValues(typeDescriptorStruct, xmlReader, parseContext, parameterStruct, null, bdcServiceApplication, dbSessionWrapper, packageContents);
		}, (ParameterStruct parameter3, TypeDescriptorStruct parent2) => Value.ReadXmlInternal(xmlReader, parseContext, packageContents, parameter3, parent2, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), delegate(IList<InterpretedRule> rules, TypeDescriptorStruct td)
		{
			string typeName = td.TypeName;
			string typeName2 = td.TypeName;
			Type type = Type.GetType(typeName2);
			MethodStruct methodStruct = null;
			EntityStruct entityStruct = null;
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
					typeName = typeName2;
					if (type != null && !rules[num].CanApplyToType(type))
					{
						if (methodStruct == null)
						{
							methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
							entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
						}
						parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_RuleTypeMismatch"), td.Name, parameterStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace, num, type.FullName));
					}
					rules[num].ApplyToTypeName(ref typeName2);
					type = Type.GetType(typeName2);
					if (typeName != typeName2)
					{
						flag2 = true;
					}
				}
			}
			while (num++ < rules.Count);
			if (flag)
			{
				if (methodStruct == null)
				{
					methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
					entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				}
				parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DateTimeHasNoRules"), td.Name, parameterStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace));
			}
			if (rules.Count > 0)
			{
				td.SerializedRules = InterpretedRule.SerializeAll(rules);
				if (!string.IsNullOrEmpty(td.SerializedRules))
				{
					UpdateInternal(td, dbSessionWrapper);
				}
			}
			return td;
		});
	}

	protected virtual void ReadXmlInterpretation(TypeDescriptorStruct typeDescriptorStruct, XmlReader xmlReader, ParseContext parseContext, ParameterStruct parameterStruct, IList<InterpretedRule> rules, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, PackageContents packageContents)
	{
		LobSystemStruct lobSystemStructForTypeDescriptorStruct = GetLobSystemStructForTypeDescriptorStruct(typeDescriptorStruct, dbSessionWrapper);
		ILobSystemStruct lobSystemStruct = (ILobSystemStruct)(object)new ApplicationServerLobSystemStruct(lobSystemStructForTypeDescriptorStruct, Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStructForTypeDescriptorStruct, dbSessionWrapper), throwOnError: true), null, bdcServiceApplication);
		TypeDescriptorParser.ReadXmlInterpretation(xmlReader, parseContext, typeDescriptorStruct, lobSystemStruct, rules, packageContents);
	}

	protected virtual void ReadXmlDefaultValues(TypeDescriptorStruct typeDescriptorStruct, XmlReader xmlReader, ParseContext parseContext, ParameterStruct parameterStruct, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, PackageContents packageContents)
	{
		TypeDescriptorParser.ReadXmlDefaultValues(xmlReader, parseContext, typeDescriptorStruct, delegate(string typeName, TypeDescriptorStruct typeDescriptorStruct2)
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			LobSystemStruct lobSystemStructForTypeDescriptorStruct = GetLobSystemStructForTypeDescriptorStruct(typeDescriptorStruct, dbSessionWrapper);
			ILobSystemStruct val = (ILobSystemStruct)(object)new ApplicationServerLobSystemStruct(lobSystemStructForTypeDescriptorStruct, Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStructForTypeDescriptorStruct, dbSessionWrapper), throwOnError: true), null, bdcServiceApplication);
			ParameterStruct parameterStruct2 = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct2.ParameterId, typeDescriptorStruct2.PartitionId, dbSessionWrapper);
			return ((ITypeReflector)Activator.CreateInstance(Type.GetType(ParameterAccessor.Value.GetTypeReflectorTypeNameForParameter(parameterStruct2, dbSessionWrapper), throwOnError: true), nonPublic: true)).ResolveDotNetType(typeName, val);
		}, packageContents);
	}

	protected override void ReadXmlProperties(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext context, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		base.ReadXmlProperties(metadataObjectStruct, xmlReader, context, packageContents, settingId, dbSessionWrapper, sliced);
		TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
		if (typeDescriptorStruct.IdentifierId == 0 && (typeDescriptorStruct.IdentifierReferenceEntityName == null || typeDescriptorStruct.IdentifierReferenceEntityNamespace == null || typeDescriptorStruct.IdentifierReferenceName == null))
		{
			return;
		}
		TypeDescriptorStruct typeDescriptorStruct2 = typeDescriptorStruct;
		while (typeDescriptorStruct2 != null && (short)(typeDescriptorStruct2.Flags & 8) != 8)
		{
			PropertyStruct[] allProperties = GetAllProperties(typeDescriptorStruct2, null, merged: false, dbSessionWrapper);
			PropertyStruct[] array = allProperties;
			foreach (PropertyStruct propertyStruct in array)
			{
				if (propertyStruct.Name.Equals("FormatString", StringComparison.Ordinal) || propertyStruct.Name.Equals("RendererDefinition", StringComparison.Ordinal))
				{
					ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
					MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
					EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
					context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IdTdWithComplexFormatting"), typeDescriptorStruct.Name, parameterStruct.Name, methodStruct.Name, entityStruct.Name));
				}
			}
			typeDescriptorStruct2 = ((typeDescriptorStruct2.ParentTypeDescriptorId != 0) ? ((TypeDescriptorStruct)GetMetadataObjectById(typeDescriptorStruct2.ParentTypeDescriptorId, typeDescriptorStruct2.PartitionId, dbSessionWrapper)) : null);
		}
	}

	internal void WriteXml(TypeDescriptorStruct typeDescriptorStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I4
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Invalid comparison between Unknown and I4
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I4
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Invalid comparison between Unknown and I4
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Invalid comparison between Unknown and I4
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
			if ((typeDescriptorStruct.Flags & 8) == 8)
			{
				xmlWriter.WriteAttributeString("IsCollection", "true");
			}
			if ((typeDescriptorStruct.Flags & 1) == 1)
			{
				xmlWriter.WriteAttributeString("CreatorField", "true");
			}
			if ((typeDescriptorStruct.Flags & 2) == 2)
			{
				xmlWriter.WriteAttributeString("UpdaterField", "true");
			}
			if ((typeDescriptorStruct.Flags & 4) == 4)
			{
				xmlWriter.WriteAttributeString("PreUpdaterField", "true");
			}
			if ((typeDescriptorStruct.Flags & 0x10) == 16)
			{
				xmlWriter.WriteAttributeString("ReadOnly", "true");
			}
			if ((typeDescriptorStruct.Flags & 0x40) == 64)
			{
				xmlWriter.WriteAttributeString("IsSortInput", "true");
			}
			if ((typeDescriptorStruct.Flags & 0x20) != 32)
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
			else if (typeDescriptorStruct.IdentifierId != 0)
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
			else if (typeDescriptorStruct.AssociationId != 0)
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
			if (typeDescriptorStruct.FilterDescriptorId != 0)
			{
				MetadataObjectStruct metadataObjectById = FilterDescriptorAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
				xmlWriter.WriteAttributeString("AssociatedFilter", metadataObjectById.Name);
			}
		}
		base.WriteXml(typeDescriptorStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			WriteXmlInterpretation(typeDescriptorStruct, xmlWriter, settingId, bdcServiceApplication, dbSessionWrapper);
			WriteXmlDefaultValues(typeDescriptorStruct, xmlWriter, settingId, bdcServiceApplication, dbSessionWrapper);
		}
		TypeDescriptorStruct[] childTypeDescriptorsForTypeDescriptor = GetChildTypeDescriptorsForTypeDescriptor(typeDescriptorStruct.Id, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		if (childTypeDescriptorsForTypeDescriptor.Length > 0)
		{
			xmlWriter.WriteStartElement("TypeDescriptors");
			TypeDescriptorStruct[] array = childTypeDescriptorsForTypeDescriptor;
			foreach (TypeDescriptorStruct typeDescriptorStruct2 in array)
			{
				WriteXml(typeDescriptorStruct2, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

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
		DefaultValueStruct[] defaultValuesForTypeDescriptor = GetDefaultValuesForTypeDescriptor(typeDescriptorStruct.Id, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		if (defaultValuesForTypeDescriptor.Length <= 0)
		{
			return;
		}
		xmlWriter.WriteStartElement("DefaultValues");
		DefaultValueStruct[] array = defaultValuesForTypeDescriptor;
		foreach (DefaultValueStruct defaultValueStruct in array)
		{
			xmlWriter.WriteStartElement("DefaultValue");
			xmlWriter.WriteAttributeString("MethodInstanceName", defaultValueStruct.MethodInstanceName);
			object obj = ExtractDefaultValue(defaultValueStruct, typeDescriptorStruct, bdcServiceApplication, dbSessionWrapper);
			if (obj == null)
			{
				xmlWriter.WriteAttributeString("Type", "System.Object");
				xmlWriter.WriteAttributeString("nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			}
			else
			{
				DateTime? dateTime = obj as DateTime?;
				bool? flag = (dateTime.HasValue ? ((bool?)null) : (obj as bool?));
				bool flag2 = obj is Enum;
				bool flag3 = obj is Guid || obj is char;
				if (obj is long || obj is int || obj is short || obj is byte || flag.HasValue || obj is double || dateTime.HasValue || obj is decimal || obj is float || obj is string || obj is ushort || obj is uint || obj is ulong || flag3 || flag2 || obj is sbyte)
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
							xmlWriter.WriteAttributeString("Type", string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2]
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
					if (dateTime.HasValue)
					{
						xmlWriter.WriteString(dateTime.Value.ToUniversalTime().ToString("u", DateTimeFormatInfo.InvariantInfo));
					}
					else if (flag.HasValue)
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

	protected virtual void WriteXmlInterpretation(TypeDescriptorStruct typeDescriptorStruct, XmlWriter xmlWriter, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
	{
		if (string.IsNullOrEmpty(typeDescriptorStruct.SerializedRules))
		{
			return;
		}
		InterpretedRule[] array = InterpretedRule.DeserializeAll(typeDescriptorStruct.SerializedRules);
		xmlWriter.WriteStartElement("Interpretation");
		InterpretedRule[] array2 = array;
		foreach (InterpretedRule interpretedRule in array2)
		{
			xmlWriter.WriteStartElement(interpretedRule.RuleName);
			foreach (KeyValuePair<string, string> item in interpretedRule.GetConfiguration())
			{
				xmlWriter.WriteAttributeString(item.Key, item.Value);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new TypeDescriptorStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		base.FillStruct(metadataObjectStruct, reader);
		TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
		typeDescriptorStruct.ParameterId = Convert.ToUInt32((int)reader["ParameterId"], CultureInfo.InvariantCulture);
		object obj = reader["ParentTypeDescriptorId"];
		typeDescriptorStruct.ParentTypeDescriptorId = ((obj != DBNull.Value) ? Convert.ToUInt32(obj, CultureInfo.InvariantCulture) : 0u);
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
		typeDescriptorStruct.FilterDescriptorId = ((obj6 != DBNull.Value) ? Convert.ToUInt32((int)obj6, CultureInfo.InvariantCulture) : 0u);
		object obj7 = reader["IdentifierId"];
		typeDescriptorStruct.IdentifierId = ((obj7 != DBNull.Value) ? Convert.ToUInt32((int)obj7, CultureInfo.InvariantCulture) : 0u);
		object obj8 = reader["AssociationId"];
		typeDescriptorStruct.AssociationId = ((obj8 != DBNull.Value) ? Convert.ToUInt32((int)obj8, CultureInfo.InvariantCulture) : 0u);
		typeDescriptorStruct.ContainsReadOnly = (bool)reader["ContainsReadOnly"];
		typeDescriptorStruct.Flags = (TypeDescriptorFlags)reader["Flags"];
		object obj9 = reader["_AssociationName"];
		typeDescriptorStruct.AssociationReferenceName = ((obj9 != DBNull.Value) ? ((string)obj9) : null);
		object obj10 = reader["_AssociationEntityName"];
		typeDescriptorStruct.AssociationReferenceEntityName = ((obj10 != DBNull.Value) ? ((string)obj10) : null);
		object obj11 = reader["_AssociationEntityNamespace"];
		typeDescriptorStruct.AssociationReferenceEntityNamespace = ((obj11 != DBNull.Value) ? ((string)obj11) : null);
	}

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

	private object ExtractDefaultValue(DefaultValueStruct defaultValueStruct, TypeDescriptorStruct typeDescriptorStruct, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		ITypeReflector reflector = (ITypeReflector)Activator.CreateInstance(Type.GetType(ParameterAccessor.Value.GetTypeReflectorTypeNameForParameter(parameterStruct, dbSessionWrapper), throwOnError: true), nonPublic: true);
		LobSystemStruct lobSystemStructForTypeDescriptorStruct = GetLobSystemStructForTypeDescriptorStruct(typeDescriptorStruct, dbSessionWrapper);
		ILobSystemStruct lobSystemStruct = (ILobSystemStruct)(object)new ApplicationServerLobSystemStruct(lobSystemStructForTypeDescriptorStruct, Type.GetType(LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStructForTypeDescriptorStruct, dbSessionWrapper), throwOnError: true), null, bdcServiceApplication);
		InterpretedRule[] array = InterpretedRule.DeserializeAll(typeDescriptorStruct.SerializedRules);
		if (array != null)
		{
			InterpretedRule[] array2 = array;
			foreach (InterpretedRule interpretedRule in array2)
			{
				interpretedRule.Initialize(lobSystemStruct);
			}
		}
		return defaultValueStruct.GetValue(reflector, lobSystemStruct, array);
	}
}

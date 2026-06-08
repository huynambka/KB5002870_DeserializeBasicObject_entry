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

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class MethodInstanceAccessor : IndividuallySecurableMetadataObjectAccessor
{
	private static MethodInstanceAccessor value;

	private static object syncRoot = new object();

	public static MethodInstanceAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new MethodInstanceAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IMethodInstance);

	protected MethodInstanceAccessor()
	{
	}

	public MethodInstanceStruct[] GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (dataClassId == 0)
		{
			throw new ArgumentOutOfRangeException("dataClassId");
		}
		ULS.SendTraceTag(962999857u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetMethodInstancesForDataClass for DataClass with Id " + dataClassId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetMethodInstancesForDataClassWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, dataClassId, cmd);
		MethodInstanceStruct[] array = CreateTStructs<MethodInstanceStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
		AssociationStruct[] associationsForDataClass = AssociationAccessor.Value.GetAssociationsForDataClass(dataClassId, partitionId, dbSessionWrapper);
		MethodInstanceStruct[] array2 = new MethodInstanceStruct[array.Length + associationsForDataClass.Length];
		array.CopyTo(array2, 0);
		associationsForDataClass.CopyTo(array2, array.Length);
		return array2;
	}

	public MethodInstanceStruct[] GetMethodInstancesForMethod(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (methodId == 0)
		{
			throw new ArgumentOutOfRangeException("methodId");
		}
		ULS.SendTraceTag(962999858u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetMethodInstancesForMethod for Method with Id " + methodId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetMethodInstancesForMethodWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodId, cmd);
		MethodInstanceStruct[] array = CreateTStructs<MethodInstanceStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
		AssociationStruct[] associationsForMethod = AssociationAccessor.Value.GetAssociationsForMethod(methodId, partitionId, dbSessionWrapper);
		MethodInstanceStruct[] array2 = new MethodInstanceStruct[array.Length + associationsForMethod.Length];
		array.CopyTo(array2, 0);
		associationsForMethod.CopyTo(array2, array.Length);
		return array2;
	}

	public bool CheckPathInMethodInstances(uint dataClassId, string dottedPath, Guid partitionId, MethodInstanceType type, out uint methodInstanceId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1714842425u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling CheckPathInMethodInstances for DataClass with Id {0} for path {1} for partitionId {2} for methodinstances of type {3}", dataClassId, dottedPath, partitionId, type);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CheckPathInMethodInstances", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@DottedPath", DbType.String, dottedPath, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, dataClassId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Byte, type, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@FoundMethodInstanceId", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = Convert.ToInt32(((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value, CultureInfo.InvariantCulture);
		switch (num)
		{
		case 0:
			methodInstanceId = Convert.ToUInt32(((IDbDataParameter)dbCommand.Parameters["@FoundMethodInstanceId"]).Value, CultureInfo.InvariantCulture);
			return methodInstanceId != 0;
		case -2:
			throw new MetadataObjectNotFoundException(typeof(IEntity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2] { "Id", dataClassId }));
		default:
			TypeDescriptorAccessor.HandleDotNotationErrors(dottedPath, num);
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		}
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint methodInstanceId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		MetadataObjectStruct metadataObjectById = GetMetadataObjectById<MethodInstanceStruct>(methodInstanceId, performErrorCheck: false, partitionId, "proc_ar_GetMethodInstanceById", dbSessionWrapper);
		if (metadataObjectById != null)
		{
			return metadataObjectById;
		}
		try
		{
			return AssociationAccessor.Value.GetMetadataObjectById(methodInstanceId, performErrorCheck, partitionId, dbSessionWrapper);
		}
		catch (MetadataObjectNotFoundException)
		{
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { methodInstanceId.ToString(CultureInfo.CurrentCulture) }));
		}
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new MethodInstanceStruct();
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (methodStruct == null)
		{
			throw new ArgumentNullException("methodStruct");
		}
		CheckCreateAccess(methodStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as MethodInstanceStruct, methodStruct as MethodStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private MetadataObjectStruct CreateInternal(MethodInstanceStruct rawValues, MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		if (methodStruct == null)
		{
			throw new ArgumentNullException("methodStruct");
		}
		TypeDescriptorStruct typeDescriptorStruct = null;
		ParameterStruct parameterStruct = null;
		if (rawValues.ReturnTypeDescriptorId != 0)
		{
			typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(rawValues.ReturnTypeDescriptorId, methodStruct.PartitionId, dbSessionWrapper);
			parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
			if ((int)parameterStruct.Direction == 1)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), "rawValues.ReturnTypeDescriptorId");
			}
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateMethodInstance", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ReturnTypeDescriptorId", DbType.Int32, (rawValues.ReturnTypeDescriptorId != 0) ? ((object)rawValues.ReturnTypeDescriptorId) : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Byte, rawValues.MethodInstanceType, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsDefault", DbType.Boolean, rawValues.IsDefault, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		EntityStruct entityStruct = null;
		if (num != 0)
		{
			entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
		}
		switch (num)
		{
		case -216:
		case -211:
		case -210:
		case -209:
		case -205:
		case -202:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MethodInstanceTypeExists"), new object[3]
			{
				((object)rawValues.MethodInstanceType).ToString(),
				entityStruct.Name,
				entityStruct.Id
			}));
		case -203:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadReturnTypeDescriptor"), new object[2]
			{
				rawValues.Name,
				Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown")
			}), "rawValues.ReturnTypeDescriptorId");
		case -204:
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), "rawValues.ReturnTypeDescriptorId");
		case -206:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MissingReturnTypeDescriptor"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId");
		case -217:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_NoInputParameter"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()));
		case -207:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldBeCollection"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId");
		case -208:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldNotBeCollection"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId");
		case -212:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorParameterRootTypeDescriptorShouldBeCollection"), parameterStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId");
		case -214:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_StreamAccessorReturnTypeDescriptorNotChildless"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId");
		case -213:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_StreamAccessorReturnTypeDescriptorNotOnlyChild"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId");
		case -215:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_IncorrectTimestampFilters"), rawValues.Name, entityStruct.Name, entityStruct.Namespace, ((object)rawValues.MethodInstanceType).ToString()), "rawValues.ReturnTypeDescriptorId");
		default:
			return PostCreate(dbCommand, 15, rawValues, methodStruct, dbSessionWrapper);
		}
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		MethodInstanceStruct methodInstanceStruct = metadataObjectStruct as MethodInstanceStruct;
		base.Update((MetadataObjectStruct)methodInstanceStruct, dbSessionWrapper);
		TypeDescriptorStruct typeDescriptorStruct = null;
		ParameterStruct parameterStruct = null;
		if (methodInstanceStruct.ReturnTypeDescriptorId != 0)
		{
			typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.PartitionId, dbSessionWrapper);
			parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(typeDescriptorStruct.ParameterId, typeDescriptorStruct.PartitionId, dbSessionWrapper);
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateMethodInstanceById", dbSessionWrapper);
		UpdateCommon(dbCommand, methodInstanceStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@ReturnTypeDescriptorId", DbType.Int32, (methodInstanceStruct.ReturnTypeDescriptorId != 0) ? ((object)methodInstanceStruct.ReturnTypeDescriptorId) : DBNull.Value, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsDefault", DbType.Boolean, methodInstanceStruct.IsDefault, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Type", DbType.Byte, methodInstanceStruct.MethodInstanceType, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 15, methodInstanceStruct, "Method", dbSessionWrapper);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		EntityStruct entityStruct = null;
		MethodStruct methodStruct = null;
		if (num != 0)
		{
			methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(methodInstanceStruct.MethodId, methodInstanceStruct.PartitionId, dbSessionWrapper);
			entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodInstanceStruct.Id, methodInstanceStruct.PartitionId, dbSessionWrapper);
		}
		switch (num)
		{
		case -216:
		case -211:
		case -210:
		case -209:
		case -205:
		case -202:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MethodInstanceTypeExists"), new object[3]
			{
				((object)methodInstanceStruct.MethodInstanceType).ToString(),
				entityStruct.Name,
				entityStruct.Id
			}));
		case -203:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadReturnTypeDescriptor"), new object[2] { methodInstanceStruct.Name, methodInstanceStruct.Id }), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", MetadataObjectType);
		case -217:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_NoInputParameter"), methodInstanceStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)methodInstanceStruct.MethodInstanceType).ToString()), methodInstanceStruct.Id, methodInstanceStruct.Name, "MethodInstanceType", MetadataObjectType);
		case -204:
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", MetadataObjectType);
		case -206:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_MissingReturnTypeDescriptor"), methodInstanceStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)methodInstanceStruct.MethodInstanceType).ToString()), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", MetadataObjectType);
		case -207:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldBeCollection"), methodInstanceStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)methodInstanceStruct.MethodInstanceType).ToString()), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", MetadataObjectType);
		case -208:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorShouldNotBeCollection"), methodInstanceStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)methodInstanceStruct.MethodInstanceType).ToString()), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", MetadataObjectType);
		case -212:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_ReturnTypeDescriptorParameterRootTypeDescriptorShouldBeCollection"), parameterStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)methodInstanceStruct.MethodInstanceType).ToString()), parameterStruct.Id, parameterStruct.Name, "RootTypeDescriptor", ParameterAccessor.Value.MetadataObjectType);
		case -214:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_StreamAccessorReturnTypeDescriptorNotChildless"), methodInstanceStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)methodInstanceStruct.MethodInstanceType).ToString()), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", MetadataObjectType);
		case -213:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_StreamAccessorReturnTypeDescriptorNotOnlyChild"), methodInstanceStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)methodInstanceStruct.MethodInstanceType).ToString()), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", MetadataObjectType);
		case -215:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_IncorrectTimestampFilters"), methodInstanceStruct.Name, entityStruct.Name, entityStruct.Namespace, ((object)methodInstanceStruct.MethodInstanceType).ToString()), methodInstanceStruct.Id, methodInstanceStruct.Name, "ReturnTypeDescriptor", MetadataObjectType);
		default:
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache, methodInstanceStruct.PartitionId, dbSessionWrapper);
			return methodInstanceStruct;
		}
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		MethodInstanceStruct methodInstanceStruct = metadataObjectStruct as MethodInstanceStruct;
		base.Delete((MetadataObjectStruct)methodInstanceStruct, dbSessionWrapper);
		DeleteInternal(methodInstanceStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache, methodInstanceStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(MethodInstanceStruct methodInstanceStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (methodInstanceStruct == null)
		{
			throw new ArgumentNullException("methodInstanceStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteMethodInstanceById", dbSessionWrapper);
		DeleteCommon(dbCommand, methodInstanceStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, methodInstanceStruct, dbSessionWrapper);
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
		MetadataObjectStruct metadataObjectStruct = MethodInstanceParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			MethodInstanceStruct[] methodInstancesForMethod = GetMethodInstancesForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
			foreach (MethodInstanceStruct methodInstanceStruct in methodInstancesForMethod)
			{
				if (methodInstanceStruct.Name.Equals(name))
				{
					return methodInstanceStruct;
				}
			}
			return (MethodInstanceStruct)null;
		}, delegate(MethodInstanceStruct methodInstanceStruct)
		{
			ReadResources(methodInstanceStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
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
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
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
		return MethodInstanceParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string returnParameterName)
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
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			MethodInstanceStruct methodInstanceStruct = (MethodInstanceStruct)CreateInternal(new MethodInstanceStruct(0u, name, isCached, 0, miType, isDefault, methodStruct.Id, returnTypeDescriptorStruct?.Id ?? 0, methodStruct.PartitionId), methodStruct as MethodStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(methodInstanceStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return methodInstanceStruct;
		}, delegate(MethodInstanceStruct methodInstanceStruct)
		{
			ReadResources(methodInstanceStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		}, delegate
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Invalid comparison between Unknown and I4
			FilterDescriptorStruct[] filterDescriptorsForMethod = FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
			FilterDescriptorStruct[] array = filterDescriptorsForMethod;
			foreach (FilterDescriptorStruct filterDescriptorStruct in array)
			{
				if ((int)filterDescriptorStruct.FilterType == 4)
				{
					return true;
				}
			}
			return false;
		});
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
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
			xmlWriter.WriteAttributeString("Type", ((object)methodInstanceStruct.MethodInstanceType).ToString());
			if (methodInstanceStruct.ReturnTypeDescriptorId != 0)
			{
				TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.PartitionId, dbSessionWrapper);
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
				if (methodInstanceStruct.IsDefault)
				{
					xmlWriter.WriteAttributeString("Default", XmlConvert.ToString(methodInstanceStruct.IsDefault));
				}
			}
		}
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		xmlWriter.WriteEndElement();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		base.FillStruct(metadataObjectStruct, reader);
		MethodInstanceStruct methodInstanceStruct = metadataObjectStruct as MethodInstanceStruct;
		methodInstanceStruct.MethodId = Convert.ToUInt32((int)reader["MethodId"], CultureInfo.InvariantCulture);
		if (Enum.IsDefined(typeof(MethodInstanceType), Convert.ToInt32(reader["Type"], CultureInfo.InvariantCulture)))
		{
			methodInstanceStruct.MethodInstanceType = (MethodInstanceType)Enum.ToObject(typeof(MethodInstanceType), (byte)reader["Type"]);
			methodInstanceStruct.ReturnTypeDescriptorId = ((reader["ReturnTypeDescriptorId"] != DBNull.Value) ? Convert.ToUInt32((int)reader["ReturnTypeDescriptorId"]) : 0u);
			methodInstanceStruct.IsDefault = (bool)reader["IsDefault"];
			return;
		}
		throw new InvalidMetadataObjectException(metadataObjectStruct.Id, metadataObjectStruct.Name, "MethodInstanceType", MetadataObjectType);
	}

	protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		return new MetadataObjectStruct[0];
	}
}

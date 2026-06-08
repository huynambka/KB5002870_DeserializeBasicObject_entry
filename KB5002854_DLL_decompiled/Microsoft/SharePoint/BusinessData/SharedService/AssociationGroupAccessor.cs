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

internal class AssociationGroupAccessor : AccessControlledMetadataObjectAccessor
{
	private static AssociationGroupAccessor value;

	private static object syncRoot = new object();

	public static AssociationGroupAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new AssociationGroupAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IAssociationGroup);

	protected AssociationGroupAccessor()
	{
	}

	public AssociationGroupStruct[] GetAssociationGroupsForEntity(uint entityId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(1647866231u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationGroupsForEntity for Entity with Id '{0}'", entityId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationGroupsForEntityWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		AssociationGroupStruct[] array = CreateTStructs<AssociationGroupStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
		AssociationGroupStruct[] array2 = array;
		foreach (AssociationGroupStruct associationGroupStruct in array2)
		{
			AugmentStruct(associationGroupStruct, dbSessionWrapper);
		}
		return array;
	}

	public AssociationReferenceStruct[] GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (associationGroupId == 0)
		{
			throw new ArgumentOutOfRangeException("associationGroupId");
		}
		ULS.SendTraceTag(1647866232u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAssociationReferencesForAssociationGroup for AssociationGroup with Id '{0}'", associationGroupId);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAssociationReferencesForAssociationGroupWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@AssociationGroupId", DbType.Int32, associationGroupId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		dataReader.Read();
		AssociationReferenceStruct[] array = new AssociationReferenceStruct[(int)dataReader[0]];
		dataReader.NextResult();
		int num = 0;
		while (dataReader.Read())
		{
			object obj = dataReader["AssociationId"];
			string associationName = dataReader["_AssociationName"] as string;
			string entityName = dataReader["_AssociationEntityName"] as string;
			string entityNamespace = dataReader["_AssociationEntityNamespace"] as string;
			array[num] = new AssociationReferenceStruct(Convert.ToUInt32((int)dataReader["Id"]), Convert.ToUInt32((int)dataReader["AssociationGroupId"]), (int)dataReader["Version"], (obj != DBNull.Value) ? Convert.ToUInt32(obj, CultureInfo.InvariantCulture) : 0u, entityName, entityNamespace, associationName, (bool)dataReader["IsReverse"], (Guid)dataReader["PartitionId"]);
			num++;
		}
		return array;
	}

	public AssociationGroupStruct AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (associationGroupStruct == null)
		{
			throw new ArgumentNullException("associationGroupStruct");
		}
		if (associationReferenceStruct == null)
		{
			throw new ArgumentNullException("associationReferenceStruct");
		}
		ULS.SendTraceTag(1647866233u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling AddAssociationReferenceToAssociationGroup to AssociationGroup with Id '{0}'", associationGroupStruct.Id);
		IAccessControlList accessControlList = GetAccessControlList(associationGroupStruct, dbSessionWrapper);
		if (!accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226230u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, associationGroupStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, associationGroupStruct.Name, ExceptionHelper.Instance);
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateAssociationReference", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationName", DbType.String, associationReferenceStruct._AssociationName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationEntityName", DbType.String, associationReferenceStruct._EntityName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@_AssociationEntityNamespace", DbType.String, associationReferenceStruct._EntityNamespace, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsReverse", DbType.Boolean, associationReferenceStruct.IsReverse, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@AssociationGroupId", DbType.Int32, associationGroupStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, associationGroupStruct.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, associationGroupStruct.ObjectVersion, ParameterDirection.InputOutput, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@CreatedId", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case 0:
			associationGroupStruct.ObjectVersion = (int)((IDbDataParameter)dbCommand.Parameters["@Version"]).Value;
			associationReferenceStruct.Id = Convert.ToUInt32((int)((IDbDataParameter)dbCommand.Parameters["@CreatedId"]).Value);
			associationReferenceStruct.AssociationGroupId = associationReferenceStruct.Id;
			return associationGroupStruct;
		case -1:
			throw new DuplicateMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_AssociationGroupAlreadyContainsReference"), new object[3] { associationReferenceStruct._AssociationName, associationReferenceStruct._EntityName, associationReferenceStruct._EntityNamespace }));
		case -7:
			throw new InvalidOperationException();
		case -3:
			throw new ExceededMetadataObjectLimitException(typeof(AssociationReference), 20);
		case -6:
			throw new ConcurrentModificationException(associationGroupStruct.Id, MetadataObjectType);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		}
	}

	public void DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (associationReferenceStruct == null)
		{
			throw new ArgumentNullException("associationReferenceStruct");
		}
		ULS.SendTraceTag(1647866234u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling DeleteAssociationReferenceFromAssociationGroup to AssociationGroup with Id '{0}'", associationReferenceStruct.AssociationGroupId);
		AssociationGroupStruct associationGroupStruct = (AssociationGroupStruct)GetMetadataObjectById(associationReferenceStruct.AssociationGroupId, partitionId, dbSessionWrapper);
		AssociationReferenceStruct[] associationReferencesForAssociationGroup = GetAssociationReferencesForAssociationGroup(associationGroupStruct.Id, partitionId, dbSessionWrapper);
		bool flag = false;
		AssociationReferenceStruct[] array = associationReferencesForAssociationGroup;
		foreach (AssociationReferenceStruct associationReferenceStruct2 in array)
		{
			if (associationReferenceStruct2.Id == associationReferenceStruct.Id)
			{
				flag = true;
			}
		}
		IAccessControlList accessControlList = GetAccessControlList(associationGroupStruct, dbSessionWrapper);
		if (!flag || !accessControlList.AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226231u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)MetadataObjectType, associationGroupStruct.Name));
			throw new AccessDeniedException(MetadataObjectType, associationGroupStruct.Name, ExceptionHelper.Instance);
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteAssociationReferenceById", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@Id", DbType.Int32, associationReferenceStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Version", DbType.Int32, associationReferenceStruct.AssociationGroupObjectVersion, ParameterDirection.InputOutput, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == 0)
		{
			return;
		}
		throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint associationGroupId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		AssociationGroupStruct metadataObjectById = GetMetadataObjectById<AssociationGroupStruct>(associationGroupId, performErrorCheck, partitionId, "proc_ar_GetAssociationGroupById", dbSessionWrapper);
		if (metadataObjectById != null)
		{
			AugmentStruct(metadataObjectById, dbSessionWrapper);
		}
		return metadataObjectById;
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		CheckCreateAccess(entityStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as AssociationGroupStruct, entityStruct as EntityStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private AssociationGroupStruct CreateInternal(AssociationGroupStruct rawValues, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateAssociationGroup", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (AssociationGroupStruct)PostCreate(dbCommand, 100, rawValues, entityStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
		base.Update((MetadataObjectStruct)associationGroupStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateAssociationGroupById", dbSessionWrapper);
		UpdateCommon(dbCommand, associationGroupStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, associationGroupStruct.EntityId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 100, associationGroupStruct, "Entity", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache, associationGroupStruct.PartitionId, dbSessionWrapper);
		return associationGroupStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
		base.Delete((MetadataObjectStruct)associationGroupStruct, dbSessionWrapper);
		DeleteInternal(associationGroupStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, associationGroupStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(AssociationGroupStruct associationGroupStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (associationGroupStruct == null)
		{
			throw new ArgumentNullException("associationGroupStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteAssociationGroupById", dbSessionWrapper);
		DeleteCommon(dbCommand, associationGroupStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, associationGroupStruct, dbSessionWrapper);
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
		MetadataObjectStruct metadataObjectStruct = AssociationGroupParser.MergeXml(xmlReader, parseContext, delegate(string name)
		{
			AssociationGroupStruct[] associationGroupsForEntity = GetAssociationGroupsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			foreach (AssociationGroupStruct associationGroupStruct in associationGroupsForEntity)
			{
				if (associationGroupStruct.Name.Equals(name))
				{
					return associationGroupStruct;
				}
			}
			return (AssociationGroupStruct)null;
		}, delegate(AssociationGroupStruct associationGroupStruct)
		{
			ReadResources(associationGroupStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		}, packageContents);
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
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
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
		return AssociationGroupParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached)
		{
			AssociationGroupStruct associationGroupStruct = CreateInternal(new AssociationGroupStruct(0u, name, isCached, 0, entityStruct.Id, new uint[0], new string[0], new string[0], new string[0], entityStruct.PartitionId), entityStruct as EntityStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(associationGroupStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return associationGroupStruct;
		}, delegate(AssociationGroupStruct associationGroupStruct, string entityName, string entityNamespace, string associationName, bool isReverse)
		{
			AssociationReferenceStruct associationReferenceStruct = new AssociationReferenceStruct(0u, associationGroupStruct.Id, associationGroupStruct.ObjectVersion, 0u, entityName, entityNamespace, associationName, isReverse, associationGroupStruct.PartitionId);
			associationGroupStruct = AddAssociationReferenceToAssociationGroup(associationGroupStruct, ref associationReferenceStruct, dbSessionWrapper);
			string[] array = new string[associationGroupStruct.AssociationNames.Length + 1];
			string[] array2 = new string[associationGroupStruct.AssociationEntityNames.Length + 1];
			string[] array3 = new string[associationGroupStruct.AssociationEntityNamespaces.Length + 1];
			associationGroupStruct.AssociationNames.CopyTo(array, 0);
			associationGroupStruct.AssociationEntityNames.CopyTo(array2, 0);
			associationGroupStruct.AssociationEntityNamespaces.CopyTo(array3, 0);
			array[array.Length - 1] = associationName;
			array2[array2.Length - 1] = entityName;
			array3[array3.Length - 1] = entityNamespace;
			associationGroupStruct.AssociationNames = array;
			associationGroupStruct.AssociationEntityNames = array2;
			associationGroupStruct.AssociationEntityNamespaces = array3;
			return associationGroupStruct;
		}, delegate(out string entityName, out string entityNamespace)
		{
			entityName = entityStruct.Name;
			entityNamespace = ((EntityStruct)entityStruct).Namespace;
		}, delegate(AssociationGroupStruct associationGroupStruct)
		{
			ReadResources(associationGroupStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		});
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("AssociationGroup");
		_ = packageContents & PackageContents.Model;
		_ = 1;
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			AssociationReferenceStruct[] associationReferencesForAssociationGroup = GetAssociationReferencesForAssociationGroup(associationGroupStruct.Id, associationGroupStruct.PartitionId, dbSessionWrapper);
			AssociationReferenceStruct[] array = associationReferencesForAssociationGroup;
			foreach (AssociationReferenceStruct associationReferenceStruct in array)
			{
				xmlWriter.WriteStartElement("AssociationReference");
				xmlWriter.WriteAttributeString("AssociationName", associationReferenceStruct._AssociationName);
				xmlWriter.WriteAttributeString("Reverse", XmlConvert.ToString(associationReferenceStruct.IsReverse));
				xmlWriter.WriteAttributeString("EntityNamespace", associationReferenceStruct._EntityNamespace);
				xmlWriter.WriteAttributeString("EntityName", associationReferenceStruct._EntityName);
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new AssociationGroupStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
		associationGroupStruct.EntityId = Convert.ToUInt32((int)reader["EntityId"]);
	}

	protected virtual void AugmentStruct(AssociationGroupStruct associationGroupStruct, DbSessionWrapper dbSessionWrapper)
	{
		AssociationReferenceStruct[] associationReferencesForAssociationGroup = GetAssociationReferencesForAssociationGroup(associationGroupStruct.Id, associationGroupStruct.PartitionId, dbSessionWrapper);
		associationGroupStruct.AssociationIds = new uint[associationReferencesForAssociationGroup.Length];
		associationGroupStruct.AssociationNames = new string[associationReferencesForAssociationGroup.Length];
		associationGroupStruct.AssociationEntityNames = new string[associationReferencesForAssociationGroup.Length];
		associationGroupStruct.AssociationEntityNamespaces = new string[associationReferencesForAssociationGroup.Length];
		for (int i = 0; i < associationReferencesForAssociationGroup.Length; i++)
		{
			associationGroupStruct.AssociationNames[i] = associationReferencesForAssociationGroup[i]._AssociationName;
			associationGroupStruct.AssociationEntityNames[i] = associationReferencesForAssociationGroup[i]._EntityName;
			associationGroupStruct.AssociationEntityNamespaces[i] = associationReferencesForAssociationGroup[i]._EntityNamespace;
		}
	}

	protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			metadataObjectStruct.ResolveParent(dbSessionWrapper);
		}
		AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
		return EntityAccessor.Value.GetMetadataObjectById(associationGroupStruct.EntityId, associationGroupStruct.PartitionId, dbSessionWrapper);
	}
}

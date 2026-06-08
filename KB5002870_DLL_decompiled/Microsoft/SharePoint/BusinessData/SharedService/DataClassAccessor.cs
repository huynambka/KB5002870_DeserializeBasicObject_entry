using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class DataClassAccessor : IndividuallySecurableMetadataObjectAccessor
{
	private static DataClassAccessor value;

	private static object syncRoot = new object();

	public static DataClassAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new DataClassAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IEntity);

	protected DataClassAccessor()
	{
	}

	public DataClassStruct[] GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (lobSystemId == 0)
		{
			throw new ArgumentOutOfRangeException("lobSystemId");
		}
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetDataClassesForSystemWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		DataClassStruct[] array = CreateTStructs<DataClassStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
		EntityStruct[] entitiesForSystem = EntityAccessor.Value.GetEntitiesForSystem(lobSystemId, activeOnly, partitionId, dbSessionWrapper);
		DataClassStruct[] array2 = new DataClassStruct[array.Length + entitiesForSystem.Length];
		array.CopyTo(array2, 0);
		entitiesForSystem.CopyTo(array2, array.Length);
		return array2;
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint dataClassId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		MetadataObjectStruct metadataObjectById = GetMetadataObjectById<DataClassStruct>(dataClassId, performErrorCheck: false, partitionId, "proc_ar_GetDataClassById", dbSessionWrapper);
		if (metadataObjectById != null)
		{
			return metadataObjectById;
		}
		try
		{
			return EntityAccessor.Value.GetMetadataObjectById(dataClassId, performErrorCheck, partitionId, dbSessionWrapper);
		}
		catch (MetadataObjectNotFoundException)
		{
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { dataClassId.ToString(CultureInfo.CurrentCulture) }));
		}
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
	{
		return null;
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		return base.Update(entityStruct, dbSessionWrapper);
	}

	public override void Delete(MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		base.Delete(entityStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
	{
		return null;
	}

	public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		return null;
	}

	internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		return null;
	}

	public override void WriteXml(MetadataObjectStruct entityStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		base.WriteXml(entityStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new DataClassStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		DataClassStruct dataClassStruct = metadataObjectStruct as DataClassStruct;
		dataClassStruct.Namespace = (string)reader["Namespace"];
		dataClassStruct.Version = Util.BuildVersion((int)reader["MajorVersion"], (int)reader["MinorVersion"], (int)reader["BuildVersion"], (int)reader["RevisionVersion"]);
		dataClassStruct.LobSystemId = Convert.ToUInt32((int)reader["SystemId"]);
		dataClassStruct.Active = (bool)reader["Active"];
	}

	protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		IList<MetadataObjectStruct> list = new List<MetadataObjectStruct>(5);
		MethodStruct[] methodsForDataClass = MethodAccessor.Value.GetMethodsForDataClass(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
		foreach (MethodStruct item in methodsForDataClass)
		{
			list.Add(item);
		}
		MethodInstanceStruct[] methodInstancesForDataClass = MethodInstanceAccessor.Value.GetMethodInstancesForDataClass(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
		foreach (MethodInstanceStruct item2 in methodInstancesForDataClass)
		{
			list.Add(item2);
		}
		MetadataObjectStruct[] array = new MetadataObjectStruct[list.Count];
		list.CopyTo(array, 0);
		return array;
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class LobSystemInstanceAccessor : AccessControlledMetadataObjectAccessor
{
	private static LobSystemInstanceAccessor value;

	private static object syncRoot = new object();

	public static LobSystemInstanceAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new LobSystemInstanceAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(ILobSystemInstance);

	protected LobSystemInstanceAccessor()
	{
	}

	public LobSystemInstanceStruct[] GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999670u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemInstancesForLobSystem for System with Id {0}", lobSystemId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemInstancesForSystemWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		LobSystemInstanceStruct[] array = CreateTStructs<LobSystemInstanceStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			List<LobSystemInstanceStruct> list = new List<LobSystemInstanceStruct>();
			LobSystemInstanceStruct[] array2 = array;
			foreach (LobSystemInstanceStruct lobSystemInstanceStruct in array2)
			{
				if (Value.GetAccessControlList(lobSystemInstanceStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
				{
					list.Add(lobSystemInstanceStruct);
				}
			}
			return list.ToArray();
		}
		return array;
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<LobSystemInstanceStruct>(lobSystemInstanceId, performErrorCheck, partitionId, "proc_ar_GetSystemInstanceById", dbSessionWrapper);
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		CheckCreateAccess(lobSystemStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as LobSystemInstanceStruct, lobSystemStruct as LobSystemStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private LobSystemInstanceStruct CreateInternal(LobSystemInstanceStruct rawValues, LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateSystemInstance", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemStruct.Id, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (LobSystemInstanceStruct)PostCreate(dbCommand, 300, rawValues, lobSystemStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
		base.Update((MetadataObjectStruct)lobSystemInstanceStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateSystemInstanceById", dbSessionWrapper);
		UpdateCommon(dbCommand, lobSystemInstanceStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemInstanceStruct.LobSystemId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 300, lobSystemInstanceStruct, "LobSystem", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemInstanceObjectCache, lobSystemInstanceStruct.PartitionId, dbSessionWrapper);
		return lobSystemInstanceStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
		base.Delete((MetadataObjectStruct)lobSystemInstanceStruct, dbSessionWrapper);
		DeleteInternal(lobSystemInstanceStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache, lobSystemInstanceStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(LobSystemInstanceStruct lobSystemInstanceStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (lobSystemInstanceStruct == null)
		{
			throw new ArgumentNullException("lobSystemInstanceStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteSystemInstanceById", dbSessionWrapper);
		DeleteCommon(dbCommand, lobSystemInstanceStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, lobSystemInstanceStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct metadataObjectStruct = LobSystemInstanceParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			LobSystemInstanceStruct[] lobSystemInstancesForLobSystem = GetLobSystemInstancesForLobSystem(lobSystemStruct.Id, lobSystemStruct.PartitionId, dbSessionWrapper);
			foreach (LobSystemInstanceStruct lobSystemInstanceStruct in lobSystemInstancesForLobSystem)
			{
				if (lobSystemInstanceStruct.Name.Equals(name))
				{
					return lobSystemInstanceStruct;
				}
			}
			return (LobSystemInstanceStruct)null;
		}, delegate(LobSystemInstanceStruct lobSystemInstanceStruct)
		{
			ReadResources(lobSystemInstanceStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		});
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

	public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		CheckCreateAccess(lobSystemStruct, dbSessionWrapper);
		MetadataObjectStruct metadataObjectStruct = ReadXmlInternal(xmlReader, parseContext, packageContents, lobSystemStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

	internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return LobSystemInstanceParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached)
		{
			LobSystemInstanceStruct lobSystemInstanceStruct = CreateInternal(new LobSystemInstanceStruct(0u, name, isCached, 0, lobSystemStruct.Id, lobSystemStruct.PartitionId), lobSystemStruct as LobSystemStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(lobSystemInstanceStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return lobSystemInstanceStruct;
		}, delegate(LobSystemInstanceStruct lobSystemInstanceStruct)
		{
			ReadResources(lobSystemInstanceStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		});
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		xmlWriter.WriteStartElement("LobSystemInstance", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new LobSystemInstanceStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
		base.FillStruct(metadataObjectStruct, reader);
		lobSystemInstanceStruct.LobSystemId = Convert.ToUInt32((int)reader["SystemId"], CultureInfo.InvariantCulture);
	}

	protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			metadataObjectStruct.ResolveParent(dbSessionWrapper);
		}
		LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
		return LobSystemAccessor.Value.GetMetadataObjectById(lobSystemInstanceStruct.LobSystemId, lobSystemInstanceStruct.PartitionId, dbSessionWrapper);
	}
}

using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class FilterDescriptorAccessor : AccessControlledMetadataObjectAccessor
{
	private static FilterDescriptorAccessor value;

	private static object syncRoot = new object();

	public static FilterDescriptorAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new FilterDescriptorAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IFilterDescriptor);

	protected FilterDescriptorAccessor()
	{
	}

	public FilterDescriptorStruct[] GetFilterDescriptorsForMethod(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999655u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetFilterDescriptorsForMethod for Method with Id " + methodId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetFilterDescriptorsForMethodWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<FilterDescriptorStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<FilterDescriptorStruct>(filterDescriptorId, performErrorCheck, partitionId, "proc_ar_GetFilterDescriptorById", dbSessionWrapper);
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (methodStruct == null)
		{
			throw new ArgumentNullException("methodStruct");
		}
		CheckCreateAccess(methodStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as FilterDescriptorStruct, methodStruct as MethodStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private FilterDescriptorStruct CreateInternal(FilterDescriptorStruct rawValues, MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (methodStruct == null)
		{
			throw new ArgumentNullException("methodStruct");
		}
		if (!Enum.IsDefined(typeof(FilterType), rawValues.FilterType))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_BadType"), "rawValues.FilterType");
		}
		if (!string.IsNullOrEmpty(rawValues.FilterField) && rawValues.FilterField.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_FilterFieldTooLong"), "rawValues.FilterField");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateFilterDescriptor", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@FilterField", DbType.String, (rawValues.FilterField != null) ? ((IConvertible)rawValues.FilterField) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@FilterType", DbType.Byte, rawValues.FilterType, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -400)
		{
			MethodStruct methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(rawValues.MethodId, rawValues.PartitionId, dbSessionWrapper);
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_TimestampFilter"), rawValues.Name, methodStruct2.Name, entityStruct.Name, entityStruct.Namespace), "rawValues.FilterType");
		}
		return (FilterDescriptorStruct)PostCreate(dbCommand, 200, rawValues, methodStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
		base.Update((MetadataObjectStruct)filterDescriptorStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateFilterDescriptorById", dbSessionWrapper);
		UpdateCommon(dbCommand, filterDescriptorStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@FilterType", DbType.Byte, filterDescriptorStruct.FilterType, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@FilterField", DbType.String, filterDescriptorStruct.FilterField, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -400)
		{
			MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(filterDescriptorStruct.MethodId, filterDescriptorStruct.PartitionId, dbSessionWrapper);
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_TimestampFilter"), filterDescriptorStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace), filterDescriptorStruct.Id, filterDescriptorStruct.Name, "FilterType", MetadataObjectType);
		}
		PostUpdate(dbCommand, 200, filterDescriptorStruct, "Method", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.FilterDescriptorObjectCache, filterDescriptorStruct.PartitionId, dbSessionWrapper);
		return filterDescriptorStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
		base.Delete((MetadataObjectStruct)filterDescriptorStruct, dbSessionWrapper);
		DeleteInternal(filterDescriptorStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.FilterDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache, filterDescriptorStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(FilterDescriptorStruct filterDescriptorStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (filterDescriptorStruct == null)
		{
			throw new ArgumentNullException("filterDescriptorStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteFilterDescriptorById", dbSessionWrapper);
		DeleteCommon(dbCommand, filterDescriptorStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -400)
		{
			MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(filterDescriptorStruct.MethodId, filterDescriptorStruct.PartitionId, dbSessionWrapper);
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_TimestampFilter"), filterDescriptorStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace));
		}
		PostDelete(dbCommand, filterDescriptorStruct, dbSessionWrapper);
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
		MetadataObjectStruct metadataObjectStruct = FilterDescriptorParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			FilterDescriptorStruct[] filterDescriptorsForMethod = GetFilterDescriptorsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
			foreach (FilterDescriptorStruct filterDescriptorStruct in filterDescriptorsForMethod)
			{
				if (filterDescriptorStruct.Name.Equals(name))
				{
					return filterDescriptorStruct;
				}
			}
			return (FilterDescriptorStruct)null;
		}, delegate(FilterDescriptorStruct filterDescriptorStruct)
		{
			ReadResources(filterDescriptorStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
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
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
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
		return FilterDescriptorParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, FilterType filterType, string filterField)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			FilterDescriptorStruct filterDescriptorStruct = CreateInternal(new FilterDescriptorStruct(0u, name, isCached, 0, filterField, filterType, methodStruct.Id, methodStruct.PartitionId), methodStruct as MethodStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(filterDescriptorStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return filterDescriptorStruct;
		}, delegate(FilterDescriptorStruct filterDescriptorStruct)
		{
			ReadResources(filterDescriptorStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		});
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		xmlWriter.WriteStartElement("FilterDescriptor", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("Type", ((object)filterDescriptorStruct.FilterType).ToString());
			if (!string.IsNullOrEmpty(filterDescriptorStruct.FilterField))
			{
				xmlWriter.WriteAttributeString("FilterField", filterDescriptorStruct.FilterField);
			}
		}
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new FilterDescriptorStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
		filterDescriptorStruct.MethodId = Convert.ToUInt32((int)reader["MethodId"]);
		filterDescriptorStruct.FilterType = (FilterType)(byte)reader["FilterType"];
		filterDescriptorStruct.FilterField = ((reader["FilterField"] != DBNull.Value) ? ((string)reader["FilterField"]) : null);
	}

	protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			metadataObjectStruct.ResolveParent(dbSessionWrapper);
		}
		FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
		return MethodAccessor.Value.GetMetadataObjectById(filterDescriptorStruct.MethodId, filterDescriptorStruct.PartitionId, dbSessionWrapper);
	}
}

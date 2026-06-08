using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class MethodAccessor : IndividuallySecurableMetadataObjectAccessor
{
	private static MethodAccessor value;

	private static object syncRoot = new object();

	public static MethodAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new MethodAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IMethod);

	protected MethodAccessor()
	{
	}

	public MethodStruct[] GetMethodsForDataClass(uint dataClassId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999856u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetMethodsForDataClass for DataClass with Id " + dataClassId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetMethodsForDataClassWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, dataClassId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<MethodStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public bool IsInstantiated(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_IsMethodInstantiated", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, methodId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		return dataReader.Read();
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint methodId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<MethodStruct>(methodId, performErrorCheck, partitionId, "proc_ar_GetMethodById", dbSessionWrapper);
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		MethodStruct methodStruct = rawValues as MethodStruct;
		if (methodStruct.LobName != null && methodStruct.LobName.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Method" }), "rawValues.LobName");
		}
		if (string.IsNullOrEmpty(methodStruct.LobName))
		{
			methodStruct.LobName = rawValues.Name;
		}
		CheckCreateAccess(entityStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(methodStruct, entityStruct as EntityStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private MethodStruct CreateInternal(MethodStruct rawValues, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		if (rawValues.LobName != null && rawValues.LobName.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Method" }), "rawValues.LobName");
		}
		if (string.IsNullOrEmpty(rawValues.LobName))
		{
			rawValues.LobName = rawValues.Name;
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateMethod", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsStatic", DbType.Boolean, rawValues.IsStatic, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@LobName", DbType.String, rawValues.LobName, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, entityStruct.Id, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (MethodStruct)PostCreate(dbCommand, 50, rawValues, entityStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		MethodStruct methodStruct = metadataObjectStruct as MethodStruct;
		base.Update((MetadataObjectStruct)methodStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateMethodById", dbSessionWrapper);
		UpdateCommon(dbCommand, methodStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsStatic", DbType.Boolean, methodStruct.IsStatic, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@LobName", DbType.String, methodStruct.LobName, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 50, methodStruct, "Entity", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodObjectCache, methodStruct.PartitionId, dbSessionWrapper);
		return methodStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		MethodStruct methodStruct = metadataObjectStruct as MethodStruct;
		base.Delete((MetadataObjectStruct)methodStruct, dbSessionWrapper);
		DeleteInternal(methodStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.ParameterObjectCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache, methodStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (methodStruct == null)
		{
			throw new ArgumentNullException("methodStruct");
		}
		MethodInstanceStruct[] methodInstancesForMethod = MethodInstanceAccessor.Value.GetMethodInstancesForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
		foreach (MethodInstanceStruct methodInstanceStruct in methodInstancesForMethod)
		{
			methodInstanceStruct.Accessor.Delete(methodInstanceStruct, dbSessionWrapper);
		}
		FilterDescriptorStruct[] filterDescriptorsForMethod = FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
		foreach (FilterDescriptorStruct filterDescriptorStruct in filterDescriptorsForMethod)
		{
			FilterDescriptorAccessor.Value.DeleteInternal(filterDescriptorStruct, dbSessionWrapper);
		}
		ParameterStruct[] parametersForMethod = ParameterAccessor.Value.GetParametersForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper);
		foreach (ParameterStruct parameterStruct in parametersForMethod)
		{
			ParameterAccessor.Value.DeleteInternal((ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(parameterStruct.Id, parameterStruct.PartitionId, dbSessionWrapper), dbSessionWrapper);
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteMethodById", dbSessionWrapper);
		DeleteCommon(dbCommand, methodStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, methodStruct, dbSessionWrapper);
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
		MetadataObjectStruct metadataObjectStruct = MethodParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			MethodStruct[] methodsForDataClass = GetMethodsForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			foreach (MethodStruct methodStruct in methodsForDataClass)
			{
				if (methodStruct.Name.Equals(name))
				{
					return methodStruct;
				}
			}
			return (MethodStruct)null;
		}, delegate(MethodStruct methodStruct)
		{
			ReadResources(methodStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		}, (MethodStruct methodStruct) => (FilterDescriptorStruct)FilterDescriptorAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, methodStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (MethodStruct methodStruct) => (ParameterStruct)ParameterAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, methodStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (MethodStruct methodStruct) => (MethodInstanceStruct)MethodInstanceAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, methodStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (MethodStruct methodStruct) => (AssociationStruct)AssociationAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, methodStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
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
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

	private static void NoteImportProgress(XmlReader xmlReader, int jobSize, Guid jobId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		IXmlLineInfo xmlLineInfo = xmlReader as IXmlLineInfo;
		double num = (double)xmlLineInfo.LineNumber / (double)jobSize;
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateProgress", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@JobKey", DbType.Guid, jobId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Progress", DbType.Double, num, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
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
		if (parseContext.JobSize != 0)
		{
			NoteImportProgress(xmlReader, parseContext.JobSize, parseContext.JobId, entityStruct.PartitionId, dbSessionWrapper);
		}
		return MethodParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, string lobName, bool isStatic)
		{
			MethodStruct methodStruct = CreateInternal(new MethodStruct(0u, name, isCached, 0, isStatic, lobName, entityStruct.Id, entityStruct.PartitionId), entityStruct as EntityStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(methodStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return methodStruct;
		}, delegate(MethodStruct methodStruct)
		{
			ReadResources(methodStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		}, (MethodStruct methodStruct) => (FilterDescriptorStruct)FilterDescriptorAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (MethodStruct methodStruct) => (ParameterStruct)ParameterAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (MethodStruct methodStruct) => (MethodInstanceStruct)MethodInstanceAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (MethodStruct methodStruct) => (AssociationStruct)AssociationAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), delegate(MethodInstanceStruct methodInstanceStruct, IList<KeyValuePair<IParseContextTypeDescriptor, object>> defaultValueMap)
		{
			foreach (KeyValuePair<IParseContextTypeDescriptor, object> item in defaultValueMap)
			{
				TypeDescriptorAccessor.Value.SetDefaultValuesForTypeDescriptorInternal(new DefaultValueStruct(item.Key.InternalId, methodInstanceStruct.Id, item.Value), methodInstanceStruct.PartitionId, dbSessionWrapper);
			}
		});
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		MethodStruct methodStruct = metadataObjectStruct as MethodStruct;
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		xmlWriter.WriteStartElement("Method", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			if (!methodStruct.IsStatic)
			{
				xmlWriter.WriteAttributeString("IsStatic", XmlConvert.ToString(methodStruct.IsStatic));
			}
			if (!metadataObjectStruct.Name.Equals(methodStruct.LobName))
			{
				xmlWriter.WriteAttributeString("LobName", methodStruct.LobName);
			}
		}
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		FilterDescriptorStruct[] filterDescriptorsForMethod = FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
		if (filterDescriptorsForMethod.Length > 0)
		{
			xmlWriter.WriteStartElement("FilterDescriptors");
			FilterDescriptorStruct[] array = filterDescriptorsForMethod;
			foreach (FilterDescriptorStruct metadataObjectStruct2 in array)
			{
				FilterDescriptorAccessor.Value.WriteXml(metadataObjectStruct2, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		ParameterStruct[] parametersForMethod = ParameterAccessor.Value.GetParametersForMethod(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
		if (parametersForMethod.Length > 0)
		{
			xmlWriter.WriteStartElement("Parameters");
			ParameterStruct[] array2 = parametersForMethod;
			foreach (ParameterStruct metadataObjectStruct3 in array2)
			{
				ParameterAccessor.Value.WriteXml(metadataObjectStruct3, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		MethodInstanceStruct[] methodInstancesForMethod = MethodInstanceAccessor.Value.GetMethodInstancesForMethod(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
		if (methodInstancesForMethod.Length > 0)
		{
			xmlWriter.WriteStartElement("MethodInstances");
			MethodInstanceStruct[] array3 = methodInstancesForMethod;
			foreach (MethodInstanceStruct methodInstanceStruct in array3)
			{
				methodInstanceStruct.Accessor.WriteXml(methodInstanceStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new MethodStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		MethodStruct methodStruct = metadataObjectStruct as MethodStruct;
		methodStruct.EntityId = Convert.ToUInt32((int)reader["ClassId"], CultureInfo.InvariantCulture);
		methodStruct.IsStatic = (bool)reader["IsStatic"];
		methodStruct.LobName = (string)reader["LobName"];
	}

	protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		return new MethodInstanceStruct[0];
	}
}

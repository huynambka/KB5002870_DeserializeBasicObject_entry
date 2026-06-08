using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class FilterDescriptor : AccessControlledMetadataObject
{
	private FilterType filterType;

	private string filterField;

	private uint methodId;

	public FilterType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return filterType;
		}
		set
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (!Enum.IsDefined(typeof(FilterType), value))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_BadType"), "value");
			}
			filterType = value;
		}
	}

	public string FilterField
	{
		get
		{
			return filterField;
		}
		set
		{
			filterField = value;
		}
	}

	public Method Method => Method.GetById(methodId, MetadataCatalog);

	internal FilterDescriptor(uint id, string name, bool isCached, int version, uint methodId, FilterType filterType, string filterField, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Type = filterType;
		FilterField = filterField;
		this.methodId = methodId;
		if (this.methodId == 0)
		{
			throw new ArgumentOutOfRangeException("methodId");
		}
	}

	public static FilterDescriptor GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		FilterDescriptorStruct filterDescriptorById = metadataCatalog.ServiceApplicationProxy.GetFilterDescriptorById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(filterDescriptorById, metadataCatalog);
	}

	internal static FilterDescriptor Create(string name, bool isCached, FilterType filterType, string filterField, Method method, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "FilterDescriptor" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "FilterDescriptor" }), "name");
		}
		if (!Enum.IsDefined(typeof(FilterType), filterType))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_BadType"), "filterType");
		}
		if (!string.IsNullOrEmpty(filterField) && filterField.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_FilterFieldTooLong"), "filterField");
		}
		FilterDescriptorStruct rawValues = new FilterDescriptorStruct(0u, name, isCached, 0, filterField, filterType, method.Id, metadataCatalog.PartitionId);
		FilterDescriptorStruct filterDescriptorStruct = (FilterDescriptorStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, method.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(filterDescriptorStruct, metadataCatalog);
	}

	public override void Read()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		FilterDescriptorStruct filterDescriptorById = MetadataCatalog.ServiceApplicationProxy.GetFilterDescriptorById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(filterDescriptorById);
		filterType = filterDescriptorById.FilterType;
		filterField = filterDescriptorById.FilterField;
		if (filterDescriptorById.MethodId != methodId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "Method", "FilterDescriptor" }));
		}
	}

	public static FilterDescriptor MergeXml(string xml, out string[] errors, PackageContents packageContents, Method method, string settingId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		FilterDescriptorStruct filterDescriptorStruct = new FilterDescriptorStruct();
		MetadataObjectStruct mergedStruct = filterDescriptorStruct;
		method.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, method.CreateStruct(), ref mergedStruct, settingId);
		filterDescriptorStruct = (FilterDescriptorStruct)mergedStruct;
		method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(filterDescriptorStruct, method.MetadataCatalog);
	}

	public static FilterDescriptor ReadXml(string xml, out string[] errors, PackageContents packageContents, Method method)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		MetadataObjectStruct readStruct = new FilterDescriptorStruct();
		method.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, method.CreateStruct(), ref readStruct);
		method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((FilterDescriptorStruct)readStruct, method.MetadataCatalog);
	}

	internal static FilterDescriptor CreateFrom(FilterDescriptorStruct filterDescriptorStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return new FilterDescriptor(filterDescriptorStruct.Id, filterDescriptorStruct.Name, filterDescriptorStruct.IsCached, filterDescriptorStruct.ObjectVersion, filterDescriptorStruct.MethodId, filterDescriptorStruct.FilterType, filterDescriptorStruct.FilterField, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new FilterDescriptorStruct(this);
	}
}

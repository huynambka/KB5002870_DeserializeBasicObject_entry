using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Method : IndividuallySecurableMetadataObject
{
	private uint entityId;

	private bool isStatic;

	private string lobName;

	private FilterDescriptorCollection filterDescriptorCollection;

	private ParameterCollection parameterCollection;

	private MethodInstanceCollection methodInstanceCollection;

	public Entity Entity => Entity.GetById(entityId, MetadataCatalog);

	public FilterDescriptorCollection FilterDescriptors => filterDescriptorCollection;

	public ParameterCollection Parameters => parameterCollection;

	public MethodInstanceCollection MethodInstances => methodInstanceCollection;

	public bool IsStatic
	{
		get
		{
			return isStatic;
		}
		set
		{
			isStatic = value;
		}
	}

	public string LobName
	{
		get
		{
			return lobName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "MetadataObject" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "MetadataObject" }), "value");
			}
			lobName = value;
		}
	}

	internal Method(uint id, string name, bool isCached, int version, uint entityId, bool isStatic, string lobName, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		this.entityId = entityId;
		LobName = lobName;
		if (this.entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		IsStatic = isStatic;
		filterDescriptorCollection = new FilterDescriptorCollection(this, metadataCatalog);
		parameterCollection = new ParameterCollection(this, metadataCatalog);
		methodInstanceCollection = new MethodInstanceCollection(this, metadataCatalog);
	}

	public static Method GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		MethodStruct methodById = metadataCatalog.ServiceApplicationProxy.GetMethodById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(methodById, metadataCatalog);
	}

	internal static Method Create(string name, bool isCached, bool isStatic, string lobName, Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "Method" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Method" }), "name");
		}
		if (lobName != null && lobName.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Method" }), "lobName");
		}
		if (string.IsNullOrEmpty(lobName))
		{
			lobName = name;
		}
		MethodStruct rawValues = new MethodStruct(0u, name, isCached, 0, isStatic, lobName, entity.Id, metadataCatalog.PartitionId);
		MethodStruct methodStruct = (MethodStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, entity.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(methodStruct, metadataCatalog);
	}

	public override void Read()
	{
		MethodStruct methodById = MetadataCatalog.ServiceApplicationProxy.GetMethodById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(methodById);
		lobName = methodById.LobName;
		isStatic = methodById.IsStatic;
		if (entityId != methodById.EntityId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "Entity", "Method" }));
		}
	}

	public static Method MergeXml(string xml, out string[] errors, PackageContents packageContents, Entity entity, string settingId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct mergedStruct = new MethodStruct();
		entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref mergedStruct, settingId);
		entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((MethodStruct)mergedStruct, entity.MetadataCatalog);
	}

	public static Method ReadXml(string xml, out string[] errors, PackageContents packageContents, Entity entity)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		MetadataObjectStruct readStruct = new MethodStruct();
		entity.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, entity.CreateStruct(), ref readStruct);
		entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((MethodStruct)readStruct, entity.MetadataCatalog);
	}

	internal static Method CreateFrom(MethodStruct methodStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		return new Method(methodStruct.Id, methodStruct.Name, methodStruct.IsCached, methodStruct.ObjectVersion, methodStruct.EntityId, methodStruct.IsStatic, methodStruct.LobName, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new MethodStruct(this);
	}
}

using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Action : AccessControlledMetadataObject
{
	private ActionParameterCollection actionParameterCollection;

	private byte position;

	private bool isOpenedInNewWindow;

	private string url;

	private string imageUrl;

	private uint entityId;

	public ActionParameterCollection ActionParameters => actionParameterCollection;

	public new string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadName")), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadNameLength")), "value");
			}
			base.Name = value;
		}
	}

	public byte Position
	{
		get
		{
			return position;
		}
		set
		{
			if (value == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadPosition")), "value");
			}
			position = value;
		}
	}

	public bool IsOpenedInNewWindow
	{
		get
		{
			return isOpenedInNewWindow;
		}
		set
		{
			isOpenedInNewWindow = value;
		}
	}

	public string Url
	{
		get
		{
			return url;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrl")), "value");
			}
			if (value.Length > 2080)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrlLength")), "value");
			}
			url = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return imageUrl;
		}
		set
		{
			if (value != null && value.Length > 2080)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadImageUrlLength")), "value");
			}
			imageUrl = value;
		}
	}

	public Entity Entity => Entity.GetById(entityId, MetadataCatalog);

	internal Action(string name, bool isCached, int version, byte position, bool isOpenedInNewWindow, string url, string imageUrl, uint entityId, uint id, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		try
		{
			Position = position;
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(id, name, "Position", GetType());
		}
		IsOpenedInNewWindow = isOpenedInNewWindow;
		try
		{
			Url = url;
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(id, name, "Url", GetType());
		}
		try
		{
			ImageUrl = imageUrl;
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(id, name, "ImageUrl", GetType());
		}
		this.entityId = entityId;
		actionParameterCollection = new ActionParameterCollection(this, metadataCatalog);
	}

	public static Action GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		ActionStruct actionById = metadataCatalog.ServiceApplicationProxy.GetActionById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(actionById, metadataCatalog);
	}

	internal static Action Create(string name, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl, Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadName"), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadNameLength"), "name");
		}
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrl"), "url");
		}
		if (url.Length > 2080)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrlLength"), "url");
		}
		if (imageUrl != null && imageUrl.Length > 2080)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadImageUrlLength"), "imageUrl");
		}
		if (position == 0)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadPosition"), "position");
		}
		ActionStruct rawValues = new ActionStruct(0u, name, isCached, 0, metadataCatalog.PartitionId, position, isOpenedInNewWindow, imageUrl, url, entity.Id);
		ActionStruct actionStruct = (ActionStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, entity.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(actionStruct, metadataCatalog);
	}

	public override void Read()
	{
		ActionStruct actionById = MetadataCatalog.ServiceApplicationProxy.GetActionById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(actionById);
		Position = actionById.Position;
		IsOpenedInNewWindow = actionById.IsOpenedInNewWindow;
		Url = actionById.Url;
		ImageUrl = actionById.ImageUrl;
		if (entityId != actionById.EntityId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "Entity", "Action" }));
		}
	}

	public static Action MergeXml(string xml, out string[] errors, PackageContents packageContents, Entity entity, string settingId)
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
		MetadataObjectStruct mergedStruct = new ActionStruct();
		entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref mergedStruct, settingId);
		entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((ActionStruct)mergedStruct, entity.MetadataCatalog);
	}

	public static Action ReadXml(string xml, out string[] errors, PackageContents packageContents, Entity entity)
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
		MetadataObjectStruct readStruct = new ActionStruct();
		entity.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, entity.CreateStruct(), ref readStruct);
		entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((ActionStruct)readStruct, entity.MetadataCatalog);
	}

	internal static Action CreateFrom(ActionStruct actionStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		return new Action(actionStruct.Name, actionStruct.IsCached, actionStruct.ObjectVersion, actionStruct.Position, actionStruct.IsOpenedInNewWindow, actionStruct.Url, actionStruct.ImageUrl, actionStruct.EntityId, actionStruct.Id, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new ActionStruct(this);
	}
}

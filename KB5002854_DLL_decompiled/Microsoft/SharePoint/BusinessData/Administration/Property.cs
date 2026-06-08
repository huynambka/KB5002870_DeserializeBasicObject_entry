using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Property
{
	private KeyValuePair<string, object> property;

	private MetadataObject metadataObject;

	private string settingId;

	public string Name
	{
		get
		{
			return property.Key;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "Property" }), "name");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Property" }), "name");
			}
			MetadataObjectStruct metadataObjectStruct = MetadataObject.CreateStruct();
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveProperty(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, value, null, Value, settingId));
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.RemoveProperty(metadataObjectStruct, Name, settingId);
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			property = new KeyValuePair<string, object>(value, Value);
		}
	}

	public object Value
	{
		get
		{
			return property.Value;
		}
		set
		{
			if (SettingId == null && value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value is string { Length: >8000 })
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Property_cs0"), "value");
			}
			MetadataObjectStruct metadataObjectStruct = MetadataObject.CreateStruct();
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveProperty(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, Name, null, value, settingId));
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			property = new KeyValuePair<string, object>(Name, value);
		}
	}

	public Type Type
	{
		get
		{
			if (Value != null)
			{
				return Value.GetType();
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Property_PropertyValueNull"));
		}
	}

	public MetadataObject MetadataObject => metadataObject;

	public string SettingId => settingId;

	internal Property(string name, object value, MetadataObject metadataObject, string settingId)
	{
		property = new KeyValuePair<string, object>(name, value);
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		this.metadataObject = metadataObject;
		this.settingId = settingId;
	}
}

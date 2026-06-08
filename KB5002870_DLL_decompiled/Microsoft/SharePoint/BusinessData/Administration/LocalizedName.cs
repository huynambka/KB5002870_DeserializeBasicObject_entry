using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LocalizedName
{
	private KeyValuePair<uint, string> localizedName;

	private MetadataObject metadataObject;

	private string settingId;

	public string Value
	{
		get
		{
			return localizedName.Value;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "LocalizedName" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "LocalizedName" }), "value");
			}
			MetadataObjectStruct metadataObjectStruct = MetadataObject.CreateStruct();
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveLocalizedName(metadataObjectStruct, Lcid, value, settingId);
			localizedName = new KeyValuePair<uint, string>(Lcid, value);
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}
	}

	public uint Lcid
	{
		get
		{
			return localizedName.Key;
		}
		set
		{
			MetadataObjectStruct metadataObjectStruct = MetadataObject.CreateStruct();
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveLocalizedName(metadataObjectStruct, value, Value, settingId);
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.RemoveLocalizedName(metadataObjectStruct, Lcid, settingId);
			localizedName = new KeyValuePair<uint, string>(value, Value);
			MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}
	}

	public MetadataObject MetadataObject => metadataObject;

	public string SettingId => settingId;

	internal LocalizedName(uint lcid, string localizedName, MetadataObject metadataObject, string settingId)
	{
		this.localizedName = new KeyValuePair<uint, string>(lcid, localizedName);
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		this.metadataObject = metadataObject;
		this.settingId = settingId;
	}
}

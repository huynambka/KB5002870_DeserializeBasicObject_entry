using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LocalizedNameCollection : IEnumerable<LocalizedName>, IEnumerable
{
	private MetadataObject metadataObject;

	private MetadataObject MetadataObject => metadataObject;

	internal LocalizedNameCollection(MetadataObject metadataObject)
	{
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		this.metadataObject = metadataObject;
	}

	public IEnumerator<LocalizedName> GetEnumerator(string settingId)
	{
		return EnsureLocalizedNames(settingId).GetEnumerator();
	}

	public IEnumerator<LocalizedName> GetMergedEnumerator(string settingId)
	{
		return EnsureLocalizedNames(settingId, merged: true).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<LocalizedName>)this).GetEnumerator();
	}

	public void Clear(string settingId)
	{
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.ClearLocalizedNames(MetadataObject.CreateStruct(), settingId);
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public void Remove(uint lcid, string settingId)
	{
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.RemoveLocalizedName(MetadataObject.CreateStruct(), lcid, settingId);
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public void Add(uint lcid, string localizedName, string settingId)
	{
		if (string.IsNullOrEmpty(localizedName))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LocalizedNameCollection_cs0"), "localizedName");
		}
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveLocalizedName(MetadataObject.CreateStruct(), lcid, localizedName, settingId);
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	private IList<LocalizedName> EnsureLocalizedNames(string settingId)
	{
		return EnsureLocalizedNames(settingId, merged: false);
	}

	private IList<LocalizedName> EnsureLocalizedNames(string settingId, bool merged)
	{
		IList<LocalizedName> list = new List<LocalizedName>();
		LocalizedNameStruct[] allLocalizedNames = MetadataObject.MetadataCatalog.ServiceApplicationProxy.GetAllLocalizedNames(MetadataObject.CreateStruct(), settingId, merged);
		LocalizedNameStruct[] array = allLocalizedNames;
		foreach (LocalizedNameStruct localizedNameStruct in array)
		{
			list.Add(new LocalizedName(localizedNameStruct.LCID, localizedNameStruct.Value, metadataObject, settingId));
		}
		return list;
	}

	public void Add(uint lcid, string localizedName)
	{
		Add(lcid, localizedName, null);
	}

	public void Remove(uint lcid)
	{
		Remove(lcid, null);
	}

	public void Clear()
	{
		Clear(null);
	}

	public IEnumerator<LocalizedName> GetEnumerator()
	{
		return GetEnumerator(null);
	}
}

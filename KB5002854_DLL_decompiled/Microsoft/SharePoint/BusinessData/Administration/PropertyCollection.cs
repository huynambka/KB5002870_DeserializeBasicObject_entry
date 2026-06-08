using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PropertyCollection : IEnumerable<Property>, IEnumerable
{
	private MetadataObject metadataObject;

	private MetadataObject MetadataObject => metadataObject;

	internal PropertyCollection(MetadataObject metadataObject)
	{
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		this.metadataObject = metadataObject;
	}

	public IEnumerator<Property> GetEnumerator(string settingId)
	{
		return EnsureProperties(settingId).GetEnumerator();
	}

	public IEnumerator<Property> GetMergedEnumerator(string settingId)
	{
		return EnsureProperties(settingId, merged: true).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Property>)this).GetEnumerator();
	}

	public void Clear(string settingId)
	{
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.ClearProperties(MetadataObject.CreateStruct(), settingId);
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public void Remove(string name, string settingId)
	{
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.RemoveProperty(MetadataObject.CreateStruct(), name, settingId);
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public void Add(string name, object value, string settingId)
	{
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveProperty(MetadataObject.CreateStruct(), new PropertyStruct(MetadataObject.Id, name, null, value, settingId));
		MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	private IList<Property> EnsureProperties(string settingId)
	{
		return EnsureProperties(settingId, merged: false);
	}

	private IList<Property> EnsureProperties(string settingId, bool merged)
	{
		IList<Property> list = new List<Property>();
		PropertyStruct[] allProperties = MetadataObject.MetadataCatalog.ServiceApplicationProxy.GetAllProperties(MetadataObject.CreateStruct(), settingId, merged);
		PropertyStruct[] array = allProperties;
		foreach (PropertyStruct propertyStruct in array)
		{
			list.Add(new Property(propertyStruct.Name, propertyStruct.GetValue(), metadataObject, propertyStruct.SettingId));
		}
		return list;
	}

	public void Clear()
	{
		Clear(null);
	}

	public void Remove(string name)
	{
		Remove(name, null);
	}

	public void Add(string name, object value)
	{
		Add(name, value, null);
	}

	public IEnumerator<Property> GetEnumerator()
	{
		return GetEnumerator(null);
	}
}

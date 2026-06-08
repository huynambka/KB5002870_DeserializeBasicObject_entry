using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class WebPartStorageAttribute : Attribute
{
	private Storage _storage = Storage.Personal;

	private bool _controlledExport;

	public Storage Storage
	{
		get
		{
			return _storage;
		}
		set
		{
			_storage = value;
		}
	}

	public bool ControlledExport
	{
		get
		{
			return _controlledExport;
		}
		set
		{
			_controlledExport = value;
		}
	}

	public WebPartStorageAttribute(Storage storage)
	{
		Storage = storage;
	}

	public WebPartStorageAttribute()
	{
	}

	private static Storage GetDefaultStoragePerTypeForXmlDeserialization(PropertyInfo pi)
	{
		if (typeof(WebPart).IsAssignableFrom(pi.DeclaringType) && pi.CanRead && (pi.CanWrite || (pi.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(pi.PropertyType))))
		{
			return Storage.Personal;
		}
		return Storage.None;
	}

	internal static WebPartStorageAttribute GetWebPartStorageAttributeForXmlDeserialization(Type ownerType, PropertyInfo pi)
	{
		object[] customAttributes = pi.GetCustomAttributes(typeof(WebPartStorageAttribute), inherit: true);
		if (customAttributes.Length == 0)
		{
			return new WebPartStorageAttribute(GetDefaultStoragePerTypeForXmlDeserialization(pi));
		}
		Type declaringType = pi.DeclaringType;
		Type baseType;
		while (declaringType != typeof(WebPart) && (baseType = declaringType.BaseType) != null)
		{
			PropertyInfo property = baseType.GetProperty(pi.Name);
			if (property == null || typeof(WebPart).IsSubclassOf(property.DeclaringType))
			{
				break;
			}
			object[] customAttributes2 = property.GetCustomAttributes(typeof(WebPartStorageAttribute), inherit: true);
			Storage storage = ((customAttributes2.Length == 0) ? GetDefaultStoragePerTypeForXmlDeserialization(property) : ((WebPartStorageAttribute)customAttributes2[0]).Storage);
			if (storage != ((WebPartStorageAttribute)customAttributes[0]).Storage)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CannotOverrideStorageError"));
			}
			declaringType = property.DeclaringType;
		}
		return (WebPartStorageAttribute)customAttributes[0];
	}
}

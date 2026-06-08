using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class WSSProps
{
	private const string IsDirty = "IsDirty";

	public static void SetZoneID(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, string zoneID, SPWebPartManager manager)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException();
		}
		if (manager == null)
		{
			manager = SPWebPartManager.GetCurrent();
			if (manager == null)
			{
				throw new InvalidOperationException();
			}
		}
		manager.SetZoneID(aspWebPart, zoneID, validate: true);
	}

	public static void SetPartOrder(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, int partOrder, SPWebPartManager manager)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException();
		}
		if (partOrder < 0)
		{
			partOrder = 0;
		}
		if (manager == null)
		{
			if (aspWebPart is WebPart webPart)
			{
				webPart.PartOrder = partOrder;
			}
		}
		else
		{
			manager.SetZoneIndex(aspWebPart, partOrder);
		}
	}

	public static void SetIsIncluded(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, bool isIncluded, SPWebPartManager manager)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException();
		}
		if (manager == null)
		{
			if (aspWebPart is WebPart webPart)
			{
				webPart.IsIncluded = isIncluded;
			}
		}
		else
		{
			manager.SetIsClosed(aspWebPart, !isIncluded, validate: true);
		}
	}

	public static Guid GetStorageKey(System.Web.UI.WebControls.WebParts.WebPart webPart, SPAttachedProperties properties)
	{
		if (webPart is WebPart webPart2)
		{
			return webPart2.StorageKey;
		}
		if (webPart != null && !webPart.IsStatic && properties != null)
		{
			SPAttachedProperty sPAttachedProperty = properties.Get(webPart, "StorageKey");
			if (sPAttachedProperty != null)
			{
				return (Guid)sPAttachedProperty.Value;
			}
		}
		return Guid.Empty;
	}

	internal static void SetStorageKeyInternal(object part, Guid value, SPAttachedProperties properties)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = part as System.Web.UI.WebControls.WebParts.WebPart;
		if (part is WebPart webPart2)
		{
			webPart2.StorageKeyInternal = value;
		}
		else if (webPart != null)
		{
			if (properties != null)
			{
				SPAttachedProperty propertyData = new SPAttachedProperty(value, isPersonalizable: false, PersonalizationScope.Shared);
				properties.Set(webPart, "StorageKey", propertyData);
			}
			if (string.IsNullOrEmpty(webPart.ID))
			{
				webPart.ID = Utility.StorageKeyToID(value);
			}
		}
		else
		{
			ULS.ShipAssertTag(963079277u, ULSCat.msoulscat_WSS_WebParts, false, "Trying to Set property on unknown Type ");
		}
	}

	internal static string GetStorageKeyAsString(System.Web.UI.WebControls.WebParts.WebPart part, SPAttachedProperties properties)
	{
		WebPart webPart = part as WebPart;
		if (webPart != null)
		{
			return webPart.StorageKeyAsString;
		}
		if (part != null && properties != null)
		{
			SPAttachedProperty sPAttachedProperty = properties.Get(part, "StorageKey");
			return ((sPAttachedProperty != null) ? ((Guid)sPAttachedProperty.Value) : Guid.Empty).ToString();
		}
		return string.Empty;
	}

	internal static void SetParentCollection(System.Web.UI.WebControls.WebParts.WebPart aspPart, SPWebPartCollection value)
	{
		if (aspPart is WebPart webPart)
		{
			webPart.ParentCollection = value;
		}
	}

	internal static void SetIsDirty(System.Web.UI.WebControls.WebParts.WebPart webPart, EffectedProperties value, SPAttachedProperties properties)
	{
		EffectedProperties isDirty = GetIsDirty(webPart, properties);
		EffectedProperties effectedProperties = value;
		if ((EffectedProperties.Shared == isDirty && EffectedProperties.User == effectedProperties) || (EffectedProperties.User == isDirty && EffectedProperties.Shared == effectedProperties))
		{
			effectedProperties = EffectedProperties.All;
		}
		if (webPart is WebPart webPart2)
		{
			webPart2.IsDirty = effectedProperties;
		}
		else if (properties != null)
		{
			if (effectedProperties == EffectedProperties.None)
			{
				properties.Remove(webPart, "IsDirty");
				return;
			}
			SPAttachedProperty propertyData = new SPAttachedProperty(effectedProperties, isPersonalizable: false, PersonalizationScope.Shared);
			properties.Set(webPart, "IsDirty", propertyData);
		}
	}

	internal static EffectedProperties GetIsDirty(System.Web.UI.WebControls.WebParts.WebPart webPart, SPAttachedProperties properties)
	{
		if (webPart is WebPart webPart2)
		{
			return webPart2.IsDirty;
		}
		if (properties != null)
		{
			SPAttachedProperty sPAttachedProperty = properties.Get(webPart, "IsDirty");
			if (sPAttachedProperty != null)
			{
				return (EffectedProperties)sPAttachedProperty.Value;
			}
		}
		return EffectedProperties.None;
	}

	internal static void SetIgnoreLayoutLocked(object part, bool value, SPAttachedProperties properties)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = part as System.Web.UI.WebControls.WebParts.WebPart;
		if (part is WebPart webPart2)
		{
			webPart2.IgnoreLayoutLocked = value;
		}
		else if (webPart != null)
		{
			if (properties != null)
			{
				SPAttachedProperty propertyData = new SPAttachedProperty(value, isPersonalizable: false, PersonalizationScope.Shared);
				properties.Set(webPart, "IgnoreLayoutLocked", propertyData);
			}
		}
		else
		{
			ULS.ShipAssertTag(963079278u, ULSCat.msoulscat_WSS_WebParts, false, "Trying to Set property on unknown Type ");
		}
	}

	internal static bool GetIgnoreLayoutLocked(object part, SPAttachedProperties properties)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = part as System.Web.UI.WebControls.WebParts.WebPart;
		if (part is WebPart webPart2)
		{
			return webPart2.IgnoreLayoutLocked;
		}
		if (webPart != null)
		{
			if (properties != null)
			{
				SPAttachedProperty sPAttachedProperty = properties.Get(part, "IgnoreLayoutLocked");
				if (sPAttachedProperty != null)
				{
					return (bool)sPAttachedProperty.Value;
				}
			}
			return false;
		}
		ULS.ShipAssertTag(963079279u, ULSCat.msoulscat_WSS_WebParts, false, "Trying to get property on unknown Type ");
		return false;
	}

	internal static void AssignIdAndStorageKey(System.Web.UI.WebControls.WebParts.WebPart webPart, TagParser beginTag, string storageKeyString, SPAttachedProperties attachedProperties)
	{
		if (!beginTag.ParseName() || !beginTag.ParseAttributes())
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartMarkupNotDeserialized"));
		}
		bool flag = true;
		string text = beginTag.Attributes["ID"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			webPart.ID = text;
		}
		if (string.IsNullOrEmpty(storageKeyString))
		{
			storageKeyString = beginTag.Attributes["__WebPartId"] as string;
		}
		if (!string.IsNullOrEmpty(storageKeyString))
		{
			try
			{
				SetStorageKeyInternal(webPart, new Guid(storageKeyString), attachedProperties);
				flag = false;
			}
			catch
			{
			}
		}
		if (flag)
		{
			SetStorageKeyInternal(webPart, Guid.NewGuid(), attachedProperties);
		}
	}
}

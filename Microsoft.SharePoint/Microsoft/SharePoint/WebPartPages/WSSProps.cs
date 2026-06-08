using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FE0 RID: 12256
	internal class WSSProps
	{
		// Token: 0x0601DA8F RID: 121487 RVA: 0x00A3A424 File Offset: 0x00A38624
		public static void SetZoneID(WebPart aspWebPart, string zoneID, SPWebPartManager manager)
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
			manager.SetZoneID(aspWebPart, zoneID, true);
		}

		// Token: 0x0601DA90 RID: 121488 RVA: 0x00A3A44C File Offset: 0x00A3864C
		public static void SetPartOrder(WebPart aspWebPart, int partOrder, SPWebPartManager manager)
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
				WebPart webPart = aspWebPart as WebPart;
				if (webPart != null)
				{
					webPart.PartOrder = partOrder;
					return;
				}
			}
			else
			{
				manager.SetZoneIndex(aspWebPart, partOrder);
			}
		}

		// Token: 0x0601DA91 RID: 121489 RVA: 0x00A3A488 File Offset: 0x00A38688
		public static void SetIsIncluded(WebPart aspWebPart, bool isIncluded, SPWebPartManager manager)
		{
			if (aspWebPart == null)
			{
				throw new ArgumentNullException();
			}
			if (manager == null)
			{
				WebPart webPart = aspWebPart as WebPart;
				if (webPart != null)
				{
					webPart.IsIncluded = isIncluded;
					return;
				}
			}
			else
			{
				manager.SetIsClosed(aspWebPart, !isIncluded, true);
			}
		}

		// Token: 0x0601DA92 RID: 121490 RVA: 0x00A3A4C0 File Offset: 0x00A386C0
		public static Guid GetStorageKey(WebPart webPart, SPAttachedProperties properties)
		{
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				return webPart2.StorageKey;
			}
			if (webPart != null && !webPart.IsStatic && properties != null)
			{
				SPAttachedProperty spattachedProperty = properties.Get(webPart, "StorageKey");
				if (spattachedProperty != null)
				{
					return (Guid)spattachedProperty.Value;
				}
			}
			return Guid.Empty;
		}

		// Token: 0x0601DA93 RID: 121491 RVA: 0x00A3A510 File Offset: 0x00A38710
		internal static void SetStorageKeyInternal(object part, Guid value, SPAttachedProperties properties)
		{
			WebPart webPart = part as WebPart;
			WebPart webPart2 = part as WebPart;
			if (webPart2 != null)
			{
				webPart2.StorageKeyInternal = value;
				return;
			}
			if (webPart != null)
			{
				if (properties != null)
				{
					SPAttachedProperty spattachedProperty = new SPAttachedProperty(value, false, PersonalizationScope.Shared);
					properties.Set(webPart, "StorageKey", spattachedProperty);
				}
				if (string.IsNullOrEmpty(webPart.ID))
				{
					webPart.ID = Utility.StorageKeyToID(value);
					return;
				}
			}
			else
			{
				ULS.ShipAssertTag(963079277U, ULSCat.msoulscat_WSS_WebParts, false, "Trying to Set property on unknown Type ", new object[0]);
			}
		}

		// Token: 0x0601DA94 RID: 121492 RVA: 0x00A3A58C File Offset: 0x00A3878C
		internal static string GetStorageKeyAsString(WebPart part, SPAttachedProperties properties)
		{
			WebPart webPart = part as WebPart;
			if (webPart != null)
			{
				return webPart.StorageKeyAsString;
			}
			if (part != null && properties != null)
			{
				SPAttachedProperty spattachedProperty = properties.Get(part, "StorageKey");
				Guid guid;
				if (spattachedProperty == null)
				{
					guid = Guid.Empty;
				}
				else
				{
					guid = (Guid)spattachedProperty.Value;
				}
				return guid.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0601DA95 RID: 121493 RVA: 0x00A3A5EC File Offset: 0x00A387EC
		internal static void SetParentCollection(WebPart aspPart, SPWebPartCollection value)
		{
			WebPart webPart = aspPart as WebPart;
			if (webPart != null)
			{
				webPart.ParentCollection = value;
			}
		}

		// Token: 0x0601DA96 RID: 121494 RVA: 0x00A3A60C File Offset: 0x00A3880C
		internal static void SetIsDirty(WebPart webPart, EffectedProperties value, SPAttachedProperties properties)
		{
			EffectedProperties isDirty = WSSProps.GetIsDirty(webPart, properties);
			EffectedProperties effectedProperties = value;
			if ((EffectedProperties.Shared == isDirty && EffectedProperties.User == effectedProperties) || (EffectedProperties.User == isDirty && EffectedProperties.Shared == effectedProperties))
			{
				effectedProperties = EffectedProperties.All;
			}
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				webPart2.IsDirty = effectedProperties;
				return;
			}
			if (properties != null)
			{
				if (effectedProperties == EffectedProperties.None)
				{
					properties.Remove(webPart, "IsDirty");
					return;
				}
				SPAttachedProperty spattachedProperty = new SPAttachedProperty(effectedProperties, false, PersonalizationScope.Shared);
				properties.Set(webPart, "IsDirty", spattachedProperty);
			}
		}

		// Token: 0x0601DA97 RID: 121495 RVA: 0x00A3A678 File Offset: 0x00A38878
		internal static EffectedProperties GetIsDirty(WebPart webPart, SPAttachedProperties properties)
		{
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				return webPart2.IsDirty;
			}
			if (properties != null)
			{
				SPAttachedProperty spattachedProperty = properties.Get(webPart, "IsDirty");
				if (spattachedProperty != null)
				{
					return (EffectedProperties)spattachedProperty.Value;
				}
			}
			return EffectedProperties.None;
		}

		// Token: 0x0601DA98 RID: 121496 RVA: 0x00A3A6B8 File Offset: 0x00A388B8
		internal static void SetIgnoreLayoutLocked(object part, bool value, SPAttachedProperties properties)
		{
			WebPart webPart = part as WebPart;
			WebPart webPart2 = part as WebPart;
			if (webPart2 != null)
			{
				webPart2.IgnoreLayoutLocked = value;
				return;
			}
			if (webPart != null)
			{
				if (properties != null)
				{
					SPAttachedProperty spattachedProperty = new SPAttachedProperty(value, false, PersonalizationScope.Shared);
					properties.Set(webPart, "IgnoreLayoutLocked", spattachedProperty);
					return;
				}
			}
			else
			{
				ULS.ShipAssertTag(963079278U, ULSCat.msoulscat_WSS_WebParts, false, "Trying to Set property on unknown Type ", new object[0]);
			}
		}

		// Token: 0x0601DA99 RID: 121497 RVA: 0x00A3A71C File Offset: 0x00A3891C
		internal static bool GetIgnoreLayoutLocked(object part, SPAttachedProperties properties)
		{
			WebPart webPart = part as WebPart;
			WebPart webPart2 = part as WebPart;
			if (webPart2 != null)
			{
				return webPart2.IgnoreLayoutLocked;
			}
			if (webPart != null)
			{
				if (properties != null)
				{
					SPAttachedProperty spattachedProperty = properties.Get(part, "IgnoreLayoutLocked");
					if (spattachedProperty != null)
					{
						return (bool)spattachedProperty.Value;
					}
				}
				return false;
			}
			ULS.ShipAssertTag(963079279U, ULSCat.msoulscat_WSS_WebParts, false, "Trying to get property on unknown Type ", new object[0]);
			return false;
		}

		// Token: 0x0601DA9A RID: 121498 RVA: 0x00A3A784 File Offset: 0x00A38984
		internal static void AssignIdAndStorageKey(WebPart webPart, TagParser beginTag, string storageKeyString, SPAttachedProperties attachedProperties)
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
					WSSProps.SetStorageKeyInternal(webPart, new Guid(storageKeyString), attachedProperties);
					flag = false;
				}
				catch
				{
				}
			}
			if (flag)
			{
				WSSProps.SetStorageKeyInternal(webPart, Guid.NewGuid(), attachedProperties);
			}
		}

		// Token: 0x04018CDC RID: 101596
		private const string IsDirty = "IsDirty";
	}
}

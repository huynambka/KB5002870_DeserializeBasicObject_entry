using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FBF RID: 12223
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartStorageAttribute : Attribute
	{
		// Token: 0x17009839 RID: 38969
		// (get) Token: 0x0601D973 RID: 121203 RVA: 0x00A32012 File Offset: 0x00A30212
		// (set) Token: 0x0601D974 RID: 121204 RVA: 0x00A3201A File Offset: 0x00A3021A
		public Storage Storage
		{
			get
			{
				return this._storage;
			}
			set
			{
				this._storage = value;
			}
		}

		// Token: 0x1700983A RID: 38970
		// (get) Token: 0x0601D975 RID: 121205 RVA: 0x00A32023 File Offset: 0x00A30223
		// (set) Token: 0x0601D976 RID: 121206 RVA: 0x00A3202B File Offset: 0x00A3022B
		public bool ControlledExport
		{
			get
			{
				return this._controlledExport;
			}
			set
			{
				this._controlledExport = value;
			}
		}

		// Token: 0x0601D977 RID: 121207 RVA: 0x00A32034 File Offset: 0x00A30234
		public WebPartStorageAttribute(Storage storage)
		{
			this.Storage = storage;
		}

		// Token: 0x0601D978 RID: 121208 RVA: 0x00A3204A File Offset: 0x00A3024A
		public WebPartStorageAttribute()
		{
		}

		// Token: 0x0601D979 RID: 121209 RVA: 0x00A3205C File Offset: 0x00A3025C
		private static Storage GetDefaultStoragePerTypeForXmlDeserialization(PropertyInfo pi)
		{
			if (typeof(WebPart).IsAssignableFrom(pi.DeclaringType) && pi.CanRead && (pi.CanWrite || (pi.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(pi.PropertyType))))
			{
				return Storage.Personal;
			}
			return Storage.None;
		}

		// Token: 0x0601D97A RID: 121210 RVA: 0x00A320C4 File Offset: 0x00A302C4
		internal static WebPartStorageAttribute GetWebPartStorageAttributeForXmlDeserialization(Type ownerType, PropertyInfo pi)
		{
			object[] customAttributes = pi.GetCustomAttributes(typeof(WebPartStorageAttribute), true);
			if (customAttributes.Length == 0)
			{
				return new WebPartStorageAttribute(WebPartStorageAttribute.GetDefaultStoragePerTypeForXmlDeserialization(pi));
			}
			Type type = pi.DeclaringType;
			Type baseType;
			while (type != typeof(WebPart) && (baseType = type.BaseType) != null)
			{
				PropertyInfo property = baseType.GetProperty(pi.Name);
				if (property == null || typeof(WebPart).IsSubclassOf(property.DeclaringType))
				{
					break;
				}
				object[] customAttributes2 = property.GetCustomAttributes(typeof(WebPartStorageAttribute), true);
				Storage storage = ((customAttributes2.Length == 0) ? WebPartStorageAttribute.GetDefaultStoragePerTypeForXmlDeserialization(property) : ((WebPartStorageAttribute)customAttributes2[0]).Storage);
				if (storage != ((WebPartStorageAttribute)customAttributes[0]).Storage)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("CannotOverrideStorageError"));
				}
				type = property.DeclaringType;
			}
			return (WebPartStorageAttribute)customAttributes[0];
		}

		// Token: 0x04018BF7 RID: 101367
		private Storage _storage = Storage.Personal;

		// Token: 0x04018BF8 RID: 101368
		private bool _controlledExport;
	}
}

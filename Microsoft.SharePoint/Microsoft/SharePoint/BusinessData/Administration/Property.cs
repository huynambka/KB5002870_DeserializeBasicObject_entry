using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E9 RID: 13801
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class Property
	{
		// Token: 0x0602017C RID: 131452 RVA: 0x00B1D1FB File Offset: 0x00B1B3FB
		internal Property(string name, object value, MetadataObject metadataObject, string settingId)
		{
			this.property = new KeyValuePair<string, object>(name, value);
			if (metadataObject == null)
			{
				throw new ArgumentNullException("metadataObject");
			}
			this.metadataObject = metadataObject;
			this.settingId = settingId;
		}

		// Token: 0x1700A49E RID: 42142
		// (get) Token: 0x0602017D RID: 131453 RVA: 0x00B1D22D File Offset: 0x00B1B42D
		// (set) Token: 0x0602017E RID: 131454 RVA: 0x00B1D23C File Offset: 0x00B1B43C
		public string Name
		{
			get
			{
				return this.property.Key;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "Property" }), "name");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Property" }), "name");
				}
				MetadataObjectStruct metadataObjectStruct = this.MetadataObject.CreateStruct();
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveProperty(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, value, null, this.Value, this.settingId));
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.RemoveProperty(metadataObjectStruct, this.Name, this.settingId);
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
				this.property = new KeyValuePair<string, object>(value, this.Value);
			}
		}

		// Token: 0x1700A49F RID: 42143
		// (get) Token: 0x0602017F RID: 131455 RVA: 0x00B1D34A File Offset: 0x00B1B54A
		// (set) Token: 0x06020180 RID: 131456 RVA: 0x00B1D358 File Offset: 0x00B1B558
		public object Value
		{
			get
			{
				return this.property.Value;
			}
			set
			{
				if (this.SettingId == null && value == null)
				{
					throw new ArgumentNullException("value");
				}
				string text = value as string;
				if (text != null && text.Length > 8000)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Property_cs0"), "value");
				}
				MetadataObjectStruct metadataObjectStruct = this.MetadataObject.CreateStruct();
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveProperty(metadataObjectStruct, new PropertyStruct(metadataObjectStruct.Id, this.Name, null, value, this.settingId));
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
				this.property = new KeyValuePair<string, object>(this.Name, value);
			}
		}

		// Token: 0x1700A4A0 RID: 42144
		// (get) Token: 0x06020181 RID: 131457 RVA: 0x00B1D40E File Offset: 0x00B1B60E
		public Type Type
		{
			get
			{
				if (this.Value != null)
				{
					return this.Value.GetType();
				}
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Property_PropertyValueNull"));
			}
		}

		// Token: 0x1700A4A1 RID: 42145
		// (get) Token: 0x06020182 RID: 131458 RVA: 0x00B1D438 File Offset: 0x00B1B638
		public MetadataObject MetadataObject
		{
			get
			{
				return this.metadataObject;
			}
		}

		// Token: 0x1700A4A2 RID: 42146
		// (get) Token: 0x06020183 RID: 131459 RVA: 0x00B1D440 File Offset: 0x00B1B640
		public string SettingId
		{
			get
			{
				return this.settingId;
			}
		}

		// Token: 0x0401A452 RID: 107602
		private KeyValuePair<string, object> property;

		// Token: 0x0401A453 RID: 107603
		private MetadataObject metadataObject;

		// Token: 0x0401A454 RID: 107604
		private string settingId;
	}
}

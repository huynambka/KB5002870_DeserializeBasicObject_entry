using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035DD RID: 13789
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class LocalizedName
	{
		// Token: 0x06020109 RID: 131337 RVA: 0x00B1B3DC File Offset: 0x00B195DC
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

		// Token: 0x1700A486 RID: 42118
		// (get) Token: 0x0602010A RID: 131338 RVA: 0x00B1B40E File Offset: 0x00B1960E
		// (set) Token: 0x0602010B RID: 131339 RVA: 0x00B1B41C File Offset: 0x00B1961C
		public string Value
		{
			get
			{
				return this.localizedName.Value;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "LocalizedName" }), "value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "LocalizedName" }), "value");
				}
				MetadataObjectStruct metadataObjectStruct = this.MetadataObject.CreateStruct();
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveLocalizedName(metadataObjectStruct, this.Lcid, value, this.settingId);
				this.localizedName = new KeyValuePair<uint, string>(this.Lcid, value);
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			}
		}

		// Token: 0x1700A487 RID: 42119
		// (get) Token: 0x0602010C RID: 131340 RVA: 0x00B1B4FC File Offset: 0x00B196FC
		// (set) Token: 0x0602010D RID: 131341 RVA: 0x00B1B50C File Offset: 0x00B1970C
		public uint Lcid
		{
			get
			{
				return this.localizedName.Key;
			}
			set
			{
				MetadataObjectStruct metadataObjectStruct = this.MetadataObject.CreateStruct();
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveLocalizedName(metadataObjectStruct, value, this.Value, this.settingId);
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.RemoveLocalizedName(metadataObjectStruct, this.Lcid, this.settingId);
				this.localizedName = new KeyValuePair<uint, string>(value, this.Value);
				this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			}
		}

		// Token: 0x1700A488 RID: 42120
		// (get) Token: 0x0602010E RID: 131342 RVA: 0x00B1B591 File Offset: 0x00B19791
		public MetadataObject MetadataObject
		{
			get
			{
				return this.metadataObject;
			}
		}

		// Token: 0x1700A489 RID: 42121
		// (get) Token: 0x0602010F RID: 131343 RVA: 0x00B1B599 File Offset: 0x00B19799
		public string SettingId
		{
			get
			{
				return this.settingId;
			}
		}

		// Token: 0x0401A42F RID: 107567
		private KeyValuePair<uint, string> localizedName;

		// Token: 0x0401A430 RID: 107568
		private MetadataObject metadataObject;

		// Token: 0x0401A431 RID: 107569
		private string settingId;
	}
}

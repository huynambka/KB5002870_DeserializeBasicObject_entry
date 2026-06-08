using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035DE RID: 13790
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class LocalizedNameCollection : IEnumerable<LocalizedName>, IEnumerable
	{
		// Token: 0x06020110 RID: 131344 RVA: 0x00B1B5A1 File Offset: 0x00B197A1
		internal LocalizedNameCollection(MetadataObject metadataObject)
		{
			if (metadataObject == null)
			{
				throw new ArgumentNullException("metadataObject");
			}
			this.metadataObject = metadataObject;
		}

		// Token: 0x06020111 RID: 131345 RVA: 0x00B1B5BE File Offset: 0x00B197BE
		public IEnumerator<LocalizedName> GetEnumerator(string settingId)
		{
			return this.EnsureLocalizedNames(settingId).GetEnumerator();
		}

		// Token: 0x06020112 RID: 131346 RVA: 0x00B1B5CC File Offset: 0x00B197CC
		public IEnumerator<LocalizedName> GetMergedEnumerator(string settingId)
		{
			return this.EnsureLocalizedNames(settingId, true).GetEnumerator();
		}

		// Token: 0x06020113 RID: 131347 RVA: 0x00B1B5DB File Offset: 0x00B197DB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<LocalizedName>)this).GetEnumerator();
		}

		// Token: 0x06020114 RID: 131348 RVA: 0x00B1B5E3 File Offset: 0x00B197E3
		public void Clear(string settingId)
		{
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.ClearLocalizedNames(this.MetadataObject.CreateStruct(), settingId);
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x06020115 RID: 131349 RVA: 0x00B1B61B File Offset: 0x00B1981B
		public void Remove(uint lcid, string settingId)
		{
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.RemoveLocalizedName(this.MetadataObject.CreateStruct(), lcid, settingId);
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x06020116 RID: 131350 RVA: 0x00B1B654 File Offset: 0x00B19854
		public void Add(uint lcid, string localizedName, string settingId)
		{
			if (string.IsNullOrEmpty(localizedName))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LocalizedNameCollection_cs0"), "localizedName");
			}
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveLocalizedName(this.MetadataObject.CreateStruct(), lcid, localizedName, settingId);
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x1700A48A RID: 42122
		// (get) Token: 0x06020117 RID: 131351 RVA: 0x00B1B6BB File Offset: 0x00B198BB
		private MetadataObject MetadataObject
		{
			get
			{
				return this.metadataObject;
			}
		}

		// Token: 0x06020118 RID: 131352 RVA: 0x00B1B6C3 File Offset: 0x00B198C3
		private IList<LocalizedName> EnsureLocalizedNames(string settingId)
		{
			return this.EnsureLocalizedNames(settingId, false);
		}

		// Token: 0x06020119 RID: 131353 RVA: 0x00B1B6D0 File Offset: 0x00B198D0
		private IList<LocalizedName> EnsureLocalizedNames(string settingId, bool merged)
		{
			IList<LocalizedName> list = new List<LocalizedName>();
			LocalizedNameStruct[] allLocalizedNames = this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.GetAllLocalizedNames(this.MetadataObject.CreateStruct(), settingId, merged);
			foreach (LocalizedNameStruct localizedNameStruct in allLocalizedNames)
			{
				list.Add(new LocalizedName(localizedNameStruct.LCID, localizedNameStruct.Value, this.metadataObject, settingId));
			}
			return list;
		}

		// Token: 0x0602011A RID: 131354 RVA: 0x00B1B73E File Offset: 0x00B1993E
		public void Add(uint lcid, string localizedName)
		{
			this.Add(lcid, localizedName, null);
		}

		// Token: 0x0602011B RID: 131355 RVA: 0x00B1B749 File Offset: 0x00B19949
		public void Remove(uint lcid)
		{
			this.Remove(lcid, null);
		}

		// Token: 0x0602011C RID: 131356 RVA: 0x00B1B753 File Offset: 0x00B19953
		public void Clear()
		{
			this.Clear(null);
		}

		// Token: 0x0602011D RID: 131357 RVA: 0x00B1B75C File Offset: 0x00B1995C
		public IEnumerator<LocalizedName> GetEnumerator()
		{
			return this.GetEnumerator(null);
		}

		// Token: 0x0401A432 RID: 107570
		private MetadataObject metadataObject;
	}
}

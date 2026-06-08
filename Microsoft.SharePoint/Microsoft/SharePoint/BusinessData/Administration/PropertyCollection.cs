using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035EA RID: 13802
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class PropertyCollection : IEnumerable<Property>, IEnumerable
	{
		// Token: 0x06020184 RID: 131460 RVA: 0x00B1D448 File Offset: 0x00B1B648
		internal PropertyCollection(MetadataObject metadataObject)
		{
			if (metadataObject == null)
			{
				throw new ArgumentNullException("metadataObject");
			}
			this.metadataObject = metadataObject;
		}

		// Token: 0x06020185 RID: 131461 RVA: 0x00B1D465 File Offset: 0x00B1B665
		public IEnumerator<Property> GetEnumerator(string settingId)
		{
			return this.EnsureProperties(settingId).GetEnumerator();
		}

		// Token: 0x06020186 RID: 131462 RVA: 0x00B1D473 File Offset: 0x00B1B673
		public IEnumerator<Property> GetMergedEnumerator(string settingId)
		{
			return this.EnsureProperties(settingId, true).GetEnumerator();
		}

		// Token: 0x06020187 RID: 131463 RVA: 0x00B1D482 File Offset: 0x00B1B682
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Property>)this).GetEnumerator();
		}

		// Token: 0x06020188 RID: 131464 RVA: 0x00B1D48A File Offset: 0x00B1B68A
		public void Clear(string settingId)
		{
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.ClearProperties(this.MetadataObject.CreateStruct(), settingId);
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x06020189 RID: 131465 RVA: 0x00B1D4C2 File Offset: 0x00B1B6C2
		public void Remove(string name, string settingId)
		{
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.RemoveProperty(this.MetadataObject.CreateStruct(), name, settingId);
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x0602018A RID: 131466 RVA: 0x00B1D4FC File Offset: 0x00B1B6FC
		public void Add(string name, object value, string settingId)
		{
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.SaveProperty(this.MetadataObject.CreateStruct(), new PropertyStruct(this.MetadataObject.Id, name, null, value, settingId));
			this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x1700A4A3 RID: 42147
		// (get) Token: 0x0602018B RID: 131467 RVA: 0x00B1D552 File Offset: 0x00B1B752
		private MetadataObject MetadataObject
		{
			get
			{
				return this.metadataObject;
			}
		}

		// Token: 0x0602018C RID: 131468 RVA: 0x00B1D55A File Offset: 0x00B1B75A
		private IList<Property> EnsureProperties(string settingId)
		{
			return this.EnsureProperties(settingId, false);
		}

		// Token: 0x0602018D RID: 131469 RVA: 0x00B1D564 File Offset: 0x00B1B764
		private IList<Property> EnsureProperties(string settingId, bool merged)
		{
			IList<Property> list = new List<Property>();
			PropertyStruct[] allProperties = this.MetadataObject.MetadataCatalog.ServiceApplicationProxy.GetAllProperties(this.MetadataObject.CreateStruct(), settingId, merged);
			foreach (PropertyStruct propertyStruct in allProperties)
			{
				list.Add(new Property(propertyStruct.Name, propertyStruct.GetValue(), this.metadataObject, propertyStruct.SettingId));
			}
			return list;
		}

		// Token: 0x0602018E RID: 131470 RVA: 0x00B1D5D7 File Offset: 0x00B1B7D7
		public void Clear()
		{
			this.Clear(null);
		}

		// Token: 0x0602018F RID: 131471 RVA: 0x00B1D5E0 File Offset: 0x00B1B7E0
		public void Remove(string name)
		{
			this.Remove(name, null);
		}

		// Token: 0x06020190 RID: 131472 RVA: 0x00B1D5EA File Offset: 0x00B1B7EA
		public void Add(string name, object value)
		{
			this.Add(name, value, null);
		}

		// Token: 0x06020191 RID: 131473 RVA: 0x00B1D5F5 File Offset: 0x00B1B7F5
		public IEnumerator<Property> GetEnumerator()
		{
			return this.GetEnumerator(null);
		}

		// Token: 0x0401A455 RID: 107605
		private MetadataObject metadataObject;
	}
}

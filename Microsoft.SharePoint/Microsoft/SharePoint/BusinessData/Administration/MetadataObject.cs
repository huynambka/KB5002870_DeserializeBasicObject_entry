using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A1 RID: 13729
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class MetadataObject
	{
		// Token: 0x0601FEE5 RID: 130789 RVA: 0x00B11D3C File Offset: 0x00B0FF3C
		protected MetadataObject(uint id, string name, bool isCached, int version, AdministrationMetadataCatalog metadataCatalog)
		{
			this.id = id;
			if (this.id == 0U)
			{
				throw new ArgumentOutOfRangeException("id");
			}
			this.version = version;
			this.Name = name;
			this.IsCached = isCached;
			this.metadataCatalog = metadataCatalog;
			this.propertyCollection = new PropertyCollection(this);
			this.localizedNameCollection = new LocalizedNameCollection(this);
		}

		// Token: 0x1700A3F9 RID: 41977
		// (get) Token: 0x0601FEE6 RID: 130790 RVA: 0x00B11D9F File Offset: 0x00B0FF9F
		public uint Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700A3FA RID: 41978
		// (get) Token: 0x0601FEE7 RID: 130791 RVA: 0x00B11DA7 File Offset: 0x00B0FFA7
		// (set) Token: 0x0601FEE8 RID: 130792 RVA: 0x00B11DB0 File Offset: 0x00B0FFB0
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "MetadataObject" }), "value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "MetadataObject" }), "value");
				}
				this.name = value;
			}
		}

		// Token: 0x1700A3FB RID: 41979
		// (get) Token: 0x0601FEE9 RID: 130793 RVA: 0x00B11E50 File Offset: 0x00B10050
		// (set) Token: 0x0601FEEA RID: 130794 RVA: 0x00B11EB0 File Offset: 0x00B100B0
		public string DefaultDisplayName
		{
			get
			{
				foreach (LocalizedName localizedName in this.localizedNameCollection)
				{
					if (localizedName.Lcid == 0U)
					{
						return localizedName.Value;
					}
				}
				return this.Name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "MetadataObject" }), "value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "MetadataObject" }), "value");
				}
				this.localizedNameCollection.Add(0U, value);
			}
		}

		// Token: 0x1700A3FC RID: 41980
		// (get) Token: 0x0601FEEB RID: 130795 RVA: 0x00B11F58 File Offset: 0x00B10158
		// (set) Token: 0x0601FEEC RID: 130796 RVA: 0x00B12044 File Offset: 0x00B10244
		public string LocalizedDisplayName
		{
			get
			{
				if (Thread.CurrentThread.CurrentUICulture == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture"), new object[0]));
				}
				uint num = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
				foreach (LocalizedName localizedName in this.localizedNameCollection)
				{
					if (localizedName.Lcid == num)
					{
						return localizedName.Value;
					}
				}
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_LocNameMissing"), new object[] { num, this.Name, this.Id }));
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "MetadataObject" }), "value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "MetadataObject" }), "value");
				}
				if (Thread.CurrentThread.CurrentUICulture == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture"), new object[0]));
				}
				uint num = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
				this.localizedNameCollection.Add(num, value);
			}
		}

		// Token: 0x1700A3FD RID: 41981
		// (get) Token: 0x0601FEED RID: 130797 RVA: 0x00B1212F File Offset: 0x00B1032F
		public LocalizedNameCollection LocalizedDisplayNames
		{
			get
			{
				return this.localizedNameCollection;
			}
		}

		// Token: 0x1700A3FE RID: 41982
		// (get) Token: 0x0601FEEE RID: 130798 RVA: 0x00B12137 File Offset: 0x00B10337
		// (set) Token: 0x0601FEEF RID: 130799 RVA: 0x00B1213F File Offset: 0x00B1033F
		public bool IsCached
		{
			get
			{
				return this.isCached;
			}
			set
			{
				this.isCached = value;
			}
		}

		// Token: 0x1700A3FF RID: 41983
		// (get) Token: 0x0601FEF0 RID: 130800 RVA: 0x00B12148 File Offset: 0x00B10348
		internal int ObjectVersion
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700A400 RID: 41984
		// (get) Token: 0x0601FEF1 RID: 130801 RVA: 0x00B12150 File Offset: 0x00B10350
		internal virtual AdministrationMetadataCatalog MetadataCatalog
		{
			get
			{
				return this.metadataCatalog;
			}
		}

		// Token: 0x1700A401 RID: 41985
		// (get) Token: 0x0601FEF2 RID: 130802 RVA: 0x00B12158 File Offset: 0x00B10358
		public PropertyCollection Properties
		{
			get
			{
				return this.propertyCollection;
			}
		}

		// Token: 0x0601FEF3 RID: 130803 RVA: 0x00B12160 File Offset: 0x00B10360
		public bool ContainsLocalizedDisplayName()
		{
			uint num = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
			foreach (LocalizedName localizedName in this.localizedNameCollection)
			{
				if (localizedName.Lcid == num)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601FEF4 RID: 130804 RVA: 0x00B121CC File Offset: 0x00B103CC
		public virtual void Read()
		{
		}

		// Token: 0x0601FEF5 RID: 130805 RVA: 0x00B121D0 File Offset: 0x00B103D0
		public virtual void Update()
		{
			MetadataObjectStruct metadataObjectStruct = this.CreateStruct();
			metadataObjectStruct = this.MetadataCatalog.ServiceApplicationProxy.Update(metadataObjectStruct);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			this.ReadCommon(metadataObjectStruct);
		}

		// Token: 0x0601FEF6 RID: 130806 RVA: 0x00B1220D File Offset: 0x00B1040D
		public virtual void Delete()
		{
			this.MetadataCatalog.ServiceApplicationProxy.Delete(this.CreateStruct());
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x0601FEF7 RID: 130807 RVA: 0x00B12235 File Offset: 0x00B10435
		protected virtual void ReadCommon(MetadataObjectStruct metadataObjectStruct)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			this.Name = metadataObjectStruct.Name;
			this.IsCached = metadataObjectStruct.IsCached;
			this.version = metadataObjectStruct.ObjectVersion;
		}

		// Token: 0x0601FEF8 RID: 130808 RVA: 0x00B12269 File Offset: 0x00B10469
		public virtual string WriteXml(PackageContents packageContents)
		{
			return this.WriteXml(packageContents, null);
		}

		// Token: 0x0601FEF9 RID: 130809 RVA: 0x00B12273 File Offset: 0x00B10473
		public virtual string WriteXml(PackageContents packageContents, string settingId)
		{
			return this.MetadataCatalog.ServiceApplicationProxy.WriteXml(this.CreateStruct(), packageContents, settingId);
		}

		// Token: 0x0601FEFA RID: 130810 RVA: 0x00B1228D File Offset: 0x00B1048D
		public string WriteSlicedXml(PackageContents contents)
		{
			return this.MetadataCatalog.ServiceApplicationProxy.WriteSlicedXml(this.CreateStruct(), contents);
		}

		// Token: 0x0601FEFB RID: 130811
		internal abstract MetadataObjectStruct CreateStruct();

		// Token: 0x0401A384 RID: 107396
		private PropertyCollection propertyCollection;

		// Token: 0x0401A385 RID: 107397
		private LocalizedNameCollection localizedNameCollection;

		// Token: 0x0401A386 RID: 107398
		private uint id;

		// Token: 0x0401A387 RID: 107399
		private string name;

		// Token: 0x0401A388 RID: 107400
		private bool isCached;

		// Token: 0x0401A389 RID: 107401
		private int version;

		// Token: 0x0401A38A RID: 107402
		private AdministrationMetadataCatalog metadataCatalog;
	}
}

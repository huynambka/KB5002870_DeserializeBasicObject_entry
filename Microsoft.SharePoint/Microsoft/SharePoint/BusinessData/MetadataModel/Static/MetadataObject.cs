using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x0200383F RID: 14399
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class MetadataObject : IMetadataObject, IMetadataStruct
	{
		// Token: 0x06021322 RID: 135970 RVA: 0x00B842DD File Offset: 0x00B824DD
		internal MetadataObject(DatabaseBackedMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			this.Initialize();
			this.databaseBackedMetadataCatalog = metadataCatalog;
		}

		// Token: 0x1700A809 RID: 43017
		// (get) Token: 0x06021323 RID: 135971 RVA: 0x00B84300 File Offset: 0x00B82500
		protected MaterializerFactory MaterializerFactory
		{
			get
			{
				return this.databaseBackedMetadataCatalog.MaterializerFactory;
			}
		}

		// Token: 0x1700A80A RID: 43018
		// (get) Token: 0x06021324 RID: 135972 RVA: 0x00B8430D File Offset: 0x00B8250D
		internal DatabaseBackedMetadataCatalog MetadataCatalog
		{
			get
			{
				return this.databaseBackedMetadataCatalog;
			}
		}

		// Token: 0x1700A80B RID: 43019
		// (get) Token: 0x06021325 RID: 135973 RVA: 0x00B84315 File Offset: 0x00B82515
		public long Id
		{
			get
			{
				return (long)((ulong)this.id);
			}
		}

		// Token: 0x1700A80C RID: 43020
		// (get) Token: 0x06021326 RID: 135974 RVA: 0x00B8431E File Offset: 0x00B8251E
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700A80D RID: 43021
		// (get) Token: 0x06021327 RID: 135975 RVA: 0x00B84326 File Offset: 0x00B82526
		public bool IsCached
		{
			get
			{
				return this.isCached;
			}
		}

		// Token: 0x06021328 RID: 135976 RVA: 0x00B84330 File Offset: 0x00B82530
		public virtual INamedPropertyDictionary GetProperties()
		{
			IPropertyMaterializer propertyMaterializer = this.MaterializerFactory.CreatePropertyMaterializer();
			if (this.properties == null || this.propertyCacheInvalidationStamp != propertyMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot)
				{
					if (this.properties == null || this.propertyCacheInvalidationStamp != propertyMaterializer.RelationshipCacheInvalidationStamp)
					{
						this.properties = propertyMaterializer.GetPropertiesForObject((uint)this.Id);
						this.propertyCacheInvalidationStamp = propertyMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			return this.properties;
		}

		// Token: 0x06021329 RID: 135977 RVA: 0x00B843C8 File Offset: 0x00B825C8
		public virtual string GetDefaultDisplayName()
		{
			ILocalizedNameDictionary localizedNames = this.GetLocalizedNames();
			if (localizedNames.ContainsKey(0))
			{
				return localizedNames[0];
			}
			return this.Name;
		}

		// Token: 0x0602132A RID: 135978 RVA: 0x00B843F4 File Offset: 0x00B825F4
		public virtual bool ContainsLocalizedDisplayName()
		{
			if (Thread.CurrentThread.CurrentUICulture == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture"), new object[0]));
			}
			ILocalizedNameDictionary localizedNames = this.GetLocalizedNames();
			int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
			return localizedNames.ContainsKey(lcid);
		}

		// Token: 0x0602132B RID: 135979 RVA: 0x00B84450 File Offset: 0x00B82650
		public virtual string GetLocalizedDisplayName()
		{
			if (Thread.CurrentThread.CurrentUICulture == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture"), new object[0]));
			}
			ILocalizedNameDictionary localizedNames = this.GetLocalizedNames();
			int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
			if (localizedNames.ContainsKey(lcid))
			{
				return localizedNames[Thread.CurrentThread.CurrentUICulture.LCID];
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MetadataObject_cs0"), new object[] { this.Name, this.Id, lcid }), this, "LocalizedNames", ExceptionHelper.Instance);
		}

		// Token: 0x0602132C RID: 135980 RVA: 0x00B8451C File Offset: 0x00B8271C
		public virtual ILocalizedNameDictionary GetLocalizedNames()
		{
			ILocalizedNameMaterializer localizedNameMaterializer = this.MaterializerFactory.CreateLocalizedNameMaterializer();
			if (this.localizedNameLcidDictionary == null)
			{
				lock (this.syncRoot)
				{
					if (this.localizedNameLcidDictionary == null)
					{
						this.localizedNameLcidDictionary = localizedNameMaterializer.GetLocalizedNamesForObject((uint)this.Id);
					}
				}
			}
			return this.localizedNameLcidDictionary;
		}

		// Token: 0x0602132D RID: 135981 RVA: 0x00B8458C File Offset: 0x00B8278C
		protected void Initialize()
		{
			this.id = 0U;
			this.name = "";
			this.isCached = true;
			this.syncRoot = new object();
			this.properties = null;
			this.propertyCacheInvalidationStamp = 2147483647U;
			this.localizedNameLcidDictionary = null;
		}

		// Token: 0x0401AE91 RID: 110225
		internal const int NameFieldMaxLength = 250;

		// Token: 0x0401AE92 RID: 110226
		internal const string IdFieldName = "id";

		// Token: 0x0401AE93 RID: 110227
		internal const string NameFieldName = "name";

		// Token: 0x0401AE94 RID: 110228
		internal const string IsCachedFieldName = "isCached";

		// Token: 0x0401AE95 RID: 110229
		internal const string MetadataCatalogFieldName = "databaseBackedMetadataCatalog";

		// Token: 0x0401AE96 RID: 110230
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private uint id;

		// Token: 0x0401AE97 RID: 110231
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private string name;

		// Token: 0x0401AE98 RID: 110232
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private bool isCached;

		// Token: 0x0401AE99 RID: 110233
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog;

		// Token: 0x0401AE9A RID: 110234
		private object syncRoot;

		// Token: 0x0401AE9B RID: 110235
		private INamedPropertyDictionary properties;

		// Token: 0x0401AE9C RID: 110236
		private uint propertyCacheInvalidationStamp;

		// Token: 0x0401AE9D RID: 110237
		private ILocalizedNameDictionary localizedNameLcidDictionary;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035BA RID: 13754
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AdministrationMetadataCatalog : IndividuallySecurableMetadataObject
	{
		// Token: 0x0601FF7B RID: 130939 RVA: 0x00B143C1 File Offset: 0x00B125C1
		private AdministrationMetadataCatalog()
			: base(1U, "testonly", true, 0, null)
		{
		}

		// Token: 0x0601FF7C RID: 130940 RVA: 0x00B143D2 File Offset: 0x00B125D2
		internal AdministrationMetadataCatalog(uint applicationRegistryId, Guid partitionId, BdcServiceApplicationProxy proxy)
			: base(applicationRegistryId, "ApplicationRegistry", true, 0, null)
		{
			this.partitionId = partitionId;
			this.bdcServiceApplicationProxy = proxy;
		}

		// Token: 0x1700A421 RID: 42017
		// (get) Token: 0x0601FF7D RID: 130941 RVA: 0x00B143F1 File Offset: 0x00B125F1
		internal override AdministrationMetadataCatalog MetadataCatalog
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0601FF7E RID: 130942 RVA: 0x00B143F4 File Offset: 0x00B125F4
		public Entity GetEntity(string @namespace, string name)
		{
			return this.GetEntityVersion(@namespace, name, null);
		}

		// Token: 0x0601FF7F RID: 130943 RVA: 0x00B143FF File Offset: 0x00B125FF
		public Entity GetEntityVersion(string @namespace, string name, Version version)
		{
			return this.GetEntityVersion(@namespace, name, version, true);
		}

		// Token: 0x0601FF80 RID: 130944 RVA: 0x00B1440C File Offset: 0x00B1260C
		internal Entity GetEntityVersion(string @namespace, string name, Version version, bool throwIfNotFound)
		{
			if (@namespace == null)
			{
				throw new ArgumentNullException("namespace");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			EntityCollection entityCollection = new EntityCollection(@namespace, name, version, this);
			IEnumerator<Entity> enumerator = entityCollection.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
			if (throwIfNotFound)
			{
				ULS.SendTraceTag(2471644U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The requested Entity was not found. Entity Namespace = '{0}', Name = '{1}', Version = '{2}'.", new object[]
				{
					@namespace,
					name,
					(version != null) ? version.ToString() : string.Empty
				}));
				throw new MetadataObjectNotFoundException(typeof(Entity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNotFoundError"), new object[]
				{
					@namespace,
					name,
					(version != null) ? version.ToString() : string.Empty
				}));
			}
			return null;
		}

		// Token: 0x0601FF81 RID: 130945 RVA: 0x00B144FF File Offset: 0x00B126FF
		public EntityCollection GetEntities(string wildcardedNamespace, string wildcardedName, bool activeOnly)
		{
			if (wildcardedNamespace == null)
			{
				throw new ArgumentNullException("wildcardedNamespace");
			}
			if (wildcardedName == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			return new EntityCollection(wildcardedNamespace, wildcardedName, activeOnly, this.MetadataCatalog);
		}

		// Token: 0x0601FF82 RID: 130946 RVA: 0x00B1452C File Offset: 0x00B1272C
		public LobSystem GetLobSystem(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			LobSystemCollection lobSystemCollection = new LobSystemCollection(name, false, this);
			IEnumerator<LobSystem> enumerator = lobSystemCollection.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
			ULS.SendTraceTag(2471645U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The LobSystem '{0}' was not found.", new object[] { name }));
			throw new MetadataObjectNotFoundException(typeof(LobSystem), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemNotFoundError"), new object[] { name }));
		}

		// Token: 0x0601FF83 RID: 130947 RVA: 0x00B145CB File Offset: 0x00B127CB
		public LobSystemCollection GetLobSystems(string wildcardedName)
		{
			if (wildcardedName == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			return new LobSystemCollection(wildcardedName, true, this);
		}

		// Token: 0x0601FF84 RID: 130948 RVA: 0x00B145E3 File Offset: 0x00B127E3
		public Model GetModel(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return Model.CreateFrom(this.ServiceApplicationProxy.GetModelByName(name, this.MetadataCatalog.PartitionId), this.MetadataCatalog);
		}

		// Token: 0x0601FF85 RID: 130949 RVA: 0x00B14615 File Offset: 0x00B12815
		public ModelCollection GetModels(string wildcardedName)
		{
			if (wildcardedName == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			return new ModelCollection(wildcardedName, this.MetadataCatalog);
		}

		// Token: 0x0601FF86 RID: 130950 RVA: 0x00B14631 File Offset: 0x00B12831
		public double GetImportProgress(Guid jobId)
		{
			return this.ServiceApplicationProxy.GetImportProgress(jobId, this.PartitionId);
		}

		// Token: 0x1700A422 RID: 42018
		// (get) Token: 0x0601FF87 RID: 130951 RVA: 0x00B14645 File Offset: 0x00B12845
		internal Guid PartitionId
		{
			get
			{
				return this.partitionId;
			}
		}

		// Token: 0x0601FF88 RID: 130952 RVA: 0x00B1464D File Offset: 0x00B1284D
		public Model ImportPackage(string xml, out string[] errors, PackageContents packageContents)
		{
			return this.ImportPackage(xml, out errors, packageContents, null);
		}

		// Token: 0x0601FF89 RID: 130953 RVA: 0x00B14659 File Offset: 0x00B12859
		public Model ImportPackage(Stream stream, out string[] errors, Encoding encoding, PackageContents packageContents)
		{
			return this.ImportPackage(stream, out errors, encoding, packageContents, null);
		}

		// Token: 0x0601FF8A RID: 130954 RVA: 0x00B14668 File Offset: 0x00B12868
		public Model ImportPackage(Stream stream, out string[] errors, Encoding encoding, PackageContents packageContents, string settingId)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			string text = null;
			try
			{
				using (StreamReader streamReader = new StreamReader(stream, encoding))
				{
					text = streamReader.ReadToEnd();
				}
			}
			finally
			{
				stream.Close();
			}
			return this.ImportPackage(text, out errors, packageContents, settingId);
		}

		// Token: 0x0601FF8B RID: 130955 RVA: 0x00B146E0 File Offset: 0x00B128E0
		public Model ImportPackage(string xml, out string[] errors, PackageContents packageContents, string settingId)
		{
			return this.ImportPackage(xml, out errors, packageContents, settingId, false, Guid.NewGuid());
		}

		// Token: 0x0601FF8C RID: 130956 RVA: 0x00B146F4 File Offset: 0x00B128F4
		public Model ImportPackage(string xml, out string[] errors, PackageContents packageContents, string settingId, bool updateModel, Guid jobId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			Model model = Model.CreateFrom(this.MetadataCatalog.ServiceApplicationProxy.ImportPackage(xml, out errors, packageContents, (AdministrationMetadataCatalogStruct)this.CreateStruct(), settingId, updateModel, jobId), this.MetadataCatalog);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return model;
		}

		// Token: 0x0601FF8D RID: 130957 RVA: 0x00B14750 File Offset: 0x00B12950
		public string ExportPackage(string modelName, PackageContents packageContents)
		{
			return this.ExportPackage(modelName, packageContents, null);
		}

		// Token: 0x0601FF8E RID: 130958 RVA: 0x00B1475C File Offset: 0x00B1295C
		public string ExportPackage(string modelName, PackageContents packageContents, string settingId)
		{
			if (string.IsNullOrEmpty(modelName))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_ModelNameNull"), "modelName");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			ModelStruct modelByName = this.MetadataCatalog.ServiceApplicationProxy.GetModelByName(modelName, this.MetadataCatalog.PartitionId);
			return this.MetadataCatalog.ServiceApplicationProxy.ExportPackage(modelByName, packageContents, settingId);
		}

		// Token: 0x0601FF8F RID: 130959 RVA: 0x00B147E3 File Offset: 0x00B129E3
		public void ExportPackage(string modelName, Stream stream, Encoding encoding, PackageContents packageContents)
		{
			this.ExportPackage(modelName, stream, encoding, packageContents, null);
		}

		// Token: 0x0601FF90 RID: 130960 RVA: 0x00B147F4 File Offset: 0x00B129F4
		public void ExportPackage(string modelName, Stream stream, Encoding encoding, PackageContents packageContents, string settingId)
		{
			if (string.IsNullOrEmpty(modelName))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_ModelNameNull"), "modelName");
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			string text = this.ExportPackage(modelName, packageContents, settingId);
			StreamWriter streamWriter = new StreamWriter(stream, encoding);
			streamWriter.Write(text);
			streamWriter.Flush();
		}

		// Token: 0x0601FF91 RID: 130961 RVA: 0x00B14860 File Offset: 0x00B12A60
		internal static AdministrationMetadataCatalog Create(Guid partitionId, BdcServiceApplicationProxy bdcServiceApplicationProxy)
		{
			MetadataObjectStruct metadataObjectStruct = bdcServiceApplicationProxy.Create(new AdministrationMetadataCatalogStruct(0U, partitionId.ToString(), true, 0, partitionId), null);
			return new AdministrationMetadataCatalog(metadataObjectStruct.Id, partitionId, bdcServiceApplicationProxy);
		}

		// Token: 0x1700A423 RID: 42019
		// (get) Token: 0x0601FF92 RID: 130962 RVA: 0x00B14898 File Offset: 0x00B12A98
		internal BdcServiceApplicationProxy ServiceApplicationProxy
		{
			get
			{
				return this.bdcServiceApplicationProxy;
			}
		}

		// Token: 0x0601FF93 RID: 130963 RVA: 0x00B148A0 File Offset: 0x00B12AA0
		internal override MetadataObjectStruct CreateStruct()
		{
			return new AdministrationMetadataCatalogStruct(this);
		}

		// Token: 0x0601FF94 RID: 130964 RVA: 0x00B148A8 File Offset: 0x00B12AA8
		public override string WriteXml(PackageContents contents)
		{
			throw new NotSupportedException(Resources.ResourceManager.GetString("ApplicationRegistry_WriteXmlUnsupported"));
		}

		// Token: 0x0601FF95 RID: 130965 RVA: 0x00B148BE File Offset: 0x00B12ABE
		public override string WriteXml(PackageContents contents, string settingId)
		{
			throw new NotSupportedException(Resources.ResourceManager.GetString("ApplicationRegistry_WriteXmlUnsupported"));
		}

		// Token: 0x0401A3B2 RID: 107442
		private Guid partitionId;

		// Token: 0x0401A3B3 RID: 107443
		private BdcServiceApplicationProxy bdcServiceApplicationProxy;
	}
}

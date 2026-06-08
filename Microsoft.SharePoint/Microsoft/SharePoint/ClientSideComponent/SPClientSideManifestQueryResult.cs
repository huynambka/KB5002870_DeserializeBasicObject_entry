using System;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001067 RID: 4199
	[DataContract]
	internal class SPClientSideManifestQueryResult : SPManifestServerQueryResult
	{
		// Token: 0x0600AA09 RID: 43529 RVA: 0x00447ED7 File Offset: 0x004460D7
		internal SPClientSideManifestQueryResult()
		{
			this.ReturnIfCustomScriptDisabled = true;
			this.FeatureId = Guid.Empty;
		}

		// Token: 0x170033A5 RID: 13221
		// (get) Token: 0x0600AA0A RID: 43530 RVA: 0x00447EFC File Offset: 0x004460FC
		// (set) Token: 0x0600AA0B RID: 43531 RVA: 0x00447F04 File Offset: 0x00446104
		[DataMember(Name = "Id")]
		public override string Id
		{
			get
			{
				return base.Id;
			}
			set
			{
				Guid guid;
				if (Guid.TryParse(value, out guid))
				{
					base.Id = value;
					return;
				}
				throw new ArgumentException("The id is not a Guid", "value");
			}
		}

		// Token: 0x170033A6 RID: 13222
		// (get) Token: 0x0600AA0C RID: 43532 RVA: 0x00447F32 File Offset: 0x00446132
		// (set) Token: 0x0600AA0D RID: 43533 RVA: 0x00447F3F File Offset: 0x0044613F
		internal Guid IdGuid
		{
			get
			{
				return new Guid(this.Id);
			}
			set
			{
				this.Id = value.ToString();
			}
		}

		// Token: 0x170033A7 RID: 13223
		// (get) Token: 0x0600AA0E RID: 43534 RVA: 0x00447F54 File Offset: 0x00446154
		// (set) Token: 0x0600AA0F RID: 43535 RVA: 0x00447F5C File Offset: 0x0044615C
		[DataMember(Name = "ManifestVersion")]
		internal uint ManifestVersion { get; set; }

		// Token: 0x170033A8 RID: 13224
		// (get) Token: 0x0600AA10 RID: 43536 RVA: 0x00447F65 File Offset: 0x00446165
		// (set) Token: 0x0600AA11 RID: 43537 RVA: 0x00447F6D File Offset: 0x0044616D
		internal SPClientSideManifestType ManifestType
		{
			get
			{
				return this.manifestType;
			}
			set
			{
				this.manifestType = value;
				this.manifestTypeSet = true;
			}
		}

		// Token: 0x170033A9 RID: 13225
		// (get) Token: 0x0600AA12 RID: 43538 RVA: 0x00447F7D File Offset: 0x0044617D
		// (set) Token: 0x0600AA13 RID: 43539 RVA: 0x00447F9C File Offset: 0x0044619C
		[DataMember(Name = "ManifestType")]
		internal string ManifestTypeString
		{
			get
			{
				if (this.manifestTypeSet)
				{
					return this.manifestType.ToString();
				}
				return null;
			}
			set
			{
				SPClientSideManifestType spclientSideManifestType;
				if (Enum.TryParse<SPClientSideManifestType>(value, out spclientSideManifestType))
				{
					this.manifestType = spclientSideManifestType;
					this.manifestTypeSet = true;
					return;
				}
				this.manifestType = SPClientSideManifestType.Unknown;
				this.manifestTypeSet = false;
			}
		}

		// Token: 0x170033AA RID: 13226
		// (get) Token: 0x0600AA14 RID: 43540 RVA: 0x00447FD0 File Offset: 0x004461D0
		// (set) Token: 0x0600AA15 RID: 43541 RVA: 0x00447FD8 File Offset: 0x004461D8
		internal SPClientSideComponentType ComponentType
		{
			get
			{
				return this.componentType;
			}
			set
			{
				if (value != SPClientSideComponentType.Unknown)
				{
					this.componentType = value;
					this.componentTypeSet = true;
					return;
				}
				this.componentType = SPClientSideComponentType.Unknown;
				this.componentTypeSet = false;
			}
		}

		// Token: 0x170033AB RID: 13227
		// (get) Token: 0x0600AA16 RID: 43542 RVA: 0x00447FFA File Offset: 0x004461FA
		// (set) Token: 0x0600AA17 RID: 43543 RVA: 0x00448018 File Offset: 0x00446218
		[DataMember(Name = "ComponentType")]
		internal string ComponentTypeString
		{
			get
			{
				if (this.componentTypeSet)
				{
					return this.componentType.ToString();
				}
				return null;
			}
			set
			{
				SPClientSideComponentType spclientSideComponentType;
				if (Enum.TryParse<SPClientSideComponentType>(value, out spclientSideComponentType) && spclientSideComponentType != SPClientSideComponentType.Unknown)
				{
					this.componentType = spclientSideComponentType;
					this.componentTypeSet = true;
					return;
				}
				this.componentType = SPClientSideComponentType.Unknown;
				this.componentTypeSet = false;
			}
		}

		// Token: 0x170033AC RID: 13228
		// (get) Token: 0x0600AA18 RID: 43544 RVA: 0x0044804F File Offset: 0x0044624F
		// (set) Token: 0x0600AA19 RID: 43545 RVA: 0x00448058 File Offset: 0x00446258
		[DataMember(Name = "Manifest")]
		public override string Manifest
		{
			get
			{
				return this.manifestJson;
			}
			set
			{
				if (this.ManifestVersion == 0U)
				{
					this.ManifestVersion = 2U;
				}
				if (this.ManifestType == SPClientSideManifestType.Unknown)
				{
					this.ManifestType = SPClientSideManifestType.Component;
				}
				IClientSideComponentManifestDeserializer clientSideComponentManifestDeserializer;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
				{
					clientSideComponentManifestDeserializer = RacerUtility.Instantiate<IClientSideComponentManifestDeserializer>("SPClientSideComponentManifestDeserializer", "SPClientSideComponentQueryResult.Manifest_get");
				}
				else
				{
					clientSideComponentManifestDeserializer = new SPClientSideComponentManifestDeserializer();
				}
				if (this.ManifestType == SPClientSideManifestType.Container)
				{
					this.manifestContainer = clientSideComponentManifestDeserializer.DeserializeContainer(value, this.ComponentType, this.ManifestVersion);
				}
				else
				{
					this.manifestObject = clientSideComponentManifestDeserializer.DeserializeComponent(value, this.ComponentType, this.ManifestVersion);
				}
				this.manifestJson = value;
			}
		}

		// Token: 0x0600AA1A RID: 43546 RVA: 0x004480F0 File Offset: 0x004462F0
		internal SPClientSideComponentManifest GetComponentManifest(Version version)
		{
			SPClientSideComponentManifest spclientSideComponentManifest;
			if (this.manifestObject != null)
			{
				ULS.SendTraceTag(25228834U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPClientSideManifestQueryResult.GetComponentManifest] Get manifest from a component manifest. Id: |0, version: |1", new object[] { this.Id, version });
				spclientSideComponentManifest = this.GetManifestFromComponentManifest(this.manifestObject, version);
			}
			else
			{
				if (this.manifestContainer == null)
				{
					ULS.SendTraceTag(25228864U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideManifestQueryResult.GetComponentManifest] Could not get component manifest. Id: |0, version: |1", new object[] { this.Id, version });
					throw new InvalidOperationException("The QueryResult hasn't been initialized with manifests");
				}
				ULS.SendTraceTag(25228835U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPClientSideManifestQueryResult.GetComponentManifest] Get manifest from a multi-version manifest. Id: |0, version: |1", new object[] { this.Id, version });
				spclientSideComponentManifest = this.GetManifestFromMultiVersionManifest(this.manifestContainer, version);
			}
			return spclientSideComponentManifest.DeepCopy();
		}

		// Token: 0x0600AA1B RID: 43547 RVA: 0x004481C0 File Offset: 0x004463C0
		internal SPClientSideComponentQueryResult GetComponentQueryResult(Version version)
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = new SPClientSideComponentQueryResult();
			spclientSideComponentQueryResult.Id = this.Id;
			spclientSideComponentQueryResult.ManifestVersion = this.ManifestVersion;
			spclientSideComponentQueryResult.ManifestType = SPClientSideManifestType.Component;
			spclientSideComponentQueryResult.ComponentType = this.ComponentType;
			spclientSideComponentQueryResult.ManifestObject = this.GetComponentManifest(version);
			spclientSideComponentQueryResult.Version = new Version(spclientSideComponentQueryResult.ManifestObject.Version);
			spclientSideComponentQueryResult.Name = this.Name;
			spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.Success;
			spclientSideComponentQueryResult.FeatureId = this.FeatureId;
			return spclientSideComponentQueryResult;
		}

		// Token: 0x0600AA1C RID: 43548 RVA: 0x00448241 File Offset: 0x00446441
		private SPClientSideComponentManifest GetManifestFromComponentManifest(SPClientSideComponentManifest manifest, Version version)
		{
			if (version != null && !VersionUtility.Satisfies(version, new Version(manifest.Version)))
			{
				throw new ArgumentException("Version is not valid", "version");
			}
			return manifest;
		}

		// Token: 0x0600AA1D RID: 43549 RVA: 0x00448270 File Offset: 0x00446470
		private SPClientSideComponentManifest GetManifestFromMultiVersionManifest(SPClientSideMultiVersionManifest manifestContainer, Version version)
		{
			if (manifestContainer.ComponentType != SPClientSideComponentType.Library)
			{
				throw new InvalidOperationException("Multi-version manifests are only allowed for libraries");
			}
			SPClientSideMultiVersionManifest<SPClientSideLibraryManifest> spclientSideMultiVersionManifest = manifestContainer as SPClientSideMultiVersionManifest<SPClientSideLibraryManifest>;
			if (!(version == null))
			{
				foreach (string text in spclientSideMultiVersionManifest.Versions.Keys)
				{
					if (VersionUtility.Satisfies(version, new Version(text)))
					{
						return spclientSideMultiVersionManifest.Versions[text];
					}
				}
				throw new ArgumentException("Manifest not found for the specified version", "version");
			}
			if (spclientSideMultiVersionManifest.Versions.Count == 1)
			{
				ULS.SendTraceTag(25228865U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPClientSideManifestQueryResult.GetManifestFromMultiVersionManifest] Getting a manifest without specifing version. Id: |0", new object[] { this.Id });
				return spclientSideMultiVersionManifest.Versions.Values.First<SPClientSideLibraryManifest>();
			}
			throw new ArgumentException("Multiple manifests found. Version must be defined", "version");
		}

		// Token: 0x170033AD RID: 13229
		// (get) Token: 0x0600AA1E RID: 43550 RVA: 0x0044836C File Offset: 0x0044656C
		// (set) Token: 0x0600AA1F RID: 43551 RVA: 0x00448374 File Offset: 0x00446574
		[DataMember(Name = "Name")]
		internal string Name { get; set; }

		// Token: 0x170033AE RID: 13230
		// (get) Token: 0x0600AA20 RID: 43552 RVA: 0x0044837D File Offset: 0x0044657D
		// (set) Token: 0x0600AA21 RID: 43553 RVA: 0x00448385 File Offset: 0x00446585
		public override SPClientSideQueryStatus Status { get; set; }

		// Token: 0x170033AF RID: 13231
		// (get) Token: 0x0600AA22 RID: 43554 RVA: 0x0044838E File Offset: 0x0044658E
		// (set) Token: 0x0600AA23 RID: 43555 RVA: 0x00448396 File Offset: 0x00446596
		internal bool ReturnIfCustomScriptDisabled { get; set; }

		// Token: 0x170033B0 RID: 13232
		// (get) Token: 0x0600AA24 RID: 43556 RVA: 0x0044839F File Offset: 0x0044659F
		// (set) Token: 0x0600AA25 RID: 43557 RVA: 0x004483A7 File Offset: 0x004465A7
		[DataMember(Name = "featureId")]
		internal Guid FeatureId { get; set; }

		// Token: 0x04006185 RID: 24965
		internal const string ManifestVersionMethodName = "ManifestVersion";

		// Token: 0x04006186 RID: 24966
		internal const string ManifestTypeMethodName = "ManifestType";

		// Token: 0x04006187 RID: 24967
		internal const string ComponentTypeMethodName = "ComponentType";

		// Token: 0x04006188 RID: 24968
		internal const string NameMethodName = "Name";

		// Token: 0x04006189 RID: 24969
		internal static Guid EmptyManifestKillSwitch = new Guid("{F86B0121-0D22-46B0-B1E4-8770F40F9FF4}");

		// Token: 0x0400618A RID: 24970
		internal static Guid NullManifestKillSwitch = new Guid("{C1C0DF50-96DC-445B-9F3B-4A0DFA1A7101}");

		// Token: 0x0400618B RID: 24971
		private SPClientSideManifestType manifestType;

		// Token: 0x0400618C RID: 24972
		private bool manifestTypeSet;

		// Token: 0x0400618D RID: 24973
		private SPClientSideComponentType componentType;

		// Token: 0x0400618E RID: 24974
		private bool componentTypeSet;

		// Token: 0x0400618F RID: 24975
		private string manifestJson = string.Empty;

		// Token: 0x04006190 RID: 24976
		private SPClientSideComponentManifest manifestObject;

		// Token: 0x04006191 RID: 24977
		private SPClientSideMultiVersionManifest manifestContainer;
	}
}

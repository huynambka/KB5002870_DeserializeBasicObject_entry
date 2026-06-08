using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001063 RID: 4195
	[DataContract]
	[ClientCallableType(ServerTypeId = "AAB91EFE-8E87-4B0F-8DCB-51F556F9AC01", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
	public class SPClientSideComponentQueryResult : SPManifestServerQueryResult
	{
		// Token: 0x0600A9DE RID: 43486 RVA: 0x00447A52 File Offset: 0x00445C52
		public SPClientSideComponentQueryResult()
		{
			this.ReturnIfCustomScriptDisabled = true;
			this.SkipFeatureDeployment = false;
			this.PreviouslySetSkipFeatureDeployment = false;
			this.FeatureId = Guid.Empty;
		}

		// Token: 0x0600A9DF RID: 43487 RVA: 0x00447A88 File Offset: 0x00445C88
		[Obsolete("Not needed when using SPClientSideManifestQueryResult")]
		internal SPClientSideComponentQueryResult DeepCopy()
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = new SPClientSideComponentQueryResult();
			spclientSideComponentQueryResult.ReturnIfCustomScriptDisabled = this.ReturnIfCustomScriptDisabled;
			spclientSideComponentQueryResult.FeatureId = this.FeatureId;
			spclientSideComponentQueryResult.Id = this.Id;
			spclientSideComponentQueryResult.ManifestType = this.ManifestType;
			spclientSideComponentQueryResult.ComponentType = this.ComponentType;
			spclientSideComponentQueryResult.Status = this.Status;
			spclientSideComponentQueryResult.Name = this.Name;
			spclientSideComponentQueryResult.Key = base.Key;
			spclientSideComponentQueryResult.SkipFeatureDeployment = this.SkipFeatureDeployment;
			spclientSideComponentQueryResult.PreviouslySetSkipFeatureDeployment = this.PreviouslySetSkipFeatureDeployment;
			if (!SPKillSwitch.IsActivated(SPClientSideComponentQueryResult.WEXFixManifestQueryResultVersionOnPrem, "10/30/2017", "WEXFixManifestQueryResultVersionOnPrem") && this.Version != null)
			{
				spclientSideComponentQueryResult.Version = (Version)this.Version.Clone();
			}
			if (base.Cdns != null)
			{
				List<string> list = new List<string>();
				foreach (string text in base.Cdns)
				{
					list.Add(text);
				}
				spclientSideComponentQueryResult.Cdns = list;
			}
			spclientSideComponentQueryResult.manifestJson = this.manifestJson;
			if (this.manifestObject != null)
			{
				spclientSideComponentQueryResult.manifestObject = this.manifestObject.DeepCopy();
			}
			else
			{
				spclientSideComponentQueryResult.manifestObject = null;
			}
			return spclientSideComponentQueryResult;
		}

		// Token: 0x17003392 RID: 13202
		// (get) Token: 0x0600A9E0 RID: 43488 RVA: 0x00447BD4 File Offset: 0x00445DD4
		// (set) Token: 0x0600A9E1 RID: 43489 RVA: 0x00447BDC File Offset: 0x00445DDC
		[ClientCallable]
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

		// Token: 0x17003393 RID: 13203
		// (get) Token: 0x0600A9E2 RID: 43490 RVA: 0x00447C0A File Offset: 0x00445E0A
		// (set) Token: 0x0600A9E3 RID: 43491 RVA: 0x00447C17 File Offset: 0x00445E17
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

		// Token: 0x17003394 RID: 13204
		// (get) Token: 0x0600A9E4 RID: 43492 RVA: 0x00447C2C File Offset: 0x00445E2C
		// (set) Token: 0x0600A9E5 RID: 43493 RVA: 0x00447C34 File Offset: 0x00445E34
		internal Version Version { get; set; }

		// Token: 0x17003395 RID: 13205
		// (get) Token: 0x0600A9E6 RID: 43494 RVA: 0x00447C3D File Offset: 0x00445E3D
		// (set) Token: 0x0600A9E7 RID: 43495 RVA: 0x00447C45 File Offset: 0x00445E45
		[DataMember(Name = "ManifestVersion")]
		public uint ManifestVersion { get; set; }

		// Token: 0x17003396 RID: 13206
		// (get) Token: 0x0600A9E8 RID: 43496 RVA: 0x00447C4E File Offset: 0x00445E4E
		// (set) Token: 0x0600A9E9 RID: 43497 RVA: 0x00447C56 File Offset: 0x00445E56
		[Obsolete("Use SPClientSideManifestQueryResult instead")]
		[ClientCallable]
		public SPClientSideManifestType ManifestType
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

		// Token: 0x17003397 RID: 13207
		// (get) Token: 0x0600A9EA RID: 43498 RVA: 0x00447C66 File Offset: 0x00445E66
		// (set) Token: 0x0600A9EB RID: 43499 RVA: 0x00447C84 File Offset: 0x00445E84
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

		// Token: 0x17003398 RID: 13208
		// (get) Token: 0x0600A9EC RID: 43500 RVA: 0x00447CB8 File Offset: 0x00445EB8
		// (set) Token: 0x0600A9ED RID: 43501 RVA: 0x00447CC0 File Offset: 0x00445EC0
		[ClientCallable]
		public SPClientSideComponentType ComponentType
		{
			get
			{
				return this.componentType;
			}
			set
			{
				this.componentType = value;
				this.componentTypeSet = true;
			}
		}

		// Token: 0x17003399 RID: 13209
		// (get) Token: 0x0600A9EE RID: 43502 RVA: 0x00447CD0 File Offset: 0x00445ED0
		// (set) Token: 0x0600A9EF RID: 43503 RVA: 0x00447CEC File Offset: 0x00445EEC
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
				if (Enum.TryParse<SPClientSideComponentType>(value, out spclientSideComponentType))
				{
					this.componentType = spclientSideComponentType;
					this.componentTypeSet = true;
					return;
				}
				this.componentType = SPClientSideComponentType.Unknown;
				this.componentTypeSet = false;
			}
		}

		// Token: 0x1700339A RID: 13210
		// (get) Token: 0x0600A9F0 RID: 43504 RVA: 0x00447D20 File Offset: 0x00445F20
		// (set) Token: 0x0600A9F1 RID: 43505 RVA: 0x00447D28 File Offset: 0x00445F28
		[DataMember(Name = "Manifest")]
		[ClientCallable]
		public override string Manifest
		{
			get
			{
				return this.manifestJson;
			}
			set
			{
				if (this.ManifestVersion == 0U || this.ManifestType == SPClientSideManifestType.Unknown)
				{
					this.ManifestVersion = 2U;
					this.ManifestType = SPClientSideManifestType.Component;
				}
				if (string.IsNullOrEmpty(value))
				{
					this.manifestObject = null;
				}
				else
				{
					IClientSideComponentManifestDeserializer clientSideComponentManifestDeserializer;
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
					{
						clientSideComponentManifestDeserializer = RacerUtility.Instantiate<IClientSideComponentManifestDeserializer>("SPClientSideComponentManifestDeserializer", "SPClientSideComponentQueryResult.Manifest_get");
					}
					else
					{
						clientSideComponentManifestDeserializer = new SPClientSideComponentManifestDeserializer();
					}
					if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
					{
						this.manifestObject = clientSideComponentManifestDeserializer.DeserializeComponent(value, this.ComponentType, this.ManifestVersion);
					}
					else
					{
						this.manifestObject = clientSideComponentManifestDeserializer.Deserialize(value, this.ComponentType, this.ManifestType, this.ManifestVersion);
					}
				}
				this.manifestJson = value;
			}
		}

		// Token: 0x1700339B RID: 13211
		// (get) Token: 0x0600A9F2 RID: 43506 RVA: 0x00447DE1 File Offset: 0x00445FE1
		// (set) Token: 0x0600A9F3 RID: 43507 RVA: 0x00447DE9 File Offset: 0x00445FE9
		internal SPClientSideComponentManifest ManifestObject
		{
			get
			{
				return this.manifestObject;
			}
			set
			{
				this.manifestJson = JsonConvert.SerializeObject(value);
				this.manifestObject = value;
			}
		}

		// Token: 0x1700339C RID: 13212
		// (get) Token: 0x0600A9F4 RID: 43508 RVA: 0x00447DFE File Offset: 0x00445FFE
		// (set) Token: 0x0600A9F5 RID: 43509 RVA: 0x00447E06 File Offset: 0x00446006
		[ClientCallable]
		[DataMember(Name = "Name")]
		public string Name { get; set; }

		// Token: 0x1700339D RID: 13213
		// (get) Token: 0x0600A9F6 RID: 43510 RVA: 0x00447E0F File Offset: 0x0044600F
		// (set) Token: 0x0600A9F7 RID: 43511 RVA: 0x00447E17 File Offset: 0x00446017
		[ClientCallable]
		public override SPClientSideQueryStatus Status { get; set; }

		// Token: 0x1700339E RID: 13214
		// (get) Token: 0x0600A9F8 RID: 43512 RVA: 0x00447E20 File Offset: 0x00446020
		// (set) Token: 0x0600A9F9 RID: 43513 RVA: 0x00447E28 File Offset: 0x00446028
		internal bool ReturnIfCustomScriptDisabled { get; set; }

		// Token: 0x1700339F RID: 13215
		// (get) Token: 0x0600A9FA RID: 43514 RVA: 0x00447E31 File Offset: 0x00446031
		// (set) Token: 0x0600A9FB RID: 43515 RVA: 0x00447E39 File Offset: 0x00446039
		[DataMember(Name = "featureId")]
		internal Guid FeatureId { get; set; }

		// Token: 0x170033A0 RID: 13216
		// (get) Token: 0x0600A9FC RID: 43516 RVA: 0x00447E42 File Offset: 0x00446042
		// (set) Token: 0x0600A9FD RID: 43517 RVA: 0x00447E4A File Offset: 0x0044604A
		internal string SolutionIdString { get; set; }

		// Token: 0x170033A1 RID: 13217
		// (get) Token: 0x0600A9FE RID: 43518 RVA: 0x00447E53 File Offset: 0x00446053
		// (set) Token: 0x0600A9FF RID: 43519 RVA: 0x00447E5B File Offset: 0x0044605B
		internal bool SkipFeatureDeployment { get; set; }

		// Token: 0x170033A2 RID: 13218
		// (get) Token: 0x0600AA00 RID: 43520 RVA: 0x00447E64 File Offset: 0x00446064
		// (set) Token: 0x0600AA01 RID: 43521 RVA: 0x00447E6C File Offset: 0x0044606C
		internal bool PreviouslySetSkipFeatureDeployment { get; set; }

		// Token: 0x0400616D RID: 24941
		internal const string ManifestVersionMethodName = "ManifestVersion";

		// Token: 0x0400616E RID: 24942
		internal const string ManifestTypeMethodName = "ManifestType";

		// Token: 0x0400616F RID: 24943
		internal const string ComponentTypeMethodName = "ComponentType";

		// Token: 0x04006170 RID: 24944
		internal const string NameMethodName = "Name";

		// Token: 0x04006171 RID: 24945
		internal static Guid WEXFixManifestQueryResultVersionOnPrem = new Guid("ABD3EA1A-F10D-4E5D-B965-A2E9A95E1A9A");

		// Token: 0x04006172 RID: 24946
		private SPClientSideManifestType manifestType;

		// Token: 0x04006173 RID: 24947
		private bool manifestTypeSet;

		// Token: 0x04006174 RID: 24948
		private SPClientSideComponentType componentType;

		// Token: 0x04006175 RID: 24949
		private bool componentTypeSet;

		// Token: 0x04006176 RID: 24950
		private string manifestJson = string.Empty;

		// Token: 0x04006177 RID: 24951
		private SPClientSideComponentManifest manifestObject;
	}
}

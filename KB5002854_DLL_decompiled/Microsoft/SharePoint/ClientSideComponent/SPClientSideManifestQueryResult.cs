using System;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPClientSideManifestQueryResult : SPManifestServerQueryResult
{
	internal const string ManifestVersionMethodName = "ManifestVersion";

	internal const string ManifestTypeMethodName = "ManifestType";

	internal const string ComponentTypeMethodName = "ComponentType";

	internal const string NameMethodName = "Name";

	internal static Guid EmptyManifestKillSwitch = new Guid("{F86B0121-0D22-46B0-B1E4-8770F40F9FF4}");

	internal static Guid NullManifestKillSwitch = new Guid("{C1C0DF50-96DC-445B-9F3B-4A0DFA1A7101}");

	private SPClientSideManifestType manifestType;

	private bool manifestTypeSet;

	private SPClientSideComponentType componentType;

	private bool componentTypeSet;

	private string manifestJson = string.Empty;

	private SPClientSideComponentManifest manifestObject;

	private SPClientSideMultiVersionManifest manifestContainer;

	[DataMember(Name = "Id")]
	public override string Id
	{
		get
		{
			return base.Id;
		}
		set
		{
			if (Guid.TryParse(value, out var _))
			{
				base.Id = value;
				return;
			}
			throw new ArgumentException("The id is not a Guid", "value");
		}
	}

	internal Guid IdGuid
	{
		get
		{
			return new Guid(Id);
		}
		set
		{
			Id = value.ToString();
		}
	}

	[DataMember(Name = "ManifestVersion")]
	internal uint ManifestVersion { get; set; }

	internal SPClientSideManifestType ManifestType
	{
		get
		{
			return manifestType;
		}
		set
		{
			manifestType = value;
			manifestTypeSet = true;
		}
	}

	[DataMember(Name = "ManifestType")]
	internal string ManifestTypeString
	{
		get
		{
			if (manifestTypeSet)
			{
				return manifestType.ToString();
			}
			return null;
		}
		set
		{
			if (Enum.TryParse<SPClientSideManifestType>(value, out var result))
			{
				manifestType = result;
				manifestTypeSet = true;
			}
			else
			{
				manifestType = SPClientSideManifestType.Unknown;
				manifestTypeSet = false;
			}
		}
	}

	internal SPClientSideComponentType ComponentType
	{
		get
		{
			return componentType;
		}
		set
		{
			if (value != SPClientSideComponentType.Unknown)
			{
				componentType = value;
				componentTypeSet = true;
			}
			else
			{
				componentType = SPClientSideComponentType.Unknown;
				componentTypeSet = false;
			}
		}
	}

	[DataMember(Name = "ComponentType")]
	internal string ComponentTypeString
	{
		get
		{
			if (componentTypeSet)
			{
				return componentType.ToString();
			}
			return null;
		}
		set
		{
			if (Enum.TryParse<SPClientSideComponentType>(value, out var result) && result != SPClientSideComponentType.Unknown)
			{
				componentType = result;
				componentTypeSet = true;
			}
			else
			{
				componentType = SPClientSideComponentType.Unknown;
				componentTypeSet = false;
			}
		}
	}

	[DataMember(Name = "Manifest")]
	public override string Manifest
	{
		get
		{
			return manifestJson;
		}
		set
		{
			if (ManifestVersion == 0)
			{
				ManifestVersion = 2u;
			}
			if (ManifestType == SPClientSideManifestType.Unknown)
			{
				ManifestType = SPClientSideManifestType.Component;
			}
			IClientSideComponentManifestDeserializer clientSideComponentManifestDeserializer = null;
			clientSideComponentManifestDeserializer = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentManifestDeserializer() : RacerUtility.Instantiate<IClientSideComponentManifestDeserializer>("SPClientSideComponentManifestDeserializer", "SPClientSideComponentQueryResult.Manifest_get"));
			if (ManifestType == SPClientSideManifestType.Container)
			{
				manifestContainer = clientSideComponentManifestDeserializer.DeserializeContainer(value, ComponentType, ManifestVersion);
			}
			else
			{
				manifestObject = clientSideComponentManifestDeserializer.DeserializeComponent(value, ComponentType, ManifestVersion);
			}
			manifestJson = value;
		}
	}

	[DataMember(Name = "Name")]
	internal string Name { get; set; }

	public override SPClientSideQueryStatus Status { get; set; }

	internal bool ReturnIfCustomScriptDisabled { get; set; }

	[DataMember(Name = "featureId")]
	internal Guid FeatureId { get; set; }

	internal SPClientSideManifestQueryResult()
	{
		ReturnIfCustomScriptDisabled = true;
		FeatureId = Guid.Empty;
	}

	internal SPClientSideComponentManifest GetComponentManifest(Version version)
	{
		SPClientSideComponentManifest sPClientSideComponentManifest;
		if (manifestObject != null)
		{
			ULS.SendTraceTag(25228834u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPClientSideManifestQueryResult.GetComponentManifest] Get manifest from a component manifest. Id: |0, version: |1", Id, version);
			sPClientSideComponentManifest = GetManifestFromComponentManifest(manifestObject, version);
		}
		else
		{
			if (manifestContainer == null)
			{
				ULS.SendTraceTag(25228864u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideManifestQueryResult.GetComponentManifest] Could not get component manifest. Id: |0, version: |1", Id, version);
				throw new InvalidOperationException("The QueryResult hasn't been initialized with manifests");
			}
			ULS.SendTraceTag(25228835u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPClientSideManifestQueryResult.GetComponentManifest] Get manifest from a multi-version manifest. Id: |0, version: |1", Id, version);
			sPClientSideComponentManifest = GetManifestFromMultiVersionManifest(manifestContainer, version);
		}
		return sPClientSideComponentManifest.DeepCopy();
	}

	internal SPClientSideComponentQueryResult GetComponentQueryResult(Version version)
	{
		SPClientSideComponentQueryResult sPClientSideComponentQueryResult = new SPClientSideComponentQueryResult();
		sPClientSideComponentQueryResult.Id = Id;
		sPClientSideComponentQueryResult.ManifestVersion = ManifestVersion;
		sPClientSideComponentQueryResult.ManifestType = SPClientSideManifestType.Component;
		sPClientSideComponentQueryResult.ComponentType = ComponentType;
		sPClientSideComponentQueryResult.ManifestObject = GetComponentManifest(version);
		sPClientSideComponentQueryResult.Version = new Version(sPClientSideComponentQueryResult.ManifestObject.Version);
		sPClientSideComponentQueryResult.Name = Name;
		sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.Success;
		sPClientSideComponentQueryResult.FeatureId = FeatureId;
		return sPClientSideComponentQueryResult;
	}

	private SPClientSideComponentManifest GetManifestFromComponentManifest(SPClientSideComponentManifest manifest, Version version)
	{
		if (version != null && !VersionUtility.Satisfies(version, new Version(manifest.Version)))
		{
			throw new ArgumentException("Version is not valid", "version");
		}
		return manifest;
	}

	private SPClientSideComponentManifest GetManifestFromMultiVersionManifest(SPClientSideMultiVersionManifest manifestContainer, Version version)
	{
		if (manifestContainer.ComponentType != SPClientSideComponentType.Library)
		{
			throw new InvalidOperationException("Multi-version manifests are only allowed for libraries");
		}
		SPClientSideMultiVersionManifest<SPClientSideLibraryManifest> sPClientSideMultiVersionManifest = manifestContainer as SPClientSideMultiVersionManifest<SPClientSideLibraryManifest>;
		if (version == null)
		{
			if (sPClientSideMultiVersionManifest.Versions.Count == 1)
			{
				ULS.SendTraceTag(25228865u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPClientSideManifestQueryResult.GetManifestFromMultiVersionManifest] Getting a manifest without specifing version. Id: |0", Id);
				return sPClientSideMultiVersionManifest.Versions.Values.First();
			}
			throw new ArgumentException("Multiple manifests found. Version must be defined", "version");
		}
		foreach (string key in sPClientSideMultiVersionManifest.Versions.Keys)
		{
			if (VersionUtility.Satisfies(version, new Version(key)))
			{
				return sPClientSideMultiVersionManifest.Versions[key];
			}
		}
		throw new ArgumentException("Manifest not found for the specified version", "version");
	}
}

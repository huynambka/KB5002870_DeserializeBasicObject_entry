using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

[ClientCallableType(ServerTypeId = "AAB91EFE-8E87-4B0F-8DCB-51F556F9AC01", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
[DataContract]
public class SPClientSideComponentQueryResult : SPManifestServerQueryResult
{
	internal const string ManifestVersionMethodName = "ManifestVersion";

	internal const string ManifestTypeMethodName = "ManifestType";

	internal const string ComponentTypeMethodName = "ComponentType";

	internal const string NameMethodName = "Name";

	internal static Guid WEXFixManifestQueryResultVersionOnPrem = new Guid("ABD3EA1A-F10D-4E5D-B965-A2E9A95E1A9A");

	private SPClientSideManifestType manifestType;

	private bool manifestTypeSet;

	private SPClientSideComponentType componentType;

	private bool componentTypeSet;

	private string manifestJson = string.Empty;

	private SPClientSideComponentManifest manifestObject;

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

	internal Version Version { get; set; }

	[DataMember(Name = "ManifestVersion")]
	public uint ManifestVersion { get; set; }

	[ClientCallable]
	[Obsolete("Use SPClientSideManifestQueryResult instead")]
	public SPClientSideManifestType ManifestType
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

	[ClientCallable]
	public SPClientSideComponentType ComponentType
	{
		get
		{
			return componentType;
		}
		set
		{
			componentType = value;
			componentTypeSet = true;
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
			if (Enum.TryParse<SPClientSideComponentType>(value, out var result))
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

	[ClientCallable]
	[DataMember(Name = "Manifest")]
	public override string Manifest
	{
		get
		{
			return manifestJson;
		}
		set
		{
			if (ManifestVersion == 0 || ManifestType == SPClientSideManifestType.Unknown)
			{
				ManifestVersion = 2u;
				ManifestType = SPClientSideManifestType.Component;
			}
			if (string.IsNullOrEmpty(value))
			{
				manifestObject = null;
			}
			else
			{
				IClientSideComponentManifestDeserializer clientSideComponentManifestDeserializer = null;
				clientSideComponentManifestDeserializer = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentManifestDeserializer() : RacerUtility.Instantiate<IClientSideComponentManifestDeserializer>("SPClientSideComponentManifestDeserializer", "SPClientSideComponentQueryResult.Manifest_get"));
				if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
				{
					manifestObject = clientSideComponentManifestDeserializer.DeserializeComponent(value, ComponentType, ManifestVersion);
				}
				else
				{
					manifestObject = clientSideComponentManifestDeserializer.Deserialize(value, ComponentType, ManifestType, ManifestVersion);
				}
			}
			manifestJson = value;
		}
	}

	internal SPClientSideComponentManifest ManifestObject
	{
		get
		{
			return manifestObject;
		}
		set
		{
			manifestJson = JsonConvert.SerializeObject((object)value);
			manifestObject = value;
		}
	}

	[ClientCallable]
	[DataMember(Name = "Name")]
	public string Name { get; set; }

	[ClientCallable]
	public override SPClientSideQueryStatus Status { get; set; }

	internal bool ReturnIfCustomScriptDisabled { get; set; }

	[DataMember(Name = "featureId")]
	internal Guid FeatureId { get; set; }

	internal string SolutionIdString { get; set; }

	internal bool SkipFeatureDeployment { get; set; }

	internal bool PreviouslySetSkipFeatureDeployment { get; set; }

	public SPClientSideComponentQueryResult()
	{
		ReturnIfCustomScriptDisabled = true;
		SkipFeatureDeployment = false;
		PreviouslySetSkipFeatureDeployment = false;
		FeatureId = Guid.Empty;
	}

	[Obsolete("Not needed when using SPClientSideManifestQueryResult")]
	internal SPClientSideComponentQueryResult DeepCopy()
	{
		SPClientSideComponentQueryResult sPClientSideComponentQueryResult = new SPClientSideComponentQueryResult();
		sPClientSideComponentQueryResult.ReturnIfCustomScriptDisabled = ReturnIfCustomScriptDisabled;
		sPClientSideComponentQueryResult.FeatureId = FeatureId;
		sPClientSideComponentQueryResult.Id = Id;
		sPClientSideComponentQueryResult.ManifestType = ManifestType;
		sPClientSideComponentQueryResult.ComponentType = ComponentType;
		sPClientSideComponentQueryResult.Status = Status;
		sPClientSideComponentQueryResult.Name = Name;
		sPClientSideComponentQueryResult.Key = base.Key;
		sPClientSideComponentQueryResult.SkipFeatureDeployment = SkipFeatureDeployment;
		sPClientSideComponentQueryResult.PreviouslySetSkipFeatureDeployment = PreviouslySetSkipFeatureDeployment;
		if (!SPKillSwitch.IsActivated(WEXFixManifestQueryResultVersionOnPrem, "10/30/2017", "WEXFixManifestQueryResultVersionOnPrem") && Version != null)
		{
			sPClientSideComponentQueryResult.Version = (Version)Version.Clone();
		}
		if (base.Cdns != null)
		{
			List<string> list = new List<string>();
			foreach (string cdn in base.Cdns)
			{
				list.Add(cdn);
			}
			sPClientSideComponentQueryResult.Cdns = list;
		}
		sPClientSideComponentQueryResult.manifestJson = manifestJson;
		if (manifestObject != null)
		{
			sPClientSideComponentQueryResult.manifestObject = manifestObject.DeepCopy();
		}
		else
		{
			sPClientSideComponentQueryResult.manifestObject = null;
		}
		return sPClientSideComponentQueryResult;
	}
}

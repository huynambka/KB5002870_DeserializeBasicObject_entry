using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public abstract class SPClientSideManifestBase
{
	private SPClientSideComponentType componentType;

	private bool componentTypeSet;

	[DataMember(Name = "manifestVersion")]
	public uint ManifestVersion { get; set; }

	[DataMember(Name = "id")]
	public string Id { get; set; }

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

	[DataMember(Name = "componentType")]
	public string ComponentTypeString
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

	protected virtual void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
	{
		deepCopy.ManifestVersion = ManifestVersion;
		deepCopy.Id = Id;
		deepCopy.componentType = componentType;
		deepCopy.componentTypeSet = componentTypeSet;
	}
}

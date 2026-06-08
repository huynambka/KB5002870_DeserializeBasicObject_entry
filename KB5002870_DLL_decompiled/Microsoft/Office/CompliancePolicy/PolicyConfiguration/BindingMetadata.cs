using System;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

[Serializable]
public sealed class BindingMetadata
{
	private static readonly int latestVersion = 2;

	public string DisplayName { get; set; }

	public string Name { get; set; }

	public string ImmutableIdentity { get; set; }

	public PolicyBindingTypes Type { get; set; }

	public Workload Workload { get; set; }

	public int SchemaVersion { get; set; }

	public BindingMetadata()
	{
	}

	public BindingMetadata(string displayName, string name, string immutableIdentity)
		: this(displayName, name, immutableIdentity, PolicyBindingTypes.IndividualResource)
	{
	}

	public BindingMetadata(string displayName, string name, string immutableIdentity, PolicyBindingTypes type)
	{
		DisplayName = displayName;
		Name = name;
		ImmutableIdentity = immutableIdentity;
		Type = type;
		SchemaVersion = latestVersion;
	}

	public static BindingMetadata FromStorage(string storageValue)
	{
		ArgumentValidator.ThrowIfNullOrEmpty("storageValue", storageValue);
		return CommonUtility.StringToObject<BindingMetadata>(storageValue);
	}

	public static string ToStorage(BindingMetadata binding)
	{
		ArgumentValidator.ThrowIfNull("binding", binding);
		return CommonUtility.ObjectToString(binding);
	}

	public override string ToString()
	{
		return DisplayName;
	}

	public override bool Equals(object other)
	{
		bool result = false;
		if (other != null)
		{
			if (this == other)
			{
				result = true;
			}
			else if (other is BindingMetadata bindingMetadata)
			{
				result = string.Equals(bindingMetadata.DisplayName, DisplayName) && string.Equals(bindingMetadata.Name, Name, StringComparison.OrdinalIgnoreCase) && string.Equals(bindingMetadata.ImmutableIdentity, ImmutableIdentity, StringComparison.OrdinalIgnoreCase) && bindingMetadata.SchemaVersion == SchemaVersion && bindingMetadata.Type == Type && bindingMetadata.Workload == Workload;
			}
		}
		return result;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}

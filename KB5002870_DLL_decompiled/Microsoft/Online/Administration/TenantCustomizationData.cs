using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "TenantCustomizationData", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class TenantCustomizationData : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private byte[] BackgroundImageField;

	private string[] CustomizationStringsField;

	private string HomepageIdentifierField;

	private byte[] NavigationBarLogoField;

	private Guid? TenantCustomizationDataVersionField;

	private bool? UserPersonalizationAllowedField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public byte[] BackgroundImage
	{
		get
		{
			return BackgroundImageField;
		}
		set
		{
			BackgroundImageField = value;
		}
	}

	[DataMember]
	public string[] CustomizationStrings
	{
		get
		{
			return CustomizationStringsField;
		}
		set
		{
			CustomizationStringsField = value;
		}
	}

	[DataMember]
	public string HomepageIdentifier
	{
		get
		{
			return HomepageIdentifierField;
		}
		set
		{
			HomepageIdentifierField = value;
		}
	}

	[DataMember]
	public byte[] NavigationBarLogo
	{
		get
		{
			return NavigationBarLogoField;
		}
		set
		{
			NavigationBarLogoField = value;
		}
	}

	[DataMember]
	public Guid? TenantCustomizationDataVersion
	{
		get
		{
			return TenantCustomizationDataVersionField;
		}
		set
		{
			TenantCustomizationDataVersionField = value;
		}
	}

	[DataMember]
	public bool? UserPersonalizationAllowed
	{
		get
		{
			return UserPersonalizationAllowedField;
		}
		set
		{
			UserPersonalizationAllowedField = value;
		}
	}
}

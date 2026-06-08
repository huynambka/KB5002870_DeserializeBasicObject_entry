using Microsoft.FileServices.FileHandlerApi;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "displayIcon", RequiredRight = ResourceRight.None, ServerTypeId = "553180f9-8601-4cec-bd06-f927120a87cf", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class DisplayIconFacet
{
	[ClientCallable(Name = "png1x", RequiredRight = ResourceRight.None)]
	public string Png1x { get; set; }

	[ClientCallable(Name = "png1_5x", RequiredRight = ResourceRight.None)]
	public string Png1_5x { get; set; }

	[ClientCallable(Name = "png2x", RequiredRight = ResourceRight.None)]
	public string Png2x { get; set; }

	[ClientCallable(Name = "svg", RequiredRight = ResourceRight.None)]
	public string Svg { get; set; }

	internal DisplayIconFacet()
	{
	}

	public static DisplayIconFacet FromContractIcon(IconFacet contractIcon)
	{
		if (contractIcon == null)
		{
			return null;
		}
		DisplayIconFacet displayIconFacet = new DisplayIconFacet();
		displayIconFacet.Png1x = contractIcon.Png1x;
		displayIconFacet.Png1_5x = contractIcon.Png1_5x;
		displayIconFacet.Png2x = contractIcon.Png2x;
		displayIconFacet.Svg = contractIcon.Svg;
		return displayIconFacet;
	}

	public static DisplayIconFacet FromRawContractIcon(string rawContractIcon)
	{
		if (rawContractIcon == null)
		{
			return null;
		}
		IconFacet contractIcon = JsonConvert.DeserializeObject<IconFacet>(rawContractIcon);
		return FromContractIcon(contractIcon);
	}
}

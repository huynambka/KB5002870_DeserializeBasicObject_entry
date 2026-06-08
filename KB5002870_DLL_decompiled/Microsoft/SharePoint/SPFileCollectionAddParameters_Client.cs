using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileCollectionAddParameters", ServerTypeId = "{19ECCEE3-91D5-4335-9AFC-CD7FE47E5493}", ValueObject = true, IsBeta = true)]
internal sealed class SPFileCollectionAddParameters_Client
{
	[ClientCallable]
	public bool Overwrite { get; set; }

	[ClientCallable]
	public bool EnsureUniqueFileName { get; set; }
}

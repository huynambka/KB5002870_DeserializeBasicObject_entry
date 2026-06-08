using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "file", RequiredRight = ResourceRight.None, ServerTypeId = "CBEFF480-7E79-41AD-9A1C-5EF1D1EEFA51", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class FileFacet
{
	[ClientCallableProperty(Name = "hashes", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, SetProperty = false)]
	public HashesFacet Hashes { get; set; }

	[ClientCallableProperty(Name = "mimeType", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, SetProperty = false)]
	public string MimeType { get; set; }

	internal FileFacet()
	{
	}

	internal FileFacet(byte[] xorHash, string mimeType)
	{
		if (xorHash != null)
		{
			Hashes = new HashesFacet
			{
				QuickXorHash = Convert.ToBase64String(xorHash)
			};
		}
		MimeType = mimeType;
	}
}

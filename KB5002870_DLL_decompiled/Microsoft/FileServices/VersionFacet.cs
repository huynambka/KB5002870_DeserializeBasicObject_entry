using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "versionAction", RequiredRight = ResourceRight.None, ServerTypeId = "CA112EBA-C73E-40A0-A46D-E9FD9981728D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class VersionFacet
{
	[ClientCallableProperty(Name = "newVersion", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string NewVersion { get; internal set; }

	internal VersionFacet()
	{
	}
}

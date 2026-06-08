using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.MicroService;

internal class SPMicroserviceManifest : SPBaseManifest
{
	public int Slot { get; set; }

	public Environments Env { get; set; }

	public string[] FrozenFarms { get; set; }

	public static SPMicroserviceManifest GetManifest(string name, out bool isLocalManifest, bool bypassCache = false)
	{
		return (SPMicroserviceManifest)SPBaseManifest.GetManifest<SPMicroserviceManifest>(name, out isLocalManifest, bypassCache);
	}

	internal static SPMicroserviceManifest DeserializeManifest(string fileContents, string fileLocation)
	{
		return (SPMicroserviceManifest)SPBaseManifest.DeserializeManifest<SPMicroserviceManifest>(fileContents, fileLocation);
	}

	internal static SPMicroserviceManifest LoadManifest(Uri manifestUri, bool disableCertificateValidation = false)
	{
		return (SPMicroserviceManifest)SPBaseManifest.LoadManifest<SPMicroserviceManifest>(manifestUri, disableCertificateValidation);
	}
}

using System;
using System.IO;

namespace Microsoft.Office.Access.Services.Host;

internal interface IPackageManager
{
	RequestContext InstallPackage(Stream package, Guid packageId, Uri installationUrl, int installationLocaleLCID, bool isAlchemy = false);

	void InstallPackageAndDoNotWaitForCreation(Stream package, Uri installationUrl, int installationLocaleLCID, bool isAlchemy = false);

	Stream GetWebDefinition();
}

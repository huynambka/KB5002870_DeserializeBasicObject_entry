using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal sealed class SPStreamBackedAppManifest : SPAppManifest
{
	internal override PackagePart DefaultResources
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	internal override Dictionary<int, PackagePart> ResourcesFiles
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	internal SPStreamBackedAppManifest(Stream manifestStream)
	{
		SPStreamBackedAppManifest sPStreamBackedAppManifest = this;
		if (manifestStream == null)
		{
			throw new ArgumentNullException("manifestStream");
		}
		using (new SPMonitoredScope("SPStreamBackedAppManifest: Validating the App manifest"))
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				sPStreamBackedAppManifest.appManifestXDoc = sPStreamBackedAppManifest.ValidateAndLoadManifest(manifestStream);
			});
		}
		using (new SPMonitoredScope("SPStreamBackedAppManifest: Parsing the App manifest"))
		{
			ParseManifest();
		}
	}

	internal override Stream GetStream()
	{
		MemoryStream memoryStream = null;
		try
		{
			memoryStream = new MemoryStream();
			appManifestXDoc.Save(memoryStream);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
		catch
		{
			memoryStream?.Close();
			throw;
		}
	}

	internal override Uri GetExtractRelativeUri()
	{
		return new Uri("/appManifest.xml", UriKind.Relative);
	}

	internal override IEnumerable<AppResourceEntry> GetResourceEntries()
	{
		throw new NotSupportedException();
	}
}

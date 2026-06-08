using System;
using System.Collections.Generic;
using System.IO.Packaging;

namespace Microsoft.SharePoint.Packaging;

internal class SPRemoteWebSiteAppPart : SPAppPart
{
	private static IAppPartValidator[] validators = new IAppPartValidator[0];

	internal override string ManifestRelationshipType => "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy";

	protected override IEnumerable<IAppPartValidator> Validators => validators;

	internal string ExtractedWebDeployFilePath
	{
		get
		{
			if (!base.IsExtracted)
			{
				throw new InvalidOperationException();
			}
			return extractedBasePartFilePath;
		}
	}

	public SPRemoteWebSiteAppPart(PackagePart part)
		: base(part)
	{
	}
}

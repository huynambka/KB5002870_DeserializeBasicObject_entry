using System;
using System.Collections.Generic;
using System.IO.Packaging;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal class SPOfficeExtensionAppPart : SPAppPart
{
	private static IAppPartValidator[] validators = new IAppPartValidator[0];

	[PoundPercentUnsafe(Message = "Use ManifestResourcePath", ID = "c18878ed-8f49-47f6-8bd4-2ec037a10e90")]
	internal string ManifestPath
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

	internal SPResourcePath ManifestResourcePath
	{
		get
		{
			if (!base.IsExtracted)
			{
				throw new InvalidOperationException();
			}
			return SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(extractedBasePartFilePath, allowHashParameter: false));
		}
	}

	internal override string ManifestRelationshipType => "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-oemanifest";

	protected override IEnumerable<IAppPartValidator> Validators => validators;

	internal SPOfficeExtensionAppPart(PackagePart part)
		: base(part)
	{
	}
}

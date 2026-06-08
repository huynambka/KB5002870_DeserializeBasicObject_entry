using System.Collections.Generic;
using System.Drawing;
using System.IO.Packaging;
using Microsoft.SharePoint.Packaging.Validators;

namespace Microsoft.SharePoint.Packaging;

internal class SPIconAppPart : SPAppPart
{
	private static IAppPartValidator[] validators = new IAppPartValidator[1]
	{
		new SPIconAppPartValidator()
	};

	public PackagePart IconPackagePart => basePart;

	internal override string ManifestRelationshipType => "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon";

	protected override IEnumerable<IAppPartValidator> Validators => validators;

	public SPIconAppPart(PackagePart iconPackagePart)
		: base(iconPackagePart)
	{
	}

	public IconFormat GetImageFormat()
	{
		using Bitmap bitmap = new Bitmap(basePart.GetStream());
		SPIconAppPartValidator.IsSupportedFormat(bitmap, out var imageType, out var _);
		return imageType;
	}
}

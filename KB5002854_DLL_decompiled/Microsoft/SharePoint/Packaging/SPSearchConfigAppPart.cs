using System.Collections.Generic;
using System.IO.Packaging;

namespace Microsoft.SharePoint.Packaging;

internal class SPSearchConfigAppPart : SPAppPart
{
	private static IAppPartValidator[] validators = new IAppPartValidator[0];

	public PackagePart SearchConfigPackagePart => basePart;

	internal override string ManifestRelationshipType => "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig";

	protected override IEnumerable<IAppPartValidator> Validators => validators;

	public SPSearchConfigAppPart(PackagePart searchPackagePart)
		: base(searchPackagePart)
	{
	}
}

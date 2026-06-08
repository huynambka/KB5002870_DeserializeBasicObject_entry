using System.Collections.Generic;
using System.IO.Packaging;
using Microsoft.SharePoint.Packaging.Validators;

namespace Microsoft.SharePoint.Packaging;

internal class SPClientSideAssetAppPart : SPAppPart
{
	private static IAppPartValidator[] validators = new IAppPartValidator[1]
	{
		new SPClientSideAssetAppPartValidator()
	};

	private IList<PackagePart> m_clientSideAssetParts;

	public PackagePart ClientSideAssetAppPart => basePart;

	internal override string ManifestRelationshipType => "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-clientsideasset";

	public IList<PackagePart> ClientSideAssetParts => m_clientSideAssetParts;

	protected override IEnumerable<IAppPartValidator> Validators => validators;

	public SPClientSideAssetAppPart(PackagePart clientSideAssetAppPart)
		: base(clientSideAssetAppPart)
	{
		IList<PackagePart> multipleTargetPartsOfRelationship = SPPackageUtility.GetMultipleTargetPartsOfRelationship(clientSideAssetAppPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/clientsideasset");
		if (multipleTargetPartsOfRelationship == null)
		{
			m_clientSideAssetParts = new List<PackagePart>();
		}
		else
		{
			m_clientSideAssetParts = multipleTargetPartsOfRelationship;
		}
	}
}

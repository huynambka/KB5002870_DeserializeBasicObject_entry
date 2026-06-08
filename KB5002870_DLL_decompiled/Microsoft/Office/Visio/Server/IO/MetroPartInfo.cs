using System;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal struct MetroPartInfo
{
	public Document Document;

	public object PackageOrParentPart;

	public string ContentType;

	public string RelationshipType;

	public Uri TargetUri;

	public bool MastersOrPagesPart;

	public bool OptionalPart;

	public bool IsDocumentPart;

	public MetroPartInfo(Document document, object packageOrParentPart, string contentType, string relationshipType, Uri targetUri, bool mastersOrPagesPart = false, bool optionalPart = false, bool isDocumentPart = false)
	{
		Document = document;
		PackageOrParentPart = packageOrParentPart;
		ContentType = contentType;
		RelationshipType = relationshipType;
		TargetUri = targetUri;
		MastersOrPagesPart = mastersOrPagesPart;
		OptionalPart = optionalPart;
		IsDocumentPart = isDocumentPart;
	}
}

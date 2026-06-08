using System;
using System.Globalization;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration;

internal class SPDocumentChangeProcessingWorkItemPayload
{
	internal bool IsFolder { get; set; }

	internal byte FileLevel { get; set; }

	internal XElement EnumerationStateNode { get; set; }

	internal long NextBsn { get; set; }

	internal Guid WorkItemId { get; set; }

	internal SPFilePostProcessorWorkItemSourceAction SourceAction { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[IsFolder={0}][FileLevel={1}][StateNodeIsEmpty={2}][NextBSN={3}][WorkItemId={4}][Source={5}]", IsFolder, FileLevel, EnumerationStateNode == null, NextBsn, WorkItemId, SourceAction);
	}
}

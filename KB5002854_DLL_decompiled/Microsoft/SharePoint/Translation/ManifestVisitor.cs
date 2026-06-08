using System.IO;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class ManifestVisitor : RecordVisitor
{
	private StreamWriter Writer { get; set; }

	internal ManifestVisitor(StreamWriter writer)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		Writer = writer;
	}

	internal override void Visit(Record record)
	{
	}

	internal override void Visit(ListItemRecord record)
	{
		CommonUtilities.ConfirmNotNull((object)record, "record");
		string value = RecordVisitor.ConvertToLogString(record);
		if (!string.IsNullOrEmpty(value))
		{
			Writer.WriteLine(value);
		}
	}

	internal override void Visit(TermSetItemRecord record)
	{
		CommonUtilities.ConfirmNotNull((object)record, "record");
		string value = RecordVisitor.ConvertToLogString(record);
		if (!string.IsNullOrEmpty(value))
		{
			Writer.WriteLine(value);
		}
	}
}

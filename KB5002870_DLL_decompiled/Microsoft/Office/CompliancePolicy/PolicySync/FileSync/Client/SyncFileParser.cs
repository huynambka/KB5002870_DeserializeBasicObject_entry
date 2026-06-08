using System;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal static class SyncFileParser
{
	private static XNamespace ns = "http://schemas.protection.outlook.com/hygienews/";

	private static XName tenantId = ns + "TenantId";

	private static XName type = ns + "Type";

	private static XName timestamp = ns + "Timestamp";

	private static XName fileId = ns + "FileId";

	private static XName content = ns + "Content";

	internal static Tuple<SyncFileEnvelope, string> ParseSyncFile(string fileContent)
	{
		string empty = string.Empty;
		SyncFileEnvelope syncFileEnvelope2;
		try
		{
			XElement root = XDocument.Parse(fileContent).Root;
			SyncFileEnvelope syncFileEnvelope = new SyncFileEnvelope();
			syncFileEnvelope.TenantId = Guid.Parse(root.Element(tenantId).Value.Trim());
			syncFileEnvelope.FileType = (SyncFileType)Enum.Parse(typeof(SyncFileType), root.Element(type).Value.Trim());
			syncFileEnvelope.TimeStamp = DateTime.Parse(root.Element(timestamp).Value.Trim(), null, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
			syncFileEnvelope.FileId = root.Element(fileId).Value.Trim();
			syncFileEnvelope2 = syncFileEnvelope;
			if (string.IsNullOrWhiteSpace(syncFileEnvelope2.FileId))
			{
				throw new FileParseException("Error parsing sync file; Empty FileId.");
			}
			empty = root.Element(content).ToString();
			if (string.IsNullOrWhiteSpace(empty))
			{
				throw new FileParseException("Error parsing sync file; Empty Content.");
			}
		}
		catch (Exception ex)
		{
			if (ex is ArgumentException || ex is NullReferenceException || ex is FormatException || ex is XmlException)
			{
				throw new FileParseException("Error parsing sync file.", ex);
			}
			throw;
		}
		return new Tuple<SyncFileEnvelope, string>(syncFileEnvelope2, empty);
	}
}

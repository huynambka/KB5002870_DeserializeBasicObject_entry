using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal static class MetadataXmlHelper
{
	public enum AuthenticationType
	{
		Windows,
		None,
		SingleSignOn
	}

	public static class XmlStructure
	{
		public static class Attributes
		{
			public const string ITEMID = "id";

			public const string ODCID = "connectionId";

			public const string FILENAME = "fileName";

			public const string TITLE = "title";

			public const string NAME = "name";

			public const string TARGET = "target";

			public const string EXCELID = "xlId";

			public const string SOURCE = "source";

			public const string KEYWORDS = "keywords";

			public const string DESCRIPTION = "description";

			public const string AUTHENTICATION = "authentication";
		}

		public static class Nodes
		{
			public const string ROOT = "Metadata";

			public const string SHAREPOINT = "SharePoint";

			public const string DATACONNECTIONS = "DataConnections";

			public const string TEMPLATES = "Templates";

			public const string REPORTS = "Reports";

			public const string DATACONNECTION = "connection";

			public const string FILE = "file";

			public const string ODCREF = "odc";

			public const string PROPERTY = "property";

			public const string COMMAND = "command";
		}

		public static class FixedTags
		{
			public const string SERVER_NAME = "[~~#SRVR_NAME#~~]";

			public const string DATABASE_NAME = "[~~#DB_NAME#~~]";
		}
	}

	public const string DATASOURCE = "Data Source=";

	public static ProjectServerReportCenter.ContentTarget GetTargetAttributeValue(XmlNode metadataNode)
	{
		XmlAttribute xmlAttribute = metadataNode.Attributes["target"];
		if (xmlAttribute == null)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "There is at least one <{0}> node without the '{1}' mandatory attribute", new object[2] { metadataNode.Name, "target" }));
		}
		object obj = Enum.Parse(typeof(ProjectServerReportCenter.ContentTarget), xmlAttribute.InnerText, ignoreCase: true);
		if (obj == null)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "There is at least one <{0}> node for which the '{1}' mandatory attribute has an invalid value (value={2})", new object[3] { metadataNode.Name, "target", xmlAttribute.InnerText }));
		}
		return (ProjectServerReportCenter.ContentTarget)obj;
	}

	public static XmlNode ValidateSingleNodeAndReturn(XmlNodeList selectResults, string groupNodeName)
	{
		if (selectResults == null || selectResults.Count == 0)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "The <{0}> node was not found", new object[1] { groupNodeName }));
		}
		if (selectResults.Count > 1)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "Too many ({0}) <{1}> nodes were found in the file. There should be only one node having a subnode for each connection", new object[2] { selectResults.Count, groupNodeName }));
		}
		return selectResults[0];
	}
}

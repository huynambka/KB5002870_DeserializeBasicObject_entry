using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class OdcFileParser : DataConnectionFileParser
{
	private const string OdcPrefix = "odc";

	private const string OdcNamespaceUri = "urn:schemas-microsoft-com:office:odc";

	private const string ConnectionStringXPath = "//odc:ConnectionString";

	private const string CommandTypeXPath = "//odc:CommandType";

	private const string CommandTextXPath = "//odc:CommandText";

	private const string AlwaysUseConnectionFileXPath = "//odc:AlwaysUseConnectionFile";

	private const string CredentialsMethodXPath = "//odc:CredentialsMethod";

	private const string SsoApplicationIdXPath = "//odc:SSOApplicationID";

	private const string DataConnectionRegexPattern = "<xml id=msodc>(?'OfficeDataConnection'.*?)</xml>";

	private const string DataConnectionRegexNamedGroup = "OfficeDataConnection";

	private const RegexOptions RegularExpressionOptions = RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.Singleline;

	internal override DataConnectionSettings Parse(Stream stream)
	{
		ULS.SendTraceTag(1647601779u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering OdcFileParser.DataConnectionSettings");
		using StreamReader streamReader = new StreamReader(stream);
		string input = streamReader.ReadToEnd();
		Regex regex = new Regex("<xml id=msodc>(?'OfficeDataConnection'.*?)</xml>", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.Singleline);
		Match match = regex.Match(input);
		if (match.Success)
		{
			string value = match.Groups["OfficeDataConnection"].Value;
			XmlDocument xmlDocument = new XmlDocument();
			VwaUtility.SafeLoadXml(value, xmlDocument);
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("odc", "urn:schemas-microsoft-com:office:odc");
			string commandType = null;
			string commandText = null;
			XmlNode xmlNode;
			if ((xmlNode = xmlDocument.SelectSingleNode("//odc:ConnectionString", xmlNamespaceManager)) != null)
			{
				string innerText = xmlNode.InnerText;
				if ((xmlNode = xmlDocument.SelectSingleNode("//odc:CommandType", xmlNamespaceManager)) != null)
				{
					commandType = xmlNode.InnerText;
				}
				if ((xmlNode = xmlDocument.SelectSingleNode("//odc:CommandText", xmlNamespaceManager)) != null)
				{
					commandText = xmlNode.InnerText;
				}
				return new DataConnectionSettings(credentialsMethod: ((xmlNode = xmlDocument.SelectSingleNode("//odc:CredentialsMethod", xmlNamespaceManager)) == null) ? CredentialsMethod.Integrated : ((CredentialsMethod)Enum.Parse(typeof(CredentialsMethod), xmlNode.InnerText, ignoreCase: true)), sssTagetApplicationId: ((xmlNode = xmlDocument.SelectSingleNode("//odc:SSOApplicationID", xmlNamespaceManager)) == null) ? string.Empty : xmlNode.InnerText, connectionString: innerText, commandText: GetSQLCommandText(commandType, commandText));
			}
			ULS.SendTraceTag(909209718u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Connection string has null argument");
			throw new ArgumentNullException("connectionString");
		}
		ULS.SendTraceTag(909209716u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Could not locate the XML data island");
		throw new InvalidDataException();
	}

	private static string GetSQLCommandText(string commandType, string commandText)
	{
		if (string.IsNullOrEmpty(commandType))
		{
			return string.Empty;
		}
		if (string.Compare(commandType, "Table", StringComparison.OrdinalIgnoreCase) == 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * from ");
			stringBuilder.Append(commandText);
			return stringBuilder.ToString();
		}
		if (string.Compare(commandType, "SQL", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return commandText;
		}
		return string.Empty;
	}
}

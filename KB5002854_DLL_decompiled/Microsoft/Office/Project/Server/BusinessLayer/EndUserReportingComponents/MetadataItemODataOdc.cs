using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Project.Server.BusinessLayer.OData;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class MetadataItemODataOdc : MetadataItemOdcBase
{
	private Dictionary<CultureInfo, Dictionary<Guid, string[]>> _customFieldsColumnNames;

	private OdataResourceManager resourceMngr;

	public MetadataItemODataOdc(IHelpersFactory helpersFactory, XmlNode metadataXmlNodeRef, Dictionary<CultureInfo, Dictionary<Guid, string[]>> customFieldsColNames)
		: base(helpersFactory, metadataXmlNodeRef)
	{
		_customFieldsColumnNames = customFieldsColNames;
		resourceMngr = OdataResourceManager.Instance;
	}

	public override DeployDataSourceInfo FindTargetDBInfo(Dictionary<ProjectServerReportCenter.ContentTarget, DeployDataSourceInfo> dbsInfo)
	{
		if (dbsInfo.ContainsKey(ProjectServerReportCenter.ContentTarget.ForOData))
		{
			return dbsInfo[ProjectServerReportCenter.ContentTarget.ForOData];
		}
		return null;
	}

	public override string GetSubfolderNameForCulture(DeployDataSourceInfo dbInfo, CultureInfo ci)
	{
		return null;
	}

	protected override StringBuilder GenerateOdcFileContents(DeployDataSourceInfo dsInfo, CultureInfo ci)
	{
		string title = GetTitle(ci);
		StringBuilder result = new StringBuilder();
		result.AppendFormat("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\"{0}", "\r\n");
		result.AppendFormat("xmlns=\"http://www.w3.org/TR/REC-html40\">{0}", "\r\n");
		result.AppendFormat("<head>{0}", "\r\n");
		result.AppendFormat("<meta http-equiv=\"Content-Type\" content=\"text/x-ms-odc; charset={0}\" />{1}", _currentEncoding.WebName, "\r\n");
		result.AppendFormat("<meta name=\"ProgId\" content=\"ODC.TableCollection\" />{0}", "\r\n");
		result.AppendFormat("<meta name=\"SourceType\" content=\"DATAFEED\" />{0}", "\r\n");
		result.AppendFormat("<meta name=\"Catalog\" content=\"\" />{0}", "\r\n");
		result.AppendFormat("<title>{0}</title>{1}", title, "\r\n");
		result.AppendFormat("<xml id=\"docprops\"><o:DocumentProperties{0}", "\r\n");
		result.AppendFormat("  xmlns:o=\"urn:schemas-microsoft-com:office:office\"{0}", "\r\n");
		result.AppendFormat("  xmlns=\"http://www.w3.org/TR/REC-html40\">{0}", "\r\n");
		AppendDescriptionNode(ref result, ci);
		result.AppendFormat("  <o:Name>{0}</o:Name>{1}", title, "\r\n");
		AppendKeywordsNode(ref result, ci);
		result.AppendFormat(" </o:DocumentProperties>{0}", "\r\n");
		result.AppendFormat("</xml><xml id=\"msodc\"><odc:OfficeDataConnection{0}", "\r\n");
		result.AppendFormat("  xmlns:odc=\"urn:schemas-microsoft-com:office:odc\"{0}", "\r\n");
		result.AppendFormat("  xmlns=\"http://www.w3.org/TR/REC-html40\">{0}", "\r\n");
		result.AppendFormat("  <odc:Connection odc:Type=\"DATAFEED\">{0}", "\r\n");
		string connectionStringForOdataODC = GetConnectionStringForOdataODC(ci, dsInfo);
		result.AppendFormat("   <odc:ConnectionString>{0}</odc:ConnectionString>{1}", connectionStringForOdataODC, "\r\n");
		result.AppendFormat("   <odc:CommandType>TableCollection</odc:CommandType>{0}", "\r\n");
		result.AppendFormat("   <odc:CommandText>{0}</odc:CommandText>{1}", GetCommandText(ci, xmlEncodedString: true), "\r\n");
		result.AppendFormat("  </odc:Connection>{0}", "\r\n");
		result.AppendFormat(" </odc:OfficeDataConnection>{0}", "\r\n");
		result.AppendFormat("</xml>{0}", "\r\n");
		result.AppendFormat("</head>{0}", "\r\n");
		result.Append(GetODCBody());
		result.AppendFormat("</html>{0}", "\r\n");
		return result;
	}

	protected override string GetCommandText(CultureInfo ci, bool xmlEncodedString)
	{
		string commandText = base.GetCommandText(ci, xmlEncodedString);
		return GetEntitySetNameFromCommandText(ci, commandText);
	}

	private string GetEntitySetNameFromCommandText(CultureInfo ci, string baseCommandText)
	{
		Dictionary<Guid, string[]> customFieldLocalization = (_customFieldsColumnNames.ContainsKey(ci) ? _customFieldsColumnNames[ci] : null);
		int num = baseCommandText.IndexOf("BASE_URL=");
		if (num == -1)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, "Failed to get OData information");
		}
		string commandPart = baseCommandText.Substring(0, num).Trim();
		return EnsureEscapedRelativeUri(LocalizeCommandParameter(ci, commandPart, customFieldLocalization));
	}

	private static string EscapeHexString(string input)
	{
		string pattern = "_x[A-Fa-f0-9]{4}_";
		return Regex.Replace(input, pattern, delegate(Match m)
		{
			string value = m.Groups[0].Value;
			return "_x005F" + value;
		});
	}

	internal static string EnsureEscapedRelativeUri(string unEscCommandText)
	{
		Uri uri = new Uri(unEscCommandText, UriKind.RelativeOrAbsolute);
		string components = uri.GetComponents(UriComponents.SerializationInfoString, UriFormat.UriEscaped);
		components = EscapeHexString(components);
		ULS.SendTraceTag(19966098u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Leave EnsureEscapedRelativeUri {0}", PIIUtility.FormatForPIIScrub(components));
		return components;
	}

	protected override string GetSourceFile(CultureInfo ci)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<Guid, string[]> customFieldLocalization = (_customFieldsColumnNames.ContainsKey(ci) ? _customFieldsColumnNames[ci] : null);
		stringBuilder.Append("{0}");
		string commandText = base.GetCommandText(ci, xmlEncodedString: true);
		int num = commandText.IndexOf("BASE_URL=");
		if (num == -1)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, "Failed to get OData information");
		}
		string commandPart = commandText.Substring(0, num).Trim();
		string value = LocalizeCommandParameter(ci, commandPart, customFieldLocalization);
		stringBuilder.Append(value);
		return stringBuilder.ToString();
	}

	protected override string GetConnectionStringTemplateForCulture(CultureInfo ci)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<Guid, string[]> customFieldLocalization = (_customFieldsColumnNames.ContainsKey(ci) ? _customFieldsColumnNames[ci] : null);
		stringBuilder.Append("Data Source=");
		stringBuilder.Append("{0}");
		string commandText = base.GetCommandText(ci, xmlEncodedString: true);
		int num = commandText.IndexOf("BASE_URL=");
		if (num == -1)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, "Failed to get OData information");
		}
		string commandPart = commandText.Substring(0, num).Trim();
		string value = EnsureEscapedRelativeUri(LocalizeCommandParameter(ci, commandPart, customFieldLocalization));
		stringBuilder.Append(value);
		stringBuilder.Append(";");
		stringBuilder.Append("Namespaces to Include=*;");
		stringBuilder.Append("Integrated Security=SSPI;");
		stringBuilder.Append("Persist Security Info=false;");
		stringBuilder.Append("Base Url={1}");
		commandPart = commandText.Substring(num + 9).Trim();
		stringBuilder.Append(EnsureEscapedRelativeUri(LocalizeCommandParameter(ci, commandPart, customFieldLocalization)));
		return stringBuilder.ToString();
	}

	private string GetConnectionStringForOdataODC(CultureInfo ci, DeployDataSourceInfo dsInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string sourceFile = dsInfo.GetSourceFile(ci, "{0}");
		stringBuilder.AppendFormat(GetConnectionStringTemplateForCulture(ci), sourceFile, sourceFile);
		return stringBuilder.ToString();
	}

	private string LocalizeCommandParameter(CultureInfo ci, string CommandPart, Dictionary<Guid, string[]> CustomFieldLocalization)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string text = "";
		for (int i = 0; i < CommandPart.Length; i++)
		{
			if (CommandPart[i] == '{')
			{
				flag = true;
			}
			else if (CommandPart[i] == '}')
			{
				string resourceString = GetResourceString(text.Trim(), ci, CustomFieldLocalization);
				stringBuilder.Append(resourceString);
				text = "";
				flag = false;
			}
			else if (!flag)
			{
				stringBuilder.Append(CommandPart[i]);
			}
			else
			{
				text += CommandPart[i];
			}
		}
		return stringBuilder.ToString();
	}

	private string GetResourceString(string resId, CultureInfo ci, Dictionary<Guid, string[]> CustomFieldLocalization)
	{
		if (Guid.TryParse(resId, out var result))
		{
			return Microsoft.Office.Project.Server.BusinessLayer.OData.CustomFieldData.RemoveIllegalCharacters(MetadataItemOdcBase.GetCustomFieldStringFromMarker(result, defaultLanguage: false, CustomFieldLocalization));
		}
		return resourceMngr.GetStringValue(resId, ci);
	}

	private string GetODCBody()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<body onload='init()' scroll=no leftmargin=0 topmargin=0 rightmargin=0 style='border: 0px'> {0}", "\r\n");
		stringBuilder.AppendFormat("<table style='border: solid 1px threedface; height: 100%; width: 100%' cellpadding=0 cellspacing=0 width='100%'>{0}", "\r\n");
		stringBuilder.AppendFormat("<tr>{0}", "\r\n");
		stringBuilder.AppendFormat("<td id=tdName style='font-family:arial; font-size:medium; padding: 3px; background-color: threedface'>{0}", "\r\n");
		stringBuilder.AppendFormat("&nbsp;{0}", "\r\n");
		stringBuilder.AppendFormat("</td>{0}", "\r\n");
		stringBuilder.AppendFormat("<td id=tdTableDropdown style='padding: 3px; background-color: threedface; vertical-align: top; padding-bottom: 3px'>{0}", "\r\n");
		stringBuilder.AppendFormat("&nbsp;{0}", "\r\n");
		stringBuilder.AppendFormat("</td>{0}", "\r\n");
		stringBuilder.AppendFormat("</tr> {0}", "\r\n");
		stringBuilder.AppendFormat("<tr>{0}", "\r\n");
		stringBuilder.AppendFormat("<td id=tdDesc colspan='2' style='border-bottom: 1px threedshadow solid; font-family: Arial; font-size: 1pt; padding: 2px; background-color: threedface'>{0}", "\r\n");
		stringBuilder.AppendFormat("&nbsp;{0}", "\r\n");
		stringBuilder.AppendFormat("</td>{0}", "\r\n");
		stringBuilder.AppendFormat("</tr>{0}", "\r\n");
		stringBuilder.AppendFormat("<tr>{0}", "\r\n");
		stringBuilder.AppendFormat("<td colspan='2' style='height: 100%; padding-bottom: 4px; border-top: 1px threedhighlight solid;'> {0}", "\r\n");
		stringBuilder.AppendFormat("<div id='pt' style='height: 100%' class='ODCDataSource'></div> {0}", "\r\n");
		stringBuilder.AppendFormat("</td>{0}", "\r\n");
		stringBuilder.AppendFormat("</tr>{0}", "\r\n");
		stringBuilder.AppendFormat("</table> {0}", "\r\n");
		stringBuilder.AppendFormat("<script language='javascript'>{0}", "\r\n");
		stringBuilder.Append("function init() {");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.AppendFormat("var sName, sDescription;{0}", "\r\n");
		stringBuilder.AppendFormat("var i, j; {0}", "\r\n");
		stringBuilder.Append("try {");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.AppendFormat("sName = unescape(location.href){0}", "\r\n");
		stringBuilder.AppendFormat("i = sName.lastIndexOf(\".\"){0}", "\r\n");
		stringBuilder.Append("if (i>=0) { sName = sName.substring(1, i); }");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.AppendFormat("i = sName.lastIndexOf(\"/\") {0}", "\r\n");
		stringBuilder.Append("if (i>=0) { sName = sName.substring(i+1, sName.length); }");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.AppendFormat("document.title = sName; {0}", "\r\n");
		stringBuilder.AppendFormat("document.getElementById(\"tdName\").innerText = sName;{0}", "\r\n");
		stringBuilder.AppendFormat("sDescription = document.getElementById(\"docprops\").innerHTML; {0}", "\r\n");
		stringBuilder.AppendFormat("i = sDescription.indexOf(\"escription>\") {0}", "\r\n");
		stringBuilder.Append("if (i>=0) { j = sDescription.indexOf(\"escription>\", i + 11); }");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.Append("if (i>=0 && j >= 0) {");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.AppendFormat("j = sDescription.lastIndexOf(\"</\", j);{0}", "\r\n");
		stringBuilder.Append("if (j>=0) {");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.AppendFormat("sDescription = sDescription.substring(i+11, j);{0}", "\r\n");
		stringBuilder.Append("if (sDescription != \"\") {");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.AppendFormat("document.getElementById(\"tdDesc\").style.fontSize=\"x-small\";{0}", "\r\n");
		stringBuilder.AppendFormat("document.getElementById(\"tdDesc\").innerHTML = sDescription; {0}", "\r\n");
		stringBuilder.Append("}");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.Append("}");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.Append("}");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.Append("}");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.Append("catch(e) {");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.Append("}");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.Append("}");
		stringBuilder.AppendFormat("{0}", "\r\n");
		stringBuilder.AppendFormat("</script> {0}", "\r\n");
		stringBuilder.AppendFormat("</body>{0}", "\r\n");
		return stringBuilder.ToString();
	}
}

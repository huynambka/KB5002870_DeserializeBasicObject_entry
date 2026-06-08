using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class MetadataItemOlapOdc : MetadataItemOdcBase
{
	public MetadataItemOlapOdc(IHelpersFactory helpersFactory, XmlNode metadataXmlNodeRef)
		: base(helpersFactory, metadataXmlNodeRef)
	{
	}

	public override DeployDataSourceInfo FindTargetDBInfo(Dictionary<ProjectServerReportCenter.ContentTarget, DeployDataSourceInfo> dbsInfo)
	{
		if (dbsInfo.ContainsKey(ProjectServerReportCenter.ContentTarget.ForOlapDb))
		{
			return dbsInfo[ProjectServerReportCenter.ContentTarget.ForOlapDb];
		}
		return null;
	}

	public override string GetSubfolderNameForCulture(DeployDataSourceInfo dbInfo, CultureInfo ci)
	{
		IRCResourceManager uniqueLocalizationProvider = _helpersFactory.GetUniqueLocalizationProvider();
		string text = string.Format(ci, uniqueLocalizationProvider.GetStringValue("OLAP_ODC_FOLDER_NAME_TEMPLATE", ci), new object[2]
		{
			uniqueLocalizationProvider.StripInvalidCharacters(dbInfo.ServerName),
			uniqueLocalizationProvider.StripInvalidCharacters(dbInfo.DatabaseName)
		});
		ULS.SendTraceTag(2433171u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, "Folder Name for SubCulture " + text);
		text = uniqueLocalizationProvider.StripInvalidCharacters(text);
		ULS.SendTraceTag(2433172u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, "Folder Name for SubCulture After CleanUp " + text);
		return text;
	}

	protected override StringBuilder GenerateOdcFileContents(DeployDataSourceInfo dbInfo, CultureInfo ci)
	{
		GetAuthentication(out var auth, out var ssoId);
		string title = GetTitle(ci);
		StringBuilder result = new StringBuilder();
		result.AppendFormat("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\"{0}", "\r\n");
		result.AppendFormat("xmlns=\"http://www.w3.org/TR/REC-html40\">{0}", "\r\n");
		result.AppendFormat("<head>{0}", "\r\n");
		result.AppendFormat("<meta http-equiv=\"Content-Type\" content=\"text/x-ms-odc; charset={0}\" />{1}", _currentEncoding.WebName, "\r\n");
		result.AppendFormat("<meta name=\"ProgId\" content=\"ODC.Cube\" />{0}", "\r\n");
		result.AppendFormat("<meta name=\"SourceType\" content=\"OLEDB\" />{0}", "\r\n");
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
		result.AppendFormat("  <odc:Connection odc:Type=\"OLEDB\">{0}", "\r\n");
		result.AppendFormat("   <odc:ConnectionString>{0}</odc:ConnectionString>{1}", dbInfo.GetConnectionString(ci, null), "\r\n");
		result.AppendFormat("   <odc:CommandType>Cube</odc:CommandType>{0}", "\r\n");
		result.AppendFormat("   <odc:CommandText>{0}</odc:CommandText>{1}", GetCommandText(ci, xmlEncodedString: true), "\r\n");
		AppendAuthenticationNode(ref result, auth, ssoId);
		result.AppendFormat("   <odc:AlwaysUseConnectionFile/>{0}", "\r\n");
		result.AppendFormat("  </odc:Connection>{0}", "\r\n");
		result.AppendFormat(" </odc:OfficeDataConnection>{0}", "\r\n");
		result.AppendFormat("</xml>{0}", "\r\n");
		result.AppendFormat("</head>{0}", "\r\n");
		result.AppendFormat("</html>{0}", "\r\n");
		return result;
	}
}

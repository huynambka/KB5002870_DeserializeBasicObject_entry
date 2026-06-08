using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DocumentProcessingActivityDatatSource : ReportDataSource
{
	public string NodeName { get; set; }

	public string FlowName { get; set; }

	public string[] SelectedSubFlows { get; set; }

	protected override ICollection<SqlParameter> GetSqlParameters()
	{
		ICollection<SqlParameter> sqlParameters = base.GetSqlParameters();
		SqlParameter sqlParameter = new SqlParameter("@nodeName", NodeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlParameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@flowName", FlowName);
		sqlParameter2.SqlDbType = SqlDbType.NVarChar;
		sqlParameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@subFlowNames", GetSubFlowInfoXml(SelectedSubFlows));
		sqlParameter3.SqlDbType = SqlDbType.NVarChar;
		sqlParameters.Add(sqlParameter3);
		return sqlParameters;
	}

	protected override string GetSprocName()
	{
		return "Search_GetDocumentProcessingActivity";
	}

	private static string GetSubFlowInfoXml(IEnumerable<string> subFlows)
	{
		StringWriter stringWriter = new StringWriter();
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement("SelectedSubFlows");
		foreach (string subFlow in subFlows)
		{
			xmlTextWriter.WriteStartElement("SelectedSubFlow");
			xmlTextWriter.WriteAttributeString("subflowname", subFlow);
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		return stringWriter.ToString();
	}
}

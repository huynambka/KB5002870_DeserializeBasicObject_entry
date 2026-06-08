using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExportQueries : Page
{
	protected const string modelIDParameter = "modelID";

	protected const string querySetIDParameter = "querySetId";

	protected const string _dotXmlExtension = ".xml";

	protected Guid _rankingModelId;

	protected int _querySetId;

	protected string _querySetName;

	private SearchServiceApplicationProxy _searchAppProxy;

	private SearchObjectOwner _searchObjectOwner;

	private RemoteRankingTuner _remoteRankingTuner;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		_rankingModelId = Guid.Parse(base.Request.QueryString["modelID"]);
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		_searchObjectOwner = RankerTuningUtils.SearchObjectOwner;
		_remoteRankingTuner = new RemoteRankingTuner(_searchAppProxy, _searchObjectOwner);
		_querySetId = int.Parse(base.Request.QueryString["querySetId"]);
		List<QuerySet> allQuerySets = _remoteRankingTuner.GetAllQuerySets(_rankingModelId);
		foreach (QuerySet item in allQuerySets)
		{
			if (item.QuerySetId == _querySetId)
			{
				_querySetName = item.Name;
				break;
			}
		}
	}

	private string GetQuerySetXml()
	{
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement("QuerySet");
		xmlTextWriter.WriteAttributeString("Name", _querySetName);
		List<TuningQuery> queriesInQuerySet = _remoteRankingTuner.GetQueriesInQuerySet(_querySetId);
		foreach (TuningQuery item in queriesInQuerySet)
		{
			xmlTextWriter.WriteWhitespace("\n");
			xmlTextWriter.WriteStartElement("Query");
			xmlTextWriter.WriteAttributeString("QueryString", item.UserQuery);
			foreach (TuningQueryContext item2 in _remoteRankingTuner.GetContextValuesForTuningQuery(item.QueryId))
			{
				xmlTextWriter.WriteAttributeString(item2.Name, item2.Value);
			}
			xmlTextWriter.WriteWhitespace("\n");
			xmlTextWriter.WriteStartElement("Judgements");
			foreach (JudgedDocument item3 in _remoteRankingTuner.GetJudgementsForTuningQuery(item.QueryId))
			{
				if (item3.IsJudged)
				{
					xmlTextWriter.WriteWhitespace("\n");
					xmlTextWriter.WriteStartElement("Document");
					xmlTextWriter.WriteAttributeString("Url", item3.Url);
					xmlTextWriter.WriteAttributeString("Label", JudgedDocument.LabelIdToString(item3.LabelId));
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteWhitespace("\n");
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteWhitespace("\n");
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteWhitespace("\n");
		xmlTextWriter.WriteEndElement();
		return stringWriter.ToString();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string text = string.Format("{0}{1}", _querySetName, ".xml");
		base.Response.ClearHeaders();
		base.Response.ClearContent();
		base.Response.AddHeader("Content-Disposition", "attachment; filename=" + text);
		base.Response.ContentType = "text/xml";
		StreamWriter streamWriter = new StreamWriter(base.Response.OutputStream);
		string querySetXml = GetQuerySetXml();
		streamWriter.WriteLine(querySetXml);
		streamWriter.Flush();
		base.Response.End();
	}
}

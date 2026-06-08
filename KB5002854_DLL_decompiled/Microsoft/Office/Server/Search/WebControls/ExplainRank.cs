using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExplainRank : Page
{
	protected RankDocHitList[] _DocHits = new RankDocHitList[2];

	protected DocProps[] _DocProps = new DocProps[2];

	protected RankValuesList[] _Values = new RankValuesList[2];

	protected RankingFeatures[] _RankingFeatures = new RankingFeatures[2];

	protected ModelXml _xml;

	protected string _strQueryTerms;

	protected string _strItem;

	private void Page_Load(object sender, EventArgs e)
	{
		Query();
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern bool RevertToSelf();

	private void Query()
	{
		if (_DocHits[0] == null)
		{
			_DocHits[0] = (RankDocHitList)Page.FindControl("_DocHits1");
		}
		if (_DocHits[1] == null)
		{
			_DocHits[1] = (RankDocHitList)Page.FindControl("_DocHits2");
		}
		if (_DocProps[0] == null)
		{
			_DocProps[0] = (DocProps)Page.FindControl("_DocProps1");
		}
		if (_DocProps[1] == null)
		{
			_DocProps[1] = (DocProps)Page.FindControl("_DocProps2");
		}
		if (_Values[0] == null)
		{
			_Values[0] = (RankValuesList)Page.FindControl("_Values1");
		}
		if (_Values[1] == null)
		{
			_Values[1] = (RankValuesList)Page.FindControl("_Values2");
		}
		if (_RankingFeatures[0] == null)
		{
			_RankingFeatures[0] = (RankingFeatures)Page.FindControl("_RankingFeatures1");
		}
		if (_RankingFeatures[1] == null)
		{
			_RankingFeatures[1] = (RankingFeatures)Page.FindControl("_RankingFeatures2");
		}
		if (_xml == null)
		{
			_xml = (ModelXml)Page.FindControl("_xml");
		}
		_strQueryTerms = Page.Request.QueryString["q"].Replace(";", " ").Replace("%20", " ");
		if (_strQueryTerms == null)
		{
			return;
		}
		_strItem = Page.Request.QueryString["d"];
		_ = string.Empty;
		_ = Page.Request.QueryString["s"];
		ResultTableCollection resultTableCollection;
		using (KeywordQuery keywordQuery = new KeywordQuery((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current)))
		{
			keywordQuery.QueryText = _strQueryTerms + " Item=\"" + _strItem + "\"";
			keywordQuery.ResultTypes = (ResultType)(object)ResultType.RelevantResults;
			keywordQuery.SelectProperties.Add("rankdetail");
			keywordQuery.SelectProperties.Add("Path");
			keywordQuery.SelectProperties.Add("title");
			keywordQuery.SelectProperties.Add("language");
			KeywordQueryReader instance = KeywordQueryReader.GetInstance(Page);
			SearchFeaturesUtility.ConfirmNotNull(instance, "queryReader");
			string rankingModelID = instance.RankingModelID;
			if (!string.IsNullOrEmpty(rankingModelID))
			{
				keywordQuery.RankingModelId = rankingModelID;
				RankingModel currentRankingModel = SearchCommon.GetCurrentRankingModel(Page, QueryId.Query1);
				if (currentRankingModel == RankingModel.MainPeople || currentRankingModel == RankingModel.Name || currentRankingModel == RankingModel.Expertise)
				{
					SearcherInfo searcherInfo = SearcherInfo.GetSearcherInfo();
					if (searcherInfo != null)
					{
						keywordQuery.PersonalizationData = new QueryPersonalizationData(searcherInfo.ProfileID);
					}
				}
			}
			if (string.Compare("any", Page.Request.QueryString["keywordinclusion"], StringComparison.OrdinalIgnoreCase) == 0)
			{
				keywordQuery.KeywordInclusion = KeywordInclusion.AnyKeyword;
			}
			else
			{
				keywordQuery.KeywordInclusion = KeywordInclusion.AllKeywords;
			}
			if (!string.IsNullOrEmpty(Page.Request.QueryString["enablephonetic"]))
			{
				keywordQuery.EnablePhonetic = true;
			}
			if (!string.IsNullOrEmpty(Page.Request.QueryString["enablenicknames"]))
			{
				keywordQuery.EnableNicknames = true;
			}
			if (!string.IsNullOrEmpty(Page.Request.QueryString["enablestemming"]))
			{
				keywordQuery.EnableStemming = true;
			}
			else
			{
				keywordQuery.EnableStemming = false;
			}
			if (!string.IsNullOrEmpty(Page.Request.QueryString["sourceid"]))
			{
				keywordQuery.SourceId = Guid.Parse(Page.Request.QueryString["sourceid"]);
			}
			if (!string.IsNullOrEmpty(Page.Request.QueryString["lang"]))
			{
				keywordQuery.Culture = new CultureInfo(Page.Request.QueryString["lang"]);
			}
			if (!string.IsNullOrEmpty(Page.Request.QueryString["langid"]))
			{
				keywordQuery.Culture = new CultureInfo(int.Parse(Page.Request.QueryString["langid"], CultureInfo.InvariantCulture));
			}
			SearchExecutor searchExecutor = new SearchExecutor();
			resultTableCollection = searchExecutor.ExecuteQuery(keywordQuery);
		}
		string text = string.Empty;
		bool flag = false;
		using (ResultTable resultTable = resultTableCollection[ResultType.RelevantResults])
		{
			while (resultTable.Read())
			{
				string text2 = (string)resultTable["Path"];
				if (text2 == _strItem)
				{
					_DocProps[0]._Path = (string)resultTable["Path"];
					_DocProps[0]._Title = (string)resultTable["title"];
					_DocProps[0]._Language = (string)resultTable["language"];
					_DocProps[1]._Path = string.Empty;
					_DocProps[1]._Title = string.Empty;
					_DocProps[1]._Language = (string)resultTable["language"];
					text = (string)resultTable["rankdetail"];
					flag = true;
					break;
				}
			}
		}
		try
		{
			if (!flag)
			{
				throw new Exception("Requested document not returned in the query.");
			}
			_xml._xml = HttpUtility.HtmlEncode(text);
			RankLogParser rankLogParser = new RankLogParser(text);
			for (int i = 0; i < 2; i++)
			{
				if (rankLogParser.ScoreDetails[i] == null)
				{
					continue;
				}
				_DocProps[i]._ModelId = rankLogParser.ScoreDetails[i].ModelId;
				_DocProps[i]._Score = rankLogParser.ScoreDetails[i].Score;
				_DocProps[i]._OriginalScore = rankLogParser.ScoreDetails[i].OriginalScore;
				_DocProps[i]._ModelType = rankLogParser.ScoreDetails[i].ModelType;
				List<RenderableRankingFeature> list = new List<RenderableRankingFeature>();
				BM25 bM = null;
				foreach (RankingFeature rankingFeature in rankLogParser.ScoreDetails[i].RankingFeatures)
				{
					RenderableRankingFeature renderableRankingFeature = null;
					if (rankingFeature is BM25)
					{
						bM = (BM25)rankingFeature;
						renderableRankingFeature = new RenderableBM25F(bM);
					}
					else if (rankingFeature is BucketedStatic)
					{
						renderableRankingFeature = new RenderableBucketedStatic((BucketedStatic)rankingFeature);
					}
					else if (rankingFeature is Dynamic)
					{
						renderableRankingFeature = new RenderableDynamicFeature((Dynamic)rankingFeature);
					}
					else if (rankingFeature is StaticRank)
					{
						renderableRankingFeature = new RenderableStaticFeature((StaticRank)rankingFeature);
					}
					else if (rankingFeature is MinSpan)
					{
						renderableRankingFeature = new RenderableMinSpan((MinSpan)rankingFeature);
					}
					if (renderableRankingFeature != null)
					{
						list.Add(renderableRankingFeature);
					}
				}
				_RankingFeatures[i]._RankingFeatures = list;
				_Values[i]._bm25Feature = new RenderableBM25F(bM);
				_DocHits[i]._bm25Feature = new RenderableBM25F(bM);
				_DocProps[i]._iExternalDocId = bM.ExternalDocId;
				_DocProps[i]._iInternalDocId = bM.InternalDocId;
			}
		}
		catch (Exception ex)
		{
			_DocProps[0]._Title = "Error parsing ranklog XML: " + ex.Message;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		base.OnInit(e);
	}

	private void InitializeComponent()
	{
		base.Load += Page_Load;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

internal class RankLogParser
{
	public ScoreDetail[] ScoreDetails;

	public Guid ModelID;

	public string Version;

	public RankLogParser(string ranklogXML)
	{
		ScoreDetails = new ScoreDetail[2];
		ScoreDetails[0] = null;
		ScoreDetails[1] = null;
		ModelID = Guid.Empty;
		XmlReaderSettings settings = new XmlReaderSettings
		{
			CloseInput = true,
			XmlResolver = null,
			ProhibitDtd = true
		};
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(ranklogXML), settings))
		{
			xmlDocument.Load(reader);
		}
		ModelID = Guid.Parse(xmlDocument.DocumentElement.Attributes["id"].Value);
		Version = (xmlDocument.DocumentElement.HasAttribute("version") ? xmlDocument.DocumentElement.Attributes["version"].Value : string.Empty);
		XmlNodeList childNodes = xmlDocument.DocumentElement.SelectNodes("/rank_log")[0].ChildNodes;
		int num = 0;
		foreach (XmlNode item2 in childNodes)
		{
			if (item2.Name == "query")
			{
				continue;
			}
			ScoreDetails[num] = new ScoreDetail();
			ScoreDetails[num].ModelId = Guid.Parse(item2.Attributes["id"].Value);
			ScoreDetails[num].Score = float.Parse(item2.Attributes["rank_after"].Value);
			ScoreDetails[num].OriginalScore = float.Parse(item2.Attributes["rank_after"].Value);
			ScoreDetails[num].ModelType = ((item2.Attributes["type"].Value == "linear") ? "Linear" : "2-layer neural net");
			List<RankingFeature> list = new List<RankingFeature>();
			XmlNode xmlNode2 = item2["bm25"];
			XmlNode xmlNode3 = item2["stage_model"];
			XmlNode xmlNode4 = xmlNode3["bm25_feature"];
			if (xmlNode2 != null && xmlNode4 != null)
			{
				BM25 item = new BM25(xmlNode2, xmlNode3, xmlNode4);
				list.Add(item);
			}
			foreach (XmlNode childNode in item2.ChildNodes)
			{
				if (childNode.Name == "stage_model")
				{
					continue;
				}
				string featureNameFromXmlRankingFeature = RankingFeature.GetFeatureNameFromXmlRankingFeature(childNode);
				if (string.IsNullOrEmpty(featureNameFromXmlRankingFeature))
				{
					continue;
				}
				XmlNode xmlNode6 = null;
				foreach (XmlNode childNode2 in xmlNode3.ChildNodes)
				{
					if (childNode2.Attributes["name"] != null && childNode2.Attributes["name"].Value == featureNameFromXmlRankingFeature)
					{
						xmlNode6 = childNode2;
						break;
					}
				}
				if (xmlNode6 == null)
				{
					throw new Exception(string.Format("Ranking stage {0} feature {1} is not found in ranking model", item2.Attributes["id"].Value, featureNameFromXmlRankingFeature));
				}
				RankingFeature rankingFeature = null;
				try
				{
					switch (childNode.Name)
					{
					case "bucketed_static_feature":
						rankingFeature = new BucketedStatic(childNode, xmlNode3, xmlNode6);
						break;
					case "static_feature":
						rankingFeature = new StaticRank(childNode, xmlNode3, xmlNode6);
						break;
					case "proximity_feature":
						rankingFeature = new MinSpan(childNode, xmlNode3, xmlNode6);
						break;
					case "dynamic":
						rankingFeature = new Dynamic(childNode, xmlNode3, xmlNode6);
						break;
					}
				}
				catch
				{
					rankingFeature = null;
				}
				if (rankingFeature != null)
				{
					list.Add(rankingFeature);
				}
			}
			ScoreDetails[num].RankingFeatures = list;
			num++;
		}
	}
}

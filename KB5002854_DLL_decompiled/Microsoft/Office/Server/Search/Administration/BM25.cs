using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

internal class BM25 : RankingFeature
{
	private List<QueryTerm> _Terms;

	private float _Score;

	private int _iExternalDocId;

	private int _iInternalDocId;

	public List<QueryTerm> Terms => _Terms;

	public float Score => _Score;

	public int ExternalDocId => _iExternalDocId;

	public int InternalDocId => _iInternalDocId;

	public BM25(XmlNode xmlBM25, XmlNode xmlRankingModel, XmlNode xmlRankingModelBM25)
		: base(xmlBM25)
	{
		Dictionary<int, PropertyContext> dictionary = new Dictionary<int, PropertyContext>();
		XmlNodeList xmlNodeList = xmlBM25.SelectNodes("query_term");
		XmlNode xmlNode = xmlBM25["schema"];
		XmlNode xmlFeature = xmlBM25["final"];
		string value = xmlNode.Attributes["pid_mapping"].Value;
		char[] separator = new char[3] { '[', ']', ':' };
		string[] array = value.Split(separator);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim().Length != 0)
			{
				int num = int.Parse(array[i]);
				i += 3;
				int num2 = int.Parse(array[i]);
				i++;
				string strUpdateGroup = array[i];
				if (!dictionary.ContainsKey(num2))
				{
					dictionary.Add(num2, new PropertyContext(num2, num, strUpdateGroup));
				}
				else if (dictionary[num2].Pid > num)
				{
					dictionary.Remove(num2);
					dictionary.Add(num2, new PropertyContext(num2, num, strUpdateGroup));
				}
			}
		}
		SetFeatureValue(xmlFeature, xmlRankingModel, xmlRankingModelBM25);
		Dictionary<int, Bm25PropertyWeights> dictionary2 = new Dictionary<int, Bm25PropertyWeights>();
		XmlNodeList xmlNodeList2 = xmlRankingModelBM25.SelectNodes("property");
		foreach (XmlNode item in xmlNodeList2)
		{
			int key = int.Parse(item.Attributes["pid"].Value);
			float w = float.Parse(item.Attributes["w"].Value);
			float b = float.Parse(item.Attributes["b"].Value);
			dictionary2.Add(key, new Bm25PropertyWeights(w, b));
		}
		if (xmlNodeList.Count == 0)
		{
			SetFeatureValue(null, null, null);
		}
		_Score = float.Parse(xmlBM25["final"].Attributes["score"].Value);
		_Terms = new List<QueryTerm>();
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode xmlNode4 = item2["rank"];
			string value2 = item2.Attributes["term"].Value;
			float score = float.Parse(xmlNode4.Attributes["score"].Value);
			XmlNode xmlNode5 = item2["index"];
			int n = int.Parse(xmlNode5.Attributes["n"].Value);
			int n2 = int.Parse(xmlNode5.Attributes["N"].Value);
			float rW = float.Parse(xmlNode4.Attributes["term_weight"].Value);
			QueryTerm queryTerm = new QueryTerm(value2, score, n, n2, rW);
			Terms.Add(queryTerm);
			char[] separator2 = new char[1] { ' ' };
			float num3 = 0f;
			string[] array2 = xmlNode5.Attributes["avdl"].Value.Trim().Split(separator2);
			foreach (XmlNode item3 in xmlNode5.SelectNodes("group"))
			{
				if (item3.Attributes["ext_doc_id"] != null)
				{
					_iExternalDocId = int.Parse(item3.Attributes["ext_doc_id"].Value);
				}
				if (item3.Attributes["int_doc_id"] != null)
				{
					_iInternalDocId = int.Parse(item3.Attributes["int_doc_id"].Value);
				}
				if (item3.Attributes["tf_prime"] == null)
				{
					continue;
				}
				string value3 = item3.Attributes["id"].Value;
				float num4 = float.Parse(item3.Attributes["tf_prime"].Value);
				string[] array3 = item3.Attributes["tf"].Value.Trim().Split(separator2);
				string[] array4 = item3.Attributes["dl"].Value.Trim().Split(separator2);
				num3 += num4;
				foreach (int key2 in dictionary.Keys)
				{
					float num5 = float.Parse(array3[key2]);
					if (num5 != 0f)
					{
						int pid = dictionary[key2].Pid;
						float w2 = dictionary2[pid].W;
						float tfw = num5 * w2;
						float num6 = float.Parse(array4[key2]);
						float num7 = float.Parse(array2[key2]);
						float num8 = num6 / num7;
						float b2 = dictionary2[pid].B;
						float num9 = 1f - b2 + b2 * num8;
						float tfnorm = num5 / num9;
						Pid pid2 = new Pid(value3, key2, pid, w2, num5, tfw, num6, num7, num8, num9, tfnorm, b2);
						queryTerm.AddPid(pid2);
					}
				}
			}
			queryTerm.TFW = num3;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.Classification;

public class InMemoryClassificationRuleStore : IClassificationRuleStore, IRulePackageLoader
{
	private class RulePackDetails
	{
		public string PublisherName { get; set; }

		public string RulePackageName { get; set; }

		public string RulePackageDesc { get; set; }
	}

	private const string RulePackageTag = "RulePackage";

	private const string RecommendedConfidenceAttributeName = "recommendedConfidence";

	private const string ThresholdConfidenceLevelAttributeName = "thresholdConfidenceLevel";

	private const string FingerprintThresholdAttributeName = "threshold";

	private Dictionary<Guid, RuleDefinitionDetails> ruleDefinitionDetailsTable;

	private List<RULE_PACKAGE_DETAILS> rulePackageDetails;

	public InMemoryClassificationRuleStore(IEnumerable<Stream> rulePackStreams)
	{
		if (rulePackStreams == null)
		{
			throw new ArgumentNullException("rulePackStreams");
		}
		if (rulePackStreams.Count() == 0)
		{
			throw new ArgumentException("rulePackStreams should contain one stream.");
		}
		Initialize(new Dictionary<Guid, IEnumerable<Stream>> { 
		{
			ClassificationUtils.OobRulePackId,
			rulePackStreams
		} });
	}

	public InMemoryClassificationRuleStore(IDictionary<Guid, IEnumerable<Stream>> rulePackStreams)
	{
		Initialize(rulePackStreams);
	}

	protected InMemoryClassificationRuleStore()
	{
	}

	public RULE_PACKAGE_DETAILS[] GetRulePackageDetails(IClassificationItem classificationItem)
	{
		return rulePackageDetails.ToArray();
	}

	public RuleDefinitionDetails GetRuleDetails(string ruleId, string localeName)
	{
		RuleDefinitionDetails ruleDefinitionDetails = ClassificationUtils.ValidateRuleId(ruleId, ruleDefinitionDetailsTable);
		if (ruleDefinitionDetails == null)
		{
			throw new ClassificationRuleStorePermanentException($"rule with ID '{ruleId}' can't be found!", null, isPerObjectException: true);
		}
		if (string.IsNullOrWhiteSpace(localeName))
		{
			return ruleDefinitionDetails;
		}
		string text = ruleDefinitionDetails.LocalizableDetails.Keys.FirstOrDefault((string p) => p.Equals(localeName, StringComparison.OrdinalIgnoreCase));
		if (text == null)
		{
			text = ruleDefinitionDetails.LocalizableDetails.Keys.FirstOrDefault((string p) => p.StartsWith(localeName, StringComparison.OrdinalIgnoreCase) || localeName.StartsWith(p, StringComparison.OrdinalIgnoreCase));
		}
		if (text != null)
		{
			ruleDefinitionDetails.LocalizableDetails = new Dictionary<string, CLASSIFICATION_DEFINITION_DETAILS> { 
			{
				text,
				ruleDefinitionDetails.LocalizableDetails[text]
			} };
		}
		else
		{
			ruleDefinitionDetails.LocalizableDetails = null;
		}
		return ruleDefinitionDetails;
	}

	public IDictionary<Guid, string> GetLocalizedRuleNames(CultureInfo culture)
	{
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		if (ruleDefinitionDetailsTable != null)
		{
			foreach (RuleDefinitionDetails value in ruleDefinitionDetailsTable.Values)
			{
				CLASSIFICATION_DEFINITION_DETAILS localizedValue = PolicyUtils.GetLocalizedValue(value.LocalizableDetails, culture);
				if (!string.IsNullOrEmpty(localizedValue.DefinitionName))
				{
					dictionary.Add(value.RuleId, localizedValue.DefinitionName);
				}
			}
		}
		return dictionary;
	}

	public IEnumerable<RuleDefinitionDetails> GetAllRuleDetails(bool loadLocalizableData)
	{
		List<RuleDefinitionDetails> list = new List<RuleDefinitionDetails>((ruleDefinitionDetailsTable != null) ? ruleDefinitionDetailsTable.Count : 0);
		if (ruleDefinitionDetailsTable != null && ruleDefinitionDetailsTable.Any())
		{
			foreach (RuleDefinitionDetails value in ruleDefinitionDetailsTable.Values)
			{
				RuleDefinitionDetails ruleDefinitionDetails = value.Clone();
				if (!loadLocalizableData)
				{
					ruleDefinitionDetails.LocalizableDetails = null;
				}
				list.Add(ruleDefinitionDetails);
			}
		}
		return list;
	}

	public bool IsRuleDisabled(string ruleId)
	{
		throw new NotImplementedException();
	}

	public void GetRulePackages(uint ulRulePackageRequestDetailsSize, RULE_PACKAGE_REQUEST_DETAILS[] rulePackageRequestDetails)
	{
		throw new NotImplementedException("GetRulePackages is not implemented yet!");
	}

	public void GetUpdatedRulePackageInfo(uint ulRulePackageTimestampDetailsSize, RULE_PACKAGE_TIMESTAMP_DETAILS[] rulePackageTimestampDetails)
	{
		throw new NotImplementedException("GetUpdatedRulePackageInfo is not implemented yet!");
	}

	public string[] GetRulePackageIds(Guid tenantId)
	{
		throw new NotImplementedException("GetRulePackageIds is not implemented yet!");
	}

	internal static Tuple<RULE_PACKAGE_DETAILS, Dictionary<Guid, RuleDefinitionDetails>> ParseRulePackXml(XmlReader reader, string rulePackageSetIdString)
	{
		RULE_PACKAGE_DETAILS item = default(RULE_PACKAGE_DETAILS);
		Dictionary<Guid, RuleDefinitionDetails> dictionary = new Dictionary<Guid, RuleDefinitionDetails>();
		Dictionary<string, RulePackDetails> dictionary2 = new Dictionary<string, RulePackDetails>();
		string text = "en";
		while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.LocalName.Equals("RulePackage")))
		{
			if (reader.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			switch (reader.LocalName)
			{
			case "RulePack":
				item.RulePackageID = reader.GetAttribute("id");
				break;
			case "Details":
				text = reader.GetAttribute("defaultLangCode");
				break;
			case "LocalizedDetails":
			{
				string attribute4 = reader.GetAttribute("langcode");
				if (attribute4 != null)
				{
					dictionary2.Add(attribute4, new RulePackDetails());
					reader.ReadToFollowing("PublisherName");
					dictionary2[attribute4].PublisherName = GetTextNodeValue(reader);
					reader.ReadToFollowing("Name");
					dictionary2[attribute4].RulePackageName = GetTextNodeValue(reader);
					reader.ReadToFollowing("Description");
					dictionary2[attribute4].RulePackageDesc = GetTextNodeValue(reader);
				}
				break;
			}
			case "Entity":
			{
				Tuple<Guid, RuleDefinitionDetails> tuple3 = ParseRule(reader, "recommendedConfidence");
				dictionary[tuple3.Item1] = tuple3.Item2;
				break;
			}
			case "Affinity":
			{
				Tuple<Guid, RuleDefinitionDetails> tuple2 = ParseRule(reader, "thresholdConfidenceLevel");
				dictionary[tuple2.Item1] = tuple2.Item2;
				break;
			}
			case "Fingerprint":
			{
				Tuple<Guid, RuleDefinitionDetails> tuple = ParseRule(reader, "threshold");
				dictionary[tuple.Item1] = tuple.Item2;
				break;
			}
			case "Resource":
			{
				string attribute = reader.GetAttribute("idRef");
				if (string.IsNullOrWhiteSpace(attribute))
				{
					break;
				}
				Guid key = Guid.Parse(attribute);
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				while (reader.LocalName != "Description")
				{
					reader.Read();
					if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "Name")
					{
						string attribute2 = reader.GetAttribute("langcode");
						dictionary3[attribute2] = GetTextNodeValue(reader).Trim();
					}
				}
				while (reader.LocalName != "Resource")
				{
					if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "Description")
					{
						string attribute3 = reader.GetAttribute("langcode");
						dictionary4[attribute3] = GetTextNodeValue(reader).Trim();
					}
					reader.Read();
				}
				string localizedValue = PolicyUtils.GetLocalizedValue(dictionary3);
				string localizedValue2 = PolicyUtils.GetLocalizedValue(dictionary4);
				Dictionary<string, KeyValuePair<string, string>> dictionary5 = new Dictionary<string, KeyValuePair<string, string>>();
				foreach (string nameLang in dictionary3.Keys)
				{
					string text2 = null;
					string key2 = dictionary3[nameLang];
					string text3 = null;
					if (dictionary4.ContainsKey(nameLang))
					{
						text2 = nameLang;
						text3 = dictionary4[text2];
					}
					else
					{
						bool nameHasSubLang = false;
						string text4 = dictionary4.Keys.FirstOrDefault(delegate(string p)
						{
							if (nameLang.StartsWith(p, StringComparison.OrdinalIgnoreCase))
							{
								nameHasSubLang = true;
								return true;
							}
							if (p.StartsWith(nameLang, StringComparison.OrdinalIgnoreCase))
							{
								nameHasSubLang = false;
								return true;
							}
							return false;
						});
						if (text4 != null)
						{
							text2 = (nameHasSubLang ? nameLang : text4);
							text3 = dictionary4[text4];
						}
						else
						{
							text2 = nameLang;
							text3 = localizedValue2;
						}
					}
					dictionary5[text2] = new KeyValuePair<string, string>(key2, text3);
				}
				foreach (string descLang in dictionary4.Keys)
				{
					if (!dictionary3.ContainsKey(descLang) && !dictionary3.Keys.Any((string p) => p.StartsWith(descLang, StringComparison.OrdinalIgnoreCase) || descLang.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
					{
						dictionary5[descLang] = new KeyValuePair<string, string>(localizedValue, dictionary4[descLang]);
					}
				}
				IDictionary<string, CLASSIFICATION_DEFINITION_DETAILS> dictionary6 = new Dictionary<string, CLASSIFICATION_DEFINITION_DETAILS>();
				foreach (string lang in dictionary5.Keys)
				{
					string text5 = lang;
					if (!dictionary2.ContainsKey(text5))
					{
						text5 = dictionary2.Keys.FirstOrDefault((string p) => p.StartsWith(lang, StringComparison.OrdinalIgnoreCase) || lang.StartsWith(p, StringComparison.OrdinalIgnoreCase));
						if (text5 == null)
						{
							text5 = text;
						}
					}
					dictionary6[lang] = new CLASSIFICATION_DEFINITION_DETAILS
					{
						PublisherName = dictionary2[text5].PublisherName,
						RulePackageName = dictionary2[text5].RulePackageName,
						RulePackageDesc = dictionary2[text5].RulePackageDesc,
						DefinitionName = dictionary5[lang].Key,
						Description = dictionary5[lang].Value
					};
				}
				if (dictionary.ContainsKey(key))
				{
					dictionary[key].LocalizableDetails = dictionary6;
				}
				break;
			}
			}
		}
		item.RulePackageSetID = rulePackageSetIdString;
		item.RuleIDs = new string[dictionary.Count];
		int num = 0;
		foreach (Guid key3 in dictionary.Keys)
		{
			item.RuleIDs[num] = key3.ToString();
			num++;
		}
		return new Tuple<RULE_PACKAGE_DETAILS, Dictionary<Guid, RuleDefinitionDetails>>(item, dictionary);
	}

	internal static Tuple<List<RULE_PACKAGE_DETAILS>, Dictionary<Guid, RuleDefinitionDetails>> ParseRuleDefinitionXml(XmlReader reader, Guid rulePackageSetId)
	{
		List<RULE_PACKAGE_DETAILS> list = new List<RULE_PACKAGE_DETAILS>(4);
		Dictionary<Guid, RuleDefinitionDetails> dictionary = new Dictionary<Guid, RuleDefinitionDetails>();
		while (reader.Read())
		{
			if (reader.NodeType == XmlNodeType.Element && reader.LocalName.Equals("RulePackage"))
			{
				Tuple<RULE_PACKAGE_DETAILS, Dictionary<Guid, RuleDefinitionDetails>> tuple = ParseRulePackXml(reader, rulePackageSetId.ToString("D"));
				list.Add(tuple.Item1);
				dictionary = dictionary.Concat(tuple.Item2).ToDictionary((KeyValuePair<Guid, RuleDefinitionDetails> x) => x.Key, (KeyValuePair<Guid, RuleDefinitionDetails> x) => x.Value);
			}
		}
		return new Tuple<List<RULE_PACKAGE_DETAILS>, Dictionary<Guid, RuleDefinitionDetails>>(list, dictionary);
	}

	internal static Tuple<Guid, RuleDefinitionDetails> ParseRule(XmlReader reader, string attributeName)
	{
		Guid guid = Guid.Parse(reader.GetAttribute("id"));
		string attribute = reader.GetAttribute(attributeName);
		int recommendedConfidence = (string.IsNullOrWhiteSpace(attribute) ? 85 : int.Parse(attribute));
		return new Tuple<Guid, RuleDefinitionDetails>(guid, new RuleDefinitionDetails
		{
			RuleId = guid,
			RecommendedConfidence = recommendedConfidence
		});
	}

	protected void Initialize(IDictionary<Guid, IEnumerable<Stream>> rulePackStreams)
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("rulePackStreams", rulePackStreams);
		rulePackageDetails = new List<RULE_PACKAGE_DETAILS>(4);
		ruleDefinitionDetailsTable = new Dictionary<Guid, RuleDefinitionDetails>();
		foreach (KeyValuePair<Guid, IEnumerable<Stream>> rulePackStream in rulePackStreams)
		{
			Guid key = rulePackStream.Key;
			IEnumerable<Stream> value = rulePackStream.Value;
			foreach (Stream item in value)
			{
				using XmlReader reader = XmlReader.Create(item, new XmlReaderSettings
				{
					DtdProcessing = DtdProcessing.Prohibit
				});
				Tuple<List<RULE_PACKAGE_DETAILS>, Dictionary<Guid, RuleDefinitionDetails>> tuple = ParseRuleDefinitionXml(reader, key);
				rulePackageDetails.AddRange(tuple.Item1);
				foreach (KeyValuePair<Guid, RuleDefinitionDetails> item2 in tuple.Item2)
				{
					if (!ruleDefinitionDetailsTable.ContainsKey(item2.Key))
					{
						ruleDefinitionDetailsTable.Add(item2.Key, item2.Value);
					}
				}
			}
		}
	}

	private static string GetTextNodeValue(XmlReader reader)
	{
		while (reader.NodeType != XmlNodeType.Text)
		{
			reader.Read();
		}
		return reader.Value;
	}
}

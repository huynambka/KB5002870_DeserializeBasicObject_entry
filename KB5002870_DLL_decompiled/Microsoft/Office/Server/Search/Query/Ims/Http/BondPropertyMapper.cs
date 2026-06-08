using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.Bond;
using Microsoft.SubstrateSearch.Api.DataSchemas.Search.V1;
using SubstrateSearch.Spo;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal static class BondPropertyMapper
{
	internal static KeywordQueryProperties MapSpoKeywordQueryProperties(byte[] data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected O, but got Unknown
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Expected I4, but got Unknown
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Invalid comparison between Unknown and I4
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Expected I4, but got Unknown
		SpoSearchProperties val = DeserializeProperties(data);
		KeywordQueryProperties val2 = new KeywordQueryProperties();
		val2.CollapseSpecification = val.CollapseSpecification;
		val2.EnableSorting = val.EnableSorting;
		val2.EnableFQL = val.EnableFql;
		((QueryProperties)val2).EnableStemming = val.EnableStemming;
		((QueryProperties)val2).EnableInterleaving = val.EnableInterleaving;
		((QueryProperties)val2).EnableNicknames = val.EnableNicknames;
		((QueryProperties)val2).EnableOrderingHitHighlightedProperty = val.EnableOrderingHitHighlightedProperty;
		((QueryProperties)val2).EnablePhonetic = val.EnablePhonetic;
		((QueryProperties)val2).EnableQueryRules = val.EnableQueryRules;
		val2.TrimDuplicatesIncludeId = val.TrimDuplicatesIncludeId;
		((QueryProperties)val2).TrimDuplicates = val.TrimDuplicates ?? true;
		((QueryProperties)val2).BlockDedupeMode = val.BlockDedupeMode;
		((QueryProperties)val2).BypassResultTypes = val.BypassResultTypes;
		((QueryProperties)val2).GenerateBlockRankLog = val.GenerateBlockRankLog;
		((QueryProperties)val2).UseOLSQuery = val.UseOLSQuery;
		((QueryProperties)val2).DesiredSnippetLength = val.DesiredSnippetLength;
		((QueryProperties)val2).MaxSnippetLength = val.MaxSnippetLength;
		((QueryProperties)val2).QueryText = val.Querytext;
		((QueryProperties)val2).StartRow = Convert.ToInt32(val.StartRow ?? 0);
		((QueryProperties)val2).RowLimit = Convert.ToInt32(val.RowLimit ?? 50);
		((QueryProperties)val2).OLSQuerySession = val.OLSQuerySession;
		((QueryProperties)val2).TotalRowsExactMinimum = val.TotalRowsExactMinimum;
		((QueryProperties)val2).HitHighlightedMultivaluePropertyLimit = val.HitHighlightedMultivaluePropertyLimit;
		((QueryProperties)val2).RowsPerPage = val.RowsPerPage;
		((QueryProperties)val2).SummaryLength = val.SummaryLength;
		((QueryProperties)val2).Timeout = val.Timeout;
		val2.HiddenConstraints = val.HiddenConstraints;
		((QueryProperties)val2).UILanguage = val.UILanguage;
		((QueryProperties)val2).QueryTemplate = val.QueryTemplate;
		((QueryProperties)val2).ImpressionID = val.ImpressionId;
		((QueryProperties)val2).TimeZoneID = val.TimeZoneId;
		if (val.Culture != 0)
		{
			((QueryProperties)val2).Culture = new CultureInfo(val.Culture);
		}
		if (val.HitHighlightedProperties != null)
		{
			((QueryProperties)val2).HitHighlightedProperties = new StringCollection();
			foreach (string hitHighlightedProperty in val.HitHighlightedProperties)
			{
				((QueryProperties)val2).HitHighlightedProperties.Add(hitHighlightedProperty);
			}
		}
		if (val.RefinementFilters != null)
		{
			val2.RefinementFilters = new StringCollection();
			foreach (string refinementFilter in val.RefinementFilters)
			{
				val2.RefinementFilters.Add(refinementFilter);
			}
		}
		if (val.RefinersList != null)
		{
			val2.Refiners = string.Join(",", val.RefinersList);
		}
		if (val.ReorderingRules != null)
		{
			val2.ReorderingRules = new ReorderingRuleCollection();
			foreach (ReorderingRule reorderingRule in val.ReorderingRules)
			{
				ReorderingRule val3 = new ReorderingRule();
				val3.Boost = reorderingRule.Boost;
				val3.MatchType = (ReorderingRuleMatchType)reorderingRule.MatchType;
				val3.MatchValue = reorderingRule.MatchValue;
				ReorderingRule val4 = val3;
				val2.ReorderingRules.Add(val4);
			}
		}
		if (val.SelectProperties != null)
		{
			val2.SelectProperties = new StringCollection();
			foreach (string selectProperty in val.SelectProperties)
			{
				val2.SelectProperties.Add(selectProperty);
			}
		}
		if (val.SortList != null)
		{
			val2.SortList = new SortCollection();
			foreach (SpoSortEntry sort in val.SortList)
			{
				val2.SortList.Add(sort.Property, (SortDirection)sort.SortDirection);
			}
		}
		if (val.Properties != null)
		{
			foreach (KeyValuePair<string, Bonded<SpoProperty>> property in val.Properties)
			{
				string key = property.Key;
				SpoValueType valueType = property.Value.Value.ValueType;
				SpoValueType val5 = valueType;
				switch ((int)val5)
				{
				default:
				{
					if ((int)val5 != 7)
					{
						break;
					}
					SpoStringArrayProperty value4 = property.Value.Cast<SpoStringArrayProperty>().Value;
					((QueryProperties)val2)[key] = new List<string>(value4.Value.ToArray());
					continue;
				}
				case 1:
				{
					SpoInt32Property value3 = property.Value.Cast<SpoInt32Property>().Value;
					((QueryProperties)val2)[key] = value3.Value ?? 0;
					continue;
				}
				case 4:
				{
					SpoBooleanProperty value2 = property.Value.Cast<SpoBooleanProperty>().Value;
					((QueryProperties)val2)[key] = value2.Value ?? false;
					continue;
				}
				case 0:
				{
					SpoStringProperty value = property.Value.Cast<SpoStringProperty>().Value;
					((QueryProperties)val2)[key] = value.Value;
					continue;
				}
				case 2:
				case 3:
					break;
				}
				throw new ArgumentException("Unsupported bond property value type: " + valueType);
			}
		}
		if (val.SourceId != null)
		{
			((QueryProperties)val2).SourceId = new Guid(val.SourceId);
		}
		if (val.SpSiteId != null)
		{
			((QueryProperties)val2).SiteId = new Guid(val.SpSiteId.Bytes.ToArray());
		}
		if (val.SpWebId != null)
		{
			((QueryProperties)val2).WebId = new Guid(val.SpWebId.Bytes.ToArray());
		}
		if (val.RankingModelId != null)
		{
			((QueryProperties)val2).RankingModelId = val.RankingModelId;
		}
		if (val.Groups != null)
		{
			List<Guid> list = new List<Guid>();
			foreach (Guid groupId in val.Groups.groupIds)
			{
				list.Add(new Guid(groupId.Bytes.ToArray()));
			}
			((QueryProperties)val2)["GroupIdClaims"] = list;
		}
		((QueryProperties)val2)["WarmupMode"] = (int)val.WarmupMode;
		return val2;
	}

	private static SpoSearchProperties DeserializeProperties(byte[] data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		CompactBinaryProtocolReader val = new CompactBinaryProtocolReader(data);
		try
		{
			SpoSearchProperties val2 = new SpoSearchProperties();
			val2.Read((IProtocolReader)(object)val);
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}

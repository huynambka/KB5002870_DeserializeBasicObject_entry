using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public sealed class QueryTreeWordBreaker : IDisposable
{
	private class QueryWordBreakerConsumerWildcard : IWordBreakerConsumer
	{
		private class Token
		{
			public string tokenForm;

			public WordBreakerOutput originalToken;

			public bool isNormalized;
		}

		private bool isPhrase;

		private long phraseEndPos;

		private QueryTreeModifier tree;

		private StringNode stringNode;

		private readonly float weight;

		private bool prefixAllQueryTerms;

		private bool expandSegments;

		private bool normalizeDateTokensInPhrases;

		private Token delayedToken;

		internal List<QueryWordBreakerOutput> AltTokens { get; private set; }

		internal List<QueryWordBreakerOutput> Tokens { get; private set; }

		internal int TokenCount { get; private set; }

		internal bool ExpandAsDecomposition { get; private set; }

		internal QueryWordBreakerConsumerWildcard(float weight)
		{
			this.weight = weight;
			Tokens = new List<QueryWordBreakerOutput>();
			AltTokens = new List<QueryWordBreakerOutput>();
			TokenCount = 0;
		}

		internal void Reset(QueryTreeModifier queryTree, StringNode stringNodeParam, bool expandSegments, bool prefixAllQueryTerms = false, bool normalizeDateTokensInPhrases = true)
		{
			AltTokens.Clear();
			Tokens.Clear();
			TokenCount = 0;
			phraseEndPos = 0L;
			isPhrase = false;
			ExpandAsDecomposition = false;
			tree = queryTree;
			stringNode = stringNodeParam;
			this.expandSegments = expandSegments;
			delayedToken = null;
			this.prefixAllQueryTerms = prefixAllQueryTerms;
			this.normalizeDateTokensInPhrases = normalizeDateTokensInPhrases;
		}

		public bool OnToken(WordBreakerOutput token)
		{
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			TokenCount++;
			if (TokenCount == 1)
			{
				phraseEndPos = token.Start;
			}
			if (token.Start >= phraseEndPos)
			{
				tree.ExpandStringNode((TreeNode)(object)stringNode, AltTokens, Tokens, ExpandAsDecomposition, prefixAllQueryTerms);
				phraseEndPos = 0L;
				isPhrase = false;
				ExpandAsDecomposition = false;
				AltTokens.Clear();
				Tokens.Clear();
			}
			bool flag = token.End < stringNode.Text.Length && WildCardSearch.IsWildCardCharacter(stringNode.Text[token.End]);
			bool flag2 = token.Start > 0 && WildCardSearch.IsWildCardCharacter(stringNode.Text[token.Start - 1]);
			bool flag3 = flag2 || flag;
			bool flag4 = false;
			if (token.WordBreakerOutputType == WordBreakerOutputType.AlternativeWord && !flag3)
			{
				flag4 = WildCardSearch.IsWildCard(stringNode.Text, token.Start, token.End - 1);
			}
			bool isNormalized = WordBreakerUtils.IsNormalized(token.TypeMask) && !QueryWordBreakerConsumer.DeNormalizeSegmentNumToken(token);
			string text = ((!string.IsNullOrEmpty(token.OutputForm) && !QueryWordBreakerConsumer.DeNormalizeSegmentNumToken(token)) ? token.OutputForm : stringNode.Text.Substring(token.Start, token.End - token.Start));
			if (delayedToken != null && flag2 && token.Start - 1 == delayedToken.originalToken.End)
			{
				text = delayedToken.tokenForm + text;
				token.Start = delayedToken.originalToken.Start;
				flag2 = false;
				delayedToken = null;
				if (flag)
				{
					throw new EvaluationException("Illegal wildcard patterns in query near " + delayedToken.tokenForm + "*" + text);
				}
			}
			Flush();
			string text2 = (flag2 ? "*" : string.Empty);
			string text3 = (flag ? "*" : string.Empty);
			text = text2 + text + text3;
			if (flag)
			{
				delayedToken = new Token
				{
					tokenForm = text,
					originalToken = token,
					isNormalized = isNormalized
				};
				return true;
			}
			if (token.WordBreakerOutputType == WordBreakerOutputType.Word)
			{
				EnlistOutput(Tokens, new QueryWordBreakerOutput(text + (flag3 ? "*" : string.Empty), flag3 || flag4, isNormalized, token.Start, token.End, weight), token);
			}
			else
			{
				if (!isPhrase)
				{
					phraseEndPos = token.End;
					isPhrase = true;
				}
				EnlistOutput(AltTokens, new QueryWordBreakerOutput(text + (flag3 ? "*" : string.Empty), flag3 || flag4, isNormalized, token.Start, token.End, weight), token);
			}
			return true;
		}

		public bool Flush()
		{
			if (delayedToken != null)
			{
				WordBreakerOutput originalToken = delayedToken.originalToken;
				string tokenForm = delayedToken.tokenForm;
				if (originalToken.WordBreakerOutputType == WordBreakerOutputType.Word)
				{
					EnlistOutput(Tokens, new QueryWordBreakerOutput(tokenForm, isWildCard: true, delayedToken.isNormalized, originalToken.Start, originalToken.End, weight), originalToken);
				}
				else
				{
					if (!isPhrase)
					{
						phraseEndPos = originalToken.End;
						isPhrase = true;
					}
					EnlistOutput(AltTokens, new QueryWordBreakerOutput(tokenForm + "*", isWildCard: true, delayedToken.isNormalized, originalToken.Start, originalToken.End, weight), originalToken);
				}
				delayedToken = null;
			}
			return true;
		}

		private void EnlistOutput(List<QueryWordBreakerOutput> tokenList, QueryWordBreakerOutput output, WordBreakerOutput token)
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			output.IsPhrase = WordBreakerUtils.GetTokenType(token.TypeMask) == WordBreakerUtils.TokenType.Phrase;
			if (WordBreakerUtils.GetTokenType(token.TypeMask) == WordBreakerUtils.TokenType.Segment)
			{
				if (AltTokens.Count > 0)
				{
					QueryWordBreakerOutput value = AltTokens.Last();
					int start = value.Start;
					int num = AltTokens.Count - 1;
					while (value.Start == start)
					{
						if (token.WordBreakerOutputType == WordBreakerOutputType.Word)
						{
							value.LengthOfSegment++;
						}
						AltTokens[num] = value;
						num--;
						if (num < 0)
						{
							break;
						}
						value = AltTokens[num];
					}
				}
				if (expandSegments && token.WordBreakerOutputType == WordBreakerOutputType.Word && AltTokens.Last().IsPhrase)
				{
					tokenList.Add(output);
					if (8 == (token.TypeMask & 0xFFFF))
					{
						ExpandAsDecomposition = true;
					}
				}
			}
			else if ((int)stringNode.Mode != 0 || (65537 != (token.TypeMask & 0xFFFFFF) && (33619970 != (token.TypeMask & 0xFFFFFFF) || normalizeDateTokensInPhrases)))
			{
				tokenList.Add(output);
			}
		}
	}

	private class QueryWordBreakerConsumer : IWordBreakerConsumer
	{
		private bool isPhrase;

		private long phraseEndPos;

		private QueryTreeModifier tree;

		private StringNode stringNode;

		private readonly float weight;

		private bool prefixAllQueryTerms;

		private bool expandSegments;

		private bool normalizeDateTokensInPhrases;

		internal List<QueryWordBreakerOutput> AltTokens { get; private set; }

		internal List<QueryWordBreakerOutput> Tokens { get; private set; }

		internal int TokenCount { get; private set; }

		internal bool ExpandAsDecomposition { get; private set; }

		internal QueryWordBreakerConsumer(float weight)
		{
			this.weight = weight;
			AltTokens = new List<QueryWordBreakerOutput>();
			Tokens = new List<QueryWordBreakerOutput>();
			TokenCount = 0;
		}

		internal void Reset(QueryTreeModifier queryTree, StringNode stringNodeParam, bool expandSegments, bool prefixAllQueryTerms = false, bool normalizeDateTokensInPhrases = true)
		{
			AltTokens.Clear();
			Tokens.Clear();
			TokenCount = 0;
			phraseEndPos = 0L;
			isPhrase = false;
			ExpandAsDecomposition = false;
			tree = queryTree;
			stringNode = stringNodeParam;
			this.expandSegments = expandSegments;
			this.prefixAllQueryTerms = prefixAllQueryTerms;
			this.normalizeDateTokensInPhrases = normalizeDateTokensInPhrases;
		}

		public static bool DeNormalizeSegmentNumToken(WordBreakerOutput token)
		{
			return (token.TypeMask & 0xFFFFFFFFu) == 16842753;
		}

		public bool OnToken(WordBreakerOutput token)
		{
			TokenCount++;
			if (TokenCount == 1)
			{
				phraseEndPos = token.Start;
			}
			if (token.Start >= phraseEndPos)
			{
				tree.ExpandStringNode((TreeNode)(object)stringNode, AltTokens, Tokens, ExpandAsDecomposition, prefixAllQueryTerms);
				phraseEndPos = 0L;
				isPhrase = false;
				ExpandAsDecomposition = false;
				AltTokens.Clear();
				Tokens.Clear();
			}
			bool flag = WildCardSearch.IsWildCard(stringNode.Text, token.Start, token.End);
			bool isNormalized = WordBreakerUtils.IsNormalized(token.TypeMask) && !DeNormalizeSegmentNumToken(token);
			string text = ((!string.IsNullOrEmpty(token.OutputForm) && !DeNormalizeSegmentNumToken(token)) ? token.OutputForm : stringNode.Text.Substring(token.Start, token.End - token.Start));
			if (token.WordBreakerOutputType == WordBreakerOutputType.Word)
			{
				EnlistOutput(Tokens, new QueryWordBreakerOutput(text + (flag ? "*" : string.Empty), flag, isNormalized, token.Start, token.End, weight), token);
			}
			else
			{
				if (!isPhrase)
				{
					phraseEndPos = token.End;
					isPhrase = true;
				}
				EnlistOutput(AltTokens, new QueryWordBreakerOutput(text + (flag ? "*" : string.Empty), flag, isNormalized, token.Start, token.End, weight), token);
			}
			return true;
		}

		public bool Flush()
		{
			return true;
		}

		private void EnlistOutput(List<QueryWordBreakerOutput> tokenList, QueryWordBreakerOutput output, WordBreakerOutput token)
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			output.IsPhrase = WordBreakerUtils.GetTokenType(token.TypeMask) == WordBreakerUtils.TokenType.Phrase;
			if (WordBreakerUtils.GetTokenType(token.TypeMask) == WordBreakerUtils.TokenType.Segment)
			{
				if (AltTokens.Count > 0)
				{
					QueryWordBreakerOutput value = AltTokens.Last();
					int start = value.Start;
					int num = AltTokens.Count - 1;
					while (value.Start == start)
					{
						if (token.WordBreakerOutputType == WordBreakerOutputType.Word)
						{
							value.LengthOfSegment++;
						}
						AltTokens[num] = value;
						num--;
						if (num < 0)
						{
							break;
						}
						value = AltTokens[num];
					}
				}
				if (expandSegments && token.WordBreakerOutputType == WordBreakerOutputType.Word && AltTokens.Last().IsPhrase)
				{
					tokenList.Add(output);
					if (8 == (token.TypeMask & 0xFFFF))
					{
						ExpandAsDecomposition = true;
					}
				}
			}
			else if ((int)stringNode.Mode != 0 || (65537 != (token.TypeMask & 0xFFFFFF) && (33619970 != (token.TypeMask & 0xFFFFFFF) || normalizeDateTokensInPhrases)))
			{
				tokenList.Add(output);
			}
		}
	}

	private static readonly string ComponentName = typeof(QueryTreeWordBreaker).FullName;

	private static readonly WordBreakerService WbService = WordBreakerService.Instance;

	private WordBreakerContext wordBreakerContext;

	private readonly QueryWordBreakerConsumer consumer;

	private readonly QueryWordBreakerConsumerWildcard wildcardConsumer;

	public QueryTreeWordBreaker(float weight)
	{
		wordBreakerContext = WbService.CreateWordBreakerContext();
		consumer = new QueryWordBreakerConsumer(weight);
		wildcardConsumer = new QueryWordBreakerConsumerWildcard(weight);
	}

	public bool ProcessQueryTree(string language, TreeNode tree, bool isEDiscovery, bool prefixAllQueryTerms = false, bool normalizeDateTokensInPhrases = true)
	{
		return ProcessQueryTree(null, null, null, Guid.Empty, Guid.Empty, language, tree, isEDiscovery, prefixAllQueryTerms, normalizeDateTokensInPhrases);
	}

	public bool ProcessQueryTree(Func<string, string, Guid, Guid, bool> isExpandSegmentsEnabled, Func<string, string, Guid, Guid, bool> isLanguageNeutralWordBreakerEnabled, string indexSystem, Guid tenantId, Guid siteCollectionId, string language, TreeNode tree, bool isEDiscovery, bool prefixAllQueryTerms = false, bool normalizeDateTokensInPhrases = true)
	{
		bool expandSegmentsUnderNear = false;
		QueryTreeModifier queryTree = new QueryTreeModifier(tree);
		if (!isEDiscovery || !VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-625706610)))
		{
			return queryTree.StringNodes.All((TreeNode stringNode) => ProcessStringNode(isExpandSegmentsEnabled, isLanguageNeutralWordBreakerEnabled, indexSystem, tenantId, siteCollectionId, language, queryTree, stringNode, expandSegmentsUnderNear, prefixAllQueryTerms, normalizeDateTokensInPhrases));
		}
		return queryTree.StringNodes.All((TreeNode stringNode) => ProcessStringNodeWithFullWildcardSupport(isExpandSegmentsEnabled, isLanguageNeutralWordBreakerEnabled, indexSystem, tenantId, siteCollectionId, language, queryTree, stringNode, expandSegmentsUnderNear, prefixAllQueryTerms, normalizeDateTokensInPhrases));
	}

	internal bool ProcessStringNode(Func<string, string, Guid, Guid, bool> isExpandSegmentsEnabled, Func<string, string, Guid, Guid, bool> isLanguageNeutralWordBreakerEnabled, string indexSystem, Guid tenantId, Guid siteCollectionId, string language, QueryTreeModifier queryTree, TreeNode stringNode, bool expandSegmentsUnderNear, bool prefixAllQueryTerms = false, bool normalizeDateTokensInPhrases = true)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		StringNode val = (StringNode)(object)((stringNode is StringNode) ? stringNode : null);
		if (val == null)
		{
			throw new EvaluationException("Invalid StringNode encountered on query tree. StringNode = " + stringNode);
		}
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)756325155))
		{
			string scopeName = string.Empty;
			if (isExpandSegmentsEnabled != null && indexSystem != null)
			{
				expandSegmentsUnderNear = queryTree.IsScopeAwareFeatureEnabled(isExpandSegmentsEnabled, (TreeNode)(object)val, indexSystem, tenantId, siteCollectionId, out scopeName);
			}
			string text = "The ExpandSegments flight is lit up. ";
			if (!string.IsNullOrEmpty(scopeName) && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				object obj = text;
				text = string.Concat(obj, "Segment expansion on scope <name>", scopeName, "</name> is set to ", expandSegmentsUnderNear);
				ULS.SendTraceTag(21320906u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": " + text);
			}
		}
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-58124588)))
		{
			string scopeName2 = string.Empty;
			string text2 = language;
			bool flag = false;
			string text3 = "The LanguageNeutralWordBreaker flight is lit up. ";
			if (isLanguageNeutralWordBreakerEnabled != null && indexSystem != null)
			{
				if (queryTree.IsScopeAwareFeatureEnabled(isLanguageNeutralWordBreakerEnabled, (TreeNode)(object)val, indexSystem, tenantId, siteCollectionId, out scopeName2))
				{
					language = "en";
					string text4 = text3;
					text3 = text4 + "Language neutral word breaker is enabled on scope <name>" + scopeName2 + "</name> and the language has been set from " + text2 + " to " + language;
					flag = true;
				}
				else if (!string.IsNullOrEmpty(scopeName2))
				{
					text3 = text3 + "Language neutral word breaker is not enabled on scope <name>" + scopeName2 + "</name>.";
					flag = true;
				}
			}
			if (flag && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(21320907u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": " + text3);
			}
		}
		consumer.Reset(queryTree, val, expandSegmentsUnderNear, prefixAllQueryTerms, normalizeDateTokensInPhrases);
		bool result = WbService.Tokenize(wordBreakerContext, new StringReader(val.Text), language, queryTokenize: true, consumer);
		if (consumer.TokenCount == 0)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2220117u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": Will not expand StringNodes consisting of only non-word characters. StringNode:<name>{0}</name>", new object[1] { stringNode });
			}
		}
		else
		{
			if (consumer.Tokens.Count > 0 || consumer.AltTokens.Count > 0)
			{
				queryTree.ExpandStringNode(stringNode, consumer.AltTokens, consumer.Tokens, consumer.ExpandAsDecomposition, prefixAllQueryTerms);
			}
			queryTree.Expand((StringNode)(object)((stringNode is StringNode) ? stringNode : null));
		}
		return result;
	}

	internal bool ProcessStringNodeWithFullWildcardSupport(Func<string, string, Guid, Guid, bool> isExpandSegmentsEnabled, Func<string, string, Guid, Guid, bool> isLanguageNeutralWordBreakerEnabled, string indexSystem, Guid tenantId, Guid siteCollectionId, string language, QueryTreeModifier queryTree, TreeNode stringNode, bool expandSegmentsUnderNear, bool prefixAllQueryTerms = false, bool normalizeDateTokensInPhrases = true)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(7902988u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "FULL WILDCARD");
		StringNode val = (StringNode)(object)((stringNode is StringNode) ? stringNode : null);
		if (val == null)
		{
			throw new EvaluationException("Invalid StringNode encountered on query tree. StringNode = " + stringNode);
		}
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)756325155))
		{
			string scopeName = string.Empty;
			if (isExpandSegmentsEnabled != null && indexSystem != null)
			{
				expandSegmentsUnderNear = queryTree.IsScopeAwareFeatureEnabled(isExpandSegmentsEnabled, (TreeNode)(object)val, indexSystem, tenantId, siteCollectionId, out scopeName);
			}
			string text = "The ExpandSegments flight is lit up. ";
			if (!string.IsNullOrEmpty(scopeName))
			{
				object obj = text;
				text = string.Concat(obj, "Segment expansion on scope <name>", scopeName, "</name> is set to ", expandSegmentsUnderNear);
				ULS.SendTraceTag(21320908u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": " + text);
			}
		}
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-58124588)))
		{
			string scopeName2 = string.Empty;
			string text2 = language;
			bool flag = false;
			string text3 = "The LanguageNeutralWordBreaker flight is lit up. ";
			if (isLanguageNeutralWordBreakerEnabled != null && indexSystem != null)
			{
				if (queryTree.IsScopeAwareFeatureEnabled(isLanguageNeutralWordBreakerEnabled, (TreeNode)(object)val, indexSystem, tenantId, siteCollectionId, out scopeName2))
				{
					language = "en";
					string text4 = text3;
					text3 = text4 + "Language neutral word breaker is enabled on scope <name>" + scopeName2 + "</name> and the language has been set from " + text2 + " to " + language;
					flag = true;
				}
				else if (!string.IsNullOrEmpty(scopeName2))
				{
					text3 = text3 + "Language neutral word breaker is not enabled on scope <name>" + scopeName2 + "</name>.";
					flag = true;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(21320909u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": " + text3);
			}
		}
		wildcardConsumer.Reset(queryTree, val, expandSegmentsUnderNear, prefixAllQueryTerms, normalizeDateTokensInPhrases);
		bool result = WbService.Tokenize(wordBreakerContext, new StringReader(val.Text), language, queryTokenize: true, wildcardConsumer);
		if (wildcardConsumer.TokenCount == 0)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(7902989u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": Will not expand StringNodes consisting of only non-word characters. StringNode:<name>{0}</name>", new object[1] { stringNode });
			}
		}
		else
		{
			if (wildcardConsumer.Tokens.Count > 0 || wildcardConsumer.AltTokens.Count > 0)
			{
				queryTree.ExpandStringNode(stringNode, wildcardConsumer.AltTokens, wildcardConsumer.Tokens, wildcardConsumer.ExpandAsDecomposition, prefixAllQueryTerms);
			}
			queryTree.Expand((StringNode)(object)((stringNode is StringNode) ? stringNode : null));
		}
		return result;
	}

	public void Dispose()
	{
		if (wordBreakerContext != null)
		{
			wordBreakerContext.Dispose();
			wordBreakerContext = null;
		}
		consumer.Reset(null, null, expandSegments: false);
	}
}

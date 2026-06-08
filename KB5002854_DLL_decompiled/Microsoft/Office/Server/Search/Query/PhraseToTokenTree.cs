using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class PhraseToTokenTree
{
	public enum TraversalContinuation
	{
		ContinueAll,
		StopForms,
		StopSegments,
		StopFormsAndSegments
	}

	public delegate TraversalContinuation OnTokenNode(TokenTreeNode tokenNode);

	private StemmerContext stmContext;

	private string wbLanguage;

	private CultureInfo culture;

	private StemmerType stemmerType;

	public List<TokenTreeNode> Tokens { get; private set; }

	public int Length { get; private set; }

	private void AddStemmedForms(TokenTreeNode node)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SeekableStringReader val = new SeekableStringReader(node.Token);
		try
		{
			foreach (string item in StemmerService.Instance.Stem(stmContext, (SeekableTextReader)(object)val, wbLanguage, stemmerType))
			{
				node.AddForm(QuerySuggestions.NormalizeCase(item, culture), fOriginalForm: false, 0, 0, TokenTreeNode.TokenTypes.InflectionalForm);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void ForEachNode(bool fIncludeInflections, OnTokenNode onNodeFunction)
	{
		TraverseTokenList(Tokens, fIncludeInflections, onNodeFunction);
	}

	private void TraverseTokenList(IEnumerable<TokenTreeNode> tokens, bool fIncludeInflections, OnTokenNode onNodeFunction)
	{
		foreach (TokenTreeNode token in tokens)
		{
			if (fIncludeInflections || token.TokenType != TokenTreeNode.TokenTypes.InflectionalForm)
			{
				bool flag = true;
				bool flag2 = true;
				switch (onNodeFunction(token))
				{
				case TraversalContinuation.StopForms:
					flag = false;
					break;
				case TraversalContinuation.StopSegments:
					flag2 = false;
					break;
				case TraversalContinuation.StopFormsAndSegments:
					flag = (flag2 = false);
					break;
				}
				if ((token.TokenType == TokenTreeNode.TokenTypes.AltWord || token.TokenType == TokenTreeNode.TokenTypes.InflectionalForm) && !flag)
				{
					break;
				}
				if (token.Forms != null && flag)
				{
					TraverseTokenList(token.Forms, fIncludeInflections, onNodeFunction);
				}
				if (token.Segments != null && flag2)
				{
					TraverseTokenList(token.Segments, fIncludeInflections, onNodeFunction);
				}
			}
		}
	}

	public PhraseToTokenTree Clone()
	{
		PhraseToTokenTree phraseToTokenTree = new PhraseToTokenTree();
		phraseToTokenTree.stmContext = stmContext;
		phraseToTokenTree.stemmerType = stemmerType;
		phraseToTokenTree.wbLanguage = wbLanguage;
		phraseToTokenTree.culture = culture;
		phraseToTokenTree.Tokens = new List<TokenTreeNode>();
		foreach (TokenTreeNode token in Tokens)
		{
			TokenTreeNode item = token.Clone();
			phraseToTokenTree.Tokens.Add(item);
		}
		return phraseToTokenTree;
	}

	private PhraseToTokenTree()
	{
	}

	public void AddToken(string tokenText)
	{
		TokenTreeNode item = new TokenTreeNode(tokenText, Length + 1, 0, 1, 0, 0, TokenTreeNode.TokenTypes.Word);
		Tokens.Add(item);
		Length++;
	}

	public PhraseToTokenTree(WordBreakerContext wbContext, StemmerContext stmContext, int lcid, string phrase, bool fStemming, StemmerType stemmerType)
	{
		try
		{
			culture = CultureInfo.GetCultureInfo(lcid);
		}
		catch (ArgumentException)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(17368460u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Unable to lookup culture for locale: {0}", lcid.ToString());
			}
			culture = CultureInfo.InvariantCulture;
		}
		wbLanguage = UserPreference.GetWordBreakerLanguage(lcid);
		BufferAllTokensWordBreakerConsumer bufferAllTokensWordBreakerConsumer = new BufferAllTokensWordBreakerConsumer();
		WordBreakerService.Instance.Tokenize(wbContext, new StringReader(phrase), wbLanguage, bufferAllTokensWordBreakerConsumer);
		this.stmContext = stmContext;
		this.stemmerType = stemmerType;
		WordBreakerOutput[] tokenArray = bufferAllTokensWordBreakerConsumer.TokenArray;
		Tokens = new List<TokenTreeNode>();
		int num = 1;
		TokenTreeNode tokenTreeNode = null;
		int num2 = 0;
		while (num2 < tokenArray.Length)
		{
			WordBreakerOutput wordBreakerOutput = tokenArray[num2];
			string text = phrase.Substring(wordBreakerOutput.Start, wordBreakerOutput.End - wordBreakerOutput.Start);
			string text2 = QuerySuggestions.NormalizeCase(wordBreakerOutput.OutputForm ?? text, culture);
			bool fOriginalForm = text2 == text;
			if (wordBreakerOutput.WordBreakerOutputType == WordBreakerOutputType.AlternativeWord && WordBreakerUtils.GetTokenType(wordBreakerOutput.TypeMask) == WordBreakerUtils.TokenType.Phrase)
			{
				TokenTreeNode tokenTreeNode2 = new TokenTreeNode(text2, num, 0, 1, wordBreakerOutput.Start, wordBreakerOutput.End - wordBreakerOutput.Start, TokenTreeNode.TokenTypes.CompoundWord);
				Tokens.Add(tokenTreeNode2);
				new List<TokenTreeNode>();
				int i;
				for (i = num2 + 1; i < tokenArray.Length; i++)
				{
					WordBreakerOutput wordBreakerOutput2 = tokenArray[i];
					if (wordBreakerOutput2.WordBreakerOutputType != WordBreakerOutputType.Word || WordBreakerUtils.GetTokenType(wordBreakerOutput2.TypeMask) != WordBreakerUtils.TokenType.Segment)
					{
						break;
					}
					string segment = QuerySuggestions.NormalizeCase(wordBreakerOutput2.OutputForm ?? phrase.Substring(wordBreakerOutput2.Start, wordBreakerOutput2.End - wordBreakerOutput2.Start), culture);
					tokenTreeNode2.AddSegment(segment, num, i - num2, wordBreakerOutput2.Start, wordBreakerOutput2.End - wordBreakerOutput2.Start);
					num++;
				}
				num2 = i;
			}
			else if (wordBreakerOutput.WordBreakerOutputType == WordBreakerOutputType.AlternativeWord)
			{
				if (tokenTreeNode == null)
				{
					tokenTreeNode = new TokenTreeNode(text2, num, 0, 1, wordBreakerOutput.Start, wordBreakerOutput.End - wordBreakerOutput.Start, TokenTreeNode.TokenTypes.Word);
					Tokens.Add(tokenTreeNode);
				}
				else
				{
					tokenTreeNode.AddForm(text2, fOriginalForm, wordBreakerOutput.Start, wordBreakerOutput.End - wordBreakerOutput.Start, TokenTreeNode.TokenTypes.AltWord);
				}
				num2++;
			}
			else if (wordBreakerOutput.WordBreakerOutputType == WordBreakerOutputType.Word)
			{
				if (tokenTreeNode != null)
				{
					tokenTreeNode.AddForm(text2, fOriginalForm, wordBreakerOutput.Start, wordBreakerOutput.End - wordBreakerOutput.Start, TokenTreeNode.TokenTypes.AltWord);
					tokenTreeNode = null;
				}
				else
				{
					TokenTreeNode item = new TokenTreeNode(text2, num, 0, 1, wordBreakerOutput.Start, wordBreakerOutput.End - wordBreakerOutput.Start, TokenTreeNode.TokenTypes.Word);
					Tokens.Add(item);
				}
				num2++;
				num++;
			}
		}
		Length = num - 1;
		if (!fStemming)
		{
			return;
		}
		if (this.stmContext == null)
		{
			throw new ArgumentNullException("stmContext");
		}
		foreach (TokenTreeNode token in Tokens)
		{
			if (token.TokenType == TokenTreeNode.TokenTypes.CompoundWord && token.Segments != null)
			{
				foreach (TokenTreeNode segment2 in token.Segments)
				{
					AddStemmedForms(segment2);
				}
			}
			else if (token.TokenType == TokenTreeNode.TokenTypes.Word && token.Forms != null)
			{
				foreach (TokenTreeNode form in token.Forms)
				{
					if (form.TokenType == TokenTreeNode.TokenTypes.AltWord)
					{
						AddStemmedForms(form);
					}
				}
			}
			AddStemmedForms(token);
		}
	}
}

using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class SelectExpandParser
{
	private readonly ODataUriResolver resolver;

	private readonly IEdmStructuredType parentEntityType;

	private readonly int maxRecursiveDepth;

	private readonly bool enableNoDollarQueryOptions;

	private readonly bool enableCaseInsensitiveBuiltinIdentifier;

	private ExpandOptionParser expandOptionParser;

	private ExpressionLexer lexer;

	private bool isSelect;

	internal int MaxPathDepth { get; set; }

	internal int MaxFilterDepth { get; set; }

	internal int MaxOrderByDepth { get; set; }

	internal int MaxSearchDepth { get; set; }

	public SelectExpandParser(string clauseToParse, int maxRecursiveDepth, bool enableCaseInsensitiveBuiltinIdentifier = false, bool enableNoDollarQueryOptions = false)
	{
		this.maxRecursiveDepth = maxRecursiveDepth;
		MaxPathDepth = maxRecursiveDepth;
		MaxFilterDepth = maxRecursiveDepth;
		MaxOrderByDepth = maxRecursiveDepth;
		MaxSearchDepth = maxRecursiveDepth;
		lexer = ((clauseToParse != null) ? new ExpressionLexer(clauseToParse, moveToFirstToken: false, useSemicolonDelimeter: false) : null);
		this.enableCaseInsensitiveBuiltinIdentifier = enableCaseInsensitiveBuiltinIdentifier;
		this.enableNoDollarQueryOptions = enableNoDollarQueryOptions;
	}

	public SelectExpandParser(ODataUriResolver resolver, string clauseToParse, IEdmStructuredType parentEntityType, int maxRecursiveDepth, bool enableCaseInsensitiveBuiltinIdentifier = false, bool enableNoDollarQueryOptions = false)
		: this(clauseToParse, maxRecursiveDepth, enableCaseInsensitiveBuiltinIdentifier, enableNoDollarQueryOptions)
	{
		this.resolver = resolver;
		this.parentEntityType = parentEntityType;
	}

	public SelectToken ParseSelect()
	{
		isSelect = true;
		return ParseCommaSeperatedSelectList((IEnumerable<PathSegmentToken> termTokens) => new SelectToken(termTokens), ParseSingleSelectTerm);
	}

	public ExpandToken ParseExpand()
	{
		isSelect = false;
		return ParseCommaSeperatedExpandList((IEnumerable<ExpandTermToken> termTokens) => new ExpandToken(termTokens), ParseSingleExpandTerm);
	}

	private PathSegmentToken ParseSingleSelectTerm()
	{
		isSelect = true;
		SelectExpandTermParser selectExpandTermParser = new SelectExpandTermParser(lexer, MaxPathDepth, isSelect);
		return selectExpandTermParser.ParseTerm();
	}

	private List<ExpandTermToken> ParseSingleExpandTerm()
	{
		isSelect = false;
		SelectExpandTermParser selectExpandTermParser = new SelectExpandTermParser(lexer, MaxPathDepth, isSelect);
		PathSegmentToken pathToken = selectExpandTermParser.ParseTerm(allowRef: true);
		string optionsText = null;
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.OpenParen)
		{
			optionsText = lexer.AdvanceThroughBalancedParentheticalExpression();
			lexer.NextToken();
		}
		if (expandOptionParser == null)
		{
			expandOptionParser = new ExpandOptionParser(resolver, parentEntityType, maxRecursiveDepth, enableCaseInsensitiveBuiltinIdentifier, enableNoDollarQueryOptions)
			{
				MaxFilterDepth = MaxFilterDepth,
				MaxOrderByDepth = MaxOrderByDepth,
				MaxSearchDepth = MaxSearchDepth
			};
		}
		return expandOptionParser.BuildExpandTermToken(pathToken, optionsText);
	}

	private ExpandToken ParseCommaSeperatedExpandList(Func<IEnumerable<ExpandTermToken>, ExpandToken> ctor, Func<List<ExpandTermToken>> termParsingFunc)
	{
		List<ExpandTermToken> list = new List<ExpandTermToken>();
		List<ExpandTermToken> list2 = new List<ExpandTermToken>();
		if (lexer == null)
		{
			return ctor(list);
		}
		lexer.NextToken();
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.End)
		{
			return ctor(list);
		}
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.Star)
		{
			list2 = termParsingFunc();
		}
		else
		{
			list.AddRange(termParsingFunc());
		}
		while (lexer.CurrentToken.Kind == ExpressionTokenKind.Comma)
		{
			lexer.NextToken();
			if (lexer.CurrentToken.Kind != ExpressionTokenKind.End && lexer.CurrentToken.Kind != ExpressionTokenKind.Star)
			{
				list.AddRange(termParsingFunc());
				continue;
			}
			if (lexer.CurrentToken.Kind != ExpressionTokenKind.Star)
			{
				break;
			}
			if (list2.Count > 0)
			{
				throw new ODataException(Strings.UriExpandParser_TermWithMultipleStarNotAllowed(lexer.ExpressionText));
			}
			list2 = termParsingFunc();
		}
		if (list2.Count > 0)
		{
			List<string> list3 = new List<string>();
			foreach (ExpandTermToken item in list)
			{
				PathSegmentToken pathToNavProp = item.PathToNavProp;
				if (pathToNavProp.Identifier != "$ref")
				{
					list3.Add(pathToNavProp.Identifier);
				}
				else
				{
					list3.Add(pathToNavProp.NextToken.Identifier);
				}
			}
			foreach (ExpandTermToken item2 in list2)
			{
				PathSegmentToken pathToNavProp2 = item2.PathToNavProp;
				if (pathToNavProp2.Identifier != "$ref" && !list3.Contains(pathToNavProp2.Identifier))
				{
					list.Add(item2);
				}
				else if (pathToNavProp2.Identifier == "$ref" && !list3.Contains(pathToNavProp2.NextToken.Identifier))
				{
					list.Add(item2);
				}
			}
		}
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.End)
		{
			throw new ODataException(Strings.UriSelectParser_TermIsNotValid(lexer.ExpressionText));
		}
		return ctor(list);
	}

	private SelectToken ParseCommaSeperatedSelectList(Func<IEnumerable<PathSegmentToken>, SelectToken> ctor, Func<PathSegmentToken> termParsingFunc)
	{
		List<PathSegmentToken> list = new List<PathSegmentToken>();
		if (lexer == null)
		{
			return ctor(list);
		}
		lexer.NextToken();
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.End)
		{
			return ctor(list);
		}
		list.Add(termParsingFunc());
		while (lexer.CurrentToken.Kind == ExpressionTokenKind.Comma)
		{
			lexer.NextToken();
			if (lexer.CurrentToken.Kind == ExpressionTokenKind.End)
			{
				break;
			}
			list.Add(termParsingFunc());
		}
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.End)
		{
			throw new ODataException(Strings.UriSelectParser_TermIsNotValid(lexer.ExpressionText));
		}
		return ctor(list);
	}
}

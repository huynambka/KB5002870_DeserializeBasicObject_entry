using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class ExpandOptionParser
{
	private readonly ODataUriResolver resolver;

	private readonly IEdmStructuredType parentEntityType;

	private readonly int maxRecursionDepth;

	private readonly bool enableNoDollarQueryOptions;

	private readonly bool enableCaseInsensitiveBuiltinIdentifier;

	private ExpressionLexer lexer;

	internal int MaxFilterDepth { get; set; }

	internal int MaxOrderByDepth { get; set; }

	internal int MaxSearchDepth { get; set; }

	internal ExpandOptionParser(int maxRecursionDepth, bool enableCaseInsensitiveBuiltinIdentifier = false, bool enableNoDollarQueryOptions = false)
	{
		this.maxRecursionDepth = maxRecursionDepth;
		this.enableCaseInsensitiveBuiltinIdentifier = enableCaseInsensitiveBuiltinIdentifier;
		this.enableNoDollarQueryOptions = enableNoDollarQueryOptions;
	}

	internal ExpandOptionParser(ODataUriResolver resolver, IEdmStructuredType parentEntityType, int maxRecursionDepth, bool enableCaseInsensitiveBuiltinIdentifier = false, bool enableNoDollarQueryOptions = false)
		: this(maxRecursionDepth, enableCaseInsensitiveBuiltinIdentifier, enableNoDollarQueryOptions)
	{
		this.resolver = resolver;
		this.parentEntityType = parentEntityType;
	}

	internal List<ExpandTermToken> BuildExpandTermToken(PathSegmentToken pathToken, string optionsText)
	{
		lexer = new ExpressionLexer(optionsText ?? "", moveToFirstToken: true, useSemicolonDelimeter: true);
		if (pathToken.Identifier == "*" || (pathToken.Identifier == "$ref" && pathToken.NextToken.Identifier == "*"))
		{
			return BuildStarExpandTermToken(pathToken);
		}
		QueryToken filterOption = null;
		IEnumerable<OrderByToken> orderByOptions = null;
		long? topOption = null;
		long? skipOption = null;
		bool? countQueryOption = null;
		long? levelsOption = null;
		QueryToken searchOption = null;
		SelectToken selectOption = null;
		ExpandToken expandOption = null;
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.OpenParen)
		{
			lexer.NextToken();
			if (lexer.CurrentToken.Kind == ExpressionTokenKind.CloseParen)
			{
				throw new ODataException(Strings.UriParser_MissingExpandOption(pathToken.Identifier));
			}
			while (lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
			{
				string text = (enableCaseInsensitiveBuiltinIdentifier ? lexer.CurrentToken.Text.ToLowerInvariant() : lexer.CurrentToken.Text);
				if (enableNoDollarQueryOptions && !text.StartsWith("$", StringComparison.Ordinal))
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "$", text });
				}
				switch (text)
				{
				case "$filter":
				{
					lexer.NextToken();
					string filter = ReadQueryOption();
					UriQueryExpressionParser uriQueryExpressionParser2 = new UriQueryExpressionParser(MaxFilterDepth, enableCaseInsensitiveBuiltinIdentifier);
					filterOption = uriQueryExpressionParser2.ParseFilter(filter);
					break;
				}
				case "$orderby":
				{
					lexer.NextToken();
					string orderBy = ReadQueryOption();
					UriQueryExpressionParser uriQueryExpressionParser = new UriQueryExpressionParser(MaxOrderByDepth, enableCaseInsensitiveBuiltinIdentifier);
					orderByOptions = uriQueryExpressionParser.ParseOrderBy(orderBy);
					break;
				}
				case "$top":
				{
					lexer.NextToken();
					string text2 = ReadQueryOption();
					if (!long.TryParse(text2, out var result) || result < 0)
					{
						throw new ODataException(Strings.UriSelectParser_InvalidTopOption(text2));
					}
					topOption = result;
					break;
				}
				case "$skip":
				{
					lexer.NextToken();
					string text3 = ReadQueryOption();
					if (!long.TryParse(text3, out var result2) || result2 < 0)
					{
						throw new ODataException(Strings.UriSelectParser_InvalidSkipOption(text3));
					}
					skipOption = result2;
					break;
				}
				case "$count":
				{
					lexer.NextToken();
					string text4 = ReadQueryOption();
					countQueryOption = text4 switch
					{
						"true" => true, 
						"false" => false, 
						_ => throw new ODataException(Strings.UriSelectParser_InvalidCountOption(text4)), 
					};
					break;
				}
				case "$levels":
					levelsOption = ResolveLevelOption();
					break;
				case "$search":
				{
					lexer.NextToken();
					string expressionText = ReadQueryOption();
					SearchParser searchParser = new SearchParser(MaxSearchDepth);
					searchOption = searchParser.ParseSearch(expressionText);
					break;
				}
				case "$select":
				{
					lexer.NextToken();
					string clauseToParse2 = ReadQueryOption();
					SelectExpandParser selectExpandParser2 = new SelectExpandParser(clauseToParse2, maxRecursionDepth, enableCaseInsensitiveBuiltinIdentifier);
					selectOption = selectExpandParser2.ParseSelect();
					break;
				}
				case "$expand":
				{
					lexer.NextToken();
					string clauseToParse = ReadQueryOption();
					IEdmStructuredType val = null;
					if (resolver != null && parentEntityType != null)
					{
						IEdmProperty obj = resolver.ResolveProperty(parentEntityType, pathToken.Identifier);
						IEdmNavigationProperty val2 = (IEdmNavigationProperty)(object)((obj is IEdmNavigationProperty) ? obj : null);
						if (val2 != null)
						{
							val = (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(val2);
						}
					}
					SelectExpandParser selectExpandParser = new SelectExpandParser(resolver, clauseToParse, val, maxRecursionDepth - 1, enableCaseInsensitiveBuiltinIdentifier, enableNoDollarQueryOptions);
					expandOption = selectExpandParser.ParseExpand();
					break;
				}
				default:
					throw new ODataException(Strings.UriSelectParser_TermIsNotValid(lexer.ExpressionText));
				}
			}
			lexer.NextToken();
		}
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.End)
		{
			throw new ODataException(Strings.UriSelectParser_TermIsNotValid(lexer.ExpressionText));
		}
		List<ExpandTermToken> list = new List<ExpandTermToken>();
		ExpandTermToken item = new ExpandTermToken(pathToken, filterOption, orderByOptions, topOption, skipOption, countQueryOption, levelsOption, searchOption, selectOption, expandOption);
		list.Add(item);
		return list;
	}

	private List<ExpandTermToken> BuildStarExpandTermToken(PathSegmentToken pathToken)
	{
		List<ExpandTermToken> list = new List<ExpandTermToken>();
		long? levelsOption = null;
		bool flag = pathToken.Identifier == "$ref";
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.OpenParen)
		{
			lexer.NextToken();
			if (lexer.CurrentToken.Kind == ExpressionTokenKind.CloseParen)
			{
				throw new ODataException(Strings.UriParser_MissingExpandOption(pathToken.Identifier));
			}
			while (lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
			{
				string text = (enableCaseInsensitiveBuiltinIdentifier ? lexer.CurrentToken.Text.ToLowerInvariant() : lexer.CurrentToken.Text);
				string text2;
				if ((text2 = text) != null && text2 == "$levels")
				{
					if (!flag)
					{
						levelsOption = ResolveLevelOption();
						continue;
					}
					throw new ODataException(Strings.UriExpandParser_TermIsNotValidForStarRef(lexer.ExpressionText));
				}
				throw new ODataException(Strings.UriExpandParser_TermIsNotValidForStar(lexer.ExpressionText));
			}
			lexer.NextToken();
		}
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.End)
		{
			throw new ODataException(Strings.UriSelectParser_TermIsNotValid(lexer.ExpressionText));
		}
		IEdmStructuredType obj = parentEntityType;
		IEdmEntityType val = (IEdmEntityType)(object)((obj is IEdmEntityType) ? obj : null);
		if (val == null)
		{
			throw new ODataException(Strings.UriExpandParser_ParentEntityIsNull(lexer.ExpressionText));
		}
		foreach (IEdmNavigationProperty item2 in ExtensionMethods.NavigationProperties((IEdmStructuredType)(object)val))
		{
			PathSegmentToken pathSegmentToken = null;
			if (pathToken.Identifier.Equals("$ref"))
			{
				pathSegmentToken = new NonSystemToken(((IEdmNamedElement)item2).Name, null, pathToken.NextToken.NextToken);
				pathSegmentToken = new NonSystemToken("$ref", null, pathSegmentToken);
			}
			else
			{
				pathSegmentToken = new NonSystemToken(((IEdmNamedElement)item2).Name, null, pathToken.NextToken);
			}
			ExpandTermToken item = new ExpandTermToken(pathSegmentToken, null, null, null, null, null, levelsOption, null, null, null);
			list.Add(item);
		}
		return list;
	}

	private long? ResolveLevelOption()
	{
		long? num = null;
		lexer.NextToken();
		string text = ReadQueryOption();
		if (string.Equals("max", text, enableCaseInsensitiveBuiltinIdentifier ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
		{
			num = long.MinValue;
		}
		else
		{
			if (!long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result < 0)
			{
				throw new ODataException(Strings.UriSelectParser_InvalidLevelsOption(text));
			}
			num = result;
		}
		return num;
	}

	private string ReadQueryOption()
	{
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.Equal)
		{
			throw new ODataException(Strings.UriSelectParser_TermIsNotValid(lexer.ExpressionText));
		}
		string result = lexer.AdvanceThroughExpandOption();
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.SemiColon)
		{
			lexer.NextToken();
			return result;
		}
		lexer.ValidateToken(ExpressionTokenKind.CloseParen);
		return result;
	}
}

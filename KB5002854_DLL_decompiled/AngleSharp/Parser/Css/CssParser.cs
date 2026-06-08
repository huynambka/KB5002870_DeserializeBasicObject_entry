using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Dom.Css;
using AngleSharp.Extensions;
using AngleSharp.Services;

namespace AngleSharp.Parser.Css;

public class CssParser
{
	private readonly CssParserOptions _options;

	private readonly IConfiguration _configuration;

	internal static readonly CssParser Default = new CssParser();

	public CssParserOptions Options => _options;

	public IConfiguration Config => _configuration;

	public CssParser()
		: this(Configuration.Default)
	{
	}

	public CssParser(CssParserOptions options)
		: this(options, Configuration.Default)
	{
	}

	public CssParser(IConfiguration configuration)
		: this(default(CssParserOptions), configuration)
	{
	}

	public CssParser(CssParserOptions options, IConfiguration configuration)
	{
		_options = options;
		_configuration = configuration ?? Configuration.Default;
	}

	public ICssStyleSheet ParseStylesheet(string content)
	{
		TextSource source = new TextSource(content);
		return ParseStylesheet(source);
	}

	public ICssStyleSheet ParseStylesheet(Stream content)
	{
		TextSource source = new TextSource(content);
		return ParseStylesheet(source);
	}

	public Task<ICssStyleSheet> ParseStylesheetAsync(string content)
	{
		return ParseStylesheetAsync(content, CancellationToken.None);
	}

	public async Task<ICssStyleSheet> ParseStylesheetAsync(string content, CancellationToken cancelToken)
	{
		TextSource source = new TextSource(content);
		await source.PrefetchAllAsync(cancelToken).ConfigureAwait(continueOnCapturedContext: false);
		return ParseStylesheet(source);
	}

	public Task<ICssStyleSheet> ParseStylesheetAsync(Stream content)
	{
		return ParseStylesheetAsync(content, CancellationToken.None);
	}

	public async Task<ICssStyleSheet> ParseStylesheetAsync(Stream content, CancellationToken cancelToken)
	{
		TextSource source = new TextSource(content);
		await source.PrefetchAllAsync(cancelToken).ConfigureAwait(continueOnCapturedContext: false);
		return ParseStylesheet(source);
	}

	public ISelector ParseSelector(string selectorText)
	{
		CssTokenizer cssTokenizer = CreateTokenizer(selectorText);
		CssToken cssToken = cssTokenizer.Get();
		CssSelectorConstructor selectorCreator = GetSelectorCreator();
		while (cssToken.Type != CssTokenType.EndOfFile)
		{
			selectorCreator.Apply(cssToken);
			cssToken = cssTokenizer.Get();
		}
		bool isValid = selectorCreator.IsValid;
		ISelector result = selectorCreator.ToPool();
		if (!isValid && !_options.IsToleratingInvalidSelectors)
		{
			return null;
		}
		return result;
	}

	public IKeyframeSelector ParseKeyframeSelector(string keyText)
	{
		return Parse(keyText, (CssBuilder b, CssToken t) => Tuple.Create(b.CreateKeyframeSelector(ref t), t));
	}

	internal CssSelectorConstructor GetSelectorCreator()
	{
		IAttributeSelectorFactory factory = _configuration.GetFactory<IAttributeSelectorFactory>();
		IPseudoClassSelectorFactory factory2 = _configuration.GetFactory<IPseudoClassSelectorFactory>();
		IPseudoElementSelectorFactory factory3 = _configuration.GetFactory<IPseudoElementSelectorFactory>();
		return Pool.NewSelectorConstructor(factory, factory2, factory3);
	}

	internal ICssStyleSheet ParseStylesheet(TextSource source)
	{
		CssStyleSheet cssStyleSheet = new CssStyleSheet(this);
		CssTokenizer cssTokenizer = new CssTokenizer(source);
		TextPosition currentPosition = cssTokenizer.GetCurrentPosition();
		TextPosition end = new CssBuilder(cssTokenizer, this).CreateRules(cssStyleSheet);
		TextRange range = new TextRange(currentPosition, end);
		cssStyleSheet.SourceCode = new TextView(range, source);
		return cssStyleSheet;
	}

	internal async Task<CssStyleSheet> ParseStylesheetAsync(CssStyleSheet sheet, TextSource source)
	{
		await source.PrefetchAllAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		CssTokenizer cssTokenizer = new CssTokenizer(source);
		TextPosition currentPosition = cssTokenizer.GetCurrentPosition();
		CssBuilder cssBuilder = new CssBuilder(cssTokenizer, this);
		Document document = sheet.GetDocument() as Document;
		List<Task> list = new List<Task>();
		TextPosition end = cssBuilder.CreateRules(sheet);
		TextRange range = new TextRange(currentPosition, end);
		sheet.SourceCode = new TextView(range, source);
		foreach (ICssRule rule in sheet.Rules)
		{
			if (rule.Type != CssRuleType.Charset)
			{
				if (rule.Type != CssRuleType.Import)
				{
					break;
				}
				CssImportRule cssImportRule = (CssImportRule)rule;
				list.Add(cssImportRule.LoadStylesheetFromAsync(document));
			}
		}
		await TaskEx.WhenAll(list).ConfigureAwait(continueOnCapturedContext: false);
		return sheet;
	}

	internal CssValue ParseValue(string valueText)
	{
		CssTokenizer tokenizer = CreateTokenizer(valueText);
		CssToken token = null;
		CssValue result = new CssBuilder(tokenizer, this).CreateValue(ref token);
		if (token.Type != CssTokenType.EndOfFile)
		{
			return null;
		}
		return result;
	}

	internal CssRule ParseRule(string ruleText)
	{
		return Parse(ruleText, (CssBuilder b, CssToken t) => b.CreateRule(t));
	}

	internal CssProperty ParseDeclaration(string declarationText)
	{
		return Parse(declarationText, (CssBuilder b, CssToken t) => Tuple.Create(b.CreateDeclaration(ref t), t));
	}

	internal List<CssMedium> ParseMediaList(string mediaText)
	{
		return Parse(mediaText, (CssBuilder b, CssToken t) => Tuple.Create(b.CreateMedia(ref t), t));
	}

	internal IConditionFunction ParseCondition(string conditionText)
	{
		return Parse(conditionText, (CssBuilder b, CssToken t) => Tuple.Create(b.CreateCondition(ref t), t));
	}

	internal List<DocumentFunction> ParseDocumentRules(string documentText)
	{
		return Parse(documentText, (CssBuilder b, CssToken t) => Tuple.Create(b.CreateFunctions(ref t), t));
	}

	internal CssMedium ParseMedium(string mediumText)
	{
		return Parse(mediumText, (CssBuilder b, CssToken t) => Tuple.Create(b.CreateMedium(ref t), t));
	}

	internal CssKeyframeRule ParseKeyframeRule(string ruleText)
	{
		return Parse(ruleText, (CssBuilder b, CssToken t) => b.CreateKeyframeRule(t));
	}

	internal void AppendDeclarations(CssStyleDeclaration style, string declarations)
	{
		new CssBuilder(CreateTokenizer(declarations), this).FillDeclarations(style);
	}

	private T Parse<T>(string source, Func<CssBuilder, CssToken, T> create)
	{
		CssTokenizer cssTokenizer = CreateTokenizer(source);
		CssToken arg = cssTokenizer.Get();
		CssBuilder arg2 = new CssBuilder(cssTokenizer, this);
		T result = create(arg2, arg);
		if (cssTokenizer.Get().Type != CssTokenType.EndOfFile)
		{
			return default(T);
		}
		return result;
	}

	private T Parse<T>(string source, Func<CssBuilder, CssToken, Tuple<T, CssToken>> create)
	{
		CssTokenizer cssTokenizer = CreateTokenizer(source);
		CssToken arg = cssTokenizer.Get();
		CssBuilder arg2 = new CssBuilder(cssTokenizer, this);
		Tuple<T, CssToken> tuple = create(arg2, arg);
		if (tuple.Item2.Type != CssTokenType.EndOfFile)
		{
			return default(T);
		}
		return tuple.Item1;
	}

	private static CssTokenizer CreateTokenizer(string sourceCode)
	{
		return new CssTokenizer(new TextSource(sourceCode));
	}

	private static CssTokenizer CreateTokenizer(Stream sourceCode)
	{
		return new CssTokenizer(new TextSource(sourceCode));
	}
}

using System;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Network;
using AngleSharp.Parser.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlDocument : Document, IHtmlDocument, IDocument, INode, IEventTarget, IMarkupFormattable, IParentNode, IGlobalEventHandlers, IDocumentStyle, INonElementParentNode, IDisposable
{
	public override IElement DocumentElement => this.FindChild<HtmlHtmlElement>();

	internal HtmlDocument(IBrowsingContext context, TextSource source)
		: base(context ?? BrowsingContext.New(), source)
	{
		base.ContentType = MimeTypeNames.Html;
	}

	internal HtmlDocument(IBrowsingContext context = null)
		: this(context, new TextSource(string.Empty))
	{
	}

	public override INode Clone(bool deep = true)
	{
		TextSource source = new TextSource(base.Source.Text);
		HtmlDocument htmlDocument = new HtmlDocument(base.Context, source);
		CloneDocument(htmlDocument, deep);
		return htmlDocument;
	}

	internal static async Task<IDocument> LoadAsync(IBrowsingContext context, CreateDocumentOptions options, CancellationToken cancelToken)
	{
		bool isScripting = context.Configuration.IsScripting();
		HtmlParserOptions options2 = new HtmlParserOptions
		{
			IsScripting = isScripting
		};
		HtmlDocument document = new HtmlDocument(context, options.Source);
		HtmlDomBuilder htmlDomBuilder = new HtmlDomBuilder(document);
		htmlDomBuilder.Error += delegate(object _, HtmlErrorEvent error)
		{
			context.Fire(error);
		};
		document.Setup(options);
		context.NavigateTo(document);
		context.Fire(new HtmlParseEvent(document, completed: false));
		await htmlDomBuilder.ParseAsync(options2, cancelToken).ConfigureAwait(continueOnCapturedContext: false);
		context.Fire(new HtmlParseEvent(document, completed: true));
		return document;
	}

	internal static async Task<IDocument> LoadTextAsync(IBrowsingContext context, CreateDocumentOptions options, CancellationToken cancelToken)
	{
		bool isScripting = context.Configuration.IsScripting();
		HtmlParserOptions htmlParserOptions = new HtmlParserOptions
		{
			IsScripting = isScripting
		};
		HtmlDocument document = new HtmlDocument(context, options.Source);
		document.Setup(options);
		context.NavigateTo(document);
		IElement element = document.CreateElement(TagNames.Html);
		IElement child = document.CreateElement(TagNames.Head);
		IElement element2 = document.CreateElement(TagNames.Body);
		IElement pre = document.CreateElement(TagNames.Pre);
		document.AppendChild(element);
		element.AppendChild(child);
		element.AppendChild(element2);
		element2.AppendChild(pre);
		pre.SetAttribute(AttributeNames.Style, "word-wrap: break-word; white-space: pre-wrap;");
		await options.Source.PrefetchAllAsync(cancelToken).ConfigureAwait(continueOnCapturedContext: false);
		pre.TextContent = options.Source.Text;
		return document;
	}

	protected override string GetTitle()
	{
		IHtmlTitleElement htmlTitleElement = DocumentElement.FindDescendant<IHtmlTitleElement>();
		if (htmlTitleElement != null)
		{
			return htmlTitleElement.TextContent.CollapseAndStrip();
		}
		return base.GetTitle();
	}

	protected override void SetTitle(string value)
	{
		IHtmlTitleElement htmlTitleElement = DocumentElement.FindDescendant<IHtmlTitleElement>();
		if (htmlTitleElement == null)
		{
			IHtmlHeadElement head = base.Head;
			if (head == null)
			{
				return;
			}
			htmlTitleElement = new HtmlTitleElement(this);
			head.AppendChild(htmlTitleElement);
		}
		htmlTitleElement.TextContent = value;
	}
}

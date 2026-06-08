using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Dom.Svg;
using AngleSharp.Dom.Xml;
using AngleSharp.Network;

namespace AngleSharp.Services.Default;

public sealed class DocumentFactory : IDocumentFactory
{
	private delegate Task<IDocument> Creator(IBrowsingContext context, CreateDocumentOptions options, CancellationToken cancellationToken);

	private readonly Dictionary<string, Creator> creators = new Dictionary<string, Creator>
	{
		{
			MimeTypeNames.Xml,
			XmlDocument.LoadAsync
		},
		{
			MimeTypeNames.ApplicationXml,
			XmlDocument.LoadAsync
		},
		{
			MimeTypeNames.Svg,
			SvgDocument.LoadAsync
		},
		{
			MimeTypeNames.Html,
			HtmlDocument.LoadAsync
		},
		{
			MimeTypeNames.ApplicationXHtml,
			HtmlDocument.LoadAsync
		},
		{
			MimeTypeNames.Plain,
			HtmlDocument.LoadTextAsync
		}
	};

	public Task<IDocument> CreateAsync(IBrowsingContext context, CreateDocumentOptions options, CancellationToken cancellationToken)
	{
		MimeType contentType = options.ContentType;
		foreach (KeyValuePair<string, Creator> creator in creators)
		{
			if (contentType.Represents(creator.Key))
			{
				return creator.Value(context, options, cancellationToken);
			}
		}
		return HtmlDocument.LoadAsync(context, options, cancellationToken);
	}
}

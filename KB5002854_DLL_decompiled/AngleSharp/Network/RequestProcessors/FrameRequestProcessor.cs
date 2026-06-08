using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;

namespace AngleSharp.Network.RequestProcessors;

internal class FrameRequestProcessor : BaseRequestProcessor
{
	private readonly HtmlFrameElementBase _element;

	private IDocument _document;

	public IDocument Document => _document;

	private FrameRequestProcessor(HtmlFrameElementBase element, IResourceLoader loader)
		: base(loader)
	{
		_element = element;
	}

	internal static FrameRequestProcessor Create(HtmlFrameElementBase element)
	{
		IResourceLoader loader = element.Owner.Loader;
		if (loader == null)
		{
			return null;
		}
		return new FrameRequestProcessor(element, loader);
	}

	public override Task ProcessAsync(ResourceRequest request)
	{
		string contentHtml = _element.GetContentHtml();
		if (contentHtml != null)
		{
			string documentUri = _element.Owner.DocumentUri;
			return ProcessResponse(contentHtml, documentUri);
		}
		return base.ProcessAsync(request);
	}

	protected override Task ProcessResponseAsync(IResponse response)
	{
		CancellationToken none = CancellationToken.None;
		Task<IDocument> task = _element.NestedContext.OpenAsync(response, none);
		return WaitResponse(task);
	}

	private Task ProcessResponse(string response, string referer)
	{
		CancellationToken none = CancellationToken.None;
		Task<IDocument> task = _element.NestedContext.OpenAsync(delegate(VirtualResponse m)
		{
			m.Content(response).Address(referer);
		}, none);
		return WaitResponse(task);
	}

	private async Task WaitResponse(Task<IDocument> task)
	{
		FrameRequestProcessor frameRequestProcessor = this;
		_ = frameRequestProcessor._document;
		frameRequestProcessor._document = await task.ConfigureAwait(continueOnCapturedContext: false);
	}
}

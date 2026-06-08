using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Extensions;
using AngleSharp.Network;
using AngleSharp.Network.RequestProcessors;

namespace AngleSharp.Html.LinkRels;

internal class StyleSheetLinkRelation : BaseLinkRelation
{
	public IStyleSheet Sheet
	{
		get
		{
			if (!(base.Processor is StyleSheetRequestProcessor styleSheetRequestProcessor))
			{
				return null;
			}
			return styleSheetRequestProcessor.Sheet;
		}
	}

	public StyleSheetLinkRelation(HtmlLinkElement link)
		: base(link, StyleSheetRequestProcessor.Create(link))
	{
	}

	public override Task LoadAsync()
	{
		IRequestProcessor processor = base.Processor;
		if (processor != null)
		{
			ResourceRequest request = base.Link.CreateRequestFor(base.Url);
			return processor.ProcessAsync(request);
		}
		return null;
	}
}

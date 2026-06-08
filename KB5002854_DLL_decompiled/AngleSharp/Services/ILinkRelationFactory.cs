using AngleSharp.Dom.Html;
using AngleSharp.Html.LinkRels;

namespace AngleSharp.Services;

internal interface ILinkRelationFactory
{
	BaseLinkRelation Create(HtmlLinkElement link, string rel);
}

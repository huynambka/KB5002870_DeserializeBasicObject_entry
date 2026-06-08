using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using AngleSharp;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Html;
using AngleSharp.Parser.Html;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class LinkFixupHelper
{
	private static string LinkPlaceHolderPrefix = "__SPLINK__";

	private static string SPLinksAppliedAttribute = "data-sp-splinksapplied";

	private static string SPLinkAttribute = "data-sp-splink";

	private static string LinkPlaceHolderRegex = "^" + LinkPlaceHolderPrefix + "(\\d+)__$";

	public bool TryProcessLinks(string html, List<string> links, bool reInstateLinks, out string processedHtml)
	{
		bool flag = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("LinkFixupHelper.TryProcessLinks", TaggingUtilities.ReserveTag(21291746u), TaggingUtilities.ReserveTag(21291747u), TaggingUtilities.ReserveTag(21291776u));
		using (new SPMonitoredScope("LinkFixupHelper.TryProcessLinks", TraceSeverity.Medium, new SPExecutionTimeCounter()))
		{
			try
			{
				if (links == null)
				{
					throw new ArgumentNullException("links");
				}
				if (string.IsNullOrWhiteSpace(html))
				{
					throw new ArgumentNullException("html");
				}
				ULS.SendTraceTag(21291777u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[LinkFixupHelper::TryProcessLinks] Processing links for html. html = {0}, links.Count = {1}, reInstateLinks = {2}", html, links.Count, reInstateLinks);
				ProcessLinks(html, links, reInstateLinks, out processedHtml, sPReliabilityMonitor);
				if (processedHtml == null)
				{
					flag = false;
					string text = $"[LinkFixupHelper::TryProcessLinks] Failed to perform LinFixup on the provided HTML. Links count = {links.Count}, reInstateLinks = {reInstateLinks}, html = {html}.";
					ULS.SendTraceTag(21291778u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
					sPReliabilityMonitor.UnexpectedFailure(0u, text);
				}
				else
				{
					flag = true;
					ULS.SendTraceTag(21291779u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[LinkFixupHelper::TryProcessLinks] Successfully completed processing links.");
					sPReliabilityMonitor.Success();
				}
			}
			catch (Exception ex)
			{
				processedHtml = null;
				flag = false;
				ULS.SendExceptionTag(21291780u, ULSCat.msoulscat_WSS_WebParts, ex, "[LinkFixupHelper::TryProcessLinks] Failed to perform LinFixup on the provided HTML. Links count = {0}, reInstateLinks = {1}, html = {0}.", links.Count, reInstateLinks, html);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21291781u), ex);
			}
			return flag;
		}
	}

	private void ProcessLinks(string html, List<string> links, bool reInstateLinks, out string processedHtml, SPReliabilityMonitor monitor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		processedHtml = null;
		HtmlParser val = new HtmlParser();
		IHtmlDocument val2 = val.Parse(html);
		string attribute = ((IParentNode)((IDocument)val2).Body).FirstElementChild.GetAttribute("data-sp-webpartdata");
		if (attribute == null)
		{
			string text = $"[LinkFixupHelper::ProcessLinks] The provided html is not properly formatted web part data html. Stop further processing. html = {html}";
			ULS.SendTraceTag(21291782u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
			monitor.UnexpectedFailure(0u, text);
			return;
		}
		string attribute2 = ((IParentNode)((IDocument)val2).Body).FirstElementChild.GetAttribute(SPLinksAppliedAttribute);
		if (reInstateLinks && attribute2 == null)
		{
			string output = $"[LinkFixupHelper::ProcessLinks] reInstateLinks is true but data-sp-splinksapplied attribute is absent. This is expected behaviour. reInstateLinks = {reInstateLinks}, html = {html}.";
			ULS.SendTraceTag(21291783u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, output);
			processedHtml = html;
			return;
		}
		if (!reInstateLinks && attribute2 != null)
		{
			string text2 = $"[LinkFixupHelper::ProcessLinks] reInstateLinks is false but data-sp-splinksapplied attribute is present. Stop further processing. reInstateLinks = {reInstateLinks}, html = {html}.";
			ULS.SendTraceTag(21291784u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text2);
			monitor.UnexpectedFailure(0u, text2);
			return;
		}
		ULS.SendTraceTag(21291785u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[LinkFixupHelper::ProcessLinks] data-sp-splinksapplied attribute = {0}, reInstateLinks = {1}.", (attribute2 == null) ? "NULL" : attribute2, reInstateLinks);
		if (!reInstateLinks && links.Count > 0)
		{
			ULS.SendTraceTag(21291786u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[LinkFixupHelper::ProcessLinks] reInstateLinks is false and links.Count is greater than 0. ({0}). Resetting the list.", links.Count);
			links = new List<string>();
		}
		ProcessLinkNodes(val2, reInstateLinks, links, monitor);
		StringBuilder sb = new StringBuilder((int)Math.Ceiling(1.45 * (double)html.Length));
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(sb), null);
		htmlTextWriter.NewLine = string.Empty;
		using (HtmlTextWriter htmlTextWriter2 = htmlTextWriter)
		{
			if (!reInstateLinks)
			{
				((IParentNode)((IDocument)val2).Body).FirstElementChild.SetAttribute(SPLinksAppliedAttribute, "true");
			}
			((IMarkupFormattable)((IDocument)val2).Body).ToHtml((TextWriter)htmlTextWriter2, (IMarkupFormatter)new HtmlMarkupFormatter());
		}
		processedHtml = ((IElement)((IDocument)val2).Body).InnerHtml;
	}

	private void ProcessLinkNodes(IHtmlDocument document, bool reInstateLinks, List<string> links, SPReliabilityMonitor monitor)
	{
		IHtmlCollection<IElement> val = ((IParentNode)document).QuerySelectorAll("img, video, a, link, area");
		foreach (IElement item in (IEnumerable<IElement>)val)
		{
			if (item.TagName.ToLower() == "img" || item.TagName.ToLower() == "video")
			{
				ProcessALinkNode(item, links, reInstateLinks, "src", monitor);
			}
			else if (item.TagName.ToLower() == "a" || item.TagName.ToLower() == "link" || item.TagName.ToLower() == "area")
			{
				ProcessALinkNode(item, links, reInstateLinks, "href", monitor);
			}
		}
	}

	private void ProcessALinkNode(IElement linkNode, List<string> links, bool reInstateLink, string attributeName, SPReliabilityMonitor monitor)
	{
		string attribute = linkNode.GetAttribute(attributeName);
		string attribute2 = linkNode.GetAttribute(SPLinkAttribute);
		if (!string.IsNullOrWhiteSpace(attribute))
		{
			if (reInstateLink)
			{
				ReInstateLinksInANode(linkNode, links, attributeName, attribute, attribute2, monitor);
			}
			else
			{
				ExtractLinksFromANode(linkNode, links, attributeName, attribute, attribute2, monitor);
			}
		}
	}

	private void ReInstateLinksInANode(IElement linkNode, List<string> links, string attributeName, string linkAttribute, string spLinkAttribute, SPReliabilityMonitor monitor)
	{
		Match match = Regex.Match(spLinkAttribute, LinkPlaceHolderRegex);
		if (!match.Success || match.Groups.Count < 2 || !int.TryParse(match.Groups[1].Value, out var result))
		{
			string text = $"[LinkFixupHelper::ProcessALinkNode] Invalid value of SPLINK attribute. SPLINK placeholder = {linkAttribute}, match group count = {match.Groups.Count}, linkNode.OuterHtml = {linkNode.OuterHtml}. Stop processing this node.";
			ULS.SendTraceTag(21291787u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
			monitor.UnexpectedFailure(0u, text);
			return;
		}
		if (result < 0 || result >= links.Count)
		{
			string text2 = $"[LinkFixupHelper::ProcessALinkNode] Out of range value of SPLINK index. SPLINK placeholder = {linkAttribute}, index = {result}, links Count = {links.Count}, linkNode.OuterHtml = {linkNode.OuterHtml}. Stop processing this node.";
			ULS.SendTraceTag(21291788u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text2);
			monitor.UnexpectedFailure(0u, text2);
			return;
		}
		string text3 = links[result];
		if (string.IsNullOrWhiteSpace(text3))
		{
			string text4 = string.Format("[LinkFixupHelper::ProcessALinkNode] Invalid value of fixed link. SPLINK placeholder = {0}, index = {1}, fixedUpLink = {2}, linkNode.OuterHtml = {0}. Stop processing this node.", linkAttribute, result, (text3 == null) ? "NULL" : text3, linkNode.OuterHtml);
			ULS.SendTraceTag(21291789u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text4);
			monitor.UnexpectedFailure(0u, text4);
		}
		else
		{
			linkNode.SetAttribute(attributeName, text3);
		}
	}

	private void ExtractLinksFromANode(IElement linkNode, List<string> links, string attributeName, string linkAttribute, string spLinkAttribute, SPReliabilityMonitor monitor)
	{
		if (spLinkAttribute != null)
		{
			string output = $"[LinkFixupHelper::ProcessLinks] reInstateLink is false and link contains SPLINK placeholder. link = {linkAttribute}, linkNode.OuterHtml = {linkNode.OuterHtml}.";
			ULS.SendTraceTag(21291790u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, output);
		}
		linkNode.SetAttribute(SPLinkAttribute, CreateLinkPlaceHolder(links.Count));
		links.Add(linkAttribute);
	}

	private string CreateLinkPlaceHolder(int index)
	{
		return LinkPlaceHolderPrefix + index + "__";
	}
}

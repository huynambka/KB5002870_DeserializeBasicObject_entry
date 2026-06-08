using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Html;
using AngleSharp.Parser.Html;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010B9 RID: 4281
	internal class LinkFixupHelper
	{
		// Token: 0x0600AC71 RID: 44145 RVA: 0x00456234 File Offset: 0x00454434
		public bool TryProcessLinks(string html, List<string> links, bool reInstateLinks, out string processedHtml)
		{
			bool flag = false;
			bool flag2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("LinkFixupHelper.TryProcessLinks", TaggingUtilities.ReserveTag(21291746U), TaggingUtilities.ReserveTag(21291747U), TaggingUtilities.ReserveTag(21291776U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("LinkFixupHelper.TryProcessLinks", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter()
				}))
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
						ULS.SendTraceTag(21291777U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[LinkFixupHelper::TryProcessLinks] Processing links for html. html = {0}, links.Count = {1}, reInstateLinks = {2}", new object[] { html, links.Count, reInstateLinks });
						this.ProcessLinks(html, links, reInstateLinks, out processedHtml, spreliabilityMonitor);
						if (processedHtml == null)
						{
							flag = false;
							string text = string.Format("[LinkFixupHelper::TryProcessLinks] Failed to perform LinFixup on the provided HTML. Links count = {0}, reInstateLinks = {1}, html = {2}.", links.Count, reInstateLinks, html);
							ULS.SendTraceTag(21291778U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
							spreliabilityMonitor.UnexpectedFailure(0U, text, null);
						}
						else
						{
							flag = true;
							ULS.SendTraceTag(21291779U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[LinkFixupHelper::TryProcessLinks] Successfully completed processing links.");
							spreliabilityMonitor.Success(null);
						}
					}
					catch (Exception ex)
					{
						processedHtml = null;
						flag = false;
						ULS.SendExceptionTag(21291780U, ULSCat.msoulscat_WSS_WebParts, ex, "[LinkFixupHelper::TryProcessLinks] Failed to perform LinFixup on the provided HTML. Links count = {0}, reInstateLinks = {1}, html = {0}.", new object[] { links.Count, reInstateLinks, html });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21291781U), ex, null);
					}
					flag2 = flag;
				}
			}
			return flag2;
		}

		// Token: 0x0600AC72 RID: 44146 RVA: 0x00456420 File Offset: 0x00454620
		private void ProcessLinks(string html, List<string> links, bool reInstateLinks, out string processedHtml, SPReliabilityMonitor monitor)
		{
			processedHtml = null;
			HtmlParser htmlParser = new HtmlParser();
			IHtmlDocument htmlDocument = htmlParser.Parse(html);
			if (htmlDocument.Body.FirstElementChild.GetAttribute("data-sp-webpartdata") == null)
			{
				string text = string.Format("[LinkFixupHelper::ProcessLinks] The provided html is not properly formatted web part data html. Stop further processing. html = {0}", html);
				ULS.SendTraceTag(21291782U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
				monitor.UnexpectedFailure(0U, text, null);
				return;
			}
			string attribute = htmlDocument.Body.FirstElementChild.GetAttribute(LinkFixupHelper.SPLinksAppliedAttribute);
			if (reInstateLinks && attribute == null)
			{
				string text2 = string.Format("[LinkFixupHelper::ProcessLinks] reInstateLinks is true but data-sp-splinksapplied attribute is absent. This is expected behaviour. reInstateLinks = {0}, html = {1}.", reInstateLinks, html);
				ULS.SendTraceTag(21291783U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, text2);
				processedHtml = html;
				return;
			}
			if (!reInstateLinks && attribute != null)
			{
				string text3 = string.Format("[LinkFixupHelper::ProcessLinks] reInstateLinks is false but data-sp-splinksapplied attribute is present. Stop further processing. reInstateLinks = {0}, html = {1}.", reInstateLinks, html);
				ULS.SendTraceTag(21291784U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text3);
				monitor.UnexpectedFailure(0U, text3, null);
				return;
			}
			ULS.SendTraceTag(21291785U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[LinkFixupHelper::ProcessLinks] data-sp-splinksapplied attribute = {0}, reInstateLinks = {1}.", new object[]
			{
				(attribute == null) ? "NULL" : attribute,
				reInstateLinks
			});
			if (!reInstateLinks && links.Count > 0)
			{
				ULS.SendTraceTag(21291786U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[LinkFixupHelper::ProcessLinks] reInstateLinks is false and links.Count is greater than 0. ({0}). Resetting the list.", new object[] { links.Count });
				links = new List<string>();
			}
			this.ProcessLinkNodes(htmlDocument, reInstateLinks, links, monitor);
			StringBuilder stringBuilder = new StringBuilder((int)Math.Ceiling(1.45 * (double)html.Length));
			using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder), null)
			{
				NewLine = string.Empty
			})
			{
				if (!reInstateLinks)
				{
					htmlDocument.Body.FirstElementChild.SetAttribute(LinkFixupHelper.SPLinksAppliedAttribute, "true");
				}
				htmlDocument.Body.ToHtml(htmlTextWriter, new HtmlMarkupFormatter());
			}
			processedHtml = htmlDocument.Body.InnerHtml;
		}

		// Token: 0x0600AC73 RID: 44147 RVA: 0x00456624 File Offset: 0x00454824
		private void ProcessLinkNodes(IHtmlDocument document, bool reInstateLinks, List<string> links, SPReliabilityMonitor monitor)
		{
			IHtmlCollection<IElement> htmlCollection = document.QuerySelectorAll("img, video, a, link, area");
			foreach (IElement element in htmlCollection)
			{
				if (element.TagName.ToLower() == "img" || element.TagName.ToLower() == "video")
				{
					this.ProcessALinkNode(element, links, reInstateLinks, "src", monitor);
				}
				else if (element.TagName.ToLower() == "a" || element.TagName.ToLower() == "link" || element.TagName.ToLower() == "area")
				{
					this.ProcessALinkNode(element, links, reInstateLinks, "href", monitor);
				}
			}
		}

		// Token: 0x0600AC74 RID: 44148 RVA: 0x0045670C File Offset: 0x0045490C
		private void ProcessALinkNode(IElement linkNode, List<string> links, bool reInstateLink, string attributeName, SPReliabilityMonitor monitor)
		{
			string attribute = linkNode.GetAttribute(attributeName);
			string attribute2 = linkNode.GetAttribute(LinkFixupHelper.SPLinkAttribute);
			if (string.IsNullOrWhiteSpace(attribute))
			{
				return;
			}
			if (reInstateLink)
			{
				this.ReInstateLinksInANode(linkNode, links, attributeName, attribute, attribute2, monitor);
				return;
			}
			this.ExtractLinksFromANode(linkNode, links, attributeName, attribute, attribute2, monitor);
		}

		// Token: 0x0600AC75 RID: 44149 RVA: 0x00456758 File Offset: 0x00454958
		private void ReInstateLinksInANode(IElement linkNode, List<string> links, string attributeName, string linkAttribute, string spLinkAttribute, SPReliabilityMonitor monitor)
		{
			Match match = Regex.Match(spLinkAttribute, LinkFixupHelper.LinkPlaceHolderRegex);
			int num;
			if (!match.Success || match.Groups.Count < 2 || !int.TryParse(match.Groups[1].Value, out num))
			{
				string text = string.Format("[LinkFixupHelper::ProcessALinkNode] Invalid value of SPLINK attribute. SPLINK placeholder = {0}, match group count = {1}, linkNode.OuterHtml = {2}. Stop processing this node.", linkAttribute, match.Groups.Count, linkNode.OuterHtml);
				ULS.SendTraceTag(21291787U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
				monitor.UnexpectedFailure(0U, text, null);
				return;
			}
			if (num < 0 || num >= links.Count)
			{
				string text2 = string.Format("[LinkFixupHelper::ProcessALinkNode] Out of range value of SPLINK index. SPLINK placeholder = {0}, index = {1}, links Count = {2}, linkNode.OuterHtml = {3}. Stop processing this node.", new object[] { linkAttribute, num, links.Count, linkNode.OuterHtml });
				ULS.SendTraceTag(21291788U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text2);
				monitor.UnexpectedFailure(0U, text2, null);
				return;
			}
			string text3 = links[num];
			if (string.IsNullOrWhiteSpace(text3))
			{
				string text4 = string.Format("[LinkFixupHelper::ProcessALinkNode] Invalid value of fixed link. SPLINK placeholder = {0}, index = {1}, fixedUpLink = {2}, linkNode.OuterHtml = {0}. Stop processing this node.", new object[]
				{
					linkAttribute,
					num,
					(text3 == null) ? "NULL" : text3,
					linkNode.OuterHtml
				});
				ULS.SendTraceTag(21291789U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text4);
				monitor.UnexpectedFailure(0U, text4, null);
				return;
			}
			linkNode.SetAttribute(attributeName, text3);
		}

		// Token: 0x0600AC76 RID: 44150 RVA: 0x004568C8 File Offset: 0x00454AC8
		private void ExtractLinksFromANode(IElement linkNode, List<string> links, string attributeName, string linkAttribute, string spLinkAttribute, SPReliabilityMonitor monitor)
		{
			if (spLinkAttribute != null)
			{
				string text = string.Format("[LinkFixupHelper::ProcessLinks] reInstateLink is false and link contains SPLINK placeholder. link = {0}, linkNode.OuterHtml = {1}.", linkAttribute, linkNode.OuterHtml);
				ULS.SendTraceTag(21291790U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
			}
			linkNode.SetAttribute(LinkFixupHelper.SPLinkAttribute, this.CreateLinkPlaceHolder(links.Count));
			links.Add(linkAttribute);
		}

		// Token: 0x0600AC77 RID: 44151 RVA: 0x0045691D File Offset: 0x00454B1D
		private string CreateLinkPlaceHolder(int index)
		{
			return LinkFixupHelper.LinkPlaceHolderPrefix + index + "__";
		}

		// Token: 0x04006309 RID: 25353
		private static string LinkPlaceHolderPrefix = "__SPLINK__";

		// Token: 0x0400630A RID: 25354
		private static string SPLinksAppliedAttribute = "data-sp-splinksapplied";

		// Token: 0x0400630B RID: 25355
		private static string SPLinkAttribute = "data-sp-splink";

		// Token: 0x0400630C RID: 25356
		private static string LinkPlaceHolderRegex = "^" + LinkFixupHelper.LinkPlaceHolderPrefix + "(\\d+)__$";
	}
}

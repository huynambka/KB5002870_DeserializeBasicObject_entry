using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RSSAggregatorWebPartMobileAdapter : MossWebPartMobileAdapterBase
{
	private XmlDocument docInternal;

	protected RSSAggregatorWebPart Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return ((WebPartMobileAdapter)this).Control as RSSAggregatorWebPart;
		}
	}

	private XmlDocument XMLDocumentInternal
	{
		get
		{
			if (docInternal == null && Control != null && !string.IsNullOrEmpty(Control.RSSXmlData))
			{
				docInternal = new XmlDocument();
				try
				{
					using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Control.RSSXmlData));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					docInternal.Load(xmlTextReader);
				}
				catch (XmlException)
				{
					throw new NotSupportedException();
				}
			}
			return docInternal;
		}
	}

	protected override int ItemCount
	{
		get
		{
			if (XMLDocumentInternal == null || string.IsNullOrEmpty(XMLDocumentInternal.InnerText) || XMLDocumentInternal.DocumentElement == null)
			{
				return 0;
			}
			int num = 0;
			if ("rss" == XMLDocumentInternal.DocumentElement.Name)
			{
				num = XMLDocumentInternal.DocumentElement.SelectNodes("channel/item/title")?.Count ?? 0;
			}
			if ("rdf:RDF" == XMLDocumentInternal.DocumentElement.Name)
			{
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(XMLDocumentInternal.NameTable);
				xmlNamespaceManager.AddNamespace("rdf", "http://www.w3.org/1999/02/22-rdf-syntax-ns#");
				xmlNamespaceManager.AddNamespace("rss1", "http://purl.org/rss/1.0/");
				num = XMLDocumentInternal.DocumentElement.SelectNodes("rss1:item", xmlNamespaceManager)?.Count ?? 0;
			}
			if ("feed" == XMLDocumentInternal.DocumentElement.Name)
			{
				XmlNamespaceManager xmlNamespaceManager2 = new XmlNamespaceManager(XMLDocumentInternal.NameTable);
				xmlNamespaceManager2.AddNamespace("atom", "http://www.w3.org/2005/Atom");
				num = XMLDocumentInternal.DocumentElement.SelectNodes("atom:entry", xmlNamespaceManager2)?.Count ?? 0;
				if (num == 0)
				{
					xmlNamespaceManager2.AddNamespace("atom2", "http://purl.org/atom/ns#");
					num = XMLDocumentInternal.DocumentElement.SelectNodes("atom2:entry", xmlNamespaceManager2)?.Count ?? 0;
				}
			}
			if (Control.FeedLimit >= num)
			{
				return num;
			}
			return Control.FeedLimit;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	protected override void OnLoadForMobile(EventArgs e)
	{
		((WebPartMobileAdapter)this).OnLoadForMobile(e);
		Control.EnsureRSSData();
	}

	private void CreateSummaryViewControlForRSS(XmlDocument doc)
	{
		int num = 0;
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("channel/item/title");
		foreach (XmlNode item in xmlNodeList)
		{
			if (num < Control.FeedLimit && num < ItemCountForSummaryView)
			{
				((WebPartMobileAdapter)this).Controls.Add(CreateItemBulletControl());
				((WebPartMobileAdapter)this).Controls.Add(base.ControlCreator.CreateLabelControl(item.InnerText, bold: false, breakAfter: true));
				num = checked(num + 1);
				continue;
			}
			break;
		}
		if (num < ItemCount)
		{
			Link child = CreateMoreLinkControl();
			((WebPartMobileAdapter)this).Controls.Add(child);
		}
	}

	private void CreateSummaryViewControlForRDF(XmlDocument doc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
		xmlNamespaceManager.AddNamespace("rdf", "http://www.w3.org/1999/02/22-rdf-syntax-ns#");
		xmlNamespaceManager.AddNamespace("rss1", "http://purl.org/rss/1.0/");
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("rss1:item", xmlNamespaceManager);
		if (xmlNodeList.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode xmlNode2 = item.SelectSingleNode("rss1:title", xmlNamespaceManager);
			if (num < Control.FeedLimit && num < ItemCountForSummaryView)
			{
				((WebPartMobileAdapter)this).Controls.Add(CreateItemBulletControl());
				((WebPartMobileAdapter)this).Controls.Add(base.ControlCreator.CreateLabelControl(xmlNode2.InnerText, bold: false, breakAfter: true));
				num = checked(num + 1);
				continue;
			}
			break;
		}
		if (num < ItemCount)
		{
			Link child = CreateMoreLinkControl();
			((WebPartMobileAdapter)this).Controls.Add(child);
		}
	}

	private void CreateSummaryViewControlForATOM(XmlDocument doc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
		xmlNamespaceManager.AddNamespace("atom", "http://www.w3.org/2005/Atom");
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("atom:entry", xmlNamespaceManager);
		checked
		{
			if (xmlNodeList.Count != 0)
			{
				int num = 0;
				foreach (XmlNode item in xmlNodeList)
				{
					XmlNode xmlNode2 = item.SelectSingleNode("atom:title", xmlNamespaceManager);
					if (num < Control.FeedLimit && num < ItemCountForSummaryView)
					{
						((WebPartMobileAdapter)this).Controls.Add(CreateItemBulletControl());
						((WebPartMobileAdapter)this).Controls.Add(base.ControlCreator.CreateLabelControl(xmlNode2.InnerText, bold: false, breakAfter: true));
						num++;
						continue;
					}
					break;
				}
				if (num < ItemCount)
				{
					Link child = CreateMoreLinkControl();
					((WebPartMobileAdapter)this).Controls.Add(child);
				}
				return;
			}
			xmlNamespaceManager.AddNamespace("atom2", "http://purl.org/atom/ns#");
			xmlNodeList = doc.DocumentElement.SelectNodes("atom2:entry", xmlNamespaceManager);
			if (xmlNodeList.Count == 0)
			{
				return;
			}
			int num2 = 0;
			foreach (XmlNode item2 in xmlNodeList)
			{
				XmlNode xmlNode4 = item2.SelectSingleNode("atom2:title", xmlNamespaceManager);
				if (num2 < Control.FeedLimit && num2 < ItemCountForSummaryView)
				{
					((WebPartMobileAdapter)this).Controls.Add(CreateItemBulletControl());
					((WebPartMobileAdapter)this).Controls.Add(base.ControlCreator.CreateLabelControl(xmlNode4.InnerText, bold: false, breakAfter: true));
					num2++;
					continue;
				}
				break;
			}
			if (num2 < ItemCount)
			{
				Link child2 = CreateMoreLinkControl();
				((WebPartMobileAdapter)this).Controls.Add(child2);
			}
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForSummaryView()
	{
		CreateControlsForWebPartHeader((WebPartIconLink)1);
		if (XMLDocumentInternal != null)
		{
			if ("rss" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateSummaryViewControlForRSS(XMLDocumentInternal);
			}
			else if ("rdf:RDF" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateSummaryViewControlForRDF(XMLDocumentInternal);
			}
			else if ("feed" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateSummaryViewControlForATOM(XMLDocumentInternal);
			}
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private void CreateControlsForDetailView(XmlNode titleNode, XmlNode linkNode, XmlNode dateNode, XmlNode descriptionNode)
	{
		if (titleNode != null && linkNode != null)
		{
			((WebPartMobileAdapter)this).Controls.Add(CreateItemBulletControl());
			((WebPartMobileAdapter)this).Controls.Add(base.ControlCreator.CreateLinkControl(titleNode.InnerText, linkNode.InnerText, bold: false, breakAfter: true, encodeUrl: true));
		}
		if (dateNode != null)
		{
			((WebPartMobileAdapter)this).Controls.Add(base.ControlCreator.CreateLabelControl(dateNode.InnerText, bold: false, breakAfter: true));
		}
		if (descriptionNode != null)
		{
			((WebPartMobileAdapter)this).Controls.Add(base.ControlCreator.CreateTextViewControl(descriptionNode.InnerText, bold: false, breakAfter: false));
		}
		MobileControl mobileControl = base.ControlCreator.InstantiateTemplatedControl("MobileDefaultSeparator");
		if (mobileControl != null)
		{
			((WebPartMobileAdapter)this).Controls.Add(mobileControl);
		}
	}

	private void CreateDetailViewControlForRSS(XmlDocument doc)
	{
		int num = 0;
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("channel/item");
		foreach (XmlNode item in xmlNodeList)
		{
			if (num < Control.FeedLimit)
			{
				XmlNode titleNode = item.SelectSingleNode("title");
				XmlNode linkNode = item.SelectSingleNode("link");
				XmlNode dateNode = item.SelectSingleNode("pubDate");
				XmlNode descriptionNode = item.SelectSingleNode("description");
				CreateControlsForDetailView(titleNode, linkNode, dateNode, descriptionNode);
				num = checked(num + 1);
				continue;
			}
			break;
		}
	}

	private void CreateDetailViewControlForRDF(XmlDocument doc)
	{
		int num = 0;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
		xmlNamespaceManager.AddNamespace("rdf", "http://www.w3.org/1999/02/22-rdf-syntax-ns#");
		xmlNamespaceManager.AddNamespace("rss1", "http://purl.org/rss/1.0/");
		xmlNamespaceManager.AddNamespace("dc", "http://purl.org/dc/elements/1.1/");
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("rss1:item", xmlNamespaceManager);
		if (xmlNodeList.Count == 0)
		{
			return;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			if (num < Control.FeedLimit)
			{
				XmlNode titleNode = item.SelectSingleNode("rss1:title", xmlNamespaceManager);
				XmlNode linkNode = item.SelectSingleNode("rss1:link", xmlNamespaceManager);
				XmlNode descriptionNode = item.SelectSingleNode("rss1:description", xmlNamespaceManager);
				XmlNode dateNode = item.SelectSingleNode("dc:date", xmlNamespaceManager);
				CreateControlsForDetailView(titleNode, linkNode, dateNode, descriptionNode);
				num = checked(num + 1);
				continue;
			}
			break;
		}
	}

	private void CreateDetailViewControlForATOM(XmlDocument doc)
	{
		int num = 0;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
		xmlNamespaceManager.AddNamespace("atom", "http://www.w3.org/2005/Atom");
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("atom:entry", xmlNamespaceManager);
		checked
		{
			if (xmlNodeList.Count != 0)
			{
				foreach (XmlNode item in xmlNodeList)
				{
					if (num >= Control.FeedLimit)
					{
						break;
					}
					XmlNode titleNode = item.SelectSingleNode("atom:title", xmlNamespaceManager);
					XmlNode linkNode = item.SelectSingleNode("atom:link/@href", xmlNamespaceManager);
					XmlNode descriptionNode = item.SelectSingleNode("atom:content", xmlNamespaceManager);
					XmlNode dateNode = item.SelectSingleNode("atom:updated", xmlNamespaceManager);
					CreateControlsForDetailView(titleNode, linkNode, dateNode, descriptionNode);
					num++;
				}
				return;
			}
			xmlNamespaceManager.AddNamespace("atom2", "http://purl.org/atom/ns#");
			xmlNodeList = doc.DocumentElement.SelectNodes("atom2:entry", xmlNamespaceManager);
			if (xmlNodeList.Count == 0)
			{
				return;
			}
			foreach (XmlNode item2 in xmlNodeList)
			{
				if (num < Control.FeedLimit)
				{
					XmlNode titleNode2 = item2.SelectSingleNode("atom2:title", xmlNamespaceManager);
					XmlNode linkNode2 = item2.SelectSingleNode("atom2:link/@href", xmlNamespaceManager);
					XmlNode descriptionNode2 = item2.SelectSingleNode("atom2:content", xmlNamespaceManager);
					XmlNode dateNode2 = item2.SelectSingleNode("atom2:updated", xmlNamespaceManager);
					CreateControlsForDetailView(titleNode2, linkNode2, dateNode2, descriptionNode2);
					num++;
					continue;
				}
				break;
			}
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForDetailView()
	{
		CreateControlsForWebPartHeader((WebPartIconLink)2);
		if (XMLDocumentInternal != null)
		{
			if ("rss" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateDetailViewControlForRSS(XMLDocumentInternal);
			}
			else if ("rdf:RDF" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateDetailViewControlForRDF(XMLDocumentInternal);
			}
			else if ("feed" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateDetailViewControlForATOM(XMLDocumentInternal);
			}
		}
	}

	protected override System.Web.UI.MobileControls.Label CreateMossWebPartLabel()
	{
		if (XMLDocumentInternal == null || string.IsNullOrEmpty(XMLDocumentInternal.InnerText) || XMLDocumentInternal.DocumentElement == null)
		{
			return ((WebPartMobileAdapter)this).CreateWebPartLabel();
		}
		XmlNode xmlNode = null;
		if ("rss" == XMLDocumentInternal.DocumentElement.Name)
		{
			xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("channel/title");
		}
		if ("rdf:RDF" == XMLDocumentInternal.DocumentElement.Name)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(XMLDocumentInternal.NameTable);
			xmlNamespaceManager.AddNamespace("rdf", "http://www.w3.org/1999/02/22-rdf-syntax-ns#");
			xmlNamespaceManager.AddNamespace("rss1", "http://purl.org/rss/1.0/");
			xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("rss1:channel/rss1:title", xmlNamespaceManager);
		}
		if ("feed" == XMLDocumentInternal.DocumentElement.Name)
		{
			XmlNamespaceManager xmlNamespaceManager2 = new XmlNamespaceManager(XMLDocumentInternal.NameTable);
			xmlNamespaceManager2.AddNamespace("atom", "http://www.w3.org/2005/Atom");
			xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("atom:title", xmlNamespaceManager2);
			if (xmlNode == null)
			{
				xmlNamespaceManager2.AddNamespace("atom2", "http://purl.org/atom/ns#");
				xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("atom2:title", xmlNamespaceManager2);
			}
		}
		if (xmlNode == null)
		{
			return ((WebPartMobileAdapter)this).CreateWebPartLabel();
		}
		System.Web.UI.MobileControls.Label label = new System.Web.UI.MobileControls.Label();
		label.Text = xmlNode.InnerText;
		label.Font.Bold = BooleanOption.True;
		return label;
	}

	protected override Link CreateMoreLinkControl()
	{
		if (XMLDocumentInternal == null || string.IsNullOrEmpty(XMLDocumentInternal.InnerText) || XMLDocumentInternal.DocumentElement == null)
		{
			return base.CreateMoreLinkControl();
		}
		XmlNode xmlNode = null;
		if ("rss" == XMLDocumentInternal.DocumentElement.Name)
		{
			xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("channel/link");
		}
		if (xmlNode == null)
		{
			return base.CreateMoreLinkControl();
		}
		Link link = new Link();
		link.Text = SPResource.GetString(CultureInfo.CurrentCulture, "HelpUIMoreItems", new object[0]);
		link.NavigateUrl = xmlNode.InnerText;
		link.BreakAfter = true;
		return link;
	}

	protected override void CreateControlsForSummaryViewAdv()
	{
		CreateControlsForWebPartHeaderAdv((WebPartIconLink)1);
		if (XMLDocumentInternal != null)
		{
			if ("rss" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateSummaryViewControlForRSSAdv(XMLDocumentInternal);
			}
			else if ("rdf:RDF" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateSummaryViewControlForRDFAdv(XMLDocumentInternal);
			}
			else if ("feed" == XMLDocumentInternal.DocumentElement.Name)
			{
				CreateSummaryViewControlForATOMAdv(XMLDocumentInternal);
			}
		}
	}

	private void CreateSummaryViewControlForRSSAdv(XmlDocument doc)
	{
		int num = 0;
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("channel/item/title");
		foreach (XmlNode item in xmlNodeList)
		{
			if (num < Control.FeedLimit && num < ItemCountForSummaryView)
			{
				((WebPartMobileAdapter)this).Controls.Add(CreateLabelControlAdv(item.InnerText));
				((WebPartMobileAdapter)this).Controls.Add(new LiteralControl("<br/>"));
				num = checked(num + 1);
				continue;
			}
			break;
		}
		if (num < ItemCount)
		{
			HyperLink child = CreateMoreLinkControlAdv();
			((WebPartMobileAdapter)this).Controls.Add(child);
		}
	}

	private void CreateSummaryViewControlForRDFAdv(XmlDocument doc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
		xmlNamespaceManager.AddNamespace("rdf", "http://www.w3.org/1999/02/22-rdf-syntax-ns#");
		xmlNamespaceManager.AddNamespace("rss1", "http://purl.org/rss/1.0/");
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("rss1:item", xmlNamespaceManager);
		if (xmlNodeList.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode xmlNode2 = item.SelectSingleNode("rss1:title", xmlNamespaceManager);
			if (num < Control.FeedLimit && num < ItemCountForSummaryView)
			{
				((WebPartMobileAdapter)this).Controls.Add(CreateLabelControlAdv(xmlNode2.InnerText));
				((WebPartMobileAdapter)this).Controls.Add(new LiteralControl("<br/>"));
				num = checked(num + 1);
				continue;
			}
			break;
		}
		if (num < ItemCount)
		{
			HyperLink child = CreateMoreLinkControlAdv();
			((WebPartMobileAdapter)this).Controls.Add(child);
			((WebPartMobileAdapter)this).Controls.Add(new LiteralControl("<br/>"));
		}
	}

	private void CreateSummaryViewControlForATOMAdv(XmlDocument doc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
		xmlNamespaceManager.AddNamespace("atom", "http://www.w3.org/2005/Atom");
		XmlNodeList xmlNodeList = doc.DocumentElement.SelectNodes("atom:entry", xmlNamespaceManager);
		checked
		{
			if (xmlNodeList.Count != 0)
			{
				int num = 0;
				foreach (XmlNode item in xmlNodeList)
				{
					XmlNode xmlNode2 = item.SelectSingleNode("atom:title", xmlNamespaceManager);
					if (num < Control.FeedLimit && num < ItemCountForSummaryView)
					{
						((WebPartMobileAdapter)this).Controls.Add(CreateLabelControlAdv(xmlNode2.InnerText));
						((WebPartMobileAdapter)this).Controls.Add(new LiteralControl("<br/>"));
						num++;
						continue;
					}
					break;
				}
				if (num < ItemCount)
				{
					HyperLink child = CreateMoreLinkControlAdv();
					((WebPartMobileAdapter)this).Controls.Add(child);
					((WebPartMobileAdapter)this).Controls.Add(new LiteralControl("<br/>"));
				}
				return;
			}
			xmlNamespaceManager.AddNamespace("atom2", "http://purl.org/atom/ns#");
			xmlNodeList = doc.DocumentElement.SelectNodes("atom2:entry", xmlNamespaceManager);
			if (xmlNodeList.Count == 0)
			{
				return;
			}
			int num2 = 0;
			foreach (XmlNode item2 in xmlNodeList)
			{
				XmlNode xmlNode4 = item2.SelectSingleNode("atom2:title", xmlNamespaceManager);
				if (num2 < Control.FeedLimit && num2 < ItemCountForSummaryView)
				{
					((WebPartMobileAdapter)this).Controls.Add(CreateLabelControlAdv(xmlNode4.InnerText));
					((WebPartMobileAdapter)this).Controls.Add(new LiteralControl("<br/>"));
					num2++;
					continue;
				}
				break;
			}
			if (num2 < ItemCount)
			{
				HyperLink child2 = CreateMoreLinkControlAdv();
				((WebPartMobileAdapter)this).Controls.Add(child2);
				((WebPartMobileAdapter)this).Controls.Add(new LiteralControl("<br/>"));
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override System.Web.UI.WebControls.Label CreateMossWebPartLabelAdv()
	{
		if (XMLDocumentInternal == null || string.IsNullOrEmpty(XMLDocumentInternal.InnerText) || XMLDocumentInternal.DocumentElement == null)
		{
			return ((WebPartMobileAdapter)this).CreateWebPartLabelAdv();
		}
		XmlNode xmlNode = null;
		if ("rss" == XMLDocumentInternal.DocumentElement.Name)
		{
			xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("channel/title");
		}
		if ("rdf:RDF" == XMLDocumentInternal.DocumentElement.Name)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(XMLDocumentInternal.NameTable);
			xmlNamespaceManager.AddNamespace("rdf", "http://www.w3.org/1999/02/22-rdf-syntax-ns#");
			xmlNamespaceManager.AddNamespace("rss1", "http://purl.org/rss/1.0/");
			xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("rss1:channel/rss1:title", xmlNamespaceManager);
		}
		if ("feed" == XMLDocumentInternal.DocumentElement.Name)
		{
			XmlNamespaceManager xmlNamespaceManager2 = new XmlNamespaceManager(XMLDocumentInternal.NameTable);
			xmlNamespaceManager2.AddNamespace("atom", "http://www.w3.org/2005/Atom");
			xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("atom:title", xmlNamespaceManager2);
			if (xmlNode == null)
			{
				xmlNamespaceManager2.AddNamespace("atom2", "http://purl.org/atom/ns#");
				xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("atom2:title", xmlNamespaceManager2);
			}
		}
		if (xmlNode == null)
		{
			return ((WebPartMobileAdapter)this).CreateWebPartLabelAdv();
		}
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = xmlNode.InnerText;
		label.CssClass = "mb-wp-title-text";
		return label;
	}

	protected override HyperLink CreateMoreLinkControlAdv()
	{
		if (XMLDocumentInternal == null || string.IsNullOrEmpty(XMLDocumentInternal.InnerText) || XMLDocumentInternal.DocumentElement == null)
		{
			return base.CreateMoreLinkControlAdv();
		}
		XmlNode xmlNode = null;
		if ("rss" == XMLDocumentInternal.DocumentElement.Name)
		{
			xmlNode = XMLDocumentInternal.DocumentElement.SelectSingleNode("channel/link");
		}
		if (xmlNode == null)
		{
			return base.CreateMoreLinkControlAdv();
		}
		HyperLink hyperLink = new HyperLink();
		hyperLink.Text = SPResource.GetString(CultureInfo.CurrentCulture, "HelpUIMoreItems", new object[0]);
		hyperLink.NavigateUrl = xmlNode.InnerText;
		hyperLink.CssClass = "mb-wp-more-link";
		return hyperLink;
	}
}

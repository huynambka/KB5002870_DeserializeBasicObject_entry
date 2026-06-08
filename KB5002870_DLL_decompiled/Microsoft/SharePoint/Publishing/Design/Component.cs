using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Design;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class Component
{
	private const int MaxSoapRequestSize = 1048576;

	private const string WebServiceUpdateIdAttributeName = "UpdateID";

	private const string LocalUpdateIdAttributeName = "__UpdateID";

	private const string LocalElementIsRegionAttributeName = "__IsRegion";

	internal static readonly string specialVirtualPathForParseControl = "~/A8DE4D93-011D-4C53-A9D3-692D2B241816.aspx";

	private static Regex matchNamespaceAssembly = new Regex("^Namespace=\"(.*?)\"\\s+Assembly=\"(.*)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex matchContentPlaceHolderElement = new Regex("</?asp:ContentPlaceHolder.*?>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private string name;

	private string componentName;

	private string description;

	private string icon;

	private Control controls;

	private XElement markupTree;

	private string snippet;

	private string startPreview = "PS: " + Resources.GetString("HtmlDesignStartPreviewComment");

	private string endPreview = "PE: " + Resources.GetString("HtmlDesignEndPreviewComment");

	private bool isContainer;

	private bool snippetHasPreviews = true;

	private static Regex regionsResponse = new Regex("^(?'regions'<Regions>.*</Regions>)(?'html'.*)$", RegexOptions.Compiled | RegexOptions.Singleline);

	internal IDictionary<KeyValuePair<string, string>, string> OverrideValues { get; private set; }

	internal IList<string> ErrorMessages { get; set; }

	internal SPSite SiteCollectionForPreview { get; set; }

	internal string Name
	{
		get
		{
			return name;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "name");
			name = value;
		}
	}

	internal string ComponentName
	{
		get
		{
			return componentName;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "componentName");
			componentName = value;
		}
	}

	internal bool IsContainer
	{
		private get
		{
			return isContainer;
		}
		set
		{
			isContainer = value;
		}
	}

	private bool shouldIndent => IsContainer;

	internal string Description
	{
		get
		{
			return description;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "description");
			description = value;
		}
	}

	internal string Icon
	{
		get
		{
			return icon;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "icon");
			icon = value;
		}
	}

	internal XElement MarkupTree
	{
		get
		{
			return markupTree;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "markupTree");
			markupTree = value;
		}
	}

	internal XElement SnippetTree { get; set; }

	internal string Snippet
	{
		get
		{
			return snippet;
		}
		set
		{
			snippet = value;
		}
	}

	internal Control Controls
	{
		get
		{
			return controls;
		}
		set
		{
			controls = value;
		}
	}

	internal string PreviewPageContext { get; set; }

	internal bool HasDivAround { get; set; }

	internal Component()
	{
		OverrideValues = new Dictionary<KeyValuePair<string, string>, string>();
		ErrorMessages = new List<string>();
		HasDivAround = true;
		IsContainer = false;
	}

	internal IList<ComponentPropertyGroupCollection> GetPropertyGroupCollection()
	{
		IList<ComponentPropertyGroupCollection> list = new List<ComponentPropertyGroupCollection>();
		if (MarkupTree != null)
		{
			XDocument doc = XDocument.Parse(MarkupTree.ToString());
			GetPropertyGroupCollection(list, doc, Controls);
		}
		return list;
	}

	private void GetPropertyGroupCollection(IList<ComponentPropertyGroupCollection> list, XDocument doc, Control control)
	{
		using (IEnumerator<XElement> enumerator = (from c in doc.Root.DescendantNodesAndSelf().OfType<XElement>()
			where c.Name.LocalName.Equals(control.GetType().Name, StringComparison.OrdinalIgnoreCase)
			select c).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				XElement current = enumerator.Current;
				list.Add(new ComponentPropertyGroupCollection(this, control, current.Attributes(), OverrideValues));
			}
		}
		if (!control.HasControls())
		{
			return;
		}
		foreach (Control control2 in control.Controls)
		{
			GetPropertyGroupCollection(list, doc, control2);
		}
	}

	internal bool ConvertMarkupTreeToControls(TemplateControl pageObj)
	{
		CommonUtilities.ConfirmNotNull(pageObj, "pageObj");
		string controlString = ConvertMarkupTreeToControlMarkup();
		if (HasSafeControls())
		{
			return TryParseControls(pageObj, controlString);
		}
		return false;
	}

	internal bool HasSafeControls()
	{
		bool result = true;
		foreach (XElement item in MarkupTree.Descendants())
		{
			if (!TryParseControlName(item.Name, out var controlName, out var assemblyName))
			{
				continue;
			}
			Assembly assembly = Assembly.Load(assemblyName);
			if (assembly == null)
			{
				ErrorMessages.Add(Resources.GetFormattedString("ErrorHtmlDesignAssemblyNotLoaded", assemblyName));
				result = false;
				continue;
			}
			Type type = assembly.GetType(controlName, throwOnError: false);
			if (type == null)
			{
				ErrorMessages.Add(Resources.GetFormattedString("ErrorHtmlDesignTypeNotLoaded", controlName, assemblyName));
				result = false;
			}
			else if (!SPSafeControls.IsSafeControl(type, SPContext.Current.Web))
			{
				ErrorMessages.Add(Resources.GetFormattedString("ErrorHtmlDesignNotSafeControl", controlName));
				result = false;
			}
		}
		return result;
	}

	private static bool TryParseControlName(XName name, out string controlName, out string assemblyName)
	{
		controlName = string.Empty;
		assemblyName = string.Empty;
		if (name == null)
		{
			return false;
		}
		string namespaceName = name.NamespaceName;
		if (string.IsNullOrEmpty(namespaceName))
		{
			return false;
		}
		MatchCollection matchCollection = matchNamespaceAssembly.Matches(namespaceName);
		if (matchCollection != null && matchCollection.Count == 1 && matchCollection[0].Groups.Count == 3)
		{
			GroupCollection groups = matchCollection[0].Groups;
			controlName = groups[1].Value + "." + name.LocalName;
			assemblyName = groups[2].Value;
			return true;
		}
		return false;
	}

	internal string ConvertMarkupTreeToControlMarkup()
	{
		return DesignUtilities.GenerateMarkupStringFromTree(MarkupTree, shouldIndent: false, delegate(TextWriter writer)
		{
			DesignUtilities.GenerateRegisterTagOnNode(MarkupTree, writer);
		});
	}

	internal void ConvertMarkupTreeToSnippet(bool generatePreview = true)
	{
		ConvertMarkupTreeToSnippetTree(generatePreview);
		if (!generatePreview)
		{
			IEnumerable<XNode> source = from item in SnippetTree.DescendantNodes()
				where item.NodeType == XmlNodeType.Comment && DesignUtilities.IsEndSnippetComment((XComment)item)
				select item;
			XNode xNode = source.ElementAt(0);
			xNode.AddBeforeSelf(new XComment(startPreview));
			xNode.AddBeforeSelf(new XComment("WBP: WEBPART PREVIEW PLACEHOLDER"));
			xNode.AddBeforeSelf(new XComment(endPreview));
		}
		ConvertSnippetTreeToSnippet();
	}

	internal void ConvertMarkupTreeToSnippetTree(bool generatePreview = true)
	{
		ULS.SendTraceTag(262370u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConvertMarkupToSnippet(): Starting Converting Markup to Snippet for Component.");
		if (!generatePreview)
		{
			snippetHasPreviews = false;
		}
		ConvertMarkupTreeToSnippetTreePrePreview();
		if (!ConvertControlsToPreviews(SnippetTree))
		{
			snippetHasPreviews = false;
			ConvertMarkupTreeToSnippetTreePrePreview();
		}
		ULS.SendTraceTag(262371u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConvertMarkupToSnippet(): Done Converting Markup to Snippet for Component.");
	}

	private void ConvertMarkupTreeToSnippetTreePrePreview()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Convert Markup Tree to Snippet Tree", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0) });
		try
		{
			SnippetTree = new XElement(MarkupTree.Name);
			DesignUtilities.TransferNamespaces(MarkupTree, SnippetTree);
			SnippetTree.Add(new XText("\n\n"));
			XElement xElement = SnippetTree;
			if (HasDivAround)
			{
				xElement = new XElement("div");
				if (!string.IsNullOrEmpty(ComponentName))
				{
					xElement.SetAttributeValue("data-name", ComponentName);
				}
				SnippetTree.Add(xElement);
			}
			xElement.Add(new XComment("CS: " + string.Format(CultureInfo.InvariantCulture, Resources.GetString("HtmlDesignStartSnippetComment"), new object[1] { Name })));
			DesignUtilities.AddSPMRegisterTagNode(MarkupTree, xElement, snippetHasPreviews);
			foreach (XNode item in MarkupTree.Nodes())
			{
				ExpandNode(item, xElement, xElement, convertAllChildrenToSpmLines: false);
			}
			xElement.Add(new XComment("CE: " + string.Format(CultureInfo.InvariantCulture, Resources.GetString("HtmlDesignEndSnippetComment"), new object[1] { Name })));
			xElement.Add(new XText("\n"));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void ConvertSnippetTreeToSnippet()
	{
		Snippet = DesignUtilities.GenerateMarkupStringFromTree(SnippetTree, shouldIndent, delegate
		{
		});
	}

	private XElement ExecuteWebRequestToGetPreview(XElement controlContainer)
	{
		//IL_014e: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		XElement xElement = new XElement("Update");
		xElement.SetAttributeValue("Type", "Document");
		xElement.Add(GenerateDocumentXElement(controlContainer));
		xElement.Add(new XElement("Actions"));
		XElement xElement2 = new XElement("UpdateTransaction");
		xElement2.Add(xElement);
		string text = xElement2.ToString();
		try
		{
			try
			{
				WebPartPagesWebService val = new WebPartPagesWebService();
				try
				{
					string text2 = val.ExecuteProxyUpdates(text);
					return XElement.Parse(text2, LoadOptions.None);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (InvalidOperationException)
			{
				if (SiteCollectionForPreview == null)
				{
					ULS.SendTraceTag(894785u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Component:GeneratePreview(): Failed to generate preview soap missing site collection for preview.");
					throw;
				}
				BasicHttpBinding basicHttpBinding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly);
				EndpointAddress remoteAddress = new EndpointAddress(CommonUtilities.ConcatUrls(SiteCollectionForPreview.Url, "_vti_bin/webpartpages.asmx"));
				using WebPartPagesWebServiceSoapClient webPartPagesWebServiceSoapClient = new WebPartPagesWebServiceSoapClient(basicHttpBinding, remoteAddress);
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
				basicHttpBinding.MaxReceivedMessageSize = 1048576L;
				basicHttpBinding.ReaderQuotas.MaxArrayLength = 1048576;
				basicHttpBinding.MaxBufferSize = 1048576;
				basicHttpBinding.ReaderQuotas.MaxStringContentLength = 1048576;
				string text3 = webPartPagesWebServiceSoapClient.ExecuteProxyUpdates(text);
				return XElement.Parse(text3, LoadOptions.None);
			}
			catch (SoapServerException ex2)
			{
				SoapServerException ex3 = ex2;
				ULS.SendTraceTag(1148231u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Component:GeneratePreview(): Failed creating preview through OM:{0}", ((Exception)(object)ex3).Message);
				return null;
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1148232u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Component:GeneratePreview(): Failed creating preview: {0}", ex4.Message);
			return null;
		}
	}

	private XElement HandleRegion(string previewHtml)
	{
		XElement xElement = null;
		Match match = regionsResponse.Match(previewHtml);
		if (match.Success)
		{
			previewHtml = match.Groups["html"].Value;
			XElement xElement2 = XElement.Parse(match.Groups["regions"].Value);
			foreach (XElement item in xElement2.Elements())
			{
				string value = item.Attribute("Name").Value;
				previewHtml = previewHtml.Replace("_designerRegion=" + value + ">", "designerRegion=\"" + value + "\">");
			}
			previewHtml = previewHtml.Replace("cellpadding=1", "cellpadding=\"1\"");
			previewHtml = previewHtml.Replace("cellspacing=0", "cellspacing=\"0\"");
			previewHtml = previewHtml.Replace("nowrap", "nowrap=\"nowrap\"");
			previewHtml = previewHtml.Replace("align=center", "align=\"center\"");
			previewHtml = previewHtml.Replace("valign=middle", "valign=\"middle\"");
			xElement = ParsePreview(previewHtml);
			foreach (XElement item2 in xElement2.Elements())
			{
				string regionName = item2.Attribute("Name").Value;
				IEnumerable<XElement> source = from item in xElement.DescendantNodes().OfType<XElement>()
					where item.Attribute("designerRegion") != null && item.Attribute("designerRegion").Value.Equals(regionName, StringComparison.OrdinalIgnoreCase)
					select item;
				if (source.Count() != 1)
				{
					continue;
				}
				XElement markupNode = DesignUtilities.CloneNode(MarkupTree, MarkupTree);
				XElement xElement3 = DesignUtilities.SetMarkupTree(markupNode, item2.Attribute("Content").Value);
				ConvertControlsToPreviews(xElement3);
				XElement xElement4 = source.First();
				XAttribute xAttribute = xElement4.Attribute("designerRegion");
				xAttribute.Remove();
				foreach (XNode item3 in xElement3.Nodes())
				{
					xElement4.Add(item3);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1148233u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Component:GeneratePreview(): Invalid Region Information on: {0}", previewHtml);
		}
		return xElement;
	}

	private bool HandleControlResponse(XElement previewInfo, XElement node)
	{
		XElement xElement = previewInfo.FirstNode as XElement;
		string text = xElement.Attribute("T").Value;
		XElement xElement2 = null;
		bool flag = false;
		try
		{
			if (text.StartsWith("<Regions>", StringComparison.Ordinal))
			{
				flag = true;
				xElement2 = HandleRegion(text);
			}
			else
			{
				if (text.StartsWith("<span style=\"display:none\"", StringComparison.Ordinal) || text.StartsWith("<table cellpadding=4 cellspacing=0 style=\"font:messagebox", StringComparison.Ordinal))
				{
					text = text.Replace("cellpadding=4", "cellpadding=\"4\"");
					text = text.Replace("cellspacing=0", "cellspacing=\"0\"");
					text = text.Replace("nowrap", "nowrap=\"nowrap\"");
				}
				xElement2 = ParsePreview(text);
			}
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(1148234u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Component:GeneratePreview(): Preview returned is not XML complient for control: {0}, Message", node.ToString(), ex.Message);
		}
		if (xElement2 != null)
		{
			if (node.Attribute("__IsRegion") != null && node.Attribute("__IsRegion").Value == "true" && !flag)
			{
				DesignUtilities.RemoveNodeAndKeepChildren(node);
			}
			else
			{
				DesignUtilities.ReplaceNodeWithContainerNodes(node, xElement2);
			}
			return true;
		}
		DesignUtilities.RemoveNodeAndKeepChildren(node);
		return false;
	}

	private bool ConvertControlsToPreviews(XElement controlContainer)
	{
		XElement xElement = ExecuteWebRequestToGetPreview(controlContainer);
		if (xElement != null)
		{
			IEnumerable<XElement> enumerable = from item in xElement.DescendantNodes().OfType<XElement>()
				where item.Name.LocalName.Equals("Method", StringComparison.OrdinalIgnoreCase) && item.Attribute("UpdateID") != null
				select item;
			foreach (XElement item in enumerable)
			{
				string nodeHash = item.Attribute("UpdateID").Value;
				IEnumerable<XElement> source = from item in controlContainer.DescendantNodes().OfType<XElement>()
					where item.Attribute("__UpdateID") != null && item.Attribute("__UpdateID").Value.Equals(nodeHash, StringComparison.OrdinalIgnoreCase)
					select item;
				if (source.Count() == 1)
				{
					XElement node = source.First();
					if (!HandleControlResponse(item, node))
					{
						return false;
					}
				}
			}
			return true;
		}
		return false;
	}

	private static XElement ParsePreview(string previewHtml)
	{
		byte[] bytes = Encoding.UTF8.GetBytes("<root xmlns:ie=\"ie\">" + previewHtml + "</root>");
		using MemoryStream input = new MemoryStream(bytes);
		using DesignReader textReader = new DesignReader(input);
		XDocument xDocument = XDocument.Load(textReader, LoadOptions.SetLineInfo);
		return xDocument.Root;
	}

	private XElement GenerateDocumentXElement(XElement controlContainer)
	{
		XElement xElement = new XElement("Document");
		xElement.SetAttributeValue("Url", PreviewPageContext);
		xElement.SetAttributeValue("ContextUrl", PreviewPageContext);
		DesignUtilities.GenerateWebServiceRegisterElementOnNode(MarkupTree, xElement);
		GenerateWebServiceControlElementOnNode(xElement, controlContainer);
		return xElement;
	}

	private static void GenerateWebServiceControlElementOnNode(XElement webServiceContainer, XElement controlContainer)
	{
		XNode xNode = controlContainer;
		while (xNode != null)
		{
			XNode xNode2 = null;
			if (xNode is XElement xElement)
			{
				XAttribute xAttribute = xElement.Attribute("runat");
				if (xAttribute != null && string.Equals(xAttribute.Value, "server", StringComparison.OrdinalIgnoreCase))
				{
					string hashCodeForNode = DesignUtilities.GetHashCodeForNode(xNode);
					XElement xElement2 = new XElement("Control");
					xElement2.SetAttributeValue("UpdateID", hashCodeForNode);
					xElement2.SetAttributeValue("NeedsPreview", "true");
					xElement2.SetAttributeValue("TagName", GetFullElementNameWithNameSpacePrefix(xElement, out var _));
					xElement2.SetAttributeValue("OuterHtml", DesignUtilities.GenerateMarkupStringForNode(xElement, shouldIndent: false));
					webServiceContainer.Add(xElement2);
					xElement.Add(new XAttribute("__UpdateID", hashCodeForNode));
					IEnumerable<XElement> source = from item in xElement.Elements()
						where item.Attribute("runat") != null && item.Attribute("runat").Value == "server"
						select item;
					if (source.Count() > 0)
					{
						xElement.Add(new XAttribute("__IsRegion", "true"));
						xNode2 = xElement.FirstNode;
					}
				}
				else
				{
					xNode2 = xElement.FirstNode;
				}
			}
			if (xNode2 == null)
			{
				while (xNode != null && xNode.NextNode == null)
				{
					xNode = xNode.Parent;
				}
				if (xNode != null)
				{
					xNode2 = xNode.NextNode;
				}
			}
			xNode = xNode2;
		}
	}

	private static string CleanupControlString(string controlString)
	{
		return matchContentPlaceHolderElement.Replace(controlString, string.Empty);
	}

	private bool TryParseControls(TemplateControl pageObj, string controlString)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		controlString = CleanupControlString(controlString);
		try
		{
			if (pageObj.AppRelativeVirtualPath == null)
			{
				pageObj.AppRelativeVirtualPath = specialVirtualPathForParseControl;
			}
			Controls = pageObj.ParseControl(controlString, ignoreParserFilter: false);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1106905u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Error rendering control: {0}", ex.ToString());
			ErrorMessages.Add(ex.Message);
			string text = string.Format(CultureInfo.InvariantCulture, "<asp:Literal runat=\"server\" text=\"{0}\"/>", new object[1] { SPHttpUtility.HtmlEncode(Resources.GetString("ErrorHtmlDesignControlParsingError")) });
			try
			{
				if (SPContext.IsCurrentContextInitialized && SPContext.Current.Web != null)
				{
					if (!SPUtility.CheckMarkupForSafeControls(SPContext.Current.Web, text))
					{
						ULS.SendTraceTag(539067161u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Component:TryParseControls webApplication.CheckMarkupForSafeControls is null");
						throw new UnauthorizedAccessException();
					}
				}
				else
				{
					ULS.SendTraceTag(539066784u, ULSCat.msoulscat_spx_general, ULSTraceLevel.Medium, "Component:TryParseControls not calling CheckMarkupForSafeControls as currnet context check fails");
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(539068230u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Component:TryParseControls catch exception on CheckMarkupForSafeControls Exception: {0}", ex2);
			}
			AllowUnsafeControlsOverride val = new AllowUnsafeControlsOverride();
			try
			{
				Controls = pageObj.ParseControl(text, ignoreParserFilter: false);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return false;
	}

	private static string GetFullElementNameWithNameSpacePrefix(XElement ele, out bool isAspContentPlaceHolder)
	{
		isAspContentPlaceHolder = false;
		XNamespace xNamespace = ele.Name.Namespace;
		string localName = ele.Name.LocalName;
		if (xNamespace != XNamespace.None)
		{
			string prefixOfNamespace = ele.GetPrefixOfNamespace(xNamespace);
			if (prefixOfNamespace != null)
			{
				if (string.Compare(prefixOfNamespace, "asp", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(localName, "ContentPlaceHolder", StringComparison.OrdinalIgnoreCase) == 0)
				{
					isAspContentPlaceHolder = true;
				}
				return prefixOfNamespace + ":" + localName;
			}
			return localName;
		}
		return localName;
	}

	internal static string GetStringForComment(XElement ele, out string fullElementNameWithNameSpacePrefix, out bool runAtServer, out bool isAspContentPlaceHolder, bool removeNamespaceDeclarations)
	{
		isAspContentPlaceHolder = false;
		runAtServer = false;
		fullElementNameWithNameSpacePrefix = GetFullElementNameWithNameSpacePrefix(ele, out isAspContentPlaceHolder);
		string text = fullElementNameWithNameSpacePrefix;
		foreach (XAttribute item in ele.Attributes())
		{
			if (string.Compare(item.Name.ToString(), "runat", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(item.Value, "server", StringComparison.OrdinalIgnoreCase) == 0)
			{
				runAtServer = true;
			}
			string text2 = item.Name.LocalName + "=\"" + SPHttpUtility.HtmlEncode(item.Value) + "\"";
			if (item.IsNamespaceDeclaration)
			{
				if (!removeNamespaceDeclarations)
				{
					text = ((!string.IsNullOrEmpty(item.Name.NamespaceName)) ? (text + " xmlns:" + text2) : (text + " " + text2));
				}
			}
			else
			{
				text = text + " " + text2;
			}
		}
		return text;
	}

	private void ExpandNode(XNode markupElementToHandle, XElement markupParent, XElement snippetParent, bool convertAllChildrenToSpmLines)
	{
		if (!(markupElementToHandle is XElement markupElementToHandle2))
		{
			HandleNonXElementNode(markupElementToHandle, markupParent, snippetParent, convertAllChildrenToSpmLines);
		}
		else
		{
			HandleXElementNode(markupElementToHandle2, markupParent, snippetParent, convertAllChildrenToSpmLines);
		}
	}

	private void HandleNonXElementNode(XNode node, XElement markupParent, XElement snippetParent, bool convertAllChildrenToSpmLines)
	{
		if (node is XComment || !convertAllChildrenToSpmLines)
		{
			snippetParent.Add(node);
			return;
		}
		markupParent.Add(node);
		snippetParent.Add(DesignUtilities.CreateSharePointMarkupLine(node.ToString(), snippetHasPreviews, "SPM:", snippetParent));
	}

	private void HandleXElementNode(XElement markupElementToHandle, XElement markupParent, XElement snippetParent, bool convertAllChildrenToSpmLines)
	{
		string fullElementNameWithNameSpacePrefix;
		bool runAtServer;
		bool isAspContentPlaceHolder;
		string stringForComment = GetStringForComment(markupElementToHandle, out fullElementNameWithNameSpacePrefix, out runAtServer, out isAspContentPlaceHolder, removeNamespaceDeclarations: false);
		bool flag = false;
		if (string.Compare(fullElementNameWithNameSpacePrefix, "SharePoint:DelegateControl", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(fullElementNameWithNameSpacePrefix, "SharePoint:SiteActions", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(fullElementNameWithNameSpacePrefix, "asp:UpdatePanel", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(fullElementNameWithNameSpacePrefix, "WebPartPages:WebPartZone", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(fullElementNameWithNameSpacePrefix, "SharePoint:SPRibbon", StringComparison.OrdinalIgnoreCase) == 0 || DesignUtilities.IsWebPart(markupElementToHandle))
		{
			flag = true;
		}
		bool flag2 = convertAllChildrenToSpmLines || flag;
		bool flag3 = runAtServer || convertAllChildrenToSpmLines;
		if (flag3)
		{
			snippetParent.Add(DesignUtilities.CreateSharePointMarkupLine("<" + stringForComment + ">", snippetHasPreviews, "MS:", snippetParent));
		}
		bool flag4 = runAtServer && !convertAllChildrenToSpmLines && !isAspContentPlaceHolder && snippetHasPreviews;
		if (flag4)
		{
			snippetParent.Add(new XComment(startPreview));
		}
		XElement xElement = markupParent;
		if (!isAspContentPlaceHolder && (snippetHasPreviews || !flag3))
		{
			XElement xElement2 = DesignUtilities.CloneNode(markupElementToHandle, snippetParent);
			markupParent.Add(xElement2);
			xElement = xElement2;
		}
		if (flag4)
		{
			snippetParent.Add(new XComment(endPreview));
		}
		XElement xElement3 = snippetParent;
		if (!flag2)
		{
			xElement3 = xElement;
		}
		bool flag5 = !markupElementToHandle.IsEmpty && !convertAllChildrenToSpmLines && !flag && flag4;
		if (flag5)
		{
			xElement3.Add(new XComment(endPreview));
		}
		foreach (XNode item in markupElementToHandle.Nodes())
		{
			ExpandNode(item, xElement, xElement3, convertAllChildrenToSpmLines || flag);
		}
		if (flag5)
		{
			xElement3.Add(new XComment(startPreview));
		}
		if (flag3)
		{
			snippetParent.Add(DesignUtilities.CreateSharePointMarkupLine("</" + fullElementNameWithNameSpacePrefix + ">", snippetHasPreviews, "ME:", snippetParent));
		}
	}
}

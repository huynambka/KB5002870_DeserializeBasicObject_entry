using System;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class XmlDataRetriever
{
	private const string DefaultNamespaceUri = "";

	private string namespaceUri;

	private XPathNavigator navigator;

	internal XPathNavigator Current
	{
		get
		{
			return navigator;
		}
		set
		{
			navigator = value;
		}
	}

	internal XmlDataRetriever()
	{
		namespaceUri = "";
	}

	internal XmlDataRetriever(XPathNavigator navigator)
	{
		Init(navigator, "");
	}

	internal XmlDataRetriever(XPathNavigator navigator, string namespaceUri)
	{
		Init(navigator, namespaceUri);
	}

	internal string GetAttribute(string attributeKey)
	{
		string attribute = navigator.GetAttribute(attributeKey, namespaceUri);
		if (string.IsNullOrEmpty(attribute))
		{
			ULS.SendTraceTag(909210483u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "The value for xml attribute {0} is null or empty", attributeKey);
			throw new InvalidOperationException();
		}
		return attribute;
	}

	internal bool TryGetAttribute(string attributeKey, out string attributeValue)
	{
		string attribute = navigator.GetAttribute(attributeKey, namespaceUri);
		if (string.IsNullOrEmpty(attribute))
		{
			attributeValue = null;
			return false;
		}
		attributeValue = attribute;
		return true;
	}

	private void Init(XPathNavigator inputNavigator, string inputNamespaceUri)
	{
		navigator = inputNavigator;
		namespaceUri = inputNamespaceUri;
	}
}

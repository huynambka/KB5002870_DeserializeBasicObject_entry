using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript;

internal sealed class SetNodeValue : IPartToPartScriptEntry
{
	private XmlNamespaceManager _manager;

	private string _xpath;

	private string _value;

	internal SetNodeValue(XmlNamespaceManager manager, string xpath, string value)
	{
		_manager = manager;
		_xpath = xpath;
		_value = value;
	}

	internal SetNodeValue(string xpath, string value)
	{
		_xpath = xpath;
		_value = value;
	}

	internal static XPathNavigator GetNode(XPathNavigator navigator, XmlNamespaceManager namespaceManager, string xpath)
	{
		XPathNavigator xPathNavigator = null;
		if (namespaceManager != null)
		{
			return navigator.SelectSingleNode(xpath, namespaceManager);
		}
		return navigator.SelectSingleNode(xpath);
	}

	public void Execute(Document document)
	{
		if (!TryExecute(document, out var exception))
		{
			throw exception;
		}
	}

	public bool TryExecute(Document document, out Exception exception)
	{
		XmlDocument mainXml = document.MainXml;
		XPathNavigator xPathNavigator = null;
		exception = null;
		try
		{
			xPathNavigator = GetNode(mainXml.CreateNavigator(), _manager, _xpath);
		}
		catch (ArgumentException ex)
		{
			exception = ex;
		}
		catch (XPathException ex2)
		{
			exception = ex2;
		}
		if (xPathNavigator != null)
		{
			try
			{
				EventChange.SetValue(xPathNavigator, _value);
			}
			catch (InfoPathLocalizedException ex3)
			{
				exception = ex3;
			}
			catch (ArgumentNullException ex4)
			{
				exception = ex4;
			}
			catch (InvalidOperationException ex5)
			{
				exception = ex5;
			}
			catch (NotSupportedException ex6)
			{
				exception = ex6;
			}
		}
		else if (exception == null)
		{
			ULS.SendTraceTag(1831892843u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "XPath \"{0}\" returned no nodes. Failing with InvalidOperationException.", _xpath);
			exception = new InvalidOperationException();
		}
		return exception == null;
	}
}

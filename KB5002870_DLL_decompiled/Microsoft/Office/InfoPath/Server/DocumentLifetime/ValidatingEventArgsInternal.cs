using System.Xml;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class ValidatingEventArgsInternal : XmlValidatingEventArgsHost, IXmlEventArgsInternal
{
	private Document _document;

	Document IXmlEventArgsInternal.Document => _document;

	public new XPathNavigator Site => ((XmlEventArgs)_eventArgsHost).Site;

	public new XPathNavigator OldParent => ((XmlEventArgs)_eventArgsHost).OldParent;

	internal ValidatingEventArgsInternal(XmlNodeChangedEventArgs e, XPathNavigator site, XPathExpression match, Document document)
		: base(e, site, match, document)
	{
		_document = document;
	}

	internal ValidatingEventArgsInternal(XmlOperation operation, XPathNavigator site, bool undoRedo, XPathExpression match, Document document)
		: base(operation, site, undoRedo, match, document)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_document = document;
	}

	protected ValidatingEventArgsInternal(XmlEventArgsHost eventArgsHost, Document document)
		: base(eventArgsHost, document)
	{
		_document = document;
	}

	internal override XmlValidatingEventArgsHost Clone()
	{
		return new ValidatingEventArgsInternal(_eventArgsHost.Clone(), _document);
	}
}

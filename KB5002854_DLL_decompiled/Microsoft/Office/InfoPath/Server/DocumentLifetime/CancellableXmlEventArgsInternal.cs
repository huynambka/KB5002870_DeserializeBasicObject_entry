using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class CancellableXmlEventArgsInternal : XmlEventArgsHost, IXmlEventArgsInternal
{
	private Document _document;

	private bool _cancelled;

	Document IXmlEventArgsInternal.Document => _document;

	internal bool Cancel
	{
		get
		{
			return _cancelled;
		}
		set
		{
			_cancelled = value;
		}
	}

	internal CancellableXmlEventArgsInternal(XmlNodeChangedEventArgs e, XPathNavigator site, XPathExpression match, Document document)
		: base(e, site, match, document)
	{
		_document = document;
	}

	internal CancellableXmlEventArgsInternal(XmlOperation operation, XPathNavigator site, bool undoRedo, XPathExpression match, Document document)
		: base(operation, site, undoRedo, match, document)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_document = document;
	}

	private CancellableXmlEventArgsInternal(XmlOperation operation, string oldValue, string newValue, XPathNavigator site, XPathNavigator oldParent, bool isUndoRedo, XPathExpression matchXPath, Document document)
		: base(operation, oldValue, newValue, site, oldParent, isUndoRedo, matchXPath, document)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_document = document;
	}

	internal override XmlEventArgsHost Clone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new CancellableXmlEventArgsInternal(((XmlEventArgs)this).Operation, ((XmlEventArgs)this).OldValue, ((XmlEventArgs)this).NewValue, (((XmlEventArgs)this).Site != null) ? XPathNavigatorHost.Wrap(XPathNavigatorHost.UnWrap(((XmlEventArgs)this).Site).Clone(), _document.Solution) : null, (((XmlEventArgs)this).OldParent != null) ? XPathNavigatorHost.Wrap(XPathNavigatorHost.UnWrap(((XmlEventArgs)this).OldParent).Clone(), _document.Solution) : null, ((XmlEventArgs)this).UndoRedo, (((XmlEventArgs)this).Match != null) ? ((XmlEventArgs)this).Match.Clone() : null, _document);
	}
}

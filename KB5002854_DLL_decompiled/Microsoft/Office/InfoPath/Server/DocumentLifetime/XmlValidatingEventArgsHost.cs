using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class XmlValidatingEventArgsHost : XmlValidatingEventArgs
{
	private Document _document;

	protected XmlEventArgsHost _eventArgsHost;

	public override XmlOperation Operation => ((XmlEventArgs)_eventArgsHost).Operation;

	public override string OldValue => ((XmlEventArgs)_eventArgsHost).OldValue;

	public override string NewValue => ((XmlEventArgs)_eventArgsHost).NewValue;

	public override XPathNavigator Site => XPathNavigatorHost.Wrap(((XmlEventArgs)_eventArgsHost).Site, _document.Solution);

	public override XPathNavigator OldParent => XPathNavigatorHost.Wrap(((XmlEventArgs)_eventArgsHost).OldParent, _document.Solution);

	public override bool UndoRedo => ((XmlEventArgs)_eventArgsHost).UndoRedo;

	public override XPathExpression Match => ((XmlEventArgs)_eventArgsHost).Match;

	internal XmlValidatingEventArgsHost(XmlNodeChangedEventArgs e, XPathNavigator site, XPathExpression match, Document document)
	{
		_eventArgsHost = new XmlEventArgsHost(e, site, match, document);
		_document = document;
	}

	internal XmlValidatingEventArgsHost(XmlOperation operation, XPathNavigator site, bool undoRedo, XPathExpression match, Document document)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		_eventArgsHost = new XmlEventArgsHost(operation, site, undoRedo, match, document);
		_document = document;
	}

	protected XmlValidatingEventArgsHost(XmlEventArgsHost eventArgsHost, Document document)
	{
		_eventArgsHost = eventArgsHost;
		_document = document;
	}

	public override void ReportError(XPathNavigator node, bool siteIndependent, string shortErrorMessage)
	{
		OMExceptionManager.ExecuteOMCallWithExceptions(delegate
		{
			_eventArgsHost.ReportError(XPathNavigatorHost.UnWrap(node), shortErrorMessage, siteIndependent, string.Empty);
		}, OMExceptionManager.DefaultExceptionFilter);
	}

	public override void ReportError(XPathNavigator node, bool siteIndependent, string shortErrorMessage, string longErrorMessage)
	{
		OMExceptionManager.ExecuteOMCallWithExceptions(delegate
		{
			_eventArgsHost.ReportError(XPathNavigatorHost.UnWrap(node), shortErrorMessage, siteIndependent, longErrorMessage);
		}, OMExceptionManager.DefaultExceptionFilter);
	}

	public override void ReportError(XPathNavigator node, bool siteIndependent, string shortErrorMessage, string longErrorMessage, int errorCode)
	{
		OMExceptionManager.ExecuteOMCallWithExceptions(delegate
		{
			_eventArgsHost.ReportError(XPathNavigatorHost.UnWrap(node), shortErrorMessage, siteIndependent, longErrorMessage);
		}, OMExceptionManager.DefaultExceptionFilter);
	}

	public override void ReportError(XPathNavigator node, bool siteIndependent, string shortErrorMessage, string longErrorMessage, int errorCode, ErrorMode errorMode)
	{
		throw new NotSupportedException();
	}

	internal virtual XmlValidatingEventArgsHost Clone()
	{
		return new XmlValidatingEventArgsHost(_eventArgsHost.Clone(), _document);
	}
}

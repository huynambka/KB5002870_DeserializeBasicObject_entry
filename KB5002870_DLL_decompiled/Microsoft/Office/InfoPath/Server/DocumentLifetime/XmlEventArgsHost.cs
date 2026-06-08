using System;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class XmlEventArgsHost : XmlEventArgs
{
	private const string DebugCategory = "Dbg: ErrorBoard";

	private XmlOperation _operation;

	private string _oldValue;

	private string _newValue;

	private XPathNavigator _site;

	private XPathNavigator _oldParent;

	private bool _isUndoRedo;

	private XPathExpression _matchXPath;

	private Document _document;

	public override XmlOperation Operation => _operation;

	public override string OldValue
	{
		get
		{
			if (_oldValue == null)
			{
				return string.Empty;
			}
			return _oldValue;
		}
	}

	public override string NewValue
	{
		get
		{
			if (_newValue == null)
			{
				return string.Empty;
			}
			return _newValue;
		}
	}

	public override XPathNavigator Site => XPathNavigatorHost.Wrap(_site, _document.Solution);

	public override XPathNavigator OldParent => XPathNavigatorHost.Wrap(_oldParent, _document.Solution);

	public override bool UndoRedo => _isUndoRedo;

	public override XPathExpression Match => _matchXPath;

	internal XmlEventArgsHost(XmlNodeChangedEventArgs e, XPathNavigator site, XPathExpression match, Document document)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		_oldValue = Convert.ToString(e.OldValue, CultureInfo.InvariantCulture);
		_newValue = Convert.ToString(e.NewValue, CultureInfo.InvariantCulture);
		switch (e.Action)
		{
		case XmlNodeChangedAction.Remove:
			_operation = (XmlOperation)2;
			_oldParent = e.OldParent.CreateNavigator();
			break;
		case XmlNodeChangedAction.Insert:
			_operation = (XmlOperation)1;
			break;
		case XmlNodeChangedAction.Change:
			_operation = (XmlOperation)4;
			break;
		}
		_site = site;
		if (site.NodeType == XPathNodeType.Text)
		{
			_site.MoveToParent();
		}
		_matchXPath = match;
		_document = document;
	}

	internal XmlEventArgsHost(XmlOperation operation, XPathNavigator site, bool undoRedo, XPathExpression match, Document document)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_operation = operation;
		_site = site;
		_isUndoRedo = undoRedo;
		_matchXPath = match;
		_document = document;
	}

	protected XmlEventArgsHost(XmlOperation operation, string oldValue, string newValue, XPathNavigator site, XPathNavigator oldParent, bool isUndoRedo, XPathExpression matchXPath, Document document)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_operation = operation;
		_oldValue = oldValue;
		_newValue = newValue;
		_site = site;
		_oldParent = oldParent;
		_isUndoRedo = isUndoRedo;
		_matchXPath = matchXPath;
		_document = document;
	}

	internal FormError ReportError(XPathNavigator node, string shortErrorMessage, bool isSiteIndepdendent, string detailedErrorMessage)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (!isSiteIndepdendent && (int)((XmlEventArgs)this).Operation == 2)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831893606u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "--> ReportError called which is Sited with Operation=Delete. So IGNORING it", "Dbg: ErrorBoard");
			}
			return null;
		}
		string expression = _matchXPath.Expression;
		return _document.ErrorBoard.ReportError(node, isSiteIndepdendent, _site, expression, shortErrorMessage, detailedErrorMessage);
	}

	internal virtual XmlEventArgsHost Clone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new XmlEventArgsHost(_operation, _oldValue, _newValue, (_site != null) ? _site.Clone() : null, (_oldParent != null) ? _oldParent.Clone() : null, _isUndoRedo, (_matchXPath != null) ? _matchXPath.Clone() : null, _document);
	}
}

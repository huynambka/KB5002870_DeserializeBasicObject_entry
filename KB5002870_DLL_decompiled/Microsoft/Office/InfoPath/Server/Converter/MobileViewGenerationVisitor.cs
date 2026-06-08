using System;
using System.Collections.Generic;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class MobileViewGenerationVisitor : AspxDepthFirstWalkingVisitor
{
	internal class ContextFrame
	{
		internal XPathNavigator XmlContext;

		internal string ViewPosition;

		internal int ItemIndex;

		internal int ItemPositionInCollection;

		internal bool RenderMininal;

		internal MobileControl Control;

		internal ContextFrame(XPathNavigator xmlContext, MobileControl control, string viewPosition, int itemIndex, bool renderMininal)
		{
			XmlContext = xmlContext;
			Control = control;
			ViewPosition = viewPosition;
			ItemIndex = itemIndex;
			ItemPositionInCollection = itemIndex;
			RenderMininal = renderMininal;
		}
	}

	internal class Context : IDisposable
	{
		private MobileViewGenerationVisitor _visitor;

		internal Context(MobileViewGenerationVisitor visitor, ContextFrame contextFrame)
		{
			_visitor = visitor;
			_visitor._contextStack.Push(contextFrame);
		}

		void IDisposable.Dispose()
		{
			_visitor._contextStack.Pop();
		}
	}

	private Stack<ContextFrame> _contextStack;

	private IRenderContext _renderContext;

	private string _viewPosition;

	private MobileXmlFormView _hostingForm;

	private int _collectionDepth;

	internal int CollectionDepth
	{
		get
		{
			return _collectionDepth;
		}
		set
		{
			_collectionDepth = value;
		}
	}

	internal bool RenderMininal
	{
		get
		{
			if (_contextStack.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			return _contextStack.Peek().RenderMininal;
		}
		set
		{
			if (_contextStack.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			_contextStack.Peek().RenderMininal = value;
		}
	}

	internal MobileControl Control
	{
		get
		{
			if (_contextStack.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			return _contextStack.Peek().Control;
		}
		set
		{
			if (_contextStack.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			_contextStack.Peek().Control = value;
		}
	}

	internal int ItemIndex
	{
		get
		{
			if (_contextStack.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			return _contextStack.Peek().ItemIndex;
		}
	}

	internal int ItemPositionInCollection
	{
		get
		{
			if (_contextStack.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			return _contextStack.Peek().ItemPositionInCollection;
		}
	}

	private XPathNavigator CurrentXmlContext
	{
		get
		{
			if (_contextStack.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			return _contextStack.Peek().XmlContext;
		}
	}

	private string CurrentViewPosition
	{
		get
		{
			if (_contextStack.Count <= 0)
			{
				throw new InvalidOperationException();
			}
			return _contextStack.Peek().ViewPosition;
		}
	}

	internal Stack<ContextFrame> ContextStack => _contextStack;

	internal MobileViewGenerationVisitor(XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, MobileXmlFormView hostingForm, MobileControl control)
	{
		_contextStack = new Stack<ContextFrame>();
		_contextStack.Push(new ContextFrame(context, control, currentViewPosition, 1, renderMininal: false));
		_renderContext = renderContext;
		_viewPosition = viewPosition;
		_hostingForm = hostingForm;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		base.VisitDocument(document);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		if (control.Control.RenderMobileClientViewControls(this, CurrentXmlContext, _renderContext, _viewPosition, CurrentViewPosition, _hostingForm, control, Control))
		{
			base.VisitInfoPathControl(control);
		}
	}

	internal override void VisitHtmlControl(AspxHtmlControl control)
	{
		base.VisitHtmlControl(control);
	}

	internal override void VisitText(AspxText text)
	{
		if (_viewPosition == CurrentViewPosition && !string.IsNullOrEmpty(text.Value))
		{
			Label label = new Label();
			string text2 = text.Value.Replace('\n', ' ').Replace('\r', ' ');
			text2 = text2.Trim();
			if (!string.IsNullOrEmpty(text2))
			{
				label.Text = text2.Trim();
				Control.Controls.Add(label);
			}
		}
	}
}

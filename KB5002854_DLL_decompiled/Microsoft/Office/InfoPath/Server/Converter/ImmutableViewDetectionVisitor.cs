using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class ImmutableViewDetectionVisitor : ControlTreeVisitor
{
	private class ImmutableTemplateDetector
	{
		private XPathNavigator _context;

		public ImmutableTemplateDetector(Solution solution)
		{
			InfoPathXmlDocument infoPathXmlDocument = solution.Files.InstantiateTemplateFile();
			_context = infoPathXmlDocument.CreateNavigator();
		}

		internal bool IsImmutable(SnippetElement snippet)
		{
			if (snippet.FormattingInfo is DateFormattingInfo)
			{
				XPathNodeIterator xPathNodeIterator = _context.Select(snippet.GetAbsoluteXPath().ExpressionClone);
				if (xPathNodeIterator != null)
				{
					while (xPathNodeIterator.MoveNext())
					{
						if (!string.IsNullOrEmpty(DateFormattingInfo.GetTimezone(xPathNodeIterator.Current.Value)))
						{
							return false;
						}
					}
				}
			}
			return true;
		}
	}

	private bool _viewIsImmutable;

	private ImmutableTemplateDetector _immutableTemplateDetector;

	internal bool ViewIsImmutable => _viewIsImmutable;

	internal ImmutableViewDetectionVisitor(Solution solution)
	{
		_viewIsImmutable = true;
		_immutableTemplateDetector = new ImmutableTemplateDetector(solution);
	}

	internal override void VisitControl(BaseControl control)
	{
		_viewIsImmutable = _viewIsImmutable && control.IsImmutable() && _immutableTemplateDetector.IsImmutable(control.SnippetElement);
		base.VisitControl(control);
	}
}

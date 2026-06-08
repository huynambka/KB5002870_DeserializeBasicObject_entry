using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class OutOfContextBindingDetectionVisitor : AspxDepthFirstWalkingVisitor
{
	private Stack<AspxInfoPathControl> _ancestorCollectionControls;

	private View _view;

	internal OutOfContextBindingDetectionVisitor(View view)
	{
		_view = view;
		_ancestorCollectionControls = new Stack<AspxInfoPathControl>();
	}

	internal override void VisitDocument(AspxDocument document)
	{
		base.VisitDocument(document);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		bool flag = false;
		if (control.Control.SnippetElement.Type == SnippetEntryType.Repeating)
		{
			flag = true;
		}
		if (_view.ConverterData.UnprocessedSnippets.ContainsKey(control.Control.SnippetElement))
		{
			return;
		}
		if (control.Control.SnippetElement.IsBindable)
		{
			ParsedXPath parsedXPath = ((!flag) ? control.AbsoluteBinding : control.AbsoluteItemBinding);
			if (parsedXPath == null)
			{
				return;
			}
			foreach (AspxInfoPathControl ancestorCollectionControl in _ancestorCollectionControls)
			{
				if (ancestorCollectionControl.AbsoluteItemBinding == null || control.AbsoluteBinding == null)
				{
					continue;
				}
				ParsedXPath parsedXPath2 = ParsedXPath.Compact(ancestorCollectionControl.AbsoluteItemBinding);
				if (!parsedXPath2.IsOutOfScope(parsedXPath))
				{
					continue;
				}
				if (control.Control.SnippetElement.Type == SnippetEntryType.Single)
				{
					if (control.Control.SnippetElement.MultipleBindingClass == -1)
					{
						control.Control.SnippetElement.MultipleBindingClass = _view.ConverterData.CurrentMultipleBindingClassId++;
					}
					control.Control.SnippetElement.Parent.SetRoundtripModelToRequired(PostbackReason.OutOfContextParent, control.Control.SnippetElement.GetAbsoluteXPath().ExpressionString, control.Control.SnippetElement.Parent.GetAbsoluteXPath().ExpressionString);
				}
				else
				{
					control.Control.SnippetElement.SetRoundtripModelToRequired(PostbackReason.OutOfContextBinding, parsedXPath2.ExpressionString, parsedXPath.ExpressionString);
				}
			}
		}
		if (flag)
		{
			_ancestorCollectionControls.Push(control);
			base.VisitInfoPathControl(control);
			if (_ancestorCollectionControls.Count > 0 && _ancestorCollectionControls.Peek() == control)
			{
				_ancestorCollectionControls.Pop();
			}
		}
		else
		{
			base.VisitInfoPathControl(control);
		}
	}
}

using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class ViewPath
{
	private List<ViewPathStep> _viewPath;

	private SnippetElement _targetSnippetElement;

	internal SnippetElement TargetSnippetElement => _targetSnippetElement;

	internal List<ViewPathStep> ViewPathSteps => _viewPath;

	internal ViewPath(SnippetElement targetSnippetElement)
	{
		_targetSnippetElement = targetSnippetElement;
		_viewPath = new List<ViewPathStep>();
	}

	internal void AddStep(ViewPathStep viewPathStep)
	{
		_viewPath.Add(viewPathStep);
	}

	internal void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		foreach (ViewPathStep item in _viewPath)
		{
			scriptWriter.WriteStartArray();
			scriptWriter.WriteValue((int)item.ViewPathAxis);
			scriptWriter.WriteValue(item.SnippetId);
			scriptWriter.WriteEndArray();
		}
		scriptWriter.WriteEndArray();
	}

	public override bool Equals(object obj)
	{
		if (obj is ViewPath viewPath && viewPath.ViewPathSteps.Count == ViewPathSteps.Count)
		{
			for (int i = 0; i < viewPath.ViewPathSteps.Count; i++)
			{
				ViewPathStep viewPathStep = ViewPathSteps[i];
				ViewPathStep viewPathStep2 = viewPath.ViewPathSteps[i];
				if (viewPathStep.ViewPathAxis != viewPathStep2.ViewPathAxis || viewPathStep.SnippetId != viewPathStep2.SnippetId)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = ViewPathSteps.Count;
		foreach (ViewPathStep viewPathStep in ViewPathSteps)
		{
			num = (int)((uint)num ^ (uint)viewPathStep.ViewPathAxis) ^ viewPathStep.SnippetId;
		}
		return num;
	}
}

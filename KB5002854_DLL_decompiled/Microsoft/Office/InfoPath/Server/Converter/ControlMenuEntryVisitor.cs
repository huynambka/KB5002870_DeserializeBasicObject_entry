using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class ControlMenuEntryVisitor : AspxDepthFirstWalkingVisitor
{
	private List<EditingMenuItem> _solutionListForControlStorage;

	private ViewScriptVariableDispenser _viewScriptDispencer;

	private View _view;

	internal ControlMenuEntryVisitor(List<EditingMenuItem> solutionListForControlStorage, View view)
	{
		_solutionListForControlStorage = solutionListForControlStorage;
		_view = view;
		_viewScriptDispencer = new ViewScriptVariableDispenser(SolutionConverter.GetUniqueId(view.Solution));
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		if (control.Control.ExplicitlyAddXmlToEdits())
		{
			EditingMenuItem[] collection = control.Control.RenderControlSpecificMenuScript(_view, _viewScriptDispencer);
			_solutionListForControlStorage.AddRange(collection);
		}
		base.VisitInfoPathControl(control);
	}
}

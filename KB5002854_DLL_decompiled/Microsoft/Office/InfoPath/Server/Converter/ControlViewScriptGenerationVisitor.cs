using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class ControlViewScriptGenerationVisitor : ControlTreeVisitor
{
	private Browser _browser;

	private Solution _solution;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _view;

	private ScriptRepository _scriptRepository;

	internal ControlViewScriptGenerationVisitor(Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, ScriptRepository scriptRepository)
	{
		_browser = browser;
		_solution = solution;
		_view = view;
		_scriptRepository = scriptRepository;
	}

	internal override void VisitControl(BaseControl control)
	{
		bool flag = false;
		if (_browser.IsStandard)
		{
			control.RenderHtmlTemplatesStandards(_scriptRepository, _browser, _solution, _view, TemplateType.Editing);
		}
		else
		{
			control.RenderHtmlTemplatesQuirks(_scriptRepository, _browser, _solution, _view, TemplateType.Editing);
		}
		try
		{
			if (!_solution.ConverterLog.SupressNewEntries)
			{
				_solution.ConverterLog.SupressNewEntries = true;
				flag = true;
			}
			if (_browser.IsStandard)
			{
				control.RenderHtmlTemplatesStandards(_scriptRepository, _browser, _solution, _view, TemplateType.Print);
			}
			else
			{
				control.RenderHtmlTemplatesQuirks(_scriptRepository, _browser, _solution, _view, TemplateType.Print);
			}
		}
		finally
		{
			if (flag)
			{
				_solution.ConverterLog.SupressNewEntries = false;
			}
		}
		base.VisitControl(control);
	}
}

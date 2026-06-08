using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class ScriptIncludeVisitor : AspxDepthFirstWalkingVisitor
{
	private ScriptIncludes _scriptIncludes;

	internal ScriptIncludeVisitor(ScriptIncludes scriptIncludes)
	{
		_scriptIncludes = scriptIncludes;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		base.VisitDocument(document);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		control.Control.RegisterScriptReferences(_scriptIncludes, control);
		base.VisitInfoPathControl(control);
	}
}

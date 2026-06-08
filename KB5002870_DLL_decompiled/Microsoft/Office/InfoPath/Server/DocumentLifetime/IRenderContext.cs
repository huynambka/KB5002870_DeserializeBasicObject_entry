using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal interface IRenderContext
{
	Solution Solution { get; }

	View CurrentView { get; }

	bool RenderReadOnly { get; }

	bool CurrentSessionTerminated { get; }

	ErrorBoard ErrorBoard { get; }

	MultipleBindingState MultipleBindingState { get; }

	Browser Browser { get; }

	List<int> ConditionalFormattings { get; }

	CustomControlsState CustomControls { get; }

	DataAdapters DataAdapters { get; }

	bool IsPostBack { get; }

	TemplateType TemplateType { get; }

	bool IsAccessibleModeEnabled { get; }

	List<Signature> GetSignatures(string dataDefinitionName);

	int GetStableId(XPathNavigator xPathNavigator);

	int GetNextStableId();
}

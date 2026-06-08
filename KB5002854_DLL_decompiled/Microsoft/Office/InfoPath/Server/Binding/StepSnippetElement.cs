using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class StepSnippetElement
{
	protected SnippetElement _snippetElement;

	protected SchemaNavigator _schemaType;

	protected List<StepSnippetElement> _childStepSnippetElements;

	protected AstNode _xPathStep;

	protected StepSnippetElement _parent;

	protected int _siblingIndex;

	internal List<StepSnippetElement> ChildStepSnippetElements => _childStepSnippetElements;

	internal AstNode XPathStep => _xPathStep;

	internal StepSnippetElement Parent => _parent;

	internal int SiblingIndex => _siblingIndex;

	internal SnippetElement SnippetElement
	{
		get
		{
			return _snippetElement;
		}
		set
		{
			_snippetElement = value;
		}
	}

	internal SchemaNavigator SchemaType => _schemaType;

	internal StepSnippetElement(StepSnippetElement parent, int siblingIndex, AstNode xPathStep, SnippetElement snippetElement, SchemaNavigator schemaNavigator)
	{
		_childStepSnippetElements = new List<StepSnippetElement>();
		_parent = parent;
		_siblingIndex = siblingIndex;
		_xPathStep = xPathStep;
		_snippetElement = snippetElement;
		_schemaType = schemaNavigator;
		if (_snippetElement != null)
		{
			_snippetElement.SchemaType = schemaNavigator;
		}
	}
}

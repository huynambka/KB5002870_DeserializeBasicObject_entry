using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class RootStepSnippetElement : StepSnippetElement
{
	private Dictionary<string, StepSnippetElement> _domList;

	private Solution _solution;

	internal StepSnippetElement MainDom => _domList[string.Empty];

	internal RootStepSnippetElement(Solution solution, SchemaNavigator mainDomSchemaNavigator)
		: base(null, 0, null, null, mainDomSchemaNavigator)
	{
		_solution = solution;
		_domList = new Dictionary<string, StepSnippetElement>(StringComparer.Ordinal);
		GetDom(string.Empty);
	}

	internal StepSnippetElement GetDom(string name)
	{
		if (_domList.TryGetValue(name, out var value))
		{
			return value;
		}
		if (_solution.DataObjects.TryGetValue(name, out var value2))
		{
			AddNewDom(value2.Name, (SchemaNavigator)value2.CreateNavigator());
			return _domList[name];
		}
		return null;
	}

	internal StepSnippetElement AddDom(string domName, SchemaNavigator schemaNavigator)
	{
		if (_domList.TryGetValue(domName, out var value))
		{
			return value;
		}
		return AddNewDom(domName, schemaNavigator);
	}

	private StepSnippetElement AddNewDom(string domName, SchemaNavigator schemaNavigator)
	{
		StepSnippetElement stepSnippetElement = new StepSnippetElement(this, base.ChildStepSnippetElements.Count, new Root(), null, schemaNavigator);
		_domList.Add(domName, stepSnippetElement);
		base.ChildStepSnippetElements.Add(stepSnippetElement);
		return stepSnippetElement;
	}
}

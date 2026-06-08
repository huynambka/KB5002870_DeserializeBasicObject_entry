using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventBaseListFilter : Event
{
	private string _sourceField;

	private string _targetField;

	private SnippetElement _sourceSnippetElement;

	private SnippetElement _currentSnippetElement;

	internal override EventType Type => EventType.BaseListFilter;

	internal override int NumberOfArguments => 3;

	internal override bool ChangesDocument => true;

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch (argumentIndex)
		{
		case 0:
			_sourceField = argument;
			break;
		case 1:
			_targetField = argument;
			break;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		XPathNavigator xPathNavigator = bindingServices.CreateNavigator(bindingServices.GetNodeById(_sourceField));
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(document.MainXml.NameTable);
		xmlNamespaceManager.AddNamespace("my", xPathNavigator.GetNamespace("my"));
		_sourceSnippetElement = bindingServices.GetSnippetElementById(_sourceField);
		_currentSnippetElement = bindingServices.GetSnippetElementById(_targetField);
		if (_currentSnippetElement == null || _currentSnippetElement.BaseControl == null)
		{
			return;
		}
		BaseControl baseControl = _currentSnippetElement.BaseControl;
		if (baseControl.HasFilters && baseControl.FilterExpression != null && _sourceSnippetElement != null && _sourceSnippetElement.Parent != null && _sourceSnippetElement.Parent.Type == SnippetEntryType.CollectionItem && xPathNavigator.MoveToParent())
		{
			XPathNodeIterator xPathNodeIterator = xPathNavigator.SelectChildren(XPathNodeType.Element);
			while (xPathNodeIterator.MoveNext())
			{
				Filters.EvaluateFilterCondition(xPathNodeIterator.Current, _currentSnippetElement);
			}
		}
	}
}

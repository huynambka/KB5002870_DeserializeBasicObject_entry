using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class SnippetNavigator : XPathNavigator
{
	private SnippetTree _snippetTree;

	private StepSnippetTree _stepSnippetTree;

	private NameTable _nameTable;

	private XPathManager _xPathManager;

	private StepSnippetElement _current;

	private SnippetElement _lastVisitedSnippetElement;

	private StackEx<StepSnippetElement> _ancestors;

	private Dictionary<SnippetElement, bool> _visitedRepeatingSnippets;

	internal SnippetTree SnippetTree => _snippetTree;

	internal SnippetElement SnippetElement => _current.SnippetElement;

	internal SchemaNavigator SchemaType => _current.SchemaType;

	internal Dictionary<SnippetElement, bool> VisitedRepeatingSnippets => _visitedRepeatingSnippets;

	public override System.Xml.XPath.XPathNodeType NodeType
	{
		get
		{
			if (_current.Parent is RootStepSnippetElement)
			{
				return System.Xml.XPath.XPathNodeType.Root;
			}
			Axis axis = (Axis)_current.XPathStep;
			if (axis.TypeOfAxis == Axis.AxisType.Child)
			{
				return System.Xml.XPath.XPathNodeType.Element;
			}
			if (axis.TypeOfAxis == Axis.AxisType.Attribute)
			{
				return System.Xml.XPath.XPathNodeType.Attribute;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unexpected axis type: {0}", new object[1] { axis.TypeOfAxis.ToString() }));
		}
	}

	public override string LocalName
	{
		get
		{
			Axis axis = (Axis)_current.XPathStep;
			switch (NodeType)
			{
			case System.Xml.XPath.XPathNodeType.Root:
				return NameTable.Add(string.Empty);
			case System.Xml.XPath.XPathNodeType.Element:
			case System.Xml.XPath.XPathNodeType.Attribute:
				return NameTable.Add(axis.Name);
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType }));
			}
		}
	}

	public override string NamespaceURI
	{
		get
		{
			Axis axis = (Axis)_current.XPathStep;
			switch (NodeType)
			{
			case System.Xml.XPath.XPathNodeType.Root:
				return NameTable.Add(string.Empty);
			case System.Xml.XPath.XPathNodeType.Element:
			case System.Xml.XPath.XPathNodeType.Attribute:
				return NameTable.Add(_xPathManager.GetNamespaceForPrefix(axis.Prefix));
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType }));
			}
		}
	}

	public override string Name
	{
		get
		{
			string namespaceURI = NamespaceURI;
			if (string.IsNullOrEmpty(namespaceURI))
			{
				return LocalName;
			}
			return namespaceURI + ":" + LocalName;
		}
	}

	public override XmlNameTable NameTable => _nameTable;

	public override XmlSchemaType XmlType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Type ValueType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool IsEmptyElement
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string BaseURI
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override double ValueAsDouble
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override DateTime ValueAsDateTime
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override bool ValueAsBoolean
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override string Value
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override object TypedValue
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override string Prefix
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	private SnippetNavigator()
	{
	}

	private void Copy(SnippetNavigator otherSnippetNavigator)
	{
		_snippetTree = otherSnippetNavigator._snippetTree;
		_stepSnippetTree = otherSnippetNavigator._stepSnippetTree;
		_nameTable = otherSnippetNavigator._nameTable;
		_xPathManager = otherSnippetNavigator._xPathManager;
		_current = otherSnippetNavigator._current;
		_lastVisitedSnippetElement = otherSnippetNavigator._lastVisitedSnippetElement;
		_ancestors = new StackEx<StepSnippetElement>(otherSnippetNavigator._ancestors);
		_visitedRepeatingSnippets = new Dictionary<SnippetElement, bool>(otherSnippetNavigator._visitedRepeatingSnippets);
	}

	internal SnippetNavigator(SnippetTree snippetTree, NameTable nameTable, XPathManager xPathManager)
	{
		_snippetTree = snippetTree;
		_stepSnippetTree = snippetTree.StepSnippetTree;
		_nameTable = nameTable;
		_xPathManager = xPathManager;
		_ancestors = new StackEx<StepSnippetElement>();
		_visitedRepeatingSnippets = new Dictionary<SnippetElement, bool>();
		MoveToRoot();
	}

	internal StepSnippetElement FindSnippetInStepTree(StepSnippetElement current, SnippetElement snippetElement)
	{
		if (current.SnippetElement == snippetElement)
		{
			return current;
		}
		foreach (StepSnippetElement childStepSnippetElement in current.ChildStepSnippetElements)
		{
			StepSnippetElement stepSnippetElement = FindSnippetInStepTree(childStepSnippetElement, snippetElement);
			if (stepSnippetElement != null)
			{
				return stepSnippetElement;
			}
		}
		return null;
	}

	internal bool MoveToSnippetElement(SnippetElement snippetElement)
	{
		StepSnippetElement stepSnippetElement = FindSnippetInStepTree(_stepSnippetTree.Root, snippetElement);
		if (stepSnippetElement != null)
		{
			_current = stepSnippetElement;
			_lastVisitedSnippetElement = snippetElement;
			_visitedRepeatingSnippets.Clear();
			_ancestors.Clear();
			StepSnippetElement parent = _current.Parent;
			while (parent != null && parent.Parent != null)
			{
				_ancestors.Add(parent);
				parent = parent.Parent;
			}
			return true;
		}
		return false;
	}

	internal void MoveToDom(StepSnippetElement domRoot)
	{
		_current = domRoot;
		MoveToRoot();
	}

	internal StepSnippetElement AddNewSnippetElement(SnippetElement newSnippetElement)
	{
		_stepSnippetTree.ClearLastAddedStepSnippetElement();
		_stepSnippetTree.AddSnippetElement(newSnippetElement, _stepSnippetTree.Root.MainDom, (SchemaNavigator)_stepSnippetTree.Root.MainDom.SchemaType.Clone());
		return _stepSnippetTree.LastAddedStepSnippetElement;
	}

	internal void AddCurrentIfRepeating()
	{
		if (_current.SnippetElement != null)
		{
			_lastVisitedSnippetElement = _current.SnippetElement;
		}
		if ((_current.SchemaType.MaxOccurs > 1m || _current.SchemaType.MaxOccurs == -1m) && _lastVisitedSnippetElement != null && !_visitedRepeatingSnippets.ContainsKey(_lastVisitedSnippetElement))
		{
			_visitedRepeatingSnippets.Add(_lastVisitedSnippetElement, value: true);
		}
	}

	private StepSnippetElement GetFirstMultiplyBoundSibling()
	{
		StepSnippetElement parent = _current.Parent;
		for (int i = 0; i < _current.SiblingIndex; i++)
		{
			StepSnippetElement stepSnippetElement = parent.ChildStepSnippetElements[i];
			if (stepSnippetElement.SchemaType.IsSamePosition(_current.SchemaType) && StepSnippetTree.MultiplyBoundNonVirtual(_current.SnippetElement, stepSnippetElement.SnippetElement))
			{
				return stepSnippetElement;
			}
		}
		return null;
	}

	public override bool IsSamePosition(XPathNavigator other)
	{
		if (other is SnippetNavigator snippetNavigator && _current == snippetNavigator._current)
		{
			return _ancestors.Equals(snippetNavigator._ancestors);
		}
		return false;
	}

	public override void MoveToRoot()
	{
		StepSnippetElement stepSnippetElement = _current;
		if (stepSnippetElement == null)
		{
			_current = _stepSnippetTree.Root.MainDom;
		}
		else
		{
			while (stepSnippetElement.Parent != null)
			{
				_current = stepSnippetElement;
				stepSnippetElement = stepSnippetElement.Parent;
			}
		}
		_ancestors.Clear();
		_lastVisitedSnippetElement = null;
		_visitedRepeatingSnippets.Clear();
	}

	public override bool MoveToParent()
	{
		switch (NodeType)
		{
		case System.Xml.XPath.XPathNodeType.Root:
			return false;
		case System.Xml.XPath.XPathNodeType.Element:
		case System.Xml.XPath.XPathNodeType.Attribute:
			AddCurrentIfRepeating();
			_current = _ancestors.Pop();
			return true;
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType }));
		}
	}

	public override bool MoveToFirstChild()
	{
		if (NodeType == System.Xml.XPath.XPathNodeType.Attribute)
		{
			return false;
		}
		StepSnippetElement stepSnippetElement = _current;
		StepSnippetElement firstMultiplyBoundSibling = GetFirstMultiplyBoundSibling();
		if (firstMultiplyBoundSibling != null)
		{
			stepSnippetElement = firstMultiplyBoundSibling;
		}
		if (stepSnippetElement.ChildStepSnippetElements.Count == 0)
		{
			return false;
		}
		_ancestors.Push(_current);
		_current = stepSnippetElement.ChildStepSnippetElements[0];
		AddCurrentIfRepeating();
		if (_current.SnippetElement != null)
		{
			_lastVisitedSnippetElement = _current.SnippetElement;
		}
		return true;
	}

	public override bool MoveToFirst()
	{
		if (NodeType != System.Xml.XPath.XPathNodeType.Root)
		{
			_current = _current.Parent.ChildStepSnippetElements[0];
			if (_current.SnippetElement != null)
			{
				_lastVisitedSnippetElement = _current.SnippetElement;
			}
			return true;
		}
		return false;
	}

	public override bool MoveToNext()
	{
		if (NodeType != System.Xml.XPath.XPathNodeType.Root && _current.SiblingIndex < _current.Parent.ChildStepSnippetElements.Count - 1)
		{
			_current = _current.Parent.ChildStepSnippetElements[_current.SiblingIndex + 1];
			if (_current.SnippetElement != null)
			{
				_lastVisitedSnippetElement = _current.SnippetElement;
			}
			return true;
		}
		return false;
	}

	public override bool MoveToPrevious()
	{
		if (NodeType != System.Xml.XPath.XPathNodeType.Root && _current.SiblingIndex > 0)
		{
			_current = _current.Parent.ChildStepSnippetElements[_current.SiblingIndex - 1];
			if (_current.SnippetElement != null)
			{
				_lastVisitedSnippetElement = _current.SnippetElement;
			}
			return true;
		}
		return false;
	}

	public override bool MoveToFirstAttribute()
	{
		if (NodeType != System.Xml.XPath.XPathNodeType.Root)
		{
			StepSnippetElement stepSnippetElement = _current;
			StepSnippetElement firstMultiplyBoundSibling = GetFirstMultiplyBoundSibling();
			if (firstMultiplyBoundSibling != null)
			{
				stepSnippetElement = firstMultiplyBoundSibling;
			}
			foreach (StepSnippetElement childStepSnippetElement in stepSnippetElement.ChildStepSnippetElements)
			{
				Axis axis = (Axis)childStepSnippetElement.XPathStep;
				if (axis.TypeOfAxis == Axis.AxisType.Attribute)
				{
					_ancestors.Push(_current);
					_current = childStepSnippetElement;
					if (_current.SnippetElement != null)
					{
						_lastVisitedSnippetElement = _current.SnippetElement;
					}
					return true;
				}
			}
		}
		return false;
	}

	public override bool MoveToNextAttribute()
	{
		if (NodeType != System.Xml.XPath.XPathNodeType.Root)
		{
			for (int i = _current.SiblingIndex + 1; i < _current.Parent.ChildStepSnippetElements.Count; i++)
			{
				StepSnippetElement stepSnippetElement = _current.Parent.ChildStepSnippetElements[i];
				Axis axis = (Axis)stepSnippetElement.XPathStep;
				if (axis.TypeOfAxis == Axis.AxisType.Attribute)
				{
					_current = stepSnippetElement;
					if (_current.SnippetElement != null)
					{
						_lastVisitedSnippetElement = _current.SnippetElement;
					}
					return true;
				}
			}
		}
		return false;
	}

	public override bool MoveTo(XPathNavigator other)
	{
		if (other is SnippetNavigator otherSnippetNavigator)
		{
			Copy(otherSnippetNavigator);
			return true;
		}
		return false;
	}

	public override XPathNavigator Clone()
	{
		SnippetNavigator snippetNavigator = new SnippetNavigator();
		snippetNavigator.MoveTo(this);
		return snippetNavigator;
	}

	public override XPathNavigator CreateNavigator()
	{
		return Clone();
	}

	public override bool MoveToId(string id)
	{
		throw new NotImplementedException();
	}

	public override object ValueAs(Type type, IXmlNamespaceResolver nsResolver)
	{
		throw new NotSupportedException();
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		throw new NotSupportedException();
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		throw new NotSupportedException();
	}

	public override bool CheckValidity(XmlSchemaSet schemas, ValidationEventHandler validationEventHandler)
	{
		throw new NotSupportedException();
	}

	public override void SetTypedValue(object value)
	{
		throw new NotSupportedException();
	}

	public override XmlWriter InsertBefore()
	{
		throw new NotSupportedException();
	}

	public override void DeleteSelf()
	{
		throw new NotSupportedException();
	}

	public override XmlWriter CreateAttributes()
	{
		throw new NotSupportedException();
	}

	public override XmlWriter AppendChild()
	{
		throw new NotSupportedException();
	}
}

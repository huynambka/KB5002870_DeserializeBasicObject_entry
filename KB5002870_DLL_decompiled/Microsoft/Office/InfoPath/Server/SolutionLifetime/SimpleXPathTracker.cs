using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SimpleXPathTracker
{
	internal struct GeneralizedNodeName
	{
		private bool _attribute;

		private string _name;

		private string _namespaceUri;

		internal GeneralizedNodeName(bool attribute, string name, string namespaceUri)
		{
			_attribute = attribute;
			_name = name;
			_namespaceUri = namespaceUri;
		}

		public override bool Equals(object other)
		{
			GeneralizedNodeName generalizedNodeName = (GeneralizedNodeName)other;
			if (_attribute == generalizedNodeName._attribute && _name == generalizedNodeName._name)
			{
				return _namespaceUri == generalizedNodeName._namespaceUri;
			}
			return false;
		}

		public static bool operator ==(GeneralizedNodeName generalizedNodeName1, GeneralizedNodeName generalizedNodeName2)
		{
			return generalizedNodeName1.Equals(generalizedNodeName2);
		}

		public static bool operator !=(GeneralizedNodeName generalizedNodeName1, GeneralizedNodeName generalizedNodeName2)
		{
			return !generalizedNodeName1.Equals(generalizedNodeName2);
		}

		public override int GetHashCode()
		{
			return _attribute.GetHashCode() ^ _name.GetHashCode() ^ _namespaceUri.GetHashCode();
		}
	}

	internal sealed class GeneralizedNode
	{
		private GeneralizedNodeName _name;

		private List<ParsedXPath> _terminatingPaths;

		private Dictionary<GeneralizedNodeName, GeneralizedNode> _children;

		internal GeneralizedNodeName Name => _name;

		internal List<ParsedXPath> TerminatingPaths => _terminatingPaths;

		internal Dictionary<GeneralizedNodeName, GeneralizedNode> Children => _children;

		internal GeneralizedNode(GeneralizedNodeName name)
		{
			_name = name;
			_terminatingPaths = new List<ParsedXPath>();
			_children = new Dictionary<GeneralizedNodeName, GeneralizedNode>();
		}
	}

	private GeneralizedNode _root;

	private int _maxPathToken;

	private BitArray _handled;

	internal bool Enabled => _handled.Count > 0;

	internal GeneralizedNode Root => _root;

	internal int TokenArrayLength => _maxPathToken + 1;

	internal SimpleXPathTracker()
	{
		_root = new GeneralizedNode(new GeneralizedNodeName(attribute: false, string.Empty, string.Empty));
		_handled = new BitArray(0);
	}

	internal void Add(ParsedXPath path)
	{
		AstNode astNode = XPathParser.ParseXPathExpresion(path.ExpressionString);
		List<AstNode> xPathSteps = ParsedXPath.GetXPathSteps(astNode, includeFilters: false);
		if (xPathSteps[xPathSteps.Count - 1].Type == AstNode.AstType.Function)
		{
			Function function = (Function)xPathSteps[xPathSteps.Count - 1];
			string text = path.NamespaceManager.LookupNamespace(function.Prefix);
			if (text == "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument" && function.Name == "get-DOM" && function.ArgumentList.Count == 0)
			{
				xPathSteps[xPathSteps.Count - 1] = new Root();
			}
		}
		GeneralizedNode generalizedNode = _root;
		for (int num = xPathSteps.Count - 1; num >= 0; num--)
		{
			AstNode astNode2 = xPathSteps[num];
			if (num == xPathSteps.Count - 1)
			{
				if (astNode2.Type != AstNode.AstType.Root || num == 0)
				{
					break;
				}
			}
			else
			{
				if (astNode2.Type != AstNode.AstType.Axis)
				{
					break;
				}
				Axis axis = (Axis)astNode2;
				if ((axis.TypeOfAxis != Axis.AxisType.Child && axis.TypeOfAxis != Axis.AxisType.Attribute) || string.IsNullOrEmpty(axis.Name))
				{
					break;
				}
				GeneralizedNodeName generalizedNodeName = new GeneralizedNodeName(axis.TypeOfAxis == Axis.AxisType.Attribute, axis.Name, path.NamespaceManager.LookupNamespace(axis.Prefix));
				if (!generalizedNode.Children.TryGetValue(generalizedNodeName, out var value))
				{
					value = new GeneralizedNode(generalizedNodeName);
					generalizedNode.Children.Add(generalizedNodeName, value);
				}
				if (num == 0)
				{
					if (!value.TerminatingPaths.Contains(path))
					{
						value.TerminatingPaths.Add(path);
					}
					if (_maxPathToken < path.Token)
					{
						_maxPathToken = path.Token;
					}
					if (_handled.Length < path.Token + 1)
					{
						_handled.Length = path.Token + 1;
					}
					_handled.Set(path.Token, value: true);
				}
				generalizedNode = value;
			}
		}
	}

	internal bool Handled(ParsedXPath path)
	{
		if (path.Token < _handled.Count)
		{
			return _handled.Get(path.Token);
		}
		return false;
	}
}

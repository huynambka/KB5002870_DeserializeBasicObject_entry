using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class SimpleXPathTracker
{
	internal sealed class XPathNavComparer : IComparer<XPathNavigator>
	{
		internal XPathNavComparer()
		{
		}

		public static bool Equals(XPathNavigator nav1, XPathNavigator nav2)
		{
			return nav1.Equals(nav2);
		}

		public int Compare(XPathNavigator nav1, XPathNavigator nav2)
		{
			return nav1.ComparePosition(nav2) switch
			{
				XmlNodeOrder.Before => -1, 
				XmlNodeOrder.After => 1, 
				XmlNodeOrder.Same => 0, 
				_ => throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidArgument)), 
			};
		}

		public static int GetHashCode(XPathNavigator nav)
		{
			return nav.GetHashCode();
		}
	}

	internal sealed class GeneralizedNode
	{
		private Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName _name;

		private Dictionary<XmlNode, XmlNode> _nodes;

		private Dictionary<Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName, GeneralizedNode> _children;

		internal Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName Name => _name;

		internal Dictionary<XmlNode, XmlNode> Nodes => _nodes;

		internal Dictionary<Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName, GeneralizedNode> Children => _children;

		internal GeneralizedNode(Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName name)
		{
			_name = name;
			_nodes = new Dictionary<XmlNode, XmlNode>();
			_children = new Dictionary<Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName, GeneralizedNode>();
		}
	}

	private const int MaxRecursiveDepth = 100;

	private GeneralizedNode _root;

	private GeneralizedNode[] _pathMapping;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker _modelTemplate;

	private static readonly XPathNavComparer _comparer = new XPathNavComparer();

	internal SimpleXPathTracker(Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker modelTemplate, XmlDocument doc)
	{
		_modelTemplate = modelTemplate;
		_pathMapping = new GeneralizedNode[modelTemplate.TokenArrayLength];
		BuildInstanceModelContainer(modelTemplate.Root, out _root);
		if (doc.DocumentElement != null)
		{
			AddSubtree(doc, doc.DocumentElement);
		}
	}

	private void BuildInstanceModelContainer(Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNode modelRoot, out GeneralizedNode root)
	{
		root = new GeneralizedNode(modelRoot.Name);
		foreach (ParsedXPath terminatingPath in modelRoot.TerminatingPaths)
		{
			_pathMapping[terminatingPath.Token] = root;
		}
		foreach (KeyValuePair<Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName, Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNode> child in modelRoot.Children)
		{
			Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNode value = child.Value;
			BuildInstanceModelContainer(value, out var root2);
			root.Children.Add(root2.Name, root2);
		}
	}

	internal void BeforeEventHandler(object sender, XmlNodeChangedEventArgs e)
	{
		switch (e.Action)
		{
		case XmlNodeChangedAction.Remove:
			RemoveSubtree(e.OldParent, e.Node);
			break;
		case XmlNodeChangedAction.Insert:
		case XmlNodeChangedAction.Change:
			break;
		}
	}

	internal void AfterEventHandler(object sender, XmlNodeChangedEventArgs e)
	{
		switch (e.Action)
		{
		case XmlNodeChangedAction.Insert:
			AddSubtree(e.NewParent, e.Node);
			break;
		case XmlNodeChangedAction.Remove:
		case XmlNodeChangedAction.Change:
			break;
		}
	}

	private GeneralizedNode FindNode(XmlNode node)
	{
		if (node.NodeType == XmlNodeType.Document)
		{
			return _root;
		}
		if (node.NodeType == XmlNodeType.DocumentFragment)
		{
			return null;
		}
		GeneralizedNode generalizedNode;
		if (node.ParentNode == null || (generalizedNode = FindNode(node.ParentNode)) == null)
		{
			return null;
		}
		if (node.NodeType == XmlNodeType.Attribute || node.NodeType == XmlNodeType.Element)
		{
			Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName key = new Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName(node.NodeType == XmlNodeType.Attribute, node.LocalName, node.NamespaceURI);
			if (!generalizedNode.Children.TryGetValue(key, out var value))
			{
				return null;
			}
			return value;
		}
		return null;
	}

	private static void RecursiveRemove(GeneralizedNode parent, XmlNode node, int recursiveDepth)
	{
		if (recursiveDepth > 100)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.XPathNodeStackOverflow, node.Name);
		}
		if (node.NodeType != XmlNodeType.Element && node.NodeType != XmlNodeType.Attribute)
		{
			return;
		}
		Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName key = new Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName(node.NodeType == XmlNodeType.Attribute, node.LocalName, node.NamespaceURI);
		if (!parent.Children.TryGetValue(key, out var value))
		{
			return;
		}
		value.Nodes.Remove(node);
		foreach (XmlNode childNode in node.ChildNodes)
		{
			RecursiveRemove(value, childNode, recursiveDepth + 1);
		}
		if (node.NodeType != XmlNodeType.Element)
		{
			return;
		}
		foreach (XmlNode attribute in node.Attributes)
		{
			RecursiveRemove(value, attribute, recursiveDepth + 1);
		}
	}

	private static void RecursiveAdd(GeneralizedNode parent, XmlNode node, int recursiveDepth)
	{
		if (recursiveDepth > 100)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.XPathNodeStackOverflow, node.Name);
		}
		if (node.NodeType != XmlNodeType.Element && node.NodeType != XmlNodeType.Attribute)
		{
			return;
		}
		Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName key = new Microsoft.Office.InfoPath.Server.SolutionLifetime.SimpleXPathTracker.GeneralizedNodeName(node.NodeType == XmlNodeType.Attribute, node.LocalName, node.NamespaceURI);
		if (!parent.Children.TryGetValue(key, out var value))
		{
			return;
		}
		value.Nodes.Add(node, node);
		foreach (XmlNode childNode in node.ChildNodes)
		{
			RecursiveAdd(value, childNode, recursiveDepth + 1);
		}
		if (node.NodeType != XmlNodeType.Element)
		{
			return;
		}
		foreach (XmlNode attribute in node.Attributes)
		{
			RecursiveAdd(value, attribute, recursiveDepth + 1);
		}
	}

	private void RemoveSubtree(XmlNode nodeParent, XmlNode node)
	{
		GeneralizedNode generalizedNode = FindNode(nodeParent);
		if (generalizedNode != null)
		{
			RecursiveRemove(generalizedNode, node, 0);
		}
	}

	private void AddSubtree(XmlNode nodeParent, XmlNode node)
	{
		GeneralizedNode generalizedNode = FindNode(nodeParent);
		if (generalizedNode != null)
		{
			RecursiveAdd(generalizedNode, node, 0);
		}
	}

	internal bool Select(ParsedXPath path, out List<XPathNavigator> results)
	{
		if (!_modelTemplate.Handled(path))
		{
			results = null;
			return false;
		}
		GeneralizedNode generalizedNode = _pathMapping[path.Token];
		results = new List<XPathNavigator>();
		foreach (KeyValuePair<XmlNode, XmlNode> node in generalizedNode.Nodes)
		{
			XmlNode key = node.Key;
			XPathNavigator item = key.CreateNavigator();
			results.Add(item);
		}
		results.Sort(_comparer);
		return true;
	}
}

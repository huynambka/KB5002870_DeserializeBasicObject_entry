using System;
using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EditingCollection
{
	internal static XPathNavigator InsertRelative(EditingContext context)
	{
		if (context.ContextNode == null)
		{
			return Insert(context);
		}
		return InsertBeforeOrAfter(context);
	}

	private static XPathNavigator InsertBeforeOrAfter(EditingContext context)
	{
		XPathNavigator xPathNavigator = null;
		XPathNavigator xPathNavigator2 = context.ContextNode.Clone();
		XPathNavigator innerFragmentXmlNode = context.XmlToEdit.Fragments[0].InnerFragmentXmlNode;
		bool flag = context.InsertAction == InsertAction.InsertAfter;
		bool flag2 = true;
		if (xPathNavigator2 == null || context.InsertAction == InsertAction.Insert)
		{
			throw new ArgumentException();
		}
		do
		{
			try
			{
				xPathNavigator = ((!flag) ? GenericUtils.InsertBefore(xPathNavigator2, innerFragmentXmlNode) : GenericUtils.InsertAfter(xPathNavigator2, innerFragmentXmlNode));
			}
			catch (CustomValidationException)
			{
				throw;
			}
			catch (ValidationException)
			{
				flag2 = false;
				xPathNavigator = null;
			}
		}
		while (xPathNavigator == null && xPathNavigator2.MoveToParent() && innerFragmentXmlNode.MoveToParent());
		if (xPathNavigator != null)
		{
			if (flag2)
			{
				return xPathNavigator;
			}
			XPathNavigator xPathNavigator3 = xPathNavigator.Clone();
			while (innerFragmentXmlNode.MoveToParent())
			{
				xPathNavigator3.MoveToParent();
			}
			return GetInsertedInnerFragment(context.XmlToEdit.Fragments[0], context.BindingServices, xPathNavigator3, xPathNavigator);
		}
		return null;
	}

	private static XPathNavigator Insert(EditingContext context)
	{
		Fragment fragment = context.XmlToEdit.Fragments[0];
		SchemaNavigator parentSchemaInfo = fragment.ParentSchemaInfo;
		XPathNavigator fragmentXmlNode = fragment.GetFragmentXmlNode();
		fragmentXmlNode.MoveToChild(XPathNodeType.Element);
		XPathNavigator xPathNavigator = context.BindingServices.SelectSingleNode(context.ContainerNode, fragment.ParentXPath);
		if (fragment.AttributeFragmentUnderRoot)
		{
			return TryAttributeUnderRootInsertion(fragment, xPathNavigator, returnExisting: false);
		}
		Stack<XPathNavigator> stack = BuildDescendentChain(fragmentXmlNode, fragment.InnerFragmentXmlNode);
		if (stack.Count <= 0)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		XPathNavigator insertedFragmentRoot;
		XPathNavigator insertedFragmentPart;
		bool innerFragment;
		if (parentSchemaInfo != null)
		{
			OptimizedInsertHelper(xPathNavigator, parentSchemaInfo, stack, out insertedFragmentRoot, out insertedFragmentPart, out innerFragment);
			if (insertedFragmentRoot == null)
			{
				NonOptimizedInsertHelper(xPathNavigator, stack, out insertedFragmentRoot, out insertedFragmentPart, out innerFragment);
			}
		}
		else
		{
			NonOptimizedInsertHelper(xPathNavigator, stack, out insertedFragmentRoot, out insertedFragmentPart, out innerFragment);
		}
		if (insertedFragmentPart != null)
		{
			if (innerFragment)
			{
				return insertedFragmentPart;
			}
			return GetInsertedInnerFragment(fragment, context.BindingServices, insertedFragmentRoot, insertedFragmentPart);
		}
		return null;
	}

	private static void OptimizedInsertHelper(XPathNavigator parentNav, SchemaNavigator schemaNav, Stack<XPathNavigator> fragmentLevels, out XPathNavigator insertedFragmentRoot, out XPathNavigator insertedFragmentPart, out bool innerFragment)
	{
		XPathNavigator xPathNavigator = fragmentLevels.Pop();
		XPathNavigator xPathNavigator2 = parentNav.Clone();
		XPathNavigator xPathNavigator3 = null;
		XPathNavigator precedingSibling = null;
		SchemaNavigator schemaNavigator = (SchemaNavigator)schemaNav.Clone();
		insertedFragmentRoot = null;
		insertedFragmentPart = null;
		innerFragment = false;
		if (xPathNavigator.NodeType == XPathNodeType.Element)
		{
			bool flag = schemaNavigator.MoveToFirstChild() && xPathNavigator2.MoveToChild(XPathNodeType.Element);
			while (flag)
			{
				bool flag2 = MatchOnQualifiedName(schemaNavigator, xPathNavigator);
				if (MatchOnQualifiedName(schemaNavigator, xPathNavigator2))
				{
					do
					{
						xPathNavigator3 = xPathNavigator2.Clone();
					}
					while (xPathNavigator2.MoveToNext(XPathNodeType.Element) && MatchOnQualifiedName(schemaNavigator, xPathNavigator2));
					if (flag2 && fragmentLevels.Count > 0)
					{
						OptimizedInsertHelper(xPathNavigator3.Clone(), schemaNavigator, fragmentLevels, out insertedFragmentRoot, out insertedFragmentPart, out innerFragment);
						if (insertedFragmentRoot != null)
						{
							insertedFragmentRoot.MoveToParent();
						}
					}
				}
				if (flag2)
				{
					precedingSibling = xPathNavigator3?.Clone();
					break;
				}
				flag = schemaNavigator.MoveToNext();
			}
		}
		if (insertedFragmentPart == null)
		{
			insertedFragmentPart = TryFragmentInsertion(parentNav, precedingSibling, xPathNavigator);
			if (insertedFragmentPart != null)
			{
				innerFragment = fragmentLevels.Count == 0;
				insertedFragmentRoot = insertedFragmentPart.Clone();
			}
		}
		fragmentLevels.Push(xPathNavigator);
	}

	internal static XPathNavigator TryFragmentInsertion(XPathNavigator parent, XPathNavigator precedingSibling, XPathNavigator fragment)
	{
		try
		{
			if (precedingSibling == null)
			{
				if (fragment.NodeType == XPathNodeType.Element)
				{
					return GenericUtils.PrependChild(parent, fragment);
				}
				return TryAttributeFragmentInsertion(parent, fragment.Prefix, fragment.LocalName, fragment.NamespaceURI, fragment.Value, returnExisting: false);
			}
			return GenericUtils.InsertAfter(precedingSibling, fragment);
		}
		catch (CustomValidationException)
		{
			throw;
		}
		catch (ValidationException)
		{
			return null;
		}
	}

	private static XPathNavigator TryAttributeFragmentInsertion(XPathNavigator parent, string prefix, string localName, string namespaceUri, string value, bool returnExisting)
	{
		try
		{
			XPathNavigator xPathNavigator = parent.Clone();
			if (xPathNavigator.MoveToAttribute(localName, namespaceUri))
			{
				return returnExisting ? xPathNavigator.Clone() : null;
			}
			xPathNavigator = parent.Clone();
			xPathNavigator.CreateAttribute(prefix, localName, namespaceUri, value);
			xPathNavigator.MoveToAttribute(localName, namespaceUri);
			return xPathNavigator;
		}
		catch (CustomValidationException)
		{
			throw;
		}
		catch (ValidationException)
		{
			return null;
		}
	}

	internal static XPathNavigator TryAttributeUnderRootInsertion(Fragment fragment, XPathNavigator parent, bool returnExisting)
	{
		XPathNavigator fragmentXmlNode = fragment.GetFragmentXmlNode();
		if (fragmentXmlNode.MoveToChild("attributeData", "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition"))
		{
			string attribute = fragmentXmlNode.GetAttribute("attribute", string.Empty);
			int num = attribute.IndexOf(':');
			string text = ((num > 0) ? attribute.Substring(0, num).Trim() : string.Empty);
			string localName = attribute.Substring(num + 1).Trim();
			string text2 = string.Empty;
			if (!string.IsNullOrEmpty(text))
			{
				text2 = XPathManager.GetNamespaceManagerFromNavigator(fragmentXmlNode).LookupNamespace(text);
				if (string.IsNullOrEmpty(text2))
				{
					text2 = XPathManager.GetNamespaceManagerFromNavigator(parent).LookupNamespace(text);
				}
			}
			return TryAttributeFragmentInsertion(parent, text, localName, text2, fragmentXmlNode.GetAttribute("value", string.Empty), returnExisting);
		}
		return null;
	}

	private static Stack<XPathNavigator> BuildDescendentChain(XPathNavigator startNode, XPathNavigator endNode)
	{
		XPathNavigator xPathNavigator = startNode.CreateNavigator();
		XPathNavigator xPathNavigator2 = endNode.CreateNavigator();
		Stack<XPathNavigator> stack = new Stack<XPathNavigator>();
		if (xPathNavigator2.IsSamePosition(xPathNavigator) || xPathNavigator.IsDescendant(xPathNavigator2))
		{
			stack.Push(xPathNavigator2.CreateNavigator());
			while (!xPathNavigator2.IsSamePosition(xPathNavigator))
			{
				xPathNavigator2.MoveToParent();
				stack.Push(xPathNavigator2.CreateNavigator());
			}
		}
		return stack;
	}

	private static bool MatchOnQualifiedName(XPathNavigator node1, XPathNavigator node2)
	{
		if (node1.LocalName == node2.LocalName)
		{
			return node1.NamespaceURI == node2.NamespaceURI;
		}
		return false;
	}

	private static XPathNavigator GetInsertedInnerFragment(Fragment fragment, BindingServices bindingServices, XPathNavigator insertedFragmentRoot, XPathNavigator insertedFragmentPart)
	{
		XPathNavigator xPathNavigator = insertedFragmentRoot.Clone();
		xPathNavigator.MoveToParent();
		XPathNodeIterator xPathNodeIterator = bindingServices.SelectNodes(xPathNavigator, fragment.InnerFragmentXPath);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			if (insertedFragmentPart.IsDescendant(item))
			{
				return item;
			}
		}
		return null;
	}

	private static void NonOptimizedInsertHelper(XPathNavigator parentNav, Stack<XPathNavigator> fragmentLevels, out XPathNavigator insertedFragmentRoot, out XPathNavigator insertedFragmentPart, out bool innerFragment)
	{
		XPathNavigator xPathNavigator = parentNav.Clone();
		XPathNavigator xPathNavigator2 = fragmentLevels.Pop();
		Stack<XPathNavigator> stack = new Stack<XPathNavigator>();
		bool flag = false;
		insertedFragmentRoot = null;
		insertedFragmentPart = null;
		innerFragment = false;
		if (xPathNavigator2.NodeType == XPathNodeType.Element)
		{
			bool flag2 = xPathNavigator.MoveToChild(XPathNodeType.Element);
			while (flag2)
			{
				stack.Push(xPathNavigator.Clone());
				flag2 = xPathNavigator.MoveToNext(XPathNodeType.Element);
			}
			while (stack.Count != 0 && insertedFragmentPart == null)
			{
				xPathNavigator = stack.Pop();
				if (MatchOnQualifiedName(xPathNavigator2, xPathNavigator) && fragmentLevels.Count > 0)
				{
					NonOptimizedInsertHelper(xPathNavigator, fragmentLevels, out insertedFragmentRoot, out insertedFragmentPart, out innerFragment);
					if (insertedFragmentRoot != null)
					{
						insertedFragmentRoot.MoveToParent();
						flag = true;
						break;
					}
				}
				insertedFragmentPart = TryFragmentInsertion(parentNav, xPathNavigator, xPathNavigator2);
			}
		}
		if (insertedFragmentPart == null)
		{
			insertedFragmentPart = TryFragmentInsertion(parentNav, null, xPathNavigator2);
		}
		if (insertedFragmentPart != null && !flag)
		{
			innerFragment = fragmentLevels.Count == 0;
			insertedFragmentRoot = insertedFragmentPart.Clone();
		}
		fragmentLevels.Push(xPathNavigator2);
	}

	internal static XPathNavigator Replace(EditingContext context)
	{
		bool flag = false;
		Fragment fragment = context.XmlToEdit.Fragments[0];
		XPathNavigator innerFragmentXmlNode = fragment.InnerFragmentXmlNode;
		try
		{
			context.ContextNode.ReplaceSelf(innerFragmentXmlNode);
			flag = true;
		}
		catch (CustomValidationException)
		{
			throw;
		}
		catch (ValidationException)
		{
			throw;
		}
		if (flag)
		{
			return context.ContextNode;
		}
		return null;
	}
}

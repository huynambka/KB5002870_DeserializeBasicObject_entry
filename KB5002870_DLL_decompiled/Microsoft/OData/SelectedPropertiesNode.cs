using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

internal sealed class SelectedPropertiesNode
{
	private enum SelectionType
	{
		Empty,
		EntireSubtree,
		PartialSubtree
	}

	private const char PathSeparator = '/';

	private const char ItemSeparator = ',';

	private const string StarSegment = "*";

	internal static readonly SelectedPropertiesNode Empty = new SelectedPropertiesNode(SelectionType.Empty);

	internal static readonly SelectedPropertiesNode EntireSubtree = new SelectedPropertiesNode(SelectionType.EntireSubtree);

	private static readonly Dictionary<string, IEdmStructuralProperty> EmptyStreamProperties = new Dictionary<string, IEdmStructuralProperty>(StringComparer.Ordinal);

	private static readonly IEnumerable<IEdmNavigationProperty> EmptyNavigationProperties = Enumerable.Empty<IEdmNavigationProperty>();

	private readonly SelectionType selectionType;

	private HashSet<string> selectedProperties;

	private Dictionary<string, SelectedPropertiesNode> children;

	private bool hasWildcard;

	private string nodeName;

	internal SelectedPropertiesNode(string selectClause)
		: this(SelectionType.PartialSubtree)
	{
		string[] array = selectClause.Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] segments = text.Split('/');
			ParsePathSegment(segments, 0);
		}
	}

	private SelectedPropertiesNode(SelectionType selectionType)
	{
		this.selectionType = selectionType;
	}

	internal static SelectedPropertiesNode Create(string selectQueryOption)
	{
		if (selectQueryOption == null)
		{
			return EntireSubtree;
		}
		selectQueryOption = selectQueryOption.Trim();
		if (selectQueryOption.Length == 0)
		{
			return Empty;
		}
		return new SelectedPropertiesNode(selectQueryOption);
	}

	internal static SelectedPropertiesNode Create(SelectExpandClause selectExpandClause)
	{
		if (selectExpandClause.AllSelected)
		{
			return EntireSubtree;
		}
		return CreateFromSelectExpandClause(selectExpandClause);
	}

	internal static SelectedPropertiesNode CombineNodes(SelectedPropertiesNode left, SelectedPropertiesNode right)
	{
		if (left.selectionType == SelectionType.EntireSubtree || right.selectionType == SelectionType.EntireSubtree)
		{
			return EntireSubtree;
		}
		if (left.selectionType == SelectionType.Empty)
		{
			return right;
		}
		if (right.selectionType == SelectionType.Empty)
		{
			return left;
		}
		SelectedPropertiesNode selectedPropertiesNode = new SelectedPropertiesNode(SelectionType.PartialSubtree);
		selectedPropertiesNode.hasWildcard = left.hasWildcard | right.hasWildcard;
		SelectedPropertiesNode selectedPropertiesNode2 = selectedPropertiesNode;
		if (left.selectedProperties != null && right.selectedProperties != null)
		{
			selectedPropertiesNode2.selectedProperties = CreateSelectedPropertiesHashSet(left.selectedProperties.AsEnumerable().Concat(right.selectedProperties));
		}
		else if (left.selectedProperties != null)
		{
			selectedPropertiesNode2.selectedProperties = CreateSelectedPropertiesHashSet(left.selectedProperties);
		}
		else if (right.selectedProperties != null)
		{
			selectedPropertiesNode2.selectedProperties = CreateSelectedPropertiesHashSet(right.selectedProperties);
		}
		if (left.children != null && right.children != null)
		{
			selectedPropertiesNode2.children = new Dictionary<string, SelectedPropertiesNode>(left.children);
			foreach (KeyValuePair<string, SelectedPropertiesNode> child in right.children)
			{
				if (selectedPropertiesNode2.children.TryGetValue(child.Key, out var value))
				{
					selectedPropertiesNode2.children[child.Key] = CombineNodes(value, child.Value);
				}
				else
				{
					selectedPropertiesNode2.children[child.Key] = child.Value;
				}
			}
		}
		else if (left.children != null)
		{
			selectedPropertiesNode2.children = new Dictionary<string, SelectedPropertiesNode>(left.children);
		}
		else if (right.children != null)
		{
			selectedPropertiesNode2.children = new Dictionary<string, SelectedPropertiesNode>(right.children);
		}
		return selectedPropertiesNode2;
	}

	internal SelectedPropertiesNode GetSelectedPropertiesForNavigationProperty(IEdmStructuredType structuredType, string navigationPropertyName)
	{
		if (selectionType == SelectionType.Empty)
		{
			return Empty;
		}
		if (selectionType == SelectionType.EntireSubtree)
		{
			return EntireSubtree;
		}
		if (structuredType == null)
		{
			return EntireSubtree;
		}
		if (selectedProperties.Contains(navigationPropertyName))
		{
			return EntireSubtree;
		}
		if (children != null)
		{
			if (!children.TryGetValue(navigationPropertyName, out var value))
			{
				value = Empty;
			}
			return (from typeSegmentChild in GetMatchingTypeSegments(structuredType)
				select typeSegmentChild.GetSelectedPropertiesForNavigationProperty(structuredType, navigationPropertyName)).Aggregate(value, CombineNodes);
		}
		return Empty;
	}

	internal IEnumerable<IEdmNavigationProperty> GetSelectedNavigationProperties(IEdmStructuredType structuredType)
	{
		if (selectionType == SelectionType.Empty)
		{
			return EmptyNavigationProperties;
		}
		if (structuredType == null)
		{
			return EmptyNavigationProperties;
		}
		if (selectionType == SelectionType.EntireSubtree || hasWildcard)
		{
			return ExtensionMethods.NavigationProperties(structuredType);
		}
		IEnumerable<string> enumerable = selectedProperties;
		if (children != null)
		{
			enumerable = children.Keys.Concat(enumerable);
		}
		IEnumerable<IEdmNavigationProperty> enumerable2 = enumerable.Select((Func<string, IEdmProperty>)structuredType.FindProperty).OfType<IEdmNavigationProperty>();
		foreach (SelectedPropertiesNode matchingTypeSegment in GetMatchingTypeSegments(structuredType))
		{
			enumerable2 = enumerable2.Concat(matchingTypeSegment.GetSelectedNavigationProperties(structuredType));
		}
		return enumerable2.Distinct();
	}

	internal IDictionary<string, IEdmStructuralProperty> GetSelectedStreamProperties(IEdmEntityType entityType)
	{
		if (selectionType == SelectionType.Empty)
		{
			return EmptyStreamProperties;
		}
		if (entityType == null)
		{
			return EmptyStreamProperties;
		}
		if (selectionType == SelectionType.EntireSubtree || hasWildcard)
		{
			return (from sp in ExtensionMethods.StructuralProperties((IEdmStructuredType)(object)entityType)
				where EdmTypeSemantics.IsStream(((IEdmProperty)sp).Type)
				select sp).ToDictionary((IEdmStructuralProperty sp) => ((IEdmNamedElement)sp).Name, StringComparer.Ordinal);
		}
		IDictionary<string, IEdmStructuralProperty> dictionary = (from p in ((IEnumerable<string>)selectedProperties).Select((Func<string, IEdmProperty>)((IEdmStructuredType)entityType).FindProperty).OfType<IEdmStructuralProperty>()
			where EdmTypeSemantics.IsStream(((IEdmProperty)p).Type)
			select p).ToDictionary((IEdmStructuralProperty p) => ((IEdmNamedElement)p).Name, StringComparer.Ordinal);
		foreach (SelectedPropertiesNode matchingTypeSegment in GetMatchingTypeSegments((IEdmStructuredType)(object)entityType))
		{
			IDictionary<string, IEdmStructuralProperty> selectedStreamProperties = matchingTypeSegment.GetSelectedStreamProperties(entityType);
			foreach (KeyValuePair<string, IEdmStructuralProperty> item in selectedStreamProperties)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		return dictionary;
	}

	internal bool IsOperationSelected(IEdmStructuredType structuredType, IEdmOperation operation, bool mustBeNamespaceQualified)
	{
		mustBeNamespaceQualified = mustBeNamespaceQualified || structuredType.FindProperty(((IEdmNamedElement)operation).Name) != null;
		if (!IsOperationSelectedAtThisLevel(operation, mustBeNamespaceQualified))
		{
			return GetMatchingTypeSegments(structuredType).Any((SelectedPropertiesNode typeSegment) => typeSegment.IsOperationSelectedAtThisLevel(operation, mustBeNamespaceQualified));
		}
		return true;
	}

	private static IEnumerable<IEdmStructuredType> GetBaseTypesAndSelf(IEdmStructuredType structuredType)
	{
		for (IEdmStructuredType currentType = structuredType; currentType != null; currentType = ExtensionMethods.BaseType(currentType))
		{
			yield return currentType;
		}
	}

	private static HashSet<string> CreateSelectedPropertiesHashSet(IEnumerable<string> properties)
	{
		HashSet<string> hashSet = CreateSelectedPropertiesHashSet();
		foreach (string property in properties)
		{
			hashSet.Add(property);
		}
		return hashSet;
	}

	private static HashSet<string> CreateSelectedPropertiesHashSet()
	{
		return new HashSet<string>(StringComparer.Ordinal);
	}

	private static IEnumerable<string> GetPossibleMatchesForSelectedOperation(IEdmOperation operation, bool mustBeNamespaceQualified)
	{
		string operationName = ((IEdmNamedElement)operation).Name;
		string operationNameWithParameters = operation.NameWithParameters();
		if (!mustBeNamespaceQualified)
		{
			yield return operationName;
			yield return operationNameWithParameters;
		}
		string qualifiedContainerName = ((IEdmSchemaElement)operation).Namespace + ".";
		yield return qualifiedContainerName + "*";
		yield return qualifiedContainerName + operationName;
		yield return qualifiedContainerName + operationNameWithParameters;
	}

	private IEnumerable<SelectedPropertiesNode> GetMatchingTypeSegments(IEdmStructuredType structuredType)
	{
		if (children == null)
		{
			yield break;
		}
		foreach (IEdmStructuredType currentType in GetBaseTypesAndSelf(structuredType))
		{
			if (children.TryGetValue(ExtensionMethods.FullTypeName((IEdmType)(object)currentType), out var typeSegmentChild))
			{
				if (typeSegmentChild.hasWildcard)
				{
					throw new ODataException(Strings.SelectedPropertiesNode_StarSegmentAfterTypeSegment);
				}
				yield return typeSegmentChild;
			}
		}
	}

	private void ParsePathSegment(string[] segments, int index)
	{
		string text = segments[index].Trim();
		if (selectedProperties == null)
		{
			selectedProperties = CreateSelectedPropertiesHashSet();
		}
		bool flag = string.CompareOrdinal("*", text) == 0;
		if (index != segments.Length - 1)
		{
			if (flag)
			{
				throw new ODataException(Strings.SelectedPropertiesNode_StarSegmentNotLastSegment);
			}
			SelectedPropertiesNode selectedPropertiesNode = EnsureChildAnnotation(text);
			selectedPropertiesNode.ParsePathSegment(segments, index + 1);
		}
		else
		{
			selectedProperties.Add(text);
		}
		hasWildcard |= flag;
	}

	private SelectedPropertiesNode EnsureChildAnnotation(string segmentName)
	{
		if (children == null)
		{
			children = new Dictionary<string, SelectedPropertiesNode>(StringComparer.Ordinal);
		}
		if (!children.TryGetValue(segmentName, out var value))
		{
			value = new SelectedPropertiesNode(SelectionType.PartialSubtree);
			children.Add(segmentName, value);
		}
		return value;
	}

	private bool IsOperationSelectedAtThisLevel(IEdmOperation operation, bool mustBeNamespaceQualified)
	{
		if (selectionType == SelectionType.Empty)
		{
			return false;
		}
		if (selectionType == SelectionType.EntireSubtree)
		{
			return true;
		}
		return GetPossibleMatchesForSelectedOperation(operation, mustBeNamespaceQualified).Any((string possibleMatch) => selectedProperties.Contains(possibleMatch));
	}

	private static SelectedPropertiesNode CreateFromSelectExpandClause(SelectExpandClause selectExpandClause)
	{
		selectExpandClause.Traverse((Func<string, SelectedPropertiesNode, SelectedPropertiesNode>)ProcessSubExpand, (Func<IList<string>, IList<SelectedPropertiesNode>, SelectedPropertiesNode>)CombineSelectAndExpandResult, out SelectedPropertiesNode result);
		return result;
	}

	private static SelectedPropertiesNode ProcessSubExpand(string nodeName, SelectedPropertiesNode subExpandNode)
	{
		if (subExpandNode != null)
		{
			subExpandNode.nodeName = nodeName;
		}
		return subExpandNode;
	}

	private static SelectedPropertiesNode CombineSelectAndExpandResult(IList<string> selectList, IList<SelectedPropertiesNode> expandList)
	{
		List<string> list = selectList.ToList();
		list.RemoveAll(expandList.Select((SelectedPropertiesNode m) => m.nodeName).Contains<string>);
		SelectedPropertiesNode selectedPropertiesNode = new SelectedPropertiesNode(SelectionType.PartialSubtree);
		selectedPropertiesNode.selectedProperties = CreateSelectedPropertiesHashSet();
		selectedPropertiesNode.children = new Dictionary<string, SelectedPropertiesNode>(StringComparer.Ordinal);
		SelectedPropertiesNode selectedPropertiesNode2 = selectedPropertiesNode;
		foreach (string item in list)
		{
			if ("*" == item)
			{
				selectedPropertiesNode2.hasWildcard = true;
			}
			else
			{
				selectedPropertiesNode2.selectedProperties.Add(item);
			}
		}
		foreach (SelectedPropertiesNode expand in expandList)
		{
			selectedPropertiesNode2.children[expand.nodeName] = expand;
		}
		return selectedPropertiesNode2;
	}
}

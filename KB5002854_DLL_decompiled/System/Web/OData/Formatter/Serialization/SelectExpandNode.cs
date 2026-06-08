using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Builder;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter.Serialization;

public class SelectExpandNode
{
	public ISet<IEdmStructuralProperty> SelectedStructuralProperties { get; private set; }

	public ISet<IEdmNavigationProperty> SelectedNavigationProperties { get; private set; }

	public IDictionary<IEdmNavigationProperty, SelectExpandClause> ExpandedNavigationProperties { get; private set; }

	public ISet<IEdmStructuralProperty> SelectedComplexProperties { get; private set; }

	public ISet<string> SelectedDynamicProperties { get; private set; }

	public bool SelectAllDynamicProperties { get; private set; }

	public ISet<IEdmAction> SelectedActions { get; private set; }

	public ISet<IEdmFunction> SelectedFunctions { get; private set; }

	public SelectExpandNode()
	{
		SelectedStructuralProperties = new HashSet<IEdmStructuralProperty>();
		SelectedComplexProperties = new HashSet<IEdmStructuralProperty>();
		SelectedNavigationProperties = new HashSet<IEdmNavigationProperty>();
		ExpandedNavigationProperties = new Dictionary<IEdmNavigationProperty, SelectExpandClause>();
		SelectedActions = new HashSet<IEdmAction>();
		SelectedFunctions = new HashSet<IEdmFunction>();
		SelectedDynamicProperties = new HashSet<string>();
	}

	public SelectExpandNode(IEdmStructuredType structuredType, ODataSerializerContext writeContext)
		: this(writeContext.SelectExpandClause, structuredType, writeContext.Model)
	{
	}

	public SelectExpandNode(SelectExpandClause selectExpandClause, IEdmStructuredType structuredType, IEdmModel model)
		: this()
	{
		if (structuredType == null)
		{
			throw Error.ArgumentNull("structuredType");
		}
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		HashSet<IEdmStructuralProperty> hashSet = new HashSet<IEdmStructuralProperty>();
		HashSet<IEdmStructuralProperty> hashSet2 = new HashSet<IEdmStructuralProperty>();
		GetStructuralProperties(structuredType, hashSet, hashSet2);
		IEdmEntityType val = (IEdmEntityType)(object)((structuredType is IEdmEntityType) ? structuredType : null);
		HashSet<IEdmNavigationProperty> hashSet3;
		HashSet<IEdmAction> hashSet4;
		HashSet<IEdmFunction> hashSet5;
		if (val != null)
		{
			hashSet3 = new HashSet<IEdmNavigationProperty>(ExtensionMethods.NavigationProperties((IEdmStructuredType)(object)val));
			hashSet4 = new HashSet<IEdmAction>(model.GetAvailableActions(val));
			hashSet5 = new HashSet<IEdmFunction>(model.GetAvailableFunctions(val));
		}
		else
		{
			hashSet3 = new HashSet<IEdmNavigationProperty>();
			hashSet4 = new HashSet<IEdmAction>();
			hashSet5 = new HashSet<IEdmFunction>();
		}
		if (selectExpandClause == null)
		{
			SelectedStructuralProperties = hashSet;
			SelectedComplexProperties = hashSet2;
			SelectedNavigationProperties = hashSet3;
			SelectedActions = hashSet4;
			SelectedFunctions = hashSet5;
			SelectAllDynamicProperties = true;
			return;
		}
		if (selectExpandClause.AllSelected)
		{
			SelectedStructuralProperties = hashSet;
			SelectedComplexProperties = hashSet2;
			SelectedNavigationProperties = hashSet3;
			SelectedActions = hashSet4;
			SelectedFunctions = hashSet5;
			SelectAllDynamicProperties = true;
		}
		else
		{
			BuildSelections(selectExpandClause, hashSet, hashSet2, hashSet3, hashSet4, hashSet5);
			SelectAllDynamicProperties = false;
		}
		BuildExpansions(selectExpandClause, hashSet3);
		SelectedNavigationProperties.ExceptWith(ExpandedNavigationProperties.Keys);
	}

	private void BuildExpansions(SelectExpandClause selectExpandClause, HashSet<IEdmNavigationProperty> allNavigationProperties)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		foreach (SelectItem selectedItem in selectExpandClause.SelectedItems)
		{
			ExpandedNavigationSelectItem val = (ExpandedNavigationSelectItem)(object)((selectedItem is ExpandedNavigationSelectItem) ? selectedItem : null);
			if (val != null)
			{
				ValidatePathIsSupported((ODataPath)(object)((ExpandedReferenceSelectItem)val).PathToNavigationProperty);
				NavigationPropertySegment val2 = (NavigationPropertySegment)((ODataPath)((ExpandedReferenceSelectItem)val).PathToNavigationProperty).LastSegment;
				IEdmNavigationProperty navigationProperty = val2.NavigationProperty;
				if (allNavigationProperties.Contains(navigationProperty))
				{
					ExpandedNavigationProperties.Add(navigationProperty, val.SelectAndExpand);
				}
			}
		}
	}

	private void BuildSelections(SelectExpandClause selectExpandClause, HashSet<IEdmStructuralProperty> allStructuralProperties, HashSet<IEdmStructuralProperty> allNestedProperties, HashSet<IEdmNavigationProperty> allNavigationProperties, HashSet<IEdmAction> allActions, HashSet<IEdmFunction> allFunctions)
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		foreach (SelectItem selectedItem in selectExpandClause.SelectedItems)
		{
			if (selectedItem is ExpandedNavigationSelectItem)
			{
				continue;
			}
			PathSelectItem val = (PathSelectItem)(object)((selectedItem is PathSelectItem) ? selectedItem : null);
			if (val != null)
			{
				ValidatePathIsSupported((ODataPath)(object)val.SelectedPath);
				ODataPathSegment lastSegment = ((ODataPath)val.SelectedPath).LastSegment;
				NavigationPropertySegment val2 = (NavigationPropertySegment)(object)((lastSegment is NavigationPropertySegment) ? lastSegment : null);
				if (val2 != null)
				{
					IEdmNavigationProperty navigationProperty = val2.NavigationProperty;
					if (allNavigationProperties.Contains(navigationProperty))
					{
						SelectedNavigationProperties.Add(navigationProperty);
					}
					continue;
				}
				PropertySegment val3 = (PropertySegment)(object)((lastSegment is PropertySegment) ? lastSegment : null);
				if (val3 != null)
				{
					IEdmStructuralProperty property = val3.Property;
					if (allStructuralProperties.Contains(property))
					{
						SelectedStructuralProperties.Add(property);
					}
					else if (allNestedProperties.Contains(property))
					{
						SelectedComplexProperties.Add(property);
					}
					continue;
				}
				OperationSegment val4 = (OperationSegment)(object)((lastSegment is OperationSegment) ? lastSegment : null);
				if (val4 != null)
				{
					AddOperations(allActions, allFunctions, val4);
					continue;
				}
				DynamicPathSegment val5 = (DynamicPathSegment)(object)((lastSegment is DynamicPathSegment) ? lastSegment : null);
				if (val5 != null)
				{
					SelectedDynamicProperties.Add(((ODataPathSegment)val5).Identifier);
					continue;
				}
				throw new ODataException(Error.Format(SRResources.SelectionTypeNotSupported, ((object)lastSegment).GetType().Name));
			}
			WildcardSelectItem val6 = (WildcardSelectItem)(object)((selectedItem is WildcardSelectItem) ? selectedItem : null);
			if (val6 != null)
			{
				SelectedStructuralProperties = allStructuralProperties;
				SelectedComplexProperties = allNestedProperties;
				SelectedNavigationProperties = allNavigationProperties;
				continue;
			}
			NamespaceQualifiedWildcardSelectItem val7 = (NamespaceQualifiedWildcardSelectItem)(object)((selectedItem is NamespaceQualifiedWildcardSelectItem) ? selectedItem : null);
			if (val7 != null)
			{
				SelectedActions = allActions;
				SelectedFunctions = allFunctions;
				continue;
			}
			throw new ODataException(Error.Format(SRResources.SelectionTypeNotSupported, ((object)selectedItem).GetType().Name));
		}
	}

	private void AddOperations(HashSet<IEdmAction> allActions, HashSet<IEdmFunction> allFunctions, OperationSegment operationSegment)
	{
		foreach (IEdmOperation operation in operationSegment.Operations)
		{
			IEdmAction val = (IEdmAction)(object)((operation is IEdmAction) ? operation : null);
			if (val != null && allActions.Contains(val))
			{
				SelectedActions.Add(val);
			}
			IEdmFunction val2 = (IEdmFunction)(object)((operation is IEdmFunction) ? operation : null);
			if (val2 != null && allFunctions.Contains(val2))
			{
				SelectedFunctions.Add(val2);
			}
		}
	}

	internal static void ValidatePathIsSupported(ODataPath path)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		int num = ((IEnumerable<ODataPathSegment>)path).Count();
		if (num > 2)
		{
			throw new ODataException(SRResources.UnsupportedSelectExpandPath);
		}
		if (num == 2 && !(path.FirstSegment is TypeSegment))
		{
			throw new ODataException(SRResources.UnsupportedSelectExpandPath);
		}
		ODataPathSegment lastSegment = path.LastSegment;
		if (!(lastSegment is NavigationPropertySegment) && !(lastSegment is PropertySegment) && !(lastSegment is OperationSegment) && !(lastSegment is DynamicPathSegment))
		{
			throw new ODataException(SRResources.UnsupportedSelectExpandPath);
		}
	}

	public static void GetStructuralProperties(IEdmStructuredType structuredType, HashSet<IEdmStructuralProperty> structuralProperties, HashSet<IEdmStructuralProperty> nestedStructuralProperties)
	{
		if (structuredType == null)
		{
			throw Error.ArgumentNull("structuredType");
		}
		if (structuralProperties == null)
		{
			throw Error.ArgumentNull("structuralProperties");
		}
		if (nestedStructuralProperties == null)
		{
			throw Error.ArgumentNull("nestedStructuralProperties");
		}
		foreach (IEdmStructuralProperty item in ExtensionMethods.StructuralProperties(structuredType))
		{
			if (EdmTypeSemantics.IsComplex(((IEdmProperty)item).Type))
			{
				nestedStructuralProperties.Add(item);
			}
			else if (EdmTypeSemantics.IsCollection(((IEdmProperty)item).Type))
			{
				if (EdmTypeSemantics.IsComplex(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(((IEdmProperty)item).Type))))
				{
					nestedStructuralProperties.Add(item);
				}
				else
				{
					structuralProperties.Add(item);
				}
			}
			else
			{
				structuralProperties.Add(item);
			}
		}
	}
}

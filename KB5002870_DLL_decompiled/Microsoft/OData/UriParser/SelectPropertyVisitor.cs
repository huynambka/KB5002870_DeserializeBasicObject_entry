using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class SelectPropertyVisitor : PathSegmentTokenVisitor
{
	private readonly IEdmModel model;

	private readonly int maxDepth;

	private readonly SelectExpandClause expandClauseToDecorate;

	private readonly IEdmStructuredType edmType;

	private readonly ODataUriResolver resolver;

	public SelectExpandClause DecoratedExpandClause => expandClauseToDecorate;

	public SelectPropertyVisitor(IEdmModel model, IEdmStructuredType edmType, int maxDepth, SelectExpandClause expandClauseToDecorate, ODataUriResolver resolver)
	{
		this.model = model;
		this.edmType = edmType;
		this.maxDepth = maxDepth;
		this.expandClauseToDecorate = expandClauseToDecorate;
		this.resolver = resolver;
	}

	public override void Visit(SystemToken tokenIn)
	{
		ExceptionUtils.CheckArgumentNotNull(tokenIn, "tokenIn");
		throw new ODataException(Strings.SelectPropertyVisitor_SystemTokenInSelect(tokenIn.Identifier));
	}

	public override void Visit(NonSystemToken tokenIn)
	{
		ExceptionUtils.CheckArgumentNotNull(tokenIn, "tokenIn");
		if (tokenIn.NextToken == null && SelectPathSegmentTokenBinder.TryBindAsWildcard(tokenIn, model, out var item))
		{
			expandClauseToDecorate.AddToSelectedItems(item);
		}
		else
		{
			ProcessTokenAsPath(tokenIn);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "It makes sense to keep all of this logic in one place")]
	private void ProcessTokenAsPath(NonSystemToken tokenIn)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		List<ODataPathSegment> list = new List<ODataPathSegment>();
		IEdmStructuredType currentLevelType = edmType;
		if (tokenIn.IsNamespaceOrContainerQualified())
		{
			list.AddRange(SelectExpandPathBinder.FollowTypeSegments(tokenIn, model, maxDepth, resolver, ref currentLevelType, out var firstNonTypeToken));
			tokenIn = firstNonTypeToken as NonSystemToken;
			if (tokenIn == null)
			{
				throw new ODataException(Strings.SelectPropertyVisitor_SystemTokenInSelect(firstNonTypeToken.Identifier));
			}
		}
		ODataPathSegment oDataPathSegment = SelectPathSegmentTokenBinder.ConvertNonTypeTokenToSegment(tokenIn, model, currentLevelType, resolver);
		if (oDataPathSegment != null)
		{
			list.Add(oDataPathSegment);
			while (true)
			{
				IEdmType obj = oDataPathSegment.EdmType;
				currentLevelType = (IEdmStructuredType)(object)((obj is IEdmStructuredType) ? obj : null);
				IEdmType obj2 = oDataPathSegment.EdmType;
				IEdmCollectionType val = (IEdmCollectionType)(object)((obj2 is IEdmCollectionType) ? obj2 : null);
				if (((currentLevelType == null || (int)((IEdmType)currentLevelType).TypeKind != 3) && (val == null || (int)ExtensionMethods.TypeKind(val.ElementType) != 3)) || !(tokenIn.NextToken is NonSystemToken nonSystemToken))
				{
					break;
				}
				if (currentLevelType == null)
				{
					IEdmType definition = val.ElementType.Definition;
					currentLevelType = (IEdmStructuredType)(object)((definition is IEdmStructuredType) ? definition : null);
				}
				oDataPathSegment = SelectPathSegmentTokenBinder.ConvertNonTypeTokenToSegment(nonSystemToken, model, currentLevelType, resolver);
				if (oDataPathSegment == null)
				{
					IEdmSchemaType obj3 = UriEdmHelpers.FindTypeFromModel(model, nonSystemToken.Identifier, resolver);
					IEdmStructuredType val2 = (IEdmStructuredType)(object)((obj3 is IEdmStructuredType) ? obj3 : null);
					if (EdmTypeSemantics.IsOrInheritsFrom((IEdmType)(object)val2, (IEdmType)(object)currentLevelType))
					{
						oDataPathSegment = new TypeSegment((IEdmType)(object)val2, null);
					}
				}
				if (oDataPathSegment == null)
				{
					break;
				}
				tokenIn = nonSystemToken;
				list.Add(oDataPathSegment);
			}
		}
		ODataSelectPath selectedPath = new ODataSelectPath(list);
		PathSelectItem pathSelectItem = new PathSelectItem(selectedPath);
		if (tokenIn.NextToken != null)
		{
			throw new ODataException(Strings.SelectBinder_MultiLevelPathInSelect);
		}
		if (!(pathSelectItem.SelectedPath.LastSegment is NavigationPropertySegment) || !expandClauseToDecorate.SelectedItems.Any((SelectItem x) => x is PathSelectItem && ((PathSelectItem)x).SelectedPath.Equals(selectedPath)))
		{
			expandClauseToDecorate.AddToSelectedItems(pathSelectItem);
		}
	}
}

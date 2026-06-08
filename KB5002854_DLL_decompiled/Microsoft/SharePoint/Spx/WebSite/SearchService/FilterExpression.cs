using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "FilterExpression", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[KnownType(typeof(Address))]
[KnownType(typeof(AuthenticationResultCode))]
[KnownType(typeof(AvailableFilter))]
[KnownType(typeof(AvailableFilter[]))]
[KnownType(typeof(BusinessSearchResult))]
[KnownType(typeof(Category))]
[KnownType(typeof(CategoryCount))]
[KnownType(typeof(CategoryCount[]))]
[KnownType(typeof(CategorySpecificPropertySet))]
[KnownType(typeof(Category[]))]
[KnownType(typeof(Circle))]
[KnownType(typeof(CommunityContentSearchResult))]
[KnownType(typeof(CompareOperator))]
[KnownType(typeof(Confidence))]
[KnownType(typeof(Credentials))]
[KnownType(typeof(DeviceType))]
[KnownType(typeof(Dictionary<Neighborhood, int>))]
[KnownType(typeof(Dictionary<int, CategorySpecificPropertySet>))]
[KnownType(typeof(Dictionary<string, object>))]
[KnownType(typeof(DistanceUnit))]
[KnownType(typeof(ExecutionOptions))]
[KnownType(typeof(FilterExpressionBase))]
[KnownType(typeof(FilterExpressionBase[]))]
[KnownType(typeof(FilterExpressionClause))]
[KnownType(typeof(FilterValue))]
[KnownType(typeof(GeocodeLocation))]
[KnownType(typeof(GeocodeLocation[]))]
[KnownType(typeof(GeocodeResult))]
[KnownType(typeof(Heading))]
[KnownType(typeof(ListingType))]
[KnownType(typeof(Location))]
[KnownType(typeof(LocationData))]
[KnownType(typeof(Location[]))]
[KnownType(typeof(LogicalOperator))]
[KnownType(typeof(Neighborhood))]
[KnownType(typeof(Neighborhood[]))]
[KnownType(typeof(Parse))]
[KnownType(typeof(PersonSearchResult))]
[KnownType(typeof(Polygon))]
[KnownType(typeof(QuerySuggestion))]
[KnownType(typeof(RangeFilter))]
[KnownType(typeof(Rectangle))]
[KnownType(typeof(RequestBase))]
[KnownType(typeof(ResponseBase))]
[KnownType(typeof(ResponseStatusCode))]
[KnownType(typeof(ResponseSummary))]
[KnownType(typeof(SearchOptions))]
[KnownType(typeof(SearchRegion))]
[KnownType(typeof(SearchRegion[]))]
[KnownType(typeof(SearchRequest))]
[KnownType(typeof(SearchResponse))]
[KnownType(typeof(SearchResultBase))]
[KnownType(typeof(SearchResultBase[]))]
[KnownType(typeof(SearchResultSet))]
[KnownType(typeof(SearchResultSet[]))]
[KnownType(typeof(ShapeBase))]
[KnownType(typeof(SizeOfint))]
[KnownType(typeof(SortOrder))]
[KnownType(typeof(StructuredSearchQuery))]
[KnownType(typeof(UserLocation))]
[KnownType(typeof(UserProfile))]
[KnownType(typeof(ValueListFilter))]
[KnownType(typeof(object[]))]
[KnownType(typeof(string[]))]
[Serializable]
public class FilterExpression : FilterExpressionBase
{
	[OptionalField]
	private CompareOperator CompareOperatorField;

	[OptionalField]
	private object FilterValueField;

	[OptionalField]
	private int PropertyIdField;

	[DataMember]
	public CompareOperator CompareOperator
	{
		get
		{
			return CompareOperatorField;
		}
		set
		{
			if (!CompareOperatorField.Equals(value))
			{
				CompareOperatorField = value;
				RaisePropertyChanged("CompareOperator");
			}
		}
	}

	[DataMember]
	public object FilterValue
	{
		get
		{
			return FilterValueField;
		}
		set
		{
			if (!object.ReferenceEquals(FilterValueField, value))
			{
				FilterValueField = value;
				RaisePropertyChanged("FilterValue");
			}
		}
	}

	[DataMember]
	public int PropertyId
	{
		get
		{
			return PropertyIdField;
		}
		set
		{
			if (!PropertyIdField.Equals(value))
			{
				PropertyIdField = value;
				RaisePropertyChanged("PropertyId");
			}
		}
	}
}

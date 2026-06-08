using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "BusinessSearchResult", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class BusinessSearchResult : SearchResultBase
{
	[OptionalField]
	private Dictionary<string, object> AdditionalPropertiesField;

	[OptionalField]
	private Address AddressField;

	[OptionalField]
	private Category[] CategoriesField;

	[OptionalField]
	private Dictionary<int, CategorySpecificPropertySet> CategorySpecificPropertiesField;

	[OptionalField]
	private Neighborhood[] NeighborhoodsField;

	[OptionalField]
	private string PhoneNumberField;

	[OptionalField]
	private int RatingCountField;

	[OptionalField]
	private int ReviewCountField;

	[OptionalField]
	private double UserRatingField;

	[OptionalField]
	private Uri WebsiteField;

	[DataMember]
	public Dictionary<string, object> AdditionalProperties
	{
		get
		{
			return AdditionalPropertiesField;
		}
		set
		{
			if (!object.ReferenceEquals(AdditionalPropertiesField, value))
			{
				AdditionalPropertiesField = value;
				RaisePropertyChanged("AdditionalProperties");
			}
		}
	}

	[DataMember]
	public Address Address
	{
		get
		{
			return AddressField;
		}
		set
		{
			if (!object.ReferenceEquals(AddressField, value))
			{
				AddressField = value;
				RaisePropertyChanged("Address");
			}
		}
	}

	[DataMember]
	public Category[] Categories
	{
		get
		{
			return CategoriesField;
		}
		set
		{
			if (!object.ReferenceEquals(CategoriesField, value))
			{
				CategoriesField = value;
				RaisePropertyChanged("Categories");
			}
		}
	}

	[DataMember]
	public Dictionary<int, CategorySpecificPropertySet> CategorySpecificProperties
	{
		get
		{
			return CategorySpecificPropertiesField;
		}
		set
		{
			if (!object.ReferenceEquals(CategorySpecificPropertiesField, value))
			{
				CategorySpecificPropertiesField = value;
				RaisePropertyChanged("CategorySpecificProperties");
			}
		}
	}

	[DataMember]
	public Neighborhood[] Neighborhoods
	{
		get
		{
			return NeighborhoodsField;
		}
		set
		{
			if (!object.ReferenceEquals(NeighborhoodsField, value))
			{
				NeighborhoodsField = value;
				RaisePropertyChanged("Neighborhoods");
			}
		}
	}

	[DataMember]
	public string PhoneNumber
	{
		get
		{
			return PhoneNumberField;
		}
		set
		{
			if (!object.ReferenceEquals(PhoneNumberField, value))
			{
				PhoneNumberField = value;
				RaisePropertyChanged("PhoneNumber");
			}
		}
	}

	[DataMember]
	public int RatingCount
	{
		get
		{
			return RatingCountField;
		}
		set
		{
			if (!RatingCountField.Equals(value))
			{
				RatingCountField = value;
				RaisePropertyChanged("RatingCount");
			}
		}
	}

	[DataMember]
	public int ReviewCount
	{
		get
		{
			return ReviewCountField;
		}
		set
		{
			if (!ReviewCountField.Equals(value))
			{
				ReviewCountField = value;
				RaisePropertyChanged("ReviewCount");
			}
		}
	}

	[DataMember]
	public double UserRating
	{
		get
		{
			return UserRatingField;
		}
		set
		{
			if (!UserRatingField.Equals(value))
			{
				UserRatingField = value;
				RaisePropertyChanged("UserRating");
			}
		}
	}

	[DataMember]
	public Uri Website
	{
		get
		{
			return WebsiteField;
		}
		set
		{
			if (!object.ReferenceEquals(WebsiteField, value))
			{
				WebsiteField = value;
				RaisePropertyChanged("Website");
			}
		}
	}
}

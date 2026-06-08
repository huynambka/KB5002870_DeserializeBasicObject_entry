using System;

namespace Microsoft.SharePoint.WebPartPages;

[AttributeUsage(AttributeTargets.Property)]
public class SPWebCategoryNameAttribute : Attribute
{
	private static SPWebCategoryNameAttribute _default = new SPWebCategoryNameAttribute();

	private string _categoryName;

	public static SPWebCategoryNameAttribute Default => _default;

	public virtual string CategoryName => CategoryNameValue;

	protected string CategoryNameValue
	{
		get
		{
			return _categoryName;
		}
		set
		{
			_categoryName = value;
		}
	}

	public SPWebCategoryNameAttribute()
		: this(string.Empty)
	{
	}

	public SPWebCategoryNameAttribute(string categoryName)
	{
		_categoryName = categoryName;
	}

	public override bool Equals(object obj)
	{
		if (obj == this)
		{
			return true;
		}
		if (obj is SPWebCategoryNameAttribute sPWebCategoryNameAttribute)
		{
			return sPWebCategoryNameAttribute.CategoryName == CategoryName;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return CategoryName.GetHashCode();
	}

	public override bool IsDefaultAttribute()
	{
		return Equals(Default);
	}
}

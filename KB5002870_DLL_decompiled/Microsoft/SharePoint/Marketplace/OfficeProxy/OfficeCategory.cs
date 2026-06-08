using System.Collections.Generic;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class OfficeCategory : SPStorefrontData
{
	public string ID
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("ID"));
		}
		set
		{
			SetPropertyValue("ID", value);
		}
	}

	public string Title
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Title"));
		}
		set
		{
			SetPropertyValue("Title", value);
		}
	}

	public OfficeCategory(Dictionary<string, object> appProperties)
		: base(appProperties)
	{
	}

	public OfficeCategory()
	{
	}

	public static OfficeCategory Create(CategoryAssetInfo asset)
	{
		OfficeCategory officeCategory = new OfficeCategory(new Dictionary<string, object>());
		officeCategory.Title = asset.Title;
		officeCategory.ID = asset.Id;
		return officeCategory;
	}
}

using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class OfficeReview : SPStorefrontData
{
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

	public int Rating
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("Rating"));
		}
		set
		{
			SetPropertyValue("Rating", value);
		}
	}

	public string Body
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Body"));
		}
		set
		{
			SetPropertyValue("Body", value);
		}
	}

	public string Date
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Date"));
		}
		set
		{
			SetPropertyValue("Date", value);
		}
	}

	public string Reviewer
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Reviewer"));
		}
		set
		{
			SetPropertyValue("Reviewer", value);
		}
	}

	public OfficeReview(Dictionary<string, object> appProperties)
		: base(appProperties)
	{
	}

	public OfficeReview()
	{
	}

	public static OfficeReview Create(ReviewAssetInfo asset)
	{
		OfficeReview officeReview = new OfficeReview(new Dictionary<string, object>());
		officeReview.Title = asset.Title;
		officeReview.Body = asset.Body;
		officeReview.Rating = asset.Rating;
		officeReview.Reviewer = asset.Reviewer;
		officeReview.Date = SPUtility.FormatDate(SPContext.Current.Web, asset.ReviewDate, SPDateFormat.DateOnly);
		return officeReview;
	}
}

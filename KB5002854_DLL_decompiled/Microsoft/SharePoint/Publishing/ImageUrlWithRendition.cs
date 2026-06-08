using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ImageUrlWithRendition
{
	private string bareImageUrl;

	private NameValueCollection queryStringParts;

	public string SourceUrl => BuildUrl(includeRenditionInfo: false);

	public string CompleteUrl => BuildUrl(includeRenditionInfo: true);

	public int RenditionId
	{
		get
		{
			return ParseIntParam("RenditionID", -1);
		}
		set
		{
			SetIntParam("RenditionID", -1, value);
		}
	}

	public int Width
	{
		get
		{
			return ParseIntParam("Width", 0);
		}
		set
		{
			SetIntParam("Width", 0, value);
		}
	}

	public int Height
	{
		get
		{
			return ParseIntParam("Height", 0);
		}
		set
		{
			SetIntParam("Height", 0, value);
		}
	}

	private ImageUrlWithRendition(string bareImageUrl, NameValueCollection queryStringParts)
	{
		this.bareImageUrl = bareImageUrl;
		this.queryStringParts = queryStringParts;
	}

	private void SetIntParam(string name, int minValue, int value)
	{
		if (value > minValue)
		{
			queryStringParts[name] = value.ToString(CultureInfo.InvariantCulture);
		}
		else if (queryStringParts.AllKeys.Contains(name))
		{
			queryStringParts.Remove(name);
		}
	}

	private int ParseIntParam(string name, int defaultValue)
	{
		if (int.TryParse(queryStringParts[name], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return defaultValue;
	}

	private string BuildUrl(bool includeRenditionInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (string queryStringPart in queryStringParts)
		{
			if (includeRenditionInfo || (!queryStringPart.Equals("RenditionID") && !queryStringPart.Equals("Width") && !queryStringPart.Equals("Height")))
			{
				stringBuilder.Append(flag ? "?" : "&");
				stringBuilder.Append(queryStringPart);
				stringBuilder.Append("=");
				stringBuilder.Append(HttpUtility.UrlEncode(queryStringParts[queryStringPart]));
				flag = false;
			}
		}
		return bareImageUrl + stringBuilder.ToString();
	}

	public static ImageUrlWithRendition ParseUrl(string imageUrl)
	{
		if (!Uri.TryCreate(imageUrl, UriKind.RelativeOrAbsolute, out var _))
		{
			return null;
		}
		int num = imageUrl.IndexOf('?');
		string text = ((num > 0) ? imageUrl.Substring(num) : string.Empty);
		NameValueCollection nameValueCollection = ((!string.IsNullOrEmpty(text)) ? HttpUtility.ParseQueryString(text) : new NameValueCollection(StringComparer.OrdinalIgnoreCase));
		if (num > 0)
		{
			imageUrl = imageUrl.Substring(0, num);
		}
		return new ImageUrlWithRendition(imageUrl, nameValueCollection);
	}
}

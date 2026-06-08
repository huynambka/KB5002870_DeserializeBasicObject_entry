using System;
using System.Collections.Specialized;
using System.Text;
using System.Web;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal class PropertiesInUrl
{
	public string ContentDbId;

	public string SiteId;

	public string WebId;

	public string RelativeUrl;

	public string HostHeaderName;

	public string ProtocolParameter;

	public static PropertiesInUrl ParsePropertiesInUrl(string queryString)
	{
		PropertiesInUrl propertiesInUrl = new PropertiesInUrl();
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(queryString);
		propertiesInUrl.RelativeUrl = nameValueCollection["searchtaxonomyid"];
		propertiesInUrl.ContentDbId = nameValueCollection["contentdbid"];
		propertiesInUrl.SiteId = nameValueCollection["siteid"];
		propertiesInUrl.WebId = nameValueCollection["webid"];
		propertiesInUrl.HostHeaderName = nameValueCollection["hostheader"];
		propertiesInUrl.ProtocolParameter = nameValueCollection["s_p"];
		return propertiesInUrl;
	}

	internal static Guid GetSPOContentDbId(string queryString)
	{
		Guid result = Guid.Empty;
		if (!string.IsNullOrEmpty(queryString))
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(queryString);
			if (!string.IsNullOrEmpty(nameValueCollection["spodbid"]))
			{
				Guid result2 = Guid.Empty;
				string input = nameValueCollection["spodbid"];
				if (Guid.TryParse(input, out result2))
				{
					result = result2;
				}
			}
		}
		return result;
	}

	public void Merge(PropertiesInUrl props)
	{
		if (string.IsNullOrEmpty(ProtocolParameter))
		{
			ProtocolParameter = props.ProtocolParameter;
		}
		if (string.IsNullOrEmpty(ContentDbId))
		{
			ContentDbId = props.ContentDbId;
		}
		if (string.IsNullOrEmpty(SiteId))
		{
			SiteId = props.SiteId;
		}
		if (string.IsNullOrEmpty(WebId))
		{
			WebId = props.WebId;
		}
		if (string.IsNullOrEmpty(HostHeaderName))
		{
			HostHeaderName = props.HostHeaderName;
		}
	}

	public void PopulateQueryString(ref StringBuilder sb)
	{
		if (!string.IsNullOrEmpty(ProtocolParameter))
		{
			sb.Append("s_p");
			sb.Append("=");
			sb.Append(ProtocolParameter);
			sb.Append("&");
		}
		if (!string.IsNullOrEmpty(ContentDbId))
		{
			sb.Append("contentdbid");
			sb.Append("=");
			sb.Append(ContentDbId);
			sb.Append("&");
		}
		if (!string.IsNullOrEmpty(SiteId))
		{
			sb.Append("siteid");
			sb.Append("=");
			sb.Append(SiteId);
			sb.Append("&");
		}
		if (!string.IsNullOrEmpty(WebId))
		{
			sb.Append("webid");
			sb.Append("=");
			sb.Append(WebId);
			sb.Append("&");
		}
		if (!string.IsNullOrEmpty(HostHeaderName))
		{
			sb.Append("hostheader");
			sb.Append("=");
			sb.Append(HostHeaderName);
			sb.Append("&");
		}
		sb.Append("searchtaxonomyid");
		sb.Append("=");
		sb.Append(RelativeUrl);
	}
}

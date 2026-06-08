using System;
using System.Collections.Specialized;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPLoadBalancedUri
{
	private const string BaseServiceEndpointUri = "urn:schemas-microsoft-com:sharepoint:service-endpoint:";

	private const string AuthorityParameterName = "authority";

	private const int PathSegments = 4;

	private const char PathSeparator = ':';

	private const int ServiceApplicationIdSegment = 3;

	private Uri m_Uri;

	private Guid m_ApplicationId;

	private Guid m_TopologyId;

	private Uri m_TopologyServiceUri;

	internal Guid ApplicationId => m_ApplicationId;

	internal Guid TopologyId => m_TopologyId;

	internal Uri TopologyServiceUri => m_TopologyServiceUri;

	internal SPLoadBalancedUri(SPServiceApplication serviceApplication)
		: this(serviceApplication, null)
	{
	}

	internal SPLoadBalancedUri(SPServiceApplication serviceApplication, string serviceEndpointName)
	{
		if (null == serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		SPTopologyWebServiceApplication localOrThrow = SPTopologyWebServiceApplication.LocalOrThrow;
		StringBuilder stringBuilder = new StringBuilder("urn:schemas-microsoft-com:sharepoint:service:", 255);
		stringBuilder.Append(serviceApplication.Id.ToString("N"));
		if (!string.IsNullOrEmpty(serviceEndpointName))
		{
			stringBuilder.Append(':');
			stringBuilder.Append(Uri.EscapeDataString(serviceEndpointName));
		}
		stringBuilder.Append("#authority=urn:uuid:");
		stringBuilder.Append(localOrThrow.Id.ToString("N"));
		stringBuilder.Append("&authority=");
		stringBuilder.Append(Uri.EscapeDataString(localOrThrow.Uri.ToString()));
		m_Uri = new Uri(stringBuilder.ToString());
		m_TopologyId = localOrThrow.Id;
		m_ApplicationId = serviceApplication.Id;
		m_TopologyServiceUri = localOrThrow.Uri;
	}

	private SPLoadBalancedUri(Uri serviceLoadBalancerUri, Guid serviceApplicationId, Uri topologyServiceUri, Guid topologyServiceApplicationId)
	{
		if (null == serviceLoadBalancerUri)
		{
			throw new ArgumentNullException("serviceLoadBalancerUri");
		}
		if (null == topologyServiceUri)
		{
			throw new ArgumentNullException("topologyServiceUri");
		}
		m_Uri = serviceLoadBalancerUri;
		m_ApplicationId = serviceApplicationId;
		m_TopologyServiceUri = topologyServiceUri;
		m_TopologyId = topologyServiceApplicationId;
	}

	public static bool TryCreate(string uriString, out SPLoadBalancedUri serviceLoadBalancerUri)
	{
		serviceLoadBalancerUri = null;
		if (string.IsNullOrEmpty(uriString))
		{
			return false;
		}
		if (!Uri.TryCreate(uriString, UriKind.Absolute, out var result))
		{
			return false;
		}
		return TryCreate(result, out serviceLoadBalancerUri);
	}

	public static bool TryCreate(Uri uri, out SPLoadBalancedUri serviceLoadBalancerUri)
	{
		serviceLoadBalancerUri = null;
		if (null == uri)
		{
			return false;
		}
		string leftPart = uri.GetLeftPart(UriPartial.Path);
		if (string.Compare("urn:schemas-microsoft-com:sharepoint:service:", 0, leftPart, 0, "urn:schemas-microsoft-com:sharepoint:service:".Length, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return false;
		}
		string components = uri.GetComponents(UriComponents.Fragment, UriFormat.SafeUnescaped);
		if (string.IsNullOrEmpty(components))
		{
			return false;
		}
		string components2 = uri.GetComponents(UriComponents.Path, UriFormat.SafeUnescaped);
		if (string.IsNullOrEmpty(components2))
		{
			return false;
		}
		string[] array = components2.Split(':');
		if (4 != array.Length)
		{
			return false;
		}
		if (!SPUtility.TryParseGuid(array[3], out var guid))
		{
			return false;
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(components);
		if (nameValueCollection == null || nameValueCollection.Count < 1)
		{
			return false;
		}
		string[] values = nameValueCollection.GetValues("authority");
		if (values == null || values.Length < 2)
		{
			return false;
		}
		Guid guid2 = Guid.Empty;
		Uri uri2 = null;
		string[] array2 = values;
		foreach (string text in array2)
		{
			Guid guid3 = Guid.Empty;
			if (TryParseGuidUri(text, out guid3))
			{
				if (Guid.Empty != guid2)
				{
					return false;
				}
				guid2 = guid3;
				continue;
			}
			if (!Uri.TryCreate(text, UriKind.Absolute, out var result))
			{
				return false;
			}
			if (null == uri2)
			{
				uri2 = result;
			}
		}
		if (Guid.Empty == guid2)
		{
			return false;
		}
		if (null == uri2)
		{
			return false;
		}
		serviceLoadBalancerUri = new SPLoadBalancedUri(uri, guid, uri2, guid2);
		return true;
	}

	private static bool TryParseGuidUri(string guidUriString, out Guid guid)
	{
		guid = Guid.Empty;
		if (string.IsNullOrEmpty(guidUriString))
		{
			return false;
		}
		if (guidUriString.Length <= "urn:uuid:".Length)
		{
			return false;
		}
		if (string.Compare("urn:uuid:", 0, guidUriString, 0, "urn:uuid:".Length, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return false;
		}
		string convertToGuid = guidUriString.Substring("urn:uuid:".Length);
		return SPUtility.TryParseGuid(convertToGuid, out guid);
	}

	public static implicit operator Uri(SPLoadBalancedUri serviceApplicationUri)
	{
		return serviceApplicationUri.m_Uri;
	}
}

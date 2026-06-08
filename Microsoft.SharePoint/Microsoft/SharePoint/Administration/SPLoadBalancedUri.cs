using System;
using System.Collections.Specialized;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B4D RID: 2893
	internal sealed class SPLoadBalancedUri
	{
		// Token: 0x06007BBD RID: 31677 RVA: 0x0038D730 File Offset: 0x0038B930
		internal SPLoadBalancedUri(SPServiceApplication serviceApplication)
			: this(serviceApplication, null)
		{
		}

		// Token: 0x06007BBE RID: 31678 RVA: 0x0038D73C File Offset: 0x0038B93C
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
			this.m_Uri = new Uri(stringBuilder.ToString());
			this.m_TopologyId = localOrThrow.Id;
			this.m_ApplicationId = serviceApplication.Id;
			this.m_TopologyServiceUri = localOrThrow.Uri;
		}

		// Token: 0x06007BBF RID: 31679 RVA: 0x0038D830 File Offset: 0x0038BA30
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
			this.m_Uri = serviceLoadBalancerUri;
			this.m_ApplicationId = serviceApplicationId;
			this.m_TopologyServiceUri = topologyServiceUri;
			this.m_TopologyId = topologyServiceApplicationId;
		}

		// Token: 0x06007BC0 RID: 31680 RVA: 0x0038D888 File Offset: 0x0038BA88
		public static bool TryCreate(string uriString, out SPLoadBalancedUri serviceLoadBalancerUri)
		{
			serviceLoadBalancerUri = null;
			Uri uri;
			return !string.IsNullOrEmpty(uriString) && Uri.TryCreate(uriString, UriKind.Absolute, out uri) && SPLoadBalancedUri.TryCreate(uri, out serviceLoadBalancerUri);
		}

		// Token: 0x06007BC1 RID: 31681 RVA: 0x0038D8B8 File Offset: 0x0038BAB8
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
			string[] array = components2.Split(new char[] { ':' });
			if (4 != array.Length)
			{
				return false;
			}
			Guid guid;
			if (!SPUtility.TryParseGuid(array[3], out guid))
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
			foreach (string text in values)
			{
				Guid empty = Guid.Empty;
				if (SPLoadBalancedUri.TryParseGuidUri(text, out empty))
				{
					if (Guid.Empty != guid2)
					{
						return false;
					}
					guid2 = empty;
				}
				else
				{
					Uri uri3;
					if (!Uri.TryCreate(text, UriKind.Absolute, out uri3))
					{
						return false;
					}
					if (null == uri2)
					{
						uri2 = uri3;
					}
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

		// Token: 0x06007BC2 RID: 31682 RVA: 0x0038DA20 File Offset: 0x0038BC20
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
			string text = guidUriString.Substring("urn:uuid:".Length);
			return SPUtility.TryParseGuid(text, out guid);
		}

		// Token: 0x170023FD RID: 9213
		// (get) Token: 0x06007BC3 RID: 31683 RVA: 0x0038DA8A File Offset: 0x0038BC8A
		internal Guid ApplicationId
		{
			get
			{
				return this.m_ApplicationId;
			}
		}

		// Token: 0x170023FE RID: 9214
		// (get) Token: 0x06007BC4 RID: 31684 RVA: 0x0038DA92 File Offset: 0x0038BC92
		internal Guid TopologyId
		{
			get
			{
				return this.m_TopologyId;
			}
		}

		// Token: 0x170023FF RID: 9215
		// (get) Token: 0x06007BC5 RID: 31685 RVA: 0x0038DA9A File Offset: 0x0038BC9A
		internal Uri TopologyServiceUri
		{
			get
			{
				return this.m_TopologyServiceUri;
			}
		}

		// Token: 0x06007BC6 RID: 31686 RVA: 0x0038DAA2 File Offset: 0x0038BCA2
		public static implicit operator Uri(SPLoadBalancedUri serviceApplicationUri)
		{
			return serviceApplicationUri.m_Uri;
		}

		// Token: 0x040045BB RID: 17851
		private const string BaseServiceEndpointUri = "urn:schemas-microsoft-com:sharepoint:service-endpoint:";

		// Token: 0x040045BC RID: 17852
		private const string AuthorityParameterName = "authority";

		// Token: 0x040045BD RID: 17853
		private const int PathSegments = 4;

		// Token: 0x040045BE RID: 17854
		private const char PathSeparator = ':';

		// Token: 0x040045BF RID: 17855
		private const int ServiceApplicationIdSegment = 3;

		// Token: 0x040045C0 RID: 17856
		private Uri m_Uri;

		// Token: 0x040045C1 RID: 17857
		private Guid m_ApplicationId;

		// Token: 0x040045C2 RID: 17858
		private Guid m_TopologyId;

		// Token: 0x040045C3 RID: 17859
		private Uri m_TopologyServiceUri;
	}
}

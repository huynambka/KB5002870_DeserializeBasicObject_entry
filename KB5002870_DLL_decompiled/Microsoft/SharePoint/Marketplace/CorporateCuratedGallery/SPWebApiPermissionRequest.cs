using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPWebApiPermissionRequest
{
	public string ResourceId { get; set; }

	public string Scope { get; set; }

	private SPWebApiPermissionRequest(string resourceId, string scope)
	{
		ResourceId = resourceId;
		Scope = scope;
	}

	internal static List<SPWebApiPermissionRequest> CreateFromXml(XElement webApiPermissionRequestsXml)
	{
		List<SPWebApiPermissionRequest> list = new List<SPWebApiPermissionRequest>();
		foreach (XElement item in webApiPermissionRequestsXml.Elements())
		{
			list.Add(new SPWebApiPermissionRequest(item.Attribute("ResourceId").Value, item.Attribute("Scope").Value));
		}
		return list;
	}
}

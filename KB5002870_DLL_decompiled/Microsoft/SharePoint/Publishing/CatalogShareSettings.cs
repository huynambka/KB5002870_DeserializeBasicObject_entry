using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CatalogShareSettings
{
	public List<string> FurlFields { get; set; }

	public List<CatalogTaxonomyFieldSettings> TaxonomyFieldMap { get; set; }

	internal static CatalogShareSettings GetCatalogShareSettings(string serializedSettings)
	{
		if (string.IsNullOrEmpty(serializedSettings))
		{
			return new CatalogShareSettings();
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Deserialize<CatalogShareSettings>(serializedSettings);
	}

	internal string Serialize()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(this);
	}
}

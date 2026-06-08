using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CatalogConnectionSettings
{
	public string CatalogName { get; set; }

	public string CatalogId { get; set; }

	public string CatalogUrl { get; set; }

	public string CatalogSiteUrl { get; set; }

	public string CatalogDescription { get; set; }

	public string ConnectedWebServerRelativeUrl { get; set; }

	public Guid ConnectedWebId { get; set; }

	public string CatalogItemUrlRewriteTemplate { get; set; }

	public string CatalogTaxonomyManagedProperty { get; set; }

	public string CatalogNavigationTerm { get; set; }

	public Guid ResultSourceId { get; set; }

	public bool RewriteCatalogItemUrls { get; set; }

	public bool IsManualCatalogItemUrlRewriteTemplate { get; set; }

	public bool IsReusedWithPinning { get; set; }

	internal bool IsSite { get; set; }

	internal string CatalogSettings { get; set; }

	public CatalogConnectionSettings()
	{
		IsSite = false;
		RewriteCatalogItemUrls = false;
		IsManualCatalogItemUrlRewriteTemplate = false;
		ConnectedWebServerRelativeUrl = string.Empty;
	}

	internal string[] GetCatalogItemPrimaryKeyProperties(bool getManualRuleProperties)
	{
		string catalogItemUrlRewriteTemplate = CatalogItemUrlRewriteTemplate;
		string[] array = new string[0];
		if (!string.IsNullOrEmpty(catalogItemUrlRewriteTemplate))
		{
			if (IsManualCatalogItemUrlRewriteTemplate && getManualRuleProperties)
			{
				MatchCollection matchCollection = CatalogUrlRewriter.PropertyReplaceRegex.Matches(catalogItemUrlRewriteTemplate);
				if (matchCollection != null && matchCollection.Count > 0)
				{
					List<string> list = new List<string>();
					foreach (Match item in matchCollection)
					{
						list.Add(item.Value.Trim('[').Trim(']'));
					}
					array = list.ToArray();
				}
			}
			else
			{
				char[] separator = new char[1] { '/' };
				array = catalogItemUrlRewriteTemplate.Trim().Split(separator, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					array[i] = array[i].Trim('[').Trim(']');
				}
			}
		}
		return array;
	}

	internal static string GetCatalogRuleFromPrimaryKeyProperties(string[] selectedProperties)
	{
		string text = string.Empty;
		if (selectedProperties == null || selectedProperties.Length <= 0)
		{
			return text;
		}
		foreach (string text2 in selectedProperties)
		{
			text = text + "/[" + text2 + "]";
		}
		return text;
	}

	internal string[] GetCatalogItemPrimaryKeyProperties()
	{
		return GetCatalogItemPrimaryKeyProperties(getManualRuleProperties: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Equals(CatalogConnectionSettings other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return string.Equals(CatalogUrl, other.CatalogUrl, StringComparison.OrdinalIgnoreCase);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != typeof(CatalogConnectionSettings))
		{
			return false;
		}
		return Equals((CatalogConnectionSettings)obj);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		if (CatalogUrl == null)
		{
			return 0;
		}
		return CatalogUrl.ToUpperInvariant().GetHashCode();
	}

	public static bool operator ==(CatalogConnectionSettings left, CatalogConnectionSettings right)
	{
		if (object.ReferenceEquals(left, right))
		{
			return true;
		}
		if (object.ReferenceEquals(left, null))
		{
			return false;
		}
		return left.Equals(right);
	}

	public static bool operator !=(CatalogConnectionSettings left, CatalogConnectionSettings right)
	{
		return !(left == right);
	}
}

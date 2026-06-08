using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class PublishingContext
{
	private Dictionary<MetadataWebServiceApplicationProxy, bool> result;

	private Dictionary<SPContentTypeId, string> exportedPackages;

	private Dictionary<string, string> modifiedPackages;

	internal Dictionary<MetadataWebServiceApplicationProxy, bool> Result
	{
		get
		{
			if (result == null)
			{
				result = new Dictionary<MetadataWebServiceApplicationProxy, bool>();
			}
			return result;
		}
	}

	internal Dictionary<SPContentTypeId, string> ExportedPackages
	{
		get
		{
			if (exportedPackages == null)
			{
				exportedPackages = new Dictionary<SPContentTypeId, string>();
			}
			return exportedPackages;
		}
	}

	private Dictionary<string, string> ModifiedPackages
	{
		get
		{
			if (modifiedPackages == null)
			{
				modifiedPackages = new Dictionary<string, string>();
			}
			return modifiedPackages;
		}
	}

	internal PublishingContext()
	{
	}

	internal void SetModifiedPackage(Guid storeId, SPContentTypeId contentTypeId, string modifiedPackagePath)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		string modifiedPackageKey = GetModifiedPackageKey(contentTypeId, storeId);
		ModifiedPackages[modifiedPackageKey] = modifiedPackagePath;
	}

	internal bool ContainsModifiedPackage(SPContentTypeId contentTypeId, Guid storeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ModifiedPackages.ContainsKey(GetModifiedPackageKey(contentTypeId, storeId));
	}

	internal string GetModifiedPackage(SPContentTypeId contentTypeId, Guid storeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ModifiedPackages[GetModifiedPackageKey(contentTypeId, storeId)];
	}

	private unsafe static string GetModifiedPackageKey(SPContentTypeId contentTypeId, Guid storeId)
	{
		string text = storeId.ToString() + ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString();
		return text.ToUpperInvariant();
	}
}

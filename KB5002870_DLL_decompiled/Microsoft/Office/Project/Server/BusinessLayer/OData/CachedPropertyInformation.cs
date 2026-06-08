using System;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal sealed class CachedPropertyInformation
{
	private string _targetNavigationalPropertyName;

	private ResourceAssociationSet _associationSet;

	private CachedPropertyInformation()
	{
	}

	public static ResourceProperty GetCorrespondingTargetNavigationalProperty(ResourceProperty property)
	{
		CachedPropertyInformation cache = GetCache(property, force: false);
		if (cache == null || string.IsNullOrWhiteSpace(cache._targetNavigationalPropertyName))
		{
			return null;
		}
		return property.ResourceType.Properties.First((ResourceProperty prop) => prop.Name.Equals(cache._targetNavigationalPropertyName));
	}

	public static void SetCorrespondingTargetNavigationalPropertyName(ResourceProperty property, string value)
	{
		CachedPropertyInformation cache = GetCache(property, force: true);
		cache._targetNavigationalPropertyName = value;
	}

	public static bool TryGetCorrespondingAssociationSet(ResourceProperty property, out ResourceAssociationSet associationSet)
	{
		associationSet = GetCache(property, force: false)?._associationSet;
		return associationSet != null;
	}

	public static void CacheCorrespondingAssociationSet(ResourceProperty property, ResourceAssociationSet value)
	{
		CachedPropertyInformation cache = GetCache(property, force: true);
		if (cache._associationSet != null)
		{
			if (cache._associationSet != value)
			{
				ResourceAssociationSet associationSet = cache._associationSet;
				string text = string.Format(CultureInfo.InvariantCulture, "The property '{0}' has cached ResourceAssociationSet has [EntitySet={1}, EntityType={2}, PropertyName={3}] and [EntitySet={4}, EntityType={5}, PropertyName={6}] and cannot be associated with another ResourceAssociationSet that has [EntitySet={7}, EntityType={8}, PropertyName={9}] and [EntitySet={10}, EntityType={11}, PropertyName={12}]", property.Name, associationSet.End1.ResourceSet.Name, associationSet.End1.ResourceType.FullName, (associationSet.End1.ResourceProperty == null) ? "NULL property" : value.End1.ResourceProperty.Name, associationSet.End2.ResourceSet.Name, associationSet.End2.ResourceType.FullName, (associationSet.End2.ResourceProperty == null) ? "NULL property" : value.End1.ResourceProperty.Name, value.End1.ResourceSet.Name, value.End1.ResourceType.FullName, (value.End1.ResourceProperty == null) ? "NULL property" : value.End1.ResourceProperty.Name, value.End2.ResourceSet.Name, value.End2.ResourceType.FullName, (value.End2.ResourceProperty == null) ? "NULL property" : value.End1.ResourceProperty.Name);
				ULS.SendTraceTag(2196059u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, text);
				throw new InvalidOperationException(text);
			}
			ULS.SendTraceTag(2196058u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Skipping caching the ResourceAssociationSet between [EntitySet={0}, EntityType={1}, PropertyName={2}] and [EntitySet={3}, EntityType={4}, PropertyName={5}] because it was already cached", value.End1.ResourceSet.Name, value.End1.ResourceType.FullName, (value.End1.ResourceProperty == null) ? "NULL property" : value.End1.ResourceProperty.Name, value.End2.ResourceSet.Name, value.End2.ResourceType.FullName, (value.End2.ResourceProperty == null) ? "NULL property" : value.End1.ResourceProperty.Name);
		}
		else
		{
			cache._associationSet = value;
		}
	}

	private static CachedPropertyInformation GetCache(ResourceProperty property, bool force)
	{
		CachedPropertyInformation cachedPropertyInformation = property.CustomState as CachedPropertyInformation;
		if (cachedPropertyInformation == null && force)
		{
			cachedPropertyInformation = (CachedPropertyInformation)(property.CustomState = new CachedPropertyInformation());
		}
		return cachedPropertyInformation;
	}
}

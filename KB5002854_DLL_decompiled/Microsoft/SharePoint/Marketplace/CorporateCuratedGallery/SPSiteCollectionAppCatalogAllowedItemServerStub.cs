using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ServerStub(typeof(SPSiteCollectionAppCatalogAllowedItem), TargetTypeId = "{9ff9bee6-14bf-490a-adb3-6897e9bd592e}")]
internal class SPSiteCollectionAppCatalogAllowedItemServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "AbsoluteUrl", "SiteID" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{9ff9bee6-14bf-490a-adb3-6897e9bd592e}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPSiteCollectionAppCatalogAllowedItem);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Marketplace.CorporateCuratedGallery.SiteCollectionAppCatalogAllowedItem";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSiteCollectionAppCatalogAllowedItem val = (SPSiteCollectionAppCatalogAllowedItem)((target is SPSiteCollectionAppCatalogAllowedItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AbsoluteUrl":
			CheckBlockedGetProperty("AbsoluteUrl", proxyContext);
			return val.AbsoluteUrl;
		case "SiteID":
			CheckBlockedGetProperty("SiteID", proxyContext);
			return val.SiteID;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		SPSiteCollectionAppCatalogAllowedItem val = (SPSiteCollectionAppCatalogAllowedItem)((target is SPSiteCollectionAppCatalogAllowedItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AbsoluteUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AbsoluteUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AbsoluteUrl, proxyContext);
			break;
		case "SiteID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteID", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.SiteID, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPSiteCollectionAppCatalogAllowedItem val = (SPSiteCollectionAppCatalogAllowedItem)((target is SPSiteCollectionAppCatalogAllowedItem) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AbsoluteUrl", proxyContext);
			writer.WriteName("AbsoluteUrl");
			proxyContext.BeginPerformanceMarker("AbsoluteUrl");
			DataConverter.WriteString(writer, val.AbsoluteUrl, proxyContext);
			proxyContext.EndPerformanceMarker("AbsoluteUrl");
			CheckBlockedGetProperty("SiteID", proxyContext);
			writer.WriteName("SiteID");
			proxyContext.BeginPerformanceMarker("SiteID");
			DataConverter.WriteGuid(writer, val.SiteID, proxyContext);
			proxyContext.EndPerformanceMarker("SiteID");
		}
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "AbsoluteUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AbsoluteUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SiteID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}

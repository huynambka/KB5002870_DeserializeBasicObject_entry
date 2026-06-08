using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class SPContentTypeManager
{
	private static Hashtable m_allContentTypes;

	private static Hashtable m_allFields;

	private static SPFeatureContentTypeElementDefinitionCollection LoadOutOfBoxContentTypeElements(CultureInfo culture, int compatibilitylevel)
	{
		return LoadFeatureContentTypeElements(FeatureIds.ContentTypes, culture, compatibilitylevel);
	}

	private static SPFeatureContentTypeElementDefinitionCollection LoadFeatureContentTypeElements(Guid featureId, CultureInfo culture, int compatibilitylevel)
	{
		if (m_allContentTypes == null)
		{
			m_allContentTypes = new Hashtable();
		}
		Tuple<Guid, int, int> key = new Tuple<Guid, int, int>(featureId, culture.LCID, compatibilitylevel);
		if (m_allContentTypes[key] != null)
		{
			return m_allContentTypes[key] as SPFeatureContentTypeElementDefinitionCollection;
		}
		SPFeatureDefinition featureDefinition = SPFarm.Local.FeatureDefinitions.GetFeatureDefinition(featureId, compatibilitylevel);
		SPElementDefinitionCollection elementDefinitions = featureDefinition.GetElementDefinitions(culture);
		SPFeatureContentTypeElementDefinitionCollection sPFeatureContentTypeElementDefinitionCollection = new SPFeatureContentTypeElementDefinitionCollection(featureDefinition.Properties);
		foreach (SPContentTypeElement item in (IEnumerable)elementDefinitions)
		{
			SPContentTypeId sPContentTypeId = new SPContentTypeId(item.ID);
			sPFeatureContentTypeElementDefinitionCollection.elements.Add(item);
			sPFeatureContentTypeElementDefinitionCollection.dictId[sPContentTypeId] = item;
			sPFeatureContentTypeElementDefinitionCollection.htName[item.Name] = item;
		}
		m_allContentTypes[key] = sPFeatureContentTypeElementDefinitionCollection;
		return m_allContentTypes[key] as SPFeatureContentTypeElementDefinitionCollection;
	}

	private static SPFeatureFieldElementDefinitionCollection LoadOutOfBoxFieldElements(CultureInfo culture, int compatibilitylevel)
	{
		return LoadFeatureFieldElements(FeatureIds.Fields, culture, compatibilitylevel);
	}

	private static SPFeatureFieldElementDefinitionCollection LoadFeatureFieldElements(Guid featureId, CultureInfo culture, int compatibilitylevel)
	{
		if (m_allFields == null)
		{
			m_allFields = new Hashtable();
		}
		Tuple<Guid, int, int> key = new Tuple<Guid, int, int>(featureId, culture.LCID, compatibilitylevel);
		if (m_allFields[key] != null)
		{
			return m_allFields[key] as SPFeatureFieldElementDefinitionCollection;
		}
		SPFeatureDefinition featureDefinition = SPFarm.Local.FeatureDefinitions.GetFeatureDefinition(featureId, compatibilitylevel);
		SPElementDefinitionCollection elementDefinitions = featureDefinition.GetElementDefinitions(culture);
		SPFeatureFieldElementDefinitionCollection sPFeatureFieldElementDefinitionCollection = new SPFeatureFieldElementDefinitionCollection(featureDefinition.Properties);
		foreach (SPFieldElement item in (IEnumerable)elementDefinitions)
		{
			Guid fieldID = item.FieldID;
			sPFeatureFieldElementDefinitionCollection.elements.Add(item);
			sPFeatureFieldElementDefinitionCollection.dictId[fieldID] = item;
		}
		m_allFields[key] = sPFeatureFieldElementDefinitionCollection;
		return m_allFields[key] as SPFeatureFieldElementDefinitionCollection;
	}

	private static bool ThrowErrorOnMissingTypeOrField()
	{
		return SPFarm.CheckFlag((ServerDebugFlags)52016);
	}

	internal static bool ContentTypesAndFieldActivationPending(SPSite site)
	{
		if (SPFeatureActivationContext.Current.DelayActivateCTypesFeature || site.ContentTypesAndFieldActivationPending)
		{
			return true;
		}
		return false;
	}

	internal static bool IsOutOfBoxContentType(SPContentTypeId id, SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPFeatureContentTypeElementDefinitionCollection sPFeatureContentTypeElementDefinitionCollection = LoadOutOfBoxContentTypeElements(web.UICulture, web.Site.CompatibilityLevel);
		if (sPFeatureContentTypeElementDefinitionCollection.dictId[id] != null)
		{
			return true;
		}
		return false;
	}

	internal static bool IsOutOfBoxField(Guid id, SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPFeatureFieldElementDefinitionCollection sPFeatureFieldElementDefinitionCollection = LoadOutOfBoxFieldElements(web.UICulture, web.Site.CompatibilityLevel);
		if (sPFeatureFieldElementDefinitionCollection.dictId[id] != null)
		{
			return true;
		}
		return false;
	}

	internal static SPContentTypeElement GetOutOfBoxContentTypeElement(SPContentTypeId id, SPWeb web)
	{
		SPFeatureContentTypeElementDefinitionCollection sPFeatureContentTypeElementDefinitionCollection = LoadOutOfBoxContentTypeElements(web.UICulture, web.Site.CompatibilityLevel);
		return sPFeatureContentTypeElementDefinitionCollection.dictId[id] as SPContentTypeElement;
	}

	internal static SPContentTypeElement GetContentTypeElement(Guid featureId, SPContentTypeId id, SPWeb web)
	{
		SPFeatureContentTypeElementDefinitionCollection sPFeatureContentTypeElementDefinitionCollection = LoadFeatureContentTypeElements(featureId, web.UICulture, web.Site.CompatibilityLevel);
		return sPFeatureContentTypeElementDefinitionCollection.dictId[id] as SPContentTypeElement;
	}

	internal static bool TestParentContentTypeDeployment(SPContentTypeId contentTypeId, SPSite site, List<SPContentTypeId> ignoreContentTypes = null)
	{
		bool result = true;
		try
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (site.RootWeb == null)
			{
				throw new ArgumentNullException("site.RootWeb");
			}
			SPWeb rootWeb = site.RootWeb;
			SPFeatureContentTypeElementDefinitionCollection sPFeatureContentTypeElementDefinitionCollection = LoadOutOfBoxContentTypeElements(rootWeb.UICulture, rootWeb.Site.CompatibilityLevel);
			foreach (SPContentTypeElement element in sPFeatureContentTypeElementDefinitionCollection.elements)
			{
				SPContentTypeId sPContentTypeId = new SPContentTypeId(element.ID);
				if (ignoreContentTypes != null && ignoreContentTypes.Contains(sPContentTypeId))
				{
					continue;
				}
				if (contentTypeId.IsChildOf(sPContentTypeId) && sPContentTypeId != contentTypeId)
				{
					SPContentType sPContentType = rootWeb.AvailableContentTypes[sPContentTypeId];
					if (sPContentType == null)
					{
						string text = $"Parent ContentType {sPContentTypeId} for ContentType {contentTypeId} is not Provisioned on the site {site.ID}";
						ULS.SendTraceTag(20255897u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text);
						try
						{
							SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, rootWeb.ID, rootWeb.WebTemplate, classType: true, contentTypeId.ToByteArray(), success: false, text);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20518980u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[1] { ex }));
						}
						if (ThrowErrorOnMissingTypeOrField())
						{
							throw new SPException(text);
						}
						return false;
					}
					foreach (Guid field in element.GetFields())
					{
						if (IsOutOfBoxField(field, rootWeb) && rootWeb.AvailableFields.GetFieldById(field, bThrowException: false) == null)
						{
							string text2 = $"ContentType Field {field} is not Provisioned on the site {site.ID}";
							ULS.SendTraceTag(20255898u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text2);
							try
							{
								SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, rootWeb.ID, rootWeb.WebTemplate, classType: false, field.ToByteArray(), success: false, text2);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(20518981u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[1] { ex2 }));
							}
							if (ThrowErrorOnMissingTypeOrField())
							{
								throw new SPException(text2);
							}
							return false;
						}
					}
				}
				if (sPContentTypeId == contentTypeId)
				{
					break;
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(20255899u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, ex3.ToString());
			try
			{
				SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, site.RootWeb.ID, site.RootWeb.WebTemplate, classType: true, contentTypeId.ToByteArray(), success: false, ex3.ToString());
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(20518982u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[1] { ex4.ToString() }));
			}
			if (ThrowErrorOnMissingTypeOrField())
			{
				throw;
			}
			return false;
		}
		return result;
	}

	internal static bool TestFieldsDeployment(List<Guid> fields, SPSite site)
	{
		bool result = true;
		try
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (site.RootWeb == null)
			{
				throw new ArgumentNullException("site.RootWeb");
			}
			SPWeb rootWeb = site.RootWeb;
			foreach (Guid field in fields)
			{
				if (IsOutOfBoxField(field, rootWeb) && rootWeb.AvailableFields.GetFieldById(field, bThrowException: false) == null)
				{
					string text = $"ContentType Field {field} is not Provisioned on the site {site.ID}";
					ULS.SendTraceTag(20255900u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, text);
					try
					{
						SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, rootWeb.ID, rootWeb.WebTemplate, classType: false, field.ToByteArray(), success: false, text);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20518983u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[1] { ex }));
					}
					if (ThrowErrorOnMissingTypeOrField())
					{
						throw new SPContentTypeValidationException(text);
					}
					return false;
				}
			}
			return result;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20255901u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, ex2.ToString());
			try
			{
				SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, site.RootWeb.ID, site.RootWeb.WebTemplate, classType: false, Guid.Empty.ToByteArray(), success: false, ex2.ToString());
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(20518984u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[1] { ex3 }));
			}
			if (ThrowErrorOnMissingTypeOrField())
			{
				throw;
			}
			return false;
		}
	}
}

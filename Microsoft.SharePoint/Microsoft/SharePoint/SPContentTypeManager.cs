using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x0200131A RID: 4890
	internal class SPContentTypeManager
	{
		// Token: 0x0600C2E1 RID: 49889 RVA: 0x004ED501 File Offset: 0x004EB701
		private static SPFeatureContentTypeElementDefinitionCollection LoadOutOfBoxContentTypeElements(CultureInfo culture, int compatibilitylevel)
		{
			return SPContentTypeManager.LoadFeatureContentTypeElements(FeatureIds.ContentTypes, culture, compatibilitylevel);
		}

		// Token: 0x0600C2E2 RID: 49890 RVA: 0x004ED510 File Offset: 0x004EB710
		private static SPFeatureContentTypeElementDefinitionCollection LoadFeatureContentTypeElements(Guid featureId, CultureInfo culture, int compatibilitylevel)
		{
			if (SPContentTypeManager.m_allContentTypes == null)
			{
				SPContentTypeManager.m_allContentTypes = new Hashtable();
			}
			Tuple<Guid, int, int> tuple = new Tuple<Guid, int, int>(featureId, culture.LCID, compatibilitylevel);
			if (SPContentTypeManager.m_allContentTypes[tuple] != null)
			{
				return SPContentTypeManager.m_allContentTypes[tuple] as SPFeatureContentTypeElementDefinitionCollection;
			}
			SPFeatureDefinition featureDefinition = SPFarm.Local.FeatureDefinitions.GetFeatureDefinition(featureId, compatibilitylevel);
			SPElementDefinitionCollection elementDefinitions = featureDefinition.GetElementDefinitions(culture);
			SPFeatureContentTypeElementDefinitionCollection spfeatureContentTypeElementDefinitionCollection = new SPFeatureContentTypeElementDefinitionCollection(featureDefinition.Properties);
			foreach (object obj in ((IEnumerable)elementDefinitions))
			{
				SPContentTypeElement spcontentTypeElement = (SPContentTypeElement)obj;
				SPContentTypeId spcontentTypeId = new SPContentTypeId(spcontentTypeElement.ID);
				spfeatureContentTypeElementDefinitionCollection.elements.Add(spcontentTypeElement);
				spfeatureContentTypeElementDefinitionCollection.dictId[spcontentTypeId] = spcontentTypeElement;
				spfeatureContentTypeElementDefinitionCollection.htName[spcontentTypeElement.Name] = spcontentTypeElement;
			}
			SPContentTypeManager.m_allContentTypes[tuple] = spfeatureContentTypeElementDefinitionCollection;
			return SPContentTypeManager.m_allContentTypes[tuple] as SPFeatureContentTypeElementDefinitionCollection;
		}

		// Token: 0x0600C2E3 RID: 49891 RVA: 0x004ED628 File Offset: 0x004EB828
		private static SPFeatureFieldElementDefinitionCollection LoadOutOfBoxFieldElements(CultureInfo culture, int compatibilitylevel)
		{
			return SPContentTypeManager.LoadFeatureFieldElements(FeatureIds.Fields, culture, compatibilitylevel);
		}

		// Token: 0x0600C2E4 RID: 49892 RVA: 0x004ED638 File Offset: 0x004EB838
		private static SPFeatureFieldElementDefinitionCollection LoadFeatureFieldElements(Guid featureId, CultureInfo culture, int compatibilitylevel)
		{
			if (SPContentTypeManager.m_allFields == null)
			{
				SPContentTypeManager.m_allFields = new Hashtable();
			}
			Tuple<Guid, int, int> tuple = new Tuple<Guid, int, int>(featureId, culture.LCID, compatibilitylevel);
			if (SPContentTypeManager.m_allFields[tuple] != null)
			{
				return SPContentTypeManager.m_allFields[tuple] as SPFeatureFieldElementDefinitionCollection;
			}
			SPFeatureDefinition featureDefinition = SPFarm.Local.FeatureDefinitions.GetFeatureDefinition(featureId, compatibilitylevel);
			SPElementDefinitionCollection elementDefinitions = featureDefinition.GetElementDefinitions(culture);
			SPFeatureFieldElementDefinitionCollection spfeatureFieldElementDefinitionCollection = new SPFeatureFieldElementDefinitionCollection(featureDefinition.Properties);
			foreach (object obj in ((IEnumerable)elementDefinitions))
			{
				SPFieldElement spfieldElement = (SPFieldElement)obj;
				Guid fieldID = spfieldElement.FieldID;
				spfeatureFieldElementDefinitionCollection.elements.Add(spfieldElement);
				spfeatureFieldElementDefinitionCollection.dictId[fieldID] = spfieldElement;
			}
			SPContentTypeManager.m_allFields[tuple] = spfeatureFieldElementDefinitionCollection;
			return SPContentTypeManager.m_allFields[tuple] as SPFeatureFieldElementDefinitionCollection;
		}

		// Token: 0x0600C2E5 RID: 49893 RVA: 0x004ED738 File Offset: 0x004EB938
		private static bool ThrowErrorOnMissingTypeOrField()
		{
			return SPFarm.CheckFlag(ServerDebugFlags.DelayCTypesCreationThrowException);
		}

		// Token: 0x0600C2E6 RID: 49894 RVA: 0x004ED744 File Offset: 0x004EB944
		internal static bool ContentTypesAndFieldActivationPending(SPSite site)
		{
			return SPFeatureActivationContext.Current.DelayActivateCTypesFeature || site.ContentTypesAndFieldActivationPending;
		}

		// Token: 0x0600C2E7 RID: 49895 RVA: 0x004ED760 File Offset: 0x004EB960
		internal static bool IsOutOfBoxContentType(SPContentTypeId id, SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPFeatureContentTypeElementDefinitionCollection spfeatureContentTypeElementDefinitionCollection = SPContentTypeManager.LoadOutOfBoxContentTypeElements(web.UICulture, web.Site.CompatibilityLevel);
			return spfeatureContentTypeElementDefinitionCollection.dictId[id] != null;
		}

		// Token: 0x0600C2E8 RID: 49896 RVA: 0x004ED7A8 File Offset: 0x004EB9A8
		internal static bool IsOutOfBoxField(Guid id, SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPFeatureFieldElementDefinitionCollection spfeatureFieldElementDefinitionCollection = SPContentTypeManager.LoadOutOfBoxFieldElements(web.UICulture, web.Site.CompatibilityLevel);
			return spfeatureFieldElementDefinitionCollection.dictId[id] != null;
		}

		// Token: 0x0600C2E9 RID: 49897 RVA: 0x004ED7F0 File Offset: 0x004EB9F0
		internal static SPContentTypeElement GetOutOfBoxContentTypeElement(SPContentTypeId id, SPWeb web)
		{
			SPFeatureContentTypeElementDefinitionCollection spfeatureContentTypeElementDefinitionCollection = SPContentTypeManager.LoadOutOfBoxContentTypeElements(web.UICulture, web.Site.CompatibilityLevel);
			return spfeatureContentTypeElementDefinitionCollection.dictId[id] as SPContentTypeElement;
		}

		// Token: 0x0600C2EA RID: 49898 RVA: 0x004ED82C File Offset: 0x004EBA2C
		internal static SPContentTypeElement GetContentTypeElement(Guid featureId, SPContentTypeId id, SPWeb web)
		{
			SPFeatureContentTypeElementDefinitionCollection spfeatureContentTypeElementDefinitionCollection = SPContentTypeManager.LoadFeatureContentTypeElements(featureId, web.UICulture, web.Site.CompatibilityLevel);
			return spfeatureContentTypeElementDefinitionCollection.dictId[id] as SPContentTypeElement;
		}

		// Token: 0x0600C2EB RID: 49899 RVA: 0x004ED868 File Offset: 0x004EBA68
		internal static bool TestParentContentTypeDeployment(SPContentTypeId contentTypeId, SPSite site, List<SPContentTypeId> ignoreContentTypes = null)
		{
			bool flag = true;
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
				SPFeatureContentTypeElementDefinitionCollection spfeatureContentTypeElementDefinitionCollection = SPContentTypeManager.LoadOutOfBoxContentTypeElements(rootWeb.UICulture, rootWeb.Site.CompatibilityLevel);
				foreach (SPContentTypeElement spcontentTypeElement in spfeatureContentTypeElementDefinitionCollection.elements)
				{
					SPContentTypeId spcontentTypeId = new SPContentTypeId(spcontentTypeElement.ID);
					if (ignoreContentTypes == null || !ignoreContentTypes.Contains(spcontentTypeId))
					{
						if (contentTypeId.IsChildOf(spcontentTypeId) && spcontentTypeId != contentTypeId)
						{
							if (rootWeb.AvailableContentTypes[spcontentTypeId] == null)
							{
								string text = string.Format("Parent ContentType {0} for ContentType {1} is not Provisioned on the site {2}", spcontentTypeId, contentTypeId, site.ID);
								ULS.SendTraceTag(20255897U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text);
								try
								{
									SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, rootWeb.ID, rootWeb.WebTemplate, true, contentTypeId.ToByteArray(), false, text);
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(20518980U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[] { ex }));
								}
								if (SPContentTypeManager.ThrowErrorOnMissingTypeOrField())
								{
									throw new SPException(text);
								}
								return false;
							}
							else
							{
								foreach (Guid guid in spcontentTypeElement.GetFields())
								{
									if (SPContentTypeManager.IsOutOfBoxField(guid, rootWeb) && rootWeb.AvailableFields.GetFieldById(guid, false) == null)
									{
										string text2 = string.Format("ContentType Field {0} is not Provisioned on the site {1}", guid, site.ID);
										ULS.SendTraceTag(20255898U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text2);
										try
										{
											SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, rootWeb.ID, rootWeb.WebTemplate, false, guid.ToByteArray(), false, text2);
										}
										catch (Exception ex2)
										{
											ULS.SendTraceTag(20518981U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[] { ex2 }));
										}
										if (SPContentTypeManager.ThrowErrorOnMissingTypeOrField())
										{
											throw new SPException(text2);
										}
										return false;
									}
								}
							}
						}
						if (spcontentTypeId == contentTypeId)
						{
							break;
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(20255899U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, ex3.ToString());
				try
				{
					SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, site.RootWeb.ID, site.RootWeb.WebTemplate, true, contentTypeId.ToByteArray(), false, ex3.ToString());
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(20518982U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[] { ex4.ToString() }));
				}
				if (SPContentTypeManager.ThrowErrorOnMissingTypeOrField())
				{
					throw;
				}
				return false;
			}
			return flag;
		}

		// Token: 0x0600C2EC RID: 49900 RVA: 0x004EDC14 File Offset: 0x004EBE14
		internal static bool TestFieldsDeployment(List<Guid> fields, SPSite site)
		{
			bool flag = true;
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
				foreach (Guid guid in fields)
				{
					if (SPContentTypeManager.IsOutOfBoxField(guid, rootWeb) && rootWeb.AvailableFields.GetFieldById(guid, false) == null)
					{
						string text = string.Format("ContentType Field {0} is not Provisioned on the site {1}", guid, site.ID);
						ULS.SendTraceTag(20255900U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, text);
						try
						{
							SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, rootWeb.ID, rootWeb.WebTemplate, false, guid.ToByteArray(), false, text);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20518983U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[] { ex }));
						}
						if (SPContentTypeManager.ThrowErrorOnMissingTypeOrField())
						{
							throw new SPContentTypeValidationException(text);
						}
						return false;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20255901U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, ex2.ToString());
				try
				{
					SPDelayedContentTypeActivationUsageProvider.LogUsage(site.SiteId, site.RootWeb.ID, site.RootWeb.WebTemplate, false, Guid.Empty.ToByteArray(), false, ex2.ToString());
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(20518984U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentUICulture, "Unable to Log to usage: {0}", new object[] { ex3 }));
				}
				if (SPContentTypeManager.ThrowErrorOnMissingTypeOrField())
				{
					throw;
				}
				return false;
			}
			return flag;
		}

		// Token: 0x0400726B RID: 29291
		private static Hashtable m_allContentTypes;

		// Token: 0x0400726C RID: 29292
		private static Hashtable m_allFields;
	}
}

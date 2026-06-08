using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020016B3 RID: 5811
	internal class SPTemplateAssociationElement : SPElementDefinition
	{
		// Token: 0x17004863 RID: 18531
		// (get) Token: 0x0600EC78 RID: 60536 RVA: 0x005C8190 File Offset: 0x005C6390
		public string TemplateName
		{
			get
			{
				return base.GetRootAttrVal("TemplateName");
			}
		}

		// Token: 0x17004864 RID: 18532
		// (get) Token: 0x0600EC79 RID: 60537 RVA: 0x005C819D File Offset: 0x005C639D
		public Guid FeatureId
		{
			get
			{
				return new Guid(base.Id);
			}
		}

		// Token: 0x17004865 RID: 18533
		// (get) Token: 0x0600EC7A RID: 60538 RVA: 0x005C81AA File Offset: 0x005C63AA
		public static string RootTag
		{
			get
			{
				return "FeatureSiteTemplateAssociation";
			}
		}

		// Token: 0x0600EC7B RID: 60539 RVA: 0x005C81B4 File Offset: 0x005C63B4
		internal static List<SPTemplateAssociationElement> DetermineWebScopedTemplateAssociations(SPSite site, SPWeb web, string sTemplateName)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPWebService contentService = SPWebService.ContentService;
			SPWebApplication webApplication = site.WebApplication;
			bool flag = SPTemplateAssociationElement.TemplateAllowsGlobalFeatureAssociations(site, web, sTemplateName);
			if (contentService != null)
			{
				SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, contentService.Features, typeof(SPTemplateAssociationElement), ref list);
			}
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, webApplication.Features, typeof(SPTemplateAssociationElement), ref list);
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, site.Features, typeof(SPTemplateAssociationElement), true, ref list);
			List<Dictionary<string, string>> list2 = SPTemplateAssociationElement.BuildTemplateAssociationAttributePattern(sTemplateName, flag);
			return SPElementProvider.QueryForSortedElementsJoinOR<SPTemplateAssociationElement>(list2, list, null, web.LanguageCulture, new SPTemplateAssociationElement.ActivationDependencyComparer(true, site, web), web.UIVersion);
		}

		// Token: 0x0600EC7C RID: 60540 RVA: 0x005C828C File Offset: 0x005C648C
		internal static List<SPTemplateAssociationElement> DetermineSiteScopedTemplateAssociations(SPSite site, string sTemplateName)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPWebService contentService = SPWebService.ContentService;
			SPWebApplication webApplication = site.WebApplication;
			bool flag = SPTemplateAssociationElement.TemplateAllowsGlobalFeatureAssociations(site, site.RootWeb, sTemplateName);
			SPFeature.AddFeatureIdsToList(site.RootWeb.LanguageCulture, site.CompatibilityLevel, contentService.Features, typeof(SPTemplateAssociationElement), ref list);
			SPFeature.AddFeatureIdsToList(site.RootWeb.LanguageCulture, site.CompatibilityLevel, webApplication.Features, typeof(SPTemplateAssociationElement), ref list);
			List<Dictionary<string, string>> list2 = SPTemplateAssociationElement.BuildTemplateAssociationAttributePattern(sTemplateName, flag);
			return SPElementProvider.QueryForSortedElementsJoinOR<SPTemplateAssociationElement>(list2, list, null, site.RootWeb.LanguageCulture, new SPTemplateAssociationElement.ActivationDependencyComparer(false, site, null), -1);
		}

		// Token: 0x0600EC7D RID: 60541 RVA: 0x005C8334 File Offset: 0x005C6534
		internal static void EnsureTemplateAssociatedWebFeaturesActivated(SPSite site, SPWeb web, string sTemplateName)
		{
			List<SPTemplateAssociationElement> list = SPTemplateAssociationElement.DetermineWebScopedTemplateAssociations(site, web, sTemplateName);
			foreach (SPTemplateAssociationElement sptemplateAssociationElement in list)
			{
				Guid featureId = sptemplateAssociationElement.FeatureId;
				SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featureId, site, web);
				if (definition == null)
				{
					string @string = SPResource.GetString("FeatureToBeStapledNotInstalled", new object[]
					{
						featureId,
						sTemplateName,
						sptemplateAssociationElement.FeatureDefinition.Id
					});
					ULS.SendTraceTag(946614640U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, @string);
				}
				else if (definition.IsAdminScoped)
				{
					string string2 = SPResource.GetString("InvalidFeatureScopeForStapling", new object[] { definition.Scope, definition.DisplayName, featureId });
					ULS.SendTraceTag(946155827U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string2);
				}
				else if (definition.Scope == SPFeatureScope.Web && web.Site.AllowFeaturePackBasedFeatureActivation(definition))
				{
					SPFeatureCollection features = web.Features;
					SPFeature spfeature = features.GetFeature(featureId);
					if (spfeature != null)
					{
						string string3 = SPResource.GetString("FeatureAlreadyActivatedNoActionReqd", new object[]
						{
							spfeature.Definition.DisplayName,
							spfeature.DefinitionId,
							web.Url
						});
						ULS.SendTraceTag(946155828U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, string3);
					}
					else
					{
						string text = sptemplateAssociationElement.BuildPropertyXmlFromDefinition();
						SPFeaturePropertyCollection spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
						spfeaturePropertyCollection.BuildPropertyCollectionFromXml(text);
						try
						{
							spfeature = features.AddInternal(definition, null, spfeaturePropertyCollection, SPFeatureActivateFlags.Activate, false, false);
							SPFeatureActivationPhase activationPhase = SPFeatureActivationContext.Current.ActivationPhase;
						}
						catch (Exception ex)
						{
							string string4 = SPResource.GetString("FailedToStapleFeature", new object[]
							{
								definition.DisplayName,
								featureId,
								sTemplateName,
								web.Url,
								ex.ToString()
							});
							ULS.SendTraceTag(946155830U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string4);
							throw;
						}
					}
				}
			}
		}

		// Token: 0x0600EC7E RID: 60542 RVA: 0x005C8590 File Offset: 0x005C6790
		internal static void EnsureTemplateAssociatedSiteFeaturesActivated(SPSite site, string sTemplateName)
		{
			List<SPTemplateAssociationElement> list = SPTemplateAssociationElement.DetermineSiteScopedTemplateAssociations(site, sTemplateName);
			foreach (SPTemplateAssociationElement sptemplateAssociationElement in list)
			{
				Guid featureId = sptemplateAssociationElement.FeatureId;
				int compatibilityLevel = site.CompatibilityLevel;
				SPFeatureDefinition spfeatureDefinition = SPFarm.Local.FeatureDefinitions[featureId, compatibilityLevel];
				if (spfeatureDefinition == null)
				{
					string @string = SPResource.GetString("FeatureToBeStapledNotInstalled", new object[]
					{
						featureId,
						sTemplateName,
						sptemplateAssociationElement.FeatureDefinition.Id
					});
					ULS.SendTraceTag(946614641U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, @string);
				}
				else if (spfeatureDefinition.IsAdminScoped)
				{
					string string2 = SPResource.GetString("InvalidFeatureScopeForStapling", new object[] { spfeatureDefinition.Scope, spfeatureDefinition.DisplayName, featureId });
					ULS.SendTraceTag(946155832U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string2);
				}
				else if (spfeatureDefinition.Scope == SPFeatureScope.Site && site.AllowFeaturePackBasedFeatureActivation(spfeatureDefinition))
				{
					SPFeatureCollection features = site.Features;
					SPFeature spfeature = features.GetFeature(featureId);
					if (spfeature != null)
					{
						string string3 = SPResource.GetString("FeatureAlreadyActivatedNoActionReqd", new object[] { spfeatureDefinition.DisplayName, featureId, site.Url });
						ULS.SendTraceTag(946155833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string3);
					}
					else
					{
						string text = sptemplateAssociationElement.BuildPropertyXmlFromDefinition();
						SPFeaturePropertyCollection spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
						spfeaturePropertyCollection.BuildPropertyCollectionFromXml(text);
						try
						{
							spfeature = features.AddInternal(spfeatureDefinition, null, spfeaturePropertyCollection, SPFeatureActivateFlags.Activate, false, false);
							SPFeatureActivationPhase activationPhase = SPFeatureActivationContext.Current.ActivationPhase;
						}
						catch (Exception ex)
						{
							string string4 = SPResource.GetString("FailedToStapleFeature", new object[]
							{
								spfeatureDefinition.DisplayName,
								featureId,
								sTemplateName,
								site.Url,
								ex.ToString()
							});
							ULS.SendTraceTag(946155874U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string4);
							throw;
						}
					}
				}
			}
		}

		// Token: 0x0600EC7F RID: 60543 RVA: 0x005C87F4 File Offset: 0x005C69F4
		private static bool TemplateAllowsGlobalFeatureAssociations(SPSite site, SPWeb web, string sTemplateName)
		{
			SPWebTemplateCollection webTemplates = site.GetWebTemplates(web.Language);
			SPWebTemplate spwebTemplate;
			try
			{
				spwebTemplate = webTemplates[sTemplateName];
			}
			catch (ArgumentException)
			{
				return true;
			}
			return spwebTemplate.AllowGlobalFeatureAssociations;
		}

		// Token: 0x0600EC80 RID: 60544 RVA: 0x005C8838 File Offset: 0x005C6A38
		private static List<Dictionary<string, string>> BuildTemplateAssociationAttributePattern(string sTemplateName, bool fAllowGlobalFeatureAssociations)
		{
			List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
			list.Add(new Dictionary<string, string> { { "TemplateName", sTemplateName } });
			if (fAllowGlobalFeatureAssociations)
			{
				list.Add(new Dictionary<string, string> { { "TemplateName", "GLOBAL" } });
			}
			return list;
		}

		// Token: 0x0600EC81 RID: 60545 RVA: 0x005C8888 File Offset: 0x005C6A88
		internal string BuildPropertyXmlFromDefinition()
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder("<Properties>");
			XmlNode xmlDefinition = base.XmlDefinition;
			foreach (object obj in xmlDefinition.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "Property")
				{
					XmlAttributeCollection attributes = xmlNode.Attributes;
					if (attributes["Key"] != null && attributes["Value"] != null)
					{
						stringBuilder.Append("<Property Key=\"");
						stringBuilder.Append(attributes["Key"].Value);
						stringBuilder.Append("\" Value=\"");
						stringBuilder.Append(attributes["Value"].Value);
						stringBuilder.Append("\" />");
						flag = true;
					}
				}
			}
			stringBuilder.Append("</Properties>");
			if (flag)
			{
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x020016B4 RID: 5812
		internal class ActivationDependencyComparer : IComparer<SPTemplateAssociationElement>
		{
			// Token: 0x0600EC83 RID: 60547 RVA: 0x005C89A8 File Offset: 0x005C6BA8
			internal ActivationDependencyComparer(bool checkForSPUserFeatures, SPSite site, SPWeb web)
			{
				this.m_checkForSPUserFeatures = checkForSPUserFeatures;
				this.m_site = site;
				this.m_web = web;
			}

			// Token: 0x0600EC84 RID: 60548 RVA: 0x005C89C8 File Offset: 0x005C6BC8
			int IComparer<SPTemplateAssociationElement>.Compare(SPTemplateAssociationElement tplassoc1, SPTemplateAssociationElement tplassoc2)
			{
				if (this.m_icmpfeatdef == null)
				{
					SPFeatureDefinition.ActivationDependencyComparer activationDependencyComparer = new SPFeatureDefinition.ActivationDependencyComparer(this.m_site, this.m_web);
					this.m_icmpfeatdef = activationDependencyComparer;
				}
				Guid guid = new Guid(tplassoc1.Id);
				Guid guid2 = new Guid(tplassoc2.Id);
				SPFeatureDefinition spfeatureDefinition;
				SPFeatureDefinition spfeatureDefinition2;
				if (this.m_checkForSPUserFeatures)
				{
					spfeatureDefinition = SPFeatureDefinition.GetDefinition(guid, this.m_site, this.m_web);
					spfeatureDefinition2 = SPFeatureDefinition.GetDefinition(guid2, this.m_site, this.m_web);
				}
				else
				{
					int compatibilityLevel = this.m_site.CompatibilityLevel;
					SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
					spfeatureDefinition = featureDefinitions[guid, compatibilityLevel];
					spfeatureDefinition2 = featureDefinitions[guid2, compatibilityLevel];
				}
				return this.m_icmpfeatdef.Compare(spfeatureDefinition, spfeatureDefinition2);
			}

			// Token: 0x04009493 RID: 38035
			private SPSite m_site;

			// Token: 0x04009494 RID: 38036
			private SPWeb m_web;

			// Token: 0x04009495 RID: 38037
			private bool m_checkForSPUserFeatures;

			// Token: 0x04009496 RID: 38038
			private IComparer<SPFeatureDefinition> m_icmpfeatdef;
		}
	}
}

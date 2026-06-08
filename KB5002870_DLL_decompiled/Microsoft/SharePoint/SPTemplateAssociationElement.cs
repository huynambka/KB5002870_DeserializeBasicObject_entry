using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPTemplateAssociationElement : SPElementDefinition
{
	internal class ActivationDependencyComparer : IComparer<SPTemplateAssociationElement>
	{
		private SPSite m_site;

		private SPWeb m_web;

		private bool m_checkForSPUserFeatures;

		private IComparer<SPFeatureDefinition> m_icmpfeatdef;

		internal ActivationDependencyComparer(bool checkForSPUserFeatures, SPSite site, SPWeb web)
		{
			m_checkForSPUserFeatures = checkForSPUserFeatures;
			m_site = site;
			m_web = web;
		}

		int IComparer<SPTemplateAssociationElement>.Compare(SPTemplateAssociationElement tplassoc1, SPTemplateAssociationElement tplassoc2)
		{
			if (m_icmpfeatdef == null)
			{
				SPFeatureDefinition.ActivationDependencyComparer icmpfeatdef = new SPFeatureDefinition.ActivationDependencyComparer(m_site, m_web);
				m_icmpfeatdef = icmpfeatdef;
			}
			Guid featureId = new Guid(tplassoc1.Id);
			Guid featureId2 = new Guid(tplassoc2.Id);
			SPFeatureDefinition x;
			SPFeatureDefinition y;
			if (m_checkForSPUserFeatures)
			{
				x = SPFeatureDefinition.GetDefinition(featureId, m_site, m_web);
				y = SPFeatureDefinition.GetDefinition(featureId2, m_site, m_web);
			}
			else
			{
				int compatibilityLevel = m_site.CompatibilityLevel;
				SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
				x = featureDefinitions[featureId, compatibilityLevel];
				y = featureDefinitions[featureId2, compatibilityLevel];
			}
			return m_icmpfeatdef.Compare(x, y);
		}
	}

	public string TemplateName => GetRootAttrVal("TemplateName");

	public Guid FeatureId => new Guid(base.Id);

	public static string RootTag => "FeatureSiteTemplateAssociation";

	internal static List<SPTemplateAssociationElement> DetermineWebScopedTemplateAssociations(SPSite site, SPWeb web, string sTemplateName)
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPWebService contentService = SPWebService.ContentService;
		SPWebApplication webApplication = site.WebApplication;
		bool fAllowGlobalFeatureAssociations = TemplateAllowsGlobalFeatureAssociations(site, web, sTemplateName);
		if (contentService != null)
		{
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, contentService.Features, typeof(SPTemplateAssociationElement), ref lstfeatdefs);
		}
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, webApplication.Features, typeof(SPTemplateAssociationElement), ref lstfeatdefs);
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, site.Features, typeof(SPTemplateAssociationElement), querySiteFeatures: true, ref lstfeatdefs);
		List<Dictionary<string, string>> dictAttrPatterns = BuildTemplateAssociationAttributePattern(sTemplateName, fAllowGlobalFeatureAssociations);
		return SPElementProvider.QueryForSortedElementsJoinOR(dictAttrPatterns, lstfeatdefs, null, web.LanguageCulture, new ActivationDependencyComparer(checkForSPUserFeatures: true, site, web), web.UIVersion);
	}

	internal static List<SPTemplateAssociationElement> DetermineSiteScopedTemplateAssociations(SPSite site, string sTemplateName)
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPWebService contentService = SPWebService.ContentService;
		SPWebApplication webApplication = site.WebApplication;
		bool fAllowGlobalFeatureAssociations = TemplateAllowsGlobalFeatureAssociations(site, site.RootWeb, sTemplateName);
		SPFeature.AddFeatureIdsToList(site.RootWeb.LanguageCulture, site.CompatibilityLevel, contentService.Features, typeof(SPTemplateAssociationElement), ref lstfeatdefs);
		SPFeature.AddFeatureIdsToList(site.RootWeb.LanguageCulture, site.CompatibilityLevel, webApplication.Features, typeof(SPTemplateAssociationElement), ref lstfeatdefs);
		List<Dictionary<string, string>> dictAttrPatterns = BuildTemplateAssociationAttributePattern(sTemplateName, fAllowGlobalFeatureAssociations);
		return SPElementProvider.QueryForSortedElementsJoinOR(dictAttrPatterns, lstfeatdefs, null, site.RootWeb.LanguageCulture, new ActivationDependencyComparer(checkForSPUserFeatures: false, site, null), -1);
	}

	internal static void EnsureTemplateAssociatedWebFeaturesActivated(SPSite site, SPWeb web, string sTemplateName)
	{
		List<SPTemplateAssociationElement> list = DetermineWebScopedTemplateAssociations(site, web, sTemplateName);
		foreach (SPTemplateAssociationElement item in list)
		{
			Guid featureId = item.FeatureId;
			SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featureId, site, web);
			if (definition == null)
			{
				string output = SPResource.GetString("FeatureToBeStapledNotInstalled", featureId, sTemplateName, item.FeatureDefinition.Id);
				ULS.SendTraceTag(946614640u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output);
			}
			else if (definition.IsAdminScoped)
			{
				string output2 = SPResource.GetString("InvalidFeatureScopeForStapling", definition.Scope, definition.DisplayName, featureId);
				ULS.SendTraceTag(946155827u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output2);
			}
			else
			{
				if (definition.Scope != SPFeatureScope.Web || !web.Site.AllowFeaturePackBasedFeatureActivation(definition))
				{
					continue;
				}
				SPFeatureCollection features = web.Features;
				SPFeature feature = features.GetFeature(featureId);
				if (feature != null)
				{
					string output3 = SPResource.GetString("FeatureAlreadyActivatedNoActionReqd", feature.Definition.DisplayName, feature.DefinitionId, web.Url);
					ULS.SendTraceTag(946155828u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, output3);
					continue;
				}
				string sProperties = item.BuildPropertyXmlFromDefinition();
				SPFeaturePropertyCollection sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
				sPFeaturePropertyCollection.BuildPropertyCollectionFromXml(sProperties);
				try
				{
					feature = features.AddInternal(definition, null, sPFeaturePropertyCollection, SPFeatureActivateFlags.Activate, force: false, fMarkOnly: false);
					_ = SPFeatureActivationContext.Current.ActivationPhase;
					_ = 1;
				}
				catch (Exception ex)
				{
					string output4 = SPResource.GetString("FailedToStapleFeature", definition.DisplayName, featureId, sTemplateName, web.Url, ex.ToString());
					ULS.SendTraceTag(946155830u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output4);
					throw;
				}
			}
		}
	}

	internal static void EnsureTemplateAssociatedSiteFeaturesActivated(SPSite site, string sTemplateName)
	{
		List<SPTemplateAssociationElement> list = DetermineSiteScopedTemplateAssociations(site, sTemplateName);
		foreach (SPTemplateAssociationElement item in list)
		{
			Guid featureId = item.FeatureId;
			int compatibilityLevel = site.CompatibilityLevel;
			SPFeatureDefinition sPFeatureDefinition = SPFarm.Local.FeatureDefinitions[featureId, compatibilityLevel];
			if (sPFeatureDefinition == null)
			{
				string output = SPResource.GetString("FeatureToBeStapledNotInstalled", featureId, sTemplateName, item.FeatureDefinition.Id);
				ULS.SendTraceTag(946614641u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output);
			}
			else if (sPFeatureDefinition.IsAdminScoped)
			{
				string output2 = SPResource.GetString("InvalidFeatureScopeForStapling", sPFeatureDefinition.Scope, sPFeatureDefinition.DisplayName, featureId);
				ULS.SendTraceTag(946155832u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output2);
			}
			else
			{
				if (sPFeatureDefinition.Scope != SPFeatureScope.Site || !site.AllowFeaturePackBasedFeatureActivation(sPFeatureDefinition))
				{
					continue;
				}
				SPFeatureCollection features = site.Features;
				SPFeature feature = features.GetFeature(featureId);
				if (feature != null)
				{
					string output3 = SPResource.GetString("FeatureAlreadyActivatedNoActionReqd", sPFeatureDefinition.DisplayName, featureId, site.Url);
					ULS.SendTraceTag(946155833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output3);
					continue;
				}
				string sProperties = item.BuildPropertyXmlFromDefinition();
				SPFeaturePropertyCollection sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
				sPFeaturePropertyCollection.BuildPropertyCollectionFromXml(sProperties);
				try
				{
					feature = features.AddInternal(sPFeatureDefinition, null, sPFeaturePropertyCollection, SPFeatureActivateFlags.Activate, force: false, fMarkOnly: false);
					_ = SPFeatureActivationContext.Current.ActivationPhase;
					_ = 1;
				}
				catch (Exception ex)
				{
					string output4 = SPResource.GetString("FailedToStapleFeature", sPFeatureDefinition.DisplayName, featureId, sTemplateName, site.Url, ex.ToString());
					ULS.SendTraceTag(946155874u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output4);
					throw;
				}
			}
		}
	}

	private static bool TemplateAllowsGlobalFeatureAssociations(SPSite site, SPWeb web, string sTemplateName)
	{
		SPWebTemplateCollection webTemplates = site.GetWebTemplates(web.Language);
		SPWebTemplate sPWebTemplate;
		try
		{
			sPWebTemplate = webTemplates[sTemplateName];
		}
		catch (ArgumentException)
		{
			return true;
		}
		return sPWebTemplate.AllowGlobalFeatureAssociations;
	}

	private static List<Dictionary<string, string>> BuildTemplateAssociationAttributePattern(string sTemplateName, bool fAllowGlobalFeatureAssociations)
	{
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("TemplateName", sTemplateName);
		list.Add(dictionary);
		if (fAllowGlobalFeatureAssociations)
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.Add("TemplateName", "GLOBAL");
			list.Add(dictionary2);
		}
		return list;
	}

	internal string BuildPropertyXmlFromDefinition()
	{
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder("<Properties>");
		XmlNode xmlDefinition = base.XmlDefinition;
		foreach (XmlNode childNode in xmlDefinition.ChildNodes)
		{
			if (childNode.Name == "Property")
			{
				XmlAttributeCollection attributes = childNode.Attributes;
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
}

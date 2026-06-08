using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

internal class SPFeatureManager : ISPFeatureManager
{
	private enum ContentTypeLoadPhase
	{
		FirstLoadAllContentTypes = 0,
		FixupInheritedContentTypes = 1,
		GenerateContentTypeXml = 2,
		First = 0,
		Last = 2
	}

	private static Dictionary<Guid, SPFeatureScope> s_deprecatedSPFeatures;

	private static Dictionary<Guid, SPFeatureScope> DeprecatedSPFeatures
	{
		get
		{
			if (s_deprecatedSPFeatures == null)
			{
				Dictionary<Guid, SPFeatureScope> dictionary = new Dictionary<Guid, SPFeatureScope>();
				List<SPXmlConfiguration> list = SPXmlConfigurationManager.InstanceCurrentVersion.SelectXmlConfigurations(SPXmlConfiguration.FeatureUpgradeXPath);
				if (list != null)
				{
					string text = SPXmlConfiguration.FeatureUpgradeXPath + "/u:";
					string xpath = text + "DeprecateSimpleFeature";
					string xpath2 = text + "DeprecateComplexFeature";
					foreach (SPXmlConfiguration item in list)
					{
						XmlNodeList xmlNodeList = item.SelectNodes(xpath, SPXmlConfiguration.XmlNamespaceManager);
						CopyFeatureXmlNodeListToDictionary(xmlNodeList, dictionary);
						XmlNodeList xmlNodeList2 = item.SelectNodes(xpath2, SPXmlConfiguration.XmlNamespaceManager);
						CopyFeatureXmlNodeListToDictionary(xmlNodeList2, dictionary);
					}
				}
				Interlocked.CompareExchange(ref s_deprecatedSPFeatures, dictionary, null);
			}
			return s_deprecatedSPFeatures;
		}
	}

	public void GetWebFeaturesAsXml(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, out string sxmlWebFeatures)
	{
		string sxml = null;
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				GetWebFeaturesAsXmlInternal(web, out sxml);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401619u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetWebFeaturesAsXml: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
		sxmlWebFeatures = sxml;
	}

	public void GetSiteFeaturesAsXml(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, out string sxmlSiteFeatures)
	{
		string sxml = null;
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			bool flag = EnsureSite(zone, databaseid, siteid, out site);
			try
			{
				GetSiteFeaturesAsXmlInternal(site, out sxml);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401620u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetSiteFeaturesAsXml: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
		sxmlSiteFeatures = sxml;
	}

	public void EnsureFeaturesActivatedAtWeb(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, string sFeatures, bool fIgnoreMissing)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				EnsureFeaturesActivatedAtWebInternal(web, sFeatures, fMarkOnly: false, fIgnoreMissing);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401621u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in EnsureFeaturesActivatedAtWeb: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					web.Close();
					site.Close();
				}
			}
		});
	}

	public void EnsureFeaturesActivatedAtSite(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, string sFeatures, bool fIgnoreMissing)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			bool flag = EnsureSite(zone, databaseid, siteid, out site);
			try
			{
				EnsureFeaturesActivatedAtSiteInternal(site, sFeatures, fMarkOnly: false, fIgnoreMissing);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401622u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in EnsureFeaturesActivatedAtSite: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	public void MarkFeaturesActivatedAtWeb(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, string sFeatures)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				EnsureFeaturesActivatedAtWebInternal(web, sFeatures, fMarkOnly: true, fIgnoreMissing: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401623u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in MarkFeaturesActivatedAtWeb: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	public void MarkFeaturesActivatedAtSite(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, string sFeatures)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			bool flag = EnsureSite(zone, databaseid, siteid, out site);
			try
			{
				EnsureFeaturesActivatedAtSiteInternal(site, sFeatures, fMarkOnly: true, fIgnoreMissing: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401624u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in MarkFeaturesActivatedAtSite: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	public void EnsureTemplateAssociatedWebFeaturesActivated(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, string sTemplateName)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				SPTemplateAssociationElement.EnsureTemplateAssociatedWebFeaturesActivated(site, web, sTemplateName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401625u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in EnsureTemplateAssociatedWebFeaturesActivated: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	public void EnsureTemplateAssociatedSiteFeaturesActivated(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, string sTemplateName)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			bool flag = EnsureSite(zone, databaseid, siteid, out site);
			try
			{
				SPTemplateAssociationElement.EnsureTemplateAssociatedSiteFeaturesActivated(site, sTemplateName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401626u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in EnsureTemplateAssociatedSiteFeaturesActivated: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	public void GetFeatureRootAndListSchemaPaths(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, Guid featid, int ltid, out string sPathToFeatureRoot, out string sPathToSchemaXml)
	{
		string sPath = null;
		string sPathToFeature = null;
		string sTemplateType = ltid.ToString(CultureInfo.InvariantCulture);
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featid, site, web);
				if (definition == null)
				{
					throw new ArgumentException(SPResource.GetString("ListTemplateFeatureNotInstalled", featid, ltid.ToString(CultureInfo.InvariantCulture)));
				}
				SPListTemplateElement featureListTemplateElement = SPElementProvider.GetFeatureListTemplateElement(featid, definition, sTemplateType, CultureInfo.InvariantCulture);
				if (definition.FeatureDefinitionScope != SPFeatureDefinitionScope.Farm)
				{
					sPathToFeature = "Features" + '\\' + definition.DirectoryName;
				}
				else
				{
					sPathToFeature = definition.RootDirectory;
				}
				if (featureListTemplateElement != null)
				{
					if (!string.IsNullOrEmpty(sPathToFeature))
					{
						sPath = sPathToFeature + "\\" + featureListTemplateElement.Name;
					}
					else
					{
						sPath = featureListTemplateElement.Name;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401627u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetFeatureRootAndListSchemaPaths: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
		sPathToFeatureRoot = sPathToFeature;
		sPathToSchemaXml = sPath;
	}

	public void GetFeatureRootDirectory(Guid featid, out string rootFolder)
	{
		GetFeatureRootDirectory(featid, 15, out rootFolder);
	}

	public void GetFeatureRootDirectory(Guid featid, int compatibilityLevel, out string rootFolder)
	{
		try
		{
			SPFarm local = SPFarm.Local;
			SPFeatureDefinitionCollection featureDefinitions = local.FeatureDefinitions;
			SPFeatureDefinition sPFeatureDefinition = featureDefinitions[featid, compatibilityLevel];
			if (sPFeatureDefinition != null)
			{
				rootFolder = sPFeatureDefinition.RootDirectory;
			}
			else
			{
				rootFolder = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1401628u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetFeatureRootDirectory: {0}", ex.ToString());
			throw;
		}
	}

	public void AssociateWorkflowWithList(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, string configXml, string configUrl)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				SPWorkflowNoCodeSupport.DoWorkflowAssociateWithList(web, configXml, configUrl, out var _);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401629u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in AssociateWorkflowWithList: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	public void OnNewList(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, Guid listid)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				web.Lists.OnNewList(listid);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401630u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in OnNewList: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	public void GetFeatureListTemplate(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, int language, Guid featid, int ltid, out string sxmlListTemplateXml)
	{
		string sxml = null;
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		CultureInfo ci;
		if (language == currentUICulture.LCID)
		{
			ci = currentUICulture;
		}
		else
		{
			ci = new CultureInfo(language);
		}
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				GetFeatureListTemplateInternal(site, web, featid, ltid, ci, out sxml);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401631u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetFeatureListTemplate: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
		sxmlListTemplateXml = sxml;
	}

	public void GetAllFeatureListTemplates(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, out string sxmlListTemplatesXml)
	{
		string sxml = null;
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), bResetContext: false, delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				GetAllFeatureListTemplatesInternal(site, web, out sxml);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401632u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetAllFeatureListTemplates: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
		sxmlListTemplatesXml = sxml;
	}

	internal SPFeatureDefinition GetFeatureDefinition(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webId, Guid guidFeatureDefinitionId)
	{
		SPFeatureDefinition featdef = null;
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webId, out site, out web);
			try
			{
				featdef = SPFeatureDefinition.GetDefinition(guidFeatureDefinitionId, site, web);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401633u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetFeatureDefinition: {0}", ex.ToString());
				throw;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
		return featdef;
	}

	public ISPEnableModuleCallback GetFeatureModuleCallback(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webId, Guid guidFeatureDefinitionId)
	{
		ISPEnableModuleCallback result = null;
		SPFeatureDefinition featureDefinition = GetFeatureDefinition(ref userToken, ref tranLockerId, nZone, databaseid, siteid, webId, guidFeatureDefinitionId);
		if (featureDefinition != null)
		{
			result = featureDefinition.SPFeatureDefinitionContext.GetEnableModuleCallback(featureDefinition);
		}
		return result;
	}

	public string GetFeatureSolutionInfo(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webId, Guid guidFeatureDefinitionId)
	{
		string result = null;
		SPFeatureDefinition featureDefinition = GetFeatureDefinition(ref userToken, ref tranLockerId, nZone, databaseid, siteid, webId, guidFeatureDefinitionId);
		if (featureDefinition != null)
		{
			result = featureDefinition.SPFeatureDefinitionContext.SolutionSignature;
		}
		return result;
	}

	public void GetAllContentTypeElementsForCaching(uint lcidElements, out string sContentTypesXml, out bool farmJoined)
	{
		GetAllContentTypeElementsForCaching(lcidElements, 15, out sContentTypesXml, out farmJoined);
	}

	public void GetAllContentTypeElementsForCaching(uint lcidElements, int compatibilityLevel, out string sContentTypesXml, out bool farmJoined)
	{
		bool flag = false;
		string text = null;
		flag = SPFarm.Joined;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
		List<SPFeatureDefinition> featureDefinitionsByVersion = SPFarm.Local.GetFeatureDefinitionsByVersion(compatibilityLevel);
		foreach (SPFeatureDefinition item in featureDefinitionsByVersion)
		{
			list.Add(item);
		}
		CultureInfo cultureInfo = null;
		cultureInfo = ((lcidElements != 0) ? new CultureInfo((int)lcidElements, useUserOverride: false) : CultureInfo.InvariantCulture);
		List<SPContentTypeElement> list2 = availableProvider.QueryForSortedElements<SPContentTypeElement>(null, list, null, cultureInfo, -1);
		Dictionary<string, XmlDocument> dictionary = new Dictionary<string, XmlDocument>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, Guid> dictionary2 = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
		StringBuilder stringBuilder = new StringBuilder("<Elements>");
		for (ContentTypeLoadPhase contentTypeLoadPhase = ContentTypeLoadPhase.FirstLoadAllContentTypes; contentTypeLoadPhase <= ContentTypeLoadPhase.GenerateContentTypeXml; contentTypeLoadPhase++)
		{
			dictionary2.Clear();
			foreach (SPContentTypeElement item2 in list2)
			{
				if (item2.IsOverwriteFlagSet)
				{
					continue;
				}
				string text2 = null;
				XmlDocument xmlDocument;
				switch (contentTypeLoadPhase)
				{
				case ContentTypeLoadPhase.FixupInheritedContentTypes:
					if (!item2.IsInheritsFlagSet)
					{
						break;
					}
					text2 = StrXmlDefinitionFromInheritingCTElem(item2, dictionary);
					goto IL_0120;
				case ContentTypeLoadPhase.FirstLoadAllContentTypes:
					text2 = item2.XmlDefinition.OuterXml;
					goto IL_0120;
				case ContentTypeLoadPhase.GenerateContentTypeXml:
					{
						if (dictionary2.ContainsKey(item2.ID))
						{
							ULS.SendTraceTag(1704028u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Duplicate content type definition detected for content type {0}, skipping.", item2.ID);
							break;
						}
						text2 = dictionary[item2.ID].OuterXml;
						text2 = StrFixNamespace(text2, item2);
						stringBuilder.Append(text2);
						dictionary2[item2.ID] = item2.FeatureDefinition.FeatureId;
						break;
					}
					IL_0120:
					xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					if (contentTypeLoadPhase == ContentTypeLoadPhase.FixupInheritedContentTypes && dictionary2.ContainsKey(item2.ID) && dictionary[item2.ID].OuterXml != xmlDocument.OuterXml)
					{
						ULS.SendTraceTag(1704027u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Duplicate content type definition with inconsistent schema detected for content type {0}.\nOld XML for feature {1}: {2}\nNew XML for feature {3}: {4}", item2.ID, dictionary2[item2.ID], dictionary[item2.ID].OuterXml, item2.FeatureDefinition.FeatureId, xmlDocument.OuterXml);
					}
					dictionary[item2.ID] = xmlDocument;
					dictionary2[item2.ID] = item2.FeatureDefinition.FeatureId;
					break;
				}
			}
		}
		stringBuilder.Append("</Elements>");
		text = stringBuilder.ToString();
		farmJoined = flag;
		sContentTypesXml = text;
	}

	private string StrXmlDefinitionFromInheritingCTElem(SPContentTypeElement ctelem, Dictionary<string, XmlDocument> ht)
	{
		if (!ht.TryGetValue(new SPContentTypeId(ctelem.ID).Parent.ToString(), out var value))
		{
			return ctelem.XmlDefinition.OuterXml;
		}
		XmlNode firstChild = value.FirstChild;
		XmlNode trimmedContentTypeOrFieldElementXmlDefinition = SPContentTypeElement.GetTrimmedContentTypeOrFieldElementXmlDefinition(ctelem.XmlDefinition, isContentTypeElelement: true);
		XmlDocument ownerDocument = trimmedContentTypeOrFieldElementXmlDefinition.OwnerDocument;
		foreach (XmlNode childNode in firstChild.ChildNodes)
		{
			XmlNode xmlNode2 = trimmedContentTypeOrFieldElementXmlDefinition.SelectSingleNode("descendant::" + childNode.Name);
			if (xmlNode2 == null)
			{
				XmlNode newChild = ownerDocument.ImportNode(childNode, deep: true);
				trimmedContentTypeOrFieldElementXmlDefinition.AppendChild(newChild);
			}
			else
			{
				if (!(childNode.Name == "FieldRefs"))
				{
					continue;
				}
				XmlNodeList childNodes = childNode.ChildNodes;
				for (int num = childNodes.Count - 1; num >= 0; num--)
				{
					if (childNodes[num].NodeType != XmlNodeType.Comment && !FMatchingChildNodeExists(xmlNode2, childNodes[num]))
					{
						XmlNode newChild2 = ownerDocument.ImportNode(childNodes[num], deep: true);
						xmlNode2.PrependChild(newChild2);
					}
				}
			}
		}
		return trimmedContentTypeOrFieldElementXmlDefinition.OuterXml;
	}

	private static string StrFixNamespace(string sxmlDefinition, SPContentTypeElement ctelem)
	{
		string oldValue = "xmlns=\"http://schemas.microsoft.com/sharepoint/\"";
		Guid id = ctelem.FeatureDefinition.Id;
		string newValue = null;
		if (!(ctelem.XmlDefinition is XmlElement xmlElement) || !xmlElement.HasAttribute("FeatureId"))
		{
			newValue = "FeatureId=\"" + id.ToString("B") + "\"";
		}
		return sxmlDefinition.Replace(oldValue, newValue);
	}

	private static bool FMatchingChildNodeExists(XmlNode xn, XmlNode xnSub)
	{
		foreach (XmlNode childNode in xn.ChildNodes)
		{
			if (childNode.NodeType == xnSub.NodeType && childNode.Name == xnSub.Name && (childNode.Attributes["Name"] == xnSub.Attributes["Name"] || childNode.Attributes["ID"] == xnSub.Attributes["ID"]))
			{
				return true;
			}
		}
		return false;
	}

	public void GetAllFieldElementsForCaching(uint lcidFields, out string sFieldsXml)
	{
		GetAllFieldElementsForCaching(lcidFields, 15, out sFieldsXml);
	}

	public void GetAllFieldElementsForCaching(uint lcidFields, int compatibilityLevel, out string sFieldsXml)
	{
		string text = null;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
		List<SPFeatureDefinition> featureDefinitionsByVersion = SPFarm.Local.GetFeatureDefinitionsByVersion(compatibilityLevel);
		foreach (SPFeatureDefinition item in featureDefinitionsByVersion)
		{
			list.Add(item);
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		List<SPFieldElement> list2 = availableProvider.QueryForElements<SPFieldElement>(null, list, null, invariantCulture, -1);
		StringBuilder stringBuilder = new StringBuilder("<Elements>");
		foreach (SPFieldElement item2 in list2)
		{
			if (!item2.IsOverwriteFlagSet)
			{
				string outerXml = item2.XmlDefinition.OuterXml;
				string oldValue = "xmlns=\"http://schemas.microsoft.com/sharepoint/\"";
				outerXml = outerXml.Replace(oldValue, null);
				stringBuilder.Append(outerXml);
			}
		}
		stringBuilder.Append("</Elements>");
		text = stringBuilder.ToString();
		sFieldsXml = text;
	}

	public void EnsureTeamCollabFeatureOnWeb(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				EnsureTeamCollabFeatureOnWebInternal(web);
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	private static void GetWebFeaturesAsXmlInternal(SPWeb web, out string sxmlWebFeatures)
	{
		StringBuilder sbxml = new StringBuilder();
		foreach (SPFeature item in (IEnumerable<SPFeature>)web.Features)
		{
			item.SerializeAsXml(ref sbxml);
			sbxml.Append('\n');
		}
		sxmlWebFeatures = sbxml.ToString();
	}

	private static void GetSiteFeaturesAsXmlInternal(SPSite site, out string sxmlSiteFeatures)
	{
		StringBuilder sbxml = new StringBuilder();
		foreach (SPFeature item in (IEnumerable<SPFeature>)site.Features)
		{
			item.SerializeAsXml(ref sbxml);
			sbxml.Append('\n');
		}
		sxmlSiteFeatures = sbxml.ToString();
	}

	private void EnsureFeaturesActivatedAtWebInternal(SPWeb web, string sFeatures, bool fMarkOnly, bool fIgnoreMissing)
	{
		ULS.SendTraceTag(1681339754u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ensuring features activated at web '{0}': '{1}'", web.Url, sFeatures);
		EnsureFeaturesActivatedCore(null, web, sFeatures, fMarkOnly, fIgnoreMissing);
	}

	private void EnsureFeaturesActivatedAtSiteInternal(SPSite site, string sFeatures, bool fMarkOnly, bool fIgnoreMissing)
	{
		ULS.SendTraceTag(1681339755u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ensuring features activated at site '{0}': '{1}'", site.Url, sFeatures);
		EnsureFeaturesActivatedCore(site, null, sFeatures, fMarkOnly, fIgnoreMissing);
	}

	private static void EnsureFeaturesActivatedCore(SPSite site, SPWeb web, string sFeatures, bool fMarkOnly, bool fIgnoreMissing)
	{
		if (string.IsNullOrEmpty(sFeatures))
		{
			return;
		}
		if ((site == null && web == null) || (site != null && web != null))
		{
			throw new ArgumentException();
		}
		if (web != null)
		{
			site = web.Site;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(sFeatures)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		SPFeatureCollection sPFeatureCollection = ((web != null) ? web.Features : site.Features);
		SPFeatureDefinitionCollection sPFeatureDefinitionCollection = null;
		bool flag = false;
		int compatibilityLevel = site.CompatibilityLevel;
		if (null != SPFarm.Local)
		{
			sPFeatureDefinitionCollection = SPFarm.Local.FeatureDefinitions;
		}
		sPFeatureCollection.BatchActivator = new SPFeatureBatchActivator(site, web, (web != null) ? SPFeatureScope.Web : SPFeatureScope.Site);
		foreach (XmlNode item in documentElement)
		{
			Guid guid = new Guid(SPGlobal.GetNamedStringItem(item, "ID"));
			if (IsDeprecatedSPFeature(guid))
			{
				ULS.SendTraceTag(2885330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Ignoring deprecated SharePoint feature. Id={0}", guid);
				continue;
			}
			string namedStringItem = SPGlobal.GetNamedStringItem(item, "Name");
			string namedStringItem2 = SPGlobal.GetNamedStringItem(item, "Version");
			Version version = null;
			if (string.IsNullOrEmpty(namedStringItem2) && sPFeatureDefinitionCollection != null)
			{
				try
				{
					SPFeatureDefinition sPFeatureDefinition = sPFeatureDefinitionCollection[guid, compatibilityLevel];
					version = sPFeatureDefinition.Version;
				}
				catch
				{
				}
			}
			if (null == version)
			{
				version = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(namedStringItem2);
			}
			string namedStringItem3 = SPGlobal.GetNamedStringItem(item, "SourceVersion");
			flag = !string.IsNullOrEmpty(namedStringItem3);
			SPFeaturePropertyCollection sPFeaturePropertyCollection = null;
			if (item["Properties"] != null)
			{
				sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
				sPFeaturePropertyCollection.BuildPropertyCollectionFromXmlNode(item["Properties"]);
			}
			SPFeature feature = sPFeatureCollection.GetFeature(guid);
			if (feature != null)
			{
				string text = SPResource.GetString("FeatureAlreadyActivatedNoActionReqd", feature.Definition.DisplayName, feature.DefinitionId, site.Url);
				ULS.SendTraceTag(943221605u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", text);
			}
			else
			{
				SPFeatureDefinitionScope featdefScope = SPFeatureDefinition.DetermineFeatureDefinitionScopeToActivateFeature(guid, site, web, compatibilityLevel);
				feature = sPFeatureCollection.AddInternalWithName(guid, compatibilityLevel, namedStringItem, version, sPFeaturePropertyCollection, SPFeatureActivateFlags.Activate, force: false, fMarkOnly || flag, fIgnoreMissing, featdefScope);
			}
			_ = SPFeatureActivationContext.Current.ActivationPhase;
			_ = 1;
		}
		sPFeatureCollection.BatchActivator.CommitToDatabase(fForce: false);
	}

	private static void GetFeatureListTemplateInternal(SPSite site, SPWeb web, Guid featid, int ltid, CultureInfo ciElements, out string sxmlListTemplateXml)
	{
		string text = null;
		string sTemplateType = ltid.ToString(CultureInfo.InvariantCulture);
		SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featid, site, web);
		SPListTemplateElement featureListTemplateElement = SPElementProvider.GetFeatureListTemplateElement(featid, definition, sTemplateType, ciElements);
		if (featureListTemplateElement != null)
		{
			text = featureListTemplateElement.XmlDefinition.OuterXml;
		}
		sxmlListTemplateXml = text;
	}

	private static void GetAllFeatureListTemplatesInternal(SPSite site, SPWeb web, out string sxmlListTemplatesXml)
	{
		string text = null;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPFeatureDefinition> lstfeatid = new List<SPFeatureDefinition>();
		SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Features, typeof(SPListTemplateElement), querySiteFeatures: true, ref lstfeatid);
		SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, site.CompatibilityLevel, site.Features, typeof(SPListTemplateElement), querySiteFeatures: true, ref lstfeatid);
		List<SPListTemplateElement> list = availableProvider.QueryForSortedElements<SPListTemplateElement>(null, lstfeatid, null, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<ListTemplates>\n");
		foreach (SPListTemplateElement item in list)
		{
			XmlNode xmlNode = item.XmlDefinition.Clone();
			XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("FeatureId");
			xmlAttribute.Value = item.FeatureDefinition.Id.ToString("N");
			xmlNode.Attributes.Append(xmlAttribute);
			stringBuilder.Append(xmlNode.OuterXml);
			stringBuilder.Append("\n");
		}
		stringBuilder.Append("</ListTemplates>\n");
		text = stringBuilder.ToString();
		sxmlListTemplatesXml = text;
	}

	private static void EnsureTeamCollabFeatureOnWebInternal(SPWeb web)
	{
		int compatibilityLevel = 15;
		if (web != null && web.Site != null)
		{
			compatibilityLevel = web.Site.CompatibilityLevel;
		}
		SPFeatureCollection features = web.Features;
		SPFeature feature = features.GetFeature(SPFeatureDefinition.ms_featidTeamCollab);
		if (feature == null)
		{
			feature = features.AddInternal(SPFeatureDefinition.ms_featidTeamCollab, compatibilityLevel, null, null, SPFeatureActivateFlags.Activate, force: false, fMarkOnly: false, SPFeatureDefinitionScope.Farm);
		}
	}

	internal static bool IsDeprecatedSPFeature(Guid featureId)
	{
		return DeprecatedSPFeatures.ContainsKey(featureId);
	}

	private static void CopyFeatureXmlNodeListToDictionary(XmlNodeList xmlNodeList, Dictionary<Guid, SPFeatureScope> features)
	{
		if (xmlNodeList == null || xmlNodeList.Count <= 0)
		{
			return;
		}
		foreach (XmlNode xmlNode in xmlNodeList)
		{
			Guid key = new Guid(xmlNode.Attributes["Id"].Value);
			if (!Enum.TryParse<SPFeatureScope>(xmlNode.Attributes["Scope"].Value, out var result))
			{
				result = SPFeatureScope.ScopeInvalid;
			}
			if (!features.ContainsKey(key))
			{
				features.Add(key, result);
			}
		}
	}

	internal static bool EnsureSiteAndWeb(SPUrlZone zone, Guid databaseid, Guid siteid, Guid webid, out SPSite site, out SPWeb web)
	{
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		bool flag = false;
		SPRequestContext current = SPRequestContext.Current;
		if (current != null)
		{
			sPSite = current.FindSiteInOpenedSites(siteid);
		}
		if (sPSite == null)
		{
			Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
			SPContentDatabase sPContentDatabase = null;
			if (hashtable != null)
			{
				sPContentDatabase = (SPContentDatabase)hashtable[databaseid];
			}
			if (sPContentDatabase != null && !sPContentDatabase.IsAttachedToFarm)
			{
				string strSiteName = SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(sPContentDatabase, siteid);
				sPSite = sPContentDatabase.Sites[strSiteName];
			}
			else
			{
				sPSite = new SPSite(siteid, SPFarm.Local, zone);
			}
			flag = true;
			sPSite.AdministratorOperationMode = true;
		}
		else
		{
			flag = false;
		}
		sPWeb = sPSite.FindWebInOpenedWebs(webid);
		if (sPWeb == null)
		{
			sPWeb = sPSite.OpenWeb(webid, 512);
		}
		site = sPSite;
		web = sPWeb;
		return flag;
	}

	private static bool EnsureSite(SPUrlZone zone, Guid databaseid, Guid siteid, out SPSite site)
	{
		SPSite sPSite = null;
		bool flag = false;
		SPRequestContext current = SPRequestContext.Current;
		if (current != null)
		{
			sPSite = current.FindSiteInOpenedSites(siteid);
		}
		if (sPSite == null)
		{
			Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
			SPContentDatabase sPContentDatabase = null;
			if (hashtable != null)
			{
				sPContentDatabase = (SPContentDatabase)hashtable[databaseid];
			}
			if (sPContentDatabase != null && !sPContentDatabase.IsAttachedToFarm)
			{
				string strSiteName = SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(sPContentDatabase, siteid);
				sPSite = sPContentDatabase.Sites[strSiteName];
			}
			else
			{
				sPSite = new SPSite(siteid, SPFarm.Local, zone);
			}
			flag = true;
			sPSite.AdministratorOperationMode = true;
		}
		else
		{
			flag = false;
		}
		site = sPSite;
		return flag;
	}
}

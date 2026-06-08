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

namespace Microsoft.SharePoint
{
	// Token: 0x020013DE RID: 5086
	internal class SPFeatureManager : ISPFeatureManager
	{
		// Token: 0x0600CB1E RID: 51998 RVA: 0x0051537C File Offset: 0x0051357C
		public void GetWebFeaturesAsXml(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, out string sxmlWebFeatures)
		{
			string sxml = null;
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPFeatureManager.GetWebFeaturesAsXmlInternal(spweb, out sxml);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401619U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetWebFeaturesAsXml: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
			sxmlWebFeatures = sxml;
		}

		// Token: 0x0600CB1F RID: 51999 RVA: 0x0051547C File Offset: 0x0051367C
		public void GetSiteFeaturesAsXml(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, out string sxmlSiteFeatures)
		{
			string sxml = null;
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				bool flag = SPFeatureManager.EnsureSite(nZone2, databaseid, siteid, out spsite);
				try
				{
					SPFeatureManager.GetSiteFeaturesAsXmlInternal(spsite, out sxml);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401620U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetSiteFeaturesAsXml: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
			sxmlSiteFeatures = sxml;
		}

		// Token: 0x0600CB20 RID: 52000 RVA: 0x00515594 File Offset: 0x00513794
		public void EnsureFeaturesActivatedAtWeb(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, string sFeatures, bool fIgnoreMissing)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					this.EnsureFeaturesActivatedAtWebInternal(spweb, sFeatures, false, fIgnoreMissing);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401621U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in EnsureFeaturesActivatedAtWeb: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spweb.Close();
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB21 RID: 52001 RVA: 0x005156A4 File Offset: 0x005138A4
		public void EnsureFeaturesActivatedAtSite(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, string sFeatures, bool fIgnoreMissing)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				bool flag = SPFeatureManager.EnsureSite(nZone2, databaseid, siteid, out spsite);
				try
				{
					this.EnsureFeaturesActivatedAtSiteInternal(spsite, sFeatures, false, fIgnoreMissing);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401622U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in EnsureFeaturesActivatedAtSite: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB22 RID: 52002 RVA: 0x005157B4 File Offset: 0x005139B4
		public void MarkFeaturesActivatedAtWeb(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, string sFeatures)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					this.EnsureFeaturesActivatedAtWebInternal(spweb, sFeatures, true, false);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401623U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in MarkFeaturesActivatedAtWeb: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB23 RID: 52003 RVA: 0x005158B8 File Offset: 0x00513AB8
		public void MarkFeaturesActivatedAtSite(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, string sFeatures)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				bool flag = SPFeatureManager.EnsureSite(nZone2, databaseid, siteid, out spsite);
				try
				{
					this.EnsureFeaturesActivatedAtSiteInternal(spsite, sFeatures, true, false);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401624U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in MarkFeaturesActivatedAtSite: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB24 RID: 52004 RVA: 0x005159B8 File Offset: 0x00513BB8
		public void EnsureTemplateAssociatedWebFeaturesActivated(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, string sTemplateName)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPTemplateAssociationElement.EnsureTemplateAssociatedWebFeaturesActivated(spsite, spweb, sTemplateName);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401625U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in EnsureTemplateAssociatedWebFeaturesActivated: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB25 RID: 52005 RVA: 0x00515AB0 File Offset: 0x00513CB0
		public void EnsureTemplateAssociatedSiteFeaturesActivated(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, string sTemplateName)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				bool flag = SPFeatureManager.EnsureSite(nZone2, databaseid, siteid, out spsite);
				try
				{
					SPTemplateAssociationElement.EnsureTemplateAssociatedSiteFeaturesActivated(spsite, sTemplateName);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401626U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in EnsureTemplateAssociatedSiteFeaturesActivated: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB26 RID: 52006 RVA: 0x00515C9C File Offset: 0x00513E9C
		public void GetFeatureRootAndListSchemaPaths(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, Guid featid, int ltid, out string sPathToFeatureRoot, out string sPathToSchemaXml)
		{
			string sPath = null;
			string sPathToFeature = null;
			string sTemplateType = ltid.ToString(CultureInfo.InvariantCulture);
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featid, spsite, spweb);
					if (definition == null)
					{
						throw new ArgumentException(SPResource.GetString("ListTemplateFeatureNotInstalled", new object[]
						{
							featid,
							ltid.ToString(CultureInfo.InvariantCulture)
						}));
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
					ULS.SendTraceTag(1401627U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetFeatureRootAndListSchemaPaths: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
			sPathToFeatureRoot = sPathToFeature;
			sPathToSchemaXml = sPath;
		}

		// Token: 0x0600CB27 RID: 52007 RVA: 0x00515D37 File Offset: 0x00513F37
		public void GetFeatureRootDirectory(Guid featid, out string rootFolder)
		{
			this.GetFeatureRootDirectory(featid, 15, out rootFolder);
		}

		// Token: 0x0600CB28 RID: 52008 RVA: 0x00515D44 File Offset: 0x00513F44
		public void GetFeatureRootDirectory(Guid featid, int compatibilityLevel, out string rootFolder)
		{
			try
			{
				SPFarm local = SPFarm.Local;
				SPFeatureDefinitionCollection featureDefinitions = local.FeatureDefinitions;
				SPFeatureDefinition spfeatureDefinition = featureDefinitions[featid, compatibilityLevel];
				if (spfeatureDefinition != null)
				{
					rootFolder = spfeatureDefinition.RootDirectory;
				}
				else
				{
					rootFolder = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401628U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetFeatureRootDirectory: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x0600CB29 RID: 52009 RVA: 0x00515E68 File Offset: 0x00514068
		public void AssociateWorkflowWithList(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, string configXml, string configUrl)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPWorkflowAssociation spworkflowAssociation;
					SPWorkflowNoCodeSupport.DoWorkflowAssociateWithList(spweb, configXml, configUrl, out spworkflowAssociation);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401629U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in AssociateWorkflowWithList: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB2A RID: 52010 RVA: 0x00515F78 File Offset: 0x00514178
		public void OnNewList(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, Guid listid)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					spweb.Lists.OnNewList(listid);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401630U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in OnNewList: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB2B RID: 52011 RVA: 0x00516090 File Offset: 0x00514290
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
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPFeatureManager.GetFeatureListTemplateInternal(spsite, spweb, featid, ltid, ci, out sxml);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401631U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetFeatureListTemplate: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
			sxmlListTemplateXml = sxml;
		}

		// Token: 0x0600CB2C RID: 52012 RVA: 0x005161D4 File Offset: 0x005143D4
		public void GetAllFeatureListTemplates(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, out string sxmlListTemplatesXml)
		{
			string sxml = null;
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), false, delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPFeatureManager.GetAllFeatureListTemplatesInternal(spsite, spweb, out sxml);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401632U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetAllFeatureListTemplates: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
			sxmlListTemplatesXml = sxml;
		}

		// Token: 0x0600CB2D RID: 52013 RVA: 0x005162E8 File Offset: 0x005144E8
		internal SPFeatureDefinition GetFeatureDefinition(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webId, Guid guidFeatureDefinitionId)
		{
			SPFeatureDefinition featdef = null;
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webId, out spsite, out spweb);
				try
				{
					featdef = SPFeatureDefinition.GetDefinition(guidFeatureDefinitionId, spsite, spweb);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1401633U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in GetFeatureDefinition: {0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
			return featdef;
		}

		// Token: 0x0600CB2E RID: 52014 RVA: 0x00516354 File Offset: 0x00514554
		public ISPEnableModuleCallback GetFeatureModuleCallback(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webId, Guid guidFeatureDefinitionId)
		{
			ISPEnableModuleCallback ispenableModuleCallback = null;
			SPFeatureDefinition featureDefinition = this.GetFeatureDefinition(ref userToken, ref tranLockerId, nZone, databaseid, siteid, webId, guidFeatureDefinitionId);
			if (featureDefinition != null)
			{
				ispenableModuleCallback = featureDefinition.SPFeatureDefinitionContext.GetEnableModuleCallback(featureDefinition);
			}
			return ispenableModuleCallback;
		}

		// Token: 0x0600CB2F RID: 52015 RVA: 0x0051638C File Offset: 0x0051458C
		public string GetFeatureSolutionInfo(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webId, Guid guidFeatureDefinitionId)
		{
			string text = null;
			SPFeatureDefinition featureDefinition = this.GetFeatureDefinition(ref userToken, ref tranLockerId, nZone, databaseid, siteid, webId, guidFeatureDefinitionId);
			if (featureDefinition != null)
			{
				text = featureDefinition.SPFeatureDefinitionContext.SolutionSignature;
			}
			return text;
		}

		// Token: 0x0600CB30 RID: 52016 RVA: 0x005163C3 File Offset: 0x005145C3
		public void GetAllContentTypeElementsForCaching(uint lcidElements, out string sContentTypesXml, out bool farmJoined)
		{
			this.GetAllContentTypeElementsForCaching(lcidElements, 15, out sContentTypesXml, out farmJoined);
		}

		// Token: 0x0600CB31 RID: 52017 RVA: 0x005163D0 File Offset: 0x005145D0
		public void GetAllContentTypeElementsForCaching(uint lcidElements, int compatibilityLevel, out string sContentTypesXml, out bool farmJoined)
		{
			bool flag = false;
			flag = SPFarm.Joined;
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			List<SPFeatureDefinition> featureDefinitionsByVersion = SPFarm.Local.GetFeatureDefinitionsByVersion(compatibilityLevel);
			foreach (SPFeatureDefinition spfeatureDefinition in featureDefinitionsByVersion)
			{
				list.Add(spfeatureDefinition);
			}
			CultureInfo cultureInfo;
			if (lcidElements == 0U)
			{
				cultureInfo = CultureInfo.InvariantCulture;
			}
			else
			{
				cultureInfo = new CultureInfo((int)lcidElements, false);
			}
			List<SPContentTypeElement> list2 = availableProvider.QueryForSortedElements<SPContentTypeElement>(null, list, null, cultureInfo, -1);
			Dictionary<string, XmlDocument> dictionary = new Dictionary<string, XmlDocument>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, Guid> dictionary2 = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
			StringBuilder stringBuilder = new StringBuilder("<Elements>");
			for (SPFeatureManager.ContentTypeLoadPhase contentTypeLoadPhase = SPFeatureManager.ContentTypeLoadPhase.FirstLoadAllContentTypes; contentTypeLoadPhase <= SPFeatureManager.ContentTypeLoadPhase.GenerateContentTypeXml; contentTypeLoadPhase++)
			{
				dictionary2.Clear();
				foreach (SPContentTypeElement spcontentTypeElement in list2)
				{
					if (!spcontentTypeElement.IsOverwriteFlagSet)
					{
						switch (contentTypeLoadPhase)
						{
						case SPFeatureManager.ContentTypeLoadPhase.FirstLoadAllContentTypes:
						case SPFeatureManager.ContentTypeLoadPhase.FixupInheritedContentTypes:
						{
							string text;
							if (contentTypeLoadPhase == SPFeatureManager.ContentTypeLoadPhase.FixupInheritedContentTypes)
							{
								if (!spcontentTypeElement.IsInheritsFlagSet)
								{
									break;
								}
								text = this.StrXmlDefinitionFromInheritingCTElem(spcontentTypeElement, dictionary);
							}
							else
							{
								text = spcontentTypeElement.XmlDefinition.OuterXml;
							}
							XmlDocument xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							if (contentTypeLoadPhase == SPFeatureManager.ContentTypeLoadPhase.FixupInheritedContentTypes && dictionary2.ContainsKey(spcontentTypeElement.ID) && dictionary[spcontentTypeElement.ID].OuterXml != xmlDocument.OuterXml)
							{
								ULS.SendTraceTag(1704027U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Duplicate content type definition with inconsistent schema detected for content type {0}.\nOld XML for feature {1}: {2}\nNew XML for feature {3}: {4}", new object[]
								{
									spcontentTypeElement.ID,
									dictionary2[spcontentTypeElement.ID],
									dictionary[spcontentTypeElement.ID].OuterXml,
									spcontentTypeElement.FeatureDefinition.FeatureId,
									xmlDocument.OuterXml
								});
							}
							dictionary[spcontentTypeElement.ID] = xmlDocument;
							dictionary2[spcontentTypeElement.ID] = spcontentTypeElement.FeatureDefinition.FeatureId;
							break;
						}
						case SPFeatureManager.ContentTypeLoadPhase.GenerateContentTypeXml:
							if (dictionary2.ContainsKey(spcontentTypeElement.ID))
							{
								ULS.SendTraceTag(1704028U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Duplicate content type definition detected for content type {0}, skipping.", new object[] { spcontentTypeElement.ID });
							}
							else
							{
								string text = dictionary[spcontentTypeElement.ID].OuterXml;
								text = SPFeatureManager.StrFixNamespace(text, spcontentTypeElement);
								stringBuilder.Append(text);
								dictionary2[spcontentTypeElement.ID] = spcontentTypeElement.FeatureDefinition.FeatureId;
							}
							break;
						}
					}
				}
			}
			stringBuilder.Append("</Elements>");
			string text2 = stringBuilder.ToString();
			farmJoined = flag;
			sContentTypesXml = text2;
		}

		// Token: 0x0600CB32 RID: 52018 RVA: 0x00516728 File Offset: 0x00514928
		private string StrXmlDefinitionFromInheritingCTElem(SPContentTypeElement ctelem, Dictionary<string, XmlDocument> ht)
		{
			SPContentTypeId spcontentTypeId = new SPContentTypeId(ctelem.ID);
			XmlDocument xmlDocument;
			if (!ht.TryGetValue(spcontentTypeId.Parent.ToString(), out xmlDocument))
			{
				return ctelem.XmlDefinition.OuterXml;
			}
			XmlNode firstChild = xmlDocument.FirstChild;
			XmlNode trimmedContentTypeOrFieldElementXmlDefinition = SPContentTypeElement.GetTrimmedContentTypeOrFieldElementXmlDefinition(ctelem.XmlDefinition, true);
			XmlDocument ownerDocument = trimmedContentTypeOrFieldElementXmlDefinition.OwnerDocument;
			foreach (object obj in firstChild.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNode xmlNode2 = trimmedContentTypeOrFieldElementXmlDefinition.SelectSingleNode("descendant::" + xmlNode.Name);
				if (xmlNode2 == null)
				{
					XmlNode xmlNode3 = ownerDocument.ImportNode(xmlNode, true);
					trimmedContentTypeOrFieldElementXmlDefinition.AppendChild(xmlNode3);
				}
				else if (xmlNode.Name == "FieldRefs")
				{
					XmlNodeList childNodes = xmlNode.ChildNodes;
					for (int i = childNodes.Count - 1; i >= 0; i--)
					{
						if (childNodes[i].NodeType != XmlNodeType.Comment && !SPFeatureManager.FMatchingChildNodeExists(xmlNode2, childNodes[i]))
						{
							XmlNode xmlNode4 = ownerDocument.ImportNode(childNodes[i], true);
							xmlNode2.PrependChild(xmlNode4);
						}
					}
				}
			}
			return trimmedContentTypeOrFieldElementXmlDefinition.OuterXml;
		}

		// Token: 0x0600CB33 RID: 52019 RVA: 0x00516890 File Offset: 0x00514A90
		private static string StrFixNamespace(string sxmlDefinition, SPContentTypeElement ctelem)
		{
			string text = "xmlns=\"http://schemas.microsoft.com/sharepoint/\"";
			Guid id = ctelem.FeatureDefinition.Id;
			string text2 = null;
			XmlElement xmlElement = ctelem.XmlDefinition as XmlElement;
			if (xmlElement == null || !xmlElement.HasAttribute("FeatureId"))
			{
				text2 = "FeatureId=\"" + id.ToString("B") + "\"";
			}
			return sxmlDefinition.Replace(text, text2);
		}

		// Token: 0x0600CB34 RID: 52020 RVA: 0x005168F4 File Offset: 0x00514AF4
		private static bool FMatchingChildNodeExists(XmlNode xn, XmlNode xnSub)
		{
			foreach (object obj in xn.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == xnSub.NodeType && xmlNode.Name == xnSub.Name && (xmlNode.Attributes["Name"] == xnSub.Attributes["Name"] || xmlNode.Attributes["ID"] == xnSub.Attributes["ID"]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600CB35 RID: 52021 RVA: 0x005169B4 File Offset: 0x00514BB4
		public void GetAllFieldElementsForCaching(uint lcidFields, out string sFieldsXml)
		{
			this.GetAllFieldElementsForCaching(lcidFields, 15, out sFieldsXml);
		}

		// Token: 0x0600CB36 RID: 52022 RVA: 0x005169C0 File Offset: 0x00514BC0
		public void GetAllFieldElementsForCaching(uint lcidFields, int compatibilityLevel, out string sFieldsXml)
		{
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			List<SPFeatureDefinition> featureDefinitionsByVersion = SPFarm.Local.GetFeatureDefinitionsByVersion(compatibilityLevel);
			foreach (SPFeatureDefinition spfeatureDefinition in featureDefinitionsByVersion)
			{
				list.Add(spfeatureDefinition);
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			List<SPFieldElement> list2 = availableProvider.QueryForElements<SPFieldElement>(null, list, null, invariantCulture, -1);
			StringBuilder stringBuilder = new StringBuilder("<Elements>");
			foreach (SPFieldElement spfieldElement in list2)
			{
				if (!spfieldElement.IsOverwriteFlagSet)
				{
					string text = spfieldElement.XmlDefinition.OuterXml;
					string text2 = "xmlns=\"http://schemas.microsoft.com/sharepoint/\"";
					text = text.Replace(text2, null);
					stringBuilder.Append(text);
				}
			}
			stringBuilder.Append("</Elements>");
			string text3 = stringBuilder.ToString();
			sFieldsXml = text3;
		}

		// Token: 0x0600CB37 RID: 52023 RVA: 0x00516B34 File Offset: 0x00514D34
		public void EnsureTeamCollabFeatureOnWeb(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPFeatureManager.EnsureTeamCollabFeatureOnWebInternal(spweb);
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600CB38 RID: 52024 RVA: 0x00516B8C File Offset: 0x00514D8C
		private static void GetWebFeaturesAsXmlInternal(SPWeb web, out string sxmlWebFeatures)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)web.Features))
			{
				spfeature.SerializeAsXml(ref stringBuilder);
				stringBuilder.Append('\n');
			}
			sxmlWebFeatures = stringBuilder.ToString();
		}

		// Token: 0x0600CB39 RID: 52025 RVA: 0x00516BF4 File Offset: 0x00514DF4
		private static void GetSiteFeaturesAsXmlInternal(SPSite site, out string sxmlSiteFeatures)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)site.Features))
			{
				spfeature.SerializeAsXml(ref stringBuilder);
				stringBuilder.Append('\n');
			}
			sxmlSiteFeatures = stringBuilder.ToString();
		}

		// Token: 0x0600CB3A RID: 52026 RVA: 0x00516C5C File Offset: 0x00514E5C
		private void EnsureFeaturesActivatedAtWebInternal(SPWeb web, string sFeatures, bool fMarkOnly, bool fIgnoreMissing)
		{
			ULS.SendTraceTag(1681339754U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ensuring features activated at web '{0}': '{1}'", new object[] { web.Url, sFeatures });
			SPFeatureManager.EnsureFeaturesActivatedCore(null, web, sFeatures, fMarkOnly, fIgnoreMissing);
		}

		// Token: 0x0600CB3B RID: 52027 RVA: 0x00516CA0 File Offset: 0x00514EA0
		private void EnsureFeaturesActivatedAtSiteInternal(SPSite site, string sFeatures, bool fMarkOnly, bool fIgnoreMissing)
		{
			ULS.SendTraceTag(1681339755U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ensuring features activated at site '{0}': '{1}'", new object[] { site.Url, sFeatures });
			SPFeatureManager.EnsureFeaturesActivatedCore(site, null, sFeatures, fMarkOnly, fIgnoreMissing);
		}

		// Token: 0x0600CB3C RID: 52028 RVA: 0x00516CE4 File Offset: 0x00514EE4
		private static void EnsureFeaturesActivatedCore(SPSite site, SPWeb web, string sFeatures, bool fMarkOnly, bool fIgnoreMissing)
		{
			if (!string.IsNullOrEmpty(sFeatures))
			{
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
				SPFeatureCollection spfeatureCollection = ((web != null) ? web.Features : site.Features);
				SPFeatureDefinitionCollection spfeatureDefinitionCollection = null;
				int compatibilityLevel = site.CompatibilityLevel;
				if (null != SPFarm.Local)
				{
					spfeatureDefinitionCollection = SPFarm.Local.FeatureDefinitions;
				}
				spfeatureCollection.BatchActivator = new SPFeatureBatchActivator(site, web, (web != null) ? SPFeatureScope.Web : SPFeatureScope.Site);
				foreach (object obj in documentElement)
				{
					XmlNode xmlNode = (XmlNode)obj;
					Guid guid = new Guid(SPGlobal.GetNamedStringItem(xmlNode, "ID"));
					if (SPFeatureManager.IsDeprecatedSPFeature(guid))
					{
						ULS.SendTraceTag(2885330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Ignoring deprecated SharePoint feature. Id={0}", new object[] { guid });
					}
					else
					{
						string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Name");
						string namedStringItem2 = SPGlobal.GetNamedStringItem(xmlNode, "Version");
						Version version = null;
						if (string.IsNullOrEmpty(namedStringItem2) && spfeatureDefinitionCollection != null)
						{
							try
							{
								SPFeatureDefinition spfeatureDefinition = spfeatureDefinitionCollection[guid, compatibilityLevel];
								version = spfeatureDefinition.Version;
							}
							catch
							{
							}
						}
						if (null == version)
						{
							version = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(namedStringItem2);
						}
						string namedStringItem3 = SPGlobal.GetNamedStringItem(xmlNode, "SourceVersion");
						bool flag = !string.IsNullOrEmpty(namedStringItem3);
						SPFeaturePropertyCollection spfeaturePropertyCollection = null;
						if (xmlNode["Properties"] != null)
						{
							spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
							spfeaturePropertyCollection.BuildPropertyCollectionFromXmlNode(xmlNode["Properties"]);
						}
						SPFeature spfeature = spfeatureCollection.GetFeature(guid);
						if (spfeature != null)
						{
							string @string = SPResource.GetString("FeatureAlreadyActivatedNoActionReqd", new object[]
							{
								spfeature.Definition.DisplayName,
								spfeature.DefinitionId,
								site.Url
							});
							ULS.SendTraceTag(943221605U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { @string });
						}
						else
						{
							SPFeatureDefinitionScope spfeatureDefinitionScope = SPFeatureDefinition.DetermineFeatureDefinitionScopeToActivateFeature(guid, site, web, compatibilityLevel);
							spfeature = spfeatureCollection.AddInternalWithName(guid, compatibilityLevel, namedStringItem, version, spfeaturePropertyCollection, SPFeatureActivateFlags.Activate, false, fMarkOnly || flag, fIgnoreMissing, spfeatureDefinitionScope);
						}
						SPFeatureActivationPhase activationPhase = SPFeatureActivationContext.Current.ActivationPhase;
					}
				}
				spfeatureCollection.BatchActivator.CommitToDatabase(false);
			}
		}

		// Token: 0x0600CB3D RID: 52029 RVA: 0x00516FD0 File Offset: 0x005151D0
		private static void GetFeatureListTemplateInternal(SPSite site, SPWeb web, Guid featid, int ltid, CultureInfo ciElements, out string sxmlListTemplateXml)
		{
			string text = null;
			string text2 = ltid.ToString(CultureInfo.InvariantCulture);
			SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featid, site, web);
			SPListTemplateElement featureListTemplateElement = SPElementProvider.GetFeatureListTemplateElement(featid, definition, text2, ciElements);
			if (featureListTemplateElement != null)
			{
				text = featureListTemplateElement.XmlDefinition.OuterXml;
			}
			sxmlListTemplateXml = text;
		}

		// Token: 0x0600CB3E RID: 52030 RVA: 0x00517014 File Offset: 0x00515214
		private static void GetAllFeatureListTemplatesInternal(SPSite site, SPWeb web, out string sxmlListTemplatesXml)
		{
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Features, typeof(SPListTemplateElement), true, ref list);
			SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, site.CompatibilityLevel, site.Features, typeof(SPListTemplateElement), true, ref list);
			List<SPListTemplateElement> list2 = availableProvider.QueryForSortedElements<SPListTemplateElement>(null, list, null, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ListTemplates>\n");
			foreach (SPListTemplateElement splistTemplateElement in list2)
			{
				XmlNode xmlNode = splistTemplateElement.XmlDefinition.Clone();
				XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("FeatureId");
				xmlAttribute.Value = splistTemplateElement.FeatureDefinition.Id.ToString("N");
				xmlNode.Attributes.Append(xmlAttribute);
				stringBuilder.Append(xmlNode.OuterXml);
				stringBuilder.Append("\n");
			}
			stringBuilder.Append("</ListTemplates>\n");
			string text = stringBuilder.ToString();
			sxmlListTemplatesXml = text;
		}

		// Token: 0x0600CB3F RID: 52031 RVA: 0x00517174 File Offset: 0x00515374
		private static void EnsureTeamCollabFeatureOnWebInternal(SPWeb web)
		{
			int num = 15;
			if (web != null && web.Site != null)
			{
				num = web.Site.CompatibilityLevel;
			}
			SPFeatureCollection features = web.Features;
			if (features.GetFeature(SPFeatureDefinition.ms_featidTeamCollab) == null)
			{
				SPFeature spfeature = features.AddInternal(SPFeatureDefinition.ms_featidTeamCollab, num, null, null, SPFeatureActivateFlags.Activate, false, false, SPFeatureDefinitionScope.Farm);
			}
		}

		// Token: 0x0600CB40 RID: 52032 RVA: 0x005171C4 File Offset: 0x005153C4
		internal static bool IsDeprecatedSPFeature(Guid featureId)
		{
			return SPFeatureManager.DeprecatedSPFeatures.ContainsKey(featureId);
		}

		// Token: 0x17003D60 RID: 15712
		// (get) Token: 0x0600CB41 RID: 52033 RVA: 0x005171D4 File Offset: 0x005153D4
		private static Dictionary<Guid, SPFeatureScope> DeprecatedSPFeatures
		{
			get
			{
				if (SPFeatureManager.s_deprecatedSPFeatures == null)
				{
					Dictionary<Guid, SPFeatureScope> dictionary = new Dictionary<Guid, SPFeatureScope>();
					List<SPXmlConfiguration> list = SPXmlConfigurationManager.InstanceCurrentVersion.SelectXmlConfigurations(SPXmlConfiguration.FeatureUpgradeXPath);
					if (list != null)
					{
						string text = SPXmlConfiguration.FeatureUpgradeXPath + "/u:";
						string text2 = text + "DeprecateSimpleFeature";
						string text3 = text + "DeprecateComplexFeature";
						foreach (SPXmlConfiguration spxmlConfiguration in list)
						{
							XmlNodeList xmlNodeList = spxmlConfiguration.SelectNodes(text2, SPXmlConfiguration.XmlNamespaceManager);
							SPFeatureManager.CopyFeatureXmlNodeListToDictionary(xmlNodeList, dictionary);
							XmlNodeList xmlNodeList2 = spxmlConfiguration.SelectNodes(text3, SPXmlConfiguration.XmlNamespaceManager);
							SPFeatureManager.CopyFeatureXmlNodeListToDictionary(xmlNodeList2, dictionary);
						}
					}
					Interlocked.CompareExchange<Dictionary<Guid, SPFeatureScope>>(ref SPFeatureManager.s_deprecatedSPFeatures, dictionary, null);
				}
				return SPFeatureManager.s_deprecatedSPFeatures;
			}
		}

		// Token: 0x0600CB42 RID: 52034 RVA: 0x005172B0 File Offset: 0x005154B0
		private static void CopyFeatureXmlNodeListToDictionary(XmlNodeList xmlNodeList, Dictionary<Guid, SPFeatureScope> features)
		{
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					Guid guid = new Guid(xmlNode.Attributes["Id"].Value);
					SPFeatureScope spfeatureScope;
					if (!Enum.TryParse<SPFeatureScope>(xmlNode.Attributes["Scope"].Value, out spfeatureScope))
					{
						spfeatureScope = SPFeatureScope.ScopeInvalid;
					}
					if (!features.ContainsKey(guid))
					{
						features.Add(guid, spfeatureScope);
					}
				}
			}
		}

		// Token: 0x0600CB43 RID: 52035 RVA: 0x00517360 File Offset: 0x00515560
		internal static bool EnsureSiteAndWeb(SPUrlZone zone, Guid databaseid, Guid siteid, Guid webid, out SPSite site, out SPWeb web)
		{
			SPSite spsite = null;
			SPRequestContext sprequestContext = SPRequestContext.Current;
			if (sprequestContext != null)
			{
				spsite = sprequestContext.FindSiteInOpenedSites(siteid);
			}
			bool flag;
			if (spsite == null)
			{
				Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
				SPContentDatabase spcontentDatabase = null;
				if (hashtable != null)
				{
					spcontentDatabase = (SPContentDatabase)hashtable[databaseid];
				}
				if (spcontentDatabase != null && !spcontentDatabase.IsAttachedToFarm)
				{
					string text = SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(spcontentDatabase, siteid);
					spsite = spcontentDatabase.Sites[text];
				}
				else
				{
					spsite = new SPSite(siteid, SPFarm.Local, zone);
				}
				flag = true;
				spsite.AdministratorOperationMode = true;
			}
			else
			{
				flag = false;
			}
			SPWeb spweb = spsite.FindWebInOpenedWebs(webid);
			if (spweb == null)
			{
				spweb = spsite.OpenWeb(webid, 512);
			}
			site = spsite;
			web = spweb;
			return flag;
		}

		// Token: 0x0600CB44 RID: 52036 RVA: 0x0051741C File Offset: 0x0051561C
		private static bool EnsureSite(SPUrlZone zone, Guid databaseid, Guid siteid, out SPSite site)
		{
			SPSite spsite = null;
			SPRequestContext sprequestContext = SPRequestContext.Current;
			if (sprequestContext != null)
			{
				spsite = sprequestContext.FindSiteInOpenedSites(siteid);
			}
			bool flag;
			if (spsite == null)
			{
				Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
				SPContentDatabase spcontentDatabase = null;
				if (hashtable != null)
				{
					spcontentDatabase = (SPContentDatabase)hashtable[databaseid];
				}
				if (spcontentDatabase != null && !spcontentDatabase.IsAttachedToFarm)
				{
					string text = SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(spcontentDatabase, siteid);
					spsite = spcontentDatabase.Sites[text];
				}
				else
				{
					spsite = new SPSite(siteid, SPFarm.Local, zone);
				}
				flag = true;
				spsite.AdministratorOperationMode = true;
			}
			else
			{
				flag = false;
			}
			site = spsite;
			return flag;
		}

		// Token: 0x040082E6 RID: 33510
		private static Dictionary<Guid, SPFeatureScope> s_deprecatedSPFeatures;

		// Token: 0x020013DF RID: 5087
		private enum ContentTypeLoadPhase
		{
			// Token: 0x040082E8 RID: 33512
			FirstLoadAllContentTypes,
			// Token: 0x040082E9 RID: 33513
			FixupInheritedContentTypes,
			// Token: 0x040082EA RID: 33514
			GenerateContentTypeXml,
			// Token: 0x040082EB RID: 33515
			First = 0,
			// Token: 0x040082EC RID: 33516
			Last = 2
		}
	}
}

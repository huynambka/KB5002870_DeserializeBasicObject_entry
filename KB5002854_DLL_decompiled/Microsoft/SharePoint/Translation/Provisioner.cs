using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class Provisioner
{
	private const int daysBeforeExpiration = 14;

	private const int maxItemsPerPage = 30;

	private const string defaultViewQuery = "<OrderBy><FieldRef Ascending=\"FALSE\" Name=\"ID\" /></OrderBy>";

	internal static void Provision(SPSite site)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)site, "site");
		EnsureRequiredFeaturesEnabled(site.ID);
		if (PublishingSite.IsPublishingSite(site))
		{
			PublishingSite pubSite = new PublishingSite(site);
			AddTranslationPackagesLibrary(pubSite);
			AddVariationTranslationColumns(site);
			AddStateList(site);
			LoadLegacyTranslatableColumns(site);
			AddTranslatorGroupAndRole(site);
			return;
		}
		throw new InvalidOperationException(TranslationResources.GetString("ErrorProvisioningTranslationInvalidSite"));
	}

	internal static void ProvisionTranslationTimerJobs(SPWebApplication webApp)
	{
		AddTranslationJobDefinitions(webApp);
	}

	internal static void Unprovision(SPSite site)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)site, "site");
		PublishingSite pubSite = new PublishingSite(site);
		RemoveTranslationPackagesLibrary(pubSite);
		RemoveStateList(site);
		RemoveTranslatorGroupAndRole(site);
	}

	internal static void AddTranslatorGroupAndRole(SPSite site)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)site, "site");
		CommonUtilities.ConfirmNotNull((object)site.RootWeb, "site.RootWeb");
		SPWeb rootWeb = site.RootWeb;
		ULS.SendTraceTag(2490592u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.AddTranslatorGroupAndRole: Adding Translator Group and Role on RootWeb.  (Id: {0}, Url: {1}, Site: {2})", rootWeb.ID, rootWeb.ServerRelativeUrl, site.ID);
		try
		{
			ThreadCultureScope val = new ThreadCultureScope(rootWeb);
			try
			{
				SPGroupCollection siteGroups = rootWeb.SiteGroups;
				SPUser currentUser = rootWeb.CurrentUser;
				SPGroup val2 = ProvisioningHelper.AddSecurityGroup(siteGroups, TranslationResources.GetString("TranslatorsGroupName"), TranslationResources.GetString("TranslatorsGroupDescription"), currentUser, false);
				SPRoleDefinitionCollection roleDefinitions = rootWeb.RoleDefinitions;
				SPBasePermissions val3 = (SPBasePermissions)137439019008L;
				SPRoleDefinition val4 = ProvisioningHelper.AddRoleDefinition(roleDefinitions, "$Resources:smscore,use_remote_interfaces_role_name", "$Resources:smscore,use_remote_interfaces_role_description", val3, int.MaxValue);
				SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)rootWeb).RoleAssignments;
				ProvisioningHelper.AddRoleAssignment(roleAssignments, (SPPrincipal)(object)val2, val4, false);
				ULS.SendTraceTag(2490593u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.AddTranslatorGroupAndRole: Successfully added Translator Group and Role on RootWeb.  (Id: {0}, Url: {1}, Site: {2})", rootWeb.ID, rootWeb.ServerRelativeUrl, site.ID);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2490594u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "Translation.Provisioner.AddTranslatorGroupAndRole: Adding Translation Group and Role Failed with exception.  (Id: {0}, Url: {1}, Site: {2}, Exception: {3})", rootWeb.ID, rootWeb.ServerRelativeUrl, site.ID, ex);
			throw;
		}
	}

	private static void EnsureRequiredFeaturesEnabled(Guid id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPSite site = new SPSite(id);
		try
		{
			if (site.Features[FeatureIds.PublishingResources] == null || site.Features[FeatureIds.RoutingResources] == null)
			{
				ULS.SendTraceTag(1639040u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationProvisioner.EnsureRequiredFeaturesEnabled: Translation feature activation failed.  Prerequisite site collection features Publishing Resources and Routing Resources are not active.");
				throw new InvalidOperationException(TranslationResources.GetFormattedString("NoPreReqFeatureForTranslation", Resources.GetBrandString("PublishingUberSiteFeatureTitle")));
			}
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					if (site.WebApplication.Features[TranslationFeatureIds.TranslationTimerJobs] == null)
					{
						ULS.SendTraceTag(1639041u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationProvisioner.EnsureRequiredFeaturesEnabled: Translation feature activation failed.  Prerequisite web application feature Translation Timer Jobs is not active.");
						throw new InvalidOperationException(TranslationResources.GetFormattedString("NoPreReqWebAppFeatureForTranslation", Resources.GetBrandString("BaseWebApplicationFeatureTitle")));
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			if (site != null)
			{
				((IDisposable)site).Dispose();
			}
		}
	}

	private static SPList AddTranslationPackagesLibrary(PublishingSite pubSite)
	{
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)pubSite, "pubSite");
		ULS.SendTraceTag(1639042u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationPackagesLibrary: Creating library on root web.  (Id: {0}, Url: {1}, Site: {2})", pubSite.Site.RootWeb.ID, pubSite.Site.RootWeb.ServerRelativeUrl, pubSite.Site.ID);
		SPWeb rootWeb = pubSite.RootWeb;
		SPList val = null;
		try
		{
			bool flag = false;
			val = ProvisioningHelper.AddList(rootWeb.Lists, "Translation Packages", "$Resources:smscore,TranslationPackagesLibraryName;", "$Resources:smscore,TranslationPackagesLibraryDescription;", WssFeatureIds.DocumentLibrary, (Guid[])null, (SPListTemplateType)101, ref flag);
			if (val != null)
			{
				val.Hidden = true;
				val.ForceCheckout = false;
				val.EnableVersioning = false;
				val.EnableFolderCreation = false;
				val.AllowDeletion = false;
				((SPSecurableObject)val).BreakRoleInheritance(false);
				val.Update();
				SPRoleDefinition val2 = null;
				SPRoleDefinition val3 = null;
				try
				{
					val3 = val.ParentWeb.RoleDefinitions.GetByType((SPRoleType)2);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1639043u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationPackagesLibrary: Could not find Contributor role definition, ignoring. (Web:{0})", pubSite.Site.RootWeb.ServerRelativeUrl);
				}
				try
				{
					val2 = val.ParentWeb.RoleDefinitions.GetByType((SPRoleType)5);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1639044u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationPackagesLibrary: Could not find Administrator role definition, skipping. (Web:{0})", pubSite.Site.RootWeb.ServerRelativeUrl);
				}
				SPGroup associatedMemberGroup = val.ParentWeb.AssociatedMemberGroup;
				SPGroup associatedOwnerGroup = val.ParentWeb.AssociatedOwnerGroup;
				SPGroup val4 = null;
				SPGroup val5 = null;
				try
				{
					val4 = val.ParentWeb.Groups[Resources.GetString("GroupNameDesigners")];
				}
				catch (SPException)
				{
					ULS.SendTraceTag(1639045u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationPackagesLibrary: Could not find Designer group, skipping. (Web:{0})", pubSite.Site.RootWeb.ServerRelativeUrl);
				}
				try
				{
					val5 = val.ParentWeb.Groups[Resources.GetString("GroupNameApprovers")];
				}
				catch (SPException)
				{
					ULS.SendTraceTag(1639046u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationPackagesLibrary: Could not find Approver group, skipping. (Web:{0})", pubSite.Site.RootWeb.ServerRelativeUrl);
				}
				if (associatedMemberGroup != null && val3 != null)
				{
					ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)val).RoleAssignments, (SPPrincipal)(object)associatedMemberGroup, val3, true);
				}
				if (associatedOwnerGroup != null && val2 != null)
				{
					ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)val).RoleAssignments, (SPPrincipal)(object)associatedOwnerGroup, val2, true);
				}
				if (val4 != null && val3 != null)
				{
					ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)val).RoleAssignments, (SPPrincipal)(object)val4, val3, true);
				}
				if (val5 != null && val3 != null)
				{
					ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)val).RoleAssignments, (SPPrincipal)(object)val5, val3, true);
				}
				ProvisioningHelper.DisableCrawlOnList(val);
				SPContentType contentType = CommonUtilities.GetContentType(rootWeb, TranslationContentTypeIds.TranslationPackage);
				ProvisioningHelper.ReplaceAllContentTypesOnList(val, contentType);
				SPContentType contentType2 = CommonUtilities.FindContentTypeOnList(val.ContentTypes, TranslationContentTypeIds.TranslationPackage);
				AddExpirationPolicy(contentType2, rootWeb);
			}
			ULS.SendTraceTag(1639047u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationPackagesLibrary: Root '{0}' doclib created on root web.  (Id: {1}, Url: {2}, Site: {3})", "Translation Packages", pubSite.Site.RootWeb.ID, pubSite.Site.RootWeb.ServerRelativeUrl, pubSite.Site.ID);
			return val;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1639048u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslationProvisioner.AddTranslationPackagesLibrary: Failed to create library on root web.  (Id: {0}, Url: {1}, Site: {2}, Exception: {3})", pubSite.Site.RootWeb.ID, pubSite.Site.RootWeb.ServerRelativeUrl, pubSite.Site.ID, ex5);
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", new object[1] { "Translation Packages" }), ex5);
		}
	}

	private static void RemoveTranslationPackagesLibrary(PublishingSite pubSite)
	{
		CommonUtilities.ConfirmNotNull((object)pubSite, "pubSite");
		ULS.SendTraceTag(1639049u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.RemoveTranslationPackagesLibrary: Removing library from root web.  (Id: {0}, Url: {1}, Site: {2})", pubSite.Site.RootWeb.ID, pubSite.Site.RootWeb.ServerRelativeUrl, pubSite.Site.ID);
		SPWeb rootWeb = pubSite.RootWeb;
		SPDocumentLibrary val = null;
		try
		{
			val = CommonUtilities.GetDocLibByUrl(rootWeb, "Translation Packages");
			if (val == null)
			{
				ULS.SendTraceTag(1639050u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.RemoveTranslationPackagesLibrary: Library was not found on root web.  (Id: {0}, Url: {1}, Site: {2})", rootWeb.ID, rootWeb.ServerRelativeUrl, pubSite.Site.ID);
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1639051u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.RemoveTranslationPackagesLibrary: Library was not found on root web.  (Id: {0}, Url: {1}, Site: {2}, Exception: {3})", rootWeb.ID, rootWeb.ServerRelativeUrl, pubSite.Site.ID, ex);
		}
		if (val == null)
		{
			return;
		}
		try
		{
			if (!((SPList)val).AllowDeletion)
			{
				((SPList)val).AllowDeletion = true;
				((SPList)val).Update();
			}
			((SPList)val).Delete();
			ULS.SendTraceTag(1639052u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.RemoveTranslationPackagesLibrary: Successfully deleted library from root web.  (Id: {0}, Url: {1}, Site: {2})", rootWeb.ID, rootWeb.ServerRelativeUrl, pubSite.Site.ID);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1639053u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslationProvisioner.RemoveTranslationPackagesLibrary: Failed to delete library from root web.  (Id: {0}, Url: {1}, Site: {2}, Exception: {3})", rootWeb.ID, rootWeb.ServerRelativeUrl, pubSite.Site.ID, ex2);
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorUnprovisioningLibrary", new object[1] { "Translation Packages" }), ex2);
		}
	}

	private static void AddExpirationPolicy(SPContentType contentType, SPWeb rootWeb)
	{
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)contentType, "contentType");
		try
		{
			if (Policy.GetPolicy(contentType) != null)
			{
				return;
			}
			ULS.SendTraceTag(1639054u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddExpirationPolicy: Creating expiration policy for content type.  (Name: {0}, Id: {1})", contentType.Name, contentType.Id);
			bool flag = contentType.Sealed;
			bool readOnly = contentType.ReadOnly;
			if (flag || readOnly)
			{
				contentType.Sealed = false;
				contentType.ReadOnly = false;
				contentType.Update();
			}
			Policy.CreatePolicy(contentType, null);
			Policy policy = Policy.GetPolicy(contentType);
			PolicyItemCollection items = policy.Items;
			string expirationCustomData = GetExpirationCustomData(contentType, 14);
			items.Add(Expiration.PolicyId, expirationCustomData);
			policy.Update();
			SPSite val = new SPSite(contentType.ParentWeb.Site.ID);
			try
			{
				bool flag2 = false;
				foreach (DictionaryEntry item in (StringDictionary)(object)val.RootWeb.Properties)
				{
					if (!((StringDictionary)(object)rootWeb.Properties).ContainsKey((string)item.Key))
					{
						((StringDictionary)(object)rootWeb.Properties)[(string)item.Key] = (string)item.Value;
						flag2 = true;
					}
				}
				if (flag2)
				{
					rootWeb.Properties.Update();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ULS.SendTraceTag(1639055u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddExpirationPolicy: Successfully created expiration policy for content type.  (Name: {0}, Id: {1})", contentType.Name, contentType.Id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639056u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslationProvisioner.AddExpirationPolicy:  Failed to add expiration policy to content type.  (Name: {0}, Id: {1}, Exception: {2})", contentType.Name, contentType.Id, ex);
			throw;
		}
	}

	private static string GetExpirationCustomData(SPContentType contentType, int daysBeforeExpiration)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.XmlResolver = null;
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "Schedules", string.Empty);
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("nextStageId");
		xmlAttribute.Value = "2";
		xmlNode.Attributes.Append(xmlAttribute);
		xmlDocument.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "Schedule", string.Empty);
		XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("type");
		xmlAttribute2.Value = "Default";
		xmlNode2.Attributes.Append(xmlAttribute2);
		xmlNode.AppendChild(xmlNode2);
		XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "stages", string.Empty);
		xmlNode2.AppendChild(xmlNode3);
		XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "data", string.Empty);
		XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("stageId");
		xmlAttribute3.Value = "1";
		xmlNode4.Attributes.Append(xmlAttribute3);
		xmlNode3.AppendChild(xmlNode4);
		XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "formula", string.Empty);
		XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("id");
		xmlAttribute4.Value = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn";
		xmlNode5.Attributes.Append(xmlAttribute4);
		xmlNode4.AppendChild(xmlNode5);
		XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "number", string.Empty);
		xmlNode6.InnerText = daysBeforeExpiration.ToString(CultureInfo.InvariantCulture);
		xmlNode5.AppendChild(xmlNode6);
		SPField val = contentType.Fields[SPBuiltInFieldId.Modified];
		XmlNode xmlNode7 = xmlDocument.CreateNode(XmlNodeType.Element, "property", string.Empty);
		xmlNode7.InnerText = val.InternalName;
		xmlNode5.AppendChild(xmlNode7);
		XmlNode xmlNode8 = xmlDocument.CreateNode(XmlNodeType.Element, "propertyId", string.Empty);
		xmlNode8.InnerText = val.Id.ToString();
		xmlNode5.AppendChild(xmlNode8);
		XmlNode xmlNode9 = xmlDocument.CreateNode(XmlNodeType.Element, "period", string.Empty);
		xmlNode9.InnerText = "days";
		xmlNode5.AppendChild(xmlNode9);
		XmlNode xmlNode10 = xmlDocument.CreateNode(XmlNodeType.Element, "action", string.Empty);
		XmlAttribute xmlAttribute5 = xmlDocument.CreateAttribute("type");
		xmlAttribute5.Value = "action";
		xmlNode10.Attributes.Append(xmlAttribute5);
		XmlAttribute xmlAttribute6 = xmlDocument.CreateAttribute("id");
		xmlAttribute6.Value = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Delete";
		xmlNode10.Attributes.Append(xmlAttribute6);
		xmlNode4.AppendChild(xmlNode10);
		return xmlDocument.OuterXml;
	}

	private static void AddTranslationJobDefinitions(SPWebApplication webApp)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CommonUtilities.ConfirmNotNull((object)webApp, "webApp");
		ULS.SendTraceTag(1639057u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationJobDefinitions: Adding translation timer jobs to web application.  (Name: {0}, Id: {1})", ((SPPersistedObject)webApp).Name, ((SPPersistedObject)webApp).Id);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Expected O, but got Unknown
					SPMinuteSchedule val2 = new SPMinuteSchedule();
					val2.BeginSecond = 0;
					val2.EndSecond = 59;
					val2.Interval = 15;
					TranslationImportTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<TranslationImportTimerJobDefinition>(TranslationImportTimerJobDefinition.TimerJobName);
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
					{
						value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<TranslationImportTimerJobDefinition>(TranslationImportTimerJobDefinition.WorkItemGuid.ToString());
					}
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
					{
						value = new TranslationImportTimerJobDefinition(webApp);
						((SPJobDefinition)value).Schedule = (SPSchedule)(object)val2;
						((SPPersistedObject)value).Update();
						ULS.SendTraceTag(1639058u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationJobDefinitions: Created translation import timer job definition on web application.  (Name: {0}, Id: {1})", ((SPPersistedObject)webApp).Name, ((SPPersistedObject)webApp).Id);
					}
					else
					{
						ULS.SendTraceTag(1639059u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationJobDefinitions: Translation import timer job definition already exists.");
					}
					TranslationExportTimerJobDefinition value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<TranslationExportTimerJobDefinition>(TranslationExportTimerJobDefinition.TimerJobName);
					if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
					{
						value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<TranslationExportTimerJobDefinition>(TranslationExportTimerJobDefinition.WorkItemGuid.ToString());
					}
					if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
					{
						value2 = new TranslationExportTimerJobDefinition(webApp);
						((SPJobDefinition)value2).Schedule = (SPSchedule)(object)val2;
						((SPPersistedObject)value2).Update();
						ULS.SendTraceTag(1639060u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationJobDefinitions: Created translation export timer job definition on web application.  (Name: {0}, Id: {1})", ((SPPersistedObject)webApp).Name, ((SPPersistedObject)webApp).Id);
					}
					else
					{
						ULS.SendTraceTag(1639061u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddTranslationJobDefinitions: Translation emport timer job definition already exists.");
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639062u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslationProvisioner.AddTranslationJobDefinitions: Failed to add timer jobs to web application.  Exception:  (Name: {0}, Id: {1}, Exception: {2})", ((SPPersistedObject)webApp).Name, ((SPPersistedObject)webApp).Id, ex);
			throw;
		}
	}

	private static void AddVariationTranslationColumns(SPSite site)
	{
		//IL_0118: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)site, "site");
		ULS.SendTraceTag(1639063u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Translation.Provisioner.AddVariationTranslationColumns: Begin.");
		try
		{
			SPList val = site.RootWeb.Lists[RootProvisioner.VariationLabelsListName];
			SPFieldCollection availableFields = val.ParentWeb.AvailableFields;
			SPFieldCollection fields = val.Fields;
			if (!fields.Contains(TranslationFieldIds.IsMachineTranslationEnabledFieldId))
			{
				fields.Add(availableFields[TranslationFieldIds.IsMachineTranslationEnabledFieldId]);
			}
			if (!fields.Contains(TranslationFieldIds.IsHumanTranslationEnabledFieldId))
			{
				fields.Add(availableFields[TranslationFieldIds.IsHumanTranslationEnabledFieldId]);
			}
			if (!fields.Contains(TranslationFieldIds.MachineTranslationLanguageFieldId))
			{
				fields.Add(availableFields[TranslationFieldIds.MachineTranslationLanguageFieldId]);
			}
			if (!fields.Contains(TranslationFieldIds.HumanTranslationLanguageFieldId))
			{
				fields.Add(availableFields[TranslationFieldIds.HumanTranslationLanguageFieldId]);
			}
			val.Update();
			ULS.SendTraceTag(1639064u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Translation.Provisioner.AddVariationTranslationColumns: Successfully added Translation Variations columns.");
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1639065u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Translation.Provisioner.AddVariationTranslationColumns Site does not contain Variation Labels list: (Site: {0}, Exception: {1})", site, ex.Message);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(1639066u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Translation.Provisioner.AddVariationTranslationColumns failed: {0}", ((Exception)(object)ex3).Message);
			throw;
		}
	}

	private static void AddStateList(SPSite site)
	{
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)site, "site");
		ULS.SendTraceTag(1639067u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.AddStateList: Creating library on root web.  (Id: {0}, Url: {1}, Site: {2})", site.RootWeb.ID, site.RootWeb.ServerRelativeUrl, site.ID);
		SPList val = null;
		try
		{
			SPWeb rootWeb = site.RootWeb;
			bool flag = false;
			val = ProvisioningHelper.AddList(rootWeb.Lists, "Translation Status", "$Resources:smscore,TranslationStateLibraryName;", "$Resources:smscore,TranslationStateLibraryDescription;", WssFeatureIds.CustomList, (Guid[])null, (SPListTemplateType)100, ref flag);
			if (val != null)
			{
				SPGroup associatedOwnerGroup = val.ParentWeb.AssociatedOwnerGroup;
				SPGroup associatedMemberGroup = val.ParentWeb.AssociatedMemberGroup;
				SPGroup val2 = null;
				try
				{
					val2 = val.ParentWeb.Groups[Resources.GetString("GroupNameDesigners")];
				}
				catch (SPException)
				{
					ULS.SendTraceTag(2228705u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddStateList: Could not find Designer group, skipping. (Web:{0})", site.RootWeb.ServerRelativeUrl);
				}
				SPRoleDefinition val3 = null;
				SPRoleDefinition val4 = null;
				val.Hidden = true;
				val.ForceCheckout = false;
				val.EnableVersioning = false;
				val.EnableFolderCreation = false;
				val.AllowDeletion = false;
				val.ContentTypesEnabled = true;
				((SPSecurableObject)val).BreakRoleInheritance(false);
				val.Update();
				try
				{
					val3 = val.ParentWeb.RoleDefinitions.GetByType((SPRoleType)5);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1639068u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddStateList: Could not find Administrator role definition, skipping. (Web:{0})", site.RootWeb.ServerRelativeUrl);
				}
				try
				{
					val4 = val.ParentWeb.RoleDefinitions.GetByType((SPRoleType)2);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(2228706u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.AddStateList: Could not find Reader role definition, skipping. (Web:{0})", site.RootWeb.ServerRelativeUrl);
				}
				if (associatedOwnerGroup != null && val3 != null)
				{
					ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)val).RoleAssignments, (SPPrincipal)(object)associatedOwnerGroup, val3, true);
				}
				if (val2 != null && val4 != null)
				{
					ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)val).RoleAssignments, (SPPrincipal)(object)val2, val4, true);
				}
				if (associatedMemberGroup != null && val4 != null)
				{
					ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)val).RoleAssignments, (SPPrincipal)(object)associatedMemberGroup, val4, true);
				}
				ProvisioningHelper.DisableCrawlOnList(val);
				SPContentType contentType = CommonUtilities.GetContentType(rootWeb, TranslationContentTypeIds.TranslationState);
				ProvisioningHelper.ReplaceAllContentTypesOnList(val, contentType);
				SPContentType contentType2 = CommonUtilities.GetContentType(rootWeb, SPBuiltInContentTypeId.RootOfList);
				contentType2 = val.ContentTypes.Add(contentType2);
				SPFolder rootFolder = val.RootFolder;
				IList<SPContentType> contentTypeOrder = rootFolder.ContentTypeOrder;
				for (int i = 0; i < contentTypeOrder.Count; i = checked(i + 1))
				{
					SPContentType val5 = contentTypeOrder[i];
					if (val5.Id != contentType2.Id)
					{
						contentTypeOrder.RemoveAt(i);
					}
				}
				rootFolder.UniqueContentTypeOrder = contentTypeOrder;
				rootFolder.Update();
				AddViewsToStateList(val);
			}
			ULS.SendTraceTag(1639069u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.AddStateList: Root '{0}' doclib created on root web.  (Id: {1}, Url: {2}, Site: {3})", "Translation Status", site.RootWeb.ID, site.RootWeb.ServerRelativeUrl, site.ID);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1639070u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "Translation.Provisioner.AddStateList failed: {0}", ex4);
			throw;
		}
	}

	internal static void MoveTranslationStateList(SPSite site)
	{
		//IL_0026: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)site, "site");
		SPWeb rootWeb = site.RootWeb;
		SPList val = null;
		try
		{
			val = Store.GetListByUrl(rootWeb, "Translation State");
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2410211u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.MoveTranslationStateList: Couldn't fetch a list. (List: {0}, Web: {1}, Site: {2}, Ex: {3})", "Translation State", rootWeb.ServerRelativeUrl, site.ID, ((object)ex2).ToString());
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(2410240u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.MoveTranslationStateList: List not found. (List: {0}, Web: {1}, Site: {2}, Ex: {3})", "Translation State", rootWeb.ServerRelativeUrl, site.ID, ex3);
		}
		if (val == null)
		{
			return;
		}
		try
		{
			string text = CommonUtilities.ConcatUrls(rootWeb.Url, "Translation Status");
			CommonUtilities.ConfirmNotNullOrEmptyString(text, "moveToUrl");
			ULS.SendTraceTag(2410241u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.MoveTranslationStateList: Will move list root folder. (Old url:{0}, New url: {1}, Web: {2})", "Translation State", "Translation Status", rootWeb.ServerRelativeUrl);
			val.RootFolder.MoveTo(text);
			ULS.SendTraceTag(2410242u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.MoveTranslationStateList: Did move list root folder. (Old url:{0}, New url: {1}, Web: {2})", "Translation State", "Translation Status", rootWeb.ServerRelativeUrl);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(2410243u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "Translation.Provisioner.MoveTranslationStateList failed: (Web: {0}, Site: {1}, Ex: {2})", rootWeb.ServerRelativeUrl, site.ID, ex4);
			throw;
		}
	}

	private static void RemoveStateList(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		ULS.SendTraceTag(1639071u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.RemoveStateLibrary: Removing library from root web.  (Id: {0}, Url: {1}, Site: {2})", site.RootWeb.ID, site.RootWeb.ServerRelativeUrl, site.ID);
		SPWeb rootWeb = site.RootWeb;
		SPDocumentLibrary val = null;
		try
		{
			val = CommonUtilities.GetDocLibByUrl(rootWeb, "Translation Status");
			if (val == null)
			{
				ULS.SendTraceTag(1639072u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.RemoveStateLibrary: Library was not found on root web.  (Id: {0}, Url: {1}, Site: {2})", rootWeb.ID, rootWeb.ServerRelativeUrl, site.ID);
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1639073u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.RemoveStateLibrary: Library was not found on root web.  (Id: {0}, Url: {1}, Site: {2}, Exception: {3})", rootWeb.ID, rootWeb.ServerRelativeUrl, site.ID, ex);
		}
		if (val == null)
		{
			return;
		}
		try
		{
			if (!((SPList)val).AllowDeletion)
			{
				((SPList)val).AllowDeletion = true;
				((SPList)val).Update();
			}
			((SPList)val).Delete();
			ULS.SendTraceTag(1639074u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationProvisioner.RemoveStateLibrary: Successfully deleted library from root web.  (Id: {0}, Url: {1}, Site: {2})", rootWeb.ID, rootWeb.ServerRelativeUrl, site.ID);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1639075u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslationProvisioner.RemoveStateLibrary: Failed to delete library from root web.  (Id: {0}, Url: {1}, Site: {2}, Exception: {3})", rootWeb.ID, rootWeb.ServerRelativeUrl, site.ID, ex2);
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorUnprovisioningLibrary", new object[1] { "Translation Status" }), ex2);
		}
	}

	private static void AddViewsToStateList(SPList stateList)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)stateList, "stateList");
		try
		{
			SPContentType contentType = CommonUtilities.GetContentType(stateList.ParentWeb, SPBuiltInContentTypeId.RootOfList);
			contentType = stateList.ContentTypes[contentType.Name];
			SPContentType contentType2 = CommonUtilities.GetContentType(stateList.ParentWeb, TranslationContentTypeIds.TranslationState);
			contentType2 = stateList.ContentTypes[contentType2.Name];
			SPFieldCollection availableFields = stateList.ParentWeb.AvailableFields;
			SPView defaultView = stateList.DefaultView;
			defaultView.ViewFields.DeleteAll();
			defaultView.ViewFields.Add(availableFields[TranslationStateFieldIds.Status]);
			defaultView.ViewFields.Add(availableFields[TranslationStateFieldIds.TranslatedListUrl]);
			defaultView.ViewFields.Add(availableFields[TranslationStateFieldIds.ItemInformation]);
			defaultView.ViewFields.Add(availableFields[TranslationStateFieldIds.TermInformation]);
			defaultView.ViewFields.Add(availableFields[TranslationStateFieldIds.StartTime]);
			defaultView.ViewFields.Add(availableFields[TranslationStateFieldIds.EndTime]);
			defaultView.ViewFields.Add(availableFields[TranslationStateFieldIds.ExportingUser]);
			defaultView.ViewFields.Add(availableFields[TranslationStateFieldIds.DownloadLink]);
			defaultView.ContentTypeId = contentType2.Id;
			defaultView.DefaultViewForContentType = true;
			defaultView.Query = "<OrderBy><FieldRef Ascending=\"FALSE\" Name=\"ID\" /></OrderBy>";
			defaultView.Update();
			StringCollection stringCollection = new StringCollection();
			stringCollection.Add(availableFields[TranslationStateFieldIds.Status].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.WebName].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.ListName].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.ItemInformation].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.TermInformation].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.TranslatedListUrl].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.DownloadLink].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.TranslationType].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.TranslatorName].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.NumberOfItems].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.StartTime].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.ExportTime].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.ExportingUser].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.ExportJobSize].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.UploadTime].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.ImportingUser].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.EndTime].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.ImportJobSize].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.JobId].InternalName);
			stringCollection.Add(availableFields[TranslationStateFieldIds.Errors].InternalName);
			SPView val = stateList.Views.Add("$Resources:smscore, AllStateContentViewName;", stringCollection, "<OrderBy><FieldRef Ascending=\"FALSE\" Name=\"ID\" /></OrderBy>", 30u, true, false);
			val.ContentTypeId = contentType2.Id;
			val.Update();
			Guid guid = Guid.Empty;
			Guid[] array = new Guid[3]
			{
				SPBuiltInFieldId.LinkTitleNoMenu,
				SPBuiltInFieldId.LinkTitle,
				SPBuiltInFieldId.Title
			};
			foreach (Guid guid2 in array)
			{
				if (availableFields.Contains(guid2))
				{
					guid = guid2;
					break;
				}
			}
			if (!guid.Equals(Guid.Empty))
			{
				stringCollection = new StringCollection();
				stringCollection.Add(availableFields[guid].InternalName);
				SPView val2 = stateList.Views.Add("$Resources:core,WhereaboutsAllItemsDisplayName;", stringCollection, "<OrderBy><FieldRef Ascending=\"FALSE\" Name=\"ID\" /></OrderBy>", 30u, true, true);
				val2.ContentTypeId = contentType.Id;
				val2.Update();
			}
			else
			{
				ULS.SendTraceTag(2885072u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Translation.Provisioner.AddViewsToStateList: Could not add All Folders view to State List because the LinkTitleNoMenu, LinkTitle, and Title fields do not exist on the RootWeb. (Site: {0}, List: {1})", stateList.ParentWeb.Site.ID, stateList.Title);
			}
			ULS.SendTraceTag(1639104u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.AddViewsToStateList: Successfully added state views. (Site: {0}, List: {1})", stateList.ParentWeb.Site.ID, stateList.Title);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639105u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "Translation.Provisioner.AddViewsToStateList failed: {0}", ex);
			throw;
		}
	}

	private static void LoadLegacyTranslatableColumns(SPSite site)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(1672206u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Provisioner.LoadLegacyTranslatableColumns: Checking for legacy translatable columns in site. (Site: {0})", site.Url);
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, site.RootWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb elevRootWeb, bool isNewUserToken)
			{
				SPList relationshipList = RelationshipListUtility.GetRelationshipList(elevRootWeb);
				if (relationshipList != null)
				{
					string text = relationshipList.RootFolder.Properties["TranslateFields"] as string;
					if (!string.IsNullOrEmpty(text))
					{
						ParseLegacyTranslatableColumns(siteElev, elevRootWeb, text);
					}
					else
					{
						ULS.SendTraceTag(1672207u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Provisioner.LoadLegacyTranslatableColumns: TranslateFields property is empty.");
					}
				}
				else
				{
					ULS.SendTraceTag(1672208u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Provisioner.LoadLegacyTranslatableColumns: Relationships List does not exist.");
				}
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1672209u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "Provisioner.LoadLegacyTranslatableColumns: Failed to load legacy fields with exception, skipping. (Exception: {0})", ex);
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
		}
	}

	private static void ParseLegacyTranslatableColumns(SPSite siteElev, SPWeb elevRootWeb, string columnData)
	{
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings.CloseInput = true;
			xmlReaderSettings.XmlResolver = null;
			StringReader input = new StringReader(columnData);
			using XmlReader reader = XmlReader.Create(input, xmlReaderSettings);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.XmlResolver = null;
			xmlDocument.Load(reader);
			TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(siteElev);
			TranslatableColumnsStorage translatableColumnsStorage = TranslatableColumnsStorage.Create(translatableSite);
			List<SPField> list = new List<SPField>();
			Dictionary<SPField, bool> siteFieldsInfo = translatableColumnsStorage.GetSiteFieldsInfo();
			foreach (XmlNode childNode in xmlDocument.FirstChild.ChildNodes)
			{
				TryAddFieldNodeToList(list, childNode, elevRootWeb, translatableColumnsStorage, siteFieldsInfo);
			}
			translatableColumnsStorage.SetSiteFields(list);
			translatableColumnsStorage.Update();
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(1672210u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "Provisioner.ParseLegacyTranslatableColumns: TranslateFields property contains invalid XML, ignoring.");
		}
	}

	private static void TryAddFieldNodeToList(List<SPField> fields, XmlNode node, SPWeb elevRootWeb, TranslatableColumnsStorage storage, Dictionary<SPField, bool> defaultFields)
	{
		try
		{
			Guid guid = new Guid(node.Attributes["Id"].Value);
			SPField val = elevRootWeb.AvailableFields[guid];
			if (fields.Contains(val))
			{
				return;
			}
			if (storage.IsSupportedField(val))
			{
				bool value = false;
				defaultFields.TryGetValue(val, out value);
				if (!value)
				{
					fields.Add(val);
				}
			}
			else
			{
				ULS.SendTraceTag(1672211u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Provisioner.TryAddFieldNodeToList: Null-valued Field Id is invalid. Skipping. (Id: {0})", node.Attributes["Id"].Value);
			}
		}
		catch (ArgumentNullException)
		{
			ULS.SendTraceTag(1672212u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Provisioner.TryAddFieldNodeToList: Null-valued Field Id is invalid. Skipping. (Id: {0})", node.Attributes["Id"].Value);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1672213u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Provisioner.TryAddFieldNodeToList: Root-web does not contain an SPField associated with the provided Id. Skipping. (Id: {0})", node.Attributes["Id"].Value);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1672214u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Provisioner.TryAddFieldNodeToList: Format of Field Id is invalid. Skipping. (Id: {0})", node.Attributes["Id"].Value);
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(1672215u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Provisioner.TryAddFieldNodeToList: Format of Field Id is invalid. Skipping. (Id: {0})", node.Attributes["Id"].Value);
		}
	}

	private static void RemoveTranslatorGroupAndRole(SPSite site)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)site, "site");
		CommonUtilities.ConfirmNotNull((object)site.RootWeb, "site.RootWeb");
		SPWeb rootWeb = site.RootWeb;
		ULS.SendTraceTag(2490595u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.RemoveTranslatorGroupAndRole: Removing Translator Group and Role on RootWeb.  (Id: {0}, Url: {1}, Site: {2})", site.RootWeb.ID, site.RootWeb.ServerRelativeUrl, site.ID);
		try
		{
			ThreadCultureScope val = new ThreadCultureScope(rootWeb);
			try
			{
				try
				{
					rootWeb.SiteGroups.Remove(TranslationResources.GetString("TranslatorsGroupName"));
				}
				catch (SPException)
				{
					ULS.SendTraceTag(2490624u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Translation.Provisioner.RemoveTranslatorGroupAndRole: Could not remove the Translators group, it may have already been deleted or marked as read only.  (Id: {0}, Url: {1}, Site: {2})", site.RootWeb.ID, site.RootWeb.ServerRelativeUrl, site.ID);
				}
				try
				{
					rootWeb.RoleDefinitions.Delete(SPUtility.GetLocalizedString("$Resources:smscore,use_remote_interfaces_role_name", (string)null, rootWeb.Language));
				}
				catch (SPException)
				{
					ULS.SendTraceTag(2490625u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Translation.Provisioner.RemoveTranslatorGroupAndRole: Could not remove the Translators role, it may have already been deleted.  (Id: {0}, Url: {1}, Site: {2})", site.RootWeb.ID, site.RootWeb.ServerRelativeUrl, site.ID);
				}
				ULS.SendTraceTag(2490626u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation.Provisioner.RemoveTranslatorGroupAndRole: Successfully removed Translator Group and Role on RootWeb.  (Id: {0}, Url: {1}, Site: {2})", site.RootWeb.ID, site.RootWeb.ServerRelativeUrl, site.ID);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2490627u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "Translation.Provisioner.RemoveTranslatorGroupAndRole: Removing Translation Group and Role Failed with exception.  (Id: {0}, Url: {1}, Site: {2}, Exception: {3})", site.RootWeb.ID, site.RootWeb.ServerRelativeUrl, site.ID, ex3);
			throw;
		}
	}
}

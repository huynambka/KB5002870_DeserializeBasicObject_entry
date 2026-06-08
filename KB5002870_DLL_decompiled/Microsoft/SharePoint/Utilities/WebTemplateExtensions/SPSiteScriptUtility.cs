using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebTemplateExtensions;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteScriptUtility", ServerTypeId = "bf89bd43-b0cf-4dab-ab0c-1a55b0d898a8", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal static class SPSiteScriptUtility
{
	private static readonly Guid ValidatePendingWebTemplateExtensionWorkaroundGuid = new Guid("b3ce5b56-fa0c-43b0-a3f0-d3b551ac132d");

	private static readonly Guid ApplyImplicitSiteDesignViaRESTKillswitchGuid = new Guid("cee01719-5ba2-4eea-9128-9d16e0b4de86");

	private static readonly Guid WebTemplateExtensionsFeatureId = Guid.Parse("de12eebe-9114-4a4a-b7da-7585dc36a907");

	private static readonly Guid ApplySiteDesignKillSwitchGuid = new Guid("ea4cba56-7571-45d7-8e9c-4f9344ba2ff1");

	private static readonly Guid IsCurrentUserTenantAdministratorKillSwitchGuid = new Guid("6662b48a-a7be-4737-b3b3-585b4a736e54");

	private static readonly Guid IsRunningOnDevBoxKillSwitchGuid = new Guid("36173e4c-80ec-4706-825e-8d0f5743ab30");

	[ClientCallableMethod(Name = "GetSiteScriptMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static SiteScriptMetadata GetSiteScriptMetadata(Guid id)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			IStorageProvider storageProvider = GetStorageProvider();
			return storageProvider.GetSiteScriptMetadata(id);
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "CreateSiteScript", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static SiteScriptMetadata CreateSiteScript([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SiteScriptCreationInfo info)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				return storageProvider.CreateSiteScript(info);
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "DeleteSiteScript", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void DeleteSiteScript(Guid id)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				storageProvider.DeleteSiteScript(id);
				return;
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "GetSiteScripts", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static List<SiteScriptMetadata> GetSiteScripts()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			IStorageProvider storageProvider = GetStorageProvider();
			SiteScriptMetadata[] siteScripts = storageProvider.GetSiteScripts();
			if (siteScripts == null)
			{
				return null;
			}
			return new List<SiteScriptMetadata>(siteScripts);
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "GetSiteDesignMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static SiteDesignMetadata GetSiteDesignMetadata(Guid id)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			IStorageProvider storageProvider = GetStorageProvider();
			return storageProvider.GetSiteDesignMetadata(id);
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "CreateSiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static SiteDesignMetadata CreateSiteDesign([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] SiteDesignCreationInfo info)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				return storageProvider.CreateSiteDesign(info);
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "DeleteSiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void DeleteSiteDesign(Guid id)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				storageProvider.DeleteSiteDesign(id);
				return;
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "GetSiteDesigns", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static List<SiteDesignMetadata> GetSiteDesigns()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			IStorageProvider storageProvider = GetStorageProvider();
			SiteDesignMetadata[] filteredSiteDesigns = storageProvider.GetFilteredSiteDesigns();
			if (filteredSiteDesigns == null)
			{
				return null;
			}
			return new List<SiteDesignMetadata>(filteredSiteDesigns);
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "ValidatePendingWebTemplateExtension", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static bool ValidatePendingWebTemplateExtension()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteScriptsUtility.ValidatePendingWebTemplateExtension", TaggingUtilities.ReserveTag(25248198u), TaggingUtilities.ReserveTag(25248199u), TaggingUtilities.ReserveTag(25248200u)))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					try
					{
						SPWeb web = SPContext.Current.Web;
						if (!web.HasPendingWebTemplateExtension)
						{
							sPReliabilityMonitor.Success();
							return false;
						}
						if (!SPKillSwitch.IsActivated(ValidatePendingWebTemplateExtensionWorkaroundGuid, "11/7/2017", "ValidatePendingWebTemplateExtension Workaround") && SPContext.Current.Web.Features[WebTemplateExtensionsFeatureId] != null)
						{
							web.HasPendingWebTemplateExtension = false;
							web.Update();
							sPReliabilityMonitor.Success();
							return false;
						}
						if (WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(web) != Guid.Empty)
						{
							sPReliabilityMonitor.Success();
							return true;
						}
						SiteDesignMetadata defaultSiteDesign = GetStorageProvider().GetDefaultSiteDesign(web);
						if (defaultSiteDesign == null)
						{
							web.HasPendingWebTemplateExtension = false;
							web.Update();
							sPReliabilityMonitor.Success();
							return false;
						}
						WebTemplateExtensionIdUtility.SetWebTemplateExtensionId(web, defaultSiteDesign.Id);
						web.Update();
						sPReliabilityMonitor.Success();
						return true;
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25248201u), ex);
						throw;
					}
				}
			}
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "ApplyImplicitSiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static bool ApplyImplicitSiteDesign()
	{
		if (!SPKillSwitch.IsActivated(ApplyImplicitSiteDesignViaRESTKillswitchGuid, "7/9/2017", "ApplyImplicitSiteDesign via REST"))
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SiteScriptsUtility.ApplyImplicitSiteDesign", TaggingUtilities.ReserveTag(25248202u), TaggingUtilities.ReserveTag(25248203u), TaggingUtilities.ReserveTag(25248204u)))
				{
					try
					{
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
						{
							Guid webTemplateExtensionId = WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(SPContext.Current.Web);
							if (webTemplateExtensionId == Guid.Empty)
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25248205u), "SiteScriptsUtility.ApplyImplicitSiteDesign: No SiteDesign set");
								throw new InvalidOperationException();
							}
							if (SPContext.Current.Web.Features[WebTemplateExtensionsFeatureId] != null)
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25248206u), "SiteScriptsUtility.ApplyImplicitSiteDesign: Feature already activated");
								return false;
							}
							SPContext.Current.Web.Features.Add(WebTemplateExtensionsFeatureId, force: true);
							sPReliabilityMonitor.Success();
							return true;
						}
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25248207u), ex);
						throw;
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}
		throw new SPExperimentalFeatureException();
	}

	internal static bool ScheduleSiteDesign(SPWeb web, Guid siteDesignId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SiteScriptsUtility.ScheduleSiteDesign", TaggingUtilities.ReserveTag(37065618u), TaggingUtilities.ReserveTag(37065619u), TaggingUtilities.ReserveTag(37065620u));
		try
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (WebTemplateExtensionsFeatureReceiver.IsProgressListCreated(web))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37065621u), "SiteScriptsUtility.ScheduleSiteDesign: Progress list was created");
					return false;
				}
				if (siteDesignId == Guid.Empty)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37065622u), "SiteScriptsUtility.ScheduleSiteDesign: No SiteDesign set");
					return true;
				}
				WebTemplateExtensionIdUtility.SetWebTemplateExtensionId(web, siteDesignId);
				if (web.Features[WebTemplateExtensionsFeatureId] != null)
				{
					web.Features.Remove(WebTemplateExtensionsFeatureId);
				}
				web.HasPendingWebTemplateExtension = true;
				web.Update();
				sPReliabilityMonitor.Success();
				return true;
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(37065623u), ex);
		}
		return false;
	}

	[ClientCallableMethod(Name = "GrantSiteDesignRights", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void GrantSiteDesignRights(Guid id, string[] principalNames, SiteDesignPrincipalRights grantedRights)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				storageProvider.GrantSiteDesignRights(id, principalNames, grantedRights);
				return;
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "RevokeSiteDesignRights", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void RevokeSiteDesignRights(Guid id, string[] principalNames)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				storageProvider.RevokeSiteDesignRights(id, principalNames);
				return;
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "GetSiteDesignRights", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static List<SiteDesignPrincipal> GetSiteDesignRights(Guid id)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				return new List<SiteDesignPrincipal>(storageProvider.GetSiteDesignRights(id));
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "UpdateSiteScript", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static SiteScriptMetadata UpdateSiteScript(SiteScriptMetadata updateInfo)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				return storageProvider.UpdateSiteScript(updateInfo);
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "UpdateSiteScriptContent", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static SiteScriptMetadata UpdateSiteScriptContent([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SiteScriptUpdateInfo updateInfo)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				if (updateInfo == null)
				{
					throw new ArgumentNullException("updateInfo");
				}
				string text = null;
				if (updateInfo.Content != null)
				{
					text = updateInfo.Content;
				}
				else if (updateInfo.ContentStream != null)
				{
					using (StreamReader streamReader = new StreamReader(updateInfo.ContentStream))
					{
						text = streamReader.ReadToEnd();
					}
					if (text == string.Empty)
					{
						text = null;
					}
				}
				IStorageProvider storageProvider = GetStorageProvider();
				return storageProvider.UpdateSiteScript(new SiteScriptMetadata(updateInfo.Title, updateInfo.Version, updateInfo.Description, updateInfo.Id, text));
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "UpdateSiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static SiteDesignMetadata UpdateSiteDesign(SiteDesignMetadata updateInfo)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				return storageProvider.UpdateSiteDesign(updateInfo);
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "ApplySiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static List<SiteScriptActionResult> ApplySiteDesign(string webUrl, Guid siteDesignId)
	{
		return ApplySiteDesign(webUrl, siteDesignId, null);
	}

	internal static List<SiteScriptActionResult> ApplySiteDesign(string webUrl, Guid siteDesignId, string trigger)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions) && !SPKillSwitch.IsActivated(ApplySiteDesignKillSwitchGuid, "1/10/2018", "ApplySiteDesign"))
		{
			bool flag = false;
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SiteScriptUtility.ApplySiteDesignInternal", TaggingUtilities.ReserveTag(34719139u), TaggingUtilities.ReserveTag(34719168u), TaggingUtilities.ReserveTag(34719169u));
			try
			{
				using SPSite sPSite = new SPSite(webUrl);
				using SPWeb sPWeb = sPSite.OpenWeb();
				if (ShortcutLink.IsSameSubscriptionAsContext(sPSite) && (SPTenantAdmin.IsCurrentUserTenantAdministrator() || sPWeb.CurrentUser.IsSiteAdmin))
				{
					if (sPWeb.WebTemplateId == 64 || sPWeb.WebTemplateId == 68 || IsRunningOnDevBox())
					{
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
						{
							SiteDesignMetadata siteDesignMetadata;
							try
							{
								siteDesignMetadata = new StorageProvider(sPSite.SafeSubScriptionId).GetSiteDesignMetadata(siteDesignId);
							}
							catch (FileNotFoundException ex)
							{
								flag = true;
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34719170u), ex);
								throw;
							}
							if (WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(sPWeb) == Guid.Empty)
							{
								WebTemplateExtensionIdUtility.SetWebTemplateExtensionId(sPWeb, siteDesignId);
								sPWeb.Update();
							}
							WebTemplateExtensionsFeatureReceiver.EnsureProgressList(sPWeb);
							ExecutionEngine executionEngine = new ExecutionEngine();
							executionEngine.RunSiteDesign(sPWeb, siteDesignMetadata, trigger);
							List<SiteScriptActionResult> result = new List<SiteScriptActionResult>(executionEngine.ProgressMonitor.ProgressWriter.ActionResults);
							sPReliabilityMonitor.Success();
							return result;
						}
					}
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34719171u), "SiteScriptUtility.ApplySiteDesignInternal: Invalid web template");
					flag = true;
					throw new ArgumentException("webUrl");
				}
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34719172u), "SiteScriptUtility.ApplySiteDesignInternal: Forbidden");
				flag = true;
				throw new SecurityException();
			}
			catch (Exception ex2)
			{
				if (!flag)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34719173u), ex2);
				}
				throw;
			}
		}
		throw new SPExperimentalFeatureException();
	}

	private static bool IsCurrentUserTenantAdministrator()
	{
		if (!SPKillSwitch.IsActivated(IsCurrentUserTenantAdministratorKillSwitchGuid, "1/10/2018", "IsCurrentUserTenantAdministrator"))
		{
			if (SPGlobal.IsSPO)
			{
				return SPTenantAdmin.IsCurrentUserTenantAdministrator();
			}
			return false;
		}
		return SPTenantAdmin.IsCurrentUserTenantAdministrator();
	}

	private static bool IsRunningOnDevBox()
	{
		if (SPKillSwitch.IsActivated(IsRunningOnDevBoxKillSwitchGuid, "1/22/2018", "IsRunningOnDevBox") || SPGlobal.IsSPO)
		{
			return false;
		}
		return false;
	}

	private static Guid GetSiteSubscriptionId()
	{
		SPSite site = SPContext.Current.Web.Site;
		if (site.SiteSubscription == null)
		{
			return Guid.Empty;
		}
		return site.SiteSubscription.Id;
	}

	private static IStorageProvider GetStorageProvider()
	{
		IStorageProvider storageProvider = new StorageProvider(GetSiteSubscriptionId());
		if (storageProvider == null)
		{
			throw new InvalidOperationException();
		}
		return storageProvider;
	}
}

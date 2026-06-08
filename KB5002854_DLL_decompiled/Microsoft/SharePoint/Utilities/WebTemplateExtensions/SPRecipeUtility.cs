using System;
using System.Collections.Generic;
using System.Security;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebTemplateExtensions;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "RecipeUtility", ServerTypeId = "1ba9626e-5b0a-4529-960a-f1a23bab2671", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[Obsolete("Use SPSiteScriptUtility instead.")]
internal static class SPRecipeUtility
{
	private static readonly Guid WebTemplateExtensionsFeatureId = Guid.Parse("de12eebe-9114-4a4a-b7da-7585dc36a907");

	private static readonly Guid ValidatePendingWebTemplateExtensionWorkaroundGuid = new Guid("b3ce5b56-fa0c-43b0-a3f0-d3b551ac132d");

	[ClientCallableMethod(Name = "GetRecipeMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static RecipeMetadata GetRecipeMetadata(Guid recipeGuid)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			IStorageProvider storageProvider = GetStorageProvider();
			return RecipeMetadata.CreateFromSiteScriptMetadata(storageProvider.GetSiteScriptMetadata(recipeGuid));
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "CreateRecipe", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static RecipeMetadata CreateRecipe([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] RecipeCreationInfo info)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				return RecipeMetadata.CreateFromSiteScriptMetadata(storageProvider.CreateSiteScript(SiteScriptCreationInfo.CreateFromRecipeCreationInfo(info)));
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "DeleteRecipe", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void DeleteRecipe(Guid guid)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				storageProvider.DeleteSiteScript(guid);
				return;
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "GetRecipes", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static List<RecipeMetadata> GetRecipes()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			IStorageProvider storageProvider = GetStorageProvider();
			SiteScriptMetadata[] siteScripts = storageProvider.GetSiteScripts();
			if (siteScripts == null)
			{
				return null;
			}
			List<RecipeMetadata> list = new List<RecipeMetadata>(siteScripts.Length);
			SiteScriptMetadata[] array = siteScripts;
			foreach (SiteScriptMetadata siteScriptMetadata in array)
			{
				list.Add(RecipeMetadata.CreateFromSiteScriptMetadata(siteScriptMetadata));
			}
			return list;
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "GetFormulaMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static FormulaMetadata GetFormulaMetadata(Guid formulaGuid)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			IStorageProvider storageProvider = GetStorageProvider();
			return FormulaMetadata.CreateFromSiteDesignMetadata(storageProvider.GetSiteDesignMetadata(formulaGuid));
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "CreateFormula", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static FormulaMetadata CreateFormula([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] FormulaCreationInfo info)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				return FormulaMetadata.CreateFromSiteDesignMetadata(storageProvider.CreateSiteDesign(SiteDesignCreationInfo.CreateFromFormulaCreationInfo(info)));
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "DeleteFormula", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void DeleteFormula(Guid guid)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = GetStorageProvider();
				storageProvider.DeleteSiteDesign(guid);
				return;
			}
			throw new SecurityException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "GetFormulas", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static List<FormulaMetadata> GetFormulas()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			IStorageProvider storageProvider = GetStorageProvider();
			SiteDesignMetadata[] filteredSiteDesigns = storageProvider.GetFilteredSiteDesigns();
			if (filteredSiteDesigns == null)
			{
				return null;
			}
			List<FormulaMetadata> list = new List<FormulaMetadata>(filteredSiteDesigns.Length);
			SiteDesignMetadata[] array = filteredSiteDesigns;
			foreach (SiteDesignMetadata siteDesignMetadata in array)
			{
				list.Add(FormulaMetadata.CreateFromSiteDesignMetadata(siteDesignMetadata));
			}
			return list;
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "ValidatePendingWebTemplateExtension", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static bool ValidatePendingWebTemplateExtension()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPRecipesUtility.ValidatePendingWebTemplateExtension", TaggingUtilities.ReserveTag(24446980u), TaggingUtilities.ReserveTag(24446981u), TaggingUtilities.ReserveTag(24446982u)))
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
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24446983u), ex);
						throw;
					}
				}
			}
		}
		throw new SPExperimentalFeatureException();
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

using System;
using System.Collections.Generic;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebTemplateExtensions;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021FA RID: 8698
	[ClientCallableType(Name = "RecipeUtility", ServerTypeId = "1ba9626e-5b0a-4529-960a-f1a23bab2671", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[Obsolete("Use SPSiteScriptUtility instead.")]
	internal static class SPRecipeUtility
	{
		// Token: 0x0601555D RID: 87389 RVA: 0x00835E1C File Offset: 0x0083401C
		[ClientCallableMethod(Name = "GetRecipeMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static RecipeMetadata GetRecipeMetadata(Guid recipeGuid)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				IStorageProvider storageProvider = SPRecipeUtility.GetStorageProvider();
				return RecipeMetadata.CreateFromSiteScriptMetadata(storageProvider.GetSiteScriptMetadata(recipeGuid));
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x0601555E RID: 87390 RVA: 0x00835E5C File Offset: 0x0083405C
		[ClientCallableMethod(Name = "CreateRecipe", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static RecipeMetadata CreateRecipe([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] RecipeCreationInfo info)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPRecipeUtility.GetStorageProvider();
				return RecipeMetadata.CreateFromSiteScriptMetadata(storageProvider.CreateSiteScript(SiteScriptCreationInfo.CreateFromRecipeCreationInfo(info)));
			}
			throw new SecurityException();
		}

		// Token: 0x0601555F RID: 87391 RVA: 0x00835EAC File Offset: 0x008340AC
		[ClientCallableMethod(Name = "DeleteRecipe", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void DeleteRecipe(Guid guid)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPRecipeUtility.GetStorageProvider();
				storageProvider.DeleteSiteScript(guid);
				return;
			}
			throw new SecurityException();
		}

		// Token: 0x06015560 RID: 87392 RVA: 0x00835EF4 File Offset: 0x008340F4
		[ClientCallableMethod(Name = "GetRecipes", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static List<RecipeMetadata> GetRecipes()
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			IStorageProvider storageProvider = SPRecipeUtility.GetStorageProvider();
			SiteScriptMetadata[] siteScripts = storageProvider.GetSiteScripts();
			if (siteScripts == null)
			{
				return null;
			}
			List<RecipeMetadata> list = new List<RecipeMetadata>(siteScripts.Length);
			foreach (SiteScriptMetadata siteScriptMetadata in siteScripts)
			{
				list.Add(RecipeMetadata.CreateFromSiteScriptMetadata(siteScriptMetadata));
			}
			return list;
		}

		// Token: 0x06015561 RID: 87393 RVA: 0x00835F64 File Offset: 0x00834164
		[ClientCallableMethod(Name = "GetFormulaMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static FormulaMetadata GetFormulaMetadata(Guid formulaGuid)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				IStorageProvider storageProvider = SPRecipeUtility.GetStorageProvider();
				return FormulaMetadata.CreateFromSiteDesignMetadata(storageProvider.GetSiteDesignMetadata(formulaGuid));
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x06015562 RID: 87394 RVA: 0x00835FA4 File Offset: 0x008341A4
		[ClientCallableMethod(Name = "CreateFormula", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static FormulaMetadata CreateFormula([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] FormulaCreationInfo info)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPRecipeUtility.GetStorageProvider();
				return FormulaMetadata.CreateFromSiteDesignMetadata(storageProvider.CreateSiteDesign(SiteDesignCreationInfo.CreateFromFormulaCreationInfo(info)));
			}
			throw new SecurityException();
		}

		// Token: 0x06015563 RID: 87395 RVA: 0x00835FF4 File Offset: 0x008341F4
		[ClientCallableMethod(Name = "DeleteFormula", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void DeleteFormula(Guid guid)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPRecipeUtility.GetStorageProvider();
				storageProvider.DeleteSiteDesign(guid);
				return;
			}
			throw new SecurityException();
		}

		// Token: 0x06015564 RID: 87396 RVA: 0x0083603C File Offset: 0x0083423C
		[ClientCallableMethod(Name = "GetFormulas", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static List<FormulaMetadata> GetFormulas()
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			IStorageProvider storageProvider = SPRecipeUtility.GetStorageProvider();
			SiteDesignMetadata[] filteredSiteDesigns = storageProvider.GetFilteredSiteDesigns();
			if (filteredSiteDesigns == null)
			{
				return null;
			}
			List<FormulaMetadata> list = new List<FormulaMetadata>(filteredSiteDesigns.Length);
			foreach (SiteDesignMetadata siteDesignMetadata in filteredSiteDesigns)
			{
				list.Add(FormulaMetadata.CreateFromSiteDesignMetadata(siteDesignMetadata));
			}
			return list;
		}

		// Token: 0x06015565 RID: 87397 RVA: 0x008360AC File Offset: 0x008342AC
		[ClientCallableMethod(Name = "ValidatePendingWebTemplateExtension", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static bool ValidatePendingWebTemplateExtension()
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPRecipesUtility.ValidatePendingWebTemplateExtension", TaggingUtilities.ReserveTag(24446980U), TaggingUtilities.ReserveTag(24446981U), TaggingUtilities.ReserveTag(24446982U), SPLogType.Engagement, null))
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						try
						{
							SPWeb web = SPContext.Current.Web;
							if (!web.HasPendingWebTemplateExtension)
							{
								spreliabilityMonitor.Success(null);
								return false;
							}
							if (!SPKillSwitch.IsActivated(SPRecipeUtility.ValidatePendingWebTemplateExtensionWorkaroundGuid, "11/7/2017", "ValidatePendingWebTemplateExtension Workaround") && SPContext.Current.Web.Features[SPRecipeUtility.WebTemplateExtensionsFeatureId] != null)
							{
								web.HasPendingWebTemplateExtension = false;
								web.Update();
								spreliabilityMonitor.Success(null);
								return false;
							}
							if (WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(web) != Guid.Empty)
							{
								spreliabilityMonitor.Success(null);
								return true;
							}
							SiteDesignMetadata defaultSiteDesign = SPRecipeUtility.GetStorageProvider().GetDefaultSiteDesign(web);
							if (defaultSiteDesign == null)
							{
								web.HasPendingWebTemplateExtension = false;
								web.Update();
								spreliabilityMonitor.Success(null);
								return false;
							}
							WebTemplateExtensionIdUtility.SetWebTemplateExtensionId(web, defaultSiteDesign.Id);
							web.Update();
							spreliabilityMonitor.Success(null);
							return true;
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24446983U), ex, null);
							throw;
						}
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x06015566 RID: 87398 RVA: 0x00836264 File Offset: 0x00834464
		private static Guid GetSiteSubscriptionId()
		{
			SPSite site = SPContext.Current.Web.Site;
			if (site.SiteSubscription == null)
			{
				return Guid.Empty;
			}
			return site.SiteSubscription.Id;
		}

		// Token: 0x06015567 RID: 87399 RVA: 0x008362A0 File Offset: 0x008344A0
		private static IStorageProvider GetStorageProvider()
		{
			IStorageProvider storageProvider = new StorageProvider(SPRecipeUtility.GetSiteSubscriptionId());
			if (storageProvider == null)
			{
				throw new InvalidOperationException();
			}
			return storageProvider;
		}

		// Token: 0x0400DDA2 RID: 56738
		private static readonly Guid WebTemplateExtensionsFeatureId = Guid.Parse("de12eebe-9114-4a4a-b7da-7585dc36a907");

		// Token: 0x0400DDA3 RID: 56739
		private static readonly Guid ValidatePendingWebTemplateExtensionWorkaroundGuid = new Guid("b3ce5b56-fa0c-43b0-a3f0-d3b551ac132d");
	}
}

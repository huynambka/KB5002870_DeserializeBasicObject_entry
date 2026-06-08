using System;
using System.Collections.Generic;
using System.IO;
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
	// Token: 0x020021FB RID: 8699
	[ClientCallableType(Name = "SiteScriptUtility", ServerTypeId = "bf89bd43-b0cf-4dab-ab0c-1a55b0d898a8", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static class SPSiteScriptUtility
	{
		// Token: 0x06015569 RID: 87401 RVA: 0x008362E4 File Offset: 0x008344E4
		[ClientCallableMethod(Name = "GetSiteScriptMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static SiteScriptMetadata GetSiteScriptMetadata(Guid id)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				return storageProvider.GetSiteScriptMetadata(id);
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x0601556A RID: 87402 RVA: 0x0083631C File Offset: 0x0083451C
		[ClientCallableMethod(Name = "CreateSiteScript", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static SiteScriptMetadata CreateSiteScript([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SiteScriptCreationInfo info)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				return storageProvider.CreateSiteScript(info);
			}
			throw new SecurityException();
		}

		// Token: 0x0601556B RID: 87403 RVA: 0x00836364 File Offset: 0x00834564
		[ClientCallableMethod(Name = "DeleteSiteScript", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void DeleteSiteScript(Guid id)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				storageProvider.DeleteSiteScript(id);
				return;
			}
			throw new SecurityException();
		}

		// Token: 0x0601556C RID: 87404 RVA: 0x008363AC File Offset: 0x008345AC
		[ClientCallableMethod(Name = "GetSiteScripts", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static List<SiteScriptMetadata> GetSiteScripts()
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
			SiteScriptMetadata[] siteScripts = storageProvider.GetSiteScripts();
			if (siteScripts == null)
			{
				return null;
			}
			return new List<SiteScriptMetadata>(siteScripts);
		}

		// Token: 0x0601556D RID: 87405 RVA: 0x008363F0 File Offset: 0x008345F0
		[ClientCallableMethod(Name = "GetSiteDesignMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static SiteDesignMetadata GetSiteDesignMetadata(Guid id)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				return storageProvider.GetSiteDesignMetadata(id);
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x0601556E RID: 87406 RVA: 0x00836428 File Offset: 0x00834628
		[ClientCallableMethod(Name = "CreateSiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static SiteDesignMetadata CreateSiteDesign([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] SiteDesignCreationInfo info)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				return storageProvider.CreateSiteDesign(info);
			}
			throw new SecurityException();
		}

		// Token: 0x0601556F RID: 87407 RVA: 0x00836470 File Offset: 0x00834670
		[ClientCallableMethod(Name = "DeleteSiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void DeleteSiteDesign(Guid id)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				storageProvider.DeleteSiteDesign(id);
				return;
			}
			throw new SecurityException();
		}

		// Token: 0x06015570 RID: 87408 RVA: 0x008364B8 File Offset: 0x008346B8
		[ClientCallableMethod(Name = "GetSiteDesigns", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static List<SiteDesignMetadata> GetSiteDesigns()
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
			SiteDesignMetadata[] filteredSiteDesigns = storageProvider.GetFilteredSiteDesigns();
			if (filteredSiteDesigns == null)
			{
				return null;
			}
			return new List<SiteDesignMetadata>(filteredSiteDesigns);
		}

		// Token: 0x06015571 RID: 87409 RVA: 0x008364FC File Offset: 0x008346FC
		[ClientCallableMethod(Name = "ValidatePendingWebTemplateExtension", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static bool ValidatePendingWebTemplateExtension()
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteScriptsUtility.ValidatePendingWebTemplateExtension", TaggingUtilities.ReserveTag(25248198U), TaggingUtilities.ReserveTag(25248199U), TaggingUtilities.ReserveTag(25248200U), SPLogType.Engagement, null))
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
							if (!SPKillSwitch.IsActivated(SPSiteScriptUtility.ValidatePendingWebTemplateExtensionWorkaroundGuid, "11/7/2017", "ValidatePendingWebTemplateExtension Workaround") && SPContext.Current.Web.Features[SPSiteScriptUtility.WebTemplateExtensionsFeatureId] != null)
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
							SiteDesignMetadata defaultSiteDesign = SPSiteScriptUtility.GetStorageProvider().GetDefaultSiteDesign(web);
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
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25248201U), ex, null);
							throw;
						}
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x06015572 RID: 87410 RVA: 0x008366B4 File Offset: 0x008348B4
		[ClientCallableMethod(Name = "ApplyImplicitSiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static bool ApplyImplicitSiteDesign()
		{
			if (!SPKillSwitch.IsActivated(SPSiteScriptUtility.ApplyImplicitSiteDesignViaRESTKillswitchGuid, "7/9/2017", "ApplyImplicitSiteDesign via REST"))
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SiteScriptsUtility.ApplyImplicitSiteDesign", TaggingUtilities.ReserveTag(25248202U), TaggingUtilities.ReserveTag(25248203U), TaggingUtilities.ReserveTag(25248204U), SPLogType.Engagement, null))
					{
						try
						{
							using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
							{
								Guid webTemplateExtensionId = WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(SPContext.Current.Web);
								if (webTemplateExtensionId == Guid.Empty)
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25248205U), "SiteScriptsUtility.ApplyImplicitSiteDesign: No SiteDesign set", null);
									throw new InvalidOperationException();
								}
								if (SPContext.Current.Web.Features[SPSiteScriptUtility.WebTemplateExtensionsFeatureId] != null)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25248206U), "SiteScriptsUtility.ApplyImplicitSiteDesign: Feature already activated", null);
									return false;
								}
								SPContext.Current.Web.Features.Add(SPSiteScriptUtility.WebTemplateExtensionsFeatureId, true);
								spreliabilityMonitor.Success(null);
								return true;
							}
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25248207U), ex, null);
							throw;
						}
					}
				}
				throw new SPExperimentalFeatureException();
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x06015573 RID: 87411 RVA: 0x00836828 File Offset: 0x00834A28
		internal static bool ScheduleSiteDesign(SPWeb web, Guid siteDesignId)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SiteScriptsUtility.ScheduleSiteDesign", TaggingUtilities.ReserveTag(37065618U), TaggingUtilities.ReserveTag(37065619U), TaggingUtilities.ReserveTag(37065620U), SPLogType.Engagement, null))
			{
				try
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						if (WebTemplateExtensionsFeatureReceiver.IsProgressListCreated(web))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37065621U), "SiteScriptsUtility.ScheduleSiteDesign: Progress list was created", null);
							return false;
						}
						if (siteDesignId == Guid.Empty)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37065622U), "SiteScriptsUtility.ScheduleSiteDesign: No SiteDesign set", null);
							return true;
						}
						WebTemplateExtensionIdUtility.SetWebTemplateExtensionId(web, siteDesignId);
						if (web.Features[SPSiteScriptUtility.WebTemplateExtensionsFeatureId] != null)
						{
							web.Features.Remove(SPSiteScriptUtility.WebTemplateExtensionsFeatureId);
						}
						web.HasPendingWebTemplateExtension = true;
						web.Update();
						spreliabilityMonitor.Success(null);
						return true;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(37065623U), ex, null);
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06015574 RID: 87412 RVA: 0x00836954 File Offset: 0x00834B54
		[ClientCallableMethod(Name = "GrantSiteDesignRights", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void GrantSiteDesignRights(Guid id, string[] principalNames, SiteDesignPrincipalRights grantedRights)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				storageProvider.GrantSiteDesignRights(id, principalNames, grantedRights);
				return;
			}
			throw new SecurityException();
		}

		// Token: 0x06015575 RID: 87413 RVA: 0x0083699C File Offset: 0x00834B9C
		[ClientCallableMethod(Name = "RevokeSiteDesignRights", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void RevokeSiteDesignRights(Guid id, string[] principalNames)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				storageProvider.RevokeSiteDesignRights(id, principalNames);
				return;
			}
			throw new SecurityException();
		}

		// Token: 0x06015576 RID: 87414 RVA: 0x008369E4 File Offset: 0x00834BE4
		[ClientCallableMethod(Name = "GetSiteDesignRights", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static List<SiteDesignPrincipal> GetSiteDesignRights(Guid id)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				return new List<SiteDesignPrincipal>(storageProvider.GetSiteDesignRights(id));
			}
			throw new SecurityException();
		}

		// Token: 0x06015577 RID: 87415 RVA: 0x00836A30 File Offset: 0x00834C30
		[ClientCallableMethod(Name = "UpdateSiteScript", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static SiteScriptMetadata UpdateSiteScript(SiteScriptMetadata updateInfo)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				return storageProvider.UpdateSiteScript(updateInfo);
			}
			throw new SecurityException();
		}

		// Token: 0x06015578 RID: 87416 RVA: 0x00836A78 File Offset: 0x00834C78
		[ClientCallableMethod(Name = "UpdateSiteScriptContent", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static SiteScriptMetadata UpdateSiteScriptContent([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] SiteScriptUpdateInfo updateInfo)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (!SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				throw new SecurityException();
			}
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
			IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
			return storageProvider.UpdateSiteScript(new SiteScriptMetadata(updateInfo.Title, updateInfo.Version, updateInfo.Description, updateInfo.Id, text));
		}

		// Token: 0x06015579 RID: 87417 RVA: 0x00836B4C File Offset: 0x00834D4C
		[ClientCallableMethod(Name = "UpdateSiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static SiteDesignMetadata UpdateSiteDesign(SiteDesignMetadata updateInfo)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions))
			{
				throw new SPExperimentalFeatureException();
			}
			if (SPSiteScriptUtility.IsCurrentUserTenantAdministrator())
			{
				IStorageProvider storageProvider = SPSiteScriptUtility.GetStorageProvider();
				return storageProvider.UpdateSiteDesign(updateInfo);
			}
			throw new SecurityException();
		}

		// Token: 0x0601557A RID: 87418 RVA: 0x00836B91 File Offset: 0x00834D91
		[ClientCallableMethod(Name = "ApplySiteDesign", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static List<SiteScriptActionResult> ApplySiteDesign(string webUrl, Guid siteDesignId)
		{
			return SPSiteScriptUtility.ApplySiteDesign(webUrl, siteDesignId, null);
		}

		// Token: 0x0601557B RID: 87419 RVA: 0x00836B9C File Offset: 0x00834D9C
		internal static List<SiteScriptActionResult> ApplySiteDesign(string webUrl, Guid siteDesignId, string trigger)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebTemplateExtensions) && !SPKillSwitch.IsActivated(SPSiteScriptUtility.ApplySiteDesignKillSwitchGuid, "1/10/2018", "ApplySiteDesign"))
			{
				bool flag = false;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SiteScriptUtility.ApplySiteDesignInternal", TaggingUtilities.ReserveTag(34719139U), TaggingUtilities.ReserveTag(34719168U), TaggingUtilities.ReserveTag(34719169U), SPLogType.Engagement, null))
				{
					try
					{
						using (SPSite spsite = new SPSite(webUrl))
						{
							using (SPWeb spweb = spsite.OpenWeb())
							{
								if (ShortcutLink.IsSameSubscriptionAsContext(spsite) && (SPTenantAdmin.IsCurrentUserTenantAdministrator() || spweb.CurrentUser.IsSiteAdmin))
								{
									if (spweb.WebTemplateId == 64 || spweb.WebTemplateId == 68 || SPSiteScriptUtility.IsRunningOnDevBox())
									{
										using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
										{
											SiteDesignMetadata siteDesignMetadata;
											try
											{
												siteDesignMetadata = new StorageProvider(spsite.SafeSubScriptionId).GetSiteDesignMetadata(siteDesignId);
											}
											catch (FileNotFoundException ex)
											{
												flag = true;
												spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34719170U), ex, null);
												throw;
											}
											if (WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(spweb) == Guid.Empty)
											{
												WebTemplateExtensionIdUtility.SetWebTemplateExtensionId(spweb, siteDesignId);
												spweb.Update();
											}
											WebTemplateExtensionsFeatureReceiver.EnsureProgressList(spweb);
											ExecutionEngine executionEngine = new ExecutionEngine();
											executionEngine.RunSiteDesign(spweb, siteDesignMetadata, trigger);
											List<SiteScriptActionResult> list = new List<SiteScriptActionResult>(executionEngine.ProgressMonitor.ProgressWriter.ActionResults);
											spreliabilityMonitor.Success(null);
											return list;
										}
									}
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34719171U), "SiteScriptUtility.ApplySiteDesignInternal: Invalid web template", null);
									flag = true;
									throw new ArgumentException("webUrl");
								}
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34719172U), "SiteScriptUtility.ApplySiteDesignInternal: Forbidden", null);
								flag = true;
								throw new SecurityException();
							}
						}
					}
					catch (Exception ex2)
					{
						if (!flag)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34719173U), ex2, null);
						}
						throw;
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x0601557C RID: 87420 RVA: 0x00836E1C File Offset: 0x0083501C
		private static bool IsCurrentUserTenantAdministrator()
		{
			if (!SPKillSwitch.IsActivated(SPSiteScriptUtility.IsCurrentUserTenantAdministratorKillSwitchGuid, "1/10/2018", "IsCurrentUserTenantAdministrator"))
			{
				return SPGlobal.IsSPO && SPTenantAdmin.IsCurrentUserTenantAdministrator();
			}
			return SPTenantAdmin.IsCurrentUserTenantAdministrator();
		}

		// Token: 0x0601557D RID: 87421 RVA: 0x00836E48 File Offset: 0x00835048
		private static bool IsRunningOnDevBox()
		{
			return (SPKillSwitch.IsActivated(SPSiteScriptUtility.IsRunningOnDevBoxKillSwitchGuid, "1/22/2018", "IsRunningOnDevBox") || SPGlobal.IsSPO) && false;
		}

		// Token: 0x0601557E RID: 87422 RVA: 0x00836E6C File Offset: 0x0083506C
		private static Guid GetSiteSubscriptionId()
		{
			SPSite site = SPContext.Current.Web.Site;
			if (site.SiteSubscription == null)
			{
				return Guid.Empty;
			}
			return site.SiteSubscription.Id;
		}

		// Token: 0x0601557F RID: 87423 RVA: 0x00836EA8 File Offset: 0x008350A8
		private static IStorageProvider GetStorageProvider()
		{
			IStorageProvider storageProvider = new StorageProvider(SPSiteScriptUtility.GetSiteSubscriptionId());
			if (storageProvider == null)
			{
				throw new InvalidOperationException();
			}
			return storageProvider;
		}

		// Token: 0x0400DDA4 RID: 56740
		private static readonly Guid ValidatePendingWebTemplateExtensionWorkaroundGuid = new Guid("b3ce5b56-fa0c-43b0-a3f0-d3b551ac132d");

		// Token: 0x0400DDA5 RID: 56741
		private static readonly Guid ApplyImplicitSiteDesignViaRESTKillswitchGuid = new Guid("cee01719-5ba2-4eea-9128-9d16e0b4de86");

		// Token: 0x0400DDA6 RID: 56742
		private static readonly Guid WebTemplateExtensionsFeatureId = Guid.Parse("de12eebe-9114-4a4a-b7da-7585dc36a907");

		// Token: 0x0400DDA7 RID: 56743
		private static readonly Guid ApplySiteDesignKillSwitchGuid = new Guid("ea4cba56-7571-45d7-8e9c-4f9344ba2ff1");

		// Token: 0x0400DDA8 RID: 56744
		private static readonly Guid IsCurrentUserTenantAdministratorKillSwitchGuid = new Guid("6662b48a-a7be-4737-b3b3-585b4a736e54");

		// Token: 0x0400DDA9 RID: 56745
		private static readonly Guid IsRunningOnDevBoxKillSwitchGuid = new Guid("36173e4c-80ec-4706-825e-8d0f5743ab30");
	}
}

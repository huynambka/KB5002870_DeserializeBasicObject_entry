using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DAF RID: 7599
	internal class SPTargetWebDeploymentGroup : SPCopyUpgradeAppDeploymentGroup
	{
		// Token: 0x06012C74 RID: 76916 RVA: 0x007313FB File Offset: 0x0072F5FB
		public SPTargetWebDeploymentGroup()
		{
		}

		// Token: 0x06012C75 RID: 76917 RVA: 0x00731403 File Offset: 0x0072F603
		internal SPTargetWebDeploymentGroup(IEnumerable<SPAppPart> appParts)
			: base(appParts, new SPTargetWebAppDeploymentGroupTaskData())
		{
		}

		// Token: 0x06012C76 RID: 76918 RVA: 0x00731411 File Offset: 0x0072F611
		public override int GetEstimatedDurationMinutes()
		{
			return 5;
		}

		// Token: 0x06012C77 RID: 76919 RVA: 0x00731414 File Offset: 0x0072F614
		public override TaskSuccess Deploy()
		{
			bool flag = false;
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				Guid? guid;
				bool flag2;
				flag = this.InstallOrUpgrade(spsite, out guid, out flag2);
				if (flag && flag2)
				{
					flag = SPTargetWebDeploymentGroup.Swap(spsite, base.WebId, guid);
					bool flag3 = SPTargetWebDeploymentGroup.CleanupPreviousInstallData(spsite, base.WebId, guid);
					if (flag)
					{
						flag = flag3;
					}
				}
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(flag)
			{
				FailureReason = this.FailureReason
			};
		}

		// Token: 0x06012C78 RID: 76920 RVA: 0x007314A4 File Offset: 0x0072F6A4
		public override TaskSuccess Rollback()
		{
			bool flag = false;
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite == null)
			{
				flag = true;
			}
			else
			{
				using (spsite)
				{
					Guid guid = Guid.Empty;
					try
					{
						guid = SPTargetWebDeploymentGroup.GetSolutionIdFromAppInstanceId(spsite, base.WebId, base.AppInstanceId);
					}
					catch (FileNotFoundException)
					{
						return new BooleanTaskSuccess(true);
					}
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RemoveTargetWebSolution(new Guid?(spsite.ID), new Guid?(base.WebId), new Guid?(guid)))
					{
						spsite.SqlSession.ExecuteNonQuery(spsqlCommand);
						flag = spsqlCommand.ReturnValue == 0;
						if (!flag)
						{
							ULS.SendTraceTag(915033U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_RemoveTargetWebSolution Sql Error {0}. SolutionId {1}, WebId {2}", new object[] { spsqlCommand.ReturnValue, guid, base.WebId });
						}
					}
				}
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(flag);
		}

		// Token: 0x06012C79 RID: 76921 RVA: 0x007315D8 File Offset: 0x0072F7D8
		public override TaskSuccess SetReadOnly()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C7A RID: 76922 RVA: 0x007315E0 File Offset: 0x0072F7E0
		public override TaskSuccess UnSetReadOnly()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C7B RID: 76923 RVA: 0x007315E8 File Offset: 0x0072F7E8
		public override TaskSuccess CreateCopy()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C7C RID: 76924 RVA: 0x007315F0 File Offset: 0x0072F7F0
		public override TaskSuccess UpgradeCopy()
		{
			bool flag = false;
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				bool flag2 = false;
				Guid? guid;
				flag = this.InstallOrUpgrade(spsite, out guid, out flag2);
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(flag)
			{
				FailureReason = this.FailureReason
			};
		}

		// Token: 0x06012C7D RID: 76925 RVA: 0x00731658 File Offset: 0x0072F858
		public override TaskSuccess RollbackCreateOrUpgradeCopy()
		{
			bool flag = false;
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite == null)
			{
				flag = true;
			}
			else
			{
				using (spsite)
				{
					Guid solutionIdFromAppInstanceId = SPTargetWebDeploymentGroup.GetSolutionIdFromAppInstanceId(spsite, base.WebId, base.AppInstanceId);
					flag = SPTargetWebDeploymentGroup.CleanupPreviousInstallData(spsite, base.WebId, new Guid?(solutionIdFromAppInstanceId));
				}
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(flag);
		}

		// Token: 0x06012C7E RID: 76926 RVA: 0x007316D0 File Offset: 0x0072F8D0
		public override TaskSuccess Swap()
		{
			bool flag = false;
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				Guid solutionIdFromAppInstanceId = SPTargetWebDeploymentGroup.GetSolutionIdFromAppInstanceId(spsite, base.WebId, base.AppInstanceId);
				flag = SPTargetWebDeploymentGroup.Swap(spsite, base.WebId, new Guid?(solutionIdFromAppInstanceId));
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(flag);
		}

		// Token: 0x06012C7F RID: 76927 RVA: 0x00731740 File Offset: 0x0072F940
		public override TaskSuccess RollbackSwap()
		{
			bool flag = false;
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite == null)
			{
				flag = true;
			}
			else
			{
				using (spsite)
				{
					Guid solutionIdFromAppInstanceId = SPTargetWebDeploymentGroup.GetSolutionIdFromAppInstanceId(spsite, base.WebId, base.AppInstanceId);
					flag = SPTargetWebDeploymentGroup.RollbackSwap(spsite, base.WebId, new Guid?(solutionIdFromAppInstanceId));
				}
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(flag);
		}

		// Token: 0x06012C80 RID: 76928 RVA: 0x007317B8 File Offset: 0x0072F9B8
		public override TaskSuccess DeprovisionOriginal()
		{
			bool flag = false;
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				Guid solutionIdFromAppInstanceId = SPTargetWebDeploymentGroup.GetSolutionIdFromAppInstanceId(spsite, base.WebId, base.AppInstanceId);
				flag = SPTargetWebDeploymentGroup.CleanupPreviousInstallData(spsite, base.WebId, new Guid?(solutionIdFromAppInstanceId));
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(flag);
		}

		// Token: 0x06012C81 RID: 76929 RVA: 0x00731828 File Offset: 0x0072FA28
		public override TaskSuccess Restore()
		{
			ULS.SendTraceTag(1401561U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", new object[] { TaskContext.Current.ToString() });
			throw new NotImplementedException();
		}

		// Token: 0x06012C82 RID: 76930 RVA: 0x00731868 File Offset: 0x0072FA68
		public override TaskSuccess RollbackRestore()
		{
			base.PushContentDBErrorToContext();
			using (SPSite spsite = SPSite.TryGetSiteById(base.SiteId))
			{
				if (spsite != null)
				{
					base.SetRollbackRestoreSkippedFlag(false);
					using (SPWeb spweb = spsite.OpenWeb(base.WebId))
					{
						SPUserSolution spuserSolution = null;
						try
						{
							Guid solutionIdFromAppInstanceId = SPTargetWebDeploymentGroup.GetSolutionIdFromAppInstanceId(spweb, base.AppInstanceId);
							SPUserSolutionCollection solutions = spweb.Solutions;
							spuserSolution = solutions[solutionIdFromAppInstanceId];
						}
						catch (Exception)
						{
						}
						if (spuserSolution != null)
						{
							foreach (SPFeature spfeature in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(spuserSolution, spsite, spweb, true))
							{
								string displayName = spfeature.Definition.DisplayName;
								Guid definitionId = spfeature.DefinitionId;
								try
								{
									spfeature.Deactivate(spsite, spweb, true);
								}
								catch (Exception ex)
								{
									string @string = SPResource.GetString("DeactivateFeatureErrorInAppRevoke", new object[]
									{
										displayName,
										definitionId,
										base.AppInstanceId,
										spweb.ID,
										ex.ToString()
									});
									ULS.SendTraceTag(2360656U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, @string);
								}
							}
						}
						goto IL_01BC;
					}
				}
				if (base.IsSiteRecycled)
				{
					base.SetRollbackRestoreSkippedFlag(true);
					ULS.SendTraceTag(2762254U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is in recycle bin. InstanceId: {0}, SiteId : {1}", new object[] { base.AppInstanceId, base.SiteId });
				}
				else
				{
					base.SetRollbackRestoreSkippedFlag(false);
					ULS.SendTraceTag(2762255U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is deleted. InstanceId: {0}, SiteId : {1}", new object[] { base.AppInstanceId, base.SiteId });
				}
				IL_01BC:;
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x17005AD9 RID: 23257
		// (get) Token: 0x06012C83 RID: 76931 RVA: 0x00731AC0 File Offset: 0x0072FCC0
		internal override Guid DeploymentId
		{
			get
			{
				return new Guid("{9E7893CF-0C1A-4362-A8CB-5883DEB449B7}");
			}
		}

		// Token: 0x17005ADA RID: 23258
		// (get) Token: 0x06012C84 RID: 76932 RVA: 0x00731ACC File Offset: 0x0072FCCC
		// (set) Token: 0x06012C85 RID: 76933 RVA: 0x00731AD4 File Offset: 0x0072FCD4
		protected override ITaskData TaskState
		{
			get
			{
				return base.TaskState;
			}
			set
			{
				base.TaskState = value;
				SPTargetWebAppDeploymentGroupTaskData sptargetWebAppDeploymentGroupTaskData = value as SPTargetWebAppDeploymentGroupTaskData;
				if (sptargetWebAppDeploymentGroupTaskData != null)
				{
					this.IsClientSideSolution = sptargetWebAppDeploymentGroupTaskData.IsClientSideSolution;
				}
			}
		}

		// Token: 0x17005ADB RID: 23259
		// (get) Token: 0x06012C86 RID: 76934 RVA: 0x00731AFE File Offset: 0x0072FCFE
		// (set) Token: 0x06012C87 RID: 76935 RVA: 0x00731B08 File Offset: 0x0072FD08
		internal bool IsClientSideSolution
		{
			get
			{
				return this.m_isClientSideSolution;
			}
			set
			{
				this.m_isClientSideSolution = value;
				SPTargetWebAppDeploymentGroupTaskData sptargetWebAppDeploymentGroupTaskData = this.TaskState as SPTargetWebAppDeploymentGroupTaskData;
				if (sptargetWebAppDeploymentGroupTaskData != null)
				{
					sptargetWebAppDeploymentGroupTaskData.IsClientSideSolution = value;
				}
			}
		}

		// Token: 0x06012C88 RID: 76936 RVA: 0x00731B34 File Offset: 0x0072FD34
		private bool InstallOrUpgrade(SPSite site, out Guid? solutionId, out bool swapNeeded)
		{
			solutionId = null;
			swapNeeded = true;
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				using (SPWeb spweb = site.OpenWeb(base.WebId))
				{
					Guid solutionIdFromAppInstanceId = SPTargetWebDeploymentGroup.GetSolutionIdFromAppInstanceId(spweb, base.AppInstanceId);
					string text = this.GetProductTitleFromPackage(spappPackage);
					if (string.IsNullOrEmpty(text))
					{
						text = solutionIdFromAppInstanceId.ToString();
					}
					try
					{
						SPUserSolution spuserSolution = null;
						SPSolutionLevel spsolutionLevel = SPSolutionLevel.Installing;
						spuserSolution = this.GenerateAndActivateUserSolutionFromPackage(spweb, spappPackage, solutionIdFromAppInstanceId, text, spsolutionLevel);
						SPUserSolutionListFeatureDefinitionProvider spuserSolutionListFeatureDefinitionProvider = new SPUserSolutionListFeatureDefinitionProvider(new List<SPUserSolution> { spuserSolution }, site.CompatibilityLevel);
						SPFeatureDefinitionCollection featureDefinitions = spuserSolutionListFeatureDefinitionProvider.FeatureDefinitions;
						List<Guid> list = new List<Guid>();
						SPUserSolutionWebPartData spuserSolutionWebPartData = new SPUserSolutionWebPartData();
						foreach (SPFeatureDefinition spfeatureDefinition in featureDefinitions)
						{
							if (spfeatureDefinition.Scope != SPFeatureScope.Web)
							{
								base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
								throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotAddWebScopeSolutionToSiteScopeCollection", new object[0]));
							}
							spfeatureDefinition.ValidateDefinition(this.ValidationXsdPath);
							SPTargetWebDeploymentGroup.AddWebPartFileImportFiles(spweb, spfeatureDefinition, spuserSolution.SolutionId, spfeatureDefinition.FeatureId, spuserSolutionWebPartData);
							list.Add(spfeatureDefinition.Id);
						}
						byte[] webPartDataXml = spuserSolutionWebPartData.GetWebPartDataXml();
						if (webPartDataXml != null)
						{
							ULS.SendTraceTag(2418758U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Adding WebPartData. Job: {0} WebUrl: {1} Product: {2}", new object[] { base.JobId, spweb.Url, text });
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSolutionWebPartData(new Guid?(site.ID), new Guid?(base.WebId), new Guid?(spuserSolution.SolutionId), new int?((int)spuserSolution.SolutionLevel), spuserSolution.Signature, webPartDataXml))
							{
								site.SqlSession.ExecuteNonQuery(spsqlCommand);
								int returnValue = spsqlCommand.ReturnValue;
								if (returnValue != 0)
								{
									ULS.SendTraceTag(2418759U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_UpdateSolutionWebPartData  Sql Error {0}. Job: {1} WebUrl: {2} Product: {3}", new object[] { spsqlCommand.ReturnValue, base.JobId, spweb.Url, text });
									this.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, base.GetType(), "AppLifecycleError_TargetWeb_FailedToAddWebPartData");
									return false;
								}
							}
						}
						foreach (SPFeature spfeature in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(spuserSolution, site, spweb, true))
						{
							list.Remove(spfeature.DefinitionId);
							SPFeatureDefinition spfeatureDefinition2 = featureDefinitions[spfeature.DefinitionId];
							if (null != spfeatureDefinition2)
							{
								using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_CloneFeature(new Guid?(site.ID), new Guid?(base.WebId), new Guid?(spfeature.DefinitionId), new Guid?(spuserSolution.SolutionId), new Guid?(base.WebId), new int?((int)spfeature.SolutionLevel), new int?((int)spfeatureDefinition2.SPFeatureDefinitionContext.SolutionLevel)))
								{
									site.SqlSession.ExecuteNonQuery(spsqlCommand2);
									int returnValue2 = spsqlCommand2.ReturnValue;
									if (returnValue2 != 0)
									{
										ULS.SendTraceTag(2154720U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_CloneFeature Sql Error {0}. Job: {1} WebUrl: {2} Feature: {3} Product: {4}", new object[] { spsqlCommand2.ReturnValue, base.JobId, spweb.Url, spfeature.DefinitionId, text });
										this.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, base.GetType(), "AppLifecycleError_TargetWeb_FeatureClone");
										return false;
									}
								}
								SPFeature spfeature2 = new SPFeature(spfeatureDefinition2, null, spweb, spfeature.Version, null);
								IEnumerable<Exception> enumerable = spfeature2.Upgrade(false);
								string text2;
								if (!SPUserSolutionCollection.ValidateFeatureUpgradeSucceeded(spfeature2, enumerable, out text2))
								{
									base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_FeatureUpgrade");
									throw new SPException(text2);
								}
							}
						}
						foreach (Guid guid in list)
						{
							SPFeatureDefinition spfeatureDefinition3 = featureDefinitions[guid];
							SPFeatureCollection features = spweb.Features;
							features.AddInternal(spfeatureDefinition3, null, null, SPFeatureActivateFlags.Activate, false, false);
						}
						solutionId = new Guid?(spuserSolution.SolutionId);
					}
					catch (Exception ex)
					{
						string @string = SPResource.GetString("HostWebSolutionDeploymentError", new object[]
						{
							spweb.Url,
							text,
							solutionIdFromAppInstanceId,
							ex.ToString()
						});
						ULS.SendTraceTag(1439710U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, @string);
						throw new SPException(@string, ex);
					}
				}
			}
			return true;
		}

		// Token: 0x06012C89 RID: 76937 RVA: 0x007320DC File Offset: 0x007302DC
		private static bool CleanupPreviousInstallData(SPSite site, Guid webId, Guid? solutionId)
		{
			int num = 0;
			if (solutionId != null)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CleanUpPreviousSolutionInstallData(new Guid?(site.ID), new Guid?(webId), new Guid?(solutionId.Value)))
				{
					site.SqlSession.ExecuteNonQuery(spsqlCommand);
					num = spsqlCommand.ReturnValue;
					if (num != 0)
					{
						ULS.SendTraceTag(915038U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_CleanUpPreviousSolutionInstallData Sql Error {0}. SolutionId {1}, WebId {2}", new object[] { spsqlCommand.ReturnValue, solutionId, webId });
					}
				}
			}
			return num == 0;
		}

		// Token: 0x06012C8A RID: 76938 RVA: 0x00732198 File Offset: 0x00730398
		private static Guid GetSolutionIdFromAppInstanceId(SPSite site, Guid webId, Guid appInstanceId)
		{
			Guid solutionIdFromAppInstanceId;
			using (SPWeb spweb = site.OpenWeb(webId))
			{
				solutionIdFromAppInstanceId = SPTargetWebDeploymentGroup.GetSolutionIdFromAppInstanceId(spweb, appInstanceId);
			}
			return solutionIdFromAppInstanceId;
		}

		// Token: 0x06012C8B RID: 76939 RVA: 0x007321D4 File Offset: 0x007303D4
		private static Guid GetSolutionIdFromAppInstanceId(SPWeb web, Guid appInstanceId)
		{
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, appInstanceId);
			return appInstance.App.ProductId;
		}

		// Token: 0x06012C8C RID: 76940 RVA: 0x007321F4 File Offset: 0x007303F4
		private static bool Swap(SPSite site, Guid webId, Guid? solutionId)
		{
			int num = -1;
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_Common_ContentDatabase");
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_TargetWebSolutionSwap(new Guid?(site.ID), new Guid?(webId), new Guid?(solutionId.Value)))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
				num = spsqlCommand.ReturnValue;
				if (num != 0)
				{
					ULS.SendTraceTag(915039U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_TargetWebSolutionSwap Sql Error {0}. SolutionId {1}, WebId {2}", new object[] { spsqlCommand.ReturnValue, solutionId, webId });
				}
			}
			SPAppInstanceErrorTracker.PopErrorContext();
			return num == 0;
		}

		// Token: 0x06012C8D RID: 76941 RVA: 0x007322BC File Offset: 0x007304BC
		private static bool RollbackSwap(SPSite site, Guid webId, Guid? solutionId)
		{
			int num = -1;
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_Common_ContentDatabase");
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_TargetWebSolutionRollbackSwap(new Guid?(site.ID), new Guid?(webId), new Guid?(solutionId.Value)))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
				num = spsqlCommand.ReturnValue;
				if (num != 0)
				{
					ULS.SendTraceTag(2430917U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_TargetWebSolutionRollbackSwap Sql Error {0}. SolutionId {1}, WebId {2}", new object[] { spsqlCommand.ReturnValue, solutionId, webId });
				}
			}
			SPAppInstanceErrorTracker.PopErrorContext();
			return num == 0;
		}

		// Token: 0x06012C8E RID: 76942 RVA: 0x00732384 File Offset: 0x00730584
		private string GetProductTitleFromPackage(SPAppPackage appPackage)
		{
			string text = null;
			if (appPackage.AppManifest != null)
			{
				text = appPackage.AppManifest.Title;
			}
			return text;
		}

		// Token: 0x06012C8F RID: 76943 RVA: 0x007323A8 File Offset: 0x007305A8
		private SPUserSolution GenerateAndActivateUserSolutionFromPackage(SPWeb web, SPAppPackage appPackage, Guid productId, string solutionName, SPSolutionLevel solutionLevel)
		{
			SPUserSolution spuserSolution = null;
			string empty = string.Empty;
			if (Guid.Empty.Equals(productId))
			{
				base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_AppPackageValidation");
				throw SPUtility.GetStandardArgumentException("productId");
			}
			base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
			using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory(null, "HostSolution"))
			{
				temporaryDirectory.EnsureDirectoryExists();
				Dictionary<string, SPUserSolutionFile> dictionary = new Dictionary<string, SPUserSolutionFile>();
				List<SPFeatureAppPart> list = new List<SPFeatureAppPart>();
				foreach (SPAppPart spappPart in appPackage.AppParts)
				{
					SPFeatureAppPart spfeatureAppPart = spappPart as SPFeatureAppPart;
					if (spfeatureAppPart != null)
					{
						list.Add(spfeatureAppPart);
					}
				}
				if (list.Count > 0)
				{
					if (1 < list.Count && !appPackage.AppManifest.IsClientSideSolution)
					{
						base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_AppPackageValidation");
						string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipType", new object[] { "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature", 1, list.Count });
						throw new SPException(@string);
					}
					using (SHA256Managed sha256Managed = new SHA256Managed())
					{
						this.ExtractFeaturePartsToWsp(list, web, temporaryDirectory, sha256Managed, productId);
						sha256Managed.TransformFinalBlock(new byte[0], 0, 0);
						string text = Convert.ToBase64String(sha256Managed.Hash);
						base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
						if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
						{
							SPUserCodeAppHostWebSolutionPackage spuserCodeAppHostWebSolutionPackage = new SPUserCodeAppHostWebSolutionPackage(new Guid?(base.AppInstanceId), solutionName, text, temporaryDirectory.FullPath, temporaryDirectory.FullPath, null);
							spuserCodeAppHostWebSolutionPackage.IsClientSideSolution = this.IsClientSideSolution;
							spuserCodeAppHostWebSolutionPackage.Load();
							spuserSolution = spuserCodeAppHostWebSolutionPackage.GetSolutionFromPackage(SPFeatureDefinitionScope.Web, solutionLevel, null, web, true, out dictionary);
							base.PopErrorFromContext();
						}
						else
						{
							SPUserCodeSolutionPackage spuserCodeSolutionPackage = new SPUserCodeAppHostWebSolutionPackage(new Guid?(base.AppInstanceId), solutionName, text, temporaryDirectory.FullPath, temporaryDirectory.FullPath, null);
							spuserCodeSolutionPackage.Load();
							spuserSolution = spuserCodeSolutionPackage.GetSolutionFromPackage(SPFeatureDefinitionScope.Web, solutionLevel, null, web, true, out dictionary);
							base.PopErrorFromContext();
						}
					}
				}
				SPUserCodeSolutionPackage.AddToSolutionsTable(web.Site, spuserSolution, empty, -1, dictionary);
			}
			base.PopErrorFromContext();
			base.PushContentDBErrorToContext();
			SPUserSolutionCollection spuserSolutionCollection = new SPUserSolutionCollection(web, solutionLevel);
			SPUserSolution spuserSolution2 = spuserSolutionCollection[productId];
			base.PopErrorFromContext();
			return spuserSolution2;
		}

		// Token: 0x06012C90 RID: 76944 RVA: 0x00732640 File Offset: 0x00730840
		private void ExtractFeaturePartsToWsp(List<SPFeatureAppPart> featureAppParts, SPWeb web, TemporaryDirectory wspTempDir, SHA256Managed sha, Guid productId)
		{
			using (Stream stream = new MemoryStream())
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(stream, new XmlWriterSettings
				{
					NewLineHandling = NewLineHandling.Replace,
					Indent = true
				}))
				{
					xmlWriter.WriteStartDocument(true);
					xmlWriter.WriteStartElement("Solution", "http://schemas.microsoft.com/sharepoint/");
					xmlWriter.WriteAttributeString("SolutionId", productId.ToString());
					xmlWriter.WriteAttributeString("SharePointProductVersion", "15.0");
					xmlWriter.WriteStartElement("FeatureManifests", "http://schemas.microsoft.com/sharepoint/");
					foreach (SPFeatureAppPart spfeatureAppPart in featureAppParts)
					{
						SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, base.AppInstanceId);
						string text = this.ExtractFeaturePartToWsp(spfeatureAppPart, wspTempDir, sha, productId, appInstance);
						xmlWriter.WriteStartElement("FeatureManifest", "http://schemas.microsoft.com/sharepoint/");
						xmlWriter.WriteAttributeString("Location", text);
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				stream.Seek(0L, SeekOrigin.Begin);
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
				using (Stream stream2 = File.Create(wspTempDir.ConvertRelativePathToFullPath("manifest.xml")))
				{
					SPTargetWebDeploymentGroup.CopyStream(sha, stream, stream2);
				}
				base.PopErrorFromContext();
			}
		}

		// Token: 0x06012C91 RID: 76945 RVA: 0x007327F8 File Offset: 0x007309F8
		private void ValidateAppPartFeatureXsd(PackagePart appPart, Guid featureGuid)
		{
			using (Stream stream = appPart.GetStream())
			{
				XmlTextReader xmlTextReader = new XmlTextReader(stream);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				SPSolutionPackage.FeatureXmlValidationCallback featureXmlValidationCallback = new SPSolutionPackage.FeatureXmlValidationCallback(appPart.Uri.ToString(), featureGuid);
				base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
				SPUtility.XsdValidateXml(xmlTextReader, appPart.Uri.ToString(), this.ValidationXsdPath, null, new ValidationEventHandler(featureXmlValidationCallback.XmlValidationCallBack));
				base.PopErrorFromContext();
			}
		}

		// Token: 0x06012C92 RID: 76946 RVA: 0x00732880 File Offset: 0x00730A80
		private string ExtractFeaturePartToWsp(SPFeatureAppPart featureAppPart, TemporaryDirectory wspTempDir, SHA256Managed sha, Guid productId, SPAppInstance appInstance)
		{
			this.ValidateAppPartFeatureXsd(featureAppPart.FeatureFile, Guid.Empty);
			XmlDocument xmlDocument = new XmlDocument();
			using (Stream stream = featureAppPart.GetStream())
			{
				using (XmlReader xmlReader = XmlReader.Create(stream))
				{
					xmlDocument.Load(xmlReader);
				}
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			if (documentElement.HasChildNodes)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
				throw new SPException(SPResource.GetString("HostWebFeatureXmlCannotHaveChildren", new object[0]));
			}
			string text = SPUtility.XmlGetAttrVal(documentElement, "Id");
			Guid guid;
			if (!Guid.TryParse(text, out guid))
			{
				base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
				throw new SPException(SPResource.GetString("IllegalFeatureIdentifier", new object[]
				{
					text,
					featureAppPart.PathUri.ToString()
				}));
			}
			string text2 = guid.ToString("D");
			string text3 = Path.Combine(text2, "feature.xml");
			string text4 = wspTempDir.ConvertRelativePathToFullPath(text3);
			if (!SPUtility.IsSafeSetupPath(text3, true))
			{
				ULS.SendTraceTag(2360657U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Invalid feature.xml setup path {0} ", new object[] { text3 });
				base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
				throw new SPException(SPResource.GetString("InvalidFileName", new object[] { text3 }));
			}
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.NewLineHandling = NewLineHandling.Replace;
			xmlWriterSettings.Indent = true;
			using (Stream stream2 = new MemoryStream())
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(stream2, xmlWriterSettings))
				{
					xmlWriter.WriteStartDocument(true);
					xmlWriter.WriteStartElement("Feature", "http://schemas.microsoft.com/sharepoint/");
					if (documentElement.Attributes != null)
					{
						foreach (object obj in documentElement.Attributes)
						{
							XmlAttribute xmlAttribute = (XmlAttribute)obj;
							xmlWriter.WriteAttributeString(xmlAttribute.Name, xmlAttribute.Value);
						}
					}
					xmlWriter.WriteStartElement("ElementManifests", "http://schemas.microsoft.com/sharepoint/");
					if (featureAppPart.HasElementManifests())
					{
						Dictionary<string, PackagePart> elementManifests = featureAppPart.GetElementManifests();
						foreach (PackagePart packagePart in elementManifests.Values)
						{
							string text5 = this.ExtractElementPartToWsp(packagePart, wspTempDir, sha, productId, appInstance, guid, text2);
							string text6 = SPTargetWebDeploymentGroup.ConvertWspRelativePathToFeatureRelative(text2, text5);
							xmlWriter.WriteStartElement("ElementManifest", "http://schemas.microsoft.com/sharepoint/");
							xmlWriter.WriteAttributeString("Location", text6);
							xmlWriter.WriteEndElement();
						}
					}
					if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled() && this.IsClientSideSolution && featureAppPart.HasElementFiles())
					{
						Dictionary<string, PackagePart> fileManifests = featureAppPart.GetFileManifests();
						foreach (PackagePart packagePart2 in fileManifests.Values)
						{
							string text7 = this.ExtractElementFilePartToWsp(packagePart2, wspTempDir, sha, text2);
							string text8 = SPTargetWebDeploymentGroup.ConvertWspRelativePathToFeatureRelative(text2, text7);
							xmlWriter.WriteStartElement("ElementFile", "http://schemas.microsoft.com/sharepoint/");
							xmlWriter.WriteAttributeString("Location", text8);
							xmlWriter.WriteEndElement();
						}
					}
					if (featureAppPart.DefaultResources != null)
					{
						PackagePart defaultResources = featureAppPart.DefaultResources;
						this.AddResourceFileToFeature(defaultResources, wspTempDir, sha, text2, xmlWriter);
					}
					Dictionary<int, PackagePart> resourcesFiles = featureAppPart.ResourcesFiles;
					if (resourcesFiles != null)
					{
						foreach (PackagePart packagePart3 in resourcesFiles.Values)
						{
							this.AddResourceFileToFeature(packagePart3, wspTempDir, sha, text2, xmlWriter);
						}
					}
					xmlWriter.WriteEndElement();
					if (this.IsClientSideSolution && featureAppPart.HasElementUpgradeActions())
					{
						xmlWriter.WriteStartElement("UpgradeActions", "http://schemas.microsoft.com/sharepoint/");
						Dictionary<string, PackagePart> upgradeActionManifests = featureAppPart.GetUpgradeActionManifests();
						foreach (PackagePart packagePart4 in upgradeActionManifests.Values)
						{
							using (Stream stream3 = packagePart4.GetStream())
							{
								using (TextReader textReader = new StreamReader(stream3))
								{
									xmlWriter.WriteRaw(textReader.ReadToEnd());
								}
							}
						}
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
				}
				stream2.Seek(0L, SeekOrigin.Begin);
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
				Directory.CreateDirectory(Path.GetDirectoryName(text4));
				using (Stream stream4 = File.Create(text4))
				{
					SPTargetWebDeploymentGroup.CopyStream(sha, stream2, stream4);
				}
				base.PopErrorFromContext();
			}
			return text3;
		}

		// Token: 0x06012C93 RID: 76947 RVA: 0x00732E4C File Offset: 0x0073104C
		private string ExtractElementPartToWsp(PackagePart elementPart, TemporaryDirectory wspTempDir, SHA256Managed sha, Guid productId, SPAppInstance appInstance, Guid featureId, string featureWspRelativeDirectory)
		{
			this.ValidateAppPartFeatureXsd(elementPart, featureId);
			string localPathFromPathUri = SPPackageUtility.GetLocalPathFromPathUri(elementPart.Uri);
			string text;
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				if (this.IsClientSideSolution)
				{
					text = Path.Combine(featureWspRelativeDirectory, localPathFromPathUri);
				}
				else
				{
					string fileName = Path.GetFileName(localPathFromPathUri);
					text = Path.Combine(featureWspRelativeDirectory, fileName);
				}
			}
			else
			{
				string fileName2 = Path.GetFileName(localPathFromPathUri);
				text = Path.Combine(featureWspRelativeDirectory, fileName2);
			}
			string text2 = SPTargetWebDeploymentGroup.ExtractToWspLocation(sha, elementPart, wspTempDir, text);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader xmlReader = XmlReader.Create(text2))
			{
				xmlDocument.Load(xmlReader);
			}
			using (Stream stream = new MemoryStream())
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(stream, new XmlWriterSettings
				{
					NewLineHandling = NewLineHandling.Replace,
					Indent = true
				}))
				{
					xmlDocument.WriteTo(xmlWriter);
				}
				stream.Seek(0L, SeekOrigin.Begin);
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
				using (Stream stream2 = File.Create(text2))
				{
					SPTargetWebDeploymentGroup.CopyStream(sha, stream, stream2);
				}
				base.PopErrorFromContext();
			}
			return text;
		}

		// Token: 0x06012C94 RID: 76948 RVA: 0x00732FA0 File Offset: 0x007311A0
		private string ExtractElementFilePartToWsp(PackagePart elementPart, TemporaryDirectory wspTempDir, SHA256Managed sha, string featureWspRelativeDirectory)
		{
			string localPathFromPathUri = SPPackageUtility.GetLocalPathFromPathUri(elementPart.Uri);
			string text = Path.Combine(featureWspRelativeDirectory, localPathFromPathUri);
			SPTargetWebDeploymentGroup.ExtractToWspLocation(sha, elementPart, wspTempDir, text);
			return text;
		}

		// Token: 0x06012C95 RID: 76949 RVA: 0x00732FD0 File Offset: 0x007311D0
		private string ExtractResourceFileToWsp(PackagePart resourcePart, TemporaryDirectory wspTempDir, SHA256Managed sha, string featureFolderWspRelativeDirectory)
		{
			string localPathFromPathUri = SPPackageUtility.GetLocalPathFromPathUri(resourcePart.Uri);
			string text = Path.Combine("Resources", Path.GetFileName(localPathFromPathUri));
			string text2 = Path.Combine(featureFolderWspRelativeDirectory, text);
			SPTargetWebDeploymentGroup.ExtractToWspLocation(sha, resourcePart, wspTempDir, text2);
			return text2;
		}

		// Token: 0x06012C96 RID: 76950 RVA: 0x00733010 File Offset: 0x00731210
		private void AddResourceFileToFeature(PackagePart resourcePart, TemporaryDirectory wspTempDir, SHA256Managed sha, string featureFolderWspRelativeDirectory, XmlWriter featureXmlWriter)
		{
			string text = this.ExtractResourceFileToWsp(resourcePart, wspTempDir, sha, featureFolderWspRelativeDirectory);
			string text2 = SPTargetWebDeploymentGroup.ConvertWspRelativePathToFeatureRelative(featureFolderWspRelativeDirectory, text);
			featureXmlWriter.WriteStartElement("ElementFile", "http://schemas.microsoft.com/sharepoint/");
			featureXmlWriter.WriteAttributeString("Location", text2);
			featureXmlWriter.WriteEndElement();
		}

		// Token: 0x06012C97 RID: 76951 RVA: 0x00733058 File Offset: 0x00731258
		private static void AddWebPartFileImportFiles(SPWeb web, SPFeatureDefinition def, Guid solutionId, Guid featureId, SPUserSolutionWebPartData solutionWebPartData)
		{
			SPElementDefinitionCollection elementDefinitions = def.GetElementDefinitions(web.Locale);
			if (elementDefinitions != null)
			{
				foreach (object obj in ((IEnumerable)elementDefinitions))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					SPClientWebPartElement spclientWebPartElement = spelementDefinition as SPClientWebPartElement;
					if (spclientWebPartElement != null)
					{
						SPTargetWebDeploymentGroup.AddClientWebPartFileImportFile(spclientWebPartElement, solutionId, featureId, solutionWebPartData);
					}
				}
			}
		}

		// Token: 0x06012C98 RID: 76952 RVA: 0x007330CC File Offset: 0x007312CC
		private static void AddClientWebPartFileImportFile(SPClientWebPartElement clientWebPartElement, Guid solutionId, Guid featureId, SPUserSolutionWebPartData solutionWebPartData)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
				{
					NewLineHandling = NewLineHandling.Replace,
					ConformanceLevel = ConformanceLevel.Fragment,
					Indent = true
				}))
				{
					xmlWriter.WriteStartElement("webPart", "http://schemas.microsoft.com/WebPart/v3");
					xmlWriter.WriteStartElement("metaData", "http://schemas.microsoft.com/WebPart/v3");
					xmlWriter.WriteStartElement("type", "http://schemas.microsoft.com/WebPart/v3");
					xmlWriter.WriteAttributeString("name", typeof(ClientWebPart).AssemblyQualifiedName);
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
					xmlWriter.WriteStartElement("data", "http://schemas.microsoft.com/WebPart/v3");
					xmlWriter.WriteStartElement("properties", "http://schemas.microsoft.com/WebPart/v3");
					string name = clientWebPartElement.Name;
					Utility.WriteWebPartFileProperty(xmlWriter, "FeatureId", featureId.ToString());
					Utility.WriteWebPartFileProperty(xmlWriter, "WebPartName", name);
					string title = clientWebPartElement.Title;
					string description = clientWebPartElement.Description;
					Utility.WriteWebPartFileProperty(xmlWriter, "Title", string.IsNullOrEmpty(title) ? name : title);
					Utility.WriteWebPartFileProperty(xmlWriter, "Description", string.IsNullOrEmpty(description) ? name : description);
					Utility.WriteWebPartFileProperty(xmlWriter, "ProductId", solutionId.ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				string text = new StreamReader(memoryStream).ReadToEnd();
				solutionWebPartData.AddWebPartImportFile(text);
			}
		}

		// Token: 0x06012C99 RID: 76953 RVA: 0x00733280 File Offset: 0x00731480
		private static string ConvertWspRelativePathToFeatureRelative(string featureFolderWspRelativeDirectory, string wspRelativePath)
		{
			if (wspRelativePath.StartsWith(featureFolderWspRelativeDirectory, StringComparison.OrdinalIgnoreCase))
			{
				string text = wspRelativePath.Substring(featureFolderWspRelativeDirectory.Length);
				return text.TrimStart(new char[] { '\\' });
			}
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_TargetWeb_WebValidation");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureElementNotUnderFeaturesPath", new object[0]));
		}

		// Token: 0x06012C9A RID: 76954 RVA: 0x007332F0 File Offset: 0x007314F0
		private static string ExtractToWspLocation(SHA256Managed sha, PackagePart packagePart, TemporaryDirectory wspTempDir, string destWspRelative)
		{
			if (!SPUtility.IsSafeSetupPath(destWspRelative, true))
			{
				ULS.SendTraceTag(2360658U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Invalid feature element file setup path {0} ", new object[] { destWspRelative });
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_TargetWeb_WebValidation");
				throw new SPException(SPResource.GetString("InvalidFileName", new object[] { destWspRelative }));
			}
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_Common_FileSystem");
			string text = wspTempDir.ConvertRelativePathToFullPath(destWspRelative);
			using (Stream stream = packagePart.GetStream())
			{
				string directoryName = Path.GetDirectoryName(text);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				using (FileStream fileStream = File.Create(text))
				{
					SPTargetWebDeploymentGroup.CopyStream(sha, stream, fileStream);
				}
			}
			SPAppInstanceErrorTracker.PopErrorContext();
			return text;
		}

		// Token: 0x06012C9B RID: 76955 RVA: 0x007333E4 File Offset: 0x007315E4
		private static void CopyStream(SHA256Managed sha, Stream src, Stream dest)
		{
			int num = 256;
			byte[] array = new byte[num];
			for (int i = src.Read(array, 0, num); i > 0; i = src.Read(array, 0, num))
			{
				sha.TransformBlock(array, 0, array.Length, array, 0);
				dest.Write(array, 0, i);
			}
		}

		// Token: 0x17005ADC RID: 23260
		// (get) Token: 0x06012C9C RID: 76956 RVA: 0x00733430 File Offset: 0x00731630
		private string ValidationXsdPath
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_validationXsdPath))
				{
					if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
					{
						if (this.IsClientSideSolution)
						{
							this.m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebclientsidefeatures.xsd", 15);
						}
						else
						{
							this.m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebfeatures.xsd", 15);
						}
					}
					else
					{
						this.m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebfeatures.xsd", 15);
					}
				}
				return this.m_validationXsdPath;
			}
		}

		// Token: 0x0400C579 RID: 50553
		private string m_validationXsdPath;

		// Token: 0x0400C57A RID: 50554
		private SPAppInstanceErrorDetails FailureReason;

		// Token: 0x0400C57B RID: 50555
		private bool m_isClientSideSolution;
	}
}

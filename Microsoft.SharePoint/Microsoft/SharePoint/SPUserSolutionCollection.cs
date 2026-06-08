using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200123A RID: 4666
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserSolutionCollection : SPBaseCollection
	{
		// Token: 0x0600B8D1 RID: 47313 RVA: 0x004AFB11 File Offset: 0x004ADD11
		internal SPUserSolutionCollection(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_site = site;
			this.m_featDefScope = SPFeatureDefinitionScope.Site;
		}

		// Token: 0x0600B8D2 RID: 47314 RVA: 0x004AFB47 File Offset: 0x004ADD47
		internal SPUserSolutionCollection(SPWeb web)
			: this(web, SPSolutionLevel.Active)
		{
		}

		// Token: 0x0600B8D3 RID: 47315 RVA: 0x004AFB54 File Offset: 0x004ADD54
		internal SPUserSolutionCollection(SPWeb web, SPSolutionLevel solutionLevel)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_site = web.Site;
			this.m_web = web;
			this.m_featDefScope = SPFeatureDefinitionScope.Web;
			this.m_solutionLevel = solutionLevel;
		}

		// Token: 0x0600B8D4 RID: 47316 RVA: 0x004AFBA8 File Offset: 0x004ADDA8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPUserSolution Add(int solutionGalleryItemId)
		{
			if (SPFeatureDefinitionScope.Site != this.m_featDefScope)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotAddSiteScopeSolutionToWebScopeCollection", new object[0]));
			}
			this.EnsureSolutionData();
			SPList splist = null;
			SPWeb rootWeb = this.m_site.RootWeb;
			if (rootWeb != null)
			{
				splist = rootWeb.GetCatalog(SPListTemplateType.SolutionCatalog);
			}
			if (splist == null)
			{
				throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
			}
			SPListItemCollection items = splist.GetItems(new SPQuery
			{
				Query = "<Where><Eq><FieldRef Name='ID'/><Value Type='i4'>" + solutionGalleryItemId + "</Value></Eq></Where>",
				SingleItemId = solutionGalleryItemId,
				ViewFields = "<FieldRef Name='ID'/><FieldRef Name='SolutionId'/><FieldRef Name='SolutionHash'/>"
			});
			if (items.Count <= 0)
			{
				throw new ArgumentOutOfRangeException("solutionGalleryItemId");
			}
			SPListItem splistItem = items[0];
			string text = splistItem["SolutionId"] as string;
			string text2 = splistItem["SolutionHash"] as string;
			Guid guid = new Guid(text);
			SPUserSolution spuserSolution = this[guid];
			if (spuserSolution != null)
			{
				SPUserSolution.EnsureCurrentUserCanActivateSolution(this.m_site, spuserSolution.HasAssemblies);
			}
			if (spuserSolution != null && SPUtility.StsCompareStrings(spuserSolution.Signature, text2))
			{
				return spuserSolution;
			}
			return this.AddOrUpgrade(splistItem, spuserSolution);
		}

		// Token: 0x0600B8D5 RID: 47317 RVA: 0x004AFCE0 File Offset: 0x004ADEE0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPUserSolution Add(SPUserCodeSolutionPackage solutionPackage)
		{
			if (solutionPackage == null)
			{
				throw new ArgumentNullException("solutionPackage");
			}
			if (SPFeatureDefinitionScope.Web == this.m_featDefScope)
			{
				if (!solutionPackage.ValidAtWebScope)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotAddSiteScopeSolutionToWebScopeCollection", new object[0]));
				}
			}
			else if (!solutionPackage.ValidAtSiteScope)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotAddWebScopeSolutionToSiteScopeCollection", new object[0]));
			}
			this.EnsureSolutionData();
			SPUserSolution spuserSolution = this[solutionPackage.SolutionId];
			if (spuserSolution != null)
			{
				SPUserSolution.EnsureCurrentUserCanActivateSolution(this.m_site, spuserSolution.HasAssemblies);
			}
			if (spuserSolution != null && SPUtility.StsCompareStrings(spuserSolution.Signature, solutionPackage.SolutionHash))
			{
				return spuserSolution;
			}
			return this.AddOrUpgrade(solutionPackage, spuserSolution);
		}

		// Token: 0x0600B8D6 RID: 47318 RVA: 0x004AFD94 File Offset: 0x004ADF94
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Remove(SPUserSolution solution)
		{
			if (solution == null)
			{
				throw new ArgumentNullException("solution");
			}
			this.EnsureSolutionData();
			SPUserSolution spuserSolution = this[solution.SolutionId];
			if (spuserSolution == null || spuserSolution.Signature != solution.Signature)
			{
				throw new ArgumentOutOfRangeException("solution");
			}
			SPUserSolution.EnsureCurrentUserCanActivateSolution(this.m_site, spuserSolution.HasAssemblies);
			this.RemoveSolution(solution, true);
		}

		// Token: 0x0600B8D7 RID: 47319 RVA: 0x004AFDFC File Offset: 0x004ADFFC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPUserSolution[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index + i);
			}
		}

		// Token: 0x1700375A RID: 14170
		// (get) Token: 0x0600B8D8 RID: 47320 RVA: 0x004AFE38 File Offset: 0x004AE038
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureSolutionData();
				return this.m_userSolutionsList.Count;
			}
		}

		// Token: 0x0600B8D9 RID: 47321 RVA: 0x004AFE4B File Offset: 0x004AE04B
		internal override object ItemAtIndex(int iIndex)
		{
			this.EnsureSolutionData();
			return this.m_userSolutionsList[iIndex];
		}

		// Token: 0x1700375B RID: 14171
		// (get) Token: 0x0600B8DA RID: 47322 RVA: 0x004AFE5F File Offset: 0x004AE05F
		internal override bool IsDirty
		{
			get
			{
				return this.m_IsDirty;
			}
		}

		// Token: 0x0600B8DB RID: 47323 RVA: 0x004AFE67 File Offset: 0x004AE067
		internal override void Undirty()
		{
			this.m_IsDirty = false;
		}

		// Token: 0x1700375C RID: 14172
		// (get) Token: 0x0600B8DC RID: 47324 RVA: 0x004AFE70 File Offset: 0x004AE070
		internal SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x1700375D RID: 14173
		// (get) Token: 0x0600B8DD RID: 47325 RVA: 0x004AFE78 File Offset: 0x004AE078
		internal int SiteCompatibilityLevel
		{
			get
			{
				return this.m_site.CompatibilityLevel;
			}
		}

		// Token: 0x1700375E RID: 14174
		internal SPUserSolution this[int index]
		{
			get
			{
				return (SPUserSolution)this.ItemAtIndex(index);
			}
		}

		// Token: 0x1700375F RID: 14175
		public SPUserSolution this[Guid solutionId]
		{
			get
			{
				this.EnsureSolutionData();
				foreach (SPUserSolution spuserSolution in this.m_userSolutionsList)
				{
					if (spuserSolution.SolutionId.Equals(solutionId))
					{
						return spuserSolution;
					}
				}
				return null;
			}
		}

		// Token: 0x0600B8E0 RID: 47328 RVA: 0x004AFF00 File Offset: 0x004AE100
		private void RemoveSolution(SPUserSolution solution, bool deactivateFeatures)
		{
			if (deactivateFeatures)
			{
				this.RemoveFeatureInstances(solution);
			}
			this.RemoveSolutionDefinitions(solution);
			SPUserSolutionCollection.RemoveSolutionFromTable(this.m_site, solution);
			solution.FeatureDefinitionContext.Invalidate("manifest.xml");
			this.m_userSolutionsList.Remove(solution);
			solution.SetParent(null);
			this.m_IsDirty = true;
		}

		// Token: 0x0600B8E1 RID: 47329 RVA: 0x004AFF58 File Offset: 0x004AE158
		private void RemoveSolutionDefinitions(SPUserSolution solution)
		{
			SPFeatureDefinitionCollection existingFeatureDefinitions = this.GetExistingFeatureDefinitions();
			List<SPFeatureDefinition> featureDefinitionsInSolution = this.GetFeatureDefinitionsInSolution(solution);
			foreach (SPFeatureDefinition spfeatureDefinition in featureDefinitionsInSolution)
			{
				SPUserCodeFeatureDefinitionContext spuserCodeFeatureDefinitionContext = spfeatureDefinition.SPFeatureDefinitionContext as SPUserCodeFeatureDefinitionContext;
				try
				{
					spuserCodeFeatureDefinitionContext.AllowRemove = true;
					existingFeatureDefinitions.Remove(spfeatureDefinition.FeatureId, true);
				}
				finally
				{
					spuserCodeFeatureDefinitionContext.AllowRemove = false;
				}
			}
		}

		// Token: 0x0600B8E2 RID: 47330 RVA: 0x004AFFE8 File Offset: 0x004AE1E8
		internal SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature)
		{
			if (feature.FeatureDefinitionScope != this.m_featDefScope)
			{
				ULS.SendTraceTag(2238435U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Definition Scope Mismatch {0}.", new object[] { feature.DefinitionId });
				throw SPUtility.GetStandardArgumentException("feature");
			}
			if (feature.SolutionDelayLoadInformation == null)
			{
				ULS.SendTraceTag(2238464U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Attempt to create a solution in delay mode without proper data {0}.", new object[] { feature.DefinitionId });
				return null;
			}
			SPUserSolutionDelayLoadInformation solutionDelayLoadInformation = feature.SolutionDelayLoadInformation;
			if (this.m_userSolutionsList != null)
			{
				SPUserSolution spuserSolution = this[feature.SolutionId];
				if (spuserSolution != null && string.CompareOrdinal(spuserSolution.Signature, solutionDelayLoadInformation.SolutionHash) != 0)
				{
					spuserSolution = null;
				}
				return spuserSolution;
			}
			if (string.IsNullOrEmpty(solutionDelayLoadInformation.SolutionHash))
			{
				return null;
			}
			SPUserSolution spuserSolution2 = null;
			if (!this.m_delayLoadSolutions.TryGetValue(feature.SolutionId, out spuserSolution2))
			{
				spuserSolution2 = new SPUserSolution(solutionDelayLoadInformation.Name, feature.SolutionId, feature.SolutionWebId, feature.SolutionLevel, solutionDelayLoadInformation.AppInstanceId, feature.FeatureDefinitionScope, solutionDelayLoadInformation.SolutionHash, solutionDelayLoadInformation.Status, solutionDelayLoadInformation.HasAssemblies, solutionDelayLoadInformation.SolutionFlags, true, null, null);
				spuserSolution2.SetParent(this);
				this.m_delayLoadSolutions.Add(feature.SolutionId, spuserSolution2);
			}
			return spuserSolution2;
		}

		// Token: 0x0600B8E3 RID: 47331 RVA: 0x004B0130 File Offset: 0x004AE330
		internal void EnsureSolutionData()
		{
			if (this.m_userSolutionsList == null)
			{
				Dictionary<Guid, SPUserSolution> dictionary = new Dictionary<Guid, SPUserSolution>();
				if (this.m_site != null && this.m_site.UserSolutionActivated)
				{
					Guid? guid = null;
					if (SPFeatureDefinitionScope.Web == this.m_featDefScope)
					{
						guid = new Guid?(this.m_web.ID);
					}
					string resourceFileFeatureRelativePath = SPFeatureDefinition.GetResourceFileFeatureRelativePath(Thread.CurrentThread.CurrentUICulture);
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, (SPFeatureDefinitionScope.Web == this.m_featDefScope) ? this.m_web : new SPNoCheckSecurableObject()))
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSolutionsData(new Guid?(this.m_site.ID), guid, new int?((int)this.m_solutionLevel), resourceFileFeatureRelativePath))
						{
							using (SqlDataReader sqlDataReader = this.m_site.SqlSession.ExecuteReader(spsqlCommand))
							{
								while (sqlDataReader.Read())
								{
									string @string = sqlDataReader.GetString(0);
									Guid guid2 = sqlDataReader.GetGuid(1);
									Guid? guid3 = (sqlDataReader.IsDBNull(2) ? null : new Guid?(sqlDataReader.GetGuid(2)));
									SPSolutionLevel @int = (SPSolutionLevel)sqlDataReader.GetInt32(3);
									string string2 = sqlDataReader.GetString(4);
									int int2 = (int)sqlDataReader.GetInt16(5);
									bool @byte = sqlDataReader.GetByte(6) != 0;
									SPUserSolutionFlags int3 = (SPUserSolutionFlags)sqlDataReader.GetInt32(7);
									byte[] array = null;
									byte[] array2 = null;
									if (!sqlDataReader.IsDBNull(8))
									{
										long num = sqlDataReader.GetBytes(8, 0L, null, 0, 0);
										if (0L < num)
										{
											array = new byte[num];
											num = sqlDataReader.GetBytes(8, 0L, array, 0, (int)num);
										}
									}
									if (!sqlDataReader.IsDBNull(9))
									{
										long num = sqlDataReader.GetBytes(9, 0L, null, 0, 0);
										if (0L < num)
										{
											array2 = new byte[num];
											num = sqlDataReader.GetBytes(9, 0L, array2, 0, (int)num);
										}
									}
									SPUserSolution spuserSolution = null;
									if (!this.m_delayLoadSolutions.TryGetValue(guid2, out spuserSolution))
									{
										spuserSolution = new SPUserSolution(@string, guid2, guid, @int, guid3, this.m_featDefScope, string2, (SPUserSolutionStatus)int2, @byte, int3, true, null, null);
										spuserSolution.SetParent(this);
									}
									spuserSolution.SetContent(string2, array, array2, (SPUserSolutionStatus)int2, int3);
									dictionary.Add(guid2, spuserSolution);
								}
								sqlDataReader.NextResult();
								while (sqlDataReader.Read())
								{
									SPUserSolutionFile solutionFileFromDataReader = SPUserSolutionFile.GetSolutionFileFromDataReader(sqlDataReader);
									SPUserSolution spuserSolution2;
									if (dictionary.TryGetValue(solutionFileFromDataReader.SolutionId, out spuserSolution2))
									{
										spuserSolution2.AddSolutionFileToRequestCache(solutionFileFromDataReader);
									}
								}
							}
						}
					}
					foreach (SPUserSolution spuserSolution3 in dictionary.Values)
					{
						if (spuserSolution3.Flags.HasFlag(SPUserSolutionFlags.FormatSolutionFiles))
						{
							spuserSolution3.SetSolutionFileRequestCacheResouceRelativePath(resourceFileFeatureRelativePath);
						}
					}
				}
				List<SPUserSolution> list = new List<SPUserSolution>();
				foreach (SPUserSolution spuserSolution4 in dictionary.Values)
				{
					list.Add(spuserSolution4);
				}
				this.m_userSolutionsList = list;
			}
		}

		// Token: 0x0600B8E4 RID: 47332 RVA: 0x004B050C File Offset: 0x004AE70C
		private SPUserSolution AddOrUpgrade(SPListItem item, SPUserSolution existingSolution)
		{
			SPUserSolution spuserSolution = null;
			SPFileLevel level = item.File.Level;
			if (SPFileLevel.Published != level)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1439699U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "item", typeof(ArgumentException));
			}
			string solutionHash = item["SolutionHash"] as string;
			string solutionName = item["FileLeafRef"] as string;
			SPFile file = item.File;
			byte[] fileBytes = file.OpenBinary();
			int id = item.ID;
			SPUserCodeSolutionPackage solutionPackage = null;
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					solutionPackage = SPSolutionLanguagePack.CreateSolutionPackage(this.m_site.Request, solutionName, solutionHash, fileBytes);
				});
				spuserSolution = this.AddOrUpgrade(solutionPackage, id, existingSolution);
			}
			finally
			{
				if (solutionPackage != null)
				{
					SecurityContext.RunAsProcess(delegate
					{
						solutionPackage.CloseTempDirectory(true);
					});
				}
			}
			return spuserSolution;
		}

		// Token: 0x0600B8E5 RID: 47333 RVA: 0x004B0610 File Offset: 0x004AE810
		private SPUserSolution AddOrUpgrade(SPUserCodeSolutionPackage package, SPUserSolution existingSolution)
		{
			int num = -1;
			return this.AddOrUpgrade(package, num, existingSolution);
		}

		// Token: 0x0600B8E6 RID: 47334 RVA: 0x004B0628 File Offset: 0x004AE828
		private SPFeatureDefinitionCollection GetExistingFeatureDefinitions()
		{
			if (SPFeatureDefinitionScope.Web == this.m_featDefScope)
			{
				return this.m_web.FeatureDefinitions;
			}
			return this.m_site.FeatureDefinitions;
		}

		// Token: 0x0600B8E7 RID: 47335 RVA: 0x004B0CD0 File Offset: 0x004AEED0
		private SPUserSolution AddOrUpgrade(SPUserCodeSolutionPackage solutionPackage, int solutionGalleryItemId, SPUserSolution existingSolution)
		{
			SPUserSolution userSolution = null;
			SecurityContext.RunAsProcess(delegate
			{
				if (!SPSolutionValidationManager.IsValidSolution(this.m_site, this.m_web, solutionPackage, false))
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SolutionValidationFailed", new object[0]));
				}
				if (solutionPackage.WspSolutionDependencies.Count > 0)
				{
					string text = string.Empty;
					foreach (SPSolutionPackage.SolutionDependencies solutionDependencies in solutionPackage.WspSolutionDependencies)
					{
						if (solutionDependencies.SolutionId == Guid.Empty)
						{
							text = text + "\n\r" + SPResource.GetString("ActivationSolutionDependencyEmpty", new object[0]);
						}
						else
						{
							SPSolution spsolution = SPFarm.Local.Solutions[solutionDependencies.SolutionId];
							if (!(spsolution != null) || !spsolution.Deployed)
							{
								SPUserSolution spuserSolution = this[solutionDependencies.SolutionId];
								if (spuserSolution == null)
								{
									if (spsolution != null)
									{
										text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ActivationSolutionDependencyNotActivated", new object[0]), new object[]
										{
											solutionDependencies.SolutionId.ToString(),
											solutionDependencies.SolutionName
										});
									}
									else
									{
										text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ActivationSolutionDependencyNotFound", new object[0]), new object[]
										{
											solutionDependencies.SolutionId.ToString(),
											solutionDependencies.SolutionName
										});
									}
								}
								else
								{
									switch (spuserSolution.Status)
									{
									case SPUserSolutionStatus.Deactivated:
										text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ActivationSolutionDependencyNotActivated", new object[0]), new object[]
										{
											solutionDependencies.SolutionId.ToString(),
											solutionDependencies.SolutionName
										});
										break;
									case SPUserSolutionStatus.Disabled:
										text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ActivationSolutionDependencyDeactivated", new object[0]), new object[]
										{
											solutionDependencies.SolutionId.ToString(),
											solutionDependencies.SolutionName
										});
										break;
									}
								}
							}
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(894222U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, text, new object[0]));
						throw new SPException(text);
					}
				}
				string solutionValidatorsHash = SPUserCodeService.Local.SolutionValidatorsHash;
				Dictionary<string, SPUserSolutionFile> dictionary;
				userSolution = solutionPackage.GetSolutionFromPackage(this.m_featDefScope, this.m_solutionLevel, (SPFeatureDefinitionScope.Site == this.m_featDefScope) ? this.m_site : null, (SPFeatureDefinitionScope.Web == this.m_featDefScope) ? this.m_web : null, true, out dictionary);
				if (userSolution != null)
				{
					SPUserSolutionCollection.EnsureSandboxedCodeActivation(userSolution, this.m_site);
					if (existingSolution != null)
					{
						ULS.SendTraceTag(894224U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "removing feature definitions and instances in existing solution {0}", new object[] { existingSolution.SolutionId }));
						this.RemoveSolution(existingSolution, false);
					}
					try
					{
						SPUserCodeSolutionPackage.AddToSolutionsTable(this.m_site, userSolution, solutionValidatorsHash, solutionGalleryItemId, dictionary);
						if (userSolution.HasAssemblies)
						{
							ULS.SendTraceTag(7455766U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activating solution {0} WITH assemblies in site {1} in site subscription {2}", new object[]
							{
								userSolution.SolutionId,
								this.m_site.ID,
								(this.m_site.SiteSubscription == null) ? "<none>" : this.m_site.SiteSubscription.Id.ToString()
							});
							SPUserEngagement.WriteLog("ActivationHasAssemblies", new Dictionary<string, object>
							{
								{ "SolutionID", userSolution.SolutionId },
								{ "SolutionHash", userSolution.Signature },
								{ "SolutionName", userSolution.Name }
							});
						}
						else
						{
							ULS.SendTraceTag(7455767U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activating solution {0} WITHOUT assemblies in site {1} in site subscription {2}", new object[]
							{
								userSolution.SolutionId,
								this.m_site.ID,
								(this.m_site.SiteSubscription == null) ? "<none>" : this.m_site.SiteSubscription.Id.ToString()
							});
							SPUserEngagement.WriteLog("ActivationHasNoAssemblies", new Dictionary<string, object>
							{
								{ "SolutionID", userSolution.SolutionId },
								{ "SolutionHash", userSolution.Signature },
								{ "SolutionName", userSolution.Name }
							});
						}
						userSolution.SetParent(this);
						solutionPackage.AddFeatureDefinitions(this.m_site, this.m_web, false, userSolution);
					}
					catch
					{
						if (userSolution != null)
						{
							userSolution.SetParent(null);
						}
						SPUserSolutionCollection.RemoveSolutionFromTable(this.m_site, userSolution);
						throw;
					}
					if (SPFeatureDefinitionScope.Site == this.m_featDefScope)
					{
						SPSolutionResourceUsageLog.UpdateResourceUsageForSolution(this.m_site.ID, userSolution.SolutionId);
					}
				}
			});
			if (userSolution != null)
			{
				this.m_userSolutionsList.Add(userSolution);
				userSolution.SetParent(this);
				this.m_IsDirty = true;
				if (SPFeatureDefinitionScope.Web == this.m_featDefScope)
				{
					this.m_web.ClearFeatures();
				}
				else
				{
					this.m_site.ClearFeatures();
				}
				this.UpgradeActiveSolutionFeatures(userSolution, true);
			}
			return userSolution;
		}

		// Token: 0x0600B8E8 RID: 47336 RVA: 0x004B0D78 File Offset: 0x004AEF78
		internal static void RemoveSolutionFromTable(SPSite site, SPUserSolution solution)
		{
			ULS.SendTraceTag(894229U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "removing solution {0} from solutions table", new object[] { solution.SolutionId }));
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RemoveSolution(new Guid?(site.ID), solution.SolutionWebId, new Guid?(solution.SolutionId), new int?((int)solution.SolutionLevel), solution.Signature))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			solution.Status = SPUserSolutionStatus.Deactivated;
		}

		// Token: 0x0600B8E9 RID: 47337 RVA: 0x004B0E24 File Offset: 0x004AF024
		private bool CheckSolutionCompatibilityVersion(SPFeatureDefinition featdef)
		{
			if (!featdef.HasElementType(typeof(SPWebTemplateElement)))
			{
				return true;
			}
			SPElementDefinitionCollection spelementDefinitionCollection = null;
			try
			{
				spelementDefinitionCollection = featdef.GetElementDefinitions(CultureInfo.CurrentUICulture);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5891336U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[]
				{
					featdef.Id,
					"(unknown)",
					ex.ToString()
				}) });
			}
			foreach (object obj in ((IEnumerable)spelementDefinitionCollection))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				SPWebTemplateElement spwebTemplateElement = spelementDefinition as SPWebTemplateElement;
				if (spwebTemplateElement != null)
				{
					SPFeatureWebTemplate spfeatureWebTemplate = SPWebTemplateElement.CreateFeatureWebTemplateFromFeatureWebTemplateElement(spwebTemplateElement, (uint)Thread.CurrentThread.CurrentUICulture.LCID);
					if (spfeatureWebTemplate.CompatibilityLevel < this.Site.CompatibilityLevel)
					{
						ULS.SendTraceTag(5891337U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Can't activate solution {0} as the web template is from older verion like 14 mode while the site is in newwe mode like 15 mode", new object[] { spfeatureWebTemplate.Title });
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x0600B8EA RID: 47338 RVA: 0x004B0F74 File Offset: 0x004AF174
		internal bool EnsureSiteCollectionFeaturesActivated(SPUserSolution solution, bool bCheckCompatibilityVersion = false)
		{
			if (SPFeatureDefinitionScope.Site != this.m_featDefScope)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotInstallSiteCollectionFeaturesFromWebSolutions", new object[0]));
			}
			if (solution.HasAssemblies && !SPUserCodeService.Local.IsEnabled)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ActivatingSolutionFailedUserCodeServiceNotRunning", new object[0]));
			}
			List<SPFeatureDefinition> featureDefinitionsInSolution = this.GetFeatureDefinitionsInSolution(solution);
			foreach (SPFeatureDefinition spfeatureDefinition in featureDefinitionsInSolution)
			{
				if (spfeatureDefinition.Scope == SPFeatureScope.Site && spfeatureDefinition.ActivateOnDefault && this.m_site.Features[spfeatureDefinition.FeatureId] == null)
				{
					ULS.SendTraceTag(894230U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "activating feature {0}", new object[] { spfeatureDefinition.FeatureId }));
					if (bCheckCompatibilityVersion && !this.CheckSolutionCompatibilityVersion(spfeatureDefinition))
					{
						ULS.SendTraceTag(894231U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "activating feature {0} failed because compabibility level doesn't match the current site", new object[] { spfeatureDefinition.FeatureId }));
						return false;
					}
					this.m_site.Features.Add(spfeatureDefinition.FeatureId, false, SPFeatureDefinitionScope.Site);
				}
			}
			return true;
		}

		// Token: 0x0600B8EB RID: 47339 RVA: 0x004B10EC File Offset: 0x004AF2EC
		internal void EnsureWebFeaturesActivated(SPUserSolution solution)
		{
			if (SPFeatureDefinitionScope.Web != this.m_featDefScope)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotInstallWebFeaturesFromSiteCollectionSolutions", new object[0]));
			}
			if (solution.HasAssemblies && !SPUserCodeService.Local.IsEnabled)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ActivatingSolutionFailedUserCodeServiceNotRunning", new object[0]));
			}
			List<SPFeatureDefinition> featureDefinitionsInSolution = this.GetFeatureDefinitionsInSolution(solution);
			foreach (SPFeatureDefinition spfeatureDefinition in featureDefinitionsInSolution)
			{
				if (spfeatureDefinition.Scope == SPFeatureScope.Web && spfeatureDefinition.ActivateOnDefault && this.m_web.Features[spfeatureDefinition.FeatureId] == null)
				{
					ULS.SendTraceTag(5891338U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "activating feature {0}", new object[] { spfeatureDefinition.FeatureId }));
					this.m_web.Features.Add(spfeatureDefinition.FeatureId, false, SPFeatureDefinitionScope.Web);
				}
			}
		}

		// Token: 0x0600B8EC RID: 47340 RVA: 0x004B120C File Offset: 0x004AF40C
		internal List<SPFeatureDefinition> GetFeatureDefinitionsInSolution(SPUserSolution solution)
		{
			ULS.SendTraceTag(894233U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "getting feature definitions in solution {0}", new object[] { solution.SolutionId }));
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			foreach (SPFeatureDefinition spfeatureDefinition in this.GetExistingFeatureDefinitions())
			{
				if (this.IsFeatureDefinitionFromSolution(spfeatureDefinition, solution))
				{
					list.Add(spfeatureDefinition);
				}
			}
			return list;
		}

		// Token: 0x0600B8ED RID: 47341 RVA: 0x004B12A0 File Offset: 0x004AF4A0
		private void RemoveFeatureInstances(SPUserSolution userSolution)
		{
			bool flag = false;
			foreach (SPFeature spfeature in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(userSolution, this.m_site, this.m_web, flag))
			{
				this.RemoveFeature(spfeature, userSolution, flag);
			}
		}

		// Token: 0x0600B8EE RID: 47342 RVA: 0x004B1300 File Offset: 0x004AF500
		private void RemoveFeature(SPFeature feature, SPUserSolution userSolution, bool ignoreSolutionLevel)
		{
			if (!feature.IsFeatureFromSolution(userSolution, ignoreSolutionLevel))
			{
				ULS.SendTraceTag(2154715U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Trying to remove a feature that doesn't belong to the solution. Feature {0}, SolutionId {1}.", new object[] { feature.DefinitionId, userSolution.SolutionId });
				throw SPUtility.GetStandardArgumentException("feature");
			}
			switch (feature.Scope)
			{
			case SPFeatureScope.Site:
			{
				SPSite spsite = feature.Parent as SPSite;
				spsite.Features.Remove(feature.DefinitionId, true);
				return;
			}
			case SPFeatureScope.Web:
			{
				SPWeb spweb = feature.Parent as SPWeb;
				spweb.Features.Remove(feature.DefinitionId, true);
				return;
			}
			default:
				ULS.SendTraceTag(2154716U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Trying to remove a feature that isn't site or web scoped. Feature {0}, SolutionId {1}, Scope {2}", new object[] { feature.DefinitionId, userSolution.SolutionId, feature.Scope });
				throw SPUtility.GetStandardArgumentException("feature");
			}
		}

		// Token: 0x0600B8EF RID: 47343 RVA: 0x004B140C File Offset: 0x004AF60C
		internal static bool ValidateFeatureUpgradeSucceeded(SPFeature feature, IEnumerable<Exception> upgradeExceptions, out string errorMessage)
		{
			errorMessage = null;
			bool flag = feature.Version.CompareTo(feature.Definition.Version) >= 0;
			string text = null;
			if (!flag)
			{
				text = SPResource.GetString("FeatureUpgradeFailed", new object[]
				{
					feature.Definition.NameAndIdString,
					feature.ScopeAndLocationString
				});
			}
			if (upgradeExceptions != null)
			{
				foreach (Exception ex in upgradeExceptions)
				{
					if (text == null)
					{
						text = SPResource.GetString("FeatureUpgradeSucceededWithWarnings", new object[]
						{
							feature.Definition.NameAndIdString,
							feature.ScopeAndLocationString
						});
					}
					string text2 = ((ex.InnerException == null) ? ex.ToString() : (ex.Message + " (Inner Exception: " + ex.InnerException.ToString() + ")"));
					ULS.SendTraceTag(1439707U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, flag ? ULSTraceLevel.Medium : ULSTraceLevel.High, text + (flag ? " Warning: " : " Error: ") + text2);
				}
			}
			if (!flag)
			{
				errorMessage = text;
			}
			return flag;
		}

		// Token: 0x0600B8F0 RID: 47344 RVA: 0x004B1548 File Offset: 0x004AF748
		private void UpgradeActiveSolutionFeatures(SPUserSolution userSolution, bool removeOrphanedFeatures)
		{
			string text = null;
			bool flag = false;
			bool flag2 = false;
			foreach (SPFeature spfeature in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(userSolution, this.m_site, this.m_web, flag2))
			{
				SPFeatureDefinition definition = spfeature.Definition;
				if (null != definition)
				{
					IEnumerable<Exception> enumerable = spfeature.Upgrade(false);
					if (!SPUserSolutionCollection.ValidateFeatureUpgradeSucceeded(spfeature, enumerable, out text) && SPFeatureDefinitionScope.Web == this.m_featDefScope)
					{
						flag = true;
					}
				}
				else if (removeOrphanedFeatures)
				{
					this.RemoveFeature(spfeature, userSolution, flag2);
				}
			}
			if (flag)
			{
				throw new SPException(text);
			}
		}

		// Token: 0x0600B8F1 RID: 47345 RVA: 0x004B15F4 File Offset: 0x004AF7F4
		private bool IsFeatureDefinitionFromSolution(SPFeatureDefinition featdef, SPUserSolution solution)
		{
			return featdef.SolutionId == solution.SolutionId && featdef.SPFeatureDefinitionContext.SolutionWebId == solution.SolutionWebId && featdef.SPFeatureDefinitionContext.SolutionLevel == solution.SolutionLevel;
		}

		// Token: 0x0600B8F2 RID: 47346 RVA: 0x004B1A44 File Offset: 0x004AFC44
		internal static IEnumerable<SPFeature> EnumerateActiveSolutionFeatures(SPUserSolution userSolution, SPSite site, SPWeb web, bool ignoreSolutionLevel)
		{
			SPFeatureCollection scopeFeatures;
			if (SPFeatureDefinitionScope.Web == userSolution.FeatureDefinitionScope)
			{
				scopeFeatures = web.Features;
			}
			else
			{
				scopeFeatures = site.Features;
			}
			List<SPFeature> activateFeaturesAtScope = new List<SPFeature>();
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)scopeFeatures))
			{
				if (spfeature.IsFeatureFromSolution(userSolution, ignoreSolutionLevel))
				{
					activateFeaturesAtScope.Add(spfeature);
				}
			}
			foreach (SPFeature feature in activateFeaturesAtScope)
			{
				yield return feature;
			}
			if (SPFeatureDefinitionScope.Site == userSolution.FeatureDefinitionScope)
			{
				SPFeatureQueryResultCollection featuresBySolution = site.QueryFeatures(SPFeatureScope.Web, userSolution.SolutionId, userSolution.SolutionWebId, userSolution.SolutionLevel);
				foreach (SPFeature feature2 in featuresBySolution)
				{
					if (!feature2.IsFeatureFromSolution(userSolution, ignoreSolutionLevel))
					{
						ULS.SendTraceTag(2154718U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "QueryFeatures returned a feature not in the given solution. SiteId {0}, SolutionId {1}, SolutionWebId {2}", new object[] { site.ID, userSolution.SolutionId, userSolution.SolutionWebId });
						throw new SPException(SPResource.GetString("GenericUnexpectedError", new object[0]));
					}
					yield return feature2;
				}
			}
			yield break;
		}

		// Token: 0x0600B8F3 RID: 47347 RVA: 0x004B1A78 File Offset: 0x004AFC78
		internal bool HasSolutionWithAssemblies()
		{
			this.EnsureSolutionData();
			if (this.m_userSolutionsList == null || this.m_userSolutionsList.Count == 0)
			{
				ULS.SendTraceTag(7455768U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution collection in site {0} for site subscription {1} does not have have any activated solutions.", new object[]
				{
					this.m_site.ID,
					(this.m_site.SiteSubscription == null) ? "<none>" : this.m_site.SiteSubscription.Id.ToString()
				});
				return false;
			}
			foreach (SPUserSolution spuserSolution in this.m_userSolutionsList)
			{
				if (spuserSolution.HasAssemblies)
				{
					ULS.SendTraceTag(7455769U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution collection in site {0} for site subscription {1} has a solution with assemblies.", new object[]
					{
						this.m_site.ID,
						(this.m_site.SiteSubscription == null) ? "<none>" : this.m_site.SiteSubscription.Id.ToString()
					});
					return true;
				}
			}
			ULS.SendTraceTag(7455770U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution collection in site {0} for site subscription {1} does not have any solutions with assemblies.", new object[]
			{
				this.m_site.ID,
				(this.m_site.SiteSubscription == null) ? "<none>" : this.m_site.SiteSubscription.Id.ToString()
			});
			return false;
		}

		// Token: 0x0600B8F4 RID: 47348 RVA: 0x004B1C10 File Offset: 0x004AFE10
		internal static void EnsureSandboxedCodeActivation(SPUserSolution solution, SPSite site)
		{
			if (SPUserSolutionCollection.IsSandboxedCodeActivationAndExecutionBlocked() && solution.HasAssemblies)
			{
				ULS.SendTraceTag(22575055U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Solutions with sandboxed code are disabled.");
				throw new SPException(WebPartPageResource.GetString("SandboxedCodeActivationUpgradeNotAllowedAnywhereMessage"));
			}
			SPUserCodeService local = SPUserCodeService.Local;
			bool flag = false;
			if (string.IsNullOrEmpty(solution.Signature))
			{
				ULS.SendTraceTag(19957709U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Monitorable, "Skipping user solution allow list check since the solution with ID {0} has an empty or null signature", new object[] { solution.SolutionId });
			}
			else
			{
				flag = local.IsUserSolutionAllowListEnabled();
				if (flag)
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UserSolutionAllowList", TaggingUtilities.ReserveTag(19957710U), TaggingUtilities.ReserveTag(19957711U), TaggingUtilities.ReserveTag(19957712U), SPLogType.Diagnostic, null))
					{
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems | SPBasePermissions.Open))
						{
							using (SPUserSolutionAllowList userSolutionAllowList = SPUserSolutionAllowList.GetUserSolutionAllowList(site.WebApplication))
							{
								if (userSolutionAllowList == null)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19957713U), "No user solution allow list", null);
								}
								else
								{
									Dictionary<string, object> dictionary = new Dictionary<string, object>
									{
										{ "solutionId", solution.SolutionId },
										{ "signature", solution.Signature },
										{ "solutionName", solution.Name }
									};
									if (userSolutionAllowList.ContainsSolutionWithSignature(solution))
									{
										spreliabilityMonitor.Success(dictionary);
										return;
									}
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19957714U), "User solution allow list lookup failed", dictionary);
								}
							}
						}
					}
				}
			}
			if (flag || SPUtility.IsSandboxedCodeActivationCapabilityFlighted())
			{
				if (site == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7455771U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
				}
				if (solution == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7455772U, ULSCat.msoulscat_WSS_General, "solutionId", typeof(ArgumentNullException));
				}
				if (!solution.HasAssemblies)
				{
					ULS.SendTraceTag(7455775U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solutions that do not contain sanboxed code can be activated. Site: {0}, Site Subscription {1}.", new object[]
					{
						site.ID,
						(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString()
					});
					return;
				}
				if (flag || !SPUserSolutionCollection.IsSandboxedCodeActivationAllowed(site))
				{
					ULS.SendTraceTag(19957715U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solutions with sandboxed code are disabled for this site. Site: {0}, Site Subscription {1}.", new object[]
					{
						site.ID,
						(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString()
					});
					throw new SPException(SPUtility.CreateSandboxCodeActivationCapabilityMessage(false));
				}
				ULS.SendTraceTag(19957716U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solutions with sandboxed code can be activated. Site: {0}, Site Subscription {1}.", new object[]
				{
					site.ID,
					(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString()
				});
				return;
			}
		}

		// Token: 0x0600B8F5 RID: 47349 RVA: 0x004B1F2C File Offset: 0x004B012C
		internal static bool IsSandboxedCodeActivationAllowed(SPSite site)
		{
			if (SPUserSolutionCollection.IsSandboxedCodeActivationAndExecutionBlocked())
			{
				ULS.SendTraceTag(22575056U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Solutions with sandboxed code are disabled.");
				return false;
			}
			if (!SPUtility.IsSandboxedCodeActivationCapabilityFlighted())
			{
				return true;
			}
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7455776U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
			}
			SPSite.SandboxedCodeActivationCapabilities sandboxedCodeActivationCapability = site.SandboxedCodeActivationCapability;
			ULS.SendTraceTag(7455777U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SandboxedCodeActivationCapability for site {0} in site subscription {1} is set to {2}", new object[]
			{
				site.ID,
				(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString(),
				sandboxedCodeActivationCapability.ToString()
			});
			bool flag;
			if (SPSite.SandboxedCodeActivationCapabilities.Check == sandboxedCodeActivationCapability)
			{
				if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.DisableSandboxedCodeActivation, null))
				{
					ULS.SendTraceTag(19690626U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User code solutions with assemblies cannot be activated. Site: {0}, Site Subscription {1}.", new object[]
					{
						site.ID,
						(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString()
					});
					flag = false;
				}
				else if (!site.Solutions.HasSolutionWithAssemblies())
				{
					ULS.SendTraceTag(7455778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User code solutions with assemblies cannot be activated because there are no existing solutions with assemblies in the site. Site: {0}, Site Subscription {1}.", new object[]
					{
						site.ID,
						(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString()
					});
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(7455779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Allow user code solutions with assemblies to be activated because there are already existing solutions with assemblies in the site. Site: {0}, Site Subscription {1}.", new object[]
					{
						site.ID,
						(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString()
					});
					flag = true;
				}
			}
			else if (SPSite.SandboxedCodeActivationCapabilities.Enabled == sandboxedCodeActivationCapability)
			{
				ULS.SendTraceTag(7455808U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activation of user code solutions with assemblies can be activated. Site: {0}, Site Subscription {1}.", new object[]
				{
					site.ID,
					(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString()
				});
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(7455809U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activation of user code solutions with assemblies cannot be activated. Site: {0}, Site Subscription {1}.", new object[]
				{
					site.ID,
					(site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString()
				});
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600B8F6 RID: 47350 RVA: 0x004B21BE File Offset: 0x004B03BE
		internal static bool IsSandboxedCodeActivationAndExecutionBlocked()
		{
			return !SPKillSwitch.IsActivated(SPUserSolutionCollection.BlockSandboxedCodeActivationAndExecution, "02/12/2018", "Block activation and execution of solutions with code") || SPFarm.IsSPO;
		}

		// Token: 0x04006D63 RID: 28003
		private SPSite m_site;

		// Token: 0x04006D64 RID: 28004
		private SPWeb m_web;

		// Token: 0x04006D65 RID: 28005
		private List<SPUserSolution> m_userSolutionsList;

		// Token: 0x04006D66 RID: 28006
		private bool m_IsDirty;

		// Token: 0x04006D67 RID: 28007
		private SPFeatureDefinitionScope m_featDefScope;

		// Token: 0x04006D68 RID: 28008
		private Dictionary<Guid, SPUserSolution> m_delayLoadSolutions = new Dictionary<Guid, SPUserSolution>();

		// Token: 0x04006D69 RID: 28009
		private SPSolutionLevel m_solutionLevel = SPSolutionLevel.Active;

		// Token: 0x04006D6A RID: 28010
		private static readonly Guid BlockSandboxedCodeActivationAndExecution = new Guid("8c523a97-fce5-4bb0-9d79-091219162256");
	}
}

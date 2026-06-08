using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008C6 RID: 2246
	[Guid("E8FDC5F0-9083-457f-AF33-5FB236AAB658")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFeatureDefinitionCollection : SPPersistedChildCollection<SPFeatureDefinition>
	{
		// Token: 0x17001A0B RID: 6667
		public SPFeatureDefinition this[Guid featureId]
		{
			get
			{
				return this[featureId, 15];
			}
		}

		// Token: 0x17001A0C RID: 6668
		public SPFeatureDefinition this[Guid featureId, int compatibilityLevel]
		{
			get
			{
				if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
				{
					throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
				}
				for (int i = compatibilityLevel; i >= 14; i--)
				{
					SPFeatureDefinition featureDefinition = this.GetFeatureDefinition(featureId, i);
					if (null != featureDefinition)
					{
						try
						{
							featureDefinition.EnsureGlobalDefinition();
						}
						catch
						{
							ULS.SendTraceTag(1718826805U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Feature definition missing for Feature '{0}' (Id: '{1}'; CompatibilityLevel: '{2}')", new object[]
							{
								featureDefinition.DisplayName,
								featureDefinition.FeatureId.ToString(),
								featureDefinition.CompatibilityLevel.ToString(CultureInfo.InvariantCulture)
							}) });
							return null;
						}
						return featureDefinition;
					}
				}
				return null;
			}
		}

		// Token: 0x17001A0D RID: 6669
		public SPFeatureDefinition this[string featureName]
		{
			get
			{
				return this[featureName, 15];
			}
		}

		// Token: 0x17001A0E RID: 6670
		public SPFeatureDefinition this[string featureName, int compatibilityLevel]
		{
			get
			{
				if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
				{
					throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
				}
				for (int i = compatibilityLevel; i >= 14; i--)
				{
					SPFeatureDefinition featureDefinition = this.GetFeatureDefinition(featureName, i);
					if (null != featureDefinition)
					{
						try
						{
							featureDefinition.EnsureGlobalDefinition();
						}
						catch
						{
							ULS.SendTraceTag(591553U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Feature definition missing for Feature '{0}' (Id: '{1}'; CompatibilityLevel: '{2}')", new object[]
							{
								featureDefinition.DisplayName,
								featureDefinition.FeatureId.ToString(),
								featureDefinition.CompatibilityLevel.ToString(CultureInfo.InvariantCulture)
							}) });
							return null;
						}
						return featureDefinition;
					}
				}
				return null;
			}
		}

		// Token: 0x06005D0F RID: 23823 RVA: 0x002C7EF4 File Offset: 0x002C60F4
		public SPFeatureDefinition Add(string relativePathToFeatureManifest, Guid solutionId)
		{
			return this.Add(relativePathToFeatureManifest, solutionId, false);
		}

		// Token: 0x06005D10 RID: 23824 RVA: 0x002C7F00 File Offset: 0x002C6100
		public SPFeatureDefinition Add(string relativePathToFeatureManifest, Guid solutionId, bool force)
		{
			int featureManifestVersionFallback = SPFeatureDefinition.GetFeatureManifestVersionFallback(relativePathToFeatureManifest);
			return this.Add(relativePathToFeatureManifest, featureManifestVersionFallback, solutionId, force);
		}

		// Token: 0x06005D11 RID: 23825 RVA: 0x002C7F20 File Offset: 0x002C6120
		public SPFeatureDefinition Add(string relativePathToFeatureManifest, int compatibilityLevel, Guid solutionId, bool force)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			return this.AddInternal(relativePathToFeatureManifest, compatibilityLevel, null, solutionId, null, null, force, true, null);
		}

		// Token: 0x06005D12 RID: 23826 RVA: 0x002C7F68 File Offset: 0x002C6168
		internal SPFeatureDefinition AddInternal(string relativePathToFeatureManifest, string pathToFeatureAndElementManifestXsdFile, Guid solutionId, string solutionHash, SPSite site, bool force, bool fDoValidation, SPFeatureDefinitionContext featureDefinitionContext)
		{
			return this.AddInternal(relativePathToFeatureManifest, 15, pathToFeatureAndElementManifestXsdFile, solutionId, solutionHash, site, force, fDoValidation, featureDefinitionContext);
		}

		// Token: 0x06005D13 RID: 23827 RVA: 0x002C7F8C File Offset: 0x002C618C
		internal SPFeatureDefinition AddInternal(string relativePathToFeatureManifest, int compatibilityLevel, string pathToFeatureAndElementManifestXsdFile, Guid solutionId, string solutionHash, SPSite site, bool force, bool fDoValidation, SPFeatureDefinitionContext featureDefinitionContext)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			SPFeatureDefinition spfeatureDefinition;
			try
			{
				spfeatureDefinition = new SPFeatureDefinition(base.Parent, relativePathToFeatureManifest, compatibilityLevel, solutionId, featureDefinitionContext);
			}
			catch
			{
				if (!string.IsNullOrEmpty(solutionHash))
				{
					SPXmlDocCache.Flush();
				}
				throw;
			}
			return this.AddCore(spfeatureDefinition, site, solutionHash, force, fDoValidation, pathToFeatureAndElementManifestXsdFile);
		}

		// Token: 0x06005D14 RID: 23828 RVA: 0x002C8008 File Offset: 0x002C6208
		internal SPFeatureDefinition AddCore(SPFeatureDefinition featdef, SPSite site, string solutionHash, bool fForce, bool fDoValidation, string pathToFeatureAndElementManifestXsdFile)
		{
			bool flag = false;
			try
			{
				if (fDoValidation)
				{
					try
					{
						featdef.ValidateDefinition(pathToFeatureAndElementManifestXsdFile);
					}
					catch (Exception ex)
					{
						flag = true;
						ULS.SendTraceTag(964325175U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Feature '{0}' failed validation while installing. Exception: {1}", new object[]
						{
							featdef.CompatibilityLevel + "/" + featdef.DisplayName,
							ex.ToString()
						});
						if (!fForce)
						{
							throw;
						}
					}
				}
				if (featdef.AlwaysForceInstall)
				{
					fForce = true;
				}
				try
				{
					if (fForce)
					{
						base.Ensure(featdef);
					}
					else
					{
						base.Add(featdef);
					}
					this.UpdateFeatureDefinitionReverseLookup(featdef.FeatureId, featdef.CompatibilityLevel, featdef.Id);
				}
				catch (Exception ex2)
				{
					flag = true;
					if (ex2 is SPUpdatedConcurrencyException || ex2 is ArgumentException)
					{
						string @string = SPResource.GetString(CultureInfo.CurrentCulture, "DuplicateFeatureDefinition", new object[] { featdef.CompatibilityLevel + "/" + featdef.Id });
						ULS.SendTraceTag(943219505U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, @string);
						if (!fForce)
						{
							throw new InvalidOperationException(@string);
						}
					}
					else
					{
						string text = SPResource.GetString(CultureInfo.CurrentCulture, "ExceptionOnFeatureInstall", new object[] { featdef.CompatibilityLevel + "/" + featdef.Id }) + ": " + ex2.ToString();
						ULS.SendTraceTag(943219506U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text);
						if (!fForce)
						{
							throw;
						}
					}
				}
				try
				{
					featdef.Install(site, solutionHash);
				}
				catch (Exception ex3)
				{
					flag = true;
					string text2 = SPResource.GetString(CultureInfo.CurrentCulture, "ExceptionOnFeatureInstall", new object[] { featdef.CompatibilityLevel + "/" + featdef.Id }) + ": " + ex3.ToString();
					ULS.SendTraceTag(943219507U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text2);
					if (!fForce)
					{
						SPSiteFeatureDefinitionContext spsiteFeatureDefinitionContext = featdef.SPFeatureDefinitionContext as SPSiteFeatureDefinitionContext;
						try
						{
							if (spsiteFeatureDefinitionContext != null)
							{
								spsiteFeatureDefinitionContext.AllowRemove = true;
							}
							this.Remove(featdef.FeatureId, featdef.CompatibilityLevel);
						}
						catch (Exception ex4)
						{
							string text3 = SPResource.GetString(CultureInfo.CurrentCulture, "ExceptionOnFeatureUninstall", new object[] { featdef.CompatibilityLevel + "/" + featdef.Id }) + ": " + ex4.Message;
							ULS.SendTraceTag(943219508U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text3);
						}
						finally
						{
							if (spsiteFeatureDefinitionContext != null)
							{
								spsiteFeatureDefinitionContext.AllowRemove = false;
							}
						}
						throw;
					}
				}
				if ((featdef.Scope == SPFeatureScope.Farm || featdef.Scope == SPFeatureScope.WebApplication) && featdef.ActivateOnDefault)
				{
					SPWebService value = base.Parent.Farm.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName);
					if (featdef.Scope == SPFeatureScope.Farm)
					{
						if (value.Features[featdef.Id] == null)
						{
							value.Features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, fForce, false);
						}
					}
					else
					{
						foreach (SPWebApplication spwebApplication in value.WebApplications)
						{
							if (spwebApplication.Features[featdef.Id] == null)
							{
								spwebApplication.Features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, fForce, false);
							}
						}
					}
				}
			}
			catch (Exception ex5)
			{
				flag = true;
				string text4 = SPResource.GetString(CultureInfo.InvariantCulture, "ExceptionOnFeatureInstall", new object[] { featdef.CompatibilityLevel + "/" + featdef.Id }) + ": " + ex5.ToString();
				ULS.SendTraceTag(1718904632U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text4);
				if (!fForce)
				{
					throw;
				}
			}
			finally
			{
				if (flag && null != featdef)
				{
					featdef.FlushCachedDefinition();
					if (featdef.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm)
					{
						SPXmlDocCache.Flush();
					}
				}
			}
			return featdef;
		}

		// Token: 0x06005D15 RID: 23829 RVA: 0x002C84D8 File Offset: 0x002C66D8
		public void Remove(Guid featureId, bool force)
		{
			SPFeatureDefinition spfeatureDefinition = this[featureId];
			if (null != spfeatureDefinition)
			{
				this.Remove(featureId, spfeatureDefinition.CompatibilityLevel, force);
				return;
			}
			if (!force)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureNotCurrentlyInstalled", new object[] { featureId }));
			}
		}

		// Token: 0x06005D16 RID: 23830 RVA: 0x002C8530 File Offset: 0x002C6730
		public void Remove(Guid featureId, int compatibilityLevel, bool force)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			SPFeatureDefinition spfeatureDefinition = this[featureId, compatibilityLevel];
			bool flag = false;
			bool flag2 = false;
			if (spfeatureDefinition == null)
			{
				if (!force)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureNotCurrentlyInstalled", new object[] { compatibilityLevel + "/" + featureId }));
				}
				return;
			}
			else
			{
				if (spfeatureDefinition.CompatibilityLevel != compatibilityLevel)
				{
					return;
				}
				bool flag3 = false;
				try
				{
					try
					{
						flag = spfeatureDefinition.IsAdminScoped;
						flag2 = true;
					}
					catch
					{
						flag3 = true;
						if (!force)
						{
							throw;
						}
					}
					if (flag2)
					{
						SPSite spsite = null;
						SPSiteFeatureDefinitionProvider spsiteFeatureDefinitionProvider = base.Parent as SPSiteFeatureDefinitionProvider;
						if (null != spsiteFeatureDefinitionProvider)
						{
							spsiteFeatureDefinitionProvider.CheckIfAllowedToRemove(spfeatureDefinition);
							spsite = spsiteFeatureDefinitionProvider.Site;
						}
						else if (flag)
						{
							spfeatureDefinition.DeactivateOnAllScopes(force);
						}
						else if (!force && spfeatureDefinition.HasActivations)
						{
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureHasActivationsUseForce", new object[] { compatibilityLevel + "/" + featureId }));
						}
						try
						{
							spfeatureDefinition.Uninstall(spsite);
						}
						catch (Exception ex)
						{
							flag3 = true;
							string text = SPResource.GetString(CultureInfo.InvariantCulture, "ExceptionOnFeatureUninstall", new object[] { compatibilityLevel + "/" + spfeatureDefinition.Id }) + ": " + ex.Message;
							ULS.SendTraceTag(926246005U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
							if (!force)
							{
								throw;
							}
						}
					}
					try
					{
						Guid featureId2 = spfeatureDefinition.FeatureId;
						int compatibilityLevel2 = spfeatureDefinition.CompatibilityLevel;
						spfeatureDefinition.Delete();
						if (this.FeatureDefinitionReverseLookup.ContainsKey(featureId2))
						{
							SPVolatileCache<int, Guid> spvolatileCache = this.FeatureDefinitionReverseLookup[featureId2];
							if (spvolatileCache != null)
							{
								spvolatileCache.Invalidate(compatibilityLevel2);
							}
							if (spvolatileCache == null || spvolatileCache.Count == 0)
							{
								this.FeatureDefinitionReverseLookup.Invalidate(featureId2);
							}
						}
					}
					catch (Exception ex2)
					{
						flag3 = true;
						string text2 = SPResource.GetString(CultureInfo.InvariantCulture, "ExceptionOnFeatureUninstall", new object[] { compatibilityLevel + "/" + spfeatureDefinition.Id }) + ": " + ex2.Message;
						ULS.SendTraceTag(943219510U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text2);
					}
				}
				catch (Exception ex3)
				{
					flag3 = true;
					string text3 = SPResource.GetString(CultureInfo.InvariantCulture, "ExceptionOnFeatureUninstall", new object[] { compatibilityLevel + "/" + spfeatureDefinition.Id }) + ": " + ex3.ToString();
					ULS.SendTraceTag(1718904633U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text3);
					if (!force)
					{
						throw;
					}
				}
				finally
				{
					if (flag3)
					{
						spfeatureDefinition.FlushCachedDefinition();
						if (spfeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm)
						{
							SPXmlDocCache.Flush();
						}
					}
				}
				return;
			}
		}

		// Token: 0x06005D17 RID: 23831 RVA: 0x002C8898 File Offset: 0x002C6A98
		public override void Remove(Guid featureId)
		{
			this.Remove(featureId, false);
		}

		// Token: 0x06005D18 RID: 23832 RVA: 0x002C88A4 File Offset: 0x002C6AA4
		public void Remove(Guid featureId, int compatibilitLevel)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilitLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilitLevel }));
			}
			this.Remove(featureId, compatibilitLevel, false);
		}

		// Token: 0x06005D19 RID: 23833 RVA: 0x002C88E3 File Offset: 0x002C6AE3
		public void Remove(string relativePathToFeatureManifest)
		{
			this.Remove(relativePathToFeatureManifest, false);
		}

		// Token: 0x06005D1A RID: 23834 RVA: 0x002C88F0 File Offset: 0x002C6AF0
		public void Remove(string relativePathToFeatureManifest, bool force)
		{
			List<SPFeatureDefinition> featureDefintionList = this.GetFeatureDefintionList(relativePathToFeatureManifest);
			SPFeatureDefinition spfeatureDefinition = null;
			foreach (SPFeatureDefinition spfeatureDefinition2 in featureDefintionList)
			{
				if (null == spfeatureDefinition)
				{
					spfeatureDefinition = spfeatureDefinition2;
				}
				else if (spfeatureDefinition.CompatibilityLevel < spfeatureDefinition2.CompatibilityLevel)
				{
					spfeatureDefinition = spfeatureDefinition2;
				}
			}
			if (null != spfeatureDefinition)
			{
				this.Remove(relativePathToFeatureManifest, spfeatureDefinition.CompatibilityLevel, force);
			}
		}

		// Token: 0x06005D1B RID: 23835 RVA: 0x002C8978 File Offset: 0x002C6B78
		public void Remove(string relativePathToFeatureManifest, int compatibilityLevel)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			this.Remove(relativePathToFeatureManifest, compatibilityLevel, false);
		}

		// Token: 0x06005D1C RID: 23836 RVA: 0x002C89B8 File Offset: 0x002C6BB8
		public void Remove(string relativePathToFeatureManifest, int compatibilityLevel, bool force)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			Guid guid;
			SPFeatureScope spfeatureScope;
			SPFeatureDefinition.GetFeatureIdAndScope(relativePathToFeatureManifest, compatibilityLevel, out guid, out spfeatureScope);
			this.Remove(guid, compatibilityLevel, force);
		}

		// Token: 0x06005D1D RID: 23837 RVA: 0x002C8A04 File Offset: 0x002C6C04
		internal List<SPFeatureDefinition> GetFeatureDefintionList(int compatibilityLevel)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			return this.GetFeatureDefintionList(compatibilityLevel, false);
		}

		// Token: 0x06005D1E RID: 23838 RVA: 0x002C8A44 File Offset: 0x002C6C44
		internal List<SPFeatureDefinition> GetFeatureDefintionList(int compatibilityLevel, bool fFallback)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			Dictionary<Guid, SPFeatureDefinition> dictionary = new Dictionary<Guid, SPFeatureDefinition>();
			foreach (SPFeatureDefinition spfeatureDefinition in this)
			{
				if (!dictionary.ContainsKey(spfeatureDefinition.FeatureId))
				{
					if (fFallback)
					{
						if (spfeatureDefinition.CompatibilityLevel <= compatibilityLevel)
						{
							dictionary.Add(spfeatureDefinition.FeatureId, spfeatureDefinition);
						}
					}
					else if (spfeatureDefinition.CompatibilityLevel == compatibilityLevel)
					{
						dictionary.Add(spfeatureDefinition.FeatureId, spfeatureDefinition);
					}
				}
				else
				{
					SPFeatureDefinition spfeatureDefinition2 = dictionary[spfeatureDefinition.FeatureId];
					if (spfeatureDefinition2.CompatibilityLevel != compatibilityLevel && fFallback && spfeatureDefinition.CompatibilityLevel > spfeatureDefinition2.CompatibilityLevel && spfeatureDefinition.CompatibilityLevel <= compatibilityLevel)
					{
						dictionary[spfeatureDefinition.FeatureId] = spfeatureDefinition;
					}
				}
			}
			return new List<SPFeatureDefinition>(dictionary.Values);
		}

		// Token: 0x06005D1F RID: 23839 RVA: 0x002C8B48 File Offset: 0x002C6D48
		internal List<SPFeatureDefinition> GetFeatureDefintionList(Guid featid)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			for (int i = 15; i >= 14; i--)
			{
				SPFeatureDefinition featureDefinition = this.GetFeatureDefinition(featid, i);
				if (featureDefinition != null)
				{
					list.Add(featureDefinition);
				}
			}
			return list;
		}

		// Token: 0x06005D20 RID: 23840 RVA: 0x002C8B84 File Offset: 0x002C6D84
		internal List<SPFeatureDefinition> GetFeatureDefintionList(string relativePathToFeatureManifest)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			foreach (SPFeatureDefinition spfeatureDefinition in this)
			{
				if (string.Compare(spfeatureDefinition.ManifestPath, relativePathToFeatureManifest, StringComparison.OrdinalIgnoreCase) == 0)
				{
					list.Add(spfeatureDefinition);
				}
			}
			return list;
		}

		// Token: 0x06005D21 RID: 23841 RVA: 0x002C8BE4 File Offset: 0x002C6DE4
		internal SPFeatureDefinition GetDefintionForFeatureWithFallback(SPFeature feature, int compatibilityLevel, bool bStandardOnly)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			SPUserCodeFeatureDefinitionProvider spuserCodeFeatureDefinitionProvider = base.Parent.PersistedStoreProvider as SPUserCodeFeatureDefinitionProvider;
			SPFeatureDefinition spfeatureDefinition;
			if (null != spuserCodeFeatureDefinitionProvider && feature.SolutionDelayLoadInformation != null)
			{
				if (bStandardOnly)
				{
					spfeatureDefinition = null;
				}
				else if (string.IsNullOrEmpty(feature.SolutionDelayLoadInformation.SolutionHash))
				{
					ULS.SendTraceTag(2238418U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "No solution found for feature {0}", new object[] { feature.DefinitionId });
					spfeatureDefinition = null;
				}
				else
				{
					spfeatureDefinition = spuserCodeFeatureDefinitionProvider.GetDelayLoadSolutionFeatureDefinition(feature, compatibilityLevel);
				}
			}
			else
			{
				spfeatureDefinition = this[feature.DefinitionId, compatibilityLevel];
			}
			return spfeatureDefinition;
		}

		// Token: 0x06005D22 RID: 23842 RVA: 0x002C8CA4 File Offset: 0x002C6EA4
		internal SPFeatureDefinition GetFeatureDefinition(Guid featid, int compatibilityLevel)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			if (base.Parent.PersistedStoreProvider is SPUserCodeFeatureDefinitionProvider)
			{
				foreach (SPFeatureDefinition spfeatureDefinition in this)
				{
					if (spfeatureDefinition.FeatureId == featid && spfeatureDefinition.CompatibilityLevel == compatibilityLevel)
					{
						return spfeatureDefinition;
					}
				}
				return null;
			}
			SPFeatureDefinition spfeatureDefinition2 = null;
			bool flag = true;
			if (this.FeatureDefinitionReverseLookup.ContainsKey(featid))
			{
				SPVolatileCache<int, Guid> spvolatileCache = this.FeatureDefinitionReverseLookup[featid];
				Guid empty = Guid.Empty;
				if (spvolatileCache != null && spvolatileCache.TryGetValue(compatibilityLevel, out empty))
				{
					spfeatureDefinition2 = base.GetValue<SPFeatureDefinition>(empty);
					if (spfeatureDefinition2 == null)
					{
						spvolatileCache.Invalidate(compatibilityLevel);
					}
					else
					{
						flag = false;
					}
				}
				if (flag && (spvolatileCache == null || spvolatileCache.Count == 0))
				{
					this.FeatureDefinitionReverseLookup.Invalidate(featid);
				}
			}
			if (flag)
			{
				string text = SPFeatureDefinition.BuildFeatureDefintionName(featid, compatibilityLevel);
				spfeatureDefinition2 = base.GetValue(typeof(SPFeatureDefinition), text) as SPFeatureDefinition;
				if (spfeatureDefinition2 != null)
				{
					this.UpdateFeatureDefinitionReverseLookup(spfeatureDefinition2.FeatureId, spfeatureDefinition2.CompatibilityLevel, spfeatureDefinition2.Id);
				}
			}
			return spfeatureDefinition2;
		}

		// Token: 0x06005D23 RID: 23843 RVA: 0x002C8E00 File Offset: 0x002C7000
		internal SPFeatureDefinition GetFeatureDefinition(string featureDisplayName, int compatibilityLevel)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			foreach (SPFeatureDefinition spfeatureDefinition in this)
			{
				if (string.Compare(spfeatureDefinition.DisplayName, featureDisplayName, StringComparison.OrdinalIgnoreCase) == 0 && spfeatureDefinition.CompatibilityLevel == compatibilityLevel)
				{
					return spfeatureDefinition;
				}
			}
			return null;
		}

		// Token: 0x06005D24 RID: 23844 RVA: 0x002C8E8C File Offset: 0x002C708C
		private Dictionary<int, Dictionary<string, string>> GetFeaturePaths()
		{
			Dictionary<int, Dictionary<string, string>> dictionary = new Dictionary<int, Dictionary<string, string>>();
			string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
			int i = 15;
			while (i >= 12)
			{
				int num = i;
				if (i < 14)
				{
					num = 14;
				}
				if (!dictionary.ContainsKey(num))
				{
					dictionary[num] = new Dictionary<string, string>();
				}
				string featuresRoot = SPFeatureDefinition.GetFeaturesRoot(i--, genericSetupPathBase);
				try
				{
					string[] directories = Directory.GetDirectories(featuresRoot);
					foreach (string text in directories)
					{
						string fileName = Path.GetFileName(text);
						if (!dictionary[num].ContainsKey(fileName))
						{
							dictionary[num][fileName] = text;
						}
					}
				}
				catch (DirectoryNotFoundException)
				{
				}
			}
			return dictionary;
		}

		// Token: 0x06005D25 RID: 23845 RVA: 0x002C8F48 File Offset: 0x002C7148
		public ArrayList ScanForFeatures(Guid solutionId, bool ScanOnly, bool force)
		{
			ArrayList arrayList;
			return this.ScanForFeaturesCore(solutionId, ScanOnly, force, out arrayList);
		}

		// Token: 0x06005D26 RID: 23846 RVA: 0x002C8F60 File Offset: 0x002C7160
		internal ArrayList ScanForFeaturesCore(Guid solid, bool fScanOnly, bool fForce, out ArrayList rgpathFailedFeatures)
		{
			SPFeatureDefinition.GetFarmFeaturesRoot(15);
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			Dictionary<int, Dictionary<string, string>> featurePaths = this.GetFeaturePaths();
			foreach (int num in featurePaths.Keys)
			{
				Dictionary<string, string> dictionary = featurePaths[num];
				foreach (KeyValuePair<string, string> keyValuePair in dictionary)
				{
					string[] files = Directory.GetFiles(keyValuePair.Value, "feature.xml");
					if (files.Length >= 1)
					{
						string text = files[0];
						int num2 = text.LastIndexOf('\\');
						num2 = text.Substring(0, num2 - 1).LastIndexOf('\\');
						if (num2 > 0 && num2 < text.Length - 1)
						{
							text = text.Substring(num2 + 1);
						}
						try
						{
							Guid guid;
							Guid guid2;
							SPFeatureScope spfeatureScope;
							SPFeatureDefinition.GetFarmFeatureIdSolutionIdAndScope(text, num, out guid, out guid2, out spfeatureScope);
							SPFeatureDefinition spfeatureDefinition = this[guid, num];
							bool flag = fForce;
							if (spfeatureDefinition != null && spfeatureDefinition.AlwaysForceInstall)
							{
								flag = true;
							}
							if (spfeatureDefinition == null || flag)
							{
								bool flag2 = solid == guid2;
								if (flag2)
								{
									if (fScanOnly)
									{
										if (spfeatureDefinition == null)
										{
											arrayList.Add(text);
										}
									}
									else
									{
										try
										{
											this.Add(text, num, guid2, flag);
										}
										catch (DuplicateNameException)
										{
											if (!fForce)
											{
												throw;
											}
										}
										arrayList.Add(text);
									}
								}
							}
						}
						catch (Exception ex)
						{
							string text2 = SPResource.GetString("ScanForFeaturesFailed", new object[] { text }) + ": " + ex.ToString();
							ULS.SendTraceTag(943219513U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text2);
							arrayList2.Add(new string[] { text, ex.Message });
						}
					}
				}
			}
			rgpathFailedFeatures = arrayList2;
			return arrayList;
		}

		// Token: 0x17001A0F RID: 6671
		// (get) Token: 0x06005D27 RID: 23847 RVA: 0x002C91B4 File Offset: 0x002C73B4
		internal int Hash
		{
			get
			{
				if (this.m_hash == null)
				{
					this.m_hash = new int?(0);
					foreach (SPFeatureDefinition spfeatureDefinition in this)
					{
						try
						{
							this.m_hash ^= spfeatureDefinition.Hash;
						}
						catch (Exception ex)
						{
							if (SPKillSwitch.IsActivated(SPFeatureDefinitionCollection.DoNotIgnoreFeatureHashRetrievalFailuresKillSwitchGuid, "2/8/2017", "SPFeatureDefinitionCollection_DoNotIgnoreFeatureHashRetrievalFailures"))
							{
								throw;
							}
							ULS.SendTraceTag(21549958U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Failed to get hash for Feature '{0}' (Id: '{1}';  Exception: '{2}')", new object[]
							{
								spfeatureDefinition.DisplayName,
								spfeatureDefinition.FeatureId.ToString(),
								ex.ToString()
							});
						}
					}
				}
				return this.m_hash.Value;
			}
		}

		// Token: 0x06005D28 RID: 23848 RVA: 0x002C92D4 File Offset: 0x002C74D4
		internal SPFeatureDefinitionCollection(SPPersistedObject parent)
			: base(parent)
		{
			this.FeatureDefinitionReverseLookup = new SPVolatileCache<Guid, SPVolatileCache<int, Guid>>();
			if (base.Parent.PersistedStoreProvider is SPUserCodeFeatureDefinitionProvider)
			{
				ULS.SendTraceTag(2421700U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Skip initializating feature definition reservse lookup table and use delayed initialization.");
				return;
			}
			foreach (SPFeatureDefinition spfeatureDefinition in this)
			{
				this.UpdateFeatureDefinitionReverseLookup(spfeatureDefinition.FeatureId, spfeatureDefinition.CompatibilityLevel, spfeatureDefinition.Id);
			}
		}

		// Token: 0x06005D29 RID: 23849 RVA: 0x002C9368 File Offset: 0x002C7568
		private void UpdateFeatureDefinitionReverseLookup(Guid featureId, int compatibilityLevel, Guid ObjectId)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			if (base.Parent.PersistedStoreProvider is SPUserCodeFeatureDefinitionProvider)
			{
				return;
			}
			SPVolatileCache<int, Guid> spvolatileCache = null;
			if (this.FeatureDefinitionReverseLookup.ContainsKey(featureId))
			{
				spvolatileCache = this.FeatureDefinitionReverseLookup[featureId];
			}
			if (spvolatileCache == null)
			{
				spvolatileCache = new SPVolatileCache<int, Guid>();
			}
			else
			{
				spvolatileCache.Invalidate(compatibilityLevel);
			}
			spvolatileCache.FindAndAddValue(compatibilityLevel, ObjectId);
			this.FeatureDefinitionReverseLookup[featureId] = spvolatileCache;
		}

		// Token: 0x04003825 RID: 14373
		internal static Guid DoNotIgnoreFeatureHashRetrievalFailuresKillSwitchGuid = new Guid("5AC15E91-216C-45A5-B5B5-372B6A8D1A1C");

		// Token: 0x04003826 RID: 14374
		private int? m_hash;

		// Token: 0x04003827 RID: 14375
		private SPVolatileCache<Guid, SPVolatileCache<int, Guid>> FeatureDefinitionReverseLookup;
	}
}

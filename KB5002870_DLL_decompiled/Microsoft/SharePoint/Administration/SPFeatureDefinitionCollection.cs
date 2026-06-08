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

namespace Microsoft.SharePoint.Administration;

[Guid("E8FDC5F0-9083-457f-AF33-5FB236AAB658")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureDefinitionCollection : SPPersistedChildCollection<SPFeatureDefinition>
{
	internal static Guid DoNotIgnoreFeatureHashRetrievalFailuresKillSwitchGuid = new Guid("5AC15E91-216C-45A5-B5B5-372B6A8D1A1C");

	private int? m_hash;

	private SPVolatileCache<Guid, SPVolatileCache<int, Guid>> FeatureDefinitionReverseLookup;

	public new SPFeatureDefinition this[Guid featureId] => this[featureId, 15];

	public SPFeatureDefinition this[Guid featureId, int compatibilityLevel]
	{
		get
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
			}
			for (int num = compatibilityLevel; num >= 14; num--)
			{
				SPFeatureDefinition featureDefinition = GetFeatureDefinition(featureId, num);
				if (null != featureDefinition)
				{
					try
					{
						featureDefinition.EnsureGlobalDefinition();
						return featureDefinition;
					}
					catch
					{
						ULS.SendTraceTag(1718826805u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Feature definition missing for Feature '{0}' (Id: '{1}'; CompatibilityLevel: '{2}')", new object[3]
						{
							featureDefinition.DisplayName,
							featureDefinition.FeatureId.ToString(),
							featureDefinition.CompatibilityLevel.ToString(CultureInfo.InvariantCulture)
						}));
						return null;
					}
				}
			}
			return null;
		}
	}

	public new SPFeatureDefinition this[string featureName] => this[featureName, 15];

	public SPFeatureDefinition this[string featureName, int compatibilityLevel]
	{
		get
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
			}
			for (int num = compatibilityLevel; num >= 14; num--)
			{
				SPFeatureDefinition featureDefinition = GetFeatureDefinition(featureName, num);
				if (null != featureDefinition)
				{
					try
					{
						featureDefinition.EnsureGlobalDefinition();
						return featureDefinition;
					}
					catch
					{
						ULS.SendTraceTag(591553u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Feature definition missing for Feature '{0}' (Id: '{1}'; CompatibilityLevel: '{2}')", new object[3]
						{
							featureDefinition.DisplayName,
							featureDefinition.FeatureId.ToString(),
							featureDefinition.CompatibilityLevel.ToString(CultureInfo.InvariantCulture)
						}));
						return null;
					}
				}
			}
			return null;
		}
	}

	internal int Hash
	{
		get
		{
			if (!m_hash.HasValue)
			{
				m_hash = 0;
				using IEnumerator<SPFeatureDefinition> enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					SPFeatureDefinition current = enumerator.Current;
					try
					{
						m_hash ^= current.Hash;
					}
					catch (Exception ex)
					{
						if (!SPKillSwitch.IsActivated(DoNotIgnoreFeatureHashRetrievalFailuresKillSwitchGuid, "2/8/2017", "SPFeatureDefinitionCollection_DoNotIgnoreFeatureHashRetrievalFailures"))
						{
							ULS.SendTraceTag(21549958u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Failed to get hash for Feature '{0}' (Id: '{1}';  Exception: '{2}')", current.DisplayName, current.FeatureId.ToString(), ex.ToString());
							continue;
						}
						throw;
					}
				}
			}
			return m_hash.Value;
		}
	}

	public SPFeatureDefinition Add(string relativePathToFeatureManifest, Guid solutionId)
	{
		return Add(relativePathToFeatureManifest, solutionId, force: false);
	}

	public SPFeatureDefinition Add(string relativePathToFeatureManifest, Guid solutionId, bool force)
	{
		int featureManifestVersionFallback = SPFeatureDefinition.GetFeatureManifestVersionFallback(relativePathToFeatureManifest);
		return Add(relativePathToFeatureManifest, featureManifestVersionFallback, solutionId, force);
	}

	public SPFeatureDefinition Add(string relativePathToFeatureManifest, int compatibilityLevel, Guid solutionId, bool force)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		return AddInternal(relativePathToFeatureManifest, compatibilityLevel, null, solutionId, null, null, force, fDoValidation: true, null);
	}

	internal SPFeatureDefinition AddInternal(string relativePathToFeatureManifest, string pathToFeatureAndElementManifestXsdFile, Guid solutionId, string solutionHash, SPSite site, bool force, bool fDoValidation, SPFeatureDefinitionContext featureDefinitionContext)
	{
		return AddInternal(relativePathToFeatureManifest, 15, pathToFeatureAndElementManifestXsdFile, solutionId, solutionHash, site, force, fDoValidation, featureDefinitionContext);
	}

	internal SPFeatureDefinition AddInternal(string relativePathToFeatureManifest, int compatibilityLevel, string pathToFeatureAndElementManifestXsdFile, Guid solutionId, string solutionHash, SPSite site, bool force, bool fDoValidation, SPFeatureDefinitionContext featureDefinitionContext)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		SPFeatureDefinition featdef;
		try
		{
			featdef = new SPFeatureDefinition(base.Parent, relativePathToFeatureManifest, compatibilityLevel, solutionId, featureDefinitionContext);
		}
		catch
		{
			if (!string.IsNullOrEmpty(solutionHash))
			{
				SPXmlDocCache.Flush();
			}
			throw;
		}
		return AddCore(featdef, site, solutionHash, force, fDoValidation, pathToFeatureAndElementManifestXsdFile);
	}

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
					ULS.SendTraceTag(964325175u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Feature '{0}' failed validation while installing. Exception: {1}", featdef.CompatibilityLevel + "/" + featdef.DisplayName, ex.ToString());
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
				UpdateFeatureDefinitionReverseLookup(featdef.FeatureId, featdef.CompatibilityLevel, ((SPPersistedObject)featdef).Id);
			}
			catch (Exception ex2)
			{
				flag = true;
				if (ex2 is SPUpdatedConcurrencyException || ex2 is ArgumentException)
				{
					string text = SPResource.GetString(CultureInfo.CurrentCulture, "DuplicateFeatureDefinition", featdef.CompatibilityLevel + "/" + featdef.Id);
					ULS.SendTraceTag(943219505u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text);
					if (!fForce)
					{
						throw new InvalidOperationException(text);
					}
				}
				else
				{
					string output = SPResource.GetString(CultureInfo.CurrentCulture, "ExceptionOnFeatureInstall", featdef.CompatibilityLevel + "/" + featdef.Id) + ": " + ex2.ToString();
					ULS.SendTraceTag(943219506u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output);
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
				string output2 = SPResource.GetString(CultureInfo.CurrentCulture, "ExceptionOnFeatureInstall", featdef.CompatibilityLevel + "/" + featdef.Id) + ": " + ex3.ToString();
				ULS.SendTraceTag(943219507u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output2);
				if (!fForce)
				{
					SPSiteFeatureDefinitionContext sPSiteFeatureDefinitionContext = featdef.SPFeatureDefinitionContext as SPSiteFeatureDefinitionContext;
					try
					{
						if (sPSiteFeatureDefinitionContext != null)
						{
							sPSiteFeatureDefinitionContext.AllowRemove = true;
						}
						Remove(featdef.FeatureId, featdef.CompatibilityLevel);
					}
					catch (Exception ex4)
					{
						string output3 = SPResource.GetString(CultureInfo.CurrentCulture, "ExceptionOnFeatureUninstall", featdef.CompatibilityLevel + "/" + featdef.Id) + ": " + ex4.Message;
						ULS.SendTraceTag(943219508u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, output3);
					}
					finally
					{
						if (sPSiteFeatureDefinitionContext != null)
						{
							sPSiteFeatureDefinitionContext.AllowRemove = false;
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
					SPFeature sPFeature = value.Features[featdef.Id];
					if (sPFeature == null)
					{
						value.Features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, fForce, fMarkOnly: false);
					}
				}
				else
				{
					foreach (SPWebApplication webApplication in value.WebApplications)
					{
						SPFeature sPFeature2 = webApplication.Features[featdef.Id];
						if (sPFeature2 == null)
						{
							webApplication.Features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, fForce, fMarkOnly: false);
						}
					}
				}
			}
		}
		catch (Exception ex5)
		{
			flag = true;
			string output4 = SPResource.GetString(CultureInfo.InvariantCulture, "ExceptionOnFeatureInstall", featdef.CompatibilityLevel + "/" + featdef.Id) + ": " + ex5.ToString();
			ULS.SendTraceTag(1718904632u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output4);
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

	public void Remove(Guid featureId, bool force)
	{
		SPFeatureDefinition sPFeatureDefinition = this[featureId];
		if (null != sPFeatureDefinition)
		{
			Remove(featureId, sPFeatureDefinition.CompatibilityLevel, force);
		}
		else if (!force)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureNotCurrentlyInstalled", featureId));
		}
	}

	public void Remove(Guid featureId, int compatibilityLevel, bool force)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		SPFeatureDefinition sPFeatureDefinition = this[featureId, compatibilityLevel];
		bool flag = false;
		bool flag2 = false;
		if (sPFeatureDefinition == null)
		{
			if (!force)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureNotCurrentlyInstalled", compatibilityLevel + "/" + featureId));
			}
		}
		else
		{
			if (sPFeatureDefinition.CompatibilityLevel != compatibilityLevel)
			{
				return;
			}
			bool flag3 = false;
			try
			{
				try
				{
					flag = sPFeatureDefinition.IsAdminScoped;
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
					SPSite site = null;
					SPSiteFeatureDefinitionProvider sPSiteFeatureDefinitionProvider = base.Parent as SPSiteFeatureDefinitionProvider;
					if (null != sPSiteFeatureDefinitionProvider)
					{
						sPSiteFeatureDefinitionProvider.CheckIfAllowedToRemove(sPFeatureDefinition);
						site = sPSiteFeatureDefinitionProvider.Site;
					}
					else if (flag)
					{
						sPFeatureDefinition.DeactivateOnAllScopes(force);
					}
					else if (!force && sPFeatureDefinition.HasActivations)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureHasActivationsUseForce", compatibilityLevel + "/" + featureId));
					}
					try
					{
						sPFeatureDefinition.Uninstall(site);
					}
					catch (Exception ex)
					{
						flag3 = true;
						string output = SPResource.GetString(CultureInfo.InvariantCulture, "ExceptionOnFeatureUninstall", compatibilityLevel + "/" + sPFeatureDefinition.Id) + ": " + ex.Message;
						ULS.SendTraceTag(926246005u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, output);
						if (!force)
						{
							throw;
						}
					}
				}
				try
				{
					Guid featureId2 = sPFeatureDefinition.FeatureId;
					int compatibilityLevel2 = sPFeatureDefinition.CompatibilityLevel;
					sPFeatureDefinition.Delete();
					if (FeatureDefinitionReverseLookup.ContainsKey(featureId2))
					{
						SPVolatileCache<int, Guid> sPVolatileCache = FeatureDefinitionReverseLookup[featureId2];
						sPVolatileCache?.Invalidate(compatibilityLevel2);
						if (sPVolatileCache == null || sPVolatileCache.Count == 0)
						{
							FeatureDefinitionReverseLookup.Invalidate(featureId2);
						}
					}
				}
				catch (Exception ex2)
				{
					flag3 = true;
					string output2 = SPResource.GetString(CultureInfo.InvariantCulture, "ExceptionOnFeatureUninstall", compatibilityLevel + "/" + sPFeatureDefinition.Id) + ": " + ex2.Message;
					ULS.SendTraceTag(943219510u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output2);
				}
			}
			catch (Exception ex3)
			{
				flag3 = true;
				string output3 = SPResource.GetString(CultureInfo.InvariantCulture, "ExceptionOnFeatureUninstall", compatibilityLevel + "/" + sPFeatureDefinition.Id) + ": " + ex3.ToString();
				ULS.SendTraceTag(1718904633u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output3);
				if (!force)
				{
					throw;
				}
			}
			finally
			{
				if (flag3)
				{
					sPFeatureDefinition.FlushCachedDefinition();
					if (sPFeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm)
					{
						SPXmlDocCache.Flush();
					}
				}
			}
		}
	}

	public override void Remove(Guid featureId)
	{
		Remove(featureId, force: false);
	}

	public void Remove(Guid featureId, int compatibilitLevel)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilitLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilitLevel));
		}
		Remove(featureId, compatibilitLevel, force: false);
	}

	public void Remove(string relativePathToFeatureManifest)
	{
		Remove(relativePathToFeatureManifest, force: false);
	}

	public void Remove(string relativePathToFeatureManifest, bool force)
	{
		List<SPFeatureDefinition> featureDefintionList = GetFeatureDefintionList(relativePathToFeatureManifest);
		SPFeatureDefinition sPFeatureDefinition = null;
		foreach (SPFeatureDefinition item in featureDefintionList)
		{
			if (null == sPFeatureDefinition)
			{
				sPFeatureDefinition = item;
			}
			else if (sPFeatureDefinition.CompatibilityLevel < item.CompatibilityLevel)
			{
				sPFeatureDefinition = item;
			}
		}
		if (null != sPFeatureDefinition)
		{
			Remove(relativePathToFeatureManifest, sPFeatureDefinition.CompatibilityLevel, force);
		}
	}

	public void Remove(string relativePathToFeatureManifest, int compatibilityLevel)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		Remove(relativePathToFeatureManifest, compatibilityLevel, force: false);
	}

	public void Remove(string relativePathToFeatureManifest, int compatibilityLevel, bool force)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		SPFeatureDefinition.GetFeatureIdAndScope(relativePathToFeatureManifest, compatibilityLevel, out var featid, out var _);
		Remove(featid, compatibilityLevel, force);
	}

	internal List<SPFeatureDefinition> GetFeatureDefintionList(int compatibilityLevel)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		return GetFeatureDefintionList(compatibilityLevel, fFallback: false);
	}

	internal List<SPFeatureDefinition> GetFeatureDefintionList(int compatibilityLevel, bool fFallback)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		Dictionary<Guid, SPFeatureDefinition> dictionary = new Dictionary<Guid, SPFeatureDefinition>();
		using (IEnumerator<SPFeatureDefinition> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPFeatureDefinition current = enumerator.Current;
				if (!dictionary.ContainsKey(current.FeatureId))
				{
					if (fFallback)
					{
						if (current.CompatibilityLevel <= compatibilityLevel)
						{
							dictionary.Add(current.FeatureId, current);
						}
					}
					else if (current.CompatibilityLevel == compatibilityLevel)
					{
						dictionary.Add(current.FeatureId, current);
					}
				}
				else
				{
					SPFeatureDefinition sPFeatureDefinition = dictionary[current.FeatureId];
					if (sPFeatureDefinition.CompatibilityLevel != compatibilityLevel && fFallback && current.CompatibilityLevel > sPFeatureDefinition.CompatibilityLevel && current.CompatibilityLevel <= compatibilityLevel)
					{
						dictionary[current.FeatureId] = current;
					}
				}
			}
		}
		return new List<SPFeatureDefinition>(dictionary.Values);
	}

	internal List<SPFeatureDefinition> GetFeatureDefintionList(Guid featid)
	{
		List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
		for (int num = 15; num >= 14; num--)
		{
			SPFeatureDefinition featureDefinition = GetFeatureDefinition(featid, num);
			if (featureDefinition != null)
			{
				list.Add(featureDefinition);
			}
		}
		return list;
	}

	internal List<SPFeatureDefinition> GetFeatureDefintionList(string relativePathToFeatureManifest)
	{
		List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
		using IEnumerator<SPFeatureDefinition> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPFeatureDefinition current = enumerator.Current;
			if (string.Compare(current.ManifestPath, relativePathToFeatureManifest, StringComparison.OrdinalIgnoreCase) == 0)
			{
				list.Add(current);
			}
		}
		return list;
	}

	internal SPFeatureDefinition GetDefintionForFeatureWithFallback(SPFeature feature, int compatibilityLevel, bool bStandardOnly)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		SPFeatureDefinition sPFeatureDefinition = null;
		SPUserCodeFeatureDefinitionProvider sPUserCodeFeatureDefinitionProvider = base.Parent.PersistedStoreProvider as SPUserCodeFeatureDefinitionProvider;
		if (null != sPUserCodeFeatureDefinitionProvider && feature.SolutionDelayLoadInformation != null)
		{
			if (bStandardOnly)
			{
				return null;
			}
			if (string.IsNullOrEmpty(feature.SolutionDelayLoadInformation.SolutionHash))
			{
				ULS.SendTraceTag(2238418u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "No solution found for feature {0}", feature.DefinitionId);
				return null;
			}
			return sPUserCodeFeatureDefinitionProvider.GetDelayLoadSolutionFeatureDefinition(feature, compatibilityLevel);
		}
		return this[feature.DefinitionId, compatibilityLevel];
	}

	internal SPFeatureDefinition GetFeatureDefinition(Guid featid, int compatibilityLevel)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		if (base.Parent.PersistedStoreProvider is SPUserCodeFeatureDefinitionProvider)
		{
			using (IEnumerator<SPFeatureDefinition> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SPFeatureDefinition current = enumerator.Current;
					if (current.FeatureId == featid && current.CompatibilityLevel == compatibilityLevel)
					{
						return current;
					}
				}
			}
			return null;
		}
		SPFeatureDefinition sPFeatureDefinition = null;
		bool flag = true;
		if (FeatureDefinitionReverseLookup.ContainsKey(featid))
		{
			SPVolatileCache<int, Guid> sPVolatileCache = FeatureDefinitionReverseLookup[featid];
			Guid retval = Guid.Empty;
			if (sPVolatileCache != null && sPVolatileCache.TryGetValue(compatibilityLevel, out retval))
			{
				sPFeatureDefinition = GetValue<SPFeatureDefinition>(retval);
				if (sPFeatureDefinition == null)
				{
					sPVolatileCache.Invalidate(compatibilityLevel);
				}
				else
				{
					flag = false;
				}
			}
			if (flag && (sPVolatileCache == null || sPVolatileCache.Count == 0))
			{
				FeatureDefinitionReverseLookup.Invalidate(featid);
			}
		}
		if (flag)
		{
			string name = SPFeatureDefinition.BuildFeatureDefintionName(featid, compatibilityLevel);
			sPFeatureDefinition = GetValue(typeof(SPFeatureDefinition), name) as SPFeatureDefinition;
			if (sPFeatureDefinition != null)
			{
				UpdateFeatureDefinitionReverseLookup(sPFeatureDefinition.FeatureId, sPFeatureDefinition.CompatibilityLevel, ((SPPersistedObject)sPFeatureDefinition).Id);
			}
		}
		return sPFeatureDefinition;
	}

	internal SPFeatureDefinition GetFeatureDefinition(string featureDisplayName, int compatibilityLevel)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		using (IEnumerator<SPFeatureDefinition> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPFeatureDefinition current = enumerator.Current;
				if (string.Compare(current.DisplayName, featureDisplayName, StringComparison.OrdinalIgnoreCase) == 0 && current.CompatibilityLevel == compatibilityLevel)
				{
					return current;
				}
			}
		}
		return null;
	}

	private Dictionary<int, Dictionary<string, string>> GetFeaturePaths()
	{
		Dictionary<int, Dictionary<string, string>> dictionary = new Dictionary<int, Dictionary<string, string>>();
		string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
		int num = 15;
		while (num >= 12)
		{
			int key = num;
			if (num < 14)
			{
				key = 14;
			}
			if (!dictionary.ContainsKey(key))
			{
				dictionary[key] = new Dictionary<string, string>();
			}
			string featuresRoot = SPFeatureDefinition.GetFeaturesRoot(num--, genericSetupPathBase);
			try
			{
				string[] directories = Directory.GetDirectories(featuresRoot);
				string[] array = directories;
				foreach (string text in array)
				{
					string fileName = Path.GetFileName(text);
					if (!dictionary[key].ContainsKey(fileName))
					{
						dictionary[key][fileName] = text;
					}
				}
			}
			catch (DirectoryNotFoundException)
			{
			}
		}
		return dictionary;
	}

	public ArrayList ScanForFeatures(Guid solutionId, bool ScanOnly, bool force)
	{
		ArrayList rgpathFailedFeatures;
		return ScanForFeaturesCore(solutionId, ScanOnly, force, out rgpathFailedFeatures);
	}

	internal ArrayList ScanForFeaturesCore(Guid solid, bool fScanOnly, bool fForce, out ArrayList rgpathFailedFeatures)
	{
		SPFeatureDefinition.GetFarmFeaturesRoot(15);
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		Dictionary<int, Dictionary<string, string>> featurePaths = GetFeaturePaths();
		foreach (int key in featurePaths.Keys)
		{
			Dictionary<string, string> dictionary = featurePaths[key];
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				string[] files = Directory.GetFiles(item.Value, "feature.xml");
				if (files.Length < 1)
				{
					continue;
				}
				string text = files[0];
				int num = text.LastIndexOf('\\');
				num = text.Substring(0, num - 1).LastIndexOf('\\');
				if (num > 0 && num < text.Length - 1)
				{
					text = text.Substring(num + 1);
				}
				try
				{
					SPFeatureDefinition.GetFarmFeatureIdSolutionIdAndScope(text, key, out var featureId, out var solutionId, out var _);
					SPFeatureDefinition sPFeatureDefinition = this[featureId, key];
					bool flag = fForce;
					if (sPFeatureDefinition != null && sPFeatureDefinition.AlwaysForceInstall)
					{
						flag = true;
					}
					if ((!(sPFeatureDefinition == null) && !flag) || !(solid == solutionId))
					{
						continue;
					}
					if (fScanOnly)
					{
						if (sPFeatureDefinition == null)
						{
							arrayList.Add(text);
						}
						continue;
					}
					try
					{
						Add(text, key, solutionId, flag);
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
				catch (Exception ex2)
				{
					string output = SPResource.GetString("ScanForFeaturesFailed", text) + ": " + ex2.ToString();
					ULS.SendTraceTag(943219513u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output);
					arrayList2.Add(new string[2] { text, ex2.Message });
				}
			}
		}
		rgpathFailedFeatures = arrayList2;
		return arrayList;
	}

	internal SPFeatureDefinitionCollection(SPPersistedObject parent)
		: base(parent)
	{
		FeatureDefinitionReverseLookup = new SPVolatileCache<Guid, SPVolatileCache<int, Guid>>();
		if (base.Parent.PersistedStoreProvider is SPUserCodeFeatureDefinitionProvider)
		{
			ULS.SendTraceTag(2421700u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Skip initializating feature definition reservse lookup table and use delayed initialization.");
			return;
		}
		using IEnumerator<SPFeatureDefinition> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPFeatureDefinition current = enumerator.Current;
			UpdateFeatureDefinitionReverseLookup(current.FeatureId, current.CompatibilityLevel, ((SPPersistedObject)current).Id);
		}
	}

	private void UpdateFeatureDefinitionReverseLookup(Guid featureId, int compatibilityLevel, Guid ObjectId)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		if (!(base.Parent.PersistedStoreProvider is SPUserCodeFeatureDefinitionProvider))
		{
			SPVolatileCache<int, Guid> sPVolatileCache = null;
			if (FeatureDefinitionReverseLookup.ContainsKey(featureId))
			{
				sPVolatileCache = FeatureDefinitionReverseLookup[featureId];
			}
			if (sPVolatileCache == null)
			{
				sPVolatileCache = new SPVolatileCache<int, Guid>();
			}
			else
			{
				sPVolatileCache.Invalidate(compatibilityLevel);
			}
			sPVolatileCache.FindAndAddValue(compatibilityLevel, ObjectId);
			FeatureDefinitionReverseLookup[featureId] = sPVolatileCache;
		}
	}
}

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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPUserSolutionCollection : SPBaseCollection
{
	private SPSite m_site;

	private SPWeb m_web;

	private List<SPUserSolution> m_userSolutionsList;

	private bool m_IsDirty;

	private SPFeatureDefinitionScope m_featDefScope;

	private Dictionary<Guid, SPUserSolution> m_delayLoadSolutions = new Dictionary<Guid, SPUserSolution>();

	private SPSolutionLevel m_solutionLevel = SPSolutionLevel.Active;

	private static readonly Guid BlockSandboxedCodeActivationAndExecution = new Guid("8c523a97-fce5-4bb0-9d79-091219162256");

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureSolutionData();
			return m_userSolutionsList.Count;
		}
	}

	internal override bool IsDirty => m_IsDirty;

	internal SPSite Site => m_site;

	internal int SiteCompatibilityLevel => m_site.CompatibilityLevel;

	internal SPUserSolution this[int index] => (SPUserSolution)ItemAtIndex(index);

	public SPUserSolution this[Guid solutionId]
	{
		get
		{
			EnsureSolutionData();
			foreach (SPUserSolution userSolutions in m_userSolutionsList)
			{
				if (userSolutions.SolutionId.Equals(solutionId))
				{
					return userSolutions;
				}
			}
			return null;
		}
	}

	internal SPUserSolutionCollection(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_site = site;
		m_featDefScope = SPFeatureDefinitionScope.Site;
	}

	internal SPUserSolutionCollection(SPWeb web)
		: this(web, SPSolutionLevel.Active)
	{
	}

	internal SPUserSolutionCollection(SPWeb web, SPSolutionLevel solutionLevel)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_site = web.Site;
		m_web = web;
		m_featDefScope = SPFeatureDefinitionScope.Web;
		m_solutionLevel = solutionLevel;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPUserSolution Add(int solutionGalleryItemId)
	{
		if (SPFeatureDefinitionScope.Site != m_featDefScope)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotAddSiteScopeSolutionToWebScopeCollection"));
		}
		EnsureSolutionData();
		SPList sPList = null;
		SPWeb rootWeb = m_site.RootWeb;
		if (rootWeb != null)
		{
			sPList = rootWeb.GetCatalog(SPListTemplateType.SolutionCatalog);
		}
		if (sPList == null)
		{
			throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied"));
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name='ID'/><Value Type='i4'>" + solutionGalleryItemId + "</Value></Eq></Where>";
		sPQuery.SingleItemId = solutionGalleryItemId;
		sPQuery.ViewFields = "<FieldRef Name='ID'/><FieldRef Name='SolutionId'/><FieldRef Name='SolutionHash'/>";
		SPListItemCollection items = sPList.GetItems(sPQuery);
		if (items.Count <= 0)
		{
			throw new ArgumentOutOfRangeException("solutionGalleryItemId");
		}
		SPListItem sPListItem = items[0];
		string g = sPListItem["SolutionId"] as string;
		string str = sPListItem["SolutionHash"] as string;
		Guid solutionId = new Guid(g);
		SPUserSolution sPUserSolution = this[solutionId];
		if (sPUserSolution != null)
		{
			SPUserSolution.EnsureCurrentUserCanActivateSolution(m_site, sPUserSolution.HasAssemblies);
		}
		if (sPUserSolution != null && SPUtility.StsCompareStrings(sPUserSolution.Signature, str))
		{
			return sPUserSolution;
		}
		return AddOrUpgrade(sPListItem, sPUserSolution);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPUserSolution Add(SPUserCodeSolutionPackage solutionPackage)
	{
		if (solutionPackage == null)
		{
			throw new ArgumentNullException("solutionPackage");
		}
		if (SPFeatureDefinitionScope.Web == m_featDefScope)
		{
			if (!solutionPackage.ValidAtWebScope)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotAddSiteScopeSolutionToWebScopeCollection"));
			}
		}
		else if (!solutionPackage.ValidAtSiteScope)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotAddWebScopeSolutionToSiteScopeCollection"));
		}
		EnsureSolutionData();
		SPUserSolution sPUserSolution = this[solutionPackage.SolutionId];
		if (sPUserSolution != null)
		{
			SPUserSolution.EnsureCurrentUserCanActivateSolution(m_site, sPUserSolution.HasAssemblies);
		}
		if (sPUserSolution != null && SPUtility.StsCompareStrings(sPUserSolution.Signature, solutionPackage.SolutionHash))
		{
			return sPUserSolution;
		}
		return AddOrUpgrade(solutionPackage, sPUserSolution);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Remove(SPUserSolution solution)
	{
		if (solution == null)
		{
			throw new ArgumentNullException("solution");
		}
		EnsureSolutionData();
		SPUserSolution sPUserSolution = this[solution.SolutionId];
		if (sPUserSolution == null || sPUserSolution.Signature != solution.Signature)
		{
			throw new ArgumentOutOfRangeException("solution");
		}
		SPUserSolution.EnsureCurrentUserCanActivateSolution(m_site, sPUserSolution.HasAssemblies);
		RemoveSolution(solution, deactivateFeatures: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPUserSolution[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		EnsureSolutionData();
		return m_userSolutionsList[iIndex];
	}

	internal override void Undirty()
	{
		m_IsDirty = false;
	}

	private void RemoveSolution(SPUserSolution solution, bool deactivateFeatures)
	{
		if (deactivateFeatures)
		{
			RemoveFeatureInstances(solution);
		}
		RemoveSolutionDefinitions(solution);
		RemoveSolutionFromTable(m_site, solution);
		solution.FeatureDefinitionContext.Invalidate("manifest.xml");
		m_userSolutionsList.Remove(solution);
		solution.SetParent(null);
		m_IsDirty = true;
	}

	private void RemoveSolutionDefinitions(SPUserSolution solution)
	{
		SPFeatureDefinitionCollection existingFeatureDefinitions = GetExistingFeatureDefinitions();
		List<SPFeatureDefinition> featureDefinitionsInSolution = GetFeatureDefinitionsInSolution(solution);
		foreach (SPFeatureDefinition item in featureDefinitionsInSolution)
		{
			SPUserCodeFeatureDefinitionContext sPUserCodeFeatureDefinitionContext = item.SPFeatureDefinitionContext as SPUserCodeFeatureDefinitionContext;
			try
			{
				sPUserCodeFeatureDefinitionContext.AllowRemove = true;
				existingFeatureDefinitions.Remove(item.FeatureId, force: true);
			}
			finally
			{
				sPUserCodeFeatureDefinitionContext.AllowRemove = false;
			}
		}
	}

	internal SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature)
	{
		if (feature.FeatureDefinitionScope != m_featDefScope)
		{
			ULS.SendTraceTag(2238435u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Definition Scope Mismatch {0}.", feature.DefinitionId);
			throw SPUtility.GetStandardArgumentException("feature");
		}
		if (feature.SolutionDelayLoadInformation == null)
		{
			ULS.SendTraceTag(2238464u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Attempt to create a solution in delay mode without proper data {0}.", feature.DefinitionId);
			return null;
		}
		SPUserSolutionDelayLoadInformation solutionDelayLoadInformation = feature.SolutionDelayLoadInformation;
		if (m_userSolutionsList != null)
		{
			SPUserSolution sPUserSolution = this[feature.SolutionId];
			if (sPUserSolution != null && string.CompareOrdinal(sPUserSolution.Signature, solutionDelayLoadInformation.SolutionHash) != 0)
			{
				sPUserSolution = null;
			}
			return sPUserSolution;
		}
		if (string.IsNullOrEmpty(solutionDelayLoadInformation.SolutionHash))
		{
			return null;
		}
		SPUserSolution value = null;
		if (!m_delayLoadSolutions.TryGetValue(feature.SolutionId, out value))
		{
			value = new SPUserSolution(solutionDelayLoadInformation.Name, feature.SolutionId, feature.SolutionWebId, feature.SolutionLevel, solutionDelayLoadInformation.AppInstanceId, feature.FeatureDefinitionScope, solutionDelayLoadInformation.SolutionHash, solutionDelayLoadInformation.Status, solutionDelayLoadInformation.HasAssemblies, solutionDelayLoadInformation.SolutionFlags, delayLoad: true, null, null);
			value.SetParent(this);
			m_delayLoadSolutions.Add(feature.SolutionId, value);
		}
		return value;
	}

	internal void EnsureSolutionData()
	{
		if (m_userSolutionsList != null)
		{
			return;
		}
		Dictionary<Guid, SPUserSolution> dictionary = new Dictionary<Guid, SPUserSolution>();
		if (m_site != null && m_site.UserSolutionActivated)
		{
			Guid? guid = null;
			if (SPFeatureDefinitionScope.Web == m_featDefScope)
			{
				guid = m_web.ID;
			}
			string resourceFileFeatureRelativePath = SPFeatureDefinition.GetResourceFileFeatureRelativePath(Thread.CurrentThread.CurrentUICulture);
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, (SPFeatureDefinitionScope.Web == m_featDefScope) ? ((SPSecurableObject)m_web) : ((SPSecurableObject)new SPNoCheckSecurableObject())))
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSolutionsData(m_site.ID, guid, (int)m_solutionLevel, resourceFileFeatureRelativePath);
				using SqlDataReader sqlDataReader = m_site.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					string name = sqlDataReader.GetString(0);
					Guid guid2 = sqlDataReader.GetGuid(1);
					Guid? appInstanceId = (sqlDataReader.IsDBNull(2) ? ((Guid?)null) : new Guid?(sqlDataReader.GetGuid(2)));
					SPSolutionLevel @int = (SPSolutionLevel)sqlDataReader.GetInt32(3);
					string signature = sqlDataReader.GetString(4);
					int int2 = sqlDataReader.GetInt16(5);
					bool hasAssemblies = ((sqlDataReader.GetByte(6) != 0) ? true : false);
					SPUserSolutionFlags int3 = (SPUserSolutionFlags)sqlDataReader.GetInt32(7);
					byte[] array = null;
					byte[] array2 = null;
					if (!sqlDataReader.IsDBNull(8))
					{
						long bytes = sqlDataReader.GetBytes(8, 0L, null, 0, 0);
						if (0 < bytes)
						{
							array = new byte[bytes];
							bytes = sqlDataReader.GetBytes(8, 0L, array, 0, (int)bytes);
						}
					}
					if (!sqlDataReader.IsDBNull(9))
					{
						long bytes = sqlDataReader.GetBytes(9, 0L, null, 0, 0);
						if (0 < bytes)
						{
							array2 = new byte[bytes];
							bytes = sqlDataReader.GetBytes(9, 0L, array2, 0, (int)bytes);
						}
					}
					SPUserSolution value = null;
					if (!m_delayLoadSolutions.TryGetValue(guid2, out value))
					{
						value = new SPUserSolution(name, guid2, guid, @int, appInstanceId, m_featDefScope, signature, (SPUserSolutionStatus)int2, hasAssemblies, int3, delayLoad: true, null, null);
						value.SetParent(this);
					}
					value.SetContent(signature, array, array2, (SPUserSolutionStatus)int2, int3);
					dictionary.Add(guid2, value);
				}
				sqlDataReader.NextResult();
				while (sqlDataReader.Read())
				{
					SPUserSolutionFile solutionFileFromDataReader = SPUserSolutionFile.GetSolutionFileFromDataReader(sqlDataReader);
					if (dictionary.TryGetValue(solutionFileFromDataReader.SolutionId, out var value2))
					{
						value2.AddSolutionFileToRequestCache(solutionFileFromDataReader);
					}
				}
			}
			foreach (SPUserSolution value3 in dictionary.Values)
			{
				if (value3.Flags.HasFlag(SPUserSolutionFlags.FormatSolutionFiles))
				{
					value3.SetSolutionFileRequestCacheResouceRelativePath(resourceFileFeatureRelativePath);
				}
			}
		}
		List<SPUserSolution> list = new List<SPUserSolution>();
		foreach (SPUserSolution value4 in dictionary.Values)
		{
			list.Add(value4);
		}
		m_userSolutionsList = list;
	}

	private SPUserSolution AddOrUpgrade(SPListItem item, SPUserSolution existingSolution)
	{
		SPUserSolution sPUserSolution = null;
		SPFileLevel level = item.File.Level;
		if (SPFileLevel.Published != level)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1439699u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "item", typeof(ArgumentException));
		}
		string solutionHash = item["SolutionHash"] as string;
		string solutionName = item["FileLeafRef"] as string;
		SPFile file = item.File;
		byte[] fileBytes = file.OpenBinary();
		int iD = item.ID;
		SPUserCodeSolutionPackage solutionPackage = null;
		try
		{
			SecurityContext.RunAsProcess(delegate
			{
				solutionPackage = SPSolutionLanguagePack.CreateSolutionPackage(m_site.Request, solutionName, solutionHash, fileBytes);
			});
			return AddOrUpgrade(solutionPackage, iD, existingSolution);
		}
		finally
		{
			if (solutionPackage != null)
			{
				SecurityContext.RunAsProcess(delegate
				{
					solutionPackage.CloseTempDirectory(delete: true);
				});
			}
		}
	}

	private SPUserSolution AddOrUpgrade(SPUserCodeSolutionPackage package, SPUserSolution existingSolution)
	{
		int solutionGalleryItemId = -1;
		return AddOrUpgrade(package, solutionGalleryItemId, existingSolution);
	}

	private SPFeatureDefinitionCollection GetExistingFeatureDefinitions()
	{
		if (SPFeatureDefinitionScope.Web == m_featDefScope)
		{
			return m_web.FeatureDefinitions;
		}
		return m_site.FeatureDefinitions;
	}

	private SPUserSolution AddOrUpgrade(SPUserCodeSolutionPackage solutionPackage, int solutionGalleryItemId, SPUserSolution existingSolution)
	{
		SPUserSolution userSolution = null;
		SecurityContext.RunAsProcess(delegate
		{
			if (!SPSolutionValidationManager.IsValidSolution(m_site, m_web, solutionPackage, validatingForRunningSolution: false))
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SolutionValidationFailed"));
			}
			if (solutionPackage.WspSolutionDependencies.Count > 0)
			{
				string text = string.Empty;
				foreach (SPSolutionPackage.SolutionDependencies wspSolutionDependency in solutionPackage.WspSolutionDependencies)
				{
					if (wspSolutionDependency.SolutionId == Guid.Empty)
					{
						text = text + "\n\r" + SPResource.GetString("ActivationSolutionDependencyEmpty");
					}
					else
					{
						SPSolution sPSolution = SPFarm.Local.Solutions[wspSolutionDependency.SolutionId];
						if (!(sPSolution != null) || !sPSolution.Deployed)
						{
							SPUserSolution sPUserSolution = this[wspSolutionDependency.SolutionId];
							if (sPUserSolution == null)
							{
								text = ((!(sPSolution != null)) ? (text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ActivationSolutionDependencyNotFound"), new object[2]
								{
									wspSolutionDependency.SolutionId.ToString(),
									wspSolutionDependency.SolutionName
								})) : (text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ActivationSolutionDependencyNotActivated"), new object[2]
								{
									wspSolutionDependency.SolutionId.ToString(),
									wspSolutionDependency.SolutionName
								})));
							}
							else
							{
								switch (sPUserSolution.Status)
								{
								case SPUserSolutionStatus.Deactivated:
									text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ActivationSolutionDependencyNotActivated"), new object[2]
									{
										wspSolutionDependency.SolutionId.ToString(),
										wspSolutionDependency.SolutionName
									});
									break;
								case SPUserSolutionStatus.Disabled:
									text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ActivationSolutionDependencyDeactivated"), new object[2]
									{
										wspSolutionDependency.SolutionId.ToString(),
										wspSolutionDependency.SolutionName
									});
									break;
								}
							}
						}
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(894222u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, text));
					throw new SPException(text);
				}
			}
			string solutionValidatorsHash = SPUserCodeService.Local.SolutionValidatorsHash;
			userSolution = solutionPackage.GetSolutionFromPackage(m_featDefScope, m_solutionLevel, (SPFeatureDefinitionScope.Site == m_featDefScope) ? m_site : null, (SPFeatureDefinitionScope.Web == m_featDefScope) ? m_web : null, formatSolutionFiles: true, out var solutionFiles);
			if (userSolution != null)
			{
				EnsureSandboxedCodeActivation(userSolution, m_site);
				if (existingSolution != null)
				{
					ULS.SendTraceTag(894224u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "removing feature definitions and instances in existing solution {0}", new object[1] { existingSolution.SolutionId }));
					RemoveSolution(existingSolution, deactivateFeatures: false);
				}
				try
				{
					SPUserCodeSolutionPackage.AddToSolutionsTable(m_site, userSolution, solutionValidatorsHash, solutionGalleryItemId, solutionFiles);
					if (userSolution.HasAssemblies)
					{
						ULS.SendTraceTag(7455766u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activating solution {0} WITH assemblies in site {1} in site subscription {2}", userSolution.SolutionId, m_site.ID, (m_site.SiteSubscription == null) ? "<none>" : m_site.SiteSubscription.Id.ToString());
						SPUserEngagement.WriteLog("ActivationHasAssemblies", new Dictionary<string, object>
						{
							{ "SolutionID", userSolution.SolutionId },
							{ "SolutionHash", userSolution.Signature },
							{ "SolutionName", userSolution.Name }
						});
					}
					else
					{
						ULS.SendTraceTag(7455767u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activating solution {0} WITHOUT assemblies in site {1} in site subscription {2}", userSolution.SolutionId, m_site.ID, (m_site.SiteSubscription == null) ? "<none>" : m_site.SiteSubscription.Id.ToString());
						SPUserEngagement.WriteLog("ActivationHasNoAssemblies", new Dictionary<string, object>
						{
							{ "SolutionID", userSolution.SolutionId },
							{ "SolutionHash", userSolution.Signature },
							{ "SolutionName", userSolution.Name }
						});
					}
					userSolution.SetParent(this);
					solutionPackage.AddFeatureDefinitions(m_site, m_web, force: false, userSolution);
				}
				catch
				{
					if (userSolution != null)
					{
						userSolution.SetParent(null);
					}
					RemoveSolutionFromTable(m_site, userSolution);
					throw;
				}
				if (SPFeatureDefinitionScope.Site == m_featDefScope)
				{
					SPSolutionResourceUsageLog.UpdateResourceUsageForSolution(m_site.ID, userSolution.SolutionId);
				}
			}
		});
		if (userSolution != null)
		{
			m_userSolutionsList.Add(userSolution);
			userSolution.SetParent(this);
			m_IsDirty = true;
			if (SPFeatureDefinitionScope.Web == m_featDefScope)
			{
				m_web.ClearFeatures();
			}
			else
			{
				m_site.ClearFeatures();
			}
			UpgradeActiveSolutionFeatures(userSolution, removeOrphanedFeatures: true);
		}
		return userSolution;
	}

	internal static void RemoveSolutionFromTable(SPSite site, SPUserSolution solution)
	{
		ULS.SendTraceTag(894229u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "removing solution {0} from solutions table", new object[1] { solution.SolutionId }));
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RemoveSolution(site.ID, solution.SolutionWebId, solution.SolutionId, (int)solution.SolutionLevel, solution.Signature))
		{
			site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		solution.Status = SPUserSolutionStatus.Deactivated;
	}

	private bool CheckSolutionCompatibilityVersion(SPFeatureDefinition featdef)
	{
		if (!featdef.HasElementType(typeof(SPWebTemplateElement)))
		{
			return true;
		}
		SPElementDefinitionCollection sPElementDefinitionCollection = null;
		try
		{
			sPElementDefinitionCollection = featdef.GetElementDefinitions(CultureInfo.CurrentUICulture);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5891336u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[3]
			{
				featdef.Id,
				"(unknown)",
				ex.ToString()
			}));
		}
		foreach (SPElementDefinition item in (IEnumerable)sPElementDefinitionCollection)
		{
			if (item is SPWebTemplateElement webTemplateElement)
			{
				SPFeatureWebTemplate sPFeatureWebTemplate = SPWebTemplateElement.CreateFeatureWebTemplateFromFeatureWebTemplateElement(webTemplateElement, (uint)Thread.CurrentThread.CurrentUICulture.LCID);
				if (sPFeatureWebTemplate.CompatibilityLevel < Site.CompatibilityLevel)
				{
					ULS.SendTraceTag(5891337u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Can't activate solution {0} as the web template is from older verion like 14 mode while the site is in newwe mode like 15 mode", sPFeatureWebTemplate.Title);
					return false;
				}
			}
		}
		return true;
	}

	internal bool EnsureSiteCollectionFeaturesActivated(SPUserSolution solution, bool bCheckCompatibilityVersion = false)
	{
		if (SPFeatureDefinitionScope.Site != m_featDefScope)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotInstallSiteCollectionFeaturesFromWebSolutions"));
		}
		if (solution.HasAssemblies && !SPUserCodeService.Local.IsEnabled)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ActivatingSolutionFailedUserCodeServiceNotRunning"));
		}
		List<SPFeatureDefinition> featureDefinitionsInSolution = GetFeatureDefinitionsInSolution(solution);
		foreach (SPFeatureDefinition item in featureDefinitionsInSolution)
		{
			if (item.Scope == SPFeatureScope.Site && item.ActivateOnDefault && m_site.Features[item.FeatureId] == null)
			{
				ULS.SendTraceTag(894230u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "activating feature {0}", new object[1] { item.FeatureId }));
				if (bCheckCompatibilityVersion && !CheckSolutionCompatibilityVersion(item))
				{
					ULS.SendTraceTag(894231u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "activating feature {0} failed because compabibility level doesn't match the current site", new object[1] { item.FeatureId }));
					return false;
				}
				m_site.Features.Add(item.FeatureId, force: false, SPFeatureDefinitionScope.Site);
			}
		}
		return true;
	}

	internal void EnsureWebFeaturesActivated(SPUserSolution solution)
	{
		if (SPFeatureDefinitionScope.Web != m_featDefScope)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotInstallWebFeaturesFromSiteCollectionSolutions"));
		}
		if (solution.HasAssemblies && !SPUserCodeService.Local.IsEnabled)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ActivatingSolutionFailedUserCodeServiceNotRunning"));
		}
		List<SPFeatureDefinition> featureDefinitionsInSolution = GetFeatureDefinitionsInSolution(solution);
		foreach (SPFeatureDefinition item in featureDefinitionsInSolution)
		{
			if (item.Scope == SPFeatureScope.Web && item.ActivateOnDefault && m_web.Features[item.FeatureId] == null)
			{
				ULS.SendTraceTag(5891338u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "activating feature {0}", new object[1] { item.FeatureId }));
				m_web.Features.Add(item.FeatureId, force: false, SPFeatureDefinitionScope.Web);
			}
		}
	}

	internal List<SPFeatureDefinition> GetFeatureDefinitionsInSolution(SPUserSolution solution)
	{
		ULS.SendTraceTag(894233u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "getting feature definitions in solution {0}", new object[1] { solution.SolutionId }));
		List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
		foreach (SPFeatureDefinition existingFeatureDefinition in GetExistingFeatureDefinitions())
		{
			if (IsFeatureDefinitionFromSolution(existingFeatureDefinition, solution))
			{
				list.Add(existingFeatureDefinition);
			}
		}
		return list;
	}

	private void RemoveFeatureInstances(SPUserSolution userSolution)
	{
		bool ignoreSolutionLevel = false;
		foreach (SPFeature item in EnumerateActiveSolutionFeatures(userSolution, m_site, m_web, ignoreSolutionLevel))
		{
			RemoveFeature(item, userSolution, ignoreSolutionLevel);
		}
	}

	private void RemoveFeature(SPFeature feature, SPUserSolution userSolution, bool ignoreSolutionLevel)
	{
		if (!feature.IsFeatureFromSolution(userSolution, ignoreSolutionLevel))
		{
			ULS.SendTraceTag(2154715u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Trying to remove a feature that doesn't belong to the solution. Feature {0}, SolutionId {1}.", feature.DefinitionId, userSolution.SolutionId);
			throw SPUtility.GetStandardArgumentException("feature");
		}
		switch (feature.Scope)
		{
		case SPFeatureScope.Web:
		{
			SPWeb sPWeb = feature.Parent as SPWeb;
			sPWeb.Features.Remove(feature.DefinitionId, force: true);
			break;
		}
		case SPFeatureScope.Site:
		{
			SPSite sPSite = feature.Parent as SPSite;
			sPSite.Features.Remove(feature.DefinitionId, force: true);
			break;
		}
		default:
			ULS.SendTraceTag(2154716u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Trying to remove a feature that isn't site or web scoped. Feature {0}, SolutionId {1}, Scope {2}", feature.DefinitionId, userSolution.SolutionId, feature.Scope);
			throw SPUtility.GetStandardArgumentException("feature");
		}
	}

	internal static bool ValidateFeatureUpgradeSucceeded(SPFeature feature, IEnumerable<Exception> upgradeExceptions, out string errorMessage)
	{
		errorMessage = null;
		bool flag = feature.Version.CompareTo(feature.Definition.Version) >= 0;
		string text = null;
		if (!flag)
		{
			text = SPResource.GetString("FeatureUpgradeFailed", feature.Definition.NameAndIdString, feature.ScopeAndLocationString);
		}
		if (upgradeExceptions != null)
		{
			foreach (Exception upgradeException in upgradeExceptions)
			{
				if (text == null)
				{
					text = SPResource.GetString("FeatureUpgradeSucceededWithWarnings", feature.Definition.NameAndIdString, feature.ScopeAndLocationString);
				}
				string text2 = ((upgradeException.InnerException == null) ? upgradeException.ToString() : (upgradeException.Message + " (Inner Exception: " + upgradeException.InnerException.ToString() + ")"));
				ULS.SendTraceTag(1439707u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, flag ? ULSTraceLevel.Medium : ULSTraceLevel.High, text + (flag ? " Warning: " : " Error: ") + text2);
			}
		}
		if (!flag)
		{
			errorMessage = text;
		}
		return flag;
	}

	private void UpgradeActiveSolutionFeatures(SPUserSolution userSolution, bool removeOrphanedFeatures)
	{
		string errorMessage = null;
		bool flag = false;
		bool ignoreSolutionLevel = false;
		foreach (SPFeature item in EnumerateActiveSolutionFeatures(userSolution, m_site, m_web, ignoreSolutionLevel))
		{
			SPFeatureDefinition definition = item.Definition;
			if (null != definition)
			{
				IEnumerable<Exception> upgradeExceptions = item.Upgrade(force: false);
				if (!ValidateFeatureUpgradeSucceeded(item, upgradeExceptions, out errorMessage) && SPFeatureDefinitionScope.Web == m_featDefScope)
				{
					flag = true;
				}
			}
			else if (removeOrphanedFeatures)
			{
				RemoveFeature(item, userSolution, ignoreSolutionLevel);
			}
		}
		if (flag)
		{
			throw new SPException(errorMessage);
		}
	}

	private bool IsFeatureDefinitionFromSolution(SPFeatureDefinition featdef, SPUserSolution solution)
	{
		if (featdef.SolutionId == solution.SolutionId && featdef.SPFeatureDefinitionContext.SolutionWebId == solution.SolutionWebId)
		{
			return featdef.SPFeatureDefinitionContext.SolutionLevel == solution.SolutionLevel;
		}
		return false;
	}

	internal static IEnumerable<SPFeature> EnumerateActiveSolutionFeatures(SPUserSolution userSolution, SPSite site, SPWeb web, bool ignoreSolutionLevel)
	{
		SPFeatureCollection scopeFeatures = ((SPFeatureDefinitionScope.Web != userSolution.FeatureDefinitionScope) ? site.Features : web.Features);
		List<SPFeature> activateFeaturesAtScope = new List<SPFeature>();
		foreach (SPFeature item in (IEnumerable<SPFeature>)scopeFeatures)
		{
			if (item.IsFeatureFromSolution(userSolution, ignoreSolutionLevel))
			{
				activateFeaturesAtScope.Add(item);
			}
		}
		foreach (SPFeature item2 in activateFeaturesAtScope)
		{
			yield return item2;
		}
		if (SPFeatureDefinitionScope.Site != userSolution.FeatureDefinitionScope)
		{
			yield break;
		}
		SPFeatureQueryResultCollection featuresBySolution = site.QueryFeatures(SPFeatureScope.Web, userSolution.SolutionId, userSolution.SolutionWebId, userSolution.SolutionLevel);
		foreach (SPFeature feature in featuresBySolution)
		{
			if (!feature.IsFeatureFromSolution(userSolution, ignoreSolutionLevel))
			{
				ULS.SendTraceTag(2154718u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "QueryFeatures returned a feature not in the given solution. SiteId {0}, SolutionId {1}, SolutionWebId {2}", site.ID, userSolution.SolutionId, userSolution.SolutionWebId);
				throw new SPException(SPResource.GetString("GenericUnexpectedError"));
			}
			yield return feature;
		}
	}

	internal bool HasSolutionWithAssemblies()
	{
		EnsureSolutionData();
		if (m_userSolutionsList == null || m_userSolutionsList.Count == 0)
		{
			ULS.SendTraceTag(7455768u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution collection in site {0} for site subscription {1} does not have have any activated solutions.", m_site.ID, (m_site.SiteSubscription == null) ? "<none>" : m_site.SiteSubscription.Id.ToString());
			return false;
		}
		foreach (SPUserSolution userSolutions in m_userSolutionsList)
		{
			if (userSolutions.HasAssemblies)
			{
				ULS.SendTraceTag(7455769u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution collection in site {0} for site subscription {1} has a solution with assemblies.", m_site.ID, (m_site.SiteSubscription == null) ? "<none>" : m_site.SiteSubscription.Id.ToString());
				return true;
			}
		}
		ULS.SendTraceTag(7455770u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution collection in site {0} for site subscription {1} does not have any solutions with assemblies.", m_site.ID, (m_site.SiteSubscription == null) ? "<none>" : m_site.SiteSubscription.Id.ToString());
		return false;
	}

	internal static void EnsureSandboxedCodeActivation(SPUserSolution solution, SPSite site)
	{
		if (IsSandboxedCodeActivationAndExecutionBlocked() && solution.HasAssemblies)
		{
			ULS.SendTraceTag(22575055u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Solutions with sandboxed code are disabled.");
			throw new SPException(WebPartPageResource.GetString("SandboxedCodeActivationUpgradeNotAllowedAnywhereMessage"));
		}
		SPUserCodeService local = SPUserCodeService.Local;
		bool flag = false;
		if (string.IsNullOrEmpty(solution.Signature))
		{
			ULS.SendTraceTag(19957709u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Monitorable, "Skipping user solution allow list check since the solution with ID {0} has an empty or null signature", solution.SolutionId);
		}
		else
		{
			flag = local.IsUserSolutionAllowListEnabled();
			if (flag)
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UserSolutionAllowList", TaggingUtilities.ReserveTag(19957710u), TaggingUtilities.ReserveTag(19957711u), TaggingUtilities.ReserveTag(19957712u), SPLogType.Diagnostic);
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems | SPBasePermissions.Open))
				{
					using SPUserSolutionAllowList sPUserSolutionAllowList = SPUserSolutionAllowList.GetUserSolutionAllowList(site.WebApplication);
					if (sPUserSolutionAllowList == null)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19957713u), "No user solution allow list");
					}
					else
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("solutionId", solution.SolutionId);
						dictionary.Add("signature", solution.Signature);
						dictionary.Add("solutionName", solution.Name);
						Dictionary<string, object> properties = dictionary;
						if (sPUserSolutionAllowList.ContainsSolutionWithSignature(solution))
						{
							sPReliabilityMonitor.Success(properties);
							return;
						}
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19957714u), "User solution allow list lookup failed", properties);
					}
				}
			}
		}
		if (!flag && !SPUtility.IsSandboxedCodeActivationCapabilityFlighted())
		{
			return;
		}
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7455771u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
		}
		if (solution == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7455772u, ULSCat.msoulscat_WSS_General, "solutionId", typeof(ArgumentNullException));
		}
		if (solution.HasAssemblies)
		{
			if (flag || !IsSandboxedCodeActivationAllowed(site))
			{
				ULS.SendTraceTag(19957715u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solutions with sandboxed code are disabled for this site. Site: {0}, Site Subscription {1}.", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString());
				throw new SPException(SPUtility.CreateSandboxCodeActivationCapabilityMessage(asHtml: false));
			}
			ULS.SendTraceTag(19957716u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solutions with sandboxed code can be activated. Site: {0}, Site Subscription {1}.", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString());
		}
		else
		{
			ULS.SendTraceTag(7455775u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solutions that do not contain sanboxed code can be activated. Site: {0}, Site Subscription {1}.", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString());
		}
	}

	internal static bool IsSandboxedCodeActivationAllowed(SPSite site)
	{
		if (IsSandboxedCodeActivationAndExecutionBlocked())
		{
			ULS.SendTraceTag(22575056u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Solutions with sandboxed code are disabled.");
			return false;
		}
		bool flag = true;
		if (!SPUtility.IsSandboxedCodeActivationCapabilityFlighted())
		{
			return true;
		}
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7455776u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
		}
		SPSite.SandboxedCodeActivationCapabilities sandboxedCodeActivationCapability = site.SandboxedCodeActivationCapability;
		ULS.SendTraceTag(7455777u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SandboxedCodeActivationCapability for site {0} in site subscription {1} is set to {2}", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString(), sandboxedCodeActivationCapability.ToString());
		if (SPSite.SandboxedCodeActivationCapabilities.Check == sandboxedCodeActivationCapability)
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.DisableSandboxedCodeActivation))
			{
				ULS.SendTraceTag(19690626u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User code solutions with assemblies cannot be activated. Site: {0}, Site Subscription {1}.", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString());
				return false;
			}
			if (!site.Solutions.HasSolutionWithAssemblies())
			{
				ULS.SendTraceTag(7455778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User code solutions with assemblies cannot be activated because there are no existing solutions with assemblies in the site. Site: {0}, Site Subscription {1}.", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString());
				return false;
			}
			ULS.SendTraceTag(7455779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Allow user code solutions with assemblies to be activated because there are already existing solutions with assemblies in the site. Site: {0}, Site Subscription {1}.", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString());
			return true;
		}
		if (SPSite.SandboxedCodeActivationCapabilities.Enabled == sandboxedCodeActivationCapability)
		{
			ULS.SendTraceTag(7455808u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activation of user code solutions with assemblies can be activated. Site: {0}, Site Subscription {1}.", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString());
			return true;
		}
		ULS.SendTraceTag(7455809u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activation of user code solutions with assemblies cannot be activated. Site: {0}, Site Subscription {1}.", site.ID, (site.SiteSubscription == null) ? "<none>" : site.SiteSubscription.Id.ToString());
		return false;
	}

	internal static bool IsSandboxedCodeActivationAndExecutionBlocked()
	{
		if (!SPKillSwitch.IsActivated(BlockSandboxedCodeActivationAndExecution, "02/12/2018", "Block activation and execution of solutions with code"))
		{
			return true;
		}
		if (!SPFarm.IsSPO)
		{
			return false;
		}
		return true;
	}
}

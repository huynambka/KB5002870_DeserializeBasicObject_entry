using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Cab;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPUserSolution : IDisposable
{
	private bool m_disposed;

	private string m_name;

	private Guid m_solutionId;

	private Guid? m_solutionWebId;

	private Guid? m_appInstanceId;

	private SPSolutionLevel m_solutionLevel;

	private SPFeatureDefinitionScope m_featureDefinitionScope;

	private string m_signature;

	private SPUserSolutionStatus m_status;

	private bool m_hasAssemblies;

	private SPUserSolutionFlags m_flags;

	private byte[] m_definitions;

	private byte[] m_webPartData;

	private SPUserCodeFeatureDefinitionContext m_featureDefitionContext;

	internal List<SPSolutionPackage.SolutionDependencies> m_UserSolutionDependencies = new List<SPSolutionPackage.SolutionDependencies>();

	private SPUserSolutionCollection m_collection;

	private bool m_delayLoad;

	private bool m_contentSet;

	private CabinetExtractor m_cabExtractor;

	private Stream m_cabStream;

	private Dictionary<string, SPUserSolutionFile> m_solutionRequestCacheFiles;

	private string m_resourceRelativePath;

	public string Name => m_name;

	public Guid SolutionId => m_solutionId;

	public string Signature => m_signature;

	internal Guid? SolutionWebId => m_solutionWebId;

	internal SPSolutionLevel SolutionLevel => m_solutionLevel;

	internal SPFeatureDefinitionScope FeatureDefinitionScope => m_featureDefinitionScope;

	internal byte[] Definitions => m_definitions;

	internal byte[] WebPartData => m_webPartData;

	internal Guid? AppInstanceId => m_appInstanceId;

	public SPUserSolutionStatus Status
	{
		get
		{
			return m_status;
		}
		internal set
		{
			m_status = value;
		}
	}

	public bool HasAssemblies => m_hasAssemblies;

	internal SPUserSolutionFlags Flags => m_flags;

	internal SPUserSolutionCollection Parent => m_collection;

	internal SPUserCodeFeatureDefinitionContext FeatureDefinitionContext
	{
		get
		{
			if (m_featureDefitionContext == null && !m_disposed)
			{
				if (m_featureDefinitionScope == SPFeatureDefinitionScope.Site)
				{
					m_featureDefitionContext = new SPSiteFeatureDefinitionContext(this, SolutionId, Signature);
				}
				else if (m_featureDefinitionScope == SPFeatureDefinitionScope.Web)
				{
					m_featureDefitionContext = new SPWebFeatureDefinitionContext(this, SolutionId, m_solutionWebId, m_solutionLevel, Signature);
				}
			}
			return m_featureDefitionContext;
		}
	}

	internal List<SPSolutionPackage.SolutionDependencies> UserSolutionDependencies
	{
		set
		{
			m_UserSolutionDependencies = value;
		}
	}

	internal SPUserSolution(string name, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel, Guid? appInstanceId, SPFeatureDefinitionScope featureDefinitionScope, string signature, SPUserSolutionStatus status, bool hasAssemblies, SPUserSolutionFlags flags, bool delayLoad, byte[] definitions, byte[] webPartData)
	{
		if (string.IsNullOrEmpty(signature))
		{
			throw new ArgumentNullException("signature");
		}
		m_name = name;
		m_solutionId = solutionId;
		m_solutionWebId = solutionWebId;
		m_appInstanceId = appInstanceId;
		m_solutionLevel = solutionLevel;
		m_featureDefinitionScope = featureDefinitionScope;
		m_signature = signature;
		m_status = status;
		m_hasAssemblies = hasAssemblies;
		m_flags = flags;
		m_definitions = definitions;
		m_webPartData = webPartData;
		m_delayLoad = delayLoad;
	}

	internal void SetContent(string signature, byte[] definitions, byte[] webPartData, SPUserSolutionStatus status, SPUserSolutionFlags flags)
	{
		if (!string.IsNullOrEmpty(signature) && string.CompareOrdinal(signature, m_signature) == 0)
		{
			ULS.SendTraceTag(2238430u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Setting content for User Solution {0}.", m_solutionId);
			m_definitions = definitions;
			m_webPartData = webPartData;
			m_status = status;
			m_flags = flags;
		}
		else
		{
			ULS.SendTraceTag(2238431u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Failed to set solution content for solutionId {0}. Expected signature: {0}. Signature Set: {1} ", m_solutionId, m_signature, signature);
		}
		m_contentSet = true;
	}

	internal void SetParent(SPUserSolutionCollection collection)
	{
		m_collection = collection;
		m_contentSet = false;
		ClearSolutionFileRequestCache();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_featureDefitionContext != null)
			{
				m_featureDefitionContext.Dispose();
			}
			if (m_cabExtractor != null)
			{
				m_cabExtractor.Dispose();
				m_cabExtractor = null;
			}
			if (m_cabStream != null)
			{
				m_cabStream.Dispose();
				m_cabStream = null;
			}
			m_disposed = true;
		}
	}

	internal static bool CurrentUserCanActivateSolution(bool solutionHasAssemblies)
	{
		return CurrentUserCanActivateSolution(null, solutionHasAssemblies);
	}

	internal static bool CurrentUserCanActivateSolution(SPSite site, bool solutionHasAssemblies)
	{
		if (site == null)
		{
			if (SPContext.Current == null || SPContext.Current.Site == null)
			{
				return false;
			}
			site = SPContext.Current.Site;
		}
		if (solutionHasAssemblies)
		{
			return site.RootWeb.CurrentUser.IsSiteAdmin;
		}
		return site.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ManageSubwebs | SPBasePermissions.ManageWeb);
	}

	internal static void EnsureCurrentUserCanActivateSolution(bool solutionHasAssemblies)
	{
		EnsureCurrentUserCanActivateSolution(null, solutionHasAssemblies);
	}

	internal static void EnsureCurrentUserCanActivateSolution(SPSite site, bool solutionHasAssemblies)
	{
		if (!CurrentUserCanActivateSolution(site, solutionHasAssemblies))
		{
			if (solutionHasAssemblies)
			{
				throw new UnauthorizedAccessException(SPResource.GetString("UserCannotManageSolutions"));
			}
			throw new UnauthorizedAccessException(SPResource.GetString("UserCannotManageCodelessSolutions"));
		}
	}

	internal bool FileExists(string cabRelativePath)
	{
		bool result = false;
		EnsureContentLoaded();
		if (Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions))
		{
			if (Flags.HasFlag(SPUserSolutionFlags.FormatSolutionFiles))
			{
				ULS.SendTraceTag(2369625u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Checking if file {0} exists for solution {1} in solution files.", cabRelativePath, m_solutionId);
				using Stream stream = LoadSolutionFileStream(cabRelativePath);
				result = stream != null;
			}
			else if (m_cabExtractor != null && m_cabStream != null)
			{
				ULS.SendTraceTag(2238432u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Checking if file {0} exists for solution {1} in minicab.", cabRelativePath, m_solutionId);
				result = m_cabExtractor.Exists(m_cabStream, cabRelativePath);
			}
		}
		return result;
	}

	internal Stream Extract(string cabRelativePath)
	{
		EnsureContentLoaded();
		Stream stream = null;
		if (Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions))
		{
			if (Flags.HasFlag(SPUserSolutionFlags.FormatSolutionFiles))
			{
				ULS.SendTraceTag(2369627u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Extracting file {0} for solution {1} from solution files.", cabRelativePath, m_solutionId);
				stream = LoadSolutionFileStream(cabRelativePath);
			}
			else if (m_cabExtractor != null && m_cabStream != null)
			{
				ULS.SendTraceTag(2238433u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Extracting file {0} for solution {1} from mini cab.", cabRelativePath, m_solutionId);
				stream = m_cabExtractor.Extract(m_cabStream, cabRelativePath);
			}
		}
		if (stream == null)
		{
			string strMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFoundExceptionMessage", cabRelativePath);
			throw new SPException(strMessage);
		}
		return stream;
	}

	internal IEnumerable<SPUserSolutionFile> EnumerateSolutionFiles()
	{
		if (m_collection == null)
		{
			yield break;
		}
		SPSite site = m_collection.Site;
		if (site == null)
		{
			yield break;
		}
		using SPSqlCommand command = SPStoredProceduresContent.proc_GetAllSolutionFiles(site.ID, SolutionId, SolutionWebId, (int)SolutionLevel, Signature);
		using SqlDataReader dr = site.SqlSession.ExecuteReader(command);
		while (dr.Read())
		{
			yield return SPUserSolutionFile.GetSolutionFileFromDataReader(dr);
		}
	}

	private void EnsureContentLoaded()
	{
		if (m_delayLoad && !m_contentSet && m_collection != null)
		{
			ULS.SendTraceTag(2369630u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Loading delayed content for solution {0}.", m_solutionId);
			m_collection.EnsureSolutionData();
			m_contentSet = true;
		}
		if (m_definitions != null && m_cabExtractor == null)
		{
			m_cabExtractor = new CabinetExtractor();
			m_cabStream = new MemoryStream(m_definitions, writable: false);
		}
	}

	private Stream LoadSolutionFileStream(string deployedSolutionRelativePath)
	{
		SPUserSolutionFile solutionFileFromRequestCache = GetSolutionFileFromRequestCache(deployedSolutionRelativePath);
		if (solutionFileFromRequestCache != null)
		{
			ULS.SendTraceTag(2369632u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Found solutionFile {0} in solution {1} request cache.", deployedSolutionRelativePath, SolutionId);
			return solutionFileFromRequestCache.LoadFileContent();
		}
		if (!string.IsNullOrEmpty(m_resourceRelativePath) && (deployedSolutionRelativePath.EndsWith(m_resourceRelativePath, StringComparison.OrdinalIgnoreCase) || deployedSolutionRelativePath.EndsWith("\\Resources.resx", StringComparison.OrdinalIgnoreCase)))
		{
			ULS.SendTraceTag(2369633u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Resource file {0} not found for solution {1}.", m_resourceRelativePath, SolutionId);
			return null;
		}
		if (m_collection != null)
		{
			ULS.SendTraceTag(2369634u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Making a database request to fetch SolutionFile {0} from solution {1}", deployedSolutionRelativePath, SolutionId);
			SPSite site = m_collection.Site;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSolutionFile(site.ID, SolutionId, SolutionWebId, (int)SolutionLevel, Signature, deployedSolutionRelativePath);
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				SPUserSolutionFile solutionFileFromDataReader = SPUserSolutionFile.GetSolutionFileFromDataReader(sqlDataReader);
				return solutionFileFromDataReader.LoadFileContent();
			}
		}
		else
		{
			ULS.SendTraceTag(2369635u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Request for a solution file {0} from solution {1} but there is no parent collection.", deployedSolutionRelativePath, SolutionId);
		}
		return null;
	}

	internal void AddSolutionFileToRequestCache(SPUserSolutionFile solutionFile)
	{
		if (m_solutionRequestCacheFiles == null)
		{
			m_solutionRequestCacheFiles = new Dictionary<string, SPUserSolutionFile>(StringComparer.OrdinalIgnoreCase);
		}
		m_solutionRequestCacheFiles.Add(solutionFile.SolutionFilePath, solutionFile);
	}

	internal void SetSolutionFileRequestCacheResouceRelativePath(string resourceRelativePath)
	{
		m_resourceRelativePath = resourceRelativePath;
	}

	private SPUserSolutionFile GetSolutionFileFromRequestCache(string solutionFilePath)
	{
		if (m_solutionRequestCacheFiles != null)
		{
			SPUserSolutionFile value = null;
			if (m_solutionRequestCacheFiles.TryGetValue(solutionFilePath, out value))
			{
				return value;
			}
		}
		return null;
	}

	private void ClearSolutionFileRequestCache()
	{
		m_solutionRequestCacheFiles = null;
		m_resourceRelativePath = null;
	}
}

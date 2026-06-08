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

namespace Microsoft.SharePoint
{
	// Token: 0x02001237 RID: 4663
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUserSolution : IDisposable
	{
		// Token: 0x0600B8A4 RID: 47268 RVA: 0x004AEE80 File Offset: 0x004AD080
		internal SPUserSolution(string name, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel, Guid? appInstanceId, SPFeatureDefinitionScope featureDefinitionScope, string signature, SPUserSolutionStatus status, bool hasAssemblies, SPUserSolutionFlags flags, bool delayLoad, byte[] definitions, byte[] webPartData)
		{
			if (string.IsNullOrEmpty(signature))
			{
				throw new ArgumentNullException("signature");
			}
			this.m_name = name;
			this.m_solutionId = solutionId;
			this.m_solutionWebId = solutionWebId;
			this.m_appInstanceId = appInstanceId;
			this.m_solutionLevel = solutionLevel;
			this.m_featureDefinitionScope = featureDefinitionScope;
			this.m_signature = signature;
			this.m_status = status;
			this.m_hasAssemblies = hasAssemblies;
			this.m_flags = flags;
			this.m_definitions = definitions;
			this.m_webPartData = webPartData;
			this.m_delayLoad = delayLoad;
		}

		// Token: 0x17003744 RID: 14148
		// (get) Token: 0x0600B8A5 RID: 47269 RVA: 0x004AEF17 File Offset: 0x004AD117
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17003745 RID: 14149
		// (get) Token: 0x0600B8A6 RID: 47270 RVA: 0x004AEF1F File Offset: 0x004AD11F
		public Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
		}

		// Token: 0x17003746 RID: 14150
		// (get) Token: 0x0600B8A7 RID: 47271 RVA: 0x004AEF27 File Offset: 0x004AD127
		public string Signature
		{
			get
			{
				return this.m_signature;
			}
		}

		// Token: 0x17003747 RID: 14151
		// (get) Token: 0x0600B8A8 RID: 47272 RVA: 0x004AEF2F File Offset: 0x004AD12F
		internal Guid? SolutionWebId
		{
			get
			{
				return this.m_solutionWebId;
			}
		}

		// Token: 0x17003748 RID: 14152
		// (get) Token: 0x0600B8A9 RID: 47273 RVA: 0x004AEF37 File Offset: 0x004AD137
		internal SPSolutionLevel SolutionLevel
		{
			get
			{
				return this.m_solutionLevel;
			}
		}

		// Token: 0x17003749 RID: 14153
		// (get) Token: 0x0600B8AA RID: 47274 RVA: 0x004AEF3F File Offset: 0x004AD13F
		internal SPFeatureDefinitionScope FeatureDefinitionScope
		{
			get
			{
				return this.m_featureDefinitionScope;
			}
		}

		// Token: 0x1700374A RID: 14154
		// (get) Token: 0x0600B8AB RID: 47275 RVA: 0x004AEF47 File Offset: 0x004AD147
		internal byte[] Definitions
		{
			get
			{
				return this.m_definitions;
			}
		}

		// Token: 0x1700374B RID: 14155
		// (get) Token: 0x0600B8AC RID: 47276 RVA: 0x004AEF4F File Offset: 0x004AD14F
		internal byte[] WebPartData
		{
			get
			{
				return this.m_webPartData;
			}
		}

		// Token: 0x1700374C RID: 14156
		// (get) Token: 0x0600B8AD RID: 47277 RVA: 0x004AEF57 File Offset: 0x004AD157
		internal Guid? AppInstanceId
		{
			get
			{
				return this.m_appInstanceId;
			}
		}

		// Token: 0x1700374D RID: 14157
		// (get) Token: 0x0600B8AE RID: 47278 RVA: 0x004AEF5F File Offset: 0x004AD15F
		// (set) Token: 0x0600B8AF RID: 47279 RVA: 0x004AEF67 File Offset: 0x004AD167
		public SPUserSolutionStatus Status
		{
			get
			{
				return this.m_status;
			}
			internal set
			{
				this.m_status = value;
			}
		}

		// Token: 0x1700374E RID: 14158
		// (get) Token: 0x0600B8B0 RID: 47280 RVA: 0x004AEF70 File Offset: 0x004AD170
		public bool HasAssemblies
		{
			get
			{
				return this.m_hasAssemblies;
			}
		}

		// Token: 0x1700374F RID: 14159
		// (get) Token: 0x0600B8B1 RID: 47281 RVA: 0x004AEF78 File Offset: 0x004AD178
		internal SPUserSolutionFlags Flags
		{
			get
			{
				return this.m_flags;
			}
		}

		// Token: 0x17003750 RID: 14160
		// (get) Token: 0x0600B8B2 RID: 47282 RVA: 0x004AEF80 File Offset: 0x004AD180
		internal SPUserSolutionCollection Parent
		{
			get
			{
				return this.m_collection;
			}
		}

		// Token: 0x0600B8B3 RID: 47283 RVA: 0x004AEF88 File Offset: 0x004AD188
		internal void SetContent(string signature, byte[] definitions, byte[] webPartData, SPUserSolutionStatus status, SPUserSolutionFlags flags)
		{
			if (!string.IsNullOrEmpty(signature) && string.CompareOrdinal(signature, this.m_signature) == 0)
			{
				ULS.SendTraceTag(2238430U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Setting content for User Solution {0}.", new object[] { this.m_solutionId });
				this.m_definitions = definitions;
				this.m_webPartData = webPartData;
				this.m_status = status;
				this.m_flags = flags;
			}
			else
			{
				ULS.SendTraceTag(2238431U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Failed to set solution content for solutionId {0}. Expected signature: {0}. Signature Set: {1} ", new object[] { this.m_solutionId, this.m_signature, signature });
			}
			this.m_contentSet = true;
		}

		// Token: 0x0600B8B4 RID: 47284 RVA: 0x004AF037 File Offset: 0x004AD237
		internal void SetParent(SPUserSolutionCollection collection)
		{
			this.m_collection = collection;
			this.m_contentSet = false;
			this.ClearSolutionFileRequestCache();
		}

		// Token: 0x17003751 RID: 14161
		// (get) Token: 0x0600B8B5 RID: 47285 RVA: 0x004AF050 File Offset: 0x004AD250
		internal SPUserCodeFeatureDefinitionContext FeatureDefinitionContext
		{
			get
			{
				if (this.m_featureDefitionContext == null && !this.m_disposed)
				{
					if (this.m_featureDefinitionScope == SPFeatureDefinitionScope.Site)
					{
						this.m_featureDefitionContext = new SPSiteFeatureDefinitionContext(this, this.SolutionId, this.Signature);
					}
					else if (this.m_featureDefinitionScope == SPFeatureDefinitionScope.Web)
					{
						this.m_featureDefitionContext = new SPWebFeatureDefinitionContext(this, this.SolutionId, this.m_solutionWebId, this.m_solutionLevel, this.Signature);
					}
				}
				return this.m_featureDefitionContext;
			}
		}

		// Token: 0x17003752 RID: 14162
		// (set) Token: 0x0600B8B6 RID: 47286 RVA: 0x004AF0C3 File Offset: 0x004AD2C3
		internal List<SPSolutionPackage.SolutionDependencies> UserSolutionDependencies
		{
			set
			{
				this.m_UserSolutionDependencies = value;
			}
		}

		// Token: 0x0600B8B7 RID: 47287 RVA: 0x004AF0CC File Offset: 0x004AD2CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (!this.m_disposed)
			{
				if (this.m_featureDefitionContext != null)
				{
					this.m_featureDefitionContext.Dispose();
				}
				if (this.m_cabExtractor != null)
				{
					this.m_cabExtractor.Dispose();
					this.m_cabExtractor = null;
				}
				if (this.m_cabStream != null)
				{
					this.m_cabStream.Dispose();
					this.m_cabStream = null;
				}
				this.m_disposed = true;
			}
		}

		// Token: 0x0600B8B8 RID: 47288 RVA: 0x004AF12F File Offset: 0x004AD32F
		internal static bool CurrentUserCanActivateSolution(bool solutionHasAssemblies)
		{
			return SPUserSolution.CurrentUserCanActivateSolution(null, solutionHasAssemblies);
		}

		// Token: 0x0600B8B9 RID: 47289 RVA: 0x004AF138 File Offset: 0x004AD338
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

		// Token: 0x0600B8BA RID: 47290 RVA: 0x004AF18E File Offset: 0x004AD38E
		internal static void EnsureCurrentUserCanActivateSolution(bool solutionHasAssemblies)
		{
			SPUserSolution.EnsureCurrentUserCanActivateSolution(null, solutionHasAssemblies);
		}

		// Token: 0x0600B8BB RID: 47291 RVA: 0x004AF197 File Offset: 0x004AD397
		internal static void EnsureCurrentUserCanActivateSolution(SPSite site, bool solutionHasAssemblies)
		{
			if (SPUserSolution.CurrentUserCanActivateSolution(site, solutionHasAssemblies))
			{
				return;
			}
			if (solutionHasAssemblies)
			{
				throw new UnauthorizedAccessException(SPResource.GetString("UserCannotManageSolutions", new object[0]));
			}
			throw new UnauthorizedAccessException(SPResource.GetString("UserCannotManageCodelessSolutions", new object[0]));
		}

		// Token: 0x0600B8BC RID: 47292 RVA: 0x004AF1D4 File Offset: 0x004AD3D4
		internal bool FileExists(string cabRelativePath)
		{
			bool flag = false;
			this.EnsureContentLoaded();
			if (this.Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions))
			{
				if (this.Flags.HasFlag(SPUserSolutionFlags.FormatSolutionFiles))
				{
					ULS.SendTraceTag(2369625U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Checking if file {0} exists for solution {1} in solution files.", new object[] { cabRelativePath, this.m_solutionId });
					using (Stream stream = this.LoadSolutionFileStream(cabRelativePath))
					{
						return stream != null;
					}
				}
				if (this.m_cabExtractor != null && this.m_cabStream != null)
				{
					ULS.SendTraceTag(2238432U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Checking if file {0} exists for solution {1} in minicab.", new object[] { cabRelativePath, this.m_solutionId });
					flag = this.m_cabExtractor.Exists(this.m_cabStream, cabRelativePath);
				}
			}
			return flag;
		}

		// Token: 0x0600B8BD RID: 47293 RVA: 0x004AF2D0 File Offset: 0x004AD4D0
		internal Stream Extract(string cabRelativePath)
		{
			this.EnsureContentLoaded();
			Stream stream = null;
			if (this.Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions))
			{
				if (this.Flags.HasFlag(SPUserSolutionFlags.FormatSolutionFiles))
				{
					ULS.SendTraceTag(2369627U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Extracting file {0} for solution {1} from solution files.", new object[] { cabRelativePath, this.m_solutionId });
					stream = this.LoadSolutionFileStream(cabRelativePath);
				}
				else if (this.m_cabExtractor != null && this.m_cabStream != null)
				{
					ULS.SendTraceTag(2238433U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Extracting file {0} for solution {1} from mini cab.", new object[] { cabRelativePath, this.m_solutionId });
					stream = this.m_cabExtractor.Extract(this.m_cabStream, cabRelativePath);
				}
			}
			if (stream == null)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFoundExceptionMessage", new object[] { cabRelativePath });
				throw new SPException(@string);
			}
			return stream;
		}

		// Token: 0x0600B8BE RID: 47294 RVA: 0x004AF648 File Offset: 0x004AD848
		internal IEnumerable<SPUserSolutionFile> EnumerateSolutionFiles()
		{
			if (this.m_collection != null)
			{
				SPSite site = this.m_collection.Site;
				if (site != null)
				{
					using (SPSqlCommand command = SPStoredProceduresContent.proc_GetAllSolutionFiles(new Guid?(site.ID), new Guid?(this.SolutionId), this.SolutionWebId, new int?((int)this.SolutionLevel), this.Signature))
					{
						using (SqlDataReader dr = site.SqlSession.ExecuteReader(command))
						{
							while (dr.Read())
							{
								SPUserSolutionFile solutionfile = SPUserSolutionFile.GetSolutionFileFromDataReader(dr);
								yield return solutionfile;
							}
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x0600B8BF RID: 47295 RVA: 0x004AF668 File Offset: 0x004AD868
		private void EnsureContentLoaded()
		{
			if (this.m_delayLoad && !this.m_contentSet && this.m_collection != null)
			{
				ULS.SendTraceTag(2369630U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Loading delayed content for solution {0}.", new object[] { this.m_solutionId });
				this.m_collection.EnsureSolutionData();
				this.m_contentSet = true;
			}
			if (this.m_definitions != null && this.m_cabExtractor == null)
			{
				this.m_cabExtractor = new CabinetExtractor();
				this.m_cabStream = new MemoryStream(this.m_definitions, false);
			}
		}

		// Token: 0x0600B8C0 RID: 47296 RVA: 0x004AF6F8 File Offset: 0x004AD8F8
		private Stream LoadSolutionFileStream(string deployedSolutionRelativePath)
		{
			SPUserSolutionFile solutionFileFromRequestCache = this.GetSolutionFileFromRequestCache(deployedSolutionRelativePath);
			if (solutionFileFromRequestCache != null)
			{
				ULS.SendTraceTag(2369632U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Found solutionFile {0} in solution {1} request cache.", new object[] { deployedSolutionRelativePath, this.SolutionId });
				return solutionFileFromRequestCache.LoadFileContent();
			}
			if (!string.IsNullOrEmpty(this.m_resourceRelativePath) && (deployedSolutionRelativePath.EndsWith(this.m_resourceRelativePath, StringComparison.OrdinalIgnoreCase) || deployedSolutionRelativePath.EndsWith("\\Resources.resx", StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(2369633U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Resource file {0} not found for solution {1}.", new object[] { this.m_resourceRelativePath, this.SolutionId });
				return null;
			}
			if (this.m_collection != null)
			{
				ULS.SendTraceTag(2369634U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Making a database request to fetch SolutionFile {0} from solution {1}", new object[] { deployedSolutionRelativePath, this.SolutionId });
				SPSite site = this.m_collection.Site;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSolutionFile(new Guid?(site.ID), new Guid?(this.SolutionId), this.SolutionWebId, new int?((int)this.SolutionLevel), this.Signature, deployedSolutionRelativePath))
				{
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							SPUserSolutionFile solutionFileFromDataReader = SPUserSolutionFile.GetSolutionFileFromDataReader(sqlDataReader);
							return solutionFileFromDataReader.LoadFileContent();
						}
					}
					goto IL_01A5;
				}
			}
			ULS.SendTraceTag(2369635U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Request for a solution file {0} from solution {1} but there is no parent collection.", new object[] { deployedSolutionRelativePath, this.SolutionId });
			IL_01A5:
			return null;
		}

		// Token: 0x0600B8C1 RID: 47297 RVA: 0x004AF8CC File Offset: 0x004ADACC
		internal void AddSolutionFileToRequestCache(SPUserSolutionFile solutionFile)
		{
			if (this.m_solutionRequestCacheFiles == null)
			{
				this.m_solutionRequestCacheFiles = new Dictionary<string, SPUserSolutionFile>(StringComparer.OrdinalIgnoreCase);
			}
			this.m_solutionRequestCacheFiles.Add(solutionFile.SolutionFilePath, solutionFile);
		}

		// Token: 0x0600B8C2 RID: 47298 RVA: 0x004AF8F8 File Offset: 0x004ADAF8
		internal void SetSolutionFileRequestCacheResouceRelativePath(string resourceRelativePath)
		{
			this.m_resourceRelativePath = resourceRelativePath;
		}

		// Token: 0x0600B8C3 RID: 47299 RVA: 0x004AF904 File Offset: 0x004ADB04
		private SPUserSolutionFile GetSolutionFileFromRequestCache(string solutionFilePath)
		{
			if (this.m_solutionRequestCacheFiles != null)
			{
				SPUserSolutionFile spuserSolutionFile = null;
				if (this.m_solutionRequestCacheFiles.TryGetValue(solutionFilePath, out spuserSolutionFile))
				{
					return spuserSolutionFile;
				}
			}
			return null;
		}

		// Token: 0x0600B8C4 RID: 47300 RVA: 0x004AF92E File Offset: 0x004ADB2E
		private void ClearSolutionFileRequestCache()
		{
			this.m_solutionRequestCacheFiles = null;
			this.m_resourceRelativePath = null;
		}

		// Token: 0x04006D3E RID: 27966
		private bool m_disposed;

		// Token: 0x04006D3F RID: 27967
		private string m_name;

		// Token: 0x04006D40 RID: 27968
		private Guid m_solutionId;

		// Token: 0x04006D41 RID: 27969
		private Guid? m_solutionWebId;

		// Token: 0x04006D42 RID: 27970
		private Guid? m_appInstanceId;

		// Token: 0x04006D43 RID: 27971
		private SPSolutionLevel m_solutionLevel;

		// Token: 0x04006D44 RID: 27972
		private SPFeatureDefinitionScope m_featureDefinitionScope;

		// Token: 0x04006D45 RID: 27973
		private string m_signature;

		// Token: 0x04006D46 RID: 27974
		private SPUserSolutionStatus m_status;

		// Token: 0x04006D47 RID: 27975
		private bool m_hasAssemblies;

		// Token: 0x04006D48 RID: 27976
		private SPUserSolutionFlags m_flags;

		// Token: 0x04006D49 RID: 27977
		private byte[] m_definitions;

		// Token: 0x04006D4A RID: 27978
		private byte[] m_webPartData;

		// Token: 0x04006D4B RID: 27979
		private SPUserCodeFeatureDefinitionContext m_featureDefitionContext;

		// Token: 0x04006D4C RID: 27980
		internal List<SPSolutionPackage.SolutionDependencies> m_UserSolutionDependencies = new List<SPSolutionPackage.SolutionDependencies>();

		// Token: 0x04006D4D RID: 27981
		private SPUserSolutionCollection m_collection;

		// Token: 0x04006D4E RID: 27982
		private bool m_delayLoad;

		// Token: 0x04006D4F RID: 27983
		private bool m_contentSet;

		// Token: 0x04006D50 RID: 27984
		private CabinetExtractor m_cabExtractor;

		// Token: 0x04006D51 RID: 27985
		private Stream m_cabStream;

		// Token: 0x04006D52 RID: 27986
		private Dictionary<string, SPUserSolutionFile> m_solutionRequestCacheFiles;

		// Token: 0x04006D53 RID: 27987
		private string m_resourceRelativePath;
	}
}

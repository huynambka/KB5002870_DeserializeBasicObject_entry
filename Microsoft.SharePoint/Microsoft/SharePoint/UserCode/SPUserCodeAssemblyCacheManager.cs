using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F97 RID: 8087
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPUserCodeAssemblyCacheManager : IValidatable
	{
		// Token: 0x17006040 RID: 24640
		// (get) Token: 0x06013F13 RID: 81683 RVA: 0x007B7E80 File Offset: 0x007B6080
		public static SPUserCodeAssemblyCacheManager Current
		{
			get
			{
				return SPUserCodeAssemblyCacheManager.Manager;
			}
		}

		// Token: 0x06013F14 RID: 81684 RVA: 0x007B7E87 File Offset: 0x007B6087
		internal static void ResetSingleton()
		{
			SPUserCodeAssemblyCacheManager.Manager = new SPUserCodeAssemblyCacheManager();
		}

		// Token: 0x17006041 RID: 24641
		// (get) Token: 0x06013F15 RID: 81685 RVA: 0x007B7E93 File Offset: 0x007B6093
		public string RootDirectoryPath
		{
			get
			{
				return this.rootDirectoryPath;
			}
		}

		// Token: 0x06013F16 RID: 81686 RVA: 0x007B7E9C File Offset: 0x007B609C
		internal void Initialize()
		{
			try
			{
				lock (this.lockObject)
				{
					if (!string.IsNullOrEmpty(this.rootDirectoryPath))
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717908857U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("InitializeOnlyOnceException", new object[0])), null, new object[0]);
					}
					DirectoryInfo directoryInfo = new DirectoryInfo(SPUserCodeService.RootDirectory);
					DirectoryInfo[] directories = directoryInfo.GetDirectories();
					foreach (DirectoryInfo directoryInfo2 in directories)
					{
						try
						{
							directoryInfo2.Delete(true);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947351608U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Error deleting directory {0}. Exception: {1}", new object[] { directoryInfo2.FullName, ex.Message });
						}
					}
					FileInfo[] files = directoryInfo.GetFiles();
					foreach (FileInfo fileInfo in files)
					{
						try
						{
							fileInfo.Delete();
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(947351609U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Error deleting file {0}. Exception: {1}", new object[] { fileInfo.FullName, ex2.Message });
						}
					}
					string text = Path.Combine(directoryInfo.FullName, DateTime.Now.Ticks.ToString("X", CultureInfo.InvariantCulture));
					try
					{
						Directory.CreateDirectory(text);
						this.rootDirectoryPath = text;
						SPUserCodeTracing.SendTraceTag(1701392439U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Created root directory for user assembly group cache located at {0}", new object[] { this.rootDirectoryPath });
					}
					catch (Exception ex3)
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717908858U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorCreatingRootDirectoryException", new object[0]), ex3), null, new object[0]);
					}
				}
			}
			catch (Exception ex4)
			{
				SPUserCodeTracing.SendTraceTag(3219681U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "An unhandled exception was caught while trying to initialize the SPUserCodeAssemblyCacheManager. Exception caught is: {0}", new object[] { ex4.ToString() });
				this.rootDirectoryPath = null;
				throw;
			}
		}

		// Token: 0x06013F17 RID: 81687 RVA: 0x007B8128 File Offset: 0x007B6328
		private SPUserCodeAssemblyCacheManager()
		{
		}

		// Token: 0x06013F18 RID: 81688 RVA: 0x007B8154 File Offset: 0x007B6354
		public void Validate()
		{
			lock (this.lockObject)
			{
				InvalidOperationException ex = new InvalidOperationException(SPResource.GetString("ValidationErrorException", new object[] { "SPUserCodeAssemblyCacheManager" }));
				if (this.cachedUserAssemblyGroups == null)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909040U, ULSCat.msoulscat_WSS_UserCode, ex, "The private member variable cachedUserAssemblyGroups is null.", new object[0]);
				}
				if (string.IsNullOrEmpty(this.rootDirectoryPath))
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909041U, ULSCat.msoulscat_WSS_UserCode, ex, "The RootDirectory property is null or empty.", new object[0]);
				}
				if (!Directory.Exists(this.rootDirectoryPath))
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909042U, ULSCat.msoulscat_WSS_UserCode, ex, "The directory specified by the RootDirectory property does not exist.", new object[0]);
				}
			}
		}

		// Token: 0x06013F19 RID: 81689 RVA: 0x007B8224 File Offset: 0x007B6424
		internal SPUserCodeCachedAssemblyGroup EnsureUserCodeAssemblyGroupIsCached(Guid siteId, SPUserCodeAssemblyGroupId userCodeAssemblyGroupId)
		{
			if (userCodeAssemblyGroupId == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909043U, ULSCat.msoulscat_WSS_UserCode, new ArgumentNullException("userCodeAssemblyGroupId"), null, new object[0]);
			}
			SPUserCodeCachedAssemblyGroup spuserCodeCachedAssemblyGroup3;
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6898635U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeAssemblyCacheManager.EnsureUserCodeAssemblyGroupIsCached"))
			{
				using (new ScopedValidator(this))
				{
					lock (this.lockObject)
					{
						if (this.cacheInvalidationTimer == null)
						{
							this.cacheInvalidationTimer = new Timer(new TimerCallback(this.CleanupAssemblyCache), null, SPUserCodeAssemblyCacheManager.cleanupInterval, SPUserCodeAssemblyCacheManager.cleanupInterval);
						}
						if (this.cachedUserAssemblyGroups.ContainsKey(userCodeAssemblyGroupId))
						{
							SPUserCodeCachedAssemblyGroup spuserCodeCachedAssemblyGroup = this.cachedUserAssemblyGroups[userCodeAssemblyGroupId];
							try
							{
								spuserCodeCachedAssemblyGroup.Validate();
								return spuserCodeCachedAssemblyGroup;
							}
							catch (InvalidOperationException)
							{
								this.cachedUserAssemblyGroups.Remove(spuserCodeCachedAssemblyGroup.UserCodeAssemblyGroupId);
								this.staleAssemblyGroups.Add(spuserCodeCachedAssemblyGroup);
							}
						}
						string userAssemblyGroupRootDirectory = this.GetUserAssemblyGroupRootDirectory(userCodeAssemblyGroupId);
						if (Directory.Exists(userAssemblyGroupRootDirectory))
						{
							throw SPUserCodeTracing.TraceExceptionTag(1717909044U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("RootDirectoryAlreadyExistsException", new object[0])), "Assembly group root directory: \"{0}\"", new object[] { userAssemblyGroupRootDirectory });
						}
						try
						{
							Directory.CreateDirectory(userAssemblyGroupRootDirectory);
							SPUserCodeTracing.SendTraceTag(1701392440U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Created root directory for user assembly group cache. assemblyGroupRootDirectory = \"{0}\"", new object[] { userAssemblyGroupRootDirectory });
						}
						catch (Exception ex)
						{
							throw SPUserCodeTracing.TraceExceptionTag(1717909045U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("CreateDirectoryErrorException", new object[0]), ex), "Assembly group root directory: \"{0}\"", new object[] { userAssemblyGroupRootDirectory });
						}
						bool flag2 = false;
						SPUserCodeCachedAssemblyGroup spuserCodeCachedAssemblyGroup2 = null;
						try
						{
							SPUserCodeAssemblyFileDefinition[] assembliesInGroup;
							try
							{
								assembliesInGroup = SPUserCodeLightweightSolutionAssemblyGroupProvider.GetAssembliesInGroup(siteId, userCodeAssemblyGroupId.GroupId);
							}
							catch (FileLoadException ex2)
							{
								SPUserCodeTracing.SendTraceTag(1802057780U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "FileLoadException while EnsureUserCodeAssemblyGroupIsCached. Now Exiting: {0}", new object[] { ex2.ToString() });
								throw;
							}
							catch (Exception ex3)
							{
								throw SPUserCodeTracing.TraceExceptionTag(1717909046U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("GetAssembliesThrewExceptionException", new object[0]), ex3), "Assembly group id: \"{0}\"", new object[] { userCodeAssemblyGroupId });
							}
							if (assembliesInGroup == null || assembliesInGroup.Length == 0)
							{
								throw SPUserCodeTracing.TraceExceptionTag(1717909047U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("GetAssembliesErrorException", new object[0])), "Assembly group id: \"{0}\"", new object[] { userCodeAssemblyGroupId });
							}
							for (int i = 0; i <= assembliesInGroup.Length - 1; i++)
							{
								SPUserCodeAssemblyFileDefinition spuserCodeAssemblyFileDefinition = assembliesInGroup[i];
								if (spuserCodeAssemblyFileDefinition == null)
								{
									throw SPUserCodeTracing.TraceExceptionTag(1717909048U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("NullAssemblyGroupIdException", new object[0])), "Assembly group id: \"{0}\", file definition index = {1}", new object[] { userCodeAssemblyGroupId, i });
								}
								if (string.IsNullOrEmpty(spuserCodeAssemblyFileDefinition.FileName))
								{
									throw SPUserCodeTracing.TraceExceptionTag(1717909049U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("NullOrEmptyAssemblyFileDefinitionNameException", new object[0])), "Assembly group id: \"{0}\", file definition index = {2}", new object[] { userCodeAssemblyGroupId, i });
								}
								if (spuserCodeAssemblyFileDefinition.FileName.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
								{
									throw SPUserCodeTracing.TraceExceptionTag(1717909089U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("AssemblyFileDefinitionNameErrorException", new object[0])), "Assembly group id: \"{0}\", file definition index = {1}, file name = \"{2}\"", new object[] { userCodeAssemblyGroupId, i, spuserCodeAssemblyFileDefinition.FileName });
								}
								if ((spuserCodeAssemblyFileDefinition.FileContents == null || spuserCodeAssemblyFileDefinition.FileContents.Length == 0) && (spuserCodeAssemblyFileDefinition.FileStream == null || spuserCodeAssemblyFileDefinition.FileStream.Length == 0L))
								{
									throw SPUserCodeTracing.TraceExceptionTag(1717909090U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("NoContentException", new object[0])), "Assembly group id: \"{0}\", file definition index = {1}, file name = \"{2}\"", new object[] { userCodeAssemblyGroupId, i, spuserCodeAssemblyFileDefinition.FileName });
								}
								if (spuserCodeAssemblyFileDefinition.FileContents != null && spuserCodeAssemblyFileDefinition.FileContents.Length > 0 && spuserCodeAssemblyFileDefinition.FileStream != null && spuserCodeAssemblyFileDefinition.FileStream.Length > 0L)
								{
									throw SPUserCodeTracing.TraceExceptionTag(1717909091U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("EmptyFileAndStreamException", new object[0])), "Assembly group id: \"{0}\", file definition index = {1}, file name = \"{2}\"", new object[] { userCodeAssemblyGroupId, i, spuserCodeAssemblyFileDefinition.FileName });
								}
							}
							spuserCodeCachedAssemblyGroup2 = new SPUserCodeCachedAssemblyGroup(userCodeAssemblyGroupId, userAssemblyGroupRootDirectory);
							spuserCodeCachedAssemblyGroup2.Add(assembliesInGroup);
							this.cachedUserAssemblyGroups.Add(spuserCodeCachedAssemblyGroup2.UserCodeAssemblyGroupId, spuserCodeCachedAssemblyGroup2);
							flag2 = true;
						}
						finally
						{
							if (!flag2)
							{
								try
								{
									Directory.Delete(userAssemblyGroupRootDirectory, true);
									SPUserCodeTracing.SendTraceTag(1701392441U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Removed partially created assembly group directory: {0}", new object[] { userAssemblyGroupRootDirectory });
								}
								catch (Exception)
								{
									SPUserCodeTracing.SendTraceTag(1701392481U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Failed to removed partially created assembly group directory: {0}", new object[] { userAssemblyGroupRootDirectory });
								}
							}
						}
						spuserCodeCachedAssemblyGroup3 = spuserCodeCachedAssemblyGroup2;
					}
				}
			}
			return spuserCodeCachedAssemblyGroup3;
		}

		// Token: 0x06013F1A RID: 81690 RVA: 0x007B881C File Offset: 0x007B6A1C
		private string GetUserAssemblyGroupRootDirectory(SPUserCodeAssemblyGroupId userCodeAssemblyGroupId)
		{
			lock (this.lockObject)
			{
				this.assemblyCount += 1L;
			}
			string text = SPEncode.UrlEncode(userCodeAssemblyGroupId.GroupId.Replace("/", "%47").Replace("\\", "%92"));
			text = text + "-" + this.assemblyCount.ToString("X", CultureInfo.InvariantCulture);
			return Path.Combine(this.rootDirectoryPath, text);
		}

		// Token: 0x06013F1B RID: 81691 RVA: 0x007B88BC File Offset: 0x007B6ABC
		internal static string GetStrongName(string assemblyFullPath)
		{
			string text = null;
			try
			{
				SPUserCodeTracing.SendTraceTag(1701392484U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "From app domain \"{0}\" we are doing a ReflectionOnlyLoadFrom on the following assembly = \"{1}\"", new object[]
				{
					AppDomain.CurrentDomain.FriendlyName,
					assemblyFullPath
				});
				AssemblyName assemblyName = AssemblyName.GetAssemblyName(assemblyFullPath);
				text = assemblyName.FullName;
			}
			catch (Exception ex)
			{
				text = null;
				SPUserCodeTracing.SendTraceTag(1701392485U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "An exception was thrown while trying to get the strong name of an assembly. assemblyFullPath = \"{0}\", exception = {1}", new object[] { assemblyFullPath, ex });
			}
			return text;
		}

		// Token: 0x06013F1C RID: 81692 RVA: 0x007B894C File Offset: 0x007B6B4C
		internal void CleanupAssemblyCache(object stateInfo)
		{
			SPUserCodeTracing.SendTraceTag(1701392486U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "cleanup assembly cache started", new object[0]);
			lock (this.lockObject)
			{
				DateTime now = DateTime.Now;
				foreach (KeyValuePair<SPUserCodeAssemblyGroupId, SPUserCodeCachedAssemblyGroup> keyValuePair in this.cachedUserAssemblyGroups)
				{
					SPUserCodeCachedAssemblyGroup value = keyValuePair.Value;
					if (now - value.LastAccessedTime > SPUserCodeAssemblyCacheManager.cacheTimeout)
					{
						this.staleAssemblyGroups.Add(value);
					}
				}
				for (int i = this.staleAssemblyGroups.Count - 1; i >= 0; i--)
				{
					SPUserCodeCachedAssemblyGroup spuserCodeCachedAssemblyGroup = this.staleAssemblyGroups[i];
					this.cachedUserAssemblyGroups.Remove(spuserCodeCachedAssemblyGroup.UserCodeAssemblyGroupId);
					try
					{
						Directory.Delete(spuserCodeCachedAssemblyGroup.RootDirectoryPath, true);
						this.staleAssemblyGroups.RemoveAt(i);
						SPUserCodeTracing.SendTraceTag(1701392487U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Removed cached assembly group directory: {0}", new object[] { spuserCodeCachedAssemblyGroup.RootDirectoryPath });
					}
					catch (Exception ex)
					{
						SPUserCodeTracing.SendTraceTag(1701392488U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Failed to remove cached assembly group directory: {0} with Exception {1}", new object[]
						{
							spuserCodeCachedAssemblyGroup.RootDirectoryPath,
							ex.ToString()
						});
					}
				}
				SPUserCodeTracing.SendTraceTag(1701392489U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "cleanup assembly cache finished", new object[0]);
			}
		}

		// Token: 0x0400D12A RID: 53546
		private static SPUserCodeAssemblyCacheManager Manager = new SPUserCodeAssemblyCacheManager();

		// Token: 0x0400D12B RID: 53547
		private Dictionary<SPUserCodeAssemblyGroupId, SPUserCodeCachedAssemblyGroup> cachedUserAssemblyGroups = new Dictionary<SPUserCodeAssemblyGroupId, SPUserCodeCachedAssemblyGroup>();

		// Token: 0x0400D12C RID: 53548
		private List<SPUserCodeCachedAssemblyGroup> staleAssemblyGroups = new List<SPUserCodeCachedAssemblyGroup>();

		// Token: 0x0400D12D RID: 53549
		private object lockObject = new object();

		// Token: 0x0400D12E RID: 53550
		private string rootDirectoryPath;

		// Token: 0x0400D12F RID: 53551
		private long assemblyCount;

		// Token: 0x0400D130 RID: 53552
		private static int cleanupInterval = 86400000;

		// Token: 0x0400D131 RID: 53553
		private static TimeSpan cacheTimeout = new TimeSpan(1, 0, 0);

		// Token: 0x0400D132 RID: 53554
		private Timer cacheInvalidationTimer;
	}
}

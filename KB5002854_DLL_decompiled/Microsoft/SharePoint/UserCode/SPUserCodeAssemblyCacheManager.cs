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

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUserCodeAssemblyCacheManager : IValidatable
{
	private static SPUserCodeAssemblyCacheManager Manager = new SPUserCodeAssemblyCacheManager();

	private Dictionary<SPUserCodeAssemblyGroupId, SPUserCodeCachedAssemblyGroup> cachedUserAssemblyGroups = new Dictionary<SPUserCodeAssemblyGroupId, SPUserCodeCachedAssemblyGroup>();

	private List<SPUserCodeCachedAssemblyGroup> staleAssemblyGroups = new List<SPUserCodeCachedAssemblyGroup>();

	private object lockObject = new object();

	private string rootDirectoryPath;

	private long assemblyCount;

	private static int cleanupInterval = 86400000;

	private static TimeSpan cacheTimeout = new TimeSpan(1, 0, 0);

	private Timer cacheInvalidationTimer;

	public static SPUserCodeAssemblyCacheManager Current => Manager;

	public string RootDirectoryPath => rootDirectoryPath;

	internal static void ResetSingleton()
	{
		Manager = new SPUserCodeAssemblyCacheManager();
	}

	internal void Initialize()
	{
		try
		{
			lock (lockObject)
			{
				if (!string.IsNullOrEmpty(rootDirectoryPath))
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717908857u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("InitializeOnlyOnceException")), null);
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(SPUserCodeService.RootDirectory);
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				DirectoryInfo[] array = directories;
				foreach (DirectoryInfo directoryInfo2 in array)
				{
					try
					{
						directoryInfo2.Delete(recursive: true);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947351608u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Error deleting directory {0}. Exception: {1}", directoryInfo2.FullName, ex.Message);
					}
				}
				FileInfo[] files = directoryInfo.GetFiles();
				FileInfo[] array2 = files;
				foreach (FileInfo fileInfo in array2)
				{
					try
					{
						fileInfo.Delete();
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(947351609u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Error deleting file {0}. Exception: {1}", fileInfo.FullName, ex2.Message);
					}
				}
				string path = Path.Combine(directoryInfo.FullName, DateTime.Now.Ticks.ToString("X", CultureInfo.InvariantCulture));
				try
				{
					Directory.CreateDirectory(path);
					rootDirectoryPath = path;
					SPUserCodeTracing.SendTraceTag(1701392439u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Created root directory for user assembly group cache located at {0}", rootDirectoryPath);
				}
				catch (Exception innerException)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717908858u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorCreatingRootDirectoryException"), innerException), null);
				}
			}
		}
		catch (Exception ex3)
		{
			SPUserCodeTracing.SendTraceTag(3219681u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "An unhandled exception was caught while trying to initialize the SPUserCodeAssemblyCacheManager. Exception caught is: {0}", ex3.ToString());
			rootDirectoryPath = null;
			throw;
		}
	}

	private SPUserCodeAssemblyCacheManager()
	{
	}

	public void Validate()
	{
		lock (lockObject)
		{
			InvalidOperationException exception = new InvalidOperationException(SPResource.GetString("ValidationErrorException", "SPUserCodeAssemblyCacheManager"));
			if (cachedUserAssemblyGroups == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909040u, ULSCat.msoulscat_WSS_UserCode, exception, "The private member variable cachedUserAssemblyGroups is null.");
			}
			if (string.IsNullOrEmpty(rootDirectoryPath))
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909041u, ULSCat.msoulscat_WSS_UserCode, exception, "The RootDirectory property is null or empty.");
			}
			if (!Directory.Exists(rootDirectoryPath))
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909042u, ULSCat.msoulscat_WSS_UserCode, exception, "The directory specified by the RootDirectory property does not exist.");
			}
		}
	}

	internal SPUserCodeCachedAssemblyGroup EnsureUserCodeAssemblyGroupIsCached(Guid siteId, SPUserCodeAssemblyGroupId userCodeAssemblyGroupId)
	{
		if (userCodeAssemblyGroupId == null)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717909043u, ULSCat.msoulscat_WSS_UserCode, new ArgumentNullException("userCodeAssemblyGroupId"), null);
		}
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6898635u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeAssemblyCacheManager.EnsureUserCodeAssemblyGroupIsCached"))
		{
			using (new ScopedValidator(this))
			{
				lock (lockObject)
				{
					if (cacheInvalidationTimer == null)
					{
						cacheInvalidationTimer = new Timer(CleanupAssemblyCache, null, cleanupInterval, cleanupInterval);
					}
					if (cachedUserAssemblyGroups.ContainsKey(userCodeAssemblyGroupId))
					{
						SPUserCodeCachedAssemblyGroup sPUserCodeCachedAssemblyGroup = cachedUserAssemblyGroups[userCodeAssemblyGroupId];
						try
						{
							sPUserCodeCachedAssemblyGroup.Validate();
							return sPUserCodeCachedAssemblyGroup;
						}
						catch (InvalidOperationException)
						{
							cachedUserAssemblyGroups.Remove(sPUserCodeCachedAssemblyGroup.UserCodeAssemblyGroupId);
							staleAssemblyGroups.Add(sPUserCodeCachedAssemblyGroup);
						}
					}
					string userAssemblyGroupRootDirectory = GetUserAssemblyGroupRootDirectory(userCodeAssemblyGroupId);
					if (Directory.Exists(userAssemblyGroupRootDirectory))
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717909044u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("RootDirectoryAlreadyExistsException")), "Assembly group root directory: \"{0}\"", userAssemblyGroupRootDirectory);
					}
					try
					{
						Directory.CreateDirectory(userAssemblyGroupRootDirectory);
						SPUserCodeTracing.SendTraceTag(1701392440u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Created root directory for user assembly group cache. assemblyGroupRootDirectory = \"{0}\"", userAssemblyGroupRootDirectory);
					}
					catch (Exception innerException)
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717909045u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("CreateDirectoryErrorException"), innerException), "Assembly group root directory: \"{0}\"", userAssemblyGroupRootDirectory);
					}
					bool flag = false;
					SPUserCodeCachedAssemblyGroup sPUserCodeCachedAssemblyGroup2 = null;
					try
					{
						SPUserCodeAssemblyFileDefinition[] assembliesInGroup;
						try
						{
							assembliesInGroup = SPUserCodeLightweightSolutionAssemblyGroupProvider.GetAssembliesInGroup(siteId, userCodeAssemblyGroupId.GroupId);
						}
						catch (FileLoadException ex2)
						{
							SPUserCodeTracing.SendTraceTag(1802057780u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "FileLoadException while EnsureUserCodeAssemblyGroupIsCached. Now Exiting: {0}", ex2.ToString());
							throw;
						}
						catch (Exception innerException2)
						{
							throw SPUserCodeTracing.TraceExceptionTag(1717909046u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("GetAssembliesThrewExceptionException"), innerException2), "Assembly group id: \"{0}\"", userCodeAssemblyGroupId);
						}
						if (assembliesInGroup == null || assembliesInGroup.Length == 0)
						{
							throw SPUserCodeTracing.TraceExceptionTag(1717909047u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("GetAssembliesErrorException")), "Assembly group id: \"{0}\"", userCodeAssemblyGroupId);
						}
						for (int i = 0; i <= assembliesInGroup.Length - 1; i++)
						{
							SPUserCodeAssemblyFileDefinition sPUserCodeAssemblyFileDefinition = assembliesInGroup[i];
							if (sPUserCodeAssemblyFileDefinition == null)
							{
								throw SPUserCodeTracing.TraceExceptionTag(1717909048u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("NullAssemblyGroupIdException")), "Assembly group id: \"{0}\", file definition index = {1}", userCodeAssemblyGroupId, i);
							}
							if (string.IsNullOrEmpty(sPUserCodeAssemblyFileDefinition.FileName))
							{
								throw SPUserCodeTracing.TraceExceptionTag(1717909049u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("NullOrEmptyAssemblyFileDefinitionNameException")), "Assembly group id: \"{0}\", file definition index = {2}", userCodeAssemblyGroupId, i);
							}
							if (sPUserCodeAssemblyFileDefinition.FileName.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
							{
								throw SPUserCodeTracing.TraceExceptionTag(1717909089u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("AssemblyFileDefinitionNameErrorException")), "Assembly group id: \"{0}\", file definition index = {1}, file name = \"{2}\"", userCodeAssemblyGroupId, i, sPUserCodeAssemblyFileDefinition.FileName);
							}
							if ((sPUserCodeAssemblyFileDefinition.FileContents == null || sPUserCodeAssemblyFileDefinition.FileContents.Length == 0) && (sPUserCodeAssemblyFileDefinition.FileStream == null || sPUserCodeAssemblyFileDefinition.FileStream.Length == 0))
							{
								throw SPUserCodeTracing.TraceExceptionTag(1717909090u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("NoContentException")), "Assembly group id: \"{0}\", file definition index = {1}, file name = \"{2}\"", userCodeAssemblyGroupId, i, sPUserCodeAssemblyFileDefinition.FileName);
							}
							if (sPUserCodeAssemblyFileDefinition.FileContents != null && sPUserCodeAssemblyFileDefinition.FileContents.Length > 0 && sPUserCodeAssemblyFileDefinition.FileStream != null && sPUserCodeAssemblyFileDefinition.FileStream.Length > 0)
							{
								throw SPUserCodeTracing.TraceExceptionTag(1717909091u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("EmptyFileAndStreamException")), "Assembly group id: \"{0}\", file definition index = {1}, file name = \"{2}\"", userCodeAssemblyGroupId, i, sPUserCodeAssemblyFileDefinition.FileName);
							}
						}
						sPUserCodeCachedAssemblyGroup2 = new SPUserCodeCachedAssemblyGroup(userCodeAssemblyGroupId, userAssemblyGroupRootDirectory);
						sPUserCodeCachedAssemblyGroup2.Add(assembliesInGroup);
						cachedUserAssemblyGroups.Add(sPUserCodeCachedAssemblyGroup2.UserCodeAssemblyGroupId, sPUserCodeCachedAssemblyGroup2);
						flag = true;
					}
					finally
					{
						if (!flag)
						{
							try
							{
								Directory.Delete(userAssemblyGroupRootDirectory, recursive: true);
								SPUserCodeTracing.SendTraceTag(1701392441u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Removed partially created assembly group directory: {0}", userAssemblyGroupRootDirectory);
							}
							catch (Exception)
							{
								SPUserCodeTracing.SendTraceTag(1701392481u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Failed to removed partially created assembly group directory: {0}", userAssemblyGroupRootDirectory);
							}
						}
					}
					return sPUserCodeCachedAssemblyGroup2;
				}
			}
		}
	}

	private string GetUserAssemblyGroupRootDirectory(SPUserCodeAssemblyGroupId userCodeAssemblyGroupId)
	{
		lock (lockObject)
		{
			assemblyCount++;
		}
		string text = SPEncode.UrlEncode(userCodeAssemblyGroupId.GroupId.Replace("/", "%47").Replace("\\", "%92"));
		text = text + "-" + assemblyCount.ToString("X", CultureInfo.InvariantCulture);
		return Path.Combine(rootDirectoryPath, text);
	}

	internal static string GetStrongName(string assemblyFullPath)
	{
		string text = null;
		try
		{
			SPUserCodeTracing.SendTraceTag(1701392484u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "From app domain \"{0}\" we are doing a ReflectionOnlyLoadFrom on the following assembly = \"{1}\"", AppDomain.CurrentDomain.FriendlyName, assemblyFullPath);
			AssemblyName assemblyName = AssemblyName.GetAssemblyName(assemblyFullPath);
			text = assemblyName.FullName;
		}
		catch (Exception ex)
		{
			text = null;
			SPUserCodeTracing.SendTraceTag(1701392485u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "An exception was thrown while trying to get the strong name of an assembly. assemblyFullPath = \"{0}\", exception = {1}", assemblyFullPath, ex);
		}
		return text;
	}

	internal void CleanupAssemblyCache(object stateInfo)
	{
		SPUserCodeTracing.SendTraceTag(1701392486u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "cleanup assembly cache started");
		lock (lockObject)
		{
			DateTime now = DateTime.Now;
			foreach (KeyValuePair<SPUserCodeAssemblyGroupId, SPUserCodeCachedAssemblyGroup> cachedUserAssemblyGroup in cachedUserAssemblyGroups)
			{
				SPUserCodeCachedAssemblyGroup value = cachedUserAssemblyGroup.Value;
				if (now - value.LastAccessedTime > cacheTimeout)
				{
					staleAssemblyGroups.Add(value);
				}
			}
			for (int num = staleAssemblyGroups.Count - 1; num >= 0; num--)
			{
				SPUserCodeCachedAssemblyGroup sPUserCodeCachedAssemblyGroup = staleAssemblyGroups[num];
				cachedUserAssemblyGroups.Remove(sPUserCodeCachedAssemblyGroup.UserCodeAssemblyGroupId);
				try
				{
					Directory.Delete(sPUserCodeCachedAssemblyGroup.RootDirectoryPath, recursive: true);
					staleAssemblyGroups.RemoveAt(num);
					SPUserCodeTracing.SendTraceTag(1701392487u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Removed cached assembly group directory: {0}", sPUserCodeCachedAssemblyGroup.RootDirectoryPath);
				}
				catch (Exception ex)
				{
					SPUserCodeTracing.SendTraceTag(1701392488u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Failed to remove cached assembly group directory: {0} with Exception {1}", sPUserCodeCachedAssemblyGroup.RootDirectoryPath, ex.ToString());
				}
			}
			SPUserCodeTracing.SendTraceTag(1701392489u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "cleanup assembly cache finished");
		}
	}
}

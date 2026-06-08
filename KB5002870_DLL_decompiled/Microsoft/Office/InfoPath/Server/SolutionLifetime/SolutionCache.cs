using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web.Caching;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.ObjectCache;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SolutionCache
{
	internal delegate T CreateCacheObject<T>();

	internal delegate bool ValidateCacheObject<T>(T objectToValidate);

	internal delegate void AddToCache<T>(T objectToCache, string cacheId);

	internal class CacheRemovalHandler : CacheManager.ICacheRemovalHandler
	{
		public string EntryPrefix => "IpfsSolution::soln:";

		public void OnItemRemoved(string key, DeletionReason reason)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium))
			{
				string text = key.Replace(EntryPrefix, "");
				ULS.SendTraceTag(1831954291u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Solution got bumped from the cache.: SolutionCacheId: {0} Reason: {1}", text, CacheManager.CacheItemRemovedReasons[reason]);
			}
			RecordNumberOfSolutionsInCachePerfCounter();
		}
	}

	internal class MetaInformationCacheRemovalHandler : CacheManager.ICacheRemovalHandler
	{
		private const string CacheEntryPrefix = "IpfsSolution::meta:";

		public string EntryPrefix => "IpfsSolution::meta:";

		internal static string BuildCacheId(string solutionId)
		{
			return "IpfsSolution::meta:" + solutionId;
		}

		public void OnItemRemoved(string key, DeletionReason reason)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
			{
				if (reason != DeletionReason.UserRequest)
				{
					string solutionId = key.Replace("IpfsSolution::meta:", "");
					SolutionCacheTracking.SolutionRemovedFromCache(solutionId);
				}
				ULS.SendTraceTag(1831954293u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "SolutionInformation got bumped from the cache.: SolutionCacheId: {0} Reason: {1}", key, CacheManager.CacheItemRemovedReasons[reason]);
			}
		}
	}

	private const string SolutionCacheEntryPrefix = "IpfsSolution:";

	private const string SolutionCacheEntryPrefixForSolution = "IpfsSolution::soln:";

	private static object _lockObject = new object();

	internal SolutionCache()
	{
	}

	internal static Solution GetSolutionById(SPSite site, SolutionIdentity solutionId)
	{
		Solution solution = null;
		FormsService local = FormsService.GetLocal();
		if (!local.Enabled)
		{
			ULS.SendTraceTag(1831954229u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "GetSolutionById returns null - solution rendering is disabled.");
			return null;
		}
		string text = BuildCacheId(solutionId);
		solution = CacheManager.GetItem(text) as Solution;
		return solutionId.Model switch
		{
			SolutionDeploymentModel.Admin => GetAdminSolutionById(site, solutionId, solution, text), 
			SolutionDeploymentModel.IW => GetActivatedSolutionById(site, solutionId, solution), 
			_ => null, 
		};
	}

	private static Solution GetAdminSolutionById(SPSite site, SolutionIdentity solutionId, Solution solutionInCache, string cacheId)
	{
		FormsService local = FormsService.GetLocal();
		FormTemplate formTemplate = local.FormTemplates.Item(solutionId.Id);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			if (solutionInCache != null)
			{
				ULS.SendTraceTag(1831954230u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Admin Solution got removed from the cache because the item wasn't found in the FormTemplates {0} with cacheId: {1}", solutionId.DisplayValue, cacheId);
				CacheManager.Remove(cacheId);
				RecordNumberOfSolutionsInCachePerfCounter();
			}
			return null;
		}
		if (!formTemplate.WorkflowEnabled && !formTemplate.UserWorkflowEnabled)
		{
			if (!FormServer.IsPremium)
			{
				return null;
			}
			if (!formTemplate.IsActivatedOnSiteCached(site))
			{
				return null;
			}
		}
		if (!formTemplate.IsOperational() || !formTemplate.SolutionVersions.TryGetValue(solutionId.Version, out var value) || value.IsStaleVersion)
		{
			if (solutionInCache != null)
			{
				ULS.SendTraceTag(1831954231u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Admin Solution got removed from the cache because its version was marked stale solution: {0} cacheId: {1} with version {2}", solutionId.DisplayValue, cacheId, solutionId.Version);
				CacheManager.Remove(cacheId);
				RecordNumberOfSolutionsInCachePerfCounter();
			}
			return null;
		}
		if (formTemplate.GetLatestVersion().Version != solutionId.Version)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCOUNTREQUESTSOLDFORMVERSION);
		}
		if (solutionInCache != null)
		{
			return solutionInCache;
		}
		return EnsureAdminSolutionInCache(solutionId, formTemplate);
	}

	private static string MakeAbsoluteUrl(SPSite site, string serverRelativeUrl)
	{
		Uri baseUri = new Uri(site.Url);
		Uri uri = new Uri(baseUri, serverRelativeUrl);
		return uri.AbsoluteUri;
	}

	private static Solution GetActivatedSolutionById(SPSite site, SolutionIdentity solutionId, Solution solutionInCache)
	{
		if (solutionInCache != null)
		{
			return solutionInCache;
		}
		bool flag = false;
		SPFile val = null;
		string absoluteLocation = MakeAbsoluteUrl(site, solutionId.ServerRelativeUrlForIwSolution);
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
				SPWeb val2 = siteAndWebCache.EnsureWeb(absoluteLocation);
				val = val2.GetFile(solutionId.ServerRelativeUrlForIwSolution);
				flag = !SiteAndWebCache.DoesUserHavePermissionEx(val, SiteAndWebCache.PermissionsType.GetStream);
			}
			catch (UnauthorizedAccessException)
			{
				flag = true;
			}
			catch (FileNotFoundException)
			{
			}
			if (flag)
			{
				Solution solution = null;
				NonAdminSolution.AccessSiteUnderSystemAccount(site, delegate(SPSite spSite)
				{
					SPWeb val3 = spSite.OpenWeb(solutionId.ServerRelativeUrlForIwSolution, false);
					try
					{
						SPFile file = val3.GetFile(solutionId.ServerRelativeUrlForIwSolution);
						solution = EnsureActivatedSolutionInCacheElevatedPrivilge(file, spSite, solutionId);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				});
				return solution;
			}
			return EnsureActivatedSolutionInCacheElevatedPrivilge(val, site, solutionId);
		}
	}

	private static Solution EnsureActivatedSolutionInCacheElevatedPrivilge(SPFile solutionFile, SPSite site, SolutionIdentity solutionId)
	{
		if (solutionFile == null)
		{
			ULS.SendTraceTag(1831954233u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "GetSolutionById returned null.");
			return null;
		}
		return EnsureActivatedSolutionInCache(site, solutionId, solutionFile);
	}

	internal static SPFile GetFileForNonAdminSolution(SPSite site, SolutionIdentity solutionId)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPFile solutionFile = null;
		string absoluteLocation = MakeAbsoluteUrl(site, solutionId.ServerRelativeUrlForIwSolution);
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
				SPWeb web = siteAndWebCache.EnsureWeb(absoluteLocation);
				solutionFile = NonAdminSolution.GetXsnFile(web, solutionId, allowAccessDeniedException: true);
			}
			catch (UnauthorizedAccessException)
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Expected O, but got Unknown
						SPSite val2 = new SPSite(site.ID);
						try
						{
							SPWeb val3 = val2.OpenWeb(solutionId.ServerRelativeUrlForIwSolution, false);
							try
							{
								solutionFile = NonAdminSolution.GetXsnFile(val3, solutionId, allowAccessDeniedException: true);
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			catch (FileNotFoundException)
			{
			}
		}
		return solutionFile;
	}

	internal static SolutionStreams GetStreams(SolutionIdentity solutionId)
	{
		SolutionStreams solutionStreams = null;
		switch (solutionId.Model)
		{
		case SolutionDeploymentModel.Admin:
		{
			FormsService local = FormsService.GetLocal();
			FormTemplate formTemplate = local.FormTemplates.Item(solutionId.Id);
			FormTemplate.TemplateInformation templateInformation = GetTemplateInformation(solutionId, formTemplate);
			if (templateInformation != null)
			{
				solutionStreams = templateInformation.GetConvertedFile();
			}
			break;
		}
		case SolutionDeploymentModel.IW:
		{
			SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
			if (val != null)
			{
				SPFile fileForNonAdminSolution = GetFileForNonAdminSolution(val, solutionId);
				if (fileForNonAdminSolution != null)
				{
					solutionStreams = NonAdminSolution.GetConvertedStream(val, fileForNonAdminSolution, solutionId);
					break;
				}
				ULS.SendTraceTag(1831954273u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "No converted data for non-admin solution: {0}", solutionId.DisplayValue);
			}
			break;
		}
		}
		if (solutionStreams == null)
		{
			ULS.SendTraceTag(1831954275u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Could not find converted data for solution: {0}", solutionId.DisplayValue);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		return solutionStreams;
	}

	private static Solution EnsureActivatedSolutionInCache(SPSite site, SolutionIdentity solutionId, SPFile originalFile)
	{
		return EnsureObjectInCache(BuildCacheId(solutionId), (Solution solutionToValidate) => true, delegate
		{
			Solution solution;
			try
			{
				using (SolutionStreams solutionStreams = NonAdminSolution.GetConvertedStream(site, originalFile, solutionId.Matches(originalFile) ? null : solutionId))
				{
					if (solutionStreams == null)
					{
						return (Solution)null;
					}
					solution = Solution.ConstructFromSerializedStream(ConversionContext.RuntimeSerializationContext(), solutionStreams, null, solutionId, Solution.DelayLoadOptions.AllowDelayLoad);
				}
				ConverterSqm.RecordSolutionConvertedDataForSqm(solution.Information.SolutionId);
			}
			catch (InfoPathConvertedDataMismatchException)
			{
				ConverterLog conversionLog;
				byte[] array = NonAdminSolution.ReConvert(site, originalFile, solutionId, out conversionLog);
				if (array == null || conversionLog.Failed())
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConvertedFilesVersionMismatch);
				}
				using SolutionStreams solutionStreams2 = new SolutionStreams.ReadableSolutionStreams(array);
				solution = Solution.ConstructFromSerializedStream(ConversionContext.RuntimeSerializationContext(), solutionStreams2, null, solutionId, Solution.DelayLoadOptions.AllowDelayLoad);
				ConverterSqm.RecordSolutionConvertedDataForSqm(solution.Information.SolutionId);
			}
			if (!solution.Information.IsWorkflowForm)
			{
				if (!FormServer.IsPremium)
				{
					return (Solution)null;
				}
				FormsService local = FormsService.GetLocal();
				SPServiceContext context = SPServiceContext.GetContext(site);
				if (!local.IsUserFormBrowserRenderingAllowed(context, site.SiteSubscription))
				{
					ULS.SendTraceTag(1831954276u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "GetSolutionById returns null - IW solution rendering is disabled.");
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantRenderSolution);
				}
			}
			return solution;
		}, delegate(Solution solution, string cacheId)
		{
			CacheManager.Add(cacheId, solution, Cache.NoSlidingExpiration);
			RecordNumberOfSolutionsInCachePerfCounter();
		});
	}

	private static void RecordNumberOfSolutionsInCachePerfCounter()
	{
		int num = 0;
		List<string> list = new List<string>();
		foreach (DictionaryEntry item in CacheManager.Entries())
		{
			if (item.Key is string text && text.StartsWith("IpfsSolution::soln:", StringComparison.Ordinal))
			{
				num++;
				if (item.Value is Solution solution)
				{
					list.Add(PerformanceAgent.ComputeInstanceName(solution));
				}
			}
		}
		Dictionary<string, int> dictionary = FormServer.PerfmonManager.CloneInstanceHandles();
		foreach (KeyValuePair<string, int> item2 in dictionary)
		{
			if (list.Contains(item2.Key))
			{
				ULS.PerfmonInstanceSet(item2.Value, PCID.IpfsInstanceCache_Count, 1L);
				list.Remove(item2.Key);
			}
			else
			{
				ULS.PerfmonInstanceSet(item2.Value, PCID.IpfsInstanceCache_Count, 0L);
			}
		}
		foreach (string item3 in list)
		{
			ULS.PerfmonInstanceSet(FormServer.PerfmonManager[item3], PCID.IpfsInstanceCache_Count, 1L);
		}
		ULS.PerfmonInstanceSet(FormServer.PerfmonManager.TotalsHandle, PCID.IpfsInstanceCache_Count, num);
	}

	private static Solution EnsureAdminSolutionInCache(SolutionIdentity solutionId, FormTemplate formTemplate)
	{
		return EnsureObjectInCache(BuildCacheId(solutionId), (Solution solutionToValidate) => true, delegate
		{
			Solution solution = null;
			bool flag = false;
			FormTemplate.TemplateInformation templateInformation = GetTemplateInformation(solutionId, formTemplate);
			if (templateInformation == null)
			{
				return (Solution)null;
			}
			try
			{
				using (SolutionStreams solutionStreams = templateInformation.GetConvertedFile())
				{
					if (solutionStreams == null)
					{
						flag = true;
					}
					else
					{
						solution = Solution.ConstructFromSerializedStream(ConversionContext.RuntimeSerializationContext(), solutionStreams, templateInformation.GetBaseFilePath(), solutionId, Solution.DelayLoadOptions.AllowDelayLoad);
					}
				}
				if (!flag)
				{
					ConverterSqm.RecordSolutionConvertedDataForSqm(solution.Information.SolutionId);
				}
			}
			catch (InfoPathConvertedDataMismatchException)
			{
				flag = true;
			}
			if (flag)
			{
				solution = ReconvertOnDemand(solutionId, templateInformation);
				ConverterSqm.RecordSolutionConvertedDataForSqm(solution.Information.SolutionId);
			}
			if (solution == null)
			{
				ULS.SendTraceTag(1831954278u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Could not create solution for : SolutionId: {0}. Failing with generic Forms Server exception.", solutionId.DisplayValue);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			return solution;
		}, delegate(Solution solution, string cacheId)
		{
			bool flag = false;
			if (string.Equals(formTemplate.GetLatestVersion().Version, solution.Information.Version, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			CacheManager.Add(cacheId, solution, Cache.NoSlidingExpiration);
			if (flag)
			{
				MarkOlderSolnVersionAsLowerPri(formTemplate);
			}
			RecordNumberOfSolutionsInCachePerfCounter();
		});
	}

	private static Solution ReconvertOnDemand(SolutionIdentity solutionId, FormTemplate.TemplateInformation templateInfo)
	{
		SolutionCabinet solutionCabinet = new SolutionCabinet(templateInfo.PhysicalFilePath, (templateInfo.AssemblyIdentities.Count != 0) ? templateInfo.GetBaseFilePath() : null);
		byte[] array = null;
		ULS.SendTraceTag(1831954280u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "OnDemand conversion of solution: {0}", solutionId.DisplayValue);
		array = ConversionAppDomain.RunConversion(ConversionContext.AdminConversionContext(), solutionCabinet, solutionId);
		using SolutionStreams solutionStreams = new SolutionStreams.ReadableSolutionStreams(array);
		return Solution.ConstructFromSerializedStream(ConversionContext.RuntimeSerializationContext(), solutionStreams, templateInfo.GetBaseFilePath(), solutionId, Solution.DelayLoadOptions.DisallowDelayLoad);
	}

	private static FormTemplate.TemplateInformation GetTemplateInformation(SolutionIdentity solutionId, FormTemplate formTemplate)
	{
		FormTemplate.TemplateInformation value;
		if (string.IsNullOrEmpty(solutionId.Version))
		{
			value = formTemplate.GetLatestVersion();
		}
		else
		{
			formTemplate.SolutionVersions.TryGetValue(solutionId.Version, out value);
		}
		if (value != null && value.IsStaleVersion)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.SolutionVersionIsStale);
		}
		return value;
	}

	private static void MarkOlderSolnVersionAsLowerPri(FormTemplate formTemplate)
	{
		string version = formTemplate.GetLatestVersion().Version;
		foreach (FormTemplate.TemplateInformation value in formTemplate.SolutionVersions.Values)
		{
			if (!string.Equals(value.Version, version, StringComparison.Ordinal))
			{
				SolutionIdentity solutionId = SolutionIdentity.CreateAdminDeployed(formTemplate, value.Version);
				string text = BuildCacheId(solutionId);
				if (CacheManager.GetItem(text) is Solution objectToCache)
				{
					ULS.SendTraceTag(1831954282u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Marking old solution as BelowNormal priority: SolutionCacheId: {0}", text);
					CacheManager.Add(text, objectToCache, Cache.NoSlidingExpiration);
				}
			}
		}
	}

	internal static SolutionMetaInformation EnsureSolutionMetaInformationInCache(SolutionIdentity solutionId, string fileTag, CreateCacheObject<SolutionMetaInformation> createCachedObject)
	{
		return EnsureObjectInCache(MetaInformationCacheRemovalHandler.BuildCacheId(solutionId.ClientSideId), (SolutionMetaInformation metaInfoToValidate) => fileTag == metaInfoToValidate.FileTag, createCachedObject, delegate(SolutionMetaInformation solutionMetaInformation, string cacheId)
		{
			CacheManager.Add(cacheId, solutionMetaInformation, Cache.NoSlidingExpiration);
		});
	}

	internal static T EnsureObjectInCache<T>(string cacheId, ValidateCacheObject<T> validateCacheObject, CreateCacheObject<T> createCachedObject, AddToCache<T> cacheObject) where T : class
	{
		T val = null;
		val = CacheManager.GetItem(cacheId) as T;
		if (val == null || !validateCacheObject(val))
		{
			ULSTraceLevel level = ULSTraceLevel.Verbose;
			ULSTraceLevel level2 = ULSTraceLevel.Medium;
			string text = Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(1831954283u, ULSCat.msoulscat_formservices_runtime, level, "Object is not in Cache. ProcessId:[{0}] CacheId: {1}", text, cacheId);
			Stopwatch stopwatch = Stopwatch.StartNew();
			val = createCachedObject();
			if (val == null)
			{
				ULS.SendTraceTag(1831954284u, ULSCat.msoulscat_formservices_runtime, level, "Creation of object to cache returns null (failure in case of Admin, not activated in case of IW): ProcessId:[{0}] CacheId: {1}", text, cacheId);
				return val;
			}
			ULS.SendTraceTag(1831954285u, ULSCat.msoulscat_formservices_runtime, level2, "EnsureObjectInCache - created object to cache: ProcessId:[{0}] CacheId: {1}. Finished in {2}", text, cacheId, stopwatch.Elapsed);
			ULS.SendTraceTag(1831954286u, ULSCat.msoulscat_formservices_runtime, level, "Entering Locked region: ProcessId:[{0}] CacheId: {1}", text, cacheId);
			bool flag = false;
			lock (_lockObject)
			{
				if (!(CacheManager.GetItem(cacheId) is T objectToValidate) || !validateCacheObject(objectToValidate))
				{
					cacheObject(val, cacheId);
				}
				else
				{
					flag = true;
				}
			}
			ULS.SendTraceTag(1831954287u, ULSCat.msoulscat_formservices_runtime, level, "Exiting Locked region: ProcessId:[{0}] CacheId: {1}", text, cacheId);
			if (flag)
			{
				ULS.SendTraceTag(1831954288u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Object was already cached by another thread: ProcessId:[{0}] CacheId: {1}", text, cacheId);
			}
			ULS.SendTraceTag(1831954289u, ULSCat.msoulscat_formservices_runtime, level, "Finished caching of an object: ProcessId:[{0}] CacheId: {1}", text, cacheId);
		}
		ULS.ShipAssertTag(1831954290u, ULSCat.msoulscat_formservices_runtime, val != null, "Returning null Cache object.");
		return val;
	}

	private static string BuildCacheId(SolutionIdentity solutionId)
	{
		return "IpfsSolution::soln:" + solutionId.ClientSideId;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Administration;

internal static class NonAdminSolution
{
	[Flags]
	internal enum ActivationFlags
	{
		Normal = 0,
		NoConvertedFile = 1
	}

	private class ListItemCompareByDate : IComparer<SPListItem>
	{
		private static DateTime GetChangedDate(SPListItem item)
		{
			object obj = ((SPItem)item)["Modified"];
			if (obj == null)
			{
				obj = ((SPItem)item)["Created"];
			}
			if (obj == null)
			{
				ULS.SendTraceTag(1832007274u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Removal of old files of non-admin solution: for ({0}) cannot find modification time of converted files\"{1}\", skipping.", item.File.Url, item.Title);
				return new DateTime(0L);
			}
			return (DateTime)obj;
		}

		public int Compare(SPListItem left, SPListItem right)
		{
			DateTime changedDate = GetChangedDate(left);
			DateTime changedDate2 = GetChangedDate(right);
			if (changedDate == changedDate2)
			{
				return ((SPItem)left).ID - ((SPItem)right).ID;
			}
			if (!(changedDate < changedDate2))
			{
				return 1;
			}
			return -1;
		}
	}

	private delegate void VisitFile(SPSite revertedSite, string originalFileServerRelativeUrl, SPFile revertedConvertedFile);

	internal delegate void VisitSite(SPSite revertedSite);

	private const int ErrorCodeRoleorGroupNotFound = -2146232832;

	internal static string ActivationFlagPropertyName = "ipfs_streamhash";

	internal static string FilePropertyNameETag = "vti_etag";

	internal static string PTCSolutionFileName = "usersolution_filename";

	internal static string PTCSolutionId = "usersolution_id";

	internal static string PTCSolutionHash = "usersolution_hash";

	private static string[] NamesOfIndexedFields = new string[2] { "FormVersion", "FormRelativeUrl" };

	internal static void Activate(ConversionContext context, FormsService formsService, SPSite site, SPFile originalFile, ActivationFlags activationFlags, out ConverterLog conversionLog)
	{
		EnsureCurrentUserActivationPermission(originalFile.ParentFolder.ParentWeb, originalFile, InfoPathResourceManager.Ids.ActivationErrorNotEnoughRights);
		Exception nonWatsonException = null;
		ConverterLog delegateConversionLog = null;
		RequestMonitoredScope monitoredScope = new RequestMonitoredScope("NonAdminSolution", "Activate");
		try
		{
			ULS.SendWatsonOnExceptionTag(1832007033u, ULSCat.msoulscat_formservices_runtime, "Activate NonAdminSolution failed with unhandled exception", fRethrowException: true, delegate
			{
				//IL_01ed: Expected O, but got Unknown
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
				{
					ULS.SendTraceTag(1832007034u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Activation of non-admin solution: \"{0}\" at site \"{1}\"", originalFile.Url, site.Url);
				}
				string wspSolutionName = string.Empty;
				string wspSolutionHash = string.Empty;
				SetActivationFlag(originalFile);
				byte[] array = null;
				SolutionInformation solutionInformation = null;
				try
				{
					SolutionCabinet solutionCabinet = new SolutionCabinet(originalFile.OpenBinary());
					solutionInformation = FormTemplate.AnalyzeXsnForInformation(solutionCabinet, "solution.xsn");
				}
				catch (InfoPathException)
				{
					context.ConverterLog.Add(ConverterLogId.ConverterErrorGenericCorruptXsn, ConverterLogLocation.NoInformation());
					throw;
				}
				if (!solutionInformation.IsWorkflowForm)
				{
					if (!FormServer.IsPremium)
					{
						throw new UnsupportedFeatureException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresPremium));
					}
					SPServiceContext context2 = SPServiceContext.GetContext(site);
					if (!formsService.IsUserFormBrowserEnablingAllowed(context2, site.SiteSubscription))
					{
						throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorActivationNotAllowed);
					}
					if (!InstalledSolutions.IsSupportFeaturePresent(site))
					{
						ULS.SendTraceTag(1832007216u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Support files not found during Non-Admin activation");
						nonWatsonException = new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorActivateNoSupportFiles);
					}
				}
				if (nonWatsonException == null)
				{
					bool flag = ConversionContext.ActivateInPTC(solutionInformation);
					SPUserSolution val = null;
					if (flag)
					{
						NonAdminConversionContext nonAdminConversionContext = context as NonAdminConversionContext;
						nonAdminConversionContext.SetPartialTrustDeployment();
						try
						{
							val = CreateAndActivateWspSolution(site, originalFile, solutionInformation, out wspSolutionName, out wspSolutionHash);
							originalFile.Properties[PTCSolutionFileName] = wspSolutionName;
							originalFile.Properties[PTCSolutionId] = val.SolutionId.ToString();
							originalFile.Properties[PTCSolutionHash] = wspSolutionHash;
							originalFile.Update();
						}
						catch (SPException ex2)
						{
							SPException ex3 = ex2;
							nonAdminConversionContext.ConverterLog.Add(ConverterLogId.UserSolutionActivationFailure, ConverterLogLocation.NoInformation(), ((Exception)(object)ex3).Message);
						}
					}
					else
					{
						ClearPTCProperties(originalFile);
					}
					try
					{
						array = Convert(context, originalFile, site.ID, out delegateConversionLog);
					}
					finally
					{
						if (array != null && !delegateConversionLog.Failed())
						{
							if ((activationFlags & ActivationFlags.NoConvertedFile) != ActivationFlags.NoConvertedFile)
							{
								StoreConverted(site, originalFile, array, keepOnlyLatestVersion: false);
							}
						}
						else
						{
							ULS.SendTraceTag(1832007218u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "NonAdminSolution: RemovingActivationFlag for \"{0}\"", originalFile.Url);
							originalFile.Properties[ActivationFlagPropertyName] = null;
							if (flag && val != null)
							{
								originalFile.Properties[PTCSolutionFileName] = null;
								originalFile.Properties[PTCSolutionId] = null;
								originalFile.Properties[PTCSolutionHash] = null;
								site.Solutions.Remove(val);
								RemoveWspFile(site, val.Name);
							}
							originalFile.Update();
						}
					}
				}
			}, delegate(Exception e)
			{
				monitoredScope.SetErrorDetails(e);
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSIWACTIVATIONFAILURE);
			}, null);
			conversionLog = delegateConversionLog;
			if (nonWatsonException != null)
			{
				monitoredScope.SetErrorDetails(nonWatsonException);
				throw nonWatsonException;
			}
		}
		finally
		{
			if (monitoredScope != null)
			{
				((IDisposable)monitoredScope).Dispose();
			}
		}
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSIWACTIVATIONSUCCESS);
	}

	private static void ClearPTCProperties(SPFile originalFile)
	{
		if (ClearIfNotEmpty(originalFile, PTCSolutionFileName) || ClearIfNotEmpty(originalFile, PTCSolutionId) || ClearIfNotEmpty(originalFile, PTCSolutionHash))
		{
			originalFile.Update();
		}
	}

	private static bool ClearIfNotEmpty(SPFile orignalFile, string propertyName)
	{
		if (orignalFile.Properties.Contains(propertyName) && orignalFile.Properties[propertyName] != null)
		{
			orignalFile.Properties[propertyName] = null;
			return true;
		}
		return false;
	}

	private static string GetConvertedFileName(SPFile originalFile)
	{
		return string.Format(CultureInfo.InvariantCulture, "c14-{0}-{1}.cvt", new object[2]
		{
			CreateFileNameSafeHash(originalFile.ServerRelativeUrl.ToUpperInvariant(), int.MaxValue),
			GetFileTag(originalFile)
		});
	}

	internal static string GetFileTag(SPFile originalFile)
	{
		string text = SiteAndWebCache.Fetch().GetCachedETag(originalFile);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1832007219u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "PERF:Getting tag from file directly for: {0}", originalFile.Url);
			text = originalFile.ETag;
		}
		return CreateFileNameSafeHash(text, int.MaxValue);
	}

	internal static string CreateFileNameSafeHash(string fileETag, int maxLength)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (TextWriter textWriter = new StreamWriter(memoryStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
		{
			textWriter.Write(fileETag);
		}
		byte[] buffer = memoryStream.ToArray();
		byte[] array;
		using (SHA256 sHA = new SHA256Managed())
		{
			array = sHA.ComputeHash(buffer);
		}
		string text = System.Convert.ToBase64String(array, 0, (array.Length > 32) ? 32 : array.Length);
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = text;
		foreach (char c in text2)
		{
			if (c != '+' && c != '/' && c != '=')
			{
				stringBuilder.Append(c);
			}
			if (stringBuilder.Length == maxLength)
			{
				break;
			}
		}
		return stringBuilder.ToString();
	}

	internal static void EnsureCurrentUserActivationPermission(SPWeb web, SPFile originalFile, InfoPathResourceManager.Ids errorMessage)
	{
		if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)4))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832007222u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Operation on non-admin solution: \"{0}\" rejected for: {1}. Web Url: {2}", (originalFile == null) ? "" : originalFile.Url, (web.CurrentUser != null) ? ((SPPrincipal)web.CurrentUser).Name : "anonymous user", web.Url);
			}
			throw new InfoPathLocalizedException(errorMessage);
		}
	}

	internal static bool UserHasPTCActivationPermission(SPWeb currentWeb)
	{
		SPUser currentUser = currentWeb.CurrentUser;
		if (!DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.InfoPathPtcEnabled))
		{
			return false;
		}
		if (currentUser != null)
		{
			return currentUser.IsSiteAdmin;
		}
		return false;
	}

	internal static void VerifyPermissionsForListFormOperation(SPWeb web, SPList list, InfoPathResourceManager.Ids errorMessage)
	{
		if (!((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832007225u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Check for List form operation permissions: rejected for: {0}. Web Url: {1}", (web.CurrentUser != null) ? ((SPPrincipal)web.CurrentUser).Name : "anonymous user", web.Url);
			}
			throw new InfoPathLocalizedException(errorMessage);
		}
	}

	private static byte[] Convert(ConversionContext context, SPFile originalFile, Guid siteId, out ConverterLog conversionLog)
	{
		byte[] array = null;
		ConverterLog converterLog = null;
		byte[] data = null;
		ULS.SendWatsonOnExceptionTag(1832007265u, ULSCat.msoulscat_formservices_runtime, "Convert failed with unhandled exception", fRethrowException: true, delegate
		{
			data = originalFile.OpenBinary();
		}, null, null);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007266u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ConvertNonAdminSolution: \"{0}\"", originalFile.Url);
		}
		SolutionCabinet solutionCabinet = new SolutionCabinet(data);
		SolutionIdentity solutionId = SolutionIdentity.CreateIWDeployed(originalFile);
		string wspSolutionName = GetWspSolutionName(originalFile);
		Guid wspSolutionId = GetWspSolutionId(originalFile);
		string wspSolutionHash = GetWspSolutionHash(originalFile);
		WspSolutionInfo wspSolution = new WspSolutionInfo(wspSolutionName, wspSolutionHash, wspSolutionId, siteId);
		array = ConversionAppDomain.TryRunConversion(context, solutionCabinet, solutionId, data, wspSolution);
		converterLog = context.ConverterLog;
		if (converterLog.Failed())
		{
			array = null;
		}
		conversionLog = converterLog;
		return array;
	}

	private static void StoreConverted(SPSite site, SPFile originalFile, byte[] uncompressedContent, bool keepOnlyLatestVersion)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007267u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "NonAdminSolution.StoreConverted - Storing converted file. Site is {0}, original file is {1}, content is {2}, keepOnlyLatestVersion is {3}", site.Url, originalFile.Url, (uncompressedContent.Length == 0) ? "empty" : "not empty", keepOnlyLatestVersion);
		}
		string convertedFileName = GetConvertedFileName(originalFile);
		string siteRelativeConvertedFilePath = Path.Combine("IWConvertedForms", convertedFileName);
		string originalFileServerRelativeUrl = originalFile.ServerRelativeUrl;
		byte[] content = uncompressedContent;
		SolutionIdentity solutionId = SolutionIdentity.CreateIWDeployed(originalFile);
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				using (new AllowUnsafeUpdatesOnSite(site, allowUnsafeUpdates: true))
				{
					using (new TemporaryChangeValue<bool>(value: true, site.RootWeb.AllowUnsafeUpdates, delegate(bool value)
					{
						site.RootWeb.AllowUnsafeUpdates = value;
					}))
					{
						EnsureConvertedFilesLibrary(site);
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1832007268u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Expected exception: access denied exception trying to activate IPFS Web Support feature during solution activation.");
			}
		}
		AccessSiteUnderSystemAccount(site, delegate(SPSite revertedSite)
		{
			//IL_007a: Expected O, but got Unknown
			//IL_00e6: Expected O, but got Unknown
			//IL_0143: Expected O, but got Unknown
			SPWeb rootWeb = revertedSite.RootWeb;
			SPFile file = rootWeb.GetFile(siteRelativeConvertedFilePath);
			revertedSite.AllowUnsafeUpdates = true;
			rootWeb.AllowUnsafeUpdates = true;
			EnsureConvertedFilesLibrary(revertedSite);
			try
			{
				ULS.SendTraceTag(1832007269u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Activation of non-admin solution: adding converted to \"{0}\" for \"{1}\"", siteRelativeConvertedFilePath, originalFileServerRelativeUrl);
				SPFileCollection files = rootWeb.Files;
				file = files.Add(siteRelativeConvertedFilePath, content, true);
			}
			catch (SPException ex2)
			{
				SPException innerException = ex2;
				throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorActivateDuplicateFile), new object[2]
				{
					Path.GetFileName(originalFileServerRelativeUrl),
					revertedSite.Url + "/IWConvertedForms"
				}), (Exception)(object)innerException);
			}
			SPListItem item = file.Item;
			try
			{
				UpdateConvertedFileProperties(originalFileServerRelativeUrl, solutionId.ClientSideId, item);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(1832007270u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Activation of non-admin solution: ignored SPException during updating item properties of \"{0}\" on SPSite:{1}. Message:{2}", originalFileServerRelativeUrl, revertedSite.Url, ((Exception)(object)ex4).Message);
			}
			try
			{
				RemoveOldVersions(item.ParentList, originalFileServerRelativeUrl, keepOnlyLatestVersion);
			}
			catch (SPException ex5)
			{
				SPException ex6 = ex5;
				ULS.SendTraceTag(1832007271u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Activation of non-admin solution: ignored SPException during removal of old itmes for for \"{0}\" on SPSite:{1}. Message:{2}", originalFileServerRelativeUrl, revertedSite.Url, ((Exception)(object)ex6).Message);
			}
		});
	}

	private static void UpdateConvertedFileProperties(string originalFileServerRelativeUrl, string fullVersion, SPListItem templateListItem)
	{
		ULS.SendTraceTag(1832007272u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "UpdateConvertedFileProperties called. New ServerRelativeUrl is {0} and fullVersion is {1}", originalFileServerRelativeUrl, fullVersion);
		templateListItem.Properties["TemplateId"] = string.Empty;
		templateListItem.Properties["FormRelativeUrl"] = originalFileServerRelativeUrl.ToUpperInvariant();
		templateListItem.Properties["FormVersion"] = FormTemplate.NormalizeTemplateName(fullVersion);
		((SPItem)templateListItem).Update();
	}

	private static void RemoveOldVersions(SPList convertedFilesList, string originalFileUrl, bool keepOnlyLatestVersion)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		ULS.SendTraceTag(1832007275u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Removal of old files of non-admin solution: started for \"{0}\"", originalFileUrl);
		bool flag = EnsureIndexedFields(convertedFilesList);
		SPQuery val = SharePointQueryCreator.CreateSimpleQuery("FormRelativeUrl", originalFileUrl.ToUpperInvariant(), flag ? ContentIterator.ItemEnumerationOrderByNVPField : ContentIterator.ItemEnumerationOrderByID);
		val.RowLimit = 6u;
		SPListItemCollection items = convertedFilesList.GetItems(val);
		SortedList<SPListItem, int> sortedList = new SortedList<SPListItem, int>(new ListItemCompareByDate());
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val2 = item;
			sortedList.Add(val2, ((SPItem)val2).ID);
		}
		int num = (keepOnlyLatestVersion ? 1 : 3);
		if (sortedList.Count > num)
		{
			for (int i = 0; i < num; i++)
			{
				sortedList.RemoveAt(sortedList.Count - 1);
			}
			DeleteItems(convertedFilesList, sortedList.Values);
		}
		ULS.SendTraceTag(1832007276u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Removal of old files of non-admin solution: finished for \"{0}\"", originalFileUrl);
	}

	private static void DeleteItems(SPList convertedFilesList, IList<int> listItemIds)
	{
		foreach (int listItemId in listItemIds)
		{
			SPListItem itemById = convertedFilesList.GetItemById(listItemId);
			((SPItem)itemById).Delete();
		}
	}

	private static void GetConvertedFile(SPSite contextSite, SPFile originalFile, SolutionIdentity requestedSolutionId, VisitFile revertedFileHandler)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007278u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "NonAdminSolution.GetConvertedFile - contextSite = {0}, originalFile = {1}, requestedSolutionId = {2}", contextSite.Url, originalFile.Url, (requestedSolutionId != null) ? requestedSolutionId.ToString() : "null");
		}
		string siteRelativeConvertedFilePath = Path.Combine("IWConvertedForms", GetConvertedFileName(originalFile));
		string originalFileServerRelativeUrl = originalFile.ServerRelativeUrl;
		AccessSiteUnderSystemAccount(contextSite, delegate(SPSite revertedSite)
		{
			SPFile val = ((requestedSolutionId == null) ? revertedSite.RootWeb.GetFile(siteRelativeConvertedFilePath) : GetConvertedPathForVersion(revertedSite, originalFileServerRelativeUrl, requestedSolutionId.ClientSideId));
			revertedFileHandler(revertedSite, originalFileServerRelativeUrl, (val != null && val.Exists) ? val : null);
		});
	}

	private static SPFile GetConvertedPathForVersion(SPSite site, string serverRelativeFileUrl, string requestedVersion)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		SPList list = site.RootWeb.GetList(SPUrlUtility.CombineUrl(site.RootWeb.Url, "IWConvertedForms"));
		bool flag = EnsureIndexedFields(list);
		SPQuery val = new SPQuery();
		val.Query = SharePointQueryCreator.CreateQueryString("FormRelativeUrl", serverRelativeFileUrl.ToUpperInvariant(), "Text", "FormVersion", FormTemplate.NormalizeTemplateName(requestedVersion), "Text");
		val.Query += (flag ? ContentIterator.ItemEnumerationOrderByNVPField : ContentIterator.ItemEnumerationOrderByID);
		val.RowLimit = 2u;
		SPListItemCollection items = list.GetItems(val);
		switch (((SPBaseCollection)items).Count)
		{
		case 0:
			return null;
		case 1:
		{
			SPListItem val2 = items[0];
			return val2.File;
		}
		default:
			ULS.ShipAssertTag(1832007279u, ULSCat.msoulscat_formservices_runtime_dataconnections, false, "Found more then 1 converted item for file: {0}, originalId: {1}", serverRelativeFileUrl, requestedVersion);
			return null;
		}
	}

	private static bool EnsureIndexedFields(SPList convertedFilesList)
	{
		if ((double)convertedFilesList.ItemCount > 0.8 * (double)convertedFilesList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation)
		{
			ULS.SendTraceTag(1832007280u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Configuring indexing for large converted files list at site collection: {0}", convertedFilesList.ParentWeb.Site.Url);
			using (new AllowUnsafeUpdatesOnSite(convertedFilesList.ParentWeb.Site, allowUnsafeUpdates: true))
			{
				string[] namesOfIndexedFields = NamesOfIndexedFields;
				foreach (string fieldName in namesOfIndexedFields)
				{
					EnsureFieldIndexed(convertedFilesList, fieldName);
				}
			}
			return true;
		}
		return false;
	}

	private static void EnsureFieldIndexed(SPList list, string fieldName)
	{
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName);
		if (!fieldByInternalName.Indexed)
		{
			fieldByInternalName.Indexed = true;
			fieldByInternalName.Update();
		}
	}

	internal static void AccessSiteUnderSystemAccount(SPSite site, VisitSite siteHandler)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPUser val2;
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				val2 = site.SystemAccount;
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(1832007281u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "{0}", ex.Message);
				val2 = null;
			}
		}
		if (val2 == null)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Expected O, but got Unknown
					//IL_0027: Unknown result type (might be due to invalid IL or missing references)
					//IL_002d: Expected O, but got Unknown
					SPSite val4 = new SPSite(site.Url);
					try
					{
						SPSite val5 = new SPSite(site.Url, val4.SystemAccount.UserToken);
						try
						{
							siteHandler(val5);
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			return;
		}
		SPSite val3 = new SPSite(site.Url, val2.UserToken);
		try
		{
			siteHandler(val3);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	internal static byte[] ReConvert(SPSite contextSite, SPFile originalFile, SolutionIdentity solutionId, out ConverterLog conversionLog)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832007282u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ReConversion of non-admin solution: started for \"{0}\"", originalFile.Url);
		}
		ConversionContext conversionContextForFile = GetConversionContextForFile(originalFile);
		byte[] array;
		if (IsActivationFlagValid(originalFile))
		{
			if (!string.IsNullOrEmpty(GetWspSolutionName(originalFile)))
			{
				PartialTrustExecutorHelper.EnsureUserCodeServiceAvailability(originalFile.Web.Site);
			}
			array = Convert(conversionContextForFile, originalFile, contextSite.ID, out conversionLog);
		}
		else
		{
			array = null;
			conversionLog = null;
		}
		if (array != null && !conversionLog.Failed())
		{
			StoreConverted(contextSite, originalFile, array, keepOnlyLatestVersion: true);
		}
		else
		{
			MarkCachedEntryInvalid(contextSite, originalFile);
		}
		if (solutionId.Matches(originalFile))
		{
			return array;
		}
		ULS.SendTraceTag(1832007285u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Reconvert can not return older versions of converted data. Returning null for older version for file:{0}, solutionId:{1}", originalFile.Url, solutionId.ClientSideId);
		return null;
	}

	internal static bool IsActivated(SPSite contextSite, SPFile originalFile)
	{
		bool fileFound = false;
		if (IsActivationFlagPresent(originalFile))
		{
			GetConvertedFile(contextSite, originalFile, null, delegate(SPSite revertedSite, string originalFileServerRelativeUrl, SPFile convertedFile)
			{
				if (convertedFile == null)
				{
					convertedFile = AutoCreateConvertedFile(revertedSite, originalFileServerRelativeUrl);
				}
				fileFound = IsConvertedFileValid(convertedFile);
			});
		}
		else
		{
			ULS.SendTraceTag(1832007286u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "IsActive: False - Activation flag not present for file {0}.", originalFile.Url);
		}
		return fileFound;
	}

	private static SPFile AutoCreateConvertedFile(SPSite revertedSite, string originalFileServerRelativeUrl)
	{
		ULS.SendTraceTag(1832007287u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "NonAdminSolution: AutoCreateConvertedFile for \"{0}\" on SPSite:{1}", originalFileServerRelativeUrl, revertedSite.Url);
		ConverterLog conversionLog = null;
		byte[] array = null;
		SPWeb val = revertedSite.OpenWeb(originalFileServerRelativeUrl, false);
		SPFile file = val.GetFile(originalFileServerRelativeUrl);
		if (IsActivationFlagValid(file))
		{
			if (!string.IsNullOrEmpty(GetWspSolutionName(file)))
			{
				PartialTrustExecutorHelper.EnsureUserCodeServiceAvailability(file.Web.Site);
			}
			ConversionContext conversionContextForFile = GetConversionContextForFile(file);
			array = Convert(conversionContextForFile, file, revertedSite.ID, out conversionLog);
			if (!conversionContextForFile.Information.IsWorkflowForm && (!FormServer.IsPremium || !InstalledSolutions.IsSupportFeaturePresent(revertedSite)))
			{
				ULS.SendTraceTag(1832007288u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "AutoCreateConvertedFile: Could not convert/reconvert form. Nonworkflow forms cannot be reconverted on non-premium or non-support server.");
				return null;
			}
		}
		if (array != null && conversionLog != null && !conversionLog.Failed())
		{
			StoreConverted(revertedSite, file, array, keepOnlyLatestVersion: true);
		}
		else
		{
			MarkCachedEntryInvalid(revertedSite, file);
		}
		string text = Path.Combine("IWConvertedForms", GetConvertedFileName(file));
		return revertedSite.RootWeb.GetFile(text);
	}

	private static void EnsureConvertedFilesLibrary(SPSite revertedSite)
	{
		if (InstalledSolutions.IsSupportFeaturePresent(revertedSite, FormTemplateFields.SupportFeatureForContentWebId))
		{
			return;
		}
		try
		{
			InstalledSolutions.AddContentSupportFeature(revertedSite.RootWeb.Url, revertedSite.RootWeb.Features, FormTemplateFields.SupportFeatureForContentWebId);
			if (!InstalledSolutions.IsSupportFeatureActiveNoCache(revertedSite, FormTemplateFields.SupportFeatureForContentSiteId, null))
			{
				SPList wellKnownList = FormsService.GetWellKnownList(revertedSite, FormsService.KnownListName.FormTemplateLibrary);
				wellKnownList.Hidden = true;
				wellKnownList.Update();
				UserListFeatureReceiver.ConfigureConverterFormsList(revertedSite);
			}
		}
		catch (DuplicateNameException)
		{
			ULS.SendTraceTag(1832007289u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Expected exception: DuplicateNameException exception trying to activate IPFS Web Support feature during solution activation.");
		}
	}

	private static ConversionContext GetConversionContextForFile(SPFile originalFile)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (ListItemSolution.IsListFormFlagPresent(originalFile))
		{
			return ConversionContext.ListFormConversionContext(null, SPContentTypeId.Empty);
		}
		return ConversionContext.NonAdminConversionContext();
	}

	internal static void SetActivationFlag(SPFile originalFile)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		ULS.SendTraceTag(1832007290u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "NonAdminSolution: SetActivationFlag for \"{0}\", CheckOutStatus={1}", originalFile.Url, (int)originalFile.CheckOutStatus);
		if (!IsActivationFlagValid(originalFile))
		{
			string value = ComputeActivationFlag(originalFile);
			originalFile.Properties[ActivationFlagPropertyName] = value;
			originalFile.Update();
		}
	}

	private static string ComputeActivationFlag(SPFile originalFile)
	{
		byte[] buffer = originalFile.OpenBinary();
		byte[] inArray;
		using (SHA256 sHA = new SHA256Managed())
		{
			inArray = sHA.ComputeHash(buffer);
		}
		return System.Convert.ToBase64String(inArray);
	}

	internal static bool IsActivationFlagValid(SPFile originalFile)
	{
		if (!IsActivationFlagPresent(originalFile))
		{
			return false;
		}
		return true;
	}

	internal static bool IsActivationFlagPresent(SPFile originalFile)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				return IsActivationFlagPresentNoImpersonation(originalFile);
			}
			catch (UnauthorizedAccessException)
			{
				bool result = false;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_001a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Expected O, but got Unknown
					SPSite val = new SPSite(originalFile.Web.Site.ID);
					try
					{
						SPFile file = val.RootWeb.GetFile(originalFile.Url);
						result = IsActivationFlagPresentNoImpersonation(file);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				});
				return result;
			}
		}
	}

	private static bool IsActivationFlagPresentNoImpersonation(SPFile originalFile)
	{
		if (originalFile.Properties.ContainsKey(ActivationFlagPropertyName))
		{
			return originalFile.Properties[ActivationFlagPropertyName] is string;
		}
		return false;
	}

	internal static string GetWspSolutionName(SPFile originalFile)
	{
		string result = string.Empty;
		if (originalFile.Properties.ContainsKey(PTCSolutionFileName))
		{
			result = originalFile.Properties[PTCSolutionFileName] as string;
		}
		return result;
	}

	internal static Guid GetWspSolutionId(SPFile originalFile)
	{
		Guid result = Guid.Empty;
		if (originalFile.Properties.ContainsKey(PTCSolutionId))
		{
			string text = originalFile.Properties[PTCSolutionId] as string;
			if (!string.IsNullOrEmpty(text))
			{
				result = new Guid(text);
			}
		}
		return result;
	}

	internal static string GetWspSolutionHash(SPFile originalFile)
	{
		string result = string.Empty;
		if (originalFile.Properties.ContainsKey(PTCSolutionHash))
		{
			result = originalFile.Properties[PTCSolutionHash] as string;
		}
		return result;
	}

	private static void MarkCachedEntryInvalid(SPSite contextSite, SPFile originalFile)
	{
		ULS.SendTraceTag(1832007472u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "NonAdminSolution: MarkCachedEntryInvalid for \"{0}\"", originalFile.Url);
		StoreConverted(contextSite, originalFile, new byte[0], keepOnlyLatestVersion: true);
	}

	private static bool IsConvertedFileValid(SPFile convertedFile)
	{
		bool flag = convertedFile != null && convertedFile.Length != 0;
		if (!flag && ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			if (convertedFile == null)
			{
				ULS.SendTraceTag(1832007473u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "IsConvertedFileValid failed. Converted file is null.");
			}
			else
			{
				ULS.SendTraceTag(1832007474u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "IsConvertedFileValid failed. Converted file {0} has length 0.", convertedFile.Url);
			}
		}
		return flag;
	}

	internal static SolutionStreams GetConvertedStream(SPSite contextSite, SPFile originalFile, SolutionIdentity solutionId)
	{
		SolutionStreams result = null;
		GetConvertedFile(contextSite, originalFile, solutionId, delegate(SPSite revertedSite, string originalFileServerRelativeUrl, SPFile convertedFile)
		{
			if (IsConvertedFileValid(convertedFile))
			{
				byte[] data = (data = convertedFile.OpenBinary());
				result = new SolutionStreams.ReadableSolutionStreams(data);
			}
		});
		return result;
	}

	internal static SPFile GetXsnFile(SPWeb web, SolutionIdentity solutionIdentity, bool allowAccessDeniedException)
	{
		SPFile val = web.GetFile(solutionIdentity.ServerRelativeUrlForIwSolution);
		bool flag = false;
		try
		{
			Hashtable properties = val.Properties;
			if (properties != null)
			{
				return val;
			}
		}
		catch (UnauthorizedAccessException)
		{
			if (allowAccessDeniedException)
			{
				throw;
			}
			return null;
		}
		catch (FileNotFoundException)
		{
			flag = true;
			val = null;
		}
		if (flag)
		{
			SPSite site = web.Site;
			string serverRelativeUrl = string.Empty;
			AccessSiteUnderSystemAccount(site, delegate(SPSite revertedSite)
			{
				SPList list = revertedSite.RootWeb.GetList(SPUrlUtility.CombineUrl(revertedSite.RootWeb.Url, "IWConvertedForms"));
				bool flag2 = EnsureIndexedFields(list);
				SPQuery val2 = SharePointQueryCreator.CreateSimpleQuery("FormVersion", FormTemplate.NormalizeTemplateName(solutionIdentity.ClientSideId), flag2 ? ContentIterator.ItemEnumerationOrderByNVPField : ContentIterator.ItemEnumerationOrderByID);
				val2.RowLimit = 1u;
				SPListItemCollection items = list.GetItems(val2);
				int count = ((SPBaseCollection)items).Count;
				if (count > 0)
				{
					SPListItem val3 = items[0];
					serverRelativeUrl = ((SPItem)val3)["FormRelativeUrl"].ToString();
				}
			});
			if (!string.IsNullOrEmpty(serverRelativeUrl))
			{
				val = web.GetFile(serverRelativeUrl);
				if (!val.Exists)
				{
					val = null;
				}
			}
		}
		return val;
	}

	internal static Guid GetPtcSolutionId(Document document)
	{
		string text = string.Empty;
		Guid guid = Guid.Empty;
		string text2 = string.Empty;
		SPFile fileForNonAdminSolution = SolutionCache.GetFileForNonAdminSolution(document.ContextSite, document.Solution.Information.SolutionId);
		if (fileForNonAdminSolution != null && fileForNonAdminSolution.Properties.ContainsKey(PTCSolutionId))
		{
			text = fileForNonAdminSolution.Properties[PTCSolutionId] as string;
			try
			{
				guid = new Guid(text);
			}
			catch (FormatException ex)
			{
				text2 = ex.Message;
			}
			catch (OverflowException ex2)
			{
				text2 = ex2.Message;
			}
			catch (ArgumentNullException ex3)
			{
				text2 = ex3.Message;
			}
			if (!string.IsNullOrEmpty(text2) && ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832007477u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Failed retrieving user solution Guid for partial trust form \"{0}\", \"{1}\"", text, text2);
			}
		}
		if (string.IsNullOrEmpty(text) || guid == Guid.Empty)
		{
			throw new InvalidOperationException();
		}
		return guid;
	}

	private static SPUserSolution CreateAndActivateWspSolution(SPSite site, SPFile originalFile, SolutionInformation information, out string wspSolutionName, out string wspSolutionHash)
	{
		SPWeb parentWeb = originalFile.ParentFolder.ParentWeb;
		SPUserSolution val = null;
		if (!UserHasPTCActivationPermission(parentWeb))
		{
			string text = ((parentWeb.CurrentUser != null) ? ((SPPrincipal)parentWeb.CurrentUser).Name : "anonymous user");
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832007478u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "User \"{0}\" failed PTC activation for solution : \"{1}\"", (originalFile == null) ? "" : originalFile.Url, text);
			}
			string errorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DeployFailureOnUserRights), new object[2]
			{
				(originalFile == null) ? string.Empty : originalFile.Url,
				text
			});
			throw new InfoPathLocalizedException(errorMessage);
		}
		if (!PartialTrustExecutorHelper.UserCodeServiceRunning())
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832007479u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "PTC user solution \"{0}\" failed activation because user code service is not running", (originalFile == null) ? string.Empty : originalFile.Url);
			}
			string errorMessage2 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DeployFailureOnUserCodeServiceDisabled), new object[1] { (originalFile == null) ? string.Empty : originalFile.Url });
			throw new InfoPathLocalizedException(errorMessage2);
		}
		using TemporaryFolder temporaryFolder = TemporaryFolder.CreateUnderProcessAccount();
		string filePathToXsn = Path.Combine(temporaryFolder.Location, "template.xsn");
		FileStream wspFileStream = null;
		string wspSolutionNameLocal = string.Empty;
		try
		{
			string wspPath;
			SecurityContext.RunAsProcess(delegate
			{
				using (FileStream output = new FileStream(filePathToXsn, FileMode.Create))
				{
					StreamUtils.CopyBinaryStream(originalFile.OpenBinaryStream(), output);
				}
				wspPath = FeatureGenerator.CreateWspForPtcTemplate(filePathToXsn, originalFile, information.Version, out wspSolutionNameLocal);
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1832007480u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Start user solution activation for partial trust form");
				}
				wspFileStream = new FileStream(wspPath, FileMode.Open);
			});
			wspSolutionName = wspSolutionNameLocal;
			SPFile val2 = UploadWspSolution(wspFileStream, wspSolutionName, site, originalFile);
			string title = ((SPList)originalFile.DocumentLibrary).Title;
			val = ActivatePTCSolution(site, ((SPItem)val2.Item).ID, title);
			SPListItem item = val2.Item;
			wspSolutionHash = (string)((SPItem)item)["SolutionHash"];
			return val;
		}
		finally
		{
			if (wspFileStream != null)
			{
				wspFileStream.Dispose();
			}
		}
	}

	private static bool RemoveWspFile(SPSite site, string wspFileName)
	{
		bool result = false;
		try
		{
			SPWeb rootWeb = site.RootWeb;
			SPList catalog = rootWeb.GetCatalog((SPListTemplateType)121);
			if (catalog == null)
			{
				ULS.SendTraceTag(1832007481u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Solution gallery for {0} could not be found.", rootWeb.Url);
			}
			string text = catalog.RootFolder.Url + "/" + wspFileName;
			SPFile file = rootWeb.GetFile(text);
			if (file != null && file.Exists)
			{
				file.Delete();
				rootWeb.Update();
				result = true;
			}
			return false;
		}
		catch (Exception ex)
		{
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(1832007521u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "User solution {0} could not be deleted.\nException Message: {1}", wspFileName, ex.Message);
			return result;
		}
	}

	private static SPFile UploadWspSolution(FileStream wspFileStream, string wspSolutionName, SPSite site, SPFile originalFile)
	{
		SPWeb rootWeb = site.RootWeb;
		SPList catalog = rootWeb.GetCatalog((SPListTemplateType)121);
		SPFile val = null;
		if (catalog == null)
		{
			ULS.SendTraceTag(1832007522u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Solution gallery for {0} could not be found.", rootWeb.Url);
		}
		SPFolder rootFolder = catalog.RootFolder;
		string text = SPUrlUtility.CombineUrl(rootFolder.Url, wspSolutionName);
		if (!DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.InfoPathPtcEnabled))
		{
			RemovePreviousWspSolutions(wspSolutionName, originalFile, rootFolder);
		}
		val = rootFolder.Files.Add(text, (Stream)wspFileStream, false);
		rootFolder.Update();
		return val;
	}

	private static SPUserSolution ActivatePTCSolution(SPSite site, int solutionGalleryItemId, string name)
	{
		//IL_0014: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		SPUserSolutionCollection solutions = site.Solutions;
		SPUserSolution val = null;
		try
		{
			val = solutions.Add(solutionGalleryItemId);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode != -2146232832)
			{
				throw ex2;
			}
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.InfoPathPtcEnabled))
			{
				if (val != null)
				{
					throw ex2;
				}
				string value = "InfoPath Form_" + name;
				foreach (SPUserSolution item in (SPBaseCollection)solutions)
				{
					SPUserSolution val2 = item;
					if (val2.Name.Contains(value))
					{
						val = val2;
					}
				}
			}
			if (val == null)
			{
				throw ex2;
			}
		}
		return val;
	}

	private static bool RemovePreviousWspSolutions(string wspFileName, SPFile originalFile, SPFolder solutionGalleryFolder)
	{
		bool result = false;
		Guid wspSolutionId = GetWspSolutionId(originalFile);
		if (wspSolutionId != Guid.Empty)
		{
			SPSite site = solutionGalleryFolder.ParentWeb.Site;
			SPUserSolution val = site.Solutions[wspSolutionId];
			if (val != null)
			{
				site.Solutions.Remove(val);
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832007523u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Failed to find the previous version of the user solution \"{0}\" when upgrading form template at \"{1}\".", wspFileName, originalFile.Url);
			}
			result = RemoveWspFile(site, (val != null) ? val.Name : GetWspSolutionName(originalFile));
		}
		return result;
	}

	[Conditional("DEBUG")]
	private static void AssertRunningAsSystem(SPSite site)
	{
		_ = site.RootWeb.CurrentUser;
	}
}

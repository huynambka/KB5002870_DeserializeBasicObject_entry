using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class InstalledSolutions
{
	private const string ContentTypeName = "FormServerTemplate";

	private const string ViewName = "Form Templates";

	private const string ListTitleForContentSite = "Form Templates";

	private const string ListTitleConvertedFiles = "Converted Forms";

	internal static bool VerifySolution(string absoluteLocalPath, ConversionContext context, out ConverterLog converterLog, out byte[] convertedData)
	{
		bool result = false;
		string fileName = Path.GetFileName(absoluteLocalPath);
		converterLog = null;
		TemporaryFolder temporaryFolder = null;
		try
		{
			SolutionCabinet solutionCabinet = null;
			try
			{
				solutionCabinet = new SolutionCabinet(absoluteLocalPath);
				SolutionInformation.IsVerificationInProgress = true;
				if (!context.DesignChecking && solutionCabinet.GetAssemblyFileNames().Length != 0)
				{
					temporaryFolder = TemporaryFolder.CreateUnderProcessAccount();
					SecurityContext.RunAsProcess(delegate
					{
						solutionCabinet.ExtractAssembliesTo(temporaryFolder);
					});
				}
			}
			catch (InfoPathException)
			{
				converterLog = new ConverterLog();
				converterLog.Add(ConverterLogId.AdminOMErrorCorruptXsnNoThrow, ConverterLogLocation.NoInformation());
			}
			if (solutionCabinet == null)
			{
				result = false;
				convertedData = null;
			}
			else
			{
				result = VerifyUnpackedSolution(solutionCabinet, fileName, context, out converterLog, out convertedData);
			}
		}
		finally
		{
			SolutionInformation.IsVerificationInProgress = false;
			if (temporaryFolder != null)
			{
				((IDisposable)temporaryFolder).Dispose();
			}
		}
		return result;
	}

	internal static bool VerifyUnpackedSolution(SolutionCabinet solutionCabinet, string originalFileName, ConversionContext context, out ConverterLog outputConverterLog, out byte[] outputConvertedData)
	{
		outputConverterLog = null;
		outputConvertedData = null;
		bool result = false;
		ConverterLog converterLog = null;
		byte[] convertedData = null;
		Exception nonWatsonException = null;
		ULS.SendWatsonOnExceptionTag(1831958837u, ULSCat.msoulscat_formservices_runtime, "LoadDocumentAndPlayEventLog failed with unhandled exception", fRethrowException: true, delegate
		{
			try
			{
				convertedData = ConversionAppDomain.RunConversion(context, solutionCabinet, new SolutionIdentity());
				if (context.Information != null)
				{
					if (!context.DesignChecking)
					{
						DetectTrustLevelMismatch(context.ConverterLog, context.Information, solutionCabinet);
						DetectDuplicateFileNames(context.ConverterLog, originalFileName, failOnConflict: false);
					}
					converterLog = context.ConverterLog;
					result = !converterLog.Failed();
				}
			}
			catch (ConverterException ex)
			{
				converterLog = ex.ConverterLog;
				if (converterLog == null)
				{
					ULS.ShipAssertTag(1831958838u, ULSCat.msoulscat_formservices_deployment, false, "Conversion failed with unexpected ConverterException");
					nonWatsonException = new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConverterUnhandledException);
				}
			}
			catch (XPathException e)
			{
				ConverterException converterException = ConverterException.GetConverterException(e);
				if (converterException != null)
				{
					converterLog = converterException.ConverterLog;
					if (converterLog == null)
					{
						ULS.ShipAssertTag(1831958839u, ULSCat.msoulscat_formservices_deployment, false, "Conversion failed with unexpected ConverterException");
						nonWatsonException = new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConverterUnhandledException);
					}
					return;
				}
				throw;
			}
		}, null, null);
		outputConverterLog = converterLog;
		outputConvertedData = convertedData;
		if (nonWatsonException != null)
		{
			throw nonWatsonException;
		}
		if (!FilePathUtils.TryVerifySolutionFileName(originalFileName, allowUnicode: true, requireXsnExtension: true))
		{
			converterLog.Add(ConverterLogId.FileNameContainsInvalidCharsError, ConverterLogLocation.NoInformation(), originalFileName);
			result = false;
		}
		return result;
	}

	internal static void DetectDuplicateFileNames(ConverterLog converterLog, string originalFileName, bool failOnConflict)
	{
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
		}
		FormsService formsService = FormsService.TryGetLocal();
		FormTemplateCollection formTemplateCollection = (((SPPersistedObject)(object)formsService != (SPPersistedObject)null) ? formsService.FormTemplates : new FormTemplateCollection(SPFarm.Local));
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)formTemplateCollection)
		{
			if (originalFileName.Equals(item.OriginalFileName, StringComparison.OrdinalIgnoreCase))
			{
				converterLog.Add(failOnConflict ? ConverterLogId.ConverterErrorDuplicateSolutionFileName : ConverterLogId.ConverterWarningDuplicateSolutionFileName, ConverterLogLocation.NoInformation());
				break;
			}
		}
	}

	private static void DetectTrustLevelMismatch(ConverterLog localConverterLog, SolutionInformation information, SolutionCabinet solutionCabinet)
	{
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
		}
		FormsService formsService = FormsService.TryGetLocal();
		FormTemplateCollection formTemplateCollection = (((SPPersistedObject)(object)formsService != (SPPersistedObject)null) ? formsService.FormTemplates : new FormTemplateCollection(SPFarm.Local));
		Dictionary<string, string> fileToClrNameMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string[] assemblyFileNames = solutionCabinet.GetAssemblyFileNames();
		if (assemblyFileNames.Length == 0)
		{
			return;
		}
		string[] array = assemblyFileNames;
		foreach (string text in array)
		{
			fileToClrNameMapping.Add(text, AssemblyCompatibilityVerifier.ComputeAssemblyIdentity(solutionCabinet.GetAssemblyPath(text)));
		}
		string thisSolutionFullTrust = ((information.RequestedSecurityLevel == SecurityLevel.FullTrust) ? "yes" : "no");
		AssemblyCompatibilityVerifier.VisitAllAssemblies(formTemplateCollection, delegate(FormTemplate formTemplate, FormTemplate.TemplateInformation templateInformation)
		{
			if (formTemplate.GetProperty("IsFullTrust") == thisSolutionFullTrust)
			{
				return;
			}
			foreach (KeyValuePair<string, string> item in fileToClrNameMapping)
			{
				if (templateInformation.AssemblyIdentities.TryGetValue(item.Key, out var value) && item.Value == value.ClrIdentity)
				{
					localConverterLog.Add(ConverterLogId.AdminOMWarningAssemblyTrustLevelMismatch, ConverterLogLocation.NoInformation(), formTemplate.FormId);
				}
			}
		});
	}

	internal static void AddContentSupportFeature(string featureLocation, SPFeatureCollection features, Guid featureId)
	{
		ULS.SendTraceTag(1831958841u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Adding support feature {0} to site {0}", featureId, featureLocation);
		features.Add(featureId);
		SiteAndWebCache.Fetch().DirtySupportFeatureFlag();
	}

	internal static void EnsureSolutionsLibrary(SPSite site)
	{
		bool flag = IsSupportFeaturePresent(site);
		if (!flag)
		{
			ULS.SendWatsonOnExceptionTag(1831958881u, ULSCat.msoulscat_formservices_deployment, "EnsureSolutionsLibrary failed with unhandled exception", fRethrowException: true, delegate
			{
				AddContentSupportFeature(site.Url, site.Features, FormTemplateFields.SupportFeatureForContentSiteId);
			}, delegate
			{
				ULS.SendTraceTag(1831958882u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Support Feature activation failed on site: {0}", site.Url);
			}, null);
			flag = IsSupportFeaturePresent(site);
		}
		if (!flag)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorActivateNoSupportFiles);
		}
	}

	internal static bool IsSupportFeatureActiveNoCache(SPSite site, Guid featureId, Action<SPSite> actionIfFound)
	{
		bool foundFeature = false;
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
		}
		SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
		SPFeatureDefinition val = featureDefinitions[featureId];
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1831958885u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Forms Service Support Feature is not present on the farm.  Please install '{0}' to use InfoPath Forms Services.", featureId);
			return false;
		}
		NonAdminSolution.AccessSiteUnderSystemAccount(site, delegate(SPSite revertedSite)
		{
			SPFeatureCollection val2 = ((featureId == FormTemplateFields.SupportFeatureForContentWebId) ? revertedSite.RootWeb.Features : revertedSite.Features);
			foundFeature = val2[featureId] != null;
			if (!foundFeature)
			{
				ULS.SendTraceTag(3249680u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Forms Service Support Feature is not enabled on '{0}'.  Please enable feature '{1}' to use InfoPath Forms Services.", revertedSite.Url, featureId);
			}
			else if (actionIfFound != null)
			{
				actionIfFound(revertedSite);
			}
		});
		return foundFeature;
	}

	internal static bool IsSupportFeaturePresent(SPSite site)
	{
		return IsSupportFeaturePresent(site, FormTemplateFields.SupportFeatureForContentSiteId);
	}

	internal static bool IsSupportFeaturePresent(SPSite site, Guid featureId)
	{
		SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
		if (siteAndWebCache.IsSupportFeatureFlagDirty())
		{
			bool value = IsSupportFeatureActiveNoCache(site, featureId, delegate(SPSite revertedSite)
			{
				VerifyListPresence(revertedSite, out var foundFormTemplateLibrary, out var foundConvertedLibrary);
				if (!foundFormTemplateLibrary || !foundConvertedLibrary)
				{
					ULS.SendTraceTag(3249681u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Forms Service Support Feature is activated but lists can't be found (FormServerTemplates={0}, IWConvertedForms={1}).  Try resetting the InfoPath support features.", foundFormTemplateLibrary ? "true" : "false", foundConvertedLibrary ? "true" : "false");
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorActivateNoSupportFiles);
				}
			});
			siteAndWebCache.SupportFeaturePresent = value;
		}
		else if (!siteAndWebCache.SupportFeaturePresent.Value)
		{
			ULS.SendTraceTag(3249682u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Forms Service Support Feature '{0}' is not activated on site '{1}'.  Check to see if it needs to be installed / enabled.", featureId, (site != null) ? site.Url : "<null>");
		}
		return siteAndWebCache.SupportFeaturePresent.Value;
	}

	private static void VerifyListPresence(SPSite site, out bool foundFormTemplateLibrary, out bool foundConvertedLibrary)
	{
		SPWeb rootWeb = site.RootWeb;
		foundFormTemplateLibrary = false;
		foundConvertedLibrary = false;
		try
		{
			string text = SPUrlUtility.CombineUrl(rootWeb.Url, "FormServerTemplates");
			SPList list = rootWeb.GetList(text);
			foundFormTemplateLibrary = list != null;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1831958887u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "VerifyListPresence: FTL not found on site:{0} due to expected FileNotFound exception:{1}", site.Url, ex.Message);
		}
		catch (Exception ex2)
		{
			if (UserMessages.IsFatalException(ex2))
			{
				throw;
			}
			ULS.SendTraceTag(1831958888u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "VerifyListPresence: FTL not found on site:{0} due to exception:{1}", site.Url, ex2.Message);
		}
		try
		{
			string text2 = SPUrlUtility.CombineUrl(rootWeb.Url, "IWConvertedForms");
			SPList list = rootWeb.GetList(text2);
			foundConvertedLibrary = list != null;
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(1831958889u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "VerifyListPresence: CTL not found on site:{0} due to expected FileNotFound exception:{1}", site.Url, ex3.Message);
		}
		catch (Exception ex4)
		{
			if (UserMessages.IsFatalException(ex4))
			{
				throw;
			}
			ULS.SendTraceTag(1831958890u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "VerifyListPresence: CTL not found on site:{0} due to exception:{1}", site.Url, ex4.Message);
		}
	}
}

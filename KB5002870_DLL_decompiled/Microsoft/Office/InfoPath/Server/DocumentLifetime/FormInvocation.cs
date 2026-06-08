using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class FormInvocation
{
	internal enum OpenAction
	{
		ErrorMessage,
		RenderInline,
		RedirectToContentStream,
		RenderClientDetection,
		FallbackToBrowserRendering
	}

	internal const string OfficeServerSearchUserAgent = "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 4.1 Robot)";

	private SPFile _xmlFile;

	private SPFile _xsnFile;

	private bool _isUserFormBrowserRenderingAllowed = true;

	internal bool TryFetchMetaInformation(SPSite contextSite, string xmlLocation, string xsnLocation, string saveLocation, InfoPathXmlDocument document, out DocumentMetaInformation documentMetaInformation, out SolutionMetaInformation solutionMetaInformation, out string absoluteSolutionLocation, out InfoPathException error, out bool isClientOnlyCrossServer)
	{
		solutionMetaInformation = null;
		documentMetaInformation = null;
		isClientOnlyCrossServer = false;
		using (RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("FormInvocation", "TryFetchMetaInformation"))
		{
			if (!string.IsNullOrEmpty(xsnLocation) && !string.IsNullOrEmpty(xmlLocation))
			{
				documentMetaInformation = null;
				solutionMetaInformation = null;
				absoluteSolutionLocation = null;
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationBothXsnAndXmlLocation);
				requestMonitoredScope.SetErrorDetails(error);
				return false;
			}
			if (document != null)
			{
				documentMetaInformation = new DocumentMetaInformation(document);
				if (!DocumentPIData.TryParse(document, out var piData))
				{
					documentMetaInformation = null;
					solutionMetaInformation = null;
					absoluteSolutionLocation = null;
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationNoOrBadPI);
					requestMonitoredScope.SetErrorDetails(error);
					return false;
				}
				if (!piData.Validate(xmlLocation, out error))
				{
					documentMetaInformation = null;
					solutionMetaInformation = null;
					absoluteSolutionLocation = null;
					requestMonitoredScope.SetErrorDetails(error);
					return false;
				}
				documentMetaInformation.PIData = piData;
			}
			else if (!string.IsNullOrEmpty(xmlLocation) && !TryCreateDocumentMetaInformation(contextSite, xmlLocation, out documentMetaInformation, out error))
			{
				documentMetaInformation = null;
				solutionMetaInformation = null;
				absoluteSolutionLocation = null;
				requestMonitoredScope.SetErrorDetails(error);
				return false;
			}
			if (document != null || !string.IsNullOrEmpty(xmlLocation))
			{
				if (string.IsNullOrEmpty(xsnLocation))
				{
					documentMetaInformation.PIData.TryGetValue(DocumentPIAttribute.Url, out xsnLocation);
				}
			}
			else if (string.IsNullOrEmpty(xsnLocation))
			{
				documentMetaInformation = null;
				solutionMetaInformation = null;
				absoluteSolutionLocation = null;
				if (string.IsNullOrEmpty(xmlLocation))
				{
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationNoXsnAndNoXml);
				}
				else
				{
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationNoXsn, xmlLocation);
				}
				requestMonitoredScope.SetErrorDetails(error);
				return false;
			}
			if (!string.IsNullOrEmpty(xsnLocation))
			{
				if (!TryCreateSolutionMetaInformationByUrl(contextSite, xsnLocation, out solutionMetaInformation, out absoluteSolutionLocation, out error, out isClientOnlyCrossServer))
				{
					documentMetaInformation = null;
					solutionMetaInformation = null;
					absoluteSolutionLocation = null;
					requestMonitoredScope.SetErrorDetails(error);
					return false;
				}
			}
			else
			{
				string urn = documentMetaInformation.PIData[DocumentPIAttribute.Urn];
				if (!TryCreateSolutionMetaInformationByUrn(contextSite, urn, out solutionMetaInformation, out absoluteSolutionLocation, out error))
				{
					if (documentMetaInformation != null && !string.IsNullOrEmpty(xmlLocation) && !documentMetaInformation.PIData.TryGetValue(DocumentPIAttribute.Url, out xsnLocation))
					{
						isClientOnlyCrossServer = true;
						return true;
					}
					documentMetaInformation = null;
					solutionMetaInformation = null;
					absoluteSolutionLocation = null;
					requestMonitoredScope.SetErrorDetails(error);
					return false;
				}
			}
			if (isClientOnlyCrossServer)
			{
				ULS.SendTraceTag(1831891057u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Attempting to open a form that appears to have the XML stored on a different server than the XSN and the form is most likely client only.");
			}
			if (!string.IsNullOrEmpty(saveLocation))
			{
				string absoluteLocation = string.Empty;
				if (!SiteAndWebCache.TryCreateAbsoluteUrl(contextSite, saveLocation, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation))
				{
					documentMetaInformation = null;
					solutionMetaInformation = null;
					absoluteSolutionLocation = null;
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.SaveAsBadSaveLocation, saveLocation);
					requestMonitoredScope.SetErrorDetails(error);
					return false;
				}
				if (!SiteAndWebCache.VerifyCrossSiteCollection(contextSite, absoluteLocation))
				{
					documentMetaInformation = null;
					solutionMetaInformation = null;
					absoluteSolutionLocation = null;
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossSiteCollectionError, saveLocation);
					requestMonitoredScope.SetErrorDetails(error);
					return false;
				}
			}
		}
		error = null;
		return true;
	}

	private bool TryCreateDocumentMetaInformation(SPSite contextSite, string xmlLocation, out DocumentMetaInformation metaInformation, out InfoPathException error)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool saveDisabled = false;
		metaInformation = null;
		error = null;
		if (!SiteAndWebCache.TryCreateAbsoluteUrl(contextSite, xmlLocation, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out var absoluteXmlLocation))
		{
			metaInformation = null;
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantFindXml, xmlLocation);
			return false;
		}
		if (!SiteAndWebCache.VerifyCrossSiteCollection(contextSite, absoluteXmlLocation))
		{
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossSiteCollectionError, xmlLocation);
			return false;
		}
		SiteAndWebCache.FileRecord fileRecord = null;
		if (_xmlFile == null)
		{
			fileRecord = SiteAndWebCache.Fetch().EnsureFileAndCheckAcl(absoluteXmlLocation, xmlLocation, InfoPathResourceManager.Ids.FormInvocationCantAccessXml, InfoPathResourceManager.Ids.FormInvocationCantFindXml, out error);
			_xmlFile = SiteAndWebCache.GetSPFileFromFileRecord(fileRecord);
		}
		if (_xmlFile == null)
		{
			metaInformation = null;
			return false;
		}
		DateTime timeLastModified = _xmlFile.TimeLastModified;
		InfoPathXmlDocument xmlDocument = new InfoPathXmlDocument();
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				try
				{
					if (fileRecord.IsVersionedFile && fileRecord.FileVersion != null)
					{
						using Stream input = fileRecord.FileVersion.OpenBinaryStream();
						XmlTextReader xmlTextReader = new XmlTextReader(input);
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					else if (_xmlFile != null)
					{
						using Stream input2 = _xmlFile.OpenBinaryStream();
						XmlTextReader xmlTextReader2 = new XmlTextReader(input2);
						xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader2);
					}
				}
				catch (UnauthorizedAccessException)
				{
					bool flag = SiteAndWebCache.DoesUserHavePermissionEx(_xmlFile, SiteAndWebCache.PermissionsType.ServerRendering);
					saveDisabled = true;
					if (!flag)
					{
						throw;
					}
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_001a: Unknown result type (might be due to invalid IL or missing references)
							//IL_0020: Expected O, but got Unknown
							SPSite val2 = new SPSite(_xmlFile.ParentFolder.ParentWeb.Url);
							try
							{
								SPWeb val3 = val2.OpenWeb();
								try
								{
									SPFile file = val3.GetFile(absoluteXmlLocation);
									using Stream input3 = file.OpenBinaryStream();
									XmlTextReader reader = new XmlTextReader(input3)
									{
										DtdProcessing = DtdProcessing.Prohibit
									};
									xmlDocument.Load(reader);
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
			}
			catch (XmlException)
			{
				metaInformation = null;
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationInvalidXml, xmlLocation);
				return false;
			}
			catch (UnauthorizedAccessException ex3)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCFILEREQUESTXMLNOOPENRIGHTS);
				SPUtility.HandleAccessDenied((Exception)ex3);
			}
		}
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCFILEREQUESTXMLHASOPENRIGHTS);
		if (!DocumentPIData.TryParse(xmlDocument, out var piData))
		{
			metaInformation = null;
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationNoOrBadPI);
			return false;
		}
		if (!piData.Validate(xmlLocation, out error))
		{
			metaInformation = null;
			return false;
		}
		metaInformation = new DocumentMetaInformation(xmlDocument);
		metaInformation.AbsoluteDocumentLocation = absoluteXmlLocation;
		metaInformation.LastModifiedDateTime = timeLastModified;
		metaInformation.PIData = piData;
		metaInformation.SaveDisabled = saveDisabled;
		error = null;
		return true;
	}

	internal bool TryCreateSolutionMetaInformationByUrl(SPSite contextSite, string xsnLocation, out SolutionMetaInformation solutionMetaInformation, out string absoluteSolutionLocation, out InfoPathException error, out bool isClientOnlyCrossServer)
	{
		isClientOnlyCrossServer = false;
		if (!Uri.TryCreate(xsnLocation, UriKind.RelativeOrAbsolute, out var _))
		{
			solutionMetaInformation = null;
			absoluteSolutionLocation = null;
			error = new InfoPathLocalizedException(NotifyCantFindXsn(), xsnLocation);
			return false;
		}
		Uri uri = null;
		FormTemplate formTemplate = null;
		FormsService local = FormsService.GetLocal();
		bool isCrossSiteException = false;
		if (xsnLocation.StartsWith("urn:", StringComparison.Ordinal))
		{
			formTemplate = local.FormTemplates.Item(xsnLocation);
			if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantFindUrn);
			}
			if (!formTemplate.WorkflowEnabled)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationUrnNotWorkflowEnabled);
			}
			uri = new Uri(contextSite.Url + "/" + SPUtility.GetLayoutsFolder(contextSite) + "/FormServer.aspx?XsnLocation=" + formTemplate.FormId, UriKind.Absolute);
			solutionMetaInformation = null;
			absoluteSolutionLocation = null;
			absoluteSolutionLocation = uri.AbsoluteUri;
		}
		else
		{
			SiteAndWebCache.TryCreateAbsoluteUrl(contextSite, xsnLocation, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteSolutionLocation);
			if (!SiteAndWebCache.VerifyCrossSiteCollection(contextSite, absoluteSolutionLocation))
			{
				ULS.SendTraceTag(1831891061u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "MetaInformationByUrl:CrossSite check failed for site URL={0} and file URL=: {1}", contextSite.Url, absoluteSolutionLocation);
				isCrossSiteException = true;
			}
			uri = new Uri(absoluteSolutionLocation);
			int num = 0;
			string fileNameFromUriNoEncoding = FilePathUtils.GetFileNameFromUriNoEncoding(uri.AbsoluteUri);
			bool flag = ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose);
			foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)local.FormTemplates)
			{
				num++;
				if (item.WorkflowEnabled || string.Compare(item.OriginalFileName, fileNameFromUriNoEncoding, StringComparison.OrdinalIgnoreCase) != 0)
				{
					continue;
				}
				Uri absoluteUrl = item.GetAbsoluteUrl(contextSite);
				if (Uri.Compare(absoluteUrl, uri, UriComponents.SchemeAndServer | UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) != 0)
				{
					if (flag)
					{
						ULS.SendTraceTag(1831891062u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "MetaInformationByUrl:Found possible match formTemplate {0} for source URL={1}, mismatched template URL= {2}", item.FormId, uri.ToString(), absoluteUrl.ToString());
					}
					continue;
				}
				if (!item.IsActivatedOnSiteCached(contextSite))
				{
					if (flag)
					{
						ULS.SendTraceTag(1831891063u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "MetaInformationByUrl:Found possible match formTemplate {0} for source URL={1}, not activated cached (unCached = {2})", item.FormId, uri.ToString(), item.IsActivatedOnSite(contextSite) ? "true" : "false");
					}
					continue;
				}
				if (item.IsOperational())
				{
					formTemplate = item;
					break;
				}
				ULS.SendTraceTag(1831891064u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "MetaInformationByUrl:Found non-operational formTemplate {0} for URL={1}", item.FormId, uri.ToString());
				break;
			}
			if (flag)
			{
				ULS.SendTraceTag(1831891065u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "MetaInformationByUrl:scanned {0} of {1} formTemplates for URL={2}, fileName= {3}, matching={4}", num, ((SPPersistedObjectCollection<FormTemplate>)(object)local.FormTemplates).Count, uri.ToString(), fileNameFromUriNoEncoding, ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null) ? "NONE" : formTemplate.FormId);
			}
		}
		return DetermineErrorInformation(contextSite, ref isClientOnlyCrossServer, uri, formTemplate, isCrossSiteException, out solutionMetaInformation, out error);
	}

	private bool DetermineErrorInformation(SPSite contextSite, ref bool isClientOnlyCrossServer, Uri absoluteSolutionUri, FormTemplate formTemplate, bool isCrossSiteException, out SolutionMetaInformation solutionMetaInformation, out InfoPathException error)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		error = null;
		if (!isCrossSiteException && (SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
		{
			SPCustomizedPageStatus xsnFileStatus;
			bool result = TryCreateSolutionMetaInformationForAdminDeployment(contextSite, absoluteSolutionUri, formTemplate, out solutionMetaInformation, out error, out xsnFileStatus);
			if (formTemplate.InternallyDeployed)
			{
				return result;
			}
			if ((int)xsnFileStatus == 1)
			{
				return result;
			}
			ULS.SendTraceTag(1831891066u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Opening customized SPD form");
			if (TryCreateSolutionMetaInformationForActivatedSolution(contextSite, absoluteSolutionUri, out solutionMetaInformation, out error, out isClientOnlyCrossServer))
			{
				error = null;
				return true;
			}
		}
		else if (!isCrossSiteException && TryCreateSolutionMetaInformationForActivatedSolution(contextSite, absoluteSolutionUri, out solutionMetaInformation, out error, out isClientOnlyCrossServer))
		{
			error = null;
			return true;
		}
		if (error != null && !DetectInstalledClientVersion(HttpContext.Current))
		{
			string errorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormInvocationCantRenderSolution, InfoPathResourceManager.Conversion.None, InfoPathResourceManager.UICulture.AllowSiteFallback);
			error = new InfoPathFailureNoRetryException(errorMessage);
			solutionMetaInformation = null;
			return false;
		}
		error = null;
		return TryCreateSolutionMetaInformationForNotActivatedSolution(contextSite, absoluteSolutionUri, out solutionMetaInformation, out error, isCrossSiteException, out isClientOnlyCrossServer);
	}

	private bool TryCreateSolutionMetaInformationByUrn(SPSite contextSite, string urn, out SolutionMetaInformation solutionMetaInformation, out string absoluteSolutionLocation, out InfoPathException error)
	{
		FormsService local = FormsService.GetLocal();
		FormTemplate formTemplate = null;
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)local.FormTemplates)
		{
			if (item.FormId == urn && item.IsActivatedOnSiteCached(contextSite))
			{
				formTemplate = item;
				break;
			}
		}
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			solutionMetaInformation = null;
			absoluteSolutionLocation = null;
			error = new InfoPathLocalizedException(NotifyCantFindXsn(), urn);
			return false;
		}
		Uri absoluteUrl = formTemplate.GetAbsoluteUrl(contextSite);
		error = null;
		absoluteSolutionLocation = absoluteUrl.ToString();
		SPCustomizedPageStatus xsnFileStatus;
		return TryCreateSolutionMetaInformationForAdminDeployment(contextSite, absoluteUrl, formTemplate, out solutionMetaInformation, out error, out xsnFileStatus);
	}

	private bool TryCreateSolutionMetaInformationForAdminDeployment(SPSite contextSite, Uri absoluteSolutionUri, FormTemplate formTemplate, out SolutionMetaInformation solutionMetaInformation, out InfoPathException error, out SPCustomizedPageStatus xsnFileStatus)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected I4, but got Unknown
		solutionMetaInformation = null;
		error = null;
		xsnFileStatus = (SPCustomizedPageStatus)1;
		if (!formTemplate.WorkflowEnabled)
		{
			if (!SiteAndWebCache.VerifyCrossSiteCollection(contextSite, absoluteSolutionUri.AbsoluteUri))
			{
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, absoluteSolutionUri.ToString());
				return false;
			}
			if (_xsnFile == null)
			{
				SiteAndWebCache.FileRecord fileRecord = SiteAndWebCache.Fetch().EnsureFileAndCheckAcl(absoluteSolutionUri.AbsoluteUri, absoluteSolutionUri.OriginalString, InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, InfoPathResourceManager.Ids.FormInvocationCantFindXsn, out error);
				_xsnFile = SiteAndWebCache.GetSPFileFromFileRecord(fileRecord);
			}
			if (_xsnFile == null)
			{
				solutionMetaInformation = null;
				return false;
			}
			if (!formTemplate.InternallyDeployed)
			{
				xsnFileStatus = (SPCustomizedPageStatus)(int)GetCustomizedPageStatus(contextSite, _xsnFile);
				if ((int)xsnFileStatus != 1)
				{
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationInvalidXsnFiles, absoluteSolutionUri.AbsoluteUri);
					return false;
				}
			}
		}
		if (!formTemplate.GetLatestVersion().IsOperational)
		{
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationInvalidXsnFiles, absoluteSolutionUri.AbsoluteUri);
			return false;
		}
		SolutionIdentity solutionId = SolutionIdentity.CreateAdminDeployed(formTemplate, formTemplate.GetLatestVersion().Version);
		solutionMetaInformation = SolutionCache.EnsureSolutionMetaInformationInCache(solutionId, null, () => new SolutionMetaInformationAdminDeployed(formTemplate));
		return true;
	}

	private static SPCustomizedPageStatus GetCustomizedPageStatus(SPSite contextSite, SPFile file)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		SPCustomizedPageStatus status = (SPCustomizedPageStatus)0;
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				status = file.CustomizedPageStatus;
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1831891251u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Slow code path for getting SPFile.CustomizedPageStatus for file {0} on site collection:{1}", file.ServerRelativeUrl, contextSite.Url);
				if (!file.CanOpenFile(false))
				{
					throw;
				}
				NonAdminSolution.AccessSiteUnderSystemAccount(contextSite, delegate(SPSite revertedSite)
				{
					//IL_0027: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Unknown result type (might be due to invalid IL or missing references)
					SPWeb val = revertedSite.OpenWeb(file.ServerRelativeUrl, false);
					try
					{
						SPFile file2 = val.GetFile(file.ServerRelativeUrl);
						status = file2.CustomizedPageStatus;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				});
			}
		}
		return status;
	}

	private bool TryCreateSolutionMetaInformationForActivatedSolution(SPSite contextSite, Uri absoluteSolutionUri, out SolutionMetaInformation solutionMetaInformation, out InfoPathException error, out bool isClientOnlyCrossServer)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		solutionMetaInformation = null;
		error = null;
		isClientOnlyCrossServer = false;
		string absoluteUri = absoluteSolutionUri.AbsoluteUri;
		if (_xsnFile == null)
		{
			SiteAndWebCache.FileRecord fileRecord = SiteAndWebCache.Fetch().EnsureFileAndCheckAcl(absoluteUri, absoluteSolutionUri.ToString(), InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, InfoPathResourceManager.Ids.FormInvocationCantFindXsn, out error);
			_xsnFile = SiteAndWebCache.GetSPFileFromFileRecord(fileRecord);
		}
		if (_xsnFile == null)
		{
			try
			{
				Uri uri = new Uri(absoluteUri);
				Uri uri2 = new Uri(contextSite.Url);
				string alternateUrl = UrlUtils.GetAlternateUrl(uri.OriginalString);
				string alternateUrl2 = UrlUtils.GetAlternateUrl(uri2.OriginalString);
				SPSite contextSite2 = new SPSite(alternateUrl);
				SPSite currentSite = new SPSite(alternateUrl2);
				if (!SiteAndWebCache.VerifyCrossSiteCollection(contextSite2, currentSite))
				{
					ULS.SendTraceTag(1831891253u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Possible cross server form invocation detected. Forcing the form (0) to open in the client.", new object[1] { absoluteUri }));
					isClientOnlyCrossServer = true;
					return true;
				}
				ULS.SendTraceTag(1831891254u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "The XSN is null and its not a cross server issue. Most likely a permission issue");
				return false;
			}
			catch (UriFormatException innerException)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationInvalidUri, innerException);
			}
		}
		SolutionIdentity solutionIdentity = SolutionIdentity.CreateIWDeployed(_xsnFile);
		bool delegateHasbeenRun = false;
		solutionMetaInformation = SolutionCache.EnsureSolutionMetaInformationInCache(solutionIdentity, solutionIdentity.FileTag, delegate
		{
			if (!NonAdminSolution.IsActivated(contextSite, _xsnFile))
			{
				return (SolutionMetaInformation)null;
			}
			SolutionMetaInformation solutionMetaInformation2 = new SolutionMetaInformationIwDeployed(_xsnFile);
			CheckIfBrowserRenderingAllowed(solutionMetaInformation2, contextSite);
			delegateHasbeenRun = true;
			return solutionMetaInformation2;
		});
		if (!delegateHasbeenRun)
		{
			CheckIfBrowserRenderingAllowed(solutionMetaInformation, contextSite);
		}
		if (solutionMetaInformation == null)
		{
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationNotActivatedForServer);
			return false;
		}
		error = null;
		return true;
	}

	private void CheckIfBrowserRenderingAllowed(SolutionMetaInformation innerSolutionMetaInformation, SPSite contextSite)
	{
		if (innerSolutionMetaInformation != null && !innerSolutionMetaInformation.IsWorkflow && contextSite != null)
		{
			FormsService local = FormsService.GetLocal();
			SPServiceContext context = SPServiceContext.GetContext(contextSite);
			if (contextSite.SiteSubscription != null)
			{
				_isUserFormBrowserRenderingAllowed = local.IsUserFormBrowserRenderingAllowed(context, contextSite.SiteSubscription);
			}
			else
			{
				_isUserFormBrowserRenderingAllowed = local.AllowUserFormBrowserRendering;
			}
			ULS.SendTraceTag(3249666u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Browser rendering enabled for site {0}: {1}", string.IsNullOrEmpty(contextSite.Url) ? "<unknown>" : contextSite.Url, _isUserFormBrowserRenderingAllowed);
		}
	}

	private bool TryCreateSolutionMetaInformationForNotActivatedSolution(SPSite contextSite, Uri absoluteSolutionUri, out SolutionMetaInformation solutionMetaInformation, out InfoPathException error, bool isCrossSite, out bool isCrossServerClientOnly)
	{
		isCrossServerClientOnly = false;
		solutionMetaInformation = null;
		error = null;
		if (_xsnFile == null)
		{
			SiteAndWebCache.FileRecord fileRecord = SiteAndWebCache.Fetch().EnsureFileAndCheckAcl(absoluteSolutionUri.AbsoluteUri, absoluteSolutionUri.OriginalString, InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, InfoPathResourceManager.Ids.FormInvocationCantFindXsn, out error);
			_xsnFile = SiteAndWebCache.GetSPFileFromFileRecord(fileRecord);
		}
		if (_xsnFile == null)
		{
			if (isCrossSite)
			{
				isCrossServerClientOnly = true;
				return true;
			}
			ULS.SendTraceTag(1831891257u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "The XSN is null after attempting to get it from SiteAndWebCache");
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsnPossiblePermissionIssue);
			return false;
		}
		SolutionIdentity solutionId = SolutionIdentity.CreateNonActivated(_xsnFile);
		try
		{
			if (isCrossSite)
			{
				solutionMetaInformation = new SolutionMetaInformation(_xsnFile, solutionId);
			}
			else
			{
				solutionMetaInformation = SolutionCache.EnsureSolutionMetaInformationInCache(solutionId, NonAdminSolution.GetFileTag(_xsnFile), () => new SolutionMetaInformation(_xsnFile, solutionId));
			}
		}
		catch (CabinetException)
		{
			solutionMetaInformation = null;
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationInvalidXsnFiles, absoluteSolutionUri.AbsoluteUri);
			return false;
		}
		error = null;
		return true;
	}

	internal OpenAction DetectOpenAction(HttpContext context, FormServerPageQueryParameters queryParameters, SolutionMetaInformation solutionMetaInformation, out InfoPathException error)
	{
		error = null;
		if (IsExemptUserAgent(context.Request.UserAgent))
		{
			return GetAction(context, out error, queryParameters, ignoreOpenInSettingAndFallbackToPreferClientPath: true);
		}
		bool flag = queryParameters.OpenInFromDefaultItemOpen == OpenIn.Browser && solutionMetaInformation.DeploymentModel == SolutionDeploymentModel.None;
		if (((queryParameters.OpenIn == OpenIn.Browser && !flag) || solutionMetaInformation.GloballyAvailable || context.Request.RequestType != "GET") && solutionMetaInformation.DeploymentModel == SolutionDeploymentModel.None)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(1831891297u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Reporting Cannot Render in Browser for:Xsn Url={0}, SolutionInfo.Name= {1}, DeploymentMode={2}. Parameters: OpenIn={3}, RequestType={4}, OpenInFromDefaultItemOpen={5}, RequestUrl={6}", (_xsnFile == null) ? "NULL" : _xsnFile.ServerRelativeUrl, solutionMetaInformation.Name, solutionMetaInformation.DeploymentModel, FormServerPageQueryParameters.OpenInAsString(queryParameters.OpenIn), context.Request.RequestType, FormServerPageQueryParameters.OpenInAsString(queryParameters.OpenInFromDefaultItemOpen), context.Request.RawUrl);
			}
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantRenderSolutionInBrowser);
			return OpenAction.ErrorMessage;
		}
		return GetAction(context, out error, queryParameters, flag);
	}

	internal OpenAction GetAction(HttpContext context, out InfoPathException error, FormServerPageQueryParameters queryParameters, bool ignoreOpenInSettingAndFallbackToPreferClientPath)
	{
		bool flag = DetectInstalledClientVersion(context);
		error = null;
		ULS.SendTraceTag(3249667u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "ClientInstalled:{0}, OpenIn:{1}, OpenInFromDefaultItemOpen:{2}, ignoreOpenInSettingAndFallbackToPreferClientPath:{3}", queryParameters.ClientInstalled, FormServerPageQueryParameters.OpenInAsString(queryParameters.OpenIn), FormServerPageQueryParameters.OpenInAsString(queryParameters.OpenInFromDefaultItemOpen), ignoreOpenInSettingAndFallbackToPreferClientPath);
		if (flag)
		{
			if (ignoreOpenInSettingAndFallbackToPreferClientPath || queryParameters.OpenIn == OpenIn.PreferClient || queryParameters.OpenIn == OpenIn.Client)
			{
				return DetermineClientRedirection(ref error, queryParameters);
			}
			if (queryParameters.OpenIn == OpenIn.Browser)
			{
				if (_isUserFormBrowserRenderingAllowed)
				{
					return CheckPermissionAndGetOpenAction(OpenAction.RenderInline, queryParameters, out error);
				}
				return DetermineClientRedirection(ref error, queryParameters);
			}
		}
		else
		{
			if (ignoreOpenInSettingAndFallbackToPreferClientPath)
			{
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationClientNotInstalledMessage);
			}
			if (queryParameters.OpenIn == OpenIn.PreferClient || queryParameters.OpenIn == OpenIn.Browser)
			{
				if (_isUserFormBrowserRenderingAllowed)
				{
					ULS.SendTraceTag(3249668u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Client not installed");
					return CheckPermissionAndGetOpenAction(OpenAction.RenderInline, queryParameters, out error);
				}
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorRenderingNotAllowed);
			}
			else if (queryParameters.OpenIn == OpenIn.Client)
			{
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationClientNotInstalledMessage);
			}
		}
		if (error == null)
		{
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationUnableToOpenWithQueryParametersMessage);
		}
		return OpenAction.ErrorMessage;
	}

	private OpenAction DetermineClientRedirection(ref InfoPathException error, FormServerPageQueryParameters queryParameters)
	{
		if (!string.IsNullOrEmpty(queryParameters.Source))
		{
			return CheckPermissionAndGetOpenAction(OpenAction.RenderClientDetection, queryParameters, out error);
		}
		return CheckPermissionAndGetOpenAction(OpenAction.RedirectToContentStream, queryParameters, out error);
	}

	internal OpenAction CheckPermissionAndGetOpenAction(OpenAction action, FormServerPageQueryParameters queryParameters, out InfoPathException error)
	{
		error = null;
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			if (!string.IsNullOrEmpty(queryParameters.Source))
			{
				Uri result = null;
				if (!Uri.TryCreate(queryParameters.Source, UriKind.RelativeOrAbsolute, out result))
				{
					queryParameters.Source = HttpContext.Current.Request.Url.AbsolutePath;
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationSourceInvalidUri);
					return OpenAction.ErrorMessage;
				}
			}
			if (queryParameters.OpenIn == OpenIn.PreferClient)
			{
				bool flag = SiteAndWebCache.DoesUserHavePermissionEx(_xsnFile, SiteAndWebCache.PermissionsType.ServerRendering);
				bool flag2 = SiteAndWebCache.DoesUserHavePermissionEx(_xmlFile, SiteAndWebCache.PermissionsType.ServerRendering);
				if ((flag && flag2) || action == OpenAction.RenderClientDetection)
				{
					if (SiteAndWebCache.DoesUserHavePermissionEx(_xmlFile, SiteAndWebCache.PermissionsType.GetStream) && SiteAndWebCache.DoesUserHavePermissionEx(_xsnFile, SiteAndWebCache.PermissionsType.GetStream))
					{
						ULS.SendTraceTag(3249669u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Opening as {0} ({1}, {2}).", action, (_xsnFile == null) ? "''" : _xsnFile.Url, (_xmlFile == null) ? "''" : _xmlFile.Url);
						return action;
					}
					ULS.SendTraceTag(3249670u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Attempted to open in the client, but the current user does not have the correct permissions to the file streams ({0}, {1}).  Opening in the browser.", (_xsnFile == null) ? "''" : _xsnFile.Url, (_xmlFile == null) ? "''" : _xmlFile.Url);
					return OpenAction.RenderInline;
				}
			}
			try
			{
				if (queryParameters.OpenIn == OpenIn.Client || action == OpenAction.RenderClientDetection)
				{
					bool flag = SiteAndWebCache.DoesUserHavePermissionEx(_xsnFile, SiteAndWebCache.PermissionsType.GetStream);
					bool flag2 = SiteAndWebCache.DoesUserHavePermissionEx(_xmlFile, SiteAndWebCache.PermissionsType.GetStream);
					if (!flag || !flag2)
					{
						ULS.SendTraceTag(1831891298u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Attempting to open form in client but user had view only permissions ({0}, {1}).", (_xsnFile == null) ? "''" : _xsnFile.Url, (_xmlFile == null) ? "''" : _xmlFile.Url);
						InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCFILEREQUESTXMLNOOPENRIGHTS);
						SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
					}
				}
			}
			catch (InfoPathException ex)
			{
				error = ex;
				return OpenAction.ErrorMessage;
			}
			ULS.SendTraceTag(3249671u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Opening as {0} ({1}, {2}).", action, (_xsnFile == null) ? "''" : _xsnFile.Url, (_xmlFile == null) ? "''" : _xmlFile.Url);
			return action;
		}
	}

	internal static bool IsExemptUserAgent(string userAgent)
	{
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(3249672u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Unable to find FormsService object.");
			return false;
		}
		if (string.IsNullOrEmpty(userAgent))
		{
			return false;
		}
		SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
		SPServiceContext context = SPServiceContext.GetContext(val);
		IEnumerator<ExemptUserAgent> enumerator = null;
		if (SiteSubscriptionUtils.HasFormServerConfigDelegated(val.SiteSubscription))
		{
			enumerator = SiteSubscriptionUtils.GetExemptUserAgents(context).GetEnumerator();
		}
		if (enumerator == null)
		{
			enumerator = ((SPPersistedObjectCollection<ExemptUserAgent>)(object)formsService.ExemptUserAgents).GetEnumerator();
		}
		while (enumerator.MoveNext())
		{
			if (userAgent.IndexOf(((SPPersistedObject)enumerator.Current).DisplayName, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				ULS.SendTraceTag(3249673u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "User agent is exempt: {0}", ((SPPersistedObject)enumerator.Current).DisplayName);
				return true;
			}
		}
		return false;
	}

	internal static bool DetectInstalledClientVersion(HttpContext context)
	{
		string userAgent = context.Request.UserAgent;
		if (userAgent != null && userAgent.Contains("InfoPath"))
		{
			ULS.SendTraceTag(3249674u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "User agent demonstrates that InfoPath is installed.");
			return true;
		}
		Browser browser = Browser.DetectBrowser(context, 0);
		ULS.SendTraceTag(3249675u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Browser - Type: {0}  RootType: {1}  Name: {2}  RenderType:{3}  ClientSideId:{4}", browser.Type, browser.RootBrowserType, browser.Name, browser.RenderType, browser.ClientSideId);
		if (browser.Type == BrowserType.IE)
		{
			FormServerPageQueryParameters formServerPageQueryParameters = new FormServerPageQueryParameters(context.Request);
			return formServerPageQueryParameters.ClientInstalled;
		}
		return false;
	}

	internal OpenAction DetectOpenActionForFallbackToBrowserRendering(HttpContext context, FormServerPageQueryParameters queryParameters, SolutionMetaInformation solutionMetaInformation, out InfoPathException error)
	{
		error = null;
		if (solutionMetaInformation.DeploymentModel == SolutionDeploymentModel.None && !DetectInstalledClientVersion(context))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCERRORRICHONLYCANNOTOPENINCLIENT);
			error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantRenderSolution);
			return OpenAction.ErrorMessage;
		}
		return GetAction(context, out error, queryParameters, ignoreOpenInSettingAndFallbackToPreferClientPath: false);
	}

	internal static InfoPathResourceManager.Ids NotifyCantFindXsn()
	{
		return InfoPathResourceManager.Ids.FormInvocationCantFindXsn;
	}

	internal static string CreateOpenNewFormUrl(Document document)
	{
		string text = document.WebUrl;
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		if (!Uri.TryCreate(text, UriKind.Absolute, out var result))
		{
			return null;
		}
		string urlToNavigateOnClose = document.HostInformation.UrlToNavigateOnClose;
		bool flag = string.IsNullOrEmpty(urlToNavigateOnClose);
		string relativeUri;
		if (document.Solution.Information.IsListItemForm)
		{
			IListItemDataProvider listItemDataProvider = document.Solution.DataAdapters.MainQueryAdapter as IListItemDataProvider;
			relativeUri = SPUtility.ContextLayoutsFolder + "/ListForm.aspx?PageType=8&ListId=" + listItemDataProvider.UrlEncodedListId(document) + (flag ? "" : "&Source=") + (flag ? "" : urlToNavigateOnClose);
		}
		else
		{
			string absoluteSolutionLocation = document.HostInformation.AbsoluteSolutionLocation;
			string text2 = null;
			if (!string.IsNullOrEmpty(document.SaveLocation))
			{
				text2 = document.SaveLocation;
			}
			else if (!string.IsNullOrEmpty(document.XmlLocation))
			{
				text2 = FilePathUtils.GetFolderFromUri(document.XmlLocation);
			}
			bool flag2 = string.IsNullOrEmpty(text2);
			relativeUri = SPUtility.ContextLayoutsFolder + "/FormServer.aspx?XsnLocation=" + absoluteSolutionLocation + (flag ? "" : "&Source=") + (flag ? "" : urlToNavigateOnClose) + (flag2 ? "" : "&SaveLocation=") + (flag2 ? "" : text2) + "&OpenIn=Browser";
		}
		if (!Uri.TryCreate(result, relativeUri, out var result2))
		{
			return null;
		}
		return result2.AbsoluteUri;
	}

	internal static void GetListFromLocation(string location, out string absoluteLocation, out SPFile file, out SPFolder folder, out SPList list)
	{
		absoluteLocation = string.Empty;
		folder = null;
		list = null;
		file = null;
		if (!string.IsNullOrEmpty(location) && location.Trim().Length != 0)
		{
			SPWeb sPWebFromLocation = GetSPWebFromLocation(location, out absoluteLocation);
			if (sPWebFromLocation == null)
			{
				throw new FileNotFoundException();
			}
			string location2;
			NameValueCollection parameters;
			object obj = ((!FormServerPageQueryParameters.TryParseAndSplitUrl(absoluteLocation, out location2, out parameters)) ? sPWebFromLocation.GetFileOrFolderObject(absoluteLocation) : sPWebFromLocation.GetFileOrFolderObject(location2));
			file = (SPFile)((obj is SPFile) ? obj : null);
			folder = (SPFolder)((obj is SPFolder) ? obj : null);
			if (file != null)
			{
				folder = file.ParentFolder;
			}
			if (folder != null && folder.ContainingDocumentLibrary != Guid.Empty)
			{
				list = sPWebFromLocation.Lists[folder.ContainingDocumentLibrary];
				return;
			}
			if (!string.IsNullOrEmpty(absoluteLocation) && folder != null)
			{
				list = sPWebFromLocation.Lists[folder.ParentListId];
				return;
			}
			ULS.SendTraceTag(3249676u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Cannot find list at {0}", location);
		}
	}

	internal static SPWeb GetSPWebFromLocation(string location, out string absoluteLocation)
	{
		absoluteLocation = string.Empty;
		try
		{
			SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
			using (new GlobalStorageSingleContext())
			{
				SiteAndWebCache.TryCreateAbsoluteUrl(site, location, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation);
				return SiteAndWebCache.Fetch().EnsureWeb(absoluteLocation);
			}
		}
		catch (InfoPathLocalizedException)
		{
			ULS.SendTraceTag(1831891304u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormInvocation: Could not find list {0}", location);
			return null;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1831891305u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormInvocation: Could not find list {0}", location);
			return null;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1831891306u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormInvocation: Could not find list {0}", location);
			return null;
		}
	}
}

using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Services;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.ApplicationPages;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server;

[WebService(Namespace = "http://schemas.microsoft.com/office/infopath/2007/formsServices", Description = "Forms Service")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class FormsServicesWebService : WebService
{
	public enum UserSolutionActivationStatus
	{
		ActivationAllowed,
		ActivationDenied,
		UserCodeServiceNotAvailable,
		ServiceQuotaExceeded,
		InsufficientUserPermissions
	}

	[WebMethod]
	public ConverterMessageCollection BrowserEnableUserFormTemplate(string formTemplateLocation)
	{
		//IL_00e6: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		formTemplateLocation = UrlConverter.ConvertUrlHostPartToAscii(formTemplateLocation, returnUrlOnFailure: true);
		ULS.SendTraceTag(1832018289u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Start:BrowserEnableUserFormTemplate({0}), request url={1}", formTemplateLocation, HttpContext.Current.Request.Url);
		ConverterMessageCollection converterMessageCollection = new ConverterMessageCollection();
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("FormServices", "BrowserEnableUserFormTemplate");
		using (new GlobalStorageSingleContext())
		{
			try
			{
				SPSite val = new SPSite(SPWeb.OriginalBaseUrl(HttpContext.Current.Request));
				try
				{
					SPSite val2 = new SPSite(formTemplateLocation);
					try
					{
						if (val.ID != val2.ID)
						{
							ULS.SendTraceTag(1832018290u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Site mismatch in BrowserEnableUserFormTemplate({0}), request url={1}", formTemplateLocation, HttpContext.Current.Request.Url);
							throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorLocationOutsideSite);
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				catch (SPException ex)
				{
					SPException errorDetails = ex;
					requestMonitoredScope.SetErrorDetails((Exception)(object)errorDetails);
					ULS.ShipAssertTag(1832018291u, ULSCat.msoulscat_formservices_deployment, false, "WSS exception BrowserEnableUserFormTemplate({0})", formTemplateLocation);
					ULS.SendTraceTag(1832018292u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Rethrowing WSS exception as InfoPathLocalizedException  in BrowserEnableUserFormTemplate({0})", formTemplateLocation);
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorLocationOutsideSite);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				SPSite val3 = new SPSite(formTemplateLocation);
				ConverterMessageCollection converterMessageCollection2;
				try
				{
					SPWeb val4 = val3.OpenWeb();
					try
					{
						SPFile file = val4.GetFile(formTemplateLocation);
						FormsService local = FormsService.GetLocal();
						converterMessageCollection2 = local.BrowserEnableUserFormTemplate(file);
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
				foreach (ConverterMessage item in converterMessageCollection2)
				{
					if (item.Type == ConverterMessage.MessageType.Error)
					{
						converterMessageCollection.Add(item);
					}
				}
			}
			catch (Exception errorDetails2)
			{
				requestMonitoredScope.SetErrorDetails(errorDetails2);
				throw;
			}
			ULS.SendTraceTag(1832018293u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Finish:BrowserEnableUserFormTemplate({0}), request url={1}", formTemplateLocation, HttpContext.Current.Request.Url);
			return converterMessageCollection;
		}
	}

	[WebMethod]
	public DesignCheckerInformation DesignCheckFormTemplate(int lcid, string base64FormTemplate, string applicationId)
	{
		SPWeb val = null;
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("FormServices", "DesignCheckFormTemplate");
		try
		{
			using (new GlobalStorageSingleContext())
			{
				ValidateRequredParamenter(base64FormTemplate);
				SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
				val = siteAndWebCache.EnsureRequestWeb();
				CultureUtils.SetCultureForWebServiceRequest(val, lcid);
				VerifyActivationPermissions(val);
				ConverterLog converterLog;
				using (TemporaryFolder temporaryFolder = TemporaryFolder.CreateUnderProcessAccount())
				{
					string sourceName = Path.Combine(temporaryFolder.Location, "solution.xsn");
					SecurityContext.RunAsProcess(delegate
					{
						using FileStream output = new FileStream(sourceName, FileMode.Create);
						using Stream input = new Base64Stream(base64FormTemplate);
						StreamUtils.CopyBinaryStream(input, output);
					});
					ConversionContext conversionContext = ConversionContext.DesignCheckerVerificationContext();
					InstalledSolutions.VerifySolution(sourceName, conversionContext, out converterLog, out var _);
				}
				return new DesignCheckerInformation(converterLog, applicationId, CultureInfo.CurrentUICulture.LCID);
			}
		}
		catch (Exception errorDetails)
		{
			requestMonitoredScope.SetErrorDetails(errorDetails);
			throw;
		}
		finally
		{
			if (val != null)
			{
				SiteAndWebCache.Clear();
			}
		}
	}

	private static void ValidateRequredParamenter(string parameter)
	{
		if (string.IsNullOrEmpty(parameter))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
	}

	private static void VerifyActivationPermissions(SPWeb web)
	{
		if (web.CurrentUser == null)
		{
			ULS.SendTraceTag(1832018294u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "web.CurrentUser is null.");
			AdminPageBase.Send401(HttpContext.Current.Response);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.VerificationErrorNotEnoughRights);
		}
		NonAdminSolution.EnsureCurrentUserActivationPermission(web, null, InfoPathResourceManager.Ids.VerificationErrorNotEnoughRights);
	}

	private static void VerifyListFormActivationPermissions(SPWeb web, SPList list)
	{
		if (web.CurrentUser == null)
		{
			ULS.SendTraceTag(1832018295u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "web.CurrentUser is null.");
			AdminPageBase.Send401(HttpContext.Current.Response);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.SetListFormErrorNotEnoughRights);
		}
		NonAdminSolution.VerifyPermissionsForListFormOperation(web, list, InfoPathResourceManager.Ids.SetListFormErrorNotEnoughRights);
	}

	[WebMethod]
	public DesignCheckerInformation SetFormsForListItem(int lcid, string base64FormTemplate, string applicationId, string listGuid, string contentTypeId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("FormServices", "SetFormsForListItem");
		using (new GlobalStorageSingleContext())
		{
			try
			{
				ValidateRequredParamenter(base64FormTemplate);
				ValidateRequredParamenter(listGuid);
				ValidateRequredParamenter(contentTypeId);
				Guid guid = new Guid(listGuid);
				SPContentTypeId val = default(SPContentTypeId);
				((SPContentTypeId)(ref val))._002Ector(contentTypeId);
				SPSite val2 = new SPSite(SPWeb.OriginalBaseUrl(HttpContext.Current.Request));
				try
				{
					SPWeb val3 = val2.OpenWeb();
					try
					{
						CultureUtils.SetCultureForWebServiceRequest(val3, lcid);
						SPList val4 = val3.Lists[guid];
						SPContentType contentType = val4.ContentTypes[val];
						VerifyListFormActivationPermissions(val3, val4);
						byte[] cabinetBytes = Convert.FromBase64String(base64FormTemplate);
						ConverterLog converterLog = ListItemSolution.SetFormForContentType(val2, val4, contentType, cabinetBytes);
						return new DesignCheckerInformation(converterLog, applicationId, CultureInfo.CurrentUICulture.LCID);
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
			}
			catch (Exception errorDetails)
			{
				requestMonitoredScope.SetErrorDetails(errorDetails);
				throw;
			}
		}
	}

	[WebMethod]
	public string GetListFormLocation(int lcid, string listGuid, string contentTypeId, bool checkDesignPermissions, bool checkCustomFormEnabled)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		using (RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("FormServices", "GetListFormLocation"))
		{
			using (new GlobalStorageSingleContext())
			{
				try
				{
					ValidateRequredParamenter(listGuid);
					ValidateRequredParamenter(contentTypeId);
					Guid guid = new Guid(listGuid);
					SPContentTypeId val = default(SPContentTypeId);
					((SPContentTypeId)(ref val))._002Ector(contentTypeId);
					SPSite val2 = new SPSite(SPWeb.OriginalBaseUrl(HttpContext.Current.Request));
					try
					{
						SPWeb val3 = val2.OpenWeb();
						try
						{
							CultureUtils.SetCultureForWebServiceRequest(val3, lcid);
							SPList val4 = val3.Lists[guid];
							SPContentType val5 = val4.ContentTypes[val];
							if (checkDesignPermissions)
							{
								try
								{
									VerifyListFormActivationPermissions(val3, val4);
								}
								catch (InfoPathLocalizedException)
								{
									AdminPageBase.Send401(HttpContext.Current.Response);
									throw;
								}
							}
							else if (!((SPSecurableObject)val4).DoesUserHavePermissions((SPBasePermissions)32))
							{
								AdminPageBase.Send401(HttpContext.Current.Response);
								return string.Empty;
							}
							if (checkCustomFormEnabled && !ListItemSolution.DetectIfListInfoPathEnabled(val4, val5.Id))
							{
								return string.Empty;
							}
							string text2 = ListItemSolution.SolutionName(val4, val5.Id);
							if (!string.IsNullOrEmpty(text2))
							{
								text = ListItemSolution.SoutionFileUrl(val5, text2);
								SPFile file = val3.GetFile(text);
								if (!file.Exists)
								{
									text = null;
								}
							}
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
				}
				catch (Exception errorDetails)
				{
					requestMonitoredScope.SetErrorDetails(errorDetails);
					throw;
				}
			}
		}
		return text;
	}

	[WebMethod]
	public SoapXmlElement SetSchemaChangesForList(int lcid, string listGuid, string contentTypeId, SoapXmlElement newFields, SoapXmlElement updateFields, SoapXmlElement deleteFields)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		string newFields2 = SoapXml.SoapXmlElement2String(newFields);
		string updateFields2 = SoapXml.SoapXmlElement2String(updateFields);
		string deleteFields2 = SoapXml.SoapXmlElement2String(deleteFields);
		string text = string.Empty;
		Guid guid = new Guid(listGuid);
		using (RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("FormServices", "SetSchemaChangesForList"))
		{
			using (new GlobalStorageSingleContext())
			{
				try
				{
					SPSite val = new SPSite(SPWeb.OriginalBaseUrl(HttpContext.Current.Request));
					try
					{
						SPWeb val2 = val.OpenWeb();
						try
						{
							CultureUtils.SetCultureForWebServiceRequest(val2, lcid);
							SPList list = val2.Lists[guid];
							SPContentTypeId contentTypeId2 = default(SPContentTypeId);
							((SPContentTypeId)(ref contentTypeId2))._002Ector(contentTypeId);
							try
							{
								VerifyListFormActivationPermissions(val2, list);
							}
							catch (InfoPathLocalizedException)
							{
								AdminPageBase.Send401(HttpContext.Current.Response);
								throw;
							}
							text = ListItemSolution.PerformListSchemaChanges(list, contentTypeId2, newFields2, updateFields2, deleteFields2);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception errorDetails)
				{
					requestMonitoredScope.SetErrorDetails(errorDetails);
					throw;
				}
			}
		}
		return SoapXml.String2SoapXmlElement(text);
	}

	[WebMethod]
	public UserSolutionActivationStatus GetUserCodeDeploymentDependencies(string siteCollectionLocation)
	{
		//IL_009e: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		UserSolutionActivationStatus result = UserSolutionActivationStatus.ActivationDenied;
		ULS.SendTraceTag(1832018298u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "GetUserCodeDeploymentDependencies for site {0}, request url={1}", siteCollectionLocation, HttpContext.Current.Request.Url);
		using (RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("FormServices", "GetUserCodeDeploymentDependencies"))
		{
			using (new GlobalStorageSingleContext())
			{
				try
				{
					SPSite val = new SPSite(siteCollectionLocation);
					try
					{
						SPWeb val2 = val.OpenWeb();
						try
						{
							result = ((!val.UserCodeEnabled) ? (PartialTrustExecutorHelper.UserCodeServiceRunning() ? UserSolutionActivationStatus.ServiceQuotaExceeded : UserSolutionActivationStatus.UserCodeServiceNotAvailable) : ((!NonAdminSolution.UserHasPTCActivationPermission(val2)) ? UserSolutionActivationStatus.InsufficientUserPermissions : UserSolutionActivationStatus.ActivationAllowed));
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (SPException ex)
				{
					SPException errorDetails = ex;
					requestMonitoredScope.SetErrorDetails((Exception)(object)errorDetails);
					ULS.ShipAssertTag(1832018480u, ULSCat.msoulscat_formservices_deployment, false, "WSS exception GetUserCodeDeploymentDependencies({0})", siteCollectionLocation);
					ULS.SendTraceTag(1832018481u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Rethrowing WSS exception as InfoPathLocalizedException  in GetUserCodeDeploymentDependencies({0})", siteCollectionLocation);
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorLocationOutsideSite);
				}
				catch (Exception errorDetails2)
				{
					requestMonitoredScope.SetErrorDetails(errorDetails2);
					throw;
				}
			}
		}
		return result;
	}
}

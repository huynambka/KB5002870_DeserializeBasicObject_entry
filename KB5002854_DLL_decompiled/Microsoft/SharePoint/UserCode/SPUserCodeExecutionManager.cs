using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Authentication;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUserCodeExecutionManager
{
	private class SPUserCodeSerializationBinder : SerializationBinder
	{
		public override Type BindToType(string assemblyName, string typeName)
		{
			if (typeName == typeof(EventResults).FullName)
			{
				return typeof(EventResults);
			}
			if (typeName == typeof(SPEventReceiverStatus).FullName)
			{
				return typeof(SPEventReceiverStatus);
			}
			if (typeName == typeof(SPUserCodeWebPartImportResponse).FullName)
			{
				return typeof(SPUserCodeWebPartImportResponse);
			}
			if (typeName == typeof(SPUserCodeWebPartHttpResponse).FullName)
			{
				return typeof(SPUserCodeWebPartHttpResponse);
			}
			if (typeName == typeof(SPUserCodeWebPartRenderInDesignerResponse).FullName)
			{
				return typeof(SPUserCodeWebPartRenderInDesignerResponse);
			}
			if (typeName == typeof(SPUserCodeWebPartSerializePropertiesResponse).FullName)
			{
				return typeof(SPUserCodeWebPartSerializePropertiesResponse);
			}
			if (typeName == typeof(UpdatePropertiesWebPartDataSet).FullName)
			{
				return typeof(UpdatePropertiesWebPartDataSet);
			}
			if (typeName == typeof(SPEditorChromeEditorPartSettings).FullName)
			{
				return typeof(SPEditorChromeEditorPartSettings);
			}
			if (typeName == typeof(WebPartChromeDataSet).FullName)
			{
				return typeof(WebPartChromeDataSet);
			}
			if (typeName == typeof(WebPartVerbData).FullName)
			{
				return typeof(WebPartVerbData);
			}
			string typeName2 = typeName + "," + assemblyName;
			Type type = Type.GetType(typeName2);
			if (SPUtility.IsAllowedType("AllowedSandboxType", type))
			{
				return type;
			}
			SPUserCodeTracing.SendTraceTag(539613347u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Invalid type: type={0}; assembly={1} in SPUserCodeSerializationBinder. Visit https://go.microsoft.com/fwlink/?LinkId=2196531 for more information and to learn how to resolve this error. Notice: Sandboxed Solutions are deprecated in Sharepoint 2019", typeName, assemblyName);
			throw new ArgumentException("Type was not resolvable");
		}
	}

	private static readonly SPUserCodeExecutionManager ExecutionManager;

	private static readonly TcpChannel Channel;

	public static SPUserCodeExecutionManager Current => ExecutionManager;

	private SPUserCodeExecutionManager()
	{
	}

	static SPUserCodeExecutionManager()
	{
		ExecutionManager = new SPUserCodeExecutionManager();
		BinaryServerFormatterSinkProvider serverSinkProvider = new BinaryServerFormatterSinkProvider
		{
			TypeFilterLevel = TypeFilterLevel.Full
		};
		IDictionary dictionary = new Hashtable
		{
			[(object)"secure"] = "true",
			[(object)"protectionLevel"] = "none",
			[(object)"impersonate"] = "false"
		};
		if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SPUserCodeExecutionManagerNamedTCPChannel) && SPUtility.IsCurrentProcessUserCodeProxy())
		{
			ULS.SendTraceTag(19207821u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Current process is the proxy process. Therefore will specify channel name and priority for the TCP channel to remote to the host.");
			string text = (string)(dictionary["name"] = Guid.NewGuid().ToString());
			dictionary["priority"] = "25";
			ULS.SendTraceTag(19207822u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Channle name of {0} and channel priority of {1} used for the TCP channel created in the proxy process.", text, "25");
		}
		Channel = new TcpChannel(dictionary, null, serverSinkProvider);
		ChannelServices.RegisterChannel(Channel, ensureSecurity: false);
	}

	public object Execute(Type userCodeWrapperType, SPSite site, SPUserCodeExecutionContext executionContext)
	{
		Verify.ArgumentNotNullTag(1717908536u, ULSCat.msoulscat_WSS_UserCode, userCodeWrapperType, "userCodeWrapperType");
		Verify.ArgumentNotNullTag(1717908578u, ULSCat.msoulscat_WSS_UserCode, site, "site");
		ThrowIfExecutionIsBlocked(null);
		object result = null;
		using SPUserCodeReliabilityMonitor sPUserCodeReliabilityMonitor = new SPUserCodeReliabilityMonitor("SPUCExecutionManager.ExecuteRequest", TaggingUtilities.ReserveTag(17929437u), TaggingUtilities.ReserveTag(17929438u), TaggingUtilities.ReserveTag(17929439u), executionContext?.SiteSubscriptionId ?? Guid.Empty);
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6898632u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeExecutionManager.Execute"))
		{
			Guid iD = site.ID;
			SPUserCodeTracing.SendTraceTag(1698261045u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Executing UserCode request with WrapperType: {0}; SiteId:{1}; SolutionId:{2}; SiteSubscriptionId:{3}", userCodeWrapperType.FullName, iD, executionContext.SolutionId, executionContext.SiteSubscriptionId);
			EnsureExecutionContextData(site, executionContext);
			SPUserCodeAssemblyGroupId sPUserCodeAssemblyGroupId = SPUserCodeLightweightSolutionAssemblyGroupProvider.GetSPUserCodeAssemblyGroupId(executionContext.SolutionId, executionContext.SolutionHash);
			ReadOnlyCollection<SPUserCodeServiceInstance> availableServiceInstances = SPUserCodeServiceMap.Current.GetAvailableServiceInstances();
			SPUserCodeActivationSiteInfo sPUserCodeActivationSiteInfo = SPUserCodeLoadBalancer.Current.GetActivationSite(sPUserCodeAssemblyGroupId, iD, availableServiceInstances);
			SPUserCodeActivationSiteInfo sPUserCodeActivationSiteInfo2 = null;
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.LoadBalanceToLocalSPUserCodeServiceInstance))
			{
				try
				{
					ULS.SendTraceTag(9209618u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "LoadBalanceToLocalSPUserCodeServiceInstance is flighted.");
					if (SPGlobal.GetIsSPO(defaultValue: false) && !SPUserCodeService.Local.UseLocalServerOnly)
					{
						SPUserCodeServiceInstance sPUserCodeServiceInstance = SPUserCodeServiceMap.Current.TryGetLocalUserCodeServiceInstance();
						if (null != sPUserCodeServiceInstance)
						{
							if (sPUserCodeActivationSiteInfo != null)
							{
								if (!sPUserCodeActivationSiteInfo.ServiceInstance.Id.Equals(sPUserCodeServiceInstance.Id))
								{
									sPUserCodeActivationSiteInfo2 = sPUserCodeActivationSiteInfo;
									sPUserCodeActivationSiteInfo = new SPUserCodeActivationSiteInfo(sPUserCodeServiceInstance, sPUserCodeAssemblyGroupId.ToString());
								}
							}
							else
							{
								sPUserCodeActivationSiteInfo = new SPUserCodeActivationSiteInfo(sPUserCodeServiceInstance, sPUserCodeAssemblyGroupId.ToString());
							}
						}
					}
				}
				catch (Exception ex)
				{
					sPUserCodeActivationSiteInfo2 = null;
					ULS.SendTraceTag(9209619u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "The LoadBalanceToLocalSPUserCodeServiceInstance flighted code failed. Exception will be ignored and operation will continue. Exception was: {0}", ex.ToString());
				}
			}
			if (sPUserCodeActivationSiteInfo == null)
			{
				sPUserCodeReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17929440u), "Unexpected failure. Unable to execute user code request. No user code service instances found to execute request.");
				throw SPUserCodeTracing.TraceExceptionTag(1717908579u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeNoAvailableServersFoundException(SPResource.GetString("NoUserCodeServerException")), null);
			}
			int count = availableServiceInstances.Count;
			try
			{
				result = Execute(userCodeWrapperType, site, executionContext, sPUserCodeActivationSiteInfo, isRetry: false, sPUserCodeReliabilityMonitor);
			}
			catch (Exception ex2)
			{
				bool flag = count >= 2 && !SPUserCodeService.Local.UseLocalServerOnly;
				bool flag2 = ex2 is SPUserCodeExecutionPipelineFailedException || ex2 is SPUserCodeNoAvailableServersFoundException;
				SPUserCodeTracing.SendTraceTag(3224961u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "First execution of the UserCode failed. Will call backup server if both hasBackup and shouldRerun are true. server count: {0}; UseLocalServerOnly: {1}; hasBackupServer: {2}; shouldRerun: {3}.", availableServiceInstances.Count.ToString(CultureInfo.InvariantCulture), SPUserCodeService.Local.UseLocalServerOnly ? "true" : "false", flag ? "true" : "false", flag2 ? "true" : "false");
				if (!flag || !flag2)
				{
					throw;
				}
				SPUserCodeActivationSiteInfo sPUserCodeActivationSiteInfo3 = SPUserCodeLoadBalancer.Current.GetBackupActivationSite(sPUserCodeAssemblyGroupId, iD, SPUserCodeServiceMap.Current.GetAvailableServiceInstances(), sPUserCodeActivationSiteInfo.ServiceInstance);
				if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.LoadBalanceToLocalSPUserCodeServiceInstance) && SPGlobal.GetIsSPO(defaultValue: false) && sPUserCodeActivationSiteInfo2 != null)
				{
					sPUserCodeActivationSiteInfo3 = sPUserCodeActivationSiteInfo2;
				}
				if (sPUserCodeActivationSiteInfo3 == null)
				{
					sPUserCodeReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17929441u), "Unexpected failure. Unable to retry execution of user code request. No user code service instances found to execute request.");
					throw SPUserCodeTracing.TraceExceptionTag(3224962u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeNoAvailableServersFoundException(SPResource.GetString("NoUserCodeServerException")), null);
				}
				result = Execute(userCodeWrapperType, site, executionContext, sPUserCodeActivationSiteInfo3, isRetry: true, null);
			}
		}
		sPUserCodeReliabilityMonitor.Success();
		return result;
	}

	private object Execute(Type userCodeWrapperType, SPSite site, SPUserCodeExecutionContext executionContext, SPUserCodeActivationSiteInfo activationSite, bool isRetry, SPUserCodeReliabilityMonitor monitor)
	{
		SPUserCodeTracing.SendTraceTag(1698261046u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sending UserCode request to this server: {0}; SolutionId:{1}; SiteSubscriptionId:{2}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId);
		ISPUserCodeExecutionHostProxy iSPUserCodeExecutionHostProxy = null;
		string name = string.Format(CultureInfo.InvariantCulture, "SPUserCodeExecutionManager open endpoint {0}", new object[1] { activationSite.ServiceInstance.ServiceUrl });
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7193795u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, name))
		{
			try
			{
				iSPUserCodeExecutionHostProxy = activationSite.ServiceMapServer.Open();
			}
			catch (Exception ex)
			{
				SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929442u), "Unexpected failure. Exception when trying to open server connection. Exception: {0}", ex.ToString());
				HandleTerminalFailure(activationSite);
				SPUserCodeTracing.SendTraceTag(3224963u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call terminally failed with server opening. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex);
				throw SPUserCodeTracing.TraceExceptionTag(1717908580u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeNoAvailableServersFoundException(SPResource.GetString("FailedToOpenUserCodeConnectionException"), ex), null);
			}
		}
		object result = null;
		name = string.Format(CultureInfo.InvariantCulture, "SPUserCodeExecutionManager execute using endpoint {0}", new object[1] { activationSite.ServiceInstance.ServiceUrl });
		bool didRequestSucceed = false;
		using SPUsageSandboxRequestMonitoredScope sPUsageSandboxRequestMonitoredScope = new SPUsageSandboxRequestMonitoredScope(TaggingUtilities.ReserveTag(7193796u), name);
		try
		{
			Guid iD = site.ID;
			VerifyExecutionAllowed(iD, executionContext, monitor);
			result = iSPUserCodeExecutionHostProxy.Execute(userCodeWrapperType, iD, site.UserToken, activationSite.AffinityBucketName, executionContext);
			didRequestSucceed = true;
		}
		catch (SPUserCodeValidationFailedException ex2)
		{
			SPUserCodeTracing.SendTraceTag(2429666u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call failed with validation. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex2);
			SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929443u), "Expected failure. SPUserCodeValidationFailedException caught when executing user code request. Exception: {0}", ex2.ToString());
			HttpContext current = HttpContext.Current;
			if (current == null || string.IsNullOrEmpty(ex2.ValidationErrorUrl))
			{
				throw;
			}
			SPUtility.Redirect(ex2.ValidationErrorUrl, SPRedirectFlags.Default, current);
		}
		catch (SPUserCodeSolutionExecutionFailedException ex3)
		{
			SPUserCodeTracing.SendTraceTag(2429667u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call failed with solution code itself. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex3);
			SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929472u), "Expected failure. SPUserCodeSolutionExecutionFailedException caught when executing user code request. Exception: {0}", ex3.ToString());
			throw;
		}
		catch (SPUserCodeExecutionPipelineFailedException ex4)
		{
			SPUserCodeTracing.SendTraceTag(2429696u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call pipeline failed with execution. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex4);
			SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929473u), "Unexpected failure. SPUserCodeExecutionPipelineFailedException caught when executing user code request. Exception: {0}", ex4.ToString());
			throw;
		}
		catch (SocketException ex5)
		{
			SPUserCodeTracing.SendTraceTag(2429697u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call terminally failed with socket. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex5);
			SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929474u), "Unexpected failure. SocketException caught when executing user code request. Exception: {0}", ex5.ToString());
			throw HandleTerminalFailureException(SPResource.GetString("NoUserCodeServerException"), ex5, activationSite);
		}
		catch (AuthenticationException ex6)
		{
			SPUserCodeTracing.SendTraceTag(7177605u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call failed with an AuthenticationException exception. The server will be taken out of rotation. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex6);
			SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929475u), "Unexpected failure. AuthenticationException caught when executing user code request. Exception: {0}", ex6.ToString());
			throw HandleTerminalFailureException(ex6.Message, ex6, activationSite);
		}
		catch (SPUserCodeExecutionPipelineTerminallyFailedException ex7)
		{
			SPUserCodeTracing.SendTraceTag(2429698u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call terminally failed with pipeline. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex7);
			SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929476u), "Unexpected failure. SPUserCodeExecutionPipelineTerminallyFailedException caught when executing user code request. Exception: {0}", ex7.ToString());
			throw HandleTerminalFailureException(ex7.Message, ex7, activationSite);
		}
		catch (SPUserCodeTimeoutException ex8)
		{
			SPUserCodeTracing.SendTraceTag(7464193u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call failed with time out. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex8);
			SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929477u), "Unexpected failure. SPUserCodeTimeoutException caught when executing user code request. Exception: {0}", ex8.ToString());
			throw;
		}
		catch (Exception ex9)
		{
			SPUserCodeTracing.SendTraceTag(2429699u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call pipeline failed with unknown. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId, ex9);
			SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929478u), "Unexpected failure. Unknown exception caught when executing user code request. Exception: {0}", ex9.ToString());
			throw SPUserCodeTracing.TraceExceptionTag(1717908581u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("FailedToExecuteUserCodeRequestException"), ex9), null);
		}
		finally
		{
			sPUsageSandboxRequestMonitoredScope.FillUsageEntry(site, executionContext.SolutionId, executionContext.SolutionHash, isRetry, userCodeWrapperType.FullName, activationSite.ServiceInstance.Parent.Name, didRequestSucceed);
		}
		SPUserCodeTracing.SendTraceTag(5804890u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully executed UserCode request on this server: {0}; SolutionId:{1}; SiteSubscriptionId:{2}", activationSite.ServiceInstance.ServiceUrl, executionContext.SolutionId, executionContext.SiteSubscriptionId);
		return result;
	}

	private void HandleTerminalFailure(SPUserCodeActivationSiteInfo activationSite)
	{
		SPUserCodeServiceMap.Current.MarkServiceInstanceAsOffline(activationSite.ServiceInstance);
	}

	private Exception HandleTerminalFailureException(string message, Exception exception, SPUserCodeActivationSiteInfo activationSite)
	{
		HandleTerminalFailure(activationSite);
		return SPUserCodeTracing.TraceExceptionTag(1717908582u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(message, exception), null);
	}

	private static void EnsureExecutionContextData(SPSite site, SPUserCodeExecutionContext userCodeExecutionContext)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			if (string.Compare(current.Request.HttpMethod, "POST", StringComparison.Ordinal) == 0)
			{
				SPWeb sPWeb = SPControl.TryGetContextWeb(current);
				if (sPWeb != null)
				{
					try
					{
						sPWeb.ValidateFormDigest();
					}
					catch
					{
					}
				}
			}
			SPGlobal.HttpRequestInfo parametersFromHttpRequest = SPGlobal.GetParametersFromHttpRequest(site, !site.AsAnonymous);
			userCodeExecutionContext.HttpRequestMethod = parametersFromHttpRequest.requestMethod;
			userCodeExecutionContext.HttpFormDigest = parametersFromHttpRequest.canary;
			userCodeExecutionContext.HttpRequestFlags = parametersFromHttpRequest.flags;
		}
		userCodeExecutionContext.CorrelationId = ULS.CorrelationGetVisibleID();
		if (site != null && site.SiteSubscription != null)
		{
			userCodeExecutionContext.SiteSubscriptionId = site.SiteSubscription.Id.Id;
		}
		Guid solutionId = userCodeExecutionContext.SolutionId;
		string solutionHash = userCodeExecutionContext.SolutionHash;
		if (solutionHash == null || userCodeExecutionContext.SolutionValidatorsHash == null || userCodeExecutionContext.SolutionValidationErrorUrl == null || userCodeExecutionContext.SolutionValidationErrorMessage == null || !userCodeExecutionContext.ResourceValue.HasValue || !userCodeExecutionContext.ResourceQuotaExceeded.HasValue)
		{
			string solutionValidatorsHash = userCodeExecutionContext.SolutionValidatorsHash;
			SPUserCodeSolutionPackage.GetSolutionInfo(site, null, solutionId, SPSolutionLevel.Active, out solutionHash, out solutionValidatorsHash, out var solutionValidationErrorUrl, out var solutionValidationErrorMessage, out var resourceValue, out var resourceQuotaExceeded);
			userCodeExecutionContext.SolutionHash = solutionHash;
			userCodeExecutionContext.SolutionValidatorsHash = solutionValidatorsHash;
			userCodeExecutionContext.SolutionValidationErrorUrl = solutionValidationErrorUrl;
			userCodeExecutionContext.SolutionValidationErrorMessage = solutionValidationErrorMessage;
			userCodeExecutionContext.ResourceValue = resourceValue;
			userCodeExecutionContext.ResourceQuotaExceeded = resourceQuotaExceeded;
		}
		userCodeExecutionContext.CurrentCulture = Thread.CurrentThread.CurrentCulture.Name;
		userCodeExecutionContext.CurrentUICulture = Thread.CurrentThread.CurrentUICulture.Name;
	}

	private static void ThrowIfExecutionIsBlocked(SPUserCodeReliabilityMonitor monitor)
	{
		if (SPUserSolutionCollection.IsSandboxedCodeActivationAndExecutionBlocked())
		{
			if (monitor != null)
			{
				SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(22575057u), "Execution of solutions with code is blocked.");
			}
			string validationErrorMessage = WebPartPageResource.GetString("SandboxedCodeActivationUpgradeNotAllowedAnywhereMessage");
			throw SPUserCodeTracing.TraceExceptionTag(22575058u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeValidationFailedException(validationErrorMessage), "Validating solution failed");
		}
	}

	private static void VerifyExecutionAllowed(Guid siteCollectionId, SPUserCodeExecutionContext executionContext, SPUserCodeReliabilityMonitor monitor)
	{
		ThrowIfExecutionIsBlocked(monitor);
		bool flag = false;
		string validationErrorMessage = string.Empty;
		SPBlockedSolution sPBlockedSolution = null;
		Guid solutionId = executionContext.SolutionId;
		string solutionHash = executionContext.SolutionHash;
		string text = "Sandboxed solution (id: {0}, hash: {1}), running in site collection (id: {2}), ";
		if (string.IsNullOrEmpty(solutionHash) || !executionContext.ResourceQuotaExceeded.HasValue)
		{
			validationErrorMessage = SPResource.GetString("SolutionNotFoundRefusalException");
			SPUserCodeTracing.SendTraceTag(5620439u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text + "was not found.", solutionId, string.Empty, siteCollectionId);
			SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929479u), "Unexpected failure. Unable to execute user code request. User code solution could not be found");
		}
		else if (executionContext.ResourceQuotaExceeded.Value)
		{
			validationErrorMessage = SPResource.GetString("SolutionResourceQuotaExceededException");
			SPUserCodeTracing.SendTraceTag(5620440u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text + "was throttled because sandbox resource quota on this site collection has been exceeded.", solutionId, solutionHash, siteCollectionId);
			SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929480u), "Expected failure. Unable to execute user code request. Site collection resource quota exceeded.");
		}
		else
		{
			sPBlockedSolution = SPUserCodeService.Local.BlockedSolutions.TryGetSolution(solutionHash);
			if (sPBlockedSolution != null)
			{
				validationErrorMessage = SPResource.GetString("SolutionBlockedRefusalException", sPBlockedSolution.FileName, sPBlockedSolution.Message);
				SPUserCodeTracing.SendTraceTag(5620441u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text + "was blocked.", solutionId, solutionHash, siteCollectionId);
				SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929481u), "Expected failure. Unable to execute user code request. User code solution is blocked.");
			}
			else if (solutionId != Guid.Empty)
			{
				validationErrorMessage = SPResource.GetString("SolutionValidationFailedException");
				flag = SPSolutionValidationManager.IsValidSolution(siteCollectionId, executionContext);
				if (!flag)
				{
					SPUserCodeTracing.SendTraceTag(5620442u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text + "failed solution validation.", solutionId, solutionHash, siteCollectionId);
					SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929482u), "Expected failure. Unable to execute user code request. User code solution validation failed.");
				}
			}
			else
			{
				flag = true;
			}
		}
		if (!flag)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717908583u, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeValidationFailedException(validationErrorMessage), "Validating solution failed");
		}
	}

	public static T Deserialize<T>(byte[] buffer) where T : class
	{
		using MemoryStream serializationStream = new MemoryStream(buffer);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new SPUserCodeSerializationBinder();
		object obj = binaryFormatter.Deserialize(serializationStream);
		return (T)obj;
	}
}

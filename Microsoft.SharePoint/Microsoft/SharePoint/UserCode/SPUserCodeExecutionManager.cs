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

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F2E RID: 7982
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPUserCodeExecutionManager
	{
		// Token: 0x17005F77 RID: 24439
		// (get) Token: 0x06013C68 RID: 81000 RVA: 0x007AB24C File Offset: 0x007A944C
		public static SPUserCodeExecutionManager Current
		{
			get
			{
				return SPUserCodeExecutionManager.ExecutionManager;
			}
		}

		// Token: 0x06013C69 RID: 81001 RVA: 0x007AB253 File Offset: 0x007A9453
		private SPUserCodeExecutionManager()
		{
		}

		// Token: 0x06013C6A RID: 81002 RVA: 0x007AB25C File Offset: 0x007A945C
		static SPUserCodeExecutionManager()
		{
			BinaryServerFormatterSinkProvider binaryServerFormatterSinkProvider = new BinaryServerFormatterSinkProvider();
			binaryServerFormatterSinkProvider.TypeFilterLevel = TypeFilterLevel.Full;
			IDictionary dictionary = new Hashtable();
			dictionary["secure"] = "true";
			dictionary["protectionLevel"] = "none";
			dictionary["impersonate"] = "false";
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SPUserCodeExecutionManagerNamedTCPChannel, null) && SPUtility.IsCurrentProcessUserCodeProxy())
			{
				ULS.SendTraceTag(19207821U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Current process is the proxy process. Therefore will specify channel name and priority for the TCP channel to remote to the host.");
				string text = Guid.NewGuid().ToString();
				dictionary["name"] = text;
				dictionary["priority"] = "25";
				ULS.SendTraceTag(19207822U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Channle name of {0} and channel priority of {1} used for the TCP channel created in the proxy process.", new object[] { text, "25" });
			}
			SPUserCodeExecutionManager.Channel = new TcpChannel(dictionary, null, binaryServerFormatterSinkProvider);
			ChannelServices.RegisterChannel(SPUserCodeExecutionManager.Channel, false);
		}

		// Token: 0x06013C6B RID: 81003 RVA: 0x007AB358 File Offset: 0x007A9558
		public object Execute(Type userCodeWrapperType, SPSite site, SPUserCodeExecutionContext executionContext)
		{
			Verify.ArgumentNotNullTag(1717908536U, ULSCat.msoulscat_WSS_UserCode, userCodeWrapperType, "userCodeWrapperType");
			Verify.ArgumentNotNullTag(1717908578U, ULSCat.msoulscat_WSS_UserCode, site, "site");
			SPUserCodeExecutionManager.ThrowIfExecutionIsBlocked(null);
			object obj = null;
			using (SPUserCodeReliabilityMonitor spuserCodeReliabilityMonitor = new SPUserCodeReliabilityMonitor("SPUCExecutionManager.ExecuteRequest", TaggingUtilities.ReserveTag(17929437U), TaggingUtilities.ReserveTag(17929438U), TaggingUtilities.ReserveTag(17929439U), (executionContext == null) ? Guid.Empty : executionContext.SiteSubscriptionId))
			{
				using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6898632U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeExecutionManager.Execute"))
				{
					Guid id = site.ID;
					SPUserCodeTracing.SendTraceTag(1698261045U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Executing UserCode request with WrapperType: {0}; SiteId:{1}; SolutionId:{2}; SiteSubscriptionId:{3}", new object[] { userCodeWrapperType.FullName, id, executionContext.SolutionId, executionContext.SiteSubscriptionId });
					SPUserCodeExecutionManager.EnsureExecutionContextData(site, executionContext);
					SPUserCodeAssemblyGroupId spuserCodeAssemblyGroupId = SPUserCodeLightweightSolutionAssemblyGroupProvider.GetSPUserCodeAssemblyGroupId(executionContext.SolutionId, executionContext.SolutionHash);
					ReadOnlyCollection<SPUserCodeServiceInstance> availableServiceInstances = SPUserCodeServiceMap.Current.GetAvailableServiceInstances();
					SPUserCodeActivationSiteInfo spuserCodeActivationSiteInfo = SPUserCodeLoadBalancer.Current.GetActivationSite(spuserCodeAssemblyGroupId, id, availableServiceInstances);
					SPUserCodeActivationSiteInfo spuserCodeActivationSiteInfo2 = null;
					if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.LoadBalanceToLocalSPUserCodeServiceInstance, null))
					{
						try
						{
							ULS.SendTraceTag(9209618U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "LoadBalanceToLocalSPUserCodeServiceInstance is flighted.");
							if (SPGlobal.GetIsSPO(false) && !SPUserCodeService.Local.UseLocalServerOnly)
							{
								SPUserCodeServiceInstance spuserCodeServiceInstance = SPUserCodeServiceMap.Current.TryGetLocalUserCodeServiceInstance();
								if (null != spuserCodeServiceInstance)
								{
									if (spuserCodeActivationSiteInfo != null)
									{
										if (!spuserCodeActivationSiteInfo.ServiceInstance.Id.Equals(spuserCodeServiceInstance.Id))
										{
											spuserCodeActivationSiteInfo2 = spuserCodeActivationSiteInfo;
											spuserCodeActivationSiteInfo = new SPUserCodeActivationSiteInfo(spuserCodeServiceInstance, spuserCodeAssemblyGroupId.ToString());
										}
									}
									else
									{
										spuserCodeActivationSiteInfo = new SPUserCodeActivationSiteInfo(spuserCodeServiceInstance, spuserCodeAssemblyGroupId.ToString());
									}
								}
							}
						}
						catch (Exception ex)
						{
							spuserCodeActivationSiteInfo2 = null;
							ULS.SendTraceTag(9209619U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "The LoadBalanceToLocalSPUserCodeServiceInstance flighted code failed. Exception will be ignored and operation will continue. Exception was: {0}", new object[] { ex.ToString() });
						}
					}
					if (spuserCodeActivationSiteInfo == null)
					{
						spuserCodeReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17929440U), "Unexpected failure. Unable to execute user code request. No user code service instances found to execute request.", new object[0]);
						throw SPUserCodeTracing.TraceExceptionTag(1717908579U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeNoAvailableServersFoundException(SPResource.GetString("NoUserCodeServerException", new object[0])), null, new object[0]);
					}
					int count = availableServiceInstances.Count;
					try
					{
						obj = this.Execute(userCodeWrapperType, site, executionContext, spuserCodeActivationSiteInfo, false, spuserCodeReliabilityMonitor);
					}
					catch (Exception ex2)
					{
						bool flag = count >= 2 && !SPUserCodeService.Local.UseLocalServerOnly;
						bool flag2 = ex2 is SPUserCodeExecutionPipelineFailedException || ex2 is SPUserCodeNoAvailableServersFoundException;
						SPUserCodeTracing.SendTraceTag(3224961U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "First execution of the UserCode failed. Will call backup server if both hasBackup and shouldRerun are true. server count: {0}; UseLocalServerOnly: {1}; hasBackupServer: {2}; shouldRerun: {3}.", new object[]
						{
							availableServiceInstances.Count.ToString(CultureInfo.InvariantCulture),
							SPUserCodeService.Local.UseLocalServerOnly ? "true" : "false",
							flag ? "true" : "false",
							flag2 ? "true" : "false"
						});
						if (!flag || !flag2)
						{
							throw;
						}
						SPUserCodeActivationSiteInfo spuserCodeActivationSiteInfo3 = SPUserCodeLoadBalancer.Current.GetBackupActivationSite(spuserCodeAssemblyGroupId, id, SPUserCodeServiceMap.Current.GetAvailableServiceInstances(), spuserCodeActivationSiteInfo.ServiceInstance);
						if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.LoadBalanceToLocalSPUserCodeServiceInstance, null) && SPGlobal.GetIsSPO(false) && spuserCodeActivationSiteInfo2 != null)
						{
							spuserCodeActivationSiteInfo3 = spuserCodeActivationSiteInfo2;
						}
						if (spuserCodeActivationSiteInfo3 == null)
						{
							spuserCodeReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17929441U), "Unexpected failure. Unable to retry execution of user code request. No user code service instances found to execute request.", new object[0]);
							throw SPUserCodeTracing.TraceExceptionTag(3224962U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeNoAvailableServersFoundException(SPResource.GetString("NoUserCodeServerException", new object[0])), null, new object[0]);
						}
						obj = this.Execute(userCodeWrapperType, site, executionContext, spuserCodeActivationSiteInfo3, true, null);
					}
				}
				spuserCodeReliabilityMonitor.Success();
			}
			return obj;
		}

		// Token: 0x06013C6C RID: 81004 RVA: 0x007AB78C File Offset: 0x007A998C
		private object Execute(Type userCodeWrapperType, SPSite site, SPUserCodeExecutionContext executionContext, SPUserCodeActivationSiteInfo activationSite, bool isRetry, SPUserCodeReliabilityMonitor monitor)
		{
			SPUserCodeTracing.SendTraceTag(1698261046U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sending UserCode request to this server: {0}; SolutionId:{1}; SiteSubscriptionId:{2}", new object[]
			{
				activationSite.ServiceInstance.ServiceUrl,
				executionContext.SolutionId,
				executionContext.SiteSubscriptionId
			});
			ISPUserCodeExecutionHostProxy ispuserCodeExecutionHostProxy = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPUserCodeExecutionManager open endpoint {0}", new object[] { activationSite.ServiceInstance.ServiceUrl });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7193795U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text))
			{
				try
				{
					ispuserCodeExecutionHostProxy = activationSite.ServiceMapServer.Open();
				}
				catch (Exception ex)
				{
					SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929442U), "Unexpected failure. Exception when trying to open server connection. Exception: {0}", new object[] { ex.ToString() });
					this.HandleTerminalFailure(activationSite);
					SPUserCodeTracing.SendTraceTag(3224963U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call terminally failed with server opening. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex
					});
					throw SPUserCodeTracing.TraceExceptionTag(1717908580U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeNoAvailableServersFoundException(SPResource.GetString("FailedToOpenUserCodeConnectionException", new object[0]), ex), null, new object[0]);
				}
			}
			object obj = null;
			text = string.Format(CultureInfo.InvariantCulture, "SPUserCodeExecutionManager execute using endpoint {0}", new object[] { activationSite.ServiceInstance.ServiceUrl });
			bool flag = false;
			using (SPUsageSandboxRequestMonitoredScope spusageSandboxRequestMonitoredScope = new SPUsageSandboxRequestMonitoredScope(TaggingUtilities.ReserveTag(7193796U), text))
			{
				try
				{
					Guid id = site.ID;
					SPUserCodeExecutionManager.VerifyExecutionAllowed(id, executionContext, monitor);
					obj = ispuserCodeExecutionHostProxy.Execute(userCodeWrapperType, id, site.UserToken, activationSite.AffinityBucketName, executionContext);
					flag = true;
				}
				catch (SPUserCodeValidationFailedException ex2)
				{
					SPUserCodeTracing.SendTraceTag(2429666U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call failed with validation. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex2
					});
					SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929443U), "Expected failure. SPUserCodeValidationFailedException caught when executing user code request. Exception: {0}", new object[] { ex2.ToString() });
					HttpContext httpContext = HttpContext.Current;
					if (httpContext == null || string.IsNullOrEmpty(ex2.ValidationErrorUrl))
					{
						throw;
					}
					SPUtility.Redirect(ex2.ValidationErrorUrl, SPRedirectFlags.Default, httpContext);
				}
				catch (SPUserCodeSolutionExecutionFailedException ex3)
				{
					SPUserCodeTracing.SendTraceTag(2429667U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call failed with solution code itself. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex3
					});
					SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929472U), "Expected failure. SPUserCodeSolutionExecutionFailedException caught when executing user code request. Exception: {0}", new object[] { ex3.ToString() });
					throw;
				}
				catch (SPUserCodeExecutionPipelineFailedException ex4)
				{
					SPUserCodeTracing.SendTraceTag(2429696U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call pipeline failed with execution. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex4
					});
					SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929473U), "Unexpected failure. SPUserCodeExecutionPipelineFailedException caught when executing user code request. Exception: {0}", new object[] { ex4.ToString() });
					throw;
				}
				catch (SocketException ex5)
				{
					SPUserCodeTracing.SendTraceTag(2429697U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call terminally failed with socket. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex5
					});
					SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929474U), "Unexpected failure. SocketException caught when executing user code request. Exception: {0}", new object[] { ex5.ToString() });
					throw this.HandleTerminalFailureException(SPResource.GetString("NoUserCodeServerException", new object[0]), ex5, activationSite);
				}
				catch (AuthenticationException ex6)
				{
					SPUserCodeTracing.SendTraceTag(7177605U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call failed with an AuthenticationException exception. The server will be taken out of rotation. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex6
					});
					SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929475U), "Unexpected failure. AuthenticationException caught when executing user code request. Exception: {0}", new object[] { ex6.ToString() });
					throw this.HandleTerminalFailureException(ex6.Message, ex6, activationSite);
				}
				catch (SPUserCodeExecutionPipelineTerminallyFailedException ex7)
				{
					SPUserCodeTracing.SendTraceTag(2429698U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call terminally failed with pipeline. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex7
					});
					SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929476U), "Unexpected failure. SPUserCodeExecutionPipelineTerminallyFailedException caught when executing user code request. Exception: {0}", new object[] { ex7.ToString() });
					throw this.HandleTerminalFailureException(ex7.Message, ex7, activationSite);
				}
				catch (SPUserCodeTimeoutException ex8)
				{
					SPUserCodeTracing.SendTraceTag(7464193U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call failed with time out. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex8
					});
					SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929477U), "Unexpected failure. SPUserCodeTimeoutException caught when executing user code request. Exception: {0}", new object[] { ex8.ToString() });
					throw;
				}
				catch (Exception ex9)
				{
					SPUserCodeTracing.SendTraceTag(2429699U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "UserCodeExecutionProxy call pipeline failed with unknown. ServiceUrl:{0}; SolutionID:{1}; SiteSubscriptionID:{2}; {3}", new object[]
					{
						activationSite.ServiceInstance.ServiceUrl,
						executionContext.SolutionId,
						executionContext.SiteSubscriptionId,
						ex9
					});
					SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929478U), "Unexpected failure. Unknown exception caught when executing user code request. Exception: {0}", new object[] { ex9.ToString() });
					throw SPUserCodeTracing.TraceExceptionTag(1717908581U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(SPResource.GetString("FailedToExecuteUserCodeRequestException", new object[0]), ex9), null, new object[0]);
				}
				finally
				{
					spusageSandboxRequestMonitoredScope.FillUsageEntry(site, executionContext.SolutionId, executionContext.SolutionHash, isRetry, userCodeWrapperType.FullName, activationSite.ServiceInstance.Parent.Name, flag);
				}
				SPUserCodeTracing.SendTraceTag(5804890U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully executed UserCode request on this server: {0}; SolutionId:{1}; SiteSubscriptionId:{2}", new object[]
				{
					activationSite.ServiceInstance.ServiceUrl,
					executionContext.SolutionId,
					executionContext.SiteSubscriptionId
				});
			}
			return obj;
		}

		// Token: 0x06013C6D RID: 81005 RVA: 0x007ABFD4 File Offset: 0x007AA1D4
		private void HandleTerminalFailure(SPUserCodeActivationSiteInfo activationSite)
		{
			SPUserCodeServiceMap.Current.MarkServiceInstanceAsOffline(activationSite.ServiceInstance);
		}

		// Token: 0x06013C6E RID: 81006 RVA: 0x007ABFE6 File Offset: 0x007AA1E6
		private Exception HandleTerminalFailureException(string message, Exception exception, SPUserCodeActivationSiteInfo activationSite)
		{
			this.HandleTerminalFailure(activationSite);
			return SPUserCodeTracing.TraceExceptionTag(1717908582U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeExecutionPipelineFailedException(message, exception), null, new object[0]);
		}

		// Token: 0x06013C6F RID: 81007 RVA: 0x007AC00C File Offset: 0x007AA20C
		private static void EnsureExecutionContextData(SPSite site, SPUserCodeExecutionContext userCodeExecutionContext)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				if (string.Compare(httpContext.Request.HttpMethod, "POST", StringComparison.Ordinal) == 0)
				{
					SPWeb spweb = SPControl.TryGetContextWeb(httpContext);
					if (spweb != null)
					{
						try
						{
							spweb.ValidateFormDigest();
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
			if (solutionHash == null || userCodeExecutionContext.SolutionValidatorsHash == null || userCodeExecutionContext.SolutionValidationErrorUrl == null || userCodeExecutionContext.SolutionValidationErrorMessage == null || userCodeExecutionContext.ResourceValue == null || userCodeExecutionContext.ResourceQuotaExceeded == null)
			{
				string solutionValidatorsHash = userCodeExecutionContext.SolutionValidatorsHash;
				string text;
				string text2;
				double num;
				bool flag;
				SPUserCodeSolutionPackage.GetSolutionInfo(site, null, solutionId, SPSolutionLevel.Active, out solutionHash, out solutionValidatorsHash, out text, out text2, out num, out flag);
				userCodeExecutionContext.SolutionHash = solutionHash;
				userCodeExecutionContext.SolutionValidatorsHash = solutionValidatorsHash;
				userCodeExecutionContext.SolutionValidationErrorUrl = text;
				userCodeExecutionContext.SolutionValidationErrorMessage = text2;
				userCodeExecutionContext.ResourceValue = new double?(num);
				userCodeExecutionContext.ResourceQuotaExceeded = new bool?(flag);
			}
			userCodeExecutionContext.CurrentCulture = Thread.CurrentThread.CurrentCulture.Name;
			userCodeExecutionContext.CurrentUICulture = Thread.CurrentThread.CurrentUICulture.Name;
		}

		// Token: 0x06013C70 RID: 81008 RVA: 0x007AC194 File Offset: 0x007AA394
		private static void ThrowIfExecutionIsBlocked(SPUserCodeReliabilityMonitor monitor)
		{
			if (SPUserSolutionCollection.IsSandboxedCodeActivationAndExecutionBlocked())
			{
				if (monitor != null)
				{
					SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(22575057U), "Execution of solutions with code is blocked.", new object[0]);
				}
				string @string = WebPartPageResource.GetString("SandboxedCodeActivationUpgradeNotAllowedAnywhereMessage");
				throw SPUserCodeTracing.TraceExceptionTag(22575058U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeValidationFailedException(@string), "Validating solution failed", new object[0]);
			}
		}

		// Token: 0x06013C71 RID: 81009 RVA: 0x007AC1F4 File Offset: 0x007AA3F4
		private static void VerifyExecutionAllowed(Guid siteCollectionId, SPUserCodeExecutionContext executionContext, SPUserCodeReliabilityMonitor monitor)
		{
			SPUserCodeExecutionManager.ThrowIfExecutionIsBlocked(monitor);
			bool flag = false;
			string text = string.Empty;
			Guid solutionId = executionContext.SolutionId;
			string solutionHash = executionContext.SolutionHash;
			string text2 = "Sandboxed solution (id: {0}, hash: {1}), running in site collection (id: {2}), ";
			if (string.IsNullOrEmpty(solutionHash) || executionContext.ResourceQuotaExceeded == null)
			{
				text = SPResource.GetString("SolutionNotFoundRefusalException", new object[0]);
				SPUserCodeTracing.SendTraceTag(5620439U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text2 + "was not found.", new object[]
				{
					solutionId,
					string.Empty,
					siteCollectionId
				});
				SPUserCodeReliabilityMonitor.UnexpectedFailure(monitor, TaggingUtilities.ReserveTag(17929479U), "Unexpected failure. Unable to execute user code request. User code solution could not be found", new object[0]);
			}
			else if (executionContext.ResourceQuotaExceeded.Value)
			{
				text = SPResource.GetString("SolutionResourceQuotaExceededException", new object[0]);
				SPUserCodeTracing.SendTraceTag(5620440U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text2 + "was throttled because sandbox resource quota on this site collection has been exceeded.", new object[] { solutionId, solutionHash, siteCollectionId });
				SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929480U), "Expected failure. Unable to execute user code request. Site collection resource quota exceeded.", new object[0]);
			}
			else
			{
				SPBlockedSolution spblockedSolution = SPUserCodeService.Local.BlockedSolutions.TryGetSolution(solutionHash);
				if (spblockedSolution != null)
				{
					text = SPResource.GetString("SolutionBlockedRefusalException", new object[] { spblockedSolution.FileName, spblockedSolution.Message });
					SPUserCodeTracing.SendTraceTag(5620441U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text2 + "was blocked.", new object[] { solutionId, solutionHash, siteCollectionId });
					SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929481U), "Expected failure. Unable to execute user code request. User code solution is blocked.", new object[0]);
				}
				else if (solutionId != Guid.Empty)
				{
					text = SPResource.GetString("SolutionValidationFailedException", new object[0]);
					flag = SPSolutionValidationManager.IsValidSolution(siteCollectionId, executionContext);
					if (!flag)
					{
						SPUserCodeTracing.SendTraceTag(5620442U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text2 + "failed solution validation.", new object[] { solutionId, solutionHash, siteCollectionId });
						SPUserCodeReliabilityMonitor.ExpectedFailure(monitor, TaggingUtilities.ReserveTag(17929482U), "Expected failure. Unable to execute user code request. User code solution validation failed.", new object[0]);
					}
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908583U, ULSCat.msoulscat_WSS_UserCode, new SPUserCodeValidationFailedException(text), "Validating solution failed", new object[0]);
			}
		}

		// Token: 0x06013C72 RID: 81010 RVA: 0x007AC488 File Offset: 0x007AA688
		public static T Deserialize<T>(byte[] buffer) where T : class
		{
			T t;
			using (MemoryStream memoryStream = new MemoryStream(buffer))
			{
				object obj = new BinaryFormatter
				{
					Binder = new SPUserCodeExecutionManager.SPUserCodeSerializationBinder()
				}.Deserialize(memoryStream);
				t = (T)((object)obj);
			}
			return t;
		}

		// Token: 0x0400CF2F RID: 53039
		private static readonly SPUserCodeExecutionManager ExecutionManager = new SPUserCodeExecutionManager();

		// Token: 0x0400CF30 RID: 53040
		private static readonly TcpChannel Channel;

		// Token: 0x02001F2F RID: 7983
		private class SPUserCodeSerializationBinder : SerializationBinder
		{
			// Token: 0x06013C73 RID: 81011 RVA: 0x007AC4DC File Offset: 0x007AA6DC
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
				string text = typeName + "," + assemblyName;
				Type type = Type.GetType(text);
				if (SPUtility.IsAllowedType("AllowedSandboxType", type))
				{
					return type;
				}
				SPUserCodeTracing.SendTraceTag(539613347U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Invalid type: type={0}; assembly={1} in SPUserCodeSerializationBinder. Visit https://go.microsoft.com/fwlink/?LinkId=2196531 for more information and to learn how to resolve this error. Notice: Sandboxed Solutions are deprecated in Sharepoint 2019", new object[] { typeName, assemblyName });
				throw new ArgumentException("Type was not resolvable");
			}
		}
	}
}

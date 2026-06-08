using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012BE RID: 4798
	internal sealed class SPCertificateValidator : X509CertificateValidator
	{
		// Token: 0x170038AD RID: 14509
		// (get) Token: 0x0600BDD7 RID: 48599 RVA: 0x004CECDB File Offset: 0x004CCEDB
		public static SPCertificateValidator Default
		{
			get
			{
				return SPCertificateValidator.s_DefaultValidator;
			}
		}

		// Token: 0x0600BDD8 RID: 48600 RVA: 0x004CECE2 File Offset: 0x004CCEE2
		private SPCertificateValidator()
		{
		}

		// Token: 0x0600BDD9 RID: 48601 RVA: 0x004CECF8 File Offset: 0x004CCEF8
		private bool IsValid(X509Certificate2 certificate)
		{
			bool flag = true;
			try
			{
				this.Validate(certificate);
			}
			catch (SecurityTokenValidationException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600BDDA RID: 48602 RVA: 0x004CED28 File Offset: 0x004CCF28
		public override void Validate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (this.m_ImmutableCertificateValidator == null)
			{
				lock (this.m_SyncRoot)
				{
					if (this.m_ImmutableCertificateValidator == null)
					{
						SPFarm.ObjectDeleted += SPCertificateValidator.OnConfigurationChanged;
						SPFarm.ObjectCreated += SPCertificateValidator.OnConfigurationChanged;
						SPFarm.ObjectChanged += SPCertificateValidator.OnConfigurationChanged;
						this.m_ImmutableCertificateValidator = SPCertificateValidator.CreateImmutableValidator();
					}
				}
			}
			this.m_ImmutableCertificateValidator.Validate(certificate);
		}

		// Token: 0x0600BDDB RID: 48603 RVA: 0x004CEDCC File Offset: 0x004CCFCC
		internal static void SetServicePointManagerCertificateValidationPolicy()
		{
			if (!SPCertificateValidator.s_ServicePointManagerCertificatePolicyInitialized)
			{
				lock (SPCertificateValidator.s_ServicePointManagerCertificatePolicyLock)
				{
					if (!SPCertificateValidator.s_ServicePointManagerCertificatePolicyInitialized)
					{
						ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(SPCertificateValidator.ValidateRemoteServerCertificate);
						SPCertificateValidator.s_ServicePointManagerCertificatePolicyInitialized = true;
						ULS.SendTraceTag(2140243U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Set the certificate validation policy for this app domain to the SharePoint certificate validator.");
					}
				}
			}
		}

		// Token: 0x0600BDDC RID: 48604 RVA: 0x004CEE40 File Offset: 0x004CD040
		private static bool ValidateRemoteServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if (certificate == null || chain == null)
			{
				SPCertificateValidator.LogCertificateValidationError(certificate, "The chain was not specified.");
				return false;
			}
			if (sslPolicyErrors != SslPolicyErrors.None && SslPolicyErrors.RemoteCertificateChainErrors != sslPolicyErrors)
			{
				SPCertificateValidator.LogCertificateValidationError(certificate, string.Format(CultureInfo.InvariantCulture, "SSL policy errors have been encountered.  Error code '0x{0:X}'.", new object[] { (int)sslPolicyErrors }));
				return false;
			}
			if (chain == null || chain.ChainElements == null || chain.ChainElements.Count == 0)
			{
				SPCertificateValidator.LogCertificateValidationError(certificate, "The chain or chain elements could not be found.");
				return false;
			}
			return SPCertificateValidator.Default.IsValid(chain.ChainElements[0].Certificate);
		}

		// Token: 0x0600BDDD RID: 48605 RVA: 0x004CEED0 File Offset: 0x004CD0D0
		internal static void OnConfigurationChanged(object sender, SPConfigurationChangeEventArgs eventArgs)
		{
			if (eventArgs == null || null == eventArgs.Farm)
			{
				return;
			}
			if (SPPersistedObjectChangeEvent.Delete != eventArgs.ChangeEvent)
			{
				SPTrustedRootAuthority sptrustedRootAuthority = eventArgs.Farm.GetObject(eventArgs.ObjectId) as SPTrustedRootAuthority;
				if (null == sptrustedRootAuthority)
				{
					return;
				}
			}
			lock (SPCertificateValidator.s_PolicyRefreshLock)
			{
				if (SPCertificateValidator.s_RequestsSinceLastPolicyRefresh == 0)
				{
					ThreadPool.QueueUserWorkItem(new WaitCallback(SPCertificateValidator.PolicyRefreshCallback));
				}
				SPCertificateValidator.s_RequestsSinceLastPolicyRefresh++;
			}
		}

		// Token: 0x0600BDDE RID: 48606 RVA: 0x004CEF6C File Offset: 0x004CD16C
		private static void PolicyRefreshCallback(object state)
		{
			try
			{
				SPCertificateValidator.Default.m_ImmutableCertificateValidator = SPCertificateValidator.CreateImmutableValidator();
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSS_CertificateValidationPolicyRefreshFailure.Send(ex.Message);
			}
			lock (SPCertificateValidator.s_PolicyRefreshLock)
			{
				if (SPCertificateValidator.s_RequestsSinceLastPolicyRefresh > 1)
				{
					SPCertificateValidator.s_RequestsSinceLastPolicyRefresh = 1;
					ThreadPool.QueueUserWorkItem(new WaitCallback(SPCertificateValidator.PolicyRefreshCallback));
				}
				else
				{
					SPCertificateValidator.s_RequestsSinceLastPolicyRefresh = 0;
				}
			}
		}

		// Token: 0x0600BDDF RID: 48607 RVA: 0x004CF000 File Offset: 0x004CD200
		private static SPCertificateValidator.SPImmutableCertificateValidator CreateImmutableValidator()
		{
			ULS.SendTraceTag(1702000178U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating X.509 certificate validation policy");
			HashSet<string> hashSet = new HashSet<string>();
			X509ChainPolicy x509ChainPolicy = new X509ChainPolicy();
			x509ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority | X509VerificationFlags.IgnoreEndRevocationUnknown | X509VerificationFlags.IgnoreCertificateAuthorityRevocationUnknown;
			SPTrustedRootAuthorityManager local = SPTrustedRootAuthorityManager.Local;
			if (null != local)
			{
				try
				{
					foreach (X509Certificate2 x509Certificate in local.RootCertificates)
					{
						ULS.SendTraceTag(1702000179U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding X.509 certificate thumbprint '{0}' to root authority trust", new object[] { x509Certificate.Thumbprint });
						hashSet.Add(x509Certificate.Thumbprint);
						x509ChainPolicy.ExtraStore.Add(x509Certificate);
					}
				}
				catch (Exception ex)
				{
					ULSEvent.eventWSS_CertificateValidationPolicyRefreshFailure.Send(ex.Message);
					ULS.SendTraceTag(1702000181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to add trusted root certificates to validation policy: {0}", new object[] { ex });
				}
			}
			return new SPCertificateValidator.SPImmutableCertificateValidator(x509ChainPolicy, hashSet);
		}

		// Token: 0x0600BDE0 RID: 48608 RVA: 0x004CF120 File Offset: 0x004CD320
		private static void LogCertificateValidationError(X509Certificate certificate, string message)
		{
			if (certificate == null)
			{
				return;
			}
			ULSEvent.eventWSS_CertificateValidationErrorsEncountered.Send(certificate.Subject, certificate.Issuer, certificate.GetCertHashString(), message);
		}

		// Token: 0x04006FC3 RID: 28611
		private const int ChainBuildThresholdInSeconds = 10;

		// Token: 0x04006FC4 RID: 28612
		private static readonly SPCertificateValidator s_DefaultValidator = new SPCertificateValidator();

		// Token: 0x04006FC5 RID: 28613
		private static bool s_ServicePointManagerCertificatePolicyInitialized;

		// Token: 0x04006FC6 RID: 28614
		private static readonly object s_ServicePointManagerCertificatePolicyLock = new object();

		// Token: 0x04006FC7 RID: 28615
		private static int s_RequestsSinceLastPolicyRefresh = 0;

		// Token: 0x04006FC8 RID: 28616
		private static readonly object s_PolicyRefreshLock = new object();

		// Token: 0x04006FC9 RID: 28617
		private SPCertificateValidator.SPImmutableCertificateValidator m_ImmutableCertificateValidator;

		// Token: 0x04006FCA RID: 28618
		private readonly object m_SyncRoot = new object();

		// Token: 0x020012BF RID: 4799
		private sealed class SPImmutableCertificateValidator
		{
			// Token: 0x0600BDE2 RID: 48610 RVA: 0x004CF169 File Offset: 0x004CD369
			internal SPImmutableCertificateValidator(X509ChainPolicy chainPolicy, HashSet<string> trustedRootThumbprints)
			{
				if (chainPolicy == null)
				{
					throw new ArgumentNullException("chainPolicy");
				}
				if (trustedRootThumbprints == null)
				{
					throw new ArgumentNullException("trustedRootThumbprints");
				}
				this.m_ChainPolicy = chainPolicy;
				this.m_TrustedRootThumbprints = trustedRootThumbprints;
			}

			// Token: 0x0600BDE3 RID: 48611 RVA: 0x004CF19C File Offset: 0x004CD39C
			internal void Validate(X509Certificate2 certificate)
			{
				bool flag = false;
				bool flag2 = false;
				using (new SPMonitoredScope("SPCertificateValidator.Validate"))
				{
					IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(SPOperationId.Authentication_Cert_Validate, SPComponentId.SharePoint, SPComponentId.Authentication, SPFeatureId.Authentication_Cert, SPPropertyId.SharePoint, null, true, null, default(Guid), ULS.CorrelationGetVisibleID());
					flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPCertificateValidatorCache);
					if (flag)
					{
						ULS.SendTraceTag(25003278U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate : Attempt to retrieve thumbprint {0} from cache", new object[] { certificate.Thumbprint });
						bool flag3;
						if (SPCertificateValidatorCache.Current.TryGet(certificate.Thumbprint, out flag3))
						{
							try
							{
								ULS.SendTraceTag(25003279U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate : successfully retrieved thumbprint {0} with validation value {1}", new object[]
								{
									certificate.Thumbprint,
									flag3.ToString()
								});
								if (flag3)
								{
									incomingRequestQosEvent.SetResult(QosErrorType.Success, "Cache Value True", 0, null);
									return;
								}
								SPCertificateValidator.LogCertificateValidationError(certificate, "Validate : Cached value is false");
								incomingRequestQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Cache Value False", 0, null);
								throw new SecurityTokenValidationException();
							}
							finally
							{
								SPLogger.LogEvent(incomingRequestQosEvent, SPLogLevel.Information, "Validate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPCertificateValidator.cs", 132);
							}
						}
						ULS.SendTraceTag(25003280U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate : Did not find value for thumbprint {0}", new object[] { certificate.Thumbprint });
					}
					else
					{
						ULS.SendTraceTag(25003281U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate : Flight disabled. Will not retrieve Thumbprint {0} from cache", new object[] { certificate.Thumbprint });
					}
					try
					{
						X509Chain x509Chain = new X509Chain(true);
						x509Chain.ChainPolicy = this.m_ChainPolicy;
						bool flag4 = false;
						bool flag5 = false;
						using (SPMonitoredScope spmonitoredScope2 = new SPMonitoredScope("Build the X509Chain."))
						{
							bool flag6 = x509Chain.Build(certificate);
							if (flag6)
							{
								foreach (X509ChainStatus x509ChainStatus in x509Chain.ChainStatus)
								{
									if (SPCertificateValidator.SPImmutableCertificateValidator.FatalChainBuildError(x509ChainStatus.Status))
									{
										flag4 = true;
										break;
									}
									if (SPCertificateValidator.SPImmutableCertificateValidator.RequireRootValidation(x509ChainStatus.Status))
									{
										flag5 = true;
									}
								}
							}
							if (!flag6 || flag4)
							{
								string chainBuildExceptionMessage = SPCertificateValidator.SPImmutableCertificateValidator.GetChainBuildExceptionMessage(x509Chain);
								SPCertificateValidator.LogCertificateValidationError(certificate, chainBuildExceptionMessage);
								incomingRequestQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Chain Build Failed", 0, null);
								throw new SecurityTokenValidationException(chainBuildExceptionMessage);
							}
							SPExecutionTimeCounter monitor = spmonitoredScope2.GetMonitor<SPExecutionTimeCounter>();
							if (monitor != null && monitor.ElapsedTime.TotalSeconds > 10.0)
							{
								ULSEvent.eventWSS_CertificateValidationExceededThreshold.Send(monitor.ElapsedTime.TotalMilliseconds.ToString(CultureInfo.CurrentCulture));
							}
						}
						if (!flag5)
						{
							flag2 = true;
							incomingRequestQosEvent.SetResult(QosErrorType.Success, "Chain Build Success", 0, null);
						}
						else
						{
							ULS.SendTraceTag(2140242U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The certificate with thumbprint '{0}' could not be validated against the machine store.  The certificate will be validated against the SharePoint trusted root authority list.", new object[] { certificate.Thumbprint });
							using (new SPMonitoredScope("Validate against the trusted root authority list."))
							{
								X509Certificate2 x509Certificate;
								if (x509Chain.ChainElements != null && 0 < x509Chain.ChainElements.Count)
								{
									X509ChainElement x509ChainElement = x509Chain.ChainElements[x509Chain.ChainElements.Count - 1];
									if (x509ChainElement == null)
									{
										SPCertificateValidator.LogCertificateValidationError(certificate, "The root element of the certificate chain could not be found.");
										incomingRequestQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Root Element No Found", 0, null);
										throw new SecurityTokenValidationException(SPResource.GetString("Cert_CertificateRootElementNotFound", new object[0]));
									}
									x509Certificate = x509ChainElement.Certificate;
								}
								else
								{
									x509Certificate = certificate;
								}
								if (x509Certificate == null)
								{
									SPCertificateValidator.LogCertificateValidationError(certificate, "The root of the certificate chain is null.");
									incomingRequestQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Root Cert Chain Null", 0, null);
									throw new SecurityTokenValidationException();
								}
								if (!this.m_TrustedRootThumbprints.Contains(x509Certificate.Thumbprint))
								{
									SPCertificateValidator.LogCertificateValidationError(certificate, "The root of the certificate chain is not a trusted root authority.");
									incomingRequestQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Cert Not in Trusted Authority", 0, null);
									throw new SecurityTokenValidationException(SPResource.GetString("Cert_CertificateRootCertificateNotTrusted", new object[0]));
								}
							}
							incomingRequestQosEvent.SetResult(QosErrorType.Success, "Full Validation Success", 0, null);
							flag2 = true;
						}
					}
					finally
					{
						if (flag && flag2)
						{
							SPCertificateValidatorCache.Current.TryPut(certificate.Thumbprint, flag2);
						}
						incomingRequestQosEvent.ErrorInfo = string.Format("thumbprint:{0}", certificate.Thumbprint);
						SPLogger.LogEvent(incomingRequestQosEvent, SPLogLevel.Information, "Validate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPCertificateValidator.cs", 267);
					}
				}
			}

			// Token: 0x0600BDE4 RID: 48612 RVA: 0x004CF668 File Offset: 0x004CD868
			private static string GetChainBuildExceptionMessage(X509Chain chain)
			{
				if (chain == null)
				{
					throw new ArgumentNullException("chain");
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (X509ChainStatus x509ChainStatus in chain.ChainStatus)
				{
					stringBuilder.AppendFormat("{0}: {1}", x509ChainStatus.Status, x509ChainStatus.StatusInformation);
				}
				return stringBuilder.ToString();
			}

			// Token: 0x0600BDE5 RID: 48613 RVA: 0x004CF6D0 File Offset: 0x004CD8D0
			private static bool FatalChainBuildError(X509ChainStatusFlags chainStatusFlags)
			{
				bool flag = false;
				if (chainStatusFlags <= X509ChainStatusFlags.NotSignatureValid)
				{
					switch (chainStatusFlags)
					{
					case X509ChainStatusFlags.NotTimeValid:
					case X509ChainStatusFlags.NotTimeNested:
					case X509ChainStatusFlags.Revoked:
						break;
					case X509ChainStatusFlags.NotTimeValid | X509ChainStatusFlags.NotTimeNested:
						return flag;
					default:
						if (chainStatusFlags != X509ChainStatusFlags.NotSignatureValid)
						{
							return flag;
						}
						break;
					}
				}
				else if (chainStatusFlags != X509ChainStatusFlags.NotValidForUsage && chainStatusFlags != X509ChainStatusFlags.Cyclic && chainStatusFlags != X509ChainStatusFlags.PartialChain)
				{
					return flag;
				}
				flag = true;
				return flag;
			}

			// Token: 0x0600BDE6 RID: 48614 RVA: 0x004CF71C File Offset: 0x004CD91C
			private static bool RequireRootValidation(X509ChainStatusFlags chainStatusFlags)
			{
				bool flag = false;
				if (chainStatusFlags == X509ChainStatusFlags.UntrustedRoot || chainStatusFlags == X509ChainStatusFlags.PartialChain)
				{
					flag = true;
				}
				return flag;
			}

			// Token: 0x04006FCB RID: 28619
			private X509ChainPolicy m_ChainPolicy;

			// Token: 0x04006FCC RID: 28620
			private HashSet<string> m_TrustedRootThumbprints;
		}
	}
}

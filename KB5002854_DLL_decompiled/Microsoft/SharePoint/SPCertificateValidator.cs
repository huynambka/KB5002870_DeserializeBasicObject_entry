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
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPCertificateValidator : X509CertificateValidator
{
	private sealed class SPImmutableCertificateValidator
	{
		private X509ChainPolicy m_ChainPolicy;

		private HashSet<string> m_TrustedRootThumbprints;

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
			m_ChainPolicy = chainPolicy;
			m_TrustedRootThumbprints = trustedRootThumbprints;
		}

		internal void Validate(X509Certificate2 certificate)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected O, but got Unknown
			bool flag = false;
			bool flag2 = false;
			using (new SPMonitoredScope("SPCertificateValidator.Validate"))
			{
				IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.Authentication_Cert_Validate), NullableEnum.op_Implicit((Enum)SPComponentId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.Authentication), NullableEnum.op_Implicit((Enum)SPFeatureId.Authentication_Cert), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
				flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPCertificateValidatorCache);
				if (flag)
				{
					ULS.SendTraceTag(25003278u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate : Attempt to retrieve thumbprint {0} from cache", certificate.Thumbprint);
					if (SPCertificateValidatorCache.Current.TryGet(certificate.Thumbprint, out var value))
					{
						try
						{
							ULS.SendTraceTag(25003279u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate : successfully retrieved thumbprint {0} with validation value {1}", certificate.Thumbprint, value.ToString());
							if (value)
							{
								((QosEventBase)val).SetResult((QosErrorType)0, "Cache Value True", 0, (string)null);
								return;
							}
							LogCertificateValidationError(certificate, "Validate : Cached value is false");
							((QosEventBase)val).SetResult((QosErrorType)2, "Cache Value False", 0, (string)null);
							throw new SecurityTokenValidationException();
						}
						finally
						{
							SPLogger.LogEvent(val, SPLogLevel.Information, "Validate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPCertificateValidator.cs", 132);
						}
					}
					ULS.SendTraceTag(25003280u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate : Did not find value for thumbprint {0}", certificate.Thumbprint);
				}
				else
				{
					ULS.SendTraceTag(25003281u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate : Flight disabled. Will not retrieve Thumbprint {0} from cache", certificate.Thumbprint);
				}
				try
				{
					X509Chain x509Chain = new X509Chain(useMachineContext: true);
					x509Chain.ChainPolicy = m_ChainPolicy;
					bool flag3 = false;
					bool flag4 = false;
					using (SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Build the X509Chain."))
					{
						bool flag5 = x509Chain.Build(certificate);
						if (flag5)
						{
							X509ChainStatus[] chainStatus = x509Chain.ChainStatus;
							for (int i = 0; i < chainStatus.Length; i++)
							{
								X509ChainStatus x509ChainStatus = chainStatus[i];
								if (FatalChainBuildError(x509ChainStatus.Status))
								{
									flag3 = true;
									break;
								}
								if (RequireRootValidation(x509ChainStatus.Status))
								{
									flag4 = true;
								}
							}
						}
						if (!flag5 || flag3)
						{
							string chainBuildExceptionMessage = GetChainBuildExceptionMessage(x509Chain);
							LogCertificateValidationError(certificate, chainBuildExceptionMessage);
							((QosEventBase)val).SetResult((QosErrorType)2, "Chain Build Failed", 0, (string)null);
							throw new SecurityTokenValidationException(chainBuildExceptionMessage);
						}
						SPExecutionTimeCounter monitor = sPMonitoredScope.GetMonitor<SPExecutionTimeCounter>();
						if (monitor != null && monitor.ElapsedTime.TotalSeconds > 10.0)
						{
							ULSEvent.eventWSS_CertificateValidationExceededThreshold.Send(monitor.ElapsedTime.TotalMilliseconds.ToString(CultureInfo.CurrentCulture));
						}
					}
					if (!flag4)
					{
						flag2 = true;
						((QosEventBase)val).SetResult((QosErrorType)0, "Chain Build Success", 0, (string)null);
						return;
					}
					ULS.SendTraceTag(2140242u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The certificate with thumbprint '{0}' could not be validated against the machine store.  The certificate will be validated against the SharePoint trusted root authority list.", certificate.Thumbprint);
					using (new SPMonitoredScope("Validate against the trusted root authority list."))
					{
						X509Certificate2 x509Certificate = null;
						if (x509Chain.ChainElements != null && 0 < x509Chain.ChainElements.Count)
						{
							X509ChainElement x509ChainElement = x509Chain.ChainElements[x509Chain.ChainElements.Count - 1];
							if (x509ChainElement == null)
							{
								LogCertificateValidationError(certificate, "The root element of the certificate chain could not be found.");
								((QosEventBase)val).SetResult((QosErrorType)2, "Root Element No Found", 0, (string)null);
								throw new SecurityTokenValidationException(SPResource.GetString("Cert_CertificateRootElementNotFound"));
							}
							x509Certificate = x509ChainElement.Certificate;
						}
						else
						{
							x509Certificate = certificate;
						}
						if (x509Certificate == null)
						{
							LogCertificateValidationError(certificate, "The root of the certificate chain is null.");
							((QosEventBase)val).SetResult((QosErrorType)2, "Root Cert Chain Null", 0, (string)null);
							throw new SecurityTokenValidationException();
						}
						if (!m_TrustedRootThumbprints.Contains(x509Certificate.Thumbprint))
						{
							LogCertificateValidationError(certificate, "The root of the certificate chain is not a trusted root authority.");
							((QosEventBase)val).SetResult((QosErrorType)2, "Cert Not in Trusted Authority", 0, (string)null);
							throw new SecurityTokenValidationException(SPResource.GetString("Cert_CertificateRootCertificateNotTrusted"));
						}
					}
					((QosEventBase)val).SetResult((QosErrorType)0, "Full Validation Success", 0, (string)null);
					flag2 = true;
				}
				finally
				{
					if (flag && flag2)
					{
						SPCertificateValidatorCache.Current.TryPut(certificate.Thumbprint, flag2);
					}
					((QosEventBase)val).ErrorInfo = $"thumbprint:{certificate.Thumbprint}";
					SPLogger.LogEvent(val, SPLogLevel.Information, "Validate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPCertificateValidator.cs", 267);
				}
			}
		}

		private static string GetChainBuildExceptionMessage(X509Chain chain)
		{
			if (chain == null)
			{
				throw new ArgumentNullException("chain");
			}
			StringBuilder stringBuilder = new StringBuilder();
			X509ChainStatus[] chainStatus = chain.ChainStatus;
			for (int i = 0; i < chainStatus.Length; i++)
			{
				X509ChainStatus x509ChainStatus = chainStatus[i];
				stringBuilder.AppendFormat("{0}: {1}", x509ChainStatus.Status, x509ChainStatus.StatusInformation);
			}
			return stringBuilder.ToString();
		}

		private static bool FatalChainBuildError(X509ChainStatusFlags chainStatusFlags)
		{
			bool result = false;
			switch (chainStatusFlags)
			{
			case X509ChainStatusFlags.NotTimeValid:
			case X509ChainStatusFlags.NotTimeNested:
			case X509ChainStatusFlags.Revoked:
			case X509ChainStatusFlags.NotSignatureValid:
			case X509ChainStatusFlags.NotValidForUsage:
			case X509ChainStatusFlags.Cyclic:
			case X509ChainStatusFlags.PartialChain:
				result = true;
				break;
			}
			return result;
		}

		private static bool RequireRootValidation(X509ChainStatusFlags chainStatusFlags)
		{
			bool result = false;
			if (chainStatusFlags == X509ChainStatusFlags.UntrustedRoot || chainStatusFlags == X509ChainStatusFlags.PartialChain)
			{
				result = true;
			}
			return result;
		}
	}

	private const int ChainBuildThresholdInSeconds = 10;

	private static readonly SPCertificateValidator s_DefaultValidator = new SPCertificateValidator();

	private static bool s_ServicePointManagerCertificatePolicyInitialized;

	private static readonly object s_ServicePointManagerCertificatePolicyLock = new object();

	private static int s_RequestsSinceLastPolicyRefresh = 0;

	private static readonly object s_PolicyRefreshLock = new object();

	private SPImmutableCertificateValidator m_ImmutableCertificateValidator;

	private readonly object m_SyncRoot = new object();

	public static SPCertificateValidator Default => s_DefaultValidator;

	private SPCertificateValidator()
	{
	}

	private bool IsValid(X509Certificate2 certificate)
	{
		bool result = true;
		try
		{
			Validate(certificate);
		}
		catch (SecurityTokenValidationException)
		{
			result = false;
		}
		return result;
	}

	public override void Validate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (m_ImmutableCertificateValidator == null)
		{
			lock (m_SyncRoot)
			{
				if (m_ImmutableCertificateValidator == null)
				{
					SPFarm.ObjectDeleted += OnConfigurationChanged;
					SPFarm.ObjectCreated += OnConfigurationChanged;
					SPFarm.ObjectChanged += OnConfigurationChanged;
					m_ImmutableCertificateValidator = CreateImmutableValidator();
				}
			}
		}
		m_ImmutableCertificateValidator.Validate(certificate);
	}

	internal static void SetServicePointManagerCertificateValidationPolicy()
	{
		if (s_ServicePointManagerCertificatePolicyInitialized)
		{
			return;
		}
		lock (s_ServicePointManagerCertificatePolicyLock)
		{
			if (!s_ServicePointManagerCertificatePolicyInitialized)
			{
				ServicePointManager.ServerCertificateValidationCallback = ValidateRemoteServerCertificate;
				s_ServicePointManagerCertificatePolicyInitialized = true;
				ULS.SendTraceTag(2140243u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Set the certificate validation policy for this app domain to the SharePoint certificate validator.");
			}
		}
	}

	private static bool ValidateRemoteServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		if (certificate == null || chain == null)
		{
			LogCertificateValidationError(certificate, "The chain was not specified.");
			return false;
		}
		if (sslPolicyErrors != SslPolicyErrors.None && SslPolicyErrors.RemoteCertificateChainErrors != sslPolicyErrors)
		{
			LogCertificateValidationError(certificate, string.Format(CultureInfo.InvariantCulture, "SSL policy errors have been encountered.  Error code '0x{0:X}'.", new object[1] { (int)sslPolicyErrors }));
			return false;
		}
		if (chain == null || chain.ChainElements == null || chain.ChainElements.Count == 0)
		{
			LogCertificateValidationError(certificate, "The chain or chain elements could not be found.");
			return false;
		}
		return Default.IsValid(chain.ChainElements[0].Certificate);
	}

	internal static void OnConfigurationChanged(object sender, SPConfigurationChangeEventArgs eventArgs)
	{
		if (eventArgs == null || null == eventArgs.Farm)
		{
			return;
		}
		if (SPPersistedObjectChangeEvent.Delete != eventArgs.ChangeEvent)
		{
			SPTrustedRootAuthority sPTrustedRootAuthority = eventArgs.Farm.GetObject(eventArgs.ObjectId) as SPTrustedRootAuthority;
			if (null == sPTrustedRootAuthority)
			{
				return;
			}
		}
		lock (s_PolicyRefreshLock)
		{
			if (s_RequestsSinceLastPolicyRefresh == 0)
			{
				ThreadPool.QueueUserWorkItem(PolicyRefreshCallback);
			}
			s_RequestsSinceLastPolicyRefresh++;
		}
	}

	private static void PolicyRefreshCallback(object state)
	{
		try
		{
			Default.m_ImmutableCertificateValidator = CreateImmutableValidator();
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSS_CertificateValidationPolicyRefreshFailure.Send(ex.Message);
		}
		lock (s_PolicyRefreshLock)
		{
			if (s_RequestsSinceLastPolicyRefresh > 1)
			{
				s_RequestsSinceLastPolicyRefresh = 1;
				ThreadPool.QueueUserWorkItem(PolicyRefreshCallback);
			}
			else
			{
				s_RequestsSinceLastPolicyRefresh = 0;
			}
		}
	}

	private static SPImmutableCertificateValidator CreateImmutableValidator()
	{
		ULS.SendTraceTag(1702000178u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating X.509 certificate validation policy");
		HashSet<string> hashSet = new HashSet<string>();
		X509ChainPolicy x509ChainPolicy = new X509ChainPolicy();
		x509ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority | X509VerificationFlags.IgnoreEndRevocationUnknown | X509VerificationFlags.IgnoreCertificateAuthorityRevocationUnknown;
		SPTrustedRootAuthorityManager local = SPTrustedRootAuthorityManager.Local;
		if (null != local)
		{
			try
			{
				foreach (X509Certificate2 rootCertificate in local.RootCertificates)
				{
					ULS.SendTraceTag(1702000179u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding X.509 certificate thumbprint '{0}' to root authority trust", rootCertificate.Thumbprint);
					hashSet.Add(rootCertificate.Thumbprint);
					x509ChainPolicy.ExtraStore.Add(rootCertificate);
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSS_CertificateValidationPolicyRefreshFailure.Send(ex.Message);
				ULS.SendTraceTag(1702000181u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to add trusted root certificates to validation policy: {0}", ex);
			}
		}
		return new SPImmutableCertificateValidator(x509ChainPolicy, hashSet);
	}

	private static void LogCertificateValidationError(X509Certificate certificate, string message)
	{
		if (certificate != null)
		{
			ULSEvent.eventWSS_CertificateValidationErrorsEncountered.Send(certificate.Subject, certificate.Issuer, certificate.GetCertHashString(), message);
		}
	}
}

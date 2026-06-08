using System;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Email;

internal class SPSmtpClient : IDisposable
{
	private static class Utilities
	{
		internal static X509Certificate2 FindCertificateByThumbprint(StoreName storeName, string certificateThumbprint)
		{
			if (string.IsNullOrEmpty(certificateThumbprint))
			{
				throw new ArgumentNullException("certificateThumbprint");
			}
			X509Store x509Store = null;
			X509Certificate2 result = null;
			try
			{
				x509Store = new X509Store(storeName, StoreLocation.LocalMachine);
				x509Store.Open(OpenFlags.ReadOnly);
				X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, certificateThumbprint, validOnly: false);
				if (x509Certificate2Collection != null && x509Certificate2Collection.Count == 1)
				{
					result = new X509Certificate2(x509Certificate2Collection[0]);
				}
			}
			catch (CryptographicException)
			{
			}
			finally
			{
				x509Store?.Close();
			}
			return result;
		}

		internal static bool GetPropertyValueFromWebApplicationPropertyBag<T>(SPWebApplication webApplication, string key, out T propertyValue)
		{
			bool result = false;
			propertyValue = default(T);
			if (((SPPersistedObject)webApplication).Properties != null && ((SPPersistedObject)webApplication).Properties.ContainsKey(key) && ((SPPersistedObject)webApplication).Properties[key] is T)
			{
				propertyValue = (T)((SPPersistedObject)webApplication).Properties[key];
				result = true;
			}
			return result;
		}
	}

	internal enum EmailStatusCode
	{
		Undefined = -1,
		UnknownFailure = -2,
		NullEmailMessage = 1,
		NoRecipient = 2,
		OutboundSmtp = 3,
		NonSetReceipentAddress = 4,
		SyntaxError = 5,
		BadCommandSequence = 6,
		ClientNotPermitted = 7,
		GeneralFailure = 8,
		InsufficientStorage = 9,
		MailboxBusy = 10,
		MailboxNameNotAllowed = 11,
		MailboxUnavailable = 12,
		ServiceClosingTransmissionChannel = 13,
		ServiceNotAvailable = 14,
		UserNotLocalTryAlternatePath = 15,
		UserNotLocalWillForward = 16
	}

	internal const string ErrorCodeKey = "ErrorCode";

	private ULSCat m_ULSCat = ULSCat.msoulscat_OSRV_General;

	private static readonly Guid StopEmailSpoofingKillSwitch = new Guid("C5AB2608-66F9-479C-BC9B-6C39C59A869C");

	private static readonly Guid SetTcpKeepAliveForEmailConnectionKillSwitch = new Guid("4e077676-f8d3-44b0-9f2b-46c56148e715");

	private static readonly Guid SmtpServicePrincipalNameKillSwitch = new Guid("7DA62817-5BB1-4CC2-8EDF-0F14B88EF8C1");

	private SPWebApplication m_webApp;

	private SmtpClient m_client;

	private bool m_overrideEnvelopeSender;

	private SmtpClient m_clientAlt;

	private bool m_overrideEnvelopeSenderAlt;

	private SPSite m_site;

	private MailAddress m_sender;

	private MailAddress m_senderWebApp;

	private MailAddress m_replyTo;

	public bool CanSend
	{
		get
		{
			if (!string.IsNullOrEmpty(m_client.Host))
			{
				return m_sender != null;
			}
			return false;
		}
	}

	public int Timeout
	{
		get
		{
			return m_client.Timeout;
		}
		set
		{
			m_client.Timeout = value;
		}
	}

	internal SPSite Site => m_site;

	public SPSmtpClient(SPWebApplication webApp)
	{
		m_webApp = webApp;
		string host = null;
		int port = 0;
		if ((SPPersistedObject)(object)webApp.OutboundMailServiceInstance != (SPPersistedObject)null)
		{
			host = ((SPPersistedObject)((SPServiceInstance)webApp.OutboundMailServiceInstance).Server).Name;
		}
		else
		{
			ULS.SendTraceTag(2101276u, m_ULSCat, ULSTraceLevel.Monitorable, "Outbound smtp server is not set.");
		}
		if (SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled() && m_webApp.OutboundMailPort > 0 && m_webApp.OutboundMailPort <= 65535)
		{
			port = m_webApp.OutboundMailPort;
		}
		if (!SPKillSwitch.IsActivated(SmtpServicePrincipalNameKillSwitch, "09/01/2017", "ODWeb_SmtpAuthentication"))
		{
			m_client = new SmtpClient(host, port);
		}
		else
		{
			m_client = new SmtpClient();
			m_client.Host = host;
			m_client.Port = port;
		}
		if (SPMailMessageHelper.IsEAIEnabled())
		{
			m_client.DeliveryFormat = SmtpDeliveryFormat.International;
		}
		m_client.UseDefaultCredentials = false;
		if (SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled() && m_webApp.OutboundMailEnableSsl.HasValue)
		{
			m_client.EnableSsl = m_webApp.OutboundMailEnableSsl.Value;
		}
		if (SPMailMessageHelper.IsOutboundMailSmtpAuthenticationEnabled() && m_webApp.OutboundMailUserName != null)
		{
			try
			{
				m_client.Credentials = new NetworkCredential(m_webApp.OutboundMailUserName, m_webApp.OutboundMailPassword);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35399808u, m_ULSCat, ULSTraceLevel.Unexpected, "Couldn't get credentials for SMTP authentication. Sending email using anonymous authentication instead. Exception: {0}", ex.ToString());
			}
		}
		if (SPMailMessageHelper.IsOutboundMailClientCertificateEnabled())
		{
			string outboundMailCertificateThumbprint = webApp.OutboundMailCertificateThumbprint;
			ConfigureClientCertificate(m_client, outboundMailCertificateThumbprint, m_ULSCat);
		}
		bool flag = SPMailMessageHelper.IsOutboundMailAllowOverrideEnvelopeSenderEnabled();
		if (flag)
		{
			m_overrideEnvelopeSender = m_webApp.OutboundMailOverrideEnvelopeSender.HasValue && m_webApp.OutboundMailOverrideEnvelopeSender.Value;
		}
		if (SPMailMessageHelper.IsTryAlternateSmtpServerEnabled())
		{
			m_clientAlt = CreateAlternateSmtpClient(webApp, m_ULSCat);
			if (flag && Utilities.GetPropertyValueFromWebApplicationPropertyBag<bool>(webApp, "AltOutboundMailOverrideEnvelopeSender", out var propertyValue))
			{
				m_overrideEnvelopeSenderAlt = propertyValue;
			}
		}
		if (flag && !string.IsNullOrEmpty(m_webApp.OutboundMailSenderAddress))
		{
			m_senderWebApp = new MailAddress(m_webApp.OutboundMailSenderAddress);
		}
		if (m_site != null)
		{
			if (!string.IsNullOrEmpty(m_site.OutgoingEmailAddress))
			{
				m_sender = new MailAddress(m_site.OutgoingEmailAddress);
			}
		}
		else if (flag)
		{
			m_sender = m_senderWebApp;
		}
		else if (!string.IsNullOrEmpty(m_webApp.OutboundMailSenderAddress))
		{
			m_sender = new MailAddress(m_webApp.OutboundMailSenderAddress);
		}
		if (!string.IsNullOrEmpty(m_webApp.OutboundMailReplyToAddress))
		{
			m_replyTo = new MailAddress(m_webApp.OutboundMailReplyToAddress);
		}
		if (m_sender == null)
		{
			ULS.SendTraceTag(2101277u, m_ULSCat, ULSTraceLevel.Monitorable, "Outbound smtp sender is not set.");
		}
	}

	public SPSmtpClient(SPSite site)
		: this(site.WebApplication)
	{
		if (site != null)
		{
			m_site = site;
			if (m_site.SiteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(m_site.SiteSubscription, true);
				if (settings != null)
				{
					string text = default(string);
					settings.TryGetProperty("MailFromAddress", ref text);
					if (!string.IsNullOrWhiteSpace(text))
					{
						ULS.SendTraceTag(23422401u, m_ULSCat, ULSTraceLevel.Medium, $"SPSMTPClient::TenantFromAddress was set to {text}");
						m_senderWebApp = new MailAddress(text);
						if ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecatingReplyToAddress)) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DeprecatingReplyToAddress))
						{
							m_replyTo = new MailAddress(text);
						}
					}
					string text2 = default(string);
					settings.TryGetProperty("SmtpServer", ref text2);
					if (!string.IsNullOrWhiteSpace(text2))
					{
						if (m_client != null)
						{
							ULS.SendTraceTag(23443459u, m_ULSCat, ULSTraceLevel.Medium, $"SPSMTPClient::SmtpServer was set to {text2}");
							m_client.Host = text2;
						}
						else
						{
							ULS.SendTraceTag(34144899u, m_ULSCat, ULSTraceLevel.High, "m_client is null.");
						}
					}
				}
				else
				{
					ULS.SendTraceTag(34144900u, m_ULSCat, ULSTraceLevel.High, "SPSMTPClient::SiteSubscription settings are null.");
				}
			}
			else
			{
				ULS.SendTraceTag(34144901u, m_ULSCat, ULSTraceLevel.High, "SPSMTPClient::Site.SiteSubscription is null.");
			}
		}
		else
		{
			ULS.SendTraceTag(34144902u, m_ULSCat, ULSTraceLevel.High, "SPSMTPClient::Site is null.");
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		try
		{
			m_client.Dispose();
		}
		catch (InvalidOperationException)
		{
		}
		try
		{
			if (m_clientAlt != null)
			{
				m_clientAlt.Dispose();
			}
		}
		catch (InvalidOperationException)
		{
		}
	}

	public bool TrySend(MailMessage msg)
	{
		EmailStatusCode errorCode = EmailStatusCode.Undefined;
		return TrySend(msg, out errorCode);
	}

	public bool TrySend(MailMessage msg, out EmailStatusCode errorCode)
	{
		ULS.SendTraceTag(6140764u, m_ULSCat, ULSTraceLevel.Monitorable, "SPSMTPClient.TrySend::start");
		errorCode = EmailStatusCode.Undefined;
		bool result = false;
		try
		{
			Send(msg);
			result = true;
			ULS.SendTraceTag(6140765u, m_ULSCat, ULSTraceLevel.Monitorable, "SPSMTPClient.TrySend::success");
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "SPSMTPClient.TrySend::Exception caught; return value from TrySend will be false.  Exception: {0}", new object[1] { ex.ToString() });
			ULS.SendTraceTag(6140766u, m_ULSCat, ULSTraceLevel.Monitorable, output);
			if (ex.Data.Contains("ErrorCode"))
			{
				errorCode = (EmailStatusCode)Enum.ToObject(typeof(EmailStatusCode), ex.Data["ErrorCode"]);
			}
		}
		return result;
	}

	internal void Send(MailMessage msg)
	{
		ULS.SendTraceTag(5857310u, m_ULSCat, ULSTraceLevel.Monitorable, "SPSMTPClient.Send::start");
		checked
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSmtpClient", TaggingUtilities.ReserveTag(5587154u), TaggingUtilities.ReserveTag(5587155u), TaggingUtilities.ReserveTag(5587156u), PCID.SendEmailStart, PCID.SendEmailSuccess, (SPLogType)0);
			string text = null;
			if (msg == null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "Failed sending mail. Email message is null.");
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6140767u), text);
				ULS.SendTraceTag(6140768u, m_ULSCat, ULSTraceLevel.Monitorable, text);
				ArgumentNullException ex = new ArgumentNullException("msg", text);
				ex.Data.Add("ErrorCode", EmailStatusCode.NullEmailMessage);
				throw ex;
			}
			if ((msg.To == null || msg.To.Count <= 0) && (msg.Bcc == null || msg.Bcc.Count <= 0) && (msg.CC == null || msg.CC.Count <= 0))
			{
				text = string.Format(CultureInfo.InvariantCulture, "Failed sending mail. Mail Subject: {0}. Error: No Recipients provided.", new object[1] { msg.Subject });
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5857311u), text);
				ULS.SendTraceTag(5857312u, m_ULSCat, ULSTraceLevel.Monitorable, text);
				InvalidOperationException ex2 = new InvalidOperationException(text);
				ex2.Data.Add("ErrorCode", EmailStatusCode.NoRecipient);
				throw ex2;
			}
			if (!CanSend)
			{
				text = string.Format(CultureInfo.InvariantCulture, "Failed sending mail to recipients: {0}. Mail Subject: {1}. Error: Outbound smtp server is not set.", new object[2]
				{
					msg.To.ToString(),
					msg.Subject
				});
				ULS.SendTraceTag(2101278u, m_ULSCat, ULSTraceLevel.Monitorable, text);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5587157u), text);
				InvalidOperationException ex3 = new InvalidOperationException(text);
				ex3.Data.Add("ErrorCode", EmailStatusCode.OutboundSmtp);
				throw ex3;
			}
			bool flag = false;
			int num = 3;
			for (int i = 1; i <= num; i++)
			{
				if (flag)
				{
					break;
				}
				bool flag2 = i == num && CanUseAlternateSmtpClient(msg);
				try
				{
					string text2 = string.Empty;
					if (ULS.ShouldTrace(m_ULSCat, ULSTraceLevel.Verbose))
					{
						text2 = " Stack Trace: " + new StackTrace().ToString();
					}
					ULS.SendTraceTag(2434965u, m_ULSCat, ULSTraceLevel.Medium, "Beginning attempt {2} to send mail to recipients: {0}. Mail Subject: {1}.{3}", msg.To.ToString(), msg.Subject, i, text2);
					SendOnce(msg, flag2);
					ULS.SendTraceTag(2434966u, m_ULSCat, ULSTraceLevel.Medium, "Succeeded on attempt {2} to send mail to recipients: {0}. Mail Subject: {1}.{3}", msg.To.ToString(), msg.Subject, i, text2);
					flag = true;
				}
				catch (ArgumentNullException ex4)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: ArgumentNullException while sending email: {2}", msg.To.ToString(), msg.Subject, ex4.ToString(), i);
					ULS.SendTraceTag(2101279u, m_ULSCat, ULSTraceLevel.Monitorable, text);
					if (!flag2)
					{
						sPReliabilityMonitor.UnexpectedFailure(text);
						ex4.Data.Add("ErrorCode", EmailStatusCode.UnknownFailure);
						throw;
					}
				}
				catch (ObjectDisposedException ex5)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: ObjectDisposedException while sending email: {2}", msg.To.ToString(), msg.Subject, ex5.ToString(), i);
					ULS.SendTraceTag(2101280u, m_ULSCat, ULSTraceLevel.Monitorable, text);
					if (!flag2)
					{
						sPReliabilityMonitor.UnexpectedFailure(text);
						ex5.Data.Add("ErrorCode", EmailStatusCode.UnknownFailure);
						throw ex5;
					}
				}
				catch (InvalidOperationException ex6)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: InvalidOperationException while sending email: {2}", msg.To.ToString(), msg.Subject, ex6.ToString(), i);
					ULS.SendTraceTag(2101281u, m_ULSCat, ULSTraceLevel.Monitorable, text);
					if (!flag2)
					{
						sPReliabilityMonitor.UnexpectedFailure(text);
						ex6.Data.Add("ErrorCode", EmailStatusCode.UnknownFailure);
						throw;
					}
				}
				catch (SmtpFailedRecipientsException ex7)
				{
					string text3 = ex7.StatusCode.ToString();
					text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0} with smtp error code {4}. Mail Subject: {1}. Error: SmtpFailedRecipientsException while sending email: {2}", msg.To.ToString(), msg.Subject, ex7.ToString(), i, text3);
					ULS.SendTraceTag(2101282u, m_ULSCat, ULSTraceLevel.Monitorable, text);
					if (ex7.InnerExceptions.Length < 0)
					{
						if (Enum.IsDefined(typeof(EmailStatusCode), text3))
						{
							ex7.Data.Add("ErrorCode", Enum.Parse(typeof(EmailStatusCode), text3));
						}
						else
						{
							ex7.Data.Add("ErrorCode", EmailStatusCode.UnknownFailure);
							ULS.SendTraceTag(21305220u, m_ULSCat, ULSTraceLevel.Medium, "SmtpFailedRecipientsException does not have inner exceptions. We could not identify the EmailStatusCode code, falling on unknown.");
						}
					}
					else
					{
						for (int j = 0; j < ex7.InnerExceptions.Length; j++)
						{
							text3 = ex7.InnerExceptions[j].StatusCode.ToString();
							if (Enum.IsDefined(typeof(EmailStatusCode), text3))
							{
								ex7.Data.Add("ErrorCode", Enum.Parse(typeof(EmailStatusCode), text3));
								break;
							}
						}
						if (!ex7.Data.Contains("ErrorCode"))
						{
							ex7.Data.Add("ErrorCode", EmailStatusCode.UnknownFailure);
							ULS.SendTraceTag(21305221u, m_ULSCat, ULSTraceLevel.Medium, "SmtpFailedRecipientsException inner exceptions could not identify the EmailStatusCode code, falling on unknown.");
						}
					}
					if (!flag2)
					{
						sPReliabilityMonitor.UnexpectedFailure(text);
						throw;
					}
				}
				catch (SmtpException ex8)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: SmtpException while sending email: {2}", msg.To.ToString(), msg.Subject, ex8.ToString(), i);
					ULS.SendTraceTag(2101283u, m_ULSCat, ULSTraceLevel.Monitorable, text);
					string value = ex8.StatusCode.ToString();
					if (Enum.IsDefined(typeof(EmailStatusCode), value))
					{
						ex8.Data.Add("ErrorCode", Enum.Parse(typeof(EmailStatusCode), value));
					}
					else
					{
						ex8.Data.Add("ErrorCode", EmailStatusCode.UnknownFailure);
					}
					if (!flag2 && i >= num)
					{
						sPReliabilityMonitor.UnexpectedFailure(text);
						throw;
					}
				}
				catch (Exception ex9)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: Exception while sending email: {2}", msg.To.ToString(), msg.Subject, ex9.ToString(), i);
					ULS.SendTraceTag(2101312u, m_ULSCat, ULSTraceLevel.Monitorable, text);
					if (!flag2)
					{
						sPReliabilityMonitor.UnexpectedFailure(text);
						ex9.Data.Add("ErrorCode", EmailStatusCode.UnknownFailure);
						throw;
					}
				}
				if (!flag2 && !flag && i < num)
				{
					ULS.SendTraceTag(2230344u, m_ULSCat, ULSTraceLevel.High, "Sleeping before resending mail to recipients: {0}. Mail Subject: {1}.", msg.To.ToString(), msg.Subject);
					Thread.Sleep(5000);
				}
			}
			if (flag)
			{
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(5857313u, m_ULSCat, ULSTraceLevel.Monitorable, "SPSMTPClient.Send::success");
				return;
			}
			ULS.SendTraceTag(6140769u, m_ULSCat, ULSTraceLevel.Monitorable, text);
			sPReliabilityMonitor.UnexpectedFailure(text);
			InvalidOperationException ex10 = new InvalidOperationException(text);
			ex10.Data.Add("ErrorCode", EmailStatusCode.UnknownFailure);
			throw ex10;
		}
	}

	private void SendOnce(MailMessage msg, bool useAlternateServer)
	{
		if (msg.From == null || string.IsNullOrEmpty(msg.From.Address))
		{
			msg.From = m_sender;
		}
		if (string.Equals(msg.From.Address, m_sender.Address, StringComparison.OrdinalIgnoreCase))
		{
			msg.DeliveryNotificationOptions = DeliveryNotificationOptions.Never;
		}
		if (SPKillSwitch.IsActivated(StopEmailSpoofingKillSwitch, "11/14/2015", "StopEmailSpoofing") && msg.ReplyToList.Count == 0 && m_replyTo != null)
		{
			msg.ReplyToList.Add(m_replyTo);
		}
		msg.BodyEncoding = Encoding.GetEncoding(m_webApp.OutboundMailCodePage);
		msg.IsBodyHtml = true;
		SPMailMessageHelper.CreateHeaders(msg);
		string text = string.Empty;
		if (ULS.ShouldTrace(m_ULSCat, ULSTraceLevel.Verbose))
		{
			text = " Stack Trace: " + new StackTrace().ToString();
		}
		if (useAlternateServer)
		{
			ULS.SendTraceTag(24924440u, m_ULSCat, ULSTraceLevel.Medium, $"SPSMTPClient::FromAddress was set to no-reply@sharepointonline.com for alt smtp.");
			m_senderWebApp = new MailAddress("no-reply@sharepointonline.com");
		}
		bool flag = false;
		bool flag2 = false;
		MailAddress sender = null;
		MailAddress mailAddress = null;
		if (!SPKillSwitch.IsActivated(StopEmailSpoofingKillSwitch, "11/14/2015", "StopEmailSpoofing"))
		{
			if (IsMailMessageEnvelopeSenderAddressCustomized(msg))
			{
				ULS.SendTraceTag(8733001u, m_ULSCat, ULSTraceLevel.Monitorable, "Detected an email that overrides the default envelope sender");
				if ((!useAlternateServer && m_overrideEnvelopeSender) || (useAlternateServer && m_overrideEnvelopeSenderAlt))
				{
					flag = true;
					sender = msg.Sender;
					mailAddress = msg.From;
					if (msg.Sender != null)
					{
						msg.Sender = SPMailMessageHelper.NewMailAddressFromAddress(msg.Sender, m_senderWebApp.Address);
					}
					msg.From = SPMailMessageHelper.NewMailAddressFromAddress(msg.From, m_senderWebApp.Address);
					if (msg.ReplyToList.Count == 0)
					{
						flag2 = true;
						msg.ReplyToList.Add(mailAddress);
					}
				}
				else
				{
					ULS.SendTraceTag(8942023u, m_ULSCat, ULSTraceLevel.Monitorable, "The envelope sender on the email object will not be changed.");
				}
			}
			if (msg.ReplyToList.Count == 0 && m_replyTo != null)
			{
				msg.ReplyToList.Add(m_replyTo);
			}
		}
		if (!SPKillSwitch.IsActivated(SetTcpKeepAliveForEmailConnectionKillSwitch, "08/22/2016", "Set TCP keep-alive for SMTPClient's Host "))
		{
			try
			{
				ULS.SendTraceTag(19955851u, m_ULSCat, ULSTraceLevel.Verbose, "Updating TcpKeepAlive for SMTPClient's Host request. keepAliveTime: '{0}'. keepAliveInterval: '{1}'.", 1500, 2000);
				if (useAlternateServer)
				{
					m_clientAlt.ServicePoint.SetTcpKeepAlive(enabled: true, 1500, 2000);
				}
				else
				{
					m_client.ServicePoint.SetTcpKeepAlive(enabled: true, 1500, 2000);
				}
			}
			catch (Exception ex)
			{
				string text2 = null;
				text2 = string.Format(CultureInfo.InvariantCulture, "Caught Exception attempting to set the TCP keepalive on the connection." + ex.ToString());
				ULS.SendTraceTag(19955852u, m_ULSCat, ULSTraceLevel.Monitorable, text2);
			}
		}
		try
		{
			ULS.SendTraceTag(2434967u, m_ULSCat, ULSTraceLevel.Medium, "Attempting to send mail to recipients: {0}. Mail Subject: {1}.{2}", msg.To.ToString(), msg.Subject, text);
			if (useAlternateServer)
			{
				ULS.SendTraceTag(8742980u, m_ULSCat, ULSTraceLevel.Monitorable, "Attempting to send email using alternate SMTP server.");
				m_clientAlt.Send(msg);
				ULS.SendTraceTag(8742981u, m_ULSCat, ULSTraceLevel.Monitorable, "Succeeded sending email using alternate SMTP server.");
			}
			else
			{
				m_client.Send(msg);
			}
		}
		finally
		{
			if (!SPKillSwitch.IsActivated(StopEmailSpoofingKillSwitch, "11/14/2015", "StopEmailSpoofing"))
			{
				if (flag)
				{
					msg.Sender = sender;
					msg.From = mailAddress;
				}
				if (flag2)
				{
					msg.ReplyToList.Clear();
				}
			}
		}
		ULS.SendTraceTag(2434968u, m_ULSCat, ULSTraceLevel.Medium, "Succeeded in sending mail to recipients: {0}. Mail Subject: {1}.{2}", msg.To.ToString(), msg.Subject, text);
	}

	private static SmtpClient CreateAlternateSmtpClient(SPWebApplication webApp, ULSCat ulsCat)
	{
		Utilities.GetPropertyValueFromWebApplicationPropertyBag<string>(webApp, "AltSmtpServerName", out var propertyValue);
		if (string.IsNullOrEmpty(propertyValue))
		{
			ULS.SendTraceTag(8742982u, ulsCat, ULSTraceLevel.Monitorable, "The alternate SMTP server is not set, so a corresponding SMTP client instance will not be created.");
			return null;
		}
		int port = 0;
		if (SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled() && Utilities.GetPropertyValueFromWebApplicationPropertyBag<int>(webApp, "AltOutboundMailPort", out var propertyValue2) && propertyValue2 > 0 && propertyValue2 <= 65535)
		{
			port = propertyValue2;
		}
		SmtpClient smtpClient;
		if (!SPKillSwitch.IsActivated(SmtpServicePrincipalNameKillSwitch, "09/01/2017", "ODWeb_SmtpAuthentication"))
		{
			smtpClient = new SmtpClient(propertyValue, port);
		}
		else
		{
			smtpClient = new SmtpClient();
			smtpClient.Host = propertyValue;
			smtpClient.Port = port;
		}
		if (SPMailMessageHelper.IsEAIEnabled())
		{
			smtpClient.DeliveryFormat = SmtpDeliveryFormat.International;
		}
		smtpClient.UseDefaultCredentials = false;
		if (SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled() && Utilities.GetPropertyValueFromWebApplicationPropertyBag<bool>(webApp, "AltOutboundMailEnableSsl", out var propertyValue3))
		{
			smtpClient.EnableSsl = propertyValue3;
		}
		if (SPMailMessageHelper.IsOutboundMailSmtpAuthenticationEnabled() && webApp.OutboundMailUserName != null)
		{
			try
			{
				smtpClient.Credentials = new NetworkCredential(webApp.OutboundMailUserName, webApp.OutboundMailPassword);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35399809u, ulsCat, ULSTraceLevel.Unexpected, "Couldn't get credentials for SMTP authentication. Sending email using anonymous authentication instead. Exception: {0}", ex.ToString());
			}
		}
		if (SPMailMessageHelper.IsOutboundMailClientCertificateEnabled())
		{
			Utilities.GetPropertyValueFromWebApplicationPropertyBag<string>(webApp, "AltOutboundMailCertificateThumbprint", out var propertyValue4);
			ConfigureClientCertificate(smtpClient, propertyValue4, ulsCat);
		}
		return smtpClient;
	}

	private static void ConfigureClientCertificate(SmtpClient client, string certificateThumbprint, ULSCat ulsCat)
	{
		if (!string.IsNullOrEmpty(certificateThumbprint))
		{
			if (!client.EnableSsl)
			{
				ULS.SendTraceTag(8742983u, ulsCat, ULSTraceLevel.Monitorable, "A client certificate thumbprint is specified in the SMTP settings, but SSL is disabled.  SSL must be enabled to use the client certificate.");
			}
			X509Certificate x509Certificate = Utilities.FindCertificateByThumbprint(StoreName.My, certificateThumbprint);
			if (x509Certificate != null)
			{
				client.ClientCertificates.Add(x509Certificate);
				return;
			}
			string output = string.Format(CultureInfo.InvariantCulture, "SPSmtpClient:: Unable to find a single certificate using thumbprint: {0}.  More than one certificate may have been found.", new object[1] { certificateThumbprint });
			ULS.SendTraceTag(8742984u, ulsCat, ULSTraceLevel.Monitorable, output);
		}
	}

	private bool CanUseAlternateSmtpClient(MailMessage msg)
	{
		if (m_clientAlt != null)
		{
			if (!m_overrideEnvelopeSenderAlt)
			{
				return !IsMailMessageEnvelopeSenderAddressCustomized(msg);
			}
			return true;
		}
		return false;
	}

	private bool IsMailMessageEnvelopeSenderAddressCustomized(MailMessage msg)
	{
		bool result = false;
		MailAddress mailAddress = ((msg.Sender != null) ? msg.Sender : msg.From);
		MailAddress mailAddress2 = ((m_senderWebApp != null) ? m_senderWebApp : m_sender);
		if (mailAddress != null && !string.Equals(mailAddress.Address, mailAddress2.Address, StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}
}

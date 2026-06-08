using System;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001686 RID: 5766
	internal class SPSmtpClient : IDisposable
	{
		// Token: 0x0600EA46 RID: 59974 RVA: 0x005B97E0 File Offset: 0x005B79E0
		public SPSmtpClient(SPWebApplication webApp)
		{
			this.m_webApp = webApp;
			string text = null;
			int num = 0;
			if (webApp.OutboundMailServiceInstance != null)
			{
				text = webApp.OutboundMailServiceInstance.Server.Name;
			}
			else
			{
				ULS.SendTraceTag(2101276U, this.m_ULSCat, ULSTraceLevel.Monitorable, "Outbound smtp server is not set.");
			}
			if (SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled() && this.m_webApp.OutboundMailPort > 0 && this.m_webApp.OutboundMailPort <= 65535)
			{
				num = this.m_webApp.OutboundMailPort;
			}
			if (!SPKillSwitch.IsActivated(SPSmtpClient.SmtpServicePrincipalNameKillSwitch, "09/01/2017", "ODWeb_SmtpAuthentication"))
			{
				this.m_client = new SmtpClient(text, num);
			}
			else
			{
				this.m_client = new SmtpClient();
				this.m_client.Host = text;
				this.m_client.Port = num;
			}
			if (SPMailMessageHelper.IsEAIEnabled())
			{
				this.m_client.DeliveryFormat = SmtpDeliveryFormat.International;
			}
			this.m_client.UseDefaultCredentials = false;
			if (SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled() && this.m_webApp.OutboundMailEnableSsl != null)
			{
				this.m_client.EnableSsl = this.m_webApp.OutboundMailEnableSsl.Value;
			}
			if (SPMailMessageHelper.IsOutboundMailSmtpAuthenticationEnabled() && this.m_webApp.OutboundMailUserName != null)
			{
				try
				{
					this.m_client.Credentials = new NetworkCredential(this.m_webApp.OutboundMailUserName, this.m_webApp.OutboundMailPassword);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35399808U, this.m_ULSCat, ULSTraceLevel.Unexpected, "Couldn't get credentials for SMTP authentication. Sending email using anonymous authentication instead. Exception: {0}", new object[] { ex.ToString() });
				}
			}
			if (SPMailMessageHelper.IsOutboundMailClientCertificateEnabled())
			{
				string outboundMailCertificateThumbprint = webApp.OutboundMailCertificateThumbprint;
				SPSmtpClient.ConfigureClientCertificate(this.m_client, outboundMailCertificateThumbprint, this.m_ULSCat);
			}
			bool flag = SPMailMessageHelper.IsOutboundMailAllowOverrideEnvelopeSenderEnabled();
			if (flag)
			{
				this.m_overrideEnvelopeSender = this.m_webApp.OutboundMailOverrideEnvelopeSender != null && this.m_webApp.OutboundMailOverrideEnvelopeSender.Value;
			}
			if (SPMailMessageHelper.IsTryAlternateSmtpServerEnabled())
			{
				this.m_clientAlt = SPSmtpClient.CreateAlternateSmtpClient(webApp, this.m_ULSCat);
				bool flag2;
				if (flag && SPSmtpClient.Utilities.GetPropertyValueFromWebApplicationPropertyBag<bool>(webApp, "AltOutboundMailOverrideEnvelopeSender", out flag2))
				{
					this.m_overrideEnvelopeSenderAlt = flag2;
				}
			}
			if (flag && !string.IsNullOrEmpty(this.m_webApp.OutboundMailSenderAddress))
			{
				this.m_senderWebApp = new MailAddress(this.m_webApp.OutboundMailSenderAddress);
			}
			if (this.m_site != null)
			{
				if (!string.IsNullOrEmpty(this.m_site.OutgoingEmailAddress))
				{
					this.m_sender = new MailAddress(this.m_site.OutgoingEmailAddress);
				}
			}
			else if (flag)
			{
				this.m_sender = this.m_senderWebApp;
			}
			else if (!string.IsNullOrEmpty(this.m_webApp.OutboundMailSenderAddress))
			{
				this.m_sender = new MailAddress(this.m_webApp.OutboundMailSenderAddress);
			}
			if (!string.IsNullOrEmpty(this.m_webApp.OutboundMailReplyToAddress))
			{
				this.m_replyTo = new MailAddress(this.m_webApp.OutboundMailReplyToAddress);
			}
			if (this.m_sender == null)
			{
				ULS.SendTraceTag(2101277U, this.m_ULSCat, ULSTraceLevel.Monitorable, "Outbound smtp sender is not set.");
			}
		}

		// Token: 0x0600EA47 RID: 59975 RVA: 0x005B9B04 File Offset: 0x005B7D04
		public SPSmtpClient(SPSite site)
			: this(site.WebApplication)
		{
			if (site != null)
			{
				this.m_site = site;
				if (this.m_site.SiteSubscription == null)
				{
					ULS.SendTraceTag(34144901U, this.m_ULSCat, ULSTraceLevel.High, "SPSMTPClient::Site.SiteSubscription is null.");
					return;
				}
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(this.m_site.SiteSubscription, true);
				if (settings == null)
				{
					ULS.SendTraceTag(34144900U, this.m_ULSCat, ULSTraceLevel.High, "SPSMTPClient::SiteSubscription settings are null.");
					return;
				}
				string text;
				settings.TryGetProperty("MailFromAddress", out text);
				if (!string.IsNullOrWhiteSpace(text))
				{
					ULS.SendTraceTag(23422401U, this.m_ULSCat, ULSTraceLevel.Medium, string.Format("SPSMTPClient::TenantFromAddress was set to {0}", text));
					this.m_senderWebApp = new MailAddress(text);
					if ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecatingReplyToAddress)) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DeprecatingReplyToAddress))
					{
						this.m_replyTo = new MailAddress(text);
					}
				}
				string text2;
				settings.TryGetProperty("SmtpServer", out text2);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					if (this.m_client != null)
					{
						ULS.SendTraceTag(23443459U, this.m_ULSCat, ULSTraceLevel.Medium, string.Format("SPSMTPClient::SmtpServer was set to {0}", text2));
						this.m_client.Host = text2;
						return;
					}
					ULS.SendTraceTag(34144899U, this.m_ULSCat, ULSTraceLevel.High, "m_client is null.");
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(34144902U, this.m_ULSCat, ULSTraceLevel.High, "SPSMTPClient::Site is null.");
			}
		}

		// Token: 0x0600EA48 RID: 59976 RVA: 0x005B9C6B File Offset: 0x005B7E6B
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600EA49 RID: 59977 RVA: 0x005B9C74 File Offset: 0x005B7E74
		public void Dispose(bool disposing)
		{
			if (disposing)
			{
				try
				{
					this.m_client.Dispose();
				}
				catch (InvalidOperationException)
				{
				}
				try
				{
					if (this.m_clientAlt != null)
					{
						this.m_clientAlt.Dispose();
					}
				}
				catch (InvalidOperationException)
				{
				}
			}
		}

		// Token: 0x17004795 RID: 18325
		// (get) Token: 0x0600EA4A RID: 59978 RVA: 0x005B9CC8 File Offset: 0x005B7EC8
		public bool CanSend
		{
			get
			{
				return !string.IsNullOrEmpty(this.m_client.Host) && this.m_sender != null;
			}
		}

		// Token: 0x17004796 RID: 18326
		// (get) Token: 0x0600EA4B RID: 59979 RVA: 0x005B9CEA File Offset: 0x005B7EEA
		// (set) Token: 0x0600EA4C RID: 59980 RVA: 0x005B9CF7 File Offset: 0x005B7EF7
		public int Timeout
		{
			get
			{
				return this.m_client.Timeout;
			}
			set
			{
				this.m_client.Timeout = value;
			}
		}

		// Token: 0x17004797 RID: 18327
		// (get) Token: 0x0600EA4D RID: 59981 RVA: 0x005B9D05 File Offset: 0x005B7F05
		internal SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x0600EA4E RID: 59982 RVA: 0x005B9D10 File Offset: 0x005B7F10
		public bool TrySend(MailMessage msg)
		{
			SPSmtpClient.EmailStatusCode emailStatusCode = SPSmtpClient.EmailStatusCode.Undefined;
			return this.TrySend(msg, out emailStatusCode);
		}

		// Token: 0x0600EA4F RID: 59983 RVA: 0x005B9D28 File Offset: 0x005B7F28
		public bool TrySend(MailMessage msg, out SPSmtpClient.EmailStatusCode errorCode)
		{
			ULS.SendTraceTag(6140764U, this.m_ULSCat, ULSTraceLevel.Monitorable, "SPSMTPClient.TrySend::start");
			errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			bool flag = false;
			try
			{
				this.Send(msg);
				flag = true;
				ULS.SendTraceTag(6140765U, this.m_ULSCat, ULSTraceLevel.Monitorable, "SPSMTPClient.TrySend::success");
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SPSMTPClient.TrySend::Exception caught; return value from TrySend will be false.  Exception: {0}", new object[] { ex.ToString() });
				ULS.SendTraceTag(6140766U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
				if (ex.Data.Contains("ErrorCode"))
				{
					errorCode = (SPSmtpClient.EmailStatusCode)Enum.ToObject(typeof(SPSmtpClient.EmailStatusCode), ex.Data["ErrorCode"]);
				}
			}
			return flag;
		}

		// Token: 0x0600EA50 RID: 59984 RVA: 0x005B9DF4 File Offset: 0x005B7FF4
		internal void Send(MailMessage msg)
		{
			ULS.SendTraceTag(5857310U, this.m_ULSCat, ULSTraceLevel.Monitorable, "SPSMTPClient.Send::start");
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSmtpClient", TaggingUtilities.ReserveTag(5587154U), TaggingUtilities.ReserveTag(5587155U), TaggingUtilities.ReserveTag(5587156U), PCID.SendEmailStart, PCID.SendEmailSuccess, SPLogType.Engagement, null))
			{
				string text = null;
				if (msg == null)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Failed sending mail. Email message is null.", new object[0]);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6140767U), text, null);
					ULS.SendTraceTag(6140768U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
					throw new ArgumentNullException("msg", text)
					{
						Data = { 
						{
							"ErrorCode",
							SPSmtpClient.EmailStatusCode.NullEmailMessage
						} }
					};
				}
				if ((msg.To == null || msg.To.Count <= 0) && (msg.Bcc == null || msg.Bcc.Count <= 0) && (msg.CC == null || msg.CC.Count <= 0))
				{
					text = string.Format(CultureInfo.InvariantCulture, "Failed sending mail. Mail Subject: {0}. Error: No Recipients provided.", new object[] { msg.Subject });
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5857311U), text, null);
					ULS.SendTraceTag(5857312U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
					throw new InvalidOperationException(text)
					{
						Data = { 
						{
							"ErrorCode",
							SPSmtpClient.EmailStatusCode.NoRecipient
						} }
					};
				}
				if (!this.CanSend)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Failed sending mail to recipients: {0}. Mail Subject: {1}. Error: Outbound smtp server is not set.", new object[]
					{
						msg.To.ToString(),
						msg.Subject
					});
					ULS.SendTraceTag(2101278U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5587157U), text, null);
					throw new InvalidOperationException(text)
					{
						Data = { 
						{
							"ErrorCode",
							SPSmtpClient.EmailStatusCode.OutboundSmtp
						} }
					};
				}
				bool flag = false;
				int num = 3;
				int num2 = 1;
				while (num2 <= num && !flag)
				{
					bool flag2 = num2 == num && this.CanUseAlternateSmtpClient(msg);
					try
					{
						string text2 = string.Empty;
						if (ULS.ShouldTrace(this.m_ULSCat, ULSTraceLevel.Verbose))
						{
							text2 = " Stack Trace: " + new StackTrace().ToString();
						}
						ULS.SendTraceTag(2434965U, this.m_ULSCat, ULSTraceLevel.Medium, "Beginning attempt {2} to send mail to recipients: {0}. Mail Subject: {1}.{3}", new object[]
						{
							msg.To.ToString(),
							msg.Subject,
							num2,
							text2
						});
						this.SendOnce(msg, flag2);
						ULS.SendTraceTag(2434966U, this.m_ULSCat, ULSTraceLevel.Medium, "Succeeded on attempt {2} to send mail to recipients: {0}. Mail Subject: {1}.{3}", new object[]
						{
							msg.To.ToString(),
							msg.Subject,
							num2,
							text2
						});
						flag = true;
					}
					catch (ArgumentNullException ex)
					{
						text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: ArgumentNullException while sending email: {2}", new object[]
						{
							msg.To.ToString(),
							msg.Subject,
							ex.ToString(),
							num2
						});
						ULS.SendTraceTag(2101279U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
						if (!flag2)
						{
							spreliabilityMonitor.UnexpectedFailure(text, null);
							ex.Data.Add("ErrorCode", SPSmtpClient.EmailStatusCode.UnknownFailure);
							throw;
						}
					}
					catch (ObjectDisposedException ex2)
					{
						text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: ObjectDisposedException while sending email: {2}", new object[]
						{
							msg.To.ToString(),
							msg.Subject,
							ex2.ToString(),
							num2
						});
						ULS.SendTraceTag(2101280U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
						if (!flag2)
						{
							spreliabilityMonitor.UnexpectedFailure(text, null);
							ex2.Data.Add("ErrorCode", SPSmtpClient.EmailStatusCode.UnknownFailure);
							throw ex2;
						}
					}
					catch (InvalidOperationException ex3)
					{
						text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: InvalidOperationException while sending email: {2}", new object[]
						{
							msg.To.ToString(),
							msg.Subject,
							ex3.ToString(),
							num2
						});
						ULS.SendTraceTag(2101281U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
						if (!flag2)
						{
							spreliabilityMonitor.UnexpectedFailure(text, null);
							ex3.Data.Add("ErrorCode", SPSmtpClient.EmailStatusCode.UnknownFailure);
							throw;
						}
					}
					catch (SmtpFailedRecipientsException ex4)
					{
						string text3 = ex4.StatusCode.ToString();
						text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0} with smtp error code {4}. Mail Subject: {1}. Error: SmtpFailedRecipientsException while sending email: {2}", new object[]
						{
							msg.To.ToString(),
							msg.Subject,
							ex4.ToString(),
							num2,
							text3
						});
						ULS.SendTraceTag(2101282U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
						if (ex4.InnerExceptions.Length < 0)
						{
							if (Enum.IsDefined(typeof(SPSmtpClient.EmailStatusCode), text3))
							{
								ex4.Data.Add("ErrorCode", Enum.Parse(typeof(SPSmtpClient.EmailStatusCode), text3));
							}
							else
							{
								ex4.Data.Add("ErrorCode", SPSmtpClient.EmailStatusCode.UnknownFailure);
								ULS.SendTraceTag(21305220U, this.m_ULSCat, ULSTraceLevel.Medium, "SmtpFailedRecipientsException does not have inner exceptions. We could not identify the EmailStatusCode code, falling on unknown.");
							}
						}
						else
						{
							for (int i = 0; i < ex4.InnerExceptions.Length; i++)
							{
								text3 = ex4.InnerExceptions[i].StatusCode.ToString();
								if (Enum.IsDefined(typeof(SPSmtpClient.EmailStatusCode), text3))
								{
									ex4.Data.Add("ErrorCode", Enum.Parse(typeof(SPSmtpClient.EmailStatusCode), text3));
									break;
								}
							}
							if (!ex4.Data.Contains("ErrorCode"))
							{
								ex4.Data.Add("ErrorCode", SPSmtpClient.EmailStatusCode.UnknownFailure);
								ULS.SendTraceTag(21305221U, this.m_ULSCat, ULSTraceLevel.Medium, "SmtpFailedRecipientsException inner exceptions could not identify the EmailStatusCode code, falling on unknown.");
							}
						}
						if (!flag2)
						{
							spreliabilityMonitor.UnexpectedFailure(text, null);
							throw;
						}
					}
					catch (SmtpException ex5)
					{
						text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: SmtpException while sending email: {2}", new object[]
						{
							msg.To.ToString(),
							msg.Subject,
							ex5.ToString(),
							num2
						});
						ULS.SendTraceTag(2101283U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
						string text4 = ex5.StatusCode.ToString();
						if (Enum.IsDefined(typeof(SPSmtpClient.EmailStatusCode), text4))
						{
							ex5.Data.Add("ErrorCode", Enum.Parse(typeof(SPSmtpClient.EmailStatusCode), text4));
						}
						else
						{
							ex5.Data.Add("ErrorCode", SPSmtpClient.EmailStatusCode.UnknownFailure);
						}
						if (!flag2 && num2 >= num)
						{
							spreliabilityMonitor.UnexpectedFailure(text, null);
							throw;
						}
					}
					catch (Exception ex6)
					{
						text = string.Format(CultureInfo.InvariantCulture, "Failed attempt {3} sending mail to recipients: {0}. Mail Subject: {1}. Error: Exception while sending email: {2}", new object[]
						{
							msg.To.ToString(),
							msg.Subject,
							ex6.ToString(),
							num2
						});
						ULS.SendTraceTag(2101312U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
						if (!flag2)
						{
							spreliabilityMonitor.UnexpectedFailure(text, null);
							ex6.Data.Add("ErrorCode", SPSmtpClient.EmailStatusCode.UnknownFailure);
							throw;
						}
					}
					if (!flag2 && !flag && num2 < num)
					{
						ULS.SendTraceTag(2230344U, this.m_ULSCat, ULSTraceLevel.High, "Sleeping before resending mail to recipients: {0}. Mail Subject: {1}.", new object[]
						{
							msg.To.ToString(),
							msg.Subject
						});
						Thread.Sleep(5000);
					}
					num2++;
				}
				if (!flag)
				{
					ULS.SendTraceTag(6140769U, this.m_ULSCat, ULSTraceLevel.Monitorable, text);
					spreliabilityMonitor.UnexpectedFailure(text, null);
					throw new InvalidOperationException(text)
					{
						Data = { 
						{
							"ErrorCode",
							SPSmtpClient.EmailStatusCode.UnknownFailure
						} }
					};
				}
				spreliabilityMonitor.Success(null);
				ULS.SendTraceTag(5857313U, this.m_ULSCat, ULSTraceLevel.Monitorable, "SPSMTPClient.Send::success");
			}
		}

		// Token: 0x0600EA51 RID: 59985 RVA: 0x005BA708 File Offset: 0x005B8908
		private void SendOnce(MailMessage msg, bool useAlternateServer)
		{
			if (msg.From == null || string.IsNullOrEmpty(msg.From.Address))
			{
				msg.From = this.m_sender;
			}
			if (string.Equals(msg.From.Address, this.m_sender.Address, StringComparison.OrdinalIgnoreCase))
			{
				msg.DeliveryNotificationOptions = DeliveryNotificationOptions.Never;
			}
			if (SPKillSwitch.IsActivated(SPSmtpClient.StopEmailSpoofingKillSwitch, "11/14/2015", "StopEmailSpoofing") && msg.ReplyToList.Count == 0 && this.m_replyTo != null)
			{
				msg.ReplyToList.Add(this.m_replyTo);
			}
			msg.BodyEncoding = Encoding.GetEncoding(this.m_webApp.OutboundMailCodePage);
			msg.IsBodyHtml = true;
			SPMailMessageHelper.CreateHeaders(msg);
			string text = string.Empty;
			if (ULS.ShouldTrace(this.m_ULSCat, ULSTraceLevel.Verbose))
			{
				text = " Stack Trace: " + new StackTrace().ToString();
			}
			if (useAlternateServer)
			{
				ULS.SendTraceTag(24924440U, this.m_ULSCat, ULSTraceLevel.Medium, string.Format("SPSMTPClient::FromAddress was set to no-reply@sharepointonline.com for alt smtp.", new object[0]));
				this.m_senderWebApp = new MailAddress("no-reply@sharepointonline.com");
			}
			bool flag = false;
			bool flag2 = false;
			MailAddress mailAddress = null;
			MailAddress mailAddress2 = null;
			if (!SPKillSwitch.IsActivated(SPSmtpClient.StopEmailSpoofingKillSwitch, "11/14/2015", "StopEmailSpoofing"))
			{
				if (this.IsMailMessageEnvelopeSenderAddressCustomized(msg))
				{
					ULS.SendTraceTag(8733001U, this.m_ULSCat, ULSTraceLevel.Monitorable, "Detected an email that overrides the default envelope sender");
					if ((!useAlternateServer && this.m_overrideEnvelopeSender) || (useAlternateServer && this.m_overrideEnvelopeSenderAlt))
					{
						flag = true;
						mailAddress = msg.Sender;
						mailAddress2 = msg.From;
						if (msg.Sender != null)
						{
							msg.Sender = SPMailMessageHelper.NewMailAddressFromAddress(msg.Sender, this.m_senderWebApp.Address);
						}
						msg.From = SPMailMessageHelper.NewMailAddressFromAddress(msg.From, this.m_senderWebApp.Address);
						if (msg.ReplyToList.Count == 0)
						{
							flag2 = true;
							msg.ReplyToList.Add(mailAddress2);
						}
					}
					else
					{
						ULS.SendTraceTag(8942023U, this.m_ULSCat, ULSTraceLevel.Monitorable, "The envelope sender on the email object will not be changed.");
					}
				}
				if (msg.ReplyToList.Count == 0 && this.m_replyTo != null)
				{
					msg.ReplyToList.Add(this.m_replyTo);
				}
			}
			if (!SPKillSwitch.IsActivated(SPSmtpClient.SetTcpKeepAliveForEmailConnectionKillSwitch, "08/22/2016", "Set TCP keep-alive for SMTPClient's Host "))
			{
				try
				{
					ULS.SendTraceTag(19955851U, this.m_ULSCat, ULSTraceLevel.Verbose, "Updating TcpKeepAlive for SMTPClient's Host request. keepAliveTime: '{0}'. keepAliveInterval: '{1}'.", new object[] { 1500, 2000 });
					if (useAlternateServer)
					{
						this.m_clientAlt.ServicePoint.SetTcpKeepAlive(true, 1500, 2000);
					}
					else
					{
						this.m_client.ServicePoint.SetTcpKeepAlive(true, 1500, 2000);
					}
				}
				catch (Exception ex)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Caught Exception attempting to set the TCP keepalive on the connection." + ex.ToString(), new object[0]);
					ULS.SendTraceTag(19955852U, this.m_ULSCat, ULSTraceLevel.Monitorable, text2);
				}
			}
			try
			{
				ULS.SendTraceTag(2434967U, this.m_ULSCat, ULSTraceLevel.Medium, "Attempting to send mail to recipients: {0}. Mail Subject: {1}.{2}", new object[]
				{
					msg.To.ToString(),
					msg.Subject,
					text
				});
				if (useAlternateServer)
				{
					ULS.SendTraceTag(8742980U, this.m_ULSCat, ULSTraceLevel.Monitorable, "Attempting to send email using alternate SMTP server.");
					this.m_clientAlt.Send(msg);
					ULS.SendTraceTag(8742981U, this.m_ULSCat, ULSTraceLevel.Monitorable, "Succeeded sending email using alternate SMTP server.");
				}
				else
				{
					this.m_client.Send(msg);
				}
			}
			finally
			{
				if (!SPKillSwitch.IsActivated(SPSmtpClient.StopEmailSpoofingKillSwitch, "11/14/2015", "StopEmailSpoofing"))
				{
					if (flag)
					{
						msg.Sender = mailAddress;
						msg.From = mailAddress2;
					}
					if (flag2)
					{
						msg.ReplyToList.Clear();
					}
				}
			}
			ULS.SendTraceTag(2434968U, this.m_ULSCat, ULSTraceLevel.Medium, "Succeeded in sending mail to recipients: {0}. Mail Subject: {1}.{2}", new object[]
			{
				msg.To.ToString(),
				msg.Subject,
				text
			});
		}

		// Token: 0x0600EA52 RID: 59986 RVA: 0x005BAB18 File Offset: 0x005B8D18
		private static SmtpClient CreateAlternateSmtpClient(SPWebApplication webApp, ULSCat ulsCat)
		{
			string text;
			SPSmtpClient.Utilities.GetPropertyValueFromWebApplicationPropertyBag<string>(webApp, "AltSmtpServerName", out text);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(8742982U, ulsCat, ULSTraceLevel.Monitorable, "The alternate SMTP server is not set, so a corresponding SMTP client instance will not be created.");
				return null;
			}
			int num = 0;
			int num2;
			if (SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled() && SPSmtpClient.Utilities.GetPropertyValueFromWebApplicationPropertyBag<int>(webApp, "AltOutboundMailPort", out num2) && num2 > 0 && num2 <= 65535)
			{
				num = num2;
			}
			SmtpClient smtpClient;
			if (!SPKillSwitch.IsActivated(SPSmtpClient.SmtpServicePrincipalNameKillSwitch, "09/01/2017", "ODWeb_SmtpAuthentication"))
			{
				smtpClient = new SmtpClient(text, num);
			}
			else
			{
				smtpClient = new SmtpClient();
				smtpClient.Host = text;
				smtpClient.Port = num;
			}
			if (SPMailMessageHelper.IsEAIEnabled())
			{
				smtpClient.DeliveryFormat = SmtpDeliveryFormat.International;
			}
			smtpClient.UseDefaultCredentials = false;
			bool flag;
			if (SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled() && SPSmtpClient.Utilities.GetPropertyValueFromWebApplicationPropertyBag<bool>(webApp, "AltOutboundMailEnableSsl", out flag))
			{
				smtpClient.EnableSsl = flag;
			}
			if (SPMailMessageHelper.IsOutboundMailSmtpAuthenticationEnabled() && webApp.OutboundMailUserName != null)
			{
				try
				{
					smtpClient.Credentials = new NetworkCredential(webApp.OutboundMailUserName, webApp.OutboundMailPassword);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35399809U, ulsCat, ULSTraceLevel.Unexpected, "Couldn't get credentials for SMTP authentication. Sending email using anonymous authentication instead. Exception: {0}", new object[] { ex.ToString() });
				}
			}
			if (SPMailMessageHelper.IsOutboundMailClientCertificateEnabled())
			{
				string text2;
				SPSmtpClient.Utilities.GetPropertyValueFromWebApplicationPropertyBag<string>(webApp, "AltOutboundMailCertificateThumbprint", out text2);
				SPSmtpClient.ConfigureClientCertificate(smtpClient, text2, ulsCat);
			}
			return smtpClient;
		}

		// Token: 0x0600EA53 RID: 59987 RVA: 0x005BAC60 File Offset: 0x005B8E60
		private static void ConfigureClientCertificate(SmtpClient client, string certificateThumbprint, ULSCat ulsCat)
		{
			if (!string.IsNullOrEmpty(certificateThumbprint))
			{
				if (!client.EnableSsl)
				{
					ULS.SendTraceTag(8742983U, ulsCat, ULSTraceLevel.Monitorable, "A client certificate thumbprint is specified in the SMTP settings, but SSL is disabled.  SSL must be enabled to use the client certificate.");
				}
				X509Certificate x509Certificate = SPSmtpClient.Utilities.FindCertificateByThumbprint(StoreName.My, certificateThumbprint);
				if (x509Certificate != null)
				{
					client.ClientCertificates.Add(x509Certificate);
					return;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "SPSmtpClient:: Unable to find a single certificate using thumbprint: {0}.  More than one certificate may have been found.", new object[] { certificateThumbprint });
				ULS.SendTraceTag(8742984U, ulsCat, ULSTraceLevel.Monitorable, text);
			}
		}

		// Token: 0x0600EA54 RID: 59988 RVA: 0x005BACD2 File Offset: 0x005B8ED2
		private bool CanUseAlternateSmtpClient(MailMessage msg)
		{
			return this.m_clientAlt != null && (this.m_overrideEnvelopeSenderAlt || !this.IsMailMessageEnvelopeSenderAddressCustomized(msg));
		}

		// Token: 0x0600EA55 RID: 59989 RVA: 0x005BACF4 File Offset: 0x005B8EF4
		private bool IsMailMessageEnvelopeSenderAddressCustomized(MailMessage msg)
		{
			bool flag = false;
			MailAddress mailAddress = ((msg.Sender != null) ? msg.Sender : msg.From);
			MailAddress mailAddress2 = ((this.m_senderWebApp != null) ? this.m_senderWebApp : this.m_sender);
			if (mailAddress != null && !string.Equals(mailAddress.Address, mailAddress2.Address, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0400930C RID: 37644
		internal const string ErrorCodeKey = "ErrorCode";

		// Token: 0x0400930D RID: 37645
		private ULSCat m_ULSCat = ULSCat.msoulscat_WSS_Email;

		// Token: 0x0400930E RID: 37646
		private static readonly Guid StopEmailSpoofingKillSwitch = new Guid("C5AB2608-66F9-479C-BC9B-6C39C59A869C");

		// Token: 0x0400930F RID: 37647
		private static readonly Guid SetTcpKeepAliveForEmailConnectionKillSwitch = new Guid("4e077676-f8d3-44b0-9f2b-46c56148e715");

		// Token: 0x04009310 RID: 37648
		private static readonly Guid SmtpServicePrincipalNameKillSwitch = new Guid("7DA62817-5BB1-4CC2-8EDF-0F14B88EF8C1");

		// Token: 0x04009311 RID: 37649
		private SPWebApplication m_webApp;

		// Token: 0x04009312 RID: 37650
		private SmtpClient m_client;

		// Token: 0x04009313 RID: 37651
		private bool m_overrideEnvelopeSender;

		// Token: 0x04009314 RID: 37652
		private SmtpClient m_clientAlt;

		// Token: 0x04009315 RID: 37653
		private bool m_overrideEnvelopeSenderAlt;

		// Token: 0x04009316 RID: 37654
		private SPSite m_site;

		// Token: 0x04009317 RID: 37655
		private MailAddress m_sender;

		// Token: 0x04009318 RID: 37656
		private MailAddress m_senderWebApp;

		// Token: 0x04009319 RID: 37657
		private MailAddress m_replyTo;

		// Token: 0x02001687 RID: 5767
		private static class Utilities
		{
			// Token: 0x0600EA57 RID: 59991 RVA: 0x005BAD7C File Offset: 0x005B8F7C
			internal static X509Certificate2 FindCertificateByThumbprint(StoreName storeName, string certificateThumbprint)
			{
				if (string.IsNullOrEmpty(certificateThumbprint))
				{
					throw new ArgumentNullException("certificateThumbprint");
				}
				X509Store x509Store = null;
				X509Certificate2 x509Certificate = null;
				try
				{
					x509Store = new X509Store(storeName, StoreLocation.LocalMachine);
					x509Store.Open(OpenFlags.ReadOnly);
					X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, certificateThumbprint, false);
					if (x509Certificate2Collection != null && x509Certificate2Collection.Count == 1)
					{
						x509Certificate = new X509Certificate2(x509Certificate2Collection[0]);
					}
				}
				catch (CryptographicException)
				{
				}
				finally
				{
					if (x509Store != null)
					{
						x509Store.Close();
					}
				}
				return x509Certificate;
			}

			// Token: 0x0600EA58 RID: 59992 RVA: 0x005BAE08 File Offset: 0x005B9008
			internal static bool GetPropertyValueFromWebApplicationPropertyBag<T>(SPWebApplication webApplication, string key, out T propertyValue)
			{
				bool flag = false;
				propertyValue = default(T);
				if (webApplication.Properties != null && webApplication.Properties.ContainsKey(key) && webApplication.Properties[key] is T)
				{
					propertyValue = (T)((object)webApplication.Properties[key]);
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x02001688 RID: 5768
		internal enum EmailStatusCode
		{
			// Token: 0x0400931B RID: 37659
			Undefined = -1,
			// Token: 0x0400931C RID: 37660
			UnknownFailure = -2,
			// Token: 0x0400931D RID: 37661
			NullEmailMessage = 1,
			// Token: 0x0400931E RID: 37662
			NoRecipient,
			// Token: 0x0400931F RID: 37663
			OutboundSmtp,
			// Token: 0x04009320 RID: 37664
			NonSetReceipentAddress,
			// Token: 0x04009321 RID: 37665
			SyntaxError,
			// Token: 0x04009322 RID: 37666
			BadCommandSequence,
			// Token: 0x04009323 RID: 37667
			ClientNotPermitted,
			// Token: 0x04009324 RID: 37668
			GeneralFailure,
			// Token: 0x04009325 RID: 37669
			InsufficientStorage,
			// Token: 0x04009326 RID: 37670
			MailboxBusy,
			// Token: 0x04009327 RID: 37671
			MailboxNameNotAllowed,
			// Token: 0x04009328 RID: 37672
			MailboxUnavailable,
			// Token: 0x04009329 RID: 37673
			ServiceClosingTransmissionChannel,
			// Token: 0x0400932A RID: 37674
			ServiceNotAvailable,
			// Token: 0x0400932B RID: 37675
			UserNotLocalTryAlternatePath,
			// Token: 0x0400932C RID: 37676
			UserNotLocalWillForward
		}
	}
}

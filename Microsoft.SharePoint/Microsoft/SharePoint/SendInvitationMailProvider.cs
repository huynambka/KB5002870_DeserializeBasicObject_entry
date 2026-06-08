using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020011EC RID: 4588
	internal static class SendInvitationMailProvider
	{
		// Token: 0x17003719 RID: 14105
		// (get) Token: 0x0600B6F2 RID: 46834 RVA: 0x0049722D File Offset: 0x0049542D
		internal static ISendInvitationMail InvitationMailSender
		{
			get
			{
				if (!SendInvitationMailProvider.invitationMailSenderLoaded)
				{
					SendInvitationMailProvider.Load();
					SendInvitationMailProvider.invitationMailSenderLoaded = true;
				}
				return SendInvitationMailProvider.invitationMailSender;
			}
		}

		// Token: 0x0600B6F3 RID: 46835 RVA: 0x00497248 File Offset: 0x00495448
		private static string GetConfigData(string key)
		{
			string text = ConfigurationManager.AppSettings[key];
			if (text != null)
			{
				text = text.Trim();
				ULS.SendTraceTag(2430930U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider.GetConfigData found value '{0}' for key '{1}'", new object[] { text, key });
			}
			return text;
		}

		// Token: 0x0600B6F4 RID: 46836 RVA: 0x00497294 File Offset: 0x00495494
		private static void Load()
		{
			string configData = SendInvitationMailProvider.GetConfigData("QuickShare_SharingProvider");
			if (string.IsNullOrEmpty(configData))
			{
				ULS.SendTraceTag(2430931U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider.GetConfigData returned an empty value for the mail provider key");
				return;
			}
			string[] array = configData.Split(new char[] { ',' }, 2);
			if (array.Length != 2)
			{
				ULS.SendTraceTag(2430932U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider.GetConfigData returned an invalid value for the mail provider key");
				return;
			}
			SendInvitationMailProvider.invitationMailSender = SendInvitationMailProvider.LoadProvider(array[1], array[0]);
		}

		// Token: 0x0600B6F5 RID: 46837 RVA: 0x00497310 File Offset: 0x00495510
		private static ISendInvitationMail LoadProvider(string assemblyNameFQ, string classNameFQ)
		{
			ISendInvitationMail sendInvitationMail = null;
			if (!string.IsNullOrEmpty(assemblyNameFQ) && !string.IsNullOrEmpty(classNameFQ))
			{
				ULS.SendTraceTag(2430933U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider.LoadProvider is creating an instance of mail provider '{0}' in assembly '{1}'", new object[] { classNameFQ, assemblyNameFQ });
				try
				{
					Assembly assembly = Assembly.Load(assemblyNameFQ);
					if (assembly != null)
					{
						object obj = assembly.CreateInstance(classNameFQ);
						if (obj != null)
						{
							sendInvitationMail = new SendInvitationMailProvider.InvitationMailSenderProxy(obj);
							ULS.SendTraceTag(2430934U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider.LoadProvider created an instance of the mail provider");
						}
						else
						{
							ULS.SendTraceTag(2430935U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider.LoadProvider could not create an instance of the mail provider");
						}
					}
					else
					{
						ULS.SendTraceTag(2430936U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider.LoadProvider could not load the mail provider's assembly");
					}
					return sendInvitationMail;
				}
				catch (IOException ex)
				{
					ULS.SendTraceTag(1370053U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendInvitationMailProvider:LoadProvider failed exception:" + ex.Message);
					return sendInvitationMail;
				}
				catch (BadImageFormatException ex2)
				{
					ULS.SendTraceTag(1370054U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendInvitationMailProvider:LoadProvider failed exception:" + ex2.Message);
					return sendInvitationMail;
				}
				catch (MissingMethodException ex3)
				{
					ULS.SendTraceTag(1370055U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendInvitationMailProvider:LoadProvider failed exception:" + ex3.Message);
					return sendInvitationMail;
				}
				catch (TargetInvocationException ex4)
				{
					ULS.SendTraceTag(2414681U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider:LoadProvider failed exception:" + ex4.Message);
					return sendInvitationMail;
				}
			}
			ULS.SendTraceTag(2430937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider.LoadProvider received empty assembly or class name");
			return sendInvitationMail;
		}

		// Token: 0x04006BB7 RID: 27575
		private const string QuickShareSharingProviderKey = "QuickShare_SharingProvider";

		// Token: 0x04006BB8 RID: 27576
		private const string BccExternalSharingInvitationsListPropertyName = "BccExternalSharingInvitationsList";

		// Token: 0x04006BB9 RID: 27577
		private const string BccExternalSharingInvitationsPropertyName = "BccExternalSharingInvitations";

		// Token: 0x04006BBA RID: 27578
		private static ISendInvitationMail invitationMailSender;

		// Token: 0x04006BBB RID: 27579
		private static bool invitationMailSenderLoaded;

		// Token: 0x04006BBC RID: 27580
		private static readonly Guid CheckBccExternalSharingInvitationsKillSwitch = new Guid("14AB4D06-5F9E-41DA-800A-C49BB4C0EB90");

		// Token: 0x04006BBD RID: 27581
		private static readonly Guid SetEmailEncodingKillSwitch = new Guid("42CF9047-ADAD-43AB-A566-D9CE30CD8788");

		// Token: 0x020011ED RID: 4589
		internal class InvitationMailSenderProxy : ISendInvitationMail
		{
			// Token: 0x1700371A RID: 14106
			// (get) Token: 0x0600B6F7 RID: 46839 RVA: 0x004974D0 File Offset: 0x004956D0
			// (set) Token: 0x0600B6F8 RID: 46840 RVA: 0x004974D8 File Offset: 0x004956D8
			public SPWeb CurrentWeb { get; set; }

			// Token: 0x0600B6F9 RID: 46841 RVA: 0x004974E4 File Offset: 0x004956E4
			public InvitationMailSenderProxy(object mailSender)
			{
				this.mailSender = mailSender;
				Type type = mailSender.GetType();
				this.sendAnonymousItemSharingMailMethod = type.GetMethod("SendAnonymousItemSharingMail", SendInvitationMailProvider.InvitationMailSenderProxy.SendAnonymousItemSharingMailParameterTypes);
				this.sendAuthenticatedItemSharingMailMethod = type.GetMethod("SendAuthenticatedItemSharingMail", SendInvitationMailProvider.InvitationMailSenderProxy.SendAuthenticatedItemSharingMailParameterTypes);
				this.sendSiteSharingMailMethod = type.GetMethod("SendSiteSharingMail", SendInvitationMailProvider.InvitationMailSenderProxy.SendSiteSharingMailParameterTypes);
			}

			// Token: 0x0600B6FA RID: 46842 RVA: 0x00497568 File Offset: 0x00495768
			public bool SendAnonymousItemSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string itemName, string anonymousItemLink, string authenticatedItemLink, out SPSmtpClient.EmailStatusCode errorCode)
			{
				errorCode = SPSmtpClient.EmailStatusCode.Undefined;
				ULS.SendTraceTag(19678357U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendSiteSharingMail: Sending email through EOP.");
				string text = Path.Combine("Template\\layouts", CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), "ExtShareItemTemplate.htm");
				ULS.SendTraceTag(22157511U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider::SendAnonymousItemSharingMail: Local ItemTemplate path is '{0}' with thread locale '{1}' versus current UI locale '{2}',", new object[]
				{
					text,
					Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
					CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture)
				});
				SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate shareTemplate = new SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder().SharedLink(anonymousItemLink).SignInLink(authenticatedItemLink).Logos(this.TemplateLogos)
					.WelcomeMsg(message)
					.SignIn(false)
					.Web(this.CurrentWeb)
					.TemplateSharedProperties(new Dictionary<string, string>
					{
						{ "invitername", inviterName },
						{ "inviteremail", inviterEmail },
						{ "inviteeemail", inviteeEmail },
						{ "itemname", itemName },
						{ "TemplateName", text }
					})
					.Build();
				return this.SendEmailForTemplate(shareTemplate, out errorCode);
			}

			// Token: 0x0600B6FB RID: 46843 RVA: 0x004976A8 File Offset: 0x004958A8
			public bool SendAuthenticatedItemSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string itemName, string authenticatedItemLink, out SPSmtpClient.EmailStatusCode errorCode)
			{
				errorCode = SPSmtpClient.EmailStatusCode.Undefined;
				ULS.SendTraceTag(19678358U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendItemSharingMail: Sending email through EOP.");
				string text = Path.Combine("Template\\layouts", CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), "ExtShareItemTemplate.htm");
				ULS.SendTraceTag(22157513U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider::SendAuthenticatedItemSharingMail: Local ItemTemplate path is '{0}' with thread locale '{1}' versus current UI locale '{2}',", new object[]
				{
					text,
					Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
					CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture)
				});
				SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate shareTemplate = new SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder().SharedLink(authenticatedItemLink).Logos(this.TemplateLogos).WelcomeMsg(message)
					.Web(this.CurrentWeb)
					.TemplateSharedProperties(new Dictionary<string, string>
					{
						{ "invitername", inviterName },
						{ "inviteremail", inviterEmail },
						{ "inviteeemail", inviteeEmail },
						{ "itemname", itemName },
						{ "TemplateName", text }
					})
					.Build();
				return this.SendEmailForTemplate(shareTemplate, out errorCode);
			}

			// Token: 0x0600B6FC RID: 46844 RVA: 0x004977DC File Offset: 0x004959DC
			public bool SendSiteSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string siteName, string authenticatedSiteLink, out SPSmtpClient.EmailStatusCode errorCode)
			{
				errorCode = SPSmtpClient.EmailStatusCode.Undefined;
				string text = Path.Combine("Template\\layouts", CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), "ExtShareSiteTemplate.htm");
				ULS.SendTraceTag(22157516U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider::SendSiteSharingMail: Local SiteTemplate path is '{0}' with thread locale '{1}' versus current UI locale '{2}',", new object[]
				{
					text,
					Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
					CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture)
				});
				SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate shareTemplate = new SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder().SharedLink(authenticatedSiteLink).Logos(this.TemplateLogos).WelcomeMsg(message)
					.Web(this.CurrentWeb)
					.TemplateSharedProperties(new Dictionary<string, string>
					{
						{ "invitername", inviterName },
						{ "inviteremail", inviterEmail },
						{ "inviteeemail", inviteeEmail },
						{ "itemname", siteName },
						{ "TemplateName", text }
					})
					.Build();
				return this.SendEmailForTemplate(shareTemplate, out errorCode);
			}

			// Token: 0x0600B6FD RID: 46845 RVA: 0x004978F8 File Offset: 0x00495AF8
			internal bool SendEmailForTemplate(SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate shareTemplate, out SPSmtpClient.EmailStatusCode errorCode)
			{
				string[] bccListForEmailSharing = SendInvitationMailProvider.InvitationMailSenderProxy.GetBccListForEmailSharing();
				string[] array = ((!string.IsNullOrEmpty(shareTemplate.TemplateSharedProperties["inviteremail"])) ? new string[] { shareTemplate.TemplateSharedProperties["inviteremail"] } : null);
				ULS.SendTraceTag(22157517U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendInvitationMailProvider::SendEmailForTemplate: for templatename '{0}'.", new object[] { shareTemplate.TemplateSharedProperties["TemplateName"] });
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(shareTemplate.TemplateSharedProperties["TemplateName"], 15);
				ULS.SendTraceTag(22095775U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Template used in SendEmailForTemplate is {0} and UI Culture is {1}.", new object[]
				{
					versionedGenericSetupPath,
					CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture)
				});
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"invitername",
						shareTemplate.TemplateSharedProperties["invitername"]
					},
					{
						"inviteeemail",
						shareTemplate.TemplateSharedProperties["inviteeemail"]
					},
					{
						"itemname",
						shareTemplate.TemplateSharedProperties["itemname"]
					},
					{ "filelink", shareTemplate.SharedLink },
					{ "signlink", shareTemplate.SignInLink },
					{ "welcomemsg", shareTemplate.WelcomeMsg },
					{ "TemplateName", versionedGenericSetupPath },
					{
						"subject",
						string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalSharingTemplateSub", new object[0]), new object[]
						{
							shareTemplate.TemplateSharedProperties["invitername"],
							shareTemplate.TemplateSharedProperties["itemname"]
						})
					},
					{
						"invitormsg",
						string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalSharingTemplateMsg", new object[0]), new object[] { shareTemplate.TemplateSharedProperties["invitername"] })
					},
					{
						"signin",
						shareTemplate.SignIn ? "block" : "none"
					},
					{
						"msftlogo",
						shareTemplate.Web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(shareTemplate.Web) + shareTemplate.Logos[0])
					},
					{
						"whitelogo",
						shareTemplate.Web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(shareTemplate.Web) + shareTemplate.Logos[1])
					},
					{
						"ReceipentAddress",
						shareTemplate.TemplateSharedProperties["inviteeemail"]
					}
				};
				if (!SPKillSwitch.IsActivated(SendInvitationMailProvider.SetEmailEncodingKillSwitch, "10/4/2017", "Set email encoding killswitch."))
				{
					dictionary["itemname"] = HttpUtility.HtmlEncode(dictionary["itemname"]);
					dictionary["welcomemsg"] = HttpUtility.HtmlEncode(dictionary["welcomemsg"]);
				}
				SPSharingEmailHelper.UpdateTemplateNotification(dictionary);
				return SPSharingEmailHelper.SendNotificationForTemplate(shareTemplate.Web, dictionary, out errorCode, bccListForEmailSharing, array);
			}

			// Token: 0x0600B6FE RID: 46846 RVA: 0x00497C20 File Offset: 0x00495E20
			internal static string[] GetBccListForEmailSharing()
			{
				string[] array = null;
				if (!SPContext.IsCurrentContextInitialized || SPContext.Current == null)
				{
					ULS.SendTraceTag(19678360U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider-GetBccListForEmailSharing: current context not initialized or SPContext.Current is null");
				}
				else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AuthZenBCCUseSubscriptionSettingsCache))
				{
					ULS.SendTraceTag(19678361U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider-BccExternalSharingInvitations is not enabled.");
				}
				else
				{
					SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
					bool flag = false;
					if (!SPKillSwitch.IsActivated(SendInvitationMailProvider.CheckBccExternalSharingInvitationsKillSwitch, "11-10-2017", "Check BccExternalSharingInvitations killswitch"))
					{
						SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(siteSubscription, "BccExternalSharingInvitations", out flag, null);
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						string text;
						SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(siteSubscription, "BccExternalSharingInvitationsList", out text);
						if (string.IsNullOrWhiteSpace(text))
						{
							ULS.SendTraceTag(19678362U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider-BccExternalSharingInvitations is enabled but BccExternalSharingInvitationsList is empty.");
						}
						else
						{
							array = text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
							if (array == null || array.Length == 0)
							{
								ULS.SendTraceTag(19678363U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider-BccExternalSharingInvitationsList '{0}' does not contain any items.", new object[] { text });
							}
						}
					}
					else
					{
						ULS.SendTraceTag(25298514U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider-BccExternalSharingInvitations is not enabled.");
					}
				}
				return array;
			}

			// Token: 0x04006BBE RID: 27582
			private const string SendAnonymousItemSharingMailMethodName = "SendAnonymousItemSharingMail";

			// Token: 0x04006BBF RID: 27583
			private const string SendAuthenticatedItemSharingMailMethodName = "SendAuthenticatedItemSharingMail";

			// Token: 0x04006BC0 RID: 27584
			private const string SendSiteSharingMailMethodName = "SendSiteSharingMail";

			// Token: 0x04006BC1 RID: 27585
			private string[] TemplateLogos = new string[] { "/images/ExternalSharingMsftLogo.png", "/images/ExternalSharingWhiteLogo.png" };

			// Token: 0x04006BC2 RID: 27586
			private static Type[] SendAnonymousItemSharingMailParameterTypes = new Type[]
			{
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(SPSmtpClient.EmailStatusCode)
			};

			// Token: 0x04006BC3 RID: 27587
			private static Type[] SendAuthenticatedItemSharingMailParameterTypes = new Type[]
			{
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(SPSmtpClient.EmailStatusCode)
			};

			// Token: 0x04006BC4 RID: 27588
			private static Type[] SendSiteSharingMailParameterTypes = new Type[]
			{
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(SPSmtpClient.EmailStatusCode)
			};

			// Token: 0x04006BC5 RID: 27589
			private readonly object mailSender;

			// Token: 0x04006BC6 RID: 27590
			private readonly MethodInfo sendAnonymousItemSharingMailMethod;

			// Token: 0x04006BC7 RID: 27591
			private readonly MethodInfo sendAuthenticatedItemSharingMailMethod;

			// Token: 0x04006BC8 RID: 27592
			private readonly MethodInfo sendSiteSharingMailMethod;

			// Token: 0x020011EE RID: 4590
			internal class ShareTemplate
			{
				// Token: 0x1700371B RID: 14107
				// (get) Token: 0x0600B700 RID: 46848 RVA: 0x00497EA6 File Offset: 0x004960A6
				// (set) Token: 0x0600B701 RID: 46849 RVA: 0x00497EAE File Offset: 0x004960AE
				internal SPWeb Web { get; private set; }

				// Token: 0x1700371C RID: 14108
				// (get) Token: 0x0600B702 RID: 46850 RVA: 0x00497EB7 File Offset: 0x004960B7
				// (set) Token: 0x0600B703 RID: 46851 RVA: 0x00497EBF File Offset: 0x004960BF
				internal Dictionary<string, string> TemplateSharedProperties { get; private set; }

				// Token: 0x1700371D RID: 14109
				// (get) Token: 0x0600B704 RID: 46852 RVA: 0x00497EC8 File Offset: 0x004960C8
				// (set) Token: 0x0600B705 RID: 46853 RVA: 0x00497ED0 File Offset: 0x004960D0
				internal string SharedLink { get; private set; }

				// Token: 0x1700371E RID: 14110
				// (get) Token: 0x0600B706 RID: 46854 RVA: 0x00497ED9 File Offset: 0x004960D9
				// (set) Token: 0x0600B707 RID: 46855 RVA: 0x00497EE1 File Offset: 0x004960E1
				internal string SignInLink { get; private set; }

				// Token: 0x1700371F RID: 14111
				// (get) Token: 0x0600B708 RID: 46856 RVA: 0x00497EEA File Offset: 0x004960EA
				// (set) Token: 0x0600B709 RID: 46857 RVA: 0x00497EF2 File Offset: 0x004960F2
				internal bool SignIn { get; private set; }

				// Token: 0x17003720 RID: 14112
				// (get) Token: 0x0600B70A RID: 46858 RVA: 0x00497EFB File Offset: 0x004960FB
				// (set) Token: 0x0600B70B RID: 46859 RVA: 0x00497F03 File Offset: 0x00496103
				internal string WelcomeMsg { get; private set; }

				// Token: 0x17003721 RID: 14113
				// (get) Token: 0x0600B70C RID: 46860 RVA: 0x00497F0C File Offset: 0x0049610C
				// (set) Token: 0x0600B70D RID: 46861 RVA: 0x00497F14 File Offset: 0x00496114
				internal string[] Logos { get; private set; }

				// Token: 0x020011EF RID: 4591
				internal class ShareTemplateBuilder
				{
					// Token: 0x0600B70F RID: 46863 RVA: 0x00497F25 File Offset: 0x00496125
					internal SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder SignInLink(string value)
					{
						this.signinLink = value;
						return this;
					}

					// Token: 0x0600B710 RID: 46864 RVA: 0x00497F2F File Offset: 0x0049612F
					internal SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder SharedLink(string value)
					{
						this.sharedLink = value;
						return this;
					}

					// Token: 0x0600B711 RID: 46865 RVA: 0x00497F39 File Offset: 0x00496139
					internal SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder WelcomeMsg(string value)
					{
						this.welcomeMsg = value;
						return this;
					}

					// Token: 0x0600B712 RID: 46866 RVA: 0x00497F43 File Offset: 0x00496143
					internal SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder Logos(string[] value)
					{
						this.logos = value;
						return this;
					}

					// Token: 0x0600B713 RID: 46867 RVA: 0x00497F4D File Offset: 0x0049614D
					internal SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder SignIn(bool value)
					{
						this.signIn = value;
						return this;
					}

					// Token: 0x0600B714 RID: 46868 RVA: 0x00497F57 File Offset: 0x00496157
					internal SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder Web(SPWeb value)
					{
						this.web = value;
						return this;
					}

					// Token: 0x0600B715 RID: 46869 RVA: 0x00497F61 File Offset: 0x00496161
					internal SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate.ShareTemplateBuilder TemplateSharedProperties(Dictionary<string, string> value)
					{
						this.templateSharedProperties = value;
						return this;
					}

					// Token: 0x0600B716 RID: 46870 RVA: 0x00497F6C File Offset: 0x0049616C
					internal SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate Build()
					{
						return new SendInvitationMailProvider.InvitationMailSenderProxy.ShareTemplate
						{
							SharedLink = this.sharedLink,
							SignInLink = this.signinLink,
							WelcomeMsg = this.welcomeMsg,
							SignIn = this.signIn,
							Logos = this.logos,
							Web = this.web,
							TemplateSharedProperties = this.templateSharedProperties
						};
					}

					// Token: 0x04006BD1 RID: 27601
					private Dictionary<string, string> templateSharedProperties;

					// Token: 0x04006BD2 RID: 27602
					private string sharedLink;

					// Token: 0x04006BD3 RID: 27603
					private string signinLink;

					// Token: 0x04006BD4 RID: 27604
					private string[] logos;

					// Token: 0x04006BD5 RID: 27605
					private string welcomeMsg;

					// Token: 0x04006BD6 RID: 27606
					private bool signIn;

					// Token: 0x04006BD7 RID: 27607
					private SPWeb web;
				}
			}
		}
	}
}

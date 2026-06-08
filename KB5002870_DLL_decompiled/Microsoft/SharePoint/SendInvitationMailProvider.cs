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

namespace Microsoft.SharePoint;

internal static class SendInvitationMailProvider
{
	internal class InvitationMailSenderProxy : ISendInvitationMail
	{
		internal class ShareTemplate
		{
			internal class ShareTemplateBuilder
			{
				private Dictionary<string, string> templateSharedProperties;

				private string sharedLink;

				private string signinLink;

				private string[] logos;

				private string welcomeMsg;

				private bool signIn;

				private SPWeb web;

				internal ShareTemplateBuilder SignInLink(string value)
				{
					signinLink = value;
					return this;
				}

				internal ShareTemplateBuilder SharedLink(string value)
				{
					sharedLink = value;
					return this;
				}

				internal ShareTemplateBuilder WelcomeMsg(string value)
				{
					welcomeMsg = value;
					return this;
				}

				internal ShareTemplateBuilder Logos(string[] value)
				{
					logos = value;
					return this;
				}

				internal ShareTemplateBuilder SignIn(bool value)
				{
					signIn = value;
					return this;
				}

				internal ShareTemplateBuilder Web(SPWeb value)
				{
					web = value;
					return this;
				}

				internal ShareTemplateBuilder TemplateSharedProperties(Dictionary<string, string> value)
				{
					templateSharedProperties = value;
					return this;
				}

				internal ShareTemplate Build()
				{
					ShareTemplate shareTemplate = new ShareTemplate();
					shareTemplate.SharedLink = sharedLink;
					shareTemplate.SignInLink = signinLink;
					shareTemplate.WelcomeMsg = welcomeMsg;
					shareTemplate.SignIn = signIn;
					shareTemplate.Logos = logos;
					shareTemplate.Web = web;
					shareTemplate.TemplateSharedProperties = templateSharedProperties;
					return shareTemplate;
				}
			}

			internal SPWeb Web { get; private set; }

			internal Dictionary<string, string> TemplateSharedProperties { get; private set; }

			internal string SharedLink { get; private set; }

			internal string SignInLink { get; private set; }

			internal bool SignIn { get; private set; }

			internal string WelcomeMsg { get; private set; }

			internal string[] Logos { get; private set; }
		}

		private const string SendAnonymousItemSharingMailMethodName = "SendAnonymousItemSharingMail";

		private const string SendAuthenticatedItemSharingMailMethodName = "SendAuthenticatedItemSharingMail";

		private const string SendSiteSharingMailMethodName = "SendSiteSharingMail";

		private string[] TemplateLogos = new string[2] { "/images/ExternalSharingMsftLogo.png", "/images/ExternalSharingWhiteLogo.png" };

		private static Type[] SendAnonymousItemSharingMailParameterTypes = new Type[8]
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

		private static Type[] SendAuthenticatedItemSharingMailParameterTypes = new Type[7]
		{
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(SPSmtpClient.EmailStatusCode)
		};

		private static Type[] SendSiteSharingMailParameterTypes = new Type[7]
		{
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(SPSmtpClient.EmailStatusCode)
		};

		private readonly object mailSender;

		private readonly MethodInfo sendAnonymousItemSharingMailMethod;

		private readonly MethodInfo sendAuthenticatedItemSharingMailMethod;

		private readonly MethodInfo sendSiteSharingMailMethod;

		public SPWeb CurrentWeb { get; set; }

		public InvitationMailSenderProxy(object mailSender)
		{
			this.mailSender = mailSender;
			Type type = mailSender.GetType();
			sendAnonymousItemSharingMailMethod = type.GetMethod("SendAnonymousItemSharingMail", SendAnonymousItemSharingMailParameterTypes);
			sendAuthenticatedItemSharingMailMethod = type.GetMethod("SendAuthenticatedItemSharingMail", SendAuthenticatedItemSharingMailParameterTypes);
			sendSiteSharingMailMethod = type.GetMethod("SendSiteSharingMail", SendSiteSharingMailParameterTypes);
		}

		public bool SendAnonymousItemSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string itemName, string anonymousItemLink, string authenticatedItemLink, out SPSmtpClient.EmailStatusCode errorCode)
		{
			errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			ULS.SendTraceTag(19678357u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendSiteSharingMail: Sending email through EOP.");
			string text = Path.Combine("Template\\layouts", CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), "ExtShareItemTemplate.htm");
			ULS.SendTraceTag(22157511u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider::SendAnonymousItemSharingMail: Local ItemTemplate path is '{0}' with thread locale '{1}' versus current UI locale '{2}',", text, Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
			ShareTemplate shareTemplate = new ShareTemplate.ShareTemplateBuilder().SharedLink(anonymousItemLink).SignInLink(authenticatedItemLink).Logos(TemplateLogos)
				.WelcomeMsg(message)
				.SignIn(value: false)
				.Web(CurrentWeb)
				.TemplateSharedProperties(new Dictionary<string, string>
				{
					{ "invitername", inviterName },
					{ "inviteremail", inviterEmail },
					{ "inviteeemail", inviteeEmail },
					{ "itemname", itemName },
					{ "TemplateName", text }
				})
				.Build();
			return SendEmailForTemplate(shareTemplate, out errorCode);
		}

		public bool SendAuthenticatedItemSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string itemName, string authenticatedItemLink, out SPSmtpClient.EmailStatusCode errorCode)
		{
			errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			ULS.SendTraceTag(19678358u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendItemSharingMail: Sending email through EOP.");
			string text = Path.Combine("Template\\layouts", CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), "ExtShareItemTemplate.htm");
			ULS.SendTraceTag(22157513u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider::SendAuthenticatedItemSharingMail: Local ItemTemplate path is '{0}' with thread locale '{1}' versus current UI locale '{2}',", text, Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
			ShareTemplate shareTemplate = new ShareTemplate.ShareTemplateBuilder().SharedLink(authenticatedItemLink).Logos(TemplateLogos).WelcomeMsg(message)
				.Web(CurrentWeb)
				.TemplateSharedProperties(new Dictionary<string, string>
				{
					{ "invitername", inviterName },
					{ "inviteremail", inviterEmail },
					{ "inviteeemail", inviteeEmail },
					{ "itemname", itemName },
					{ "TemplateName", text }
				})
				.Build();
			return SendEmailForTemplate(shareTemplate, out errorCode);
		}

		public bool SendSiteSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string siteName, string authenticatedSiteLink, out SPSmtpClient.EmailStatusCode errorCode)
		{
			errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			string text = Path.Combine("Template\\layouts", CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), "ExtShareSiteTemplate.htm");
			ULS.SendTraceTag(22157516u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider::SendSiteSharingMail: Local SiteTemplate path is '{0}' with thread locale '{1}' versus current UI locale '{2}',", text, Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
			ShareTemplate shareTemplate = new ShareTemplate.ShareTemplateBuilder().SharedLink(authenticatedSiteLink).Logos(TemplateLogos).WelcomeMsg(message)
				.Web(CurrentWeb)
				.TemplateSharedProperties(new Dictionary<string, string>
				{
					{ "invitername", inviterName },
					{ "inviteremail", inviterEmail },
					{ "inviteeemail", inviteeEmail },
					{ "itemname", siteName },
					{ "TemplateName", text }
				})
				.Build();
			return SendEmailForTemplate(shareTemplate, out errorCode);
		}

		internal bool SendEmailForTemplate(ShareTemplate shareTemplate, out SPSmtpClient.EmailStatusCode errorCode)
		{
			string[] bccListForEmailSharing = GetBccListForEmailSharing();
			string[] ccList = ((!string.IsNullOrEmpty(shareTemplate.TemplateSharedProperties["inviteremail"])) ? new string[1] { shareTemplate.TemplateSharedProperties["inviteremail"] } : null);
			ULS.SendTraceTag(22157517u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendInvitationMailProvider::SendEmailForTemplate: for templatename '{0}'.", shareTemplate.TemplateSharedProperties["TemplateName"]);
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(shareTemplate.TemplateSharedProperties["TemplateName"], 15);
			ULS.SendTraceTag(22095775u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Template used in SendEmailForTemplate is {0} and UI Culture is {1}.", versionedGenericSetupPath, CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("invitername", shareTemplate.TemplateSharedProperties["invitername"]);
			dictionary.Add("inviteeemail", shareTemplate.TemplateSharedProperties["inviteeemail"]);
			dictionary.Add("itemname", shareTemplate.TemplateSharedProperties["itemname"]);
			dictionary.Add("filelink", shareTemplate.SharedLink);
			dictionary.Add("signlink", shareTemplate.SignInLink);
			dictionary.Add("welcomemsg", shareTemplate.WelcomeMsg);
			dictionary.Add("TemplateName", versionedGenericSetupPath);
			dictionary.Add("subject", string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalSharingTemplateSub"), new object[2]
			{
				shareTemplate.TemplateSharedProperties["invitername"],
				shareTemplate.TemplateSharedProperties["itemname"]
			}));
			dictionary.Add("invitormsg", string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalSharingTemplateMsg"), new object[1] { shareTemplate.TemplateSharedProperties["invitername"] }));
			dictionary.Add("signin", shareTemplate.SignIn ? "block" : "none");
			dictionary.Add("msftlogo", shareTemplate.Web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(shareTemplate.Web) + shareTemplate.Logos[0]));
			dictionary.Add("whitelogo", shareTemplate.Web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(shareTemplate.Web) + shareTemplate.Logos[1]));
			dictionary.Add("ReceipentAddress", shareTemplate.TemplateSharedProperties["inviteeemail"]);
			Dictionary<string, string> dictionary2 = dictionary;
			if (!SPKillSwitch.IsActivated(SetEmailEncodingKillSwitch, "10/4/2017", "Set email encoding killswitch."))
			{
				dictionary2["itemname"] = HttpUtility.HtmlEncode(dictionary2["itemname"]);
				dictionary2["welcomemsg"] = HttpUtility.HtmlEncode(dictionary2["welcomemsg"]);
			}
			SPSharingEmailHelper.UpdateTemplateNotification(dictionary2);
			return SPSharingEmailHelper.SendNotificationForTemplate(shareTemplate.Web, dictionary2, out errorCode, bccListForEmailSharing, ccList);
		}

		internal static string[] GetBccListForEmailSharing()
		{
			string[] array = null;
			if (!SPContext.IsCurrentContextInitialized || SPContext.Current == null)
			{
				ULS.SendTraceTag(19678360u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider-GetBccListForEmailSharing: current context not initialized or SPContext.Current is null");
			}
			else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AuthZenBCCUseSubscriptionSettingsCache))
			{
				ULS.SendTraceTag(19678361u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider-BccExternalSharingInvitations is not enabled.");
			}
			else
			{
				SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
				bool propertyValue = false;
				if (!SPKillSwitch.IsActivated(CheckBccExternalSharingInvitationsKillSwitch, "11-10-2017", "Check BccExternalSharingInvitations killswitch"))
				{
					SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(siteSubscription, "BccExternalSharingInvitations", out propertyValue, null);
				}
				else
				{
					propertyValue = true;
				}
				if (propertyValue)
				{
					SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(siteSubscription, "BccExternalSharingInvitationsList", out string propertyValue2);
					if (string.IsNullOrWhiteSpace(propertyValue2))
					{
						ULS.SendTraceTag(19678362u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider-BccExternalSharingInvitations is enabled but BccExternalSharingInvitationsList is empty.");
					}
					else
					{
						array = propertyValue2.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						if (array == null || array.Length == 0)
						{
							ULS.SendTraceTag(19678363u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitationMailProvider-BccExternalSharingInvitationsList '{0}' does not contain any items.", propertyValue2);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(25298514u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider-BccExternalSharingInvitations is not enabled.");
				}
			}
			return array;
		}
	}

	private const string QuickShareSharingProviderKey = "QuickShare_SharingProvider";

	private const string BccExternalSharingInvitationsListPropertyName = "BccExternalSharingInvitationsList";

	private const string BccExternalSharingInvitationsPropertyName = "BccExternalSharingInvitations";

	private static ISendInvitationMail invitationMailSender;

	private static bool invitationMailSenderLoaded;

	private static readonly Guid CheckBccExternalSharingInvitationsKillSwitch = new Guid("14AB4D06-5F9E-41DA-800A-C49BB4C0EB90");

	private static readonly Guid SetEmailEncodingKillSwitch = new Guid("42CF9047-ADAD-43AB-A566-D9CE30CD8788");

	internal static ISendInvitationMail InvitationMailSender
	{
		get
		{
			if (!invitationMailSenderLoaded)
			{
				Load();
				invitationMailSenderLoaded = true;
			}
			return invitationMailSender;
		}
	}

	private static string GetConfigData(string key)
	{
		string text = ConfigurationManager.AppSettings[key];
		if (text != null)
		{
			text = text.Trim();
			ULS.SendTraceTag(2430930u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider.GetConfigData found value '{0}' for key '{1}'", text, key);
		}
		return text;
	}

	private static void Load()
	{
		string configData = GetConfigData("QuickShare_SharingProvider");
		if (string.IsNullOrEmpty(configData))
		{
			ULS.SendTraceTag(2430931u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider.GetConfigData returned an empty value for the mail provider key");
			return;
		}
		string[] array = configData.Split(new char[1] { ',' }, 2);
		if (array.Length != 2)
		{
			ULS.SendTraceTag(2430932u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider.GetConfigData returned an invalid value for the mail provider key");
		}
		else
		{
			invitationMailSender = LoadProvider(array[1], array[0]);
		}
	}

	private static ISendInvitationMail LoadProvider(string assemblyNameFQ, string classNameFQ)
	{
		ISendInvitationMail result = null;
		if (!string.IsNullOrEmpty(assemblyNameFQ) && !string.IsNullOrEmpty(classNameFQ))
		{
			ULS.SendTraceTag(2430933u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider.LoadProvider is creating an instance of mail provider '{0}' in assembly '{1}'", classNameFQ, assemblyNameFQ);
			try
			{
				Assembly assembly = Assembly.Load(assemblyNameFQ);
				if (assembly != null)
				{
					object obj = assembly.CreateInstance(classNameFQ);
					if (obj != null)
					{
						result = new InvitationMailSenderProxy(obj);
						ULS.SendTraceTag(2430934u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SendInvitationMailProvider.LoadProvider created an instance of the mail provider");
					}
					else
					{
						ULS.SendTraceTag(2430935u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider.LoadProvider could not create an instance of the mail provider");
					}
				}
				else
				{
					ULS.SendTraceTag(2430936u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider.LoadProvider could not load the mail provider's assembly");
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1370053u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendInvitationMailProvider:LoadProvider failed exception:" + ex.Message);
			}
			catch (BadImageFormatException ex2)
			{
				ULS.SendTraceTag(1370054u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendInvitationMailProvider:LoadProvider failed exception:" + ex2.Message);
			}
			catch (MissingMethodException ex3)
			{
				ULS.SendTraceTag(1370055u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendInvitationMailProvider:LoadProvider failed exception:" + ex3.Message);
			}
			catch (TargetInvocationException ex4)
			{
				ULS.SendTraceTag(2414681u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider:LoadProvider failed exception:" + ex4.Message);
			}
		}
		else
		{
			ULS.SendTraceTag(2430937u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SendInvitationMailProvider.LoadProvider received empty assembly or class name");
		}
		return result;
	}
}

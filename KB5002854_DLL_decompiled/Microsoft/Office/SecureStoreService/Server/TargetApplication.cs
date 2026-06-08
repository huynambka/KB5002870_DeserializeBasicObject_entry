using System;
using System.Globalization;
using System.Net.Mail;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class TargetApplication : ITargetApplicationDefinition
{
	private const int MaxTicketTimeoutInMinutes = 525600;

	private const int MinTicketTimeoutInMinutes = 1;

	private string appId;

	private string contactEmail;

	private Uri credentialManagementUrl;

	private string friendlyName;

	private int ticketTimeout;

	private TargetApplicationType type;

	public string ApplicationId
	{
		get
		{
			return appId;
		}
		set
		{
			ValidateApplicationId(value, "value");
			appId = value;
		}
	}

	public string ContactEmail
	{
		get
		{
			return contactEmail;
		}
		set
		{
			ValidateContactEmail(value, isNullable: true);
			contactEmail = value;
		}
	}

	public Uri CredentialManagementUrl
	{
		get
		{
			return credentialManagementUrl;
		}
		set
		{
			ValidateCredentialManagementUrl(value, isNullable: true);
			credentialManagementUrl = value;
		}
	}

	public string FriendlyName
	{
		get
		{
			return friendlyName;
		}
		set
		{
			ValidateFriendlyName(value, "value");
			friendlyName = value;
		}
	}

	public string Name => ApplicationId;

	public int TicketTimeout
	{
		get
		{
			return ticketTimeout;
		}
		set
		{
			if (IsTicketingEnabled())
			{
				if (value >= 1 && value <= 525600)
				{
					ticketTimeout = value;
					return;
				}
				string paramName = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_TicketTimeoutOutofRange"), new object[3] { 1, 525600, value });
				throw SecureStoreServiceException.GetFaultException(new ArgumentOutOfRangeException(paramName));
			}
			string message = Resources.ResourceManager.GetString("Sss_UnableToSetTicketTimeout");
			throw new InvalidOperationException(message);
		}
	}

	public TargetApplicationType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return type;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			ValidateApplicationType(value);
			type = value;
		}
	}

	internal bool IsGroup => (Type & 1) != 0;

	internal bool IsRestricted => (Type & 4) != 0;

	public TargetApplication(string applicationId, string friendlyName, string contactEmail, int ticketTimeoutInMinutes, TargetApplicationType type, Uri credentialManagementUrl)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ValidateApplicationId(applicationId, "applicationId");
		appId = applicationId;
		ValidateFriendlyName(friendlyName, "friendlyName");
		this.friendlyName = friendlyName;
		ValidateContactEmail(contactEmail, isNullable: true);
		this.contactEmail = contactEmail;
		ValidateApplicationType(type);
		this.type = type;
		if (IsTicketingEnabled())
		{
			if (ticketTimeoutInMinutes < 1 || ticketTimeoutInMinutes > 525600)
			{
				throw new ArgumentOutOfRangeException("ticketTimeoutInMinutes");
			}
			ticketTimeout = ticketTimeoutInMinutes;
		}
		ValidateCredentialManagementUrl(credentialManagementUrl, isNullable: true);
		CredentialManagementUrl = credentialManagementUrl;
	}

	internal TargetApplication()
	{
	}

	public bool IsTicketingEnabled()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		return (Type & 2) != 0;
	}

	internal static void ValidateApplicationId(string applicationId, string paramName)
	{
		ValidateStringLength(applicationId, isNullable: false, 1, 256, paramName);
	}

	internal static void ValidateApplicationType(TargetApplicationType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)type < 0 || (int)type > 5 || (type & 6) == 6)
		{
			ULS.SendTraceTag(1701210931u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Application type validation failed for type: " + ((int)type).ToString(CultureInfo.InvariantCulture));
			throw SecureStoreServiceException.GetFaultException(new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_InvalidApplicationTypeError")), "type"));
		}
	}

	internal static void ValidateContactEmail(string contactEmail, bool isNullable)
	{
		if (string.IsNullOrEmpty(contactEmail))
		{
			if (!isNullable)
			{
				ULS.SendTraceTag(1701210680u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Email validation failed for: <null>");
				throw SecureStoreServiceException.GetFaultException(new ArgumentNullException("contactEmail"));
			}
			return;
		}
		if (contactEmail.Length > 128)
		{
			ULS.SendTraceTag(1701210681u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Email validation failed for: " + contactEmail);
			throw SecureStoreServiceException.GetFaultException(new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_EmailLengthTooLongError"), new object[1] { 128 }), "contactEmail"));
		}
		try
		{
			MailAddress mailAddress = new MailAddress(contactEmail);
			if (string.CompareOrdinal(contactEmail, mailAddress.Address) != 0)
			{
				ULS.SendTraceTag(1701210928u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Email validation failed for: " + contactEmail);
				throw SecureStoreServiceException.GetFaultException(new ArgumentException(Resources.ResourceManager.GetString("Sss_EmailFormatError"), "contactEmail"));
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1701210929u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Email validation failed for: " + contactEmail + " : " + ex.ToString());
			throw SecureStoreServiceException.GetFaultException(new ArgumentException(Resources.ResourceManager.GetString("Sss_EmailFormatError"), "contactEmail", ex));
		}
	}

	internal static void ValidateCredentialManagementUrl(Uri credentialManagementUrl, bool isNullable)
	{
		if (credentialManagementUrl == null)
		{
			if (!isNullable)
			{
				throw SecureStoreServiceException.GetFaultException(new ArgumentNullException("credentialManagementUrl"));
			}
		}
		else if (credentialManagementUrl.ToString().Length > 2084)
		{
			ULS.SendTraceTag(1701210930u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Credential Management Url validation failed for: " + credentialManagementUrl);
			throw SecureStoreServiceException.GetFaultException(new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_CredentialManagementUrlLengthError"), new object[1] { 2084 }), "credentialManagementUrl"));
		}
	}

	internal static void ValidateFriendlyName(string friendlyName, string paramName)
	{
		ValidateStringLength(friendlyName, isNullable: false, 1, 256, paramName);
	}

	internal static void ValidateStringLength(string str, bool isNullable, int minLength, int maxLength, string paramName)
	{
		if (str == null)
		{
			if (!isNullable)
			{
				ULS.SendTraceTag(1701210678u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "ValidateStringLength failed for: parameter name={0} ", new object[1] { paramName }));
				throw SecureStoreServiceException.GetFaultException(new ArgumentNullException(paramName));
			}
		}
		else if (str.Length < minLength || str.Length > maxLength)
		{
			ULS.SendTraceTag(1701210679u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "ValidateStringLength failed for: {0} : parameter name={1} expected max length={2} : expected min length={3} : actual length={4}", str, paramName, maxLength, minLength, str.Length));
			string message = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_StringLengthTooLongError"), new object[3] { paramName, minLength, maxLength });
			throw SecureStoreServiceException.GetFaultException(new ArgumentException(message, paramName));
		}
	}

	internal void Validate()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ValidateApplicationId(appId, "applicationId");
		ValidateFriendlyName(friendlyName, "friendlyName");
		ValidateContactEmail(contactEmail, isNullable: true);
		ValidateApplicationType(type);
		if (IsTicketingEnabled() && ticketTimeout < 1 && ticketTimeout > 525600)
		{
			string paramName = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_TicketTimeoutOutofRange"), new object[3] { 1, 525600, ticketTimeout });
			throw SecureStoreServiceException.GetFaultException(new ArgumentOutOfRangeException(paramName));
		}
		ValidateCredentialManagementUrl(CredentialManagementUrl, isNullable: true);
	}
}

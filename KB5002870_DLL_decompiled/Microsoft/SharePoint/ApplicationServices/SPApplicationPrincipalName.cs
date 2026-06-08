using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationServices;

internal sealed class SPApplicationPrincipalName
{
	private Uri m_Realm;

	private string m_ApplicationName;

	private bool m_HasRealm;

	public static string SharePointApplicationName
	{
		get
		{
			if (SPSecurityTokenServiceManager.LocalOrThrow.PidEnabled)
			{
				return "00000003-0000-0ff1-ce00-000000000000";
			}
			return "microsoft.sharepoint";
		}
	}

	internal string ApplicationName
	{
		get
		{
			return m_ApplicationName;
		}
		private set
		{
			m_ApplicationName = value;
		}
	}

	internal Uri Realm
	{
		get
		{
			return m_Realm;
		}
		private set
		{
			m_Realm = value;
			if (null == m_Realm)
			{
				HasRealm = false;
			}
			else
			{
				HasRealm = true;
			}
		}
	}

	internal bool HasRealm
	{
		get
		{
			return m_HasRealm;
		}
		private set
		{
			m_HasRealm = value;
		}
	}

	internal string ApplicationPrincipalName
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ApplicationName);
			if (HasRealm)
			{
				stringBuilder.AppendFormat("@{0}", Realm);
			}
			return stringBuilder.ToString();
		}
	}

	internal static SPApplicationPrincipalName Current
	{
		get
		{
			string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
			if (string.IsNullOrWhiteSpace(text))
			{
				return new SPApplicationPrincipalName(SharePointApplicationName, null);
			}
			return new SPApplicationPrincipalName(SharePointApplicationName, new Uri(text, UriKind.Relative));
		}
	}

	internal SPApplicationPrincipalName(string applicationName, Uri realm)
	{
		if (applicationName == null)
		{
			throw new ArgumentNullException("applicationName");
		}
		if (string.IsNullOrWhiteSpace(applicationName))
		{
			throw new ArgumentException(null, "applicationName");
		}
		if (null != realm && realm.IsAbsoluteUri)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "UriNotExpectedKind", UriKind.Absolute, UriKind.Relative), "realm");
		}
		ApplicationName = applicationName;
		Realm = realm;
	}

	internal static bool TryParse(Uri uri, out SPApplicationPrincipalName applicationPricipalName)
	{
		if (null == uri)
		{
			throw new ArgumentNullException("uri");
		}
		if (string.IsNullOrWhiteSpace(uri.OriginalString))
		{
			throw new ArgumentException(null, "uri");
		}
		applicationPricipalName = null;
		if (uri.IsAbsoluteUri)
		{
			return false;
		}
		string originalString = uri.OriginalString;
		string[] array = originalString.Split(new char[1] { '@' }, StringSplitOptions.RemoveEmptyEntries);
		string text = "";
		Uri realm = null;
		if (array.Length > 2)
		{
			ULS.SendTraceTag(832263u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPApplicationPrincipalName: TryParse() failed! Found more than 1 '@' in uri.");
			return false;
		}
		if (array.Length == 2)
		{
			if (!Uri.IsWellFormedUriString(array[1], UriKind.Relative))
			{
				ULS.SendTraceTag(832264u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPApplicationPrincipalName: Realm portion of the uri isn't a well formed uri.");
				return false;
			}
			text = array[0];
			realm = new Uri(array[1], UriKind.Relative);
		}
		else
		{
			text = array[0];
		}
		applicationPricipalName = new SPApplicationPrincipalName(text, realm);
		return true;
	}

	internal static SPApplicationPrincipalName Parse(string applicationId)
	{
		if (applicationId == null)
		{
			throw new ArgumentNullException("applicationId");
		}
		if (string.IsNullOrWhiteSpace(applicationId))
		{
			throw new ArgumentException(null, "applicationId");
		}
		if (!TryParse(new Uri(applicationId, UriKind.Relative), out var applicationPricipalName))
		{
			ULS.SendTraceTag(832265u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPApplicationPrincipalName: Failed to parse ApplicationId, ApplicationId='{0}'", applicationId);
			throw new ArgumentException(null, "applicationId");
		}
		return applicationPricipalName;
	}
}

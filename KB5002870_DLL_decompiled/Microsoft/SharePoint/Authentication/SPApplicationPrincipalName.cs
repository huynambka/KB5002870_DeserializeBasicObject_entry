using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationPrincipalName
{
	private string m_ApplicationIdentifier;

	private string m_EndpointHostname;

	private string m_Realm;

	internal string ApplicationIdentifier => m_ApplicationIdentifier;

	internal string EndpointHostname => m_EndpointHostname;

	internal string Realm => m_Realm;

	internal static SPApplicationPrincipalName CreateFromComponents(string applicationIdentifier, string endpointHostname, string realm)
	{
		return new SPApplicationPrincipalName(applicationIdentifier, endpointHostname, realm);
	}

	internal static SPApplicationPrincipalName CreateFromString(SPApplicationPrincipalNameType applicationPrincipalNameType, string applicationPrincipalName)
	{
		if (string.IsNullOrEmpty(applicationPrincipalName))
		{
			throw new ArgumentNullException("applicationPrincipalName");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = null;
		switch (applicationPrincipalNameType)
		{
		case SPApplicationPrincipalNameType.ApplicationHost:
		{
			Uri result = null;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIgnoreUriSPN) && Uri.TryCreate(applicationPrincipalName, UriKind.Absolute, out result))
			{
				ULS.SendTraceTag(6944911u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Application principal name '{0}' is an Uri and is not a valid ApplicationHost.", applicationPrincipalName);
				throw new NotSupportedException();
			}
			string[] array3 = applicationPrincipalName.Split(new char[1] { '/' }, 2);
			if (2 != array3.Length)
			{
				throw new NotSupportedException();
			}
			return new SPApplicationPrincipalName(array3[0], array3[1], null);
		}
		case SPApplicationPrincipalNameType.ApplicationRealm:
		{
			string[] array2 = applicationPrincipalName.Split(new char[1] { '@' }, 2);
			if (2 != array2.Length)
			{
				throw new NotSupportedException();
			}
			return new SPApplicationPrincipalName(array2[0], null, array2[1]);
		}
		case SPApplicationPrincipalNameType.ApplicationHostRealm:
		{
			string[] array = applicationPrincipalName.Split(new char[2] { '/', '@' }, 3);
			if (3 != array.Length)
			{
				throw new NotSupportedException();
			}
			return new SPApplicationPrincipalName(array[0], array[1], array[2]);
		}
		default:
			throw new NotSupportedException();
		}
	}

	private SPApplicationPrincipalName(string applicationIdentifier, string endpointHostname, string realm)
	{
		if (string.IsNullOrEmpty(applicationIdentifier))
		{
			throw new ArgumentNullException("applicationIdentifier");
		}
		m_ApplicationIdentifier = applicationIdentifier;
		m_EndpointHostname = endpointHostname;
		m_Realm = realm;
	}

	internal string ToString(SPApplicationPrincipalNameType applicationPrincipalNameType)
	{
		string text = null;
		switch (applicationPrincipalNameType)
		{
		case SPApplicationPrincipalNameType.ApplicationHost:
			if (string.IsNullOrEmpty(m_ApplicationIdentifier) || string.IsNullOrEmpty(m_EndpointHostname))
			{
				throw new NotSupportedException();
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { m_ApplicationIdentifier, m_EndpointHostname });
		case SPApplicationPrincipalNameType.ApplicationRealm:
			if (string.IsNullOrEmpty(m_ApplicationIdentifier) || string.IsNullOrEmpty(m_Realm))
			{
				throw new NotSupportedException();
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[2] { m_ApplicationIdentifier, m_Realm });
		case SPApplicationPrincipalNameType.ApplicationHostRealm:
			if (string.IsNullOrEmpty(m_ApplicationIdentifier) || string.IsNullOrEmpty(m_EndpointHostname) || string.IsNullOrEmpty(m_Realm))
			{
				throw new NotSupportedException();
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}@{2}", new object[3] { m_ApplicationIdentifier, m_EndpointHostname, m_Realm });
		default:
			throw new NotSupportedException();
		}
	}
}

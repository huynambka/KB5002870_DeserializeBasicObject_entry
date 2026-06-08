using System;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Authentication;

namespace Microsoft.SharePoint;

internal class SPAppPrincipalIdentifier
{
	private enum SPAppPrincipalIdentifierType
	{
		NameIdentifier,
		AppPrincipalId,
		EncodedNameIdentifier
	}

	internal const char RealmSeparator = '@';

	private SPAppPrincipalIdentifierType m_AppPrincipalIdentifierType;

	private string m_NameIdentifier;

	private string m_AppPrincipalId;

	private string m_EncodedNameIdentifier;

	private SPServiceContext m_ServiceContext;

	private SPAppPrincipalIdentityProvider m_IdentityProvider;

	public string EncodedNameIdentifier
	{
		get
		{
			if (string.IsNullOrEmpty(m_EncodedNameIdentifier))
			{
				m_EncodedNameIdentifier = BuildEncodedNameIdentifier();
			}
			return m_EncodedNameIdentifier;
		}
	}

	public SPAppPrincipalIdentityProvider IdentityProvider
	{
		get
		{
			if (m_IdentityProvider == null)
			{
				m_IdentityProvider = BuildIdentityProvider();
			}
			return m_IdentityProvider;
		}
	}

	public string NameIdentifier
	{
		get
		{
			if (m_NameIdentifier == null)
			{
				m_NameIdentifier = BuildNameIdentifier();
			}
			return m_NameIdentifier;
		}
	}

	public string ClientId
	{
		get
		{
			if (m_AppPrincipalId == null)
			{
				m_AppPrincipalId = BuildAppPrincipalId();
			}
			return m_AppPrincipalId;
		}
	}

	private SPAppPrincipalIdentifier()
	{
	}

	private string BuildAppPrincipalId()
	{
		string result = null;
		switch (m_AppPrincipalIdentifierType)
		{
		case SPAppPrincipalIdentifierType.EncodedNameIdentifier:
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(m_EncodedNameIdentifier);
			result = ExtractClientId(sPClaim.Value);
			break;
		}
		case SPAppPrincipalIdentifierType.NameIdentifier:
			result = ExtractClientId(m_NameIdentifier);
			break;
		case SPAppPrincipalIdentifierType.AppPrincipalId:
			result = m_AppPrincipalId;
			break;
		}
		return result;
	}

	private string ExtractClientId(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		if (!nameIdentifier.Contains('@'))
		{
			throw new NotSupportedException();
		}
		string result = string.Empty;
		int num = nameIdentifier.IndexOf('@');
		if (-1 != num)
		{
			result = nameIdentifier.Substring(0, num);
		}
		return result;
	}

	private string BuildNameIdentifier()
	{
		string result = null;
		switch (m_AppPrincipalIdentifierType)
		{
		case SPAppPrincipalIdentifierType.EncodedNameIdentifier:
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(m_EncodedNameIdentifier);
			result = sPClaim.Value;
			break;
		}
		case SPAppPrincipalIdentifierType.NameIdentifier:
			result = m_NameIdentifier;
			break;
		case SPAppPrincipalIdentifierType.AppPrincipalId:
		{
			string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(m_ServiceContext);
			result = SPApplicationPrincipalName.CreateFromComponents(m_AppPrincipalId, null, realm).ToString(SPApplicationPrincipalNameType.ApplicationRealm);
			break;
		}
		}
		return result;
	}

	private SPAppPrincipalIdentityProvider BuildIdentityProvider()
	{
		SPAppPrincipalIdentityProvider result = null;
		switch (m_AppPrincipalIdentifierType)
		{
		case SPAppPrincipalIdentifierType.EncodedNameIdentifier:
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(m_EncodedNameIdentifier);
			result = SPAppPrincipalIdentityProvider.GetAppPrincipalIdentityProviderForOriginalIssuer(sPClaim.OriginalIssuer);
			break;
		}
		case SPAppPrincipalIdentifierType.NameIdentifier:
			result = m_IdentityProvider;
			break;
		case SPAppPrincipalIdentifierType.AppPrincipalId:
			result = m_IdentityProvider;
			break;
		}
		return result;
	}

	private string BuildEncodedNameIdentifier()
	{
		string result = string.Empty;
		switch (m_AppPrincipalIdentifierType)
		{
		case SPAppPrincipalIdentifierType.EncodedNameIdentifier:
			result = m_EncodedNameIdentifier;
			break;
		case SPAppPrincipalIdentifierType.NameIdentifier:
			result = m_IdentityProvider.BuildEncodedClaimValue(m_NameIdentifier);
			break;
		case SPAppPrincipalIdentifierType.AppPrincipalId:
		{
			SPAppPrincipalName sPAppPrincipalName = SPAppPrincipalName.CreateFromAppPrincipalIdentifier(m_AppPrincipalId);
			string principalNameIdentifier = sPAppPrincipalName.GetPrincipalNameIdentifier(m_ServiceContext);
			result = m_IdentityProvider.BuildEncodedClaimValue(principalNameIdentifier);
			break;
		}
		}
		return result;
	}

	public static SPAppPrincipalIdentifier CreateFromNameIdentifier(string nameId, SPAppPrincipalIdentityProvider identityProvider)
	{
		if (string.IsNullOrEmpty(nameId))
		{
			throw new ArgumentNullException("nameId");
		}
		if (identityProvider == null)
		{
			throw new ArgumentNullException("identityProvider");
		}
		if (SPClaimEncodingManager.IsEncodedClaim(nameId))
		{
			throw new ArgumentException(null, "nameId");
		}
		if (!nameId.Contains('@'))
		{
			throw new ArgumentException(null, "nameId");
		}
		SPAppPrincipalIdentifier sPAppPrincipalIdentifier = new SPAppPrincipalIdentifier();
		sPAppPrincipalIdentifier.m_NameIdentifier = nameId;
		sPAppPrincipalIdentifier.m_IdentityProvider = identityProvider;
		sPAppPrincipalIdentifier.m_AppPrincipalIdentifierType = SPAppPrincipalIdentifierType.NameIdentifier;
		return sPAppPrincipalIdentifier;
	}

	public static SPAppPrincipalIdentifier CreateFromClientId(string clientId, SPAppPrincipalIdentityProvider identityProvider, SPServiceContext serviceContext)
	{
		if (string.IsNullOrEmpty(clientId))
		{
			throw new ArgumentNullException("clientId");
		}
		if (identityProvider == null)
		{
			throw new ArgumentNullException("identityProvider");
		}
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (SPClaimEncodingManager.IsEncodedClaim(clientId))
		{
			throw new ArgumentException(null, "clientId");
		}
		if (clientId.Contains('@'))
		{
			throw new ArgumentException(null, "clientId");
		}
		SPAppPrincipalIdentifier sPAppPrincipalIdentifier = new SPAppPrincipalIdentifier();
		sPAppPrincipalIdentifier.m_AppPrincipalIdentifierType = SPAppPrincipalIdentifierType.AppPrincipalId;
		sPAppPrincipalIdentifier.m_AppPrincipalId = clientId;
		sPAppPrincipalIdentifier.m_ServiceContext = serviceContext;
		sPAppPrincipalIdentifier.m_IdentityProvider = identityProvider;
		return sPAppPrincipalIdentifier;
	}

	public static SPAppPrincipalIdentifier CreateFromEncodedNameId(string encodedNameId)
	{
		if (string.IsNullOrEmpty(encodedNameId))
		{
			throw new ArgumentNullException("encodedNameId");
		}
		if (!SPClaimEncodingManager.IsEncodedClaim(encodedNameId))
		{
			throw new ArgumentException(null, "encodedNameId");
		}
		if (!encodedNameId.Contains('@'))
		{
			throw new ArgumentException(null, "encodedNameId");
		}
		SPAppPrincipalIdentifier sPAppPrincipalIdentifier = new SPAppPrincipalIdentifier();
		sPAppPrincipalIdentifier.m_AppPrincipalIdentifierType = SPAppPrincipalIdentifierType.EncodedNameIdentifier;
		sPAppPrincipalIdentifier.m_EncodedNameIdentifier = encodedNameId;
		return sPAppPrincipalIdentifier;
	}

	public static SPAppPrincipalIdentifier Create(string appId, SPAppPrincipalIdentityProvider fallbackIdentityProvider, SPServiceContext fallbackServiceContext)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (SPClaimEncodingManager.IsEncodedClaim(appId))
		{
			if (appId.Contains('@'))
			{
				SPAppPrincipalIdentifier sPAppPrincipalIdentifier = new SPAppPrincipalIdentifier();
				sPAppPrincipalIdentifier.m_AppPrincipalIdentifierType = SPAppPrincipalIdentifierType.EncodedNameIdentifier;
				sPAppPrincipalIdentifier.m_EncodedNameIdentifier = appId;
				return sPAppPrincipalIdentifier;
			}
			throw new ArgumentException(null, "appId");
		}
		if (appId.Contains('@'))
		{
			SPAppPrincipalIdentifier sPAppPrincipalIdentifier2 = new SPAppPrincipalIdentifier();
			sPAppPrincipalIdentifier2.m_AppPrincipalIdentifierType = SPAppPrincipalIdentifierType.NameIdentifier;
			sPAppPrincipalIdentifier2.m_NameIdentifier = appId;
			sPAppPrincipalIdentifier2.m_IdentityProvider = fallbackIdentityProvider;
			return sPAppPrincipalIdentifier2;
		}
		SPAppPrincipalIdentifier sPAppPrincipalIdentifier3 = new SPAppPrincipalIdentifier();
		sPAppPrincipalIdentifier3.m_AppPrincipalIdentifierType = SPAppPrincipalIdentifierType.AppPrincipalId;
		sPAppPrincipalIdentifier3.m_AppPrincipalId = appId;
		sPAppPrincipalIdentifier3.m_ServiceContext = fallbackServiceContext;
		sPAppPrincipalIdentifier3.m_IdentityProvider = fallbackIdentityProvider;
		return sPAppPrincipalIdentifier3;
	}

	public override string ToString()
	{
		return EncodedNameIdentifier;
	}
}

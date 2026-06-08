using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Text;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

[Serializable]
internal class SPTokenCacheEntry : ISerializable
{
	private static class SerializationKeys
	{
		public static readonly string AuthenticationValidFrom = "avf";

		public static readonly string Token = "token";
	}

	private const long NullValidFromTime = -1L;

	private DateTime? m_authenticationValidFromUtc;

	private SecurityToken m_securityToken;

	private string m_serializedSecurityToken;

	public DateTime? AuthenticationValidFromUtc => m_authenticationValidFromUtc;

	public SecurityToken Token => m_securityToken;

	public SessionSecurityToken SessionToken
	{
		get
		{
			SecurityToken securityToken = m_securityToken;
			return (SessionSecurityToken)(object)((securityToken is SessionSecurityToken) ? securityToken : null);
		}
	}

	public SPTokenCacheEntry(SecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		m_securityToken = token;
		if (!TryInitializeValidFromTime())
		{
			AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702738u), "Failed to initialize valid from time from the token.");
			m_authenticationValidFromUtc = null;
		}
	}

	public SPTokenCacheEntry(SecurityToken token, DateTime? authenticationValidFrom)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		m_securityToken = token;
		if (authenticationValidFrom.HasValue)
		{
			if (authenticationValidFrom.Value.Kind == DateTimeKind.Unspecified)
			{
				AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702739u), "Supplied timestamp has a DateTimeKind of unspecified. Throwing an exception because we cannot know what time this actually is. DateTime: '{0}'.", authenticationValidFrom.Value.ToString());
				throw new ArgumentException(null, "authenticationValidFrom");
			}
			m_authenticationValidFromUtc = authenticationValidFrom.Value.ToUniversalTime();
		}
		else
		{
			m_authenticationValidFromUtc = null;
		}
	}

	public void SerializeToken(SecurityTokenSerializer tokenSerializer)
	{
		if (tokenSerializer == null)
		{
			throw new ArgumentNullException("tokenSerializer");
		}
		if (!string.IsNullOrEmpty(m_serializedSecurityToken))
		{
			ULS.SendTraceTag(6113483u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTokenCacheEntry.SerializeToken: Token already serialized.");
			return;
		}
		ULS.SendTraceTag(6113484u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTokenCacheEntry.SerializeToken: Pre-serializing token.");
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter writer = XmlWriter.Create(stringBuilder))
		{
			tokenSerializer.WriteToken(writer, m_securityToken);
		}
		m_serializedSecurityToken = stringBuilder.ToString();
	}

	protected SPTokenCacheEntry(SerializationInfo info, StreamingContext context)
	{
		long @int = info.GetInt64(SerializationKeys.AuthenticationValidFrom);
		m_authenticationValidFromUtc = null;
		if (@int != -1)
		{
			try
			{
				m_authenticationValidFromUtc = DateTime.FromFileTimeUtc(@int);
			}
			catch (Exception ex)
			{
				AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702740u), "Failed to parse serialized file time. File time: '{0}' Exception: '{1}'.", @int.ToString(CultureInfo.InvariantCulture), ex.ToString());
			}
		}
		m_securityToken = null;
		m_serializedSecurityToken = info.GetString(SerializationKeys.Token);
		if (string.IsNullOrEmpty(m_serializedSecurityToken))
		{
			AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702741u), "Serialized token value was null or empty. Token instance will be null. Value: '{0}'.", m_serializedSecurityToken ?? "Null");
			return;
		}
		using XmlReader xmlReader = XmlReader.Create(new StringReader(m_serializedSecurityToken));
		SecurityToken securityToken = FederatedAuthentication.ServiceConfiguration.SecurityTokenHandlers.ReadToken(xmlReader);
		if (securityToken == null)
		{
			AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702742u), "ReadToken returned a null token. Token instance wil be null.");
		}
		m_securityToken = securityToken;
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (string.IsNullOrEmpty(m_serializedSecurityToken))
		{
			ULS.SendTraceTag(6113485u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTokenCacheEntry.GetObjectData: Token not pre-serialized. Serializing now.");
			SecurityTokenSerializerAdapter tokenSerializer = new SecurityTokenSerializerAdapter(FederatedAuthentication.ServiceConfiguration.SecurityTokenHandlers, MessageSecurityVersion.Default.SecurityVersion, false, new SamlSerializer(), (SecurityStateEncoder)null, (IEnumerable<Type>)null);
			SerializeToken((SecurityTokenSerializer)(object)tokenSerializer);
		}
		long value = -1L;
		if (m_authenticationValidFromUtc.HasValue)
		{
			value = m_authenticationValidFromUtc.Value.ToFileTimeUtc();
		}
		info.AddValue(SerializationKeys.AuthenticationValidFrom, value);
		info.AddValue(SerializationKeys.Token, m_serializedSecurityToken);
	}

	private bool TryInitializeValidFromTime()
	{
		bool flag = false;
		if (SessionToken == null)
		{
			ULS.SendTraceTag(6113486u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "InitializeValidFromTime: Session token was null.");
			return true;
		}
		Claim val = null;
		try
		{
			val = SessionToken.GetSingleClaim(SPClaimTypes.AuthenticationValidFromUtc);
			if (val == null)
			{
				ULS.SendTraceTag(6113487u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "InitializeValidFromTime: No valid from claim present.");
				return true;
			}
			return val.TryGetValueAsFileTimeUtc(out m_authenticationValidFromUtc);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6113488u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "InitializeValidFromTime: Failed to get claim from claim set with exception. Exception: '{0}'.", ex.ToString());
			return false;
		}
	}
}

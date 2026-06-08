using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public class SPSessionSecurityTokenCookieValue : ISPSessionSecurityTokenCookieValue
{
	private const int SigningKeySize = 2048;

	private const int ItemCount = 6;

	private const char TimeStampFieldDelimiter = ';';

	private bool m_IsValid;

	private bool m_IsPersisted;

	private string m_UserKey;

	private string m_UserName;

	private DateTime? m_AuthenticationValidFromUtc;

	private DateTime m_Expires;

	private Uri m_AudienceUri;

	private string m_Signature;

	private Encoding m_EncodingScheme = Encoding.UTF8;

	private HashAlgorithm m_SigningScheme = HashAlgorithm.Create("SHA256");

	private string m_Value;

	private SPOriginalIssuerType? m_IssuerType = null;

	public virtual bool IsValid => m_IsValid;

	public virtual string UserKey
	{
		get
		{
			return m_UserKey;
		}
		protected set
		{
			ResetCalculatedFields();
			m_UserKey = value;
		}
	}

	public virtual string UserName
	{
		get
		{
			return m_UserName;
		}
		protected set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(null, "value");
			}
			ResetCalculatedFields();
			m_UserName = value;
		}
	}

	public virtual DateTime? AuthenticationValidFromUtc
	{
		get
		{
			return m_AuthenticationValidFromUtc;
		}
		protected set
		{
			ResetCalculatedFields();
			m_AuthenticationValidFromUtc = value;
		}
	}

	protected long AuthenticationValidFromUtcFileTime
	{
		get
		{
			long result = 0L;
			if (m_AuthenticationValidFromUtc.HasValue && m_AuthenticationValidFromUtc.Value != DateTime.MinValue)
			{
				try
				{
					result = m_AuthenticationValidFromUtc.Value.ToFileTimeUtc();
				}
				catch
				{
					ULS.SendTraceTag(18712590u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "AuthenticationValidFromUtcFileTime: Failed converting m_AuthenticationValidFromUtc to windows filetime format.");
				}
			}
			return result;
		}
	}

	public virtual DateTime Expires
	{
		get
		{
			return m_Expires;
		}
		protected set
		{
			ResetCalculatedFields();
			m_Expires = value;
		}
	}

	public long ExpireDateUtcFileTime
	{
		get
		{
			long result = 0L;
			DateTime expires = Expires;
			if (expires != DateTime.MinValue)
			{
				try
				{
					result = expires.ToFileTimeUtc();
				}
				catch
				{
					ULS.SendTraceTag(18712591u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "ExpireDateUtcFileTime: Failed converting Expires property to windows filetime format. Returning 0.");
				}
			}
			return result;
		}
	}

	public virtual bool IsExpired
	{
		get
		{
			long expireDateUtcFileTime = ExpireDateUtcFileTime;
			long num = DateTime.UtcNow.ToFileTime();
			if (expireDateUtcFileTime == 0)
			{
				ULS.SendTraceTag(18712592u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "IsExpired: Expire date is not properly initialized, so considering the cookie expired.");
				return true;
			}
			if (num >= expireDateUtcFileTime)
			{
				return true;
			}
			return false;
		}
	}

	public virtual Uri AudienceUri
	{
		get
		{
			return m_AudienceUri;
		}
		protected set
		{
			if (null == value)
			{
				throw new ArgumentNullException("value");
			}
			ResetCalculatedFields();
			m_AudienceUri = value;
		}
	}

	public virtual bool IsPersistent
	{
		get
		{
			return m_IsPersisted;
		}
		protected set
		{
			ResetCalculatedFields();
			m_IsPersisted = value;
		}
	}

	public virtual Encoding EncodingScheme
	{
		get
		{
			return m_EncodingScheme;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			ResetCalculatedFields();
			m_EncodingScheme = value;
		}
	}

	protected string Signature
	{
		get
		{
			if (m_Signature == null)
			{
				BuildSignature(SPSessionSecurityTokenCookieValueOption.None);
			}
			return m_Signature;
		}
	}

	protected bool IsSignatureBuilt => m_Signature != null;

	public virtual string Value
	{
		get
		{
			if (m_Value == null)
			{
				BuildSignature(SPSessionSecurityTokenCookieValueOption.None);
				m_Value = BuildCookieValue(SPSessionSecurityTokenCookieValueOption.None);
			}
			return m_Value;
		}
	}

	public virtual SPOriginalIssuerType IssuerType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			SPOriginalIssuerType val = (SPOriginalIssuerType)0;
			if (m_IssuerType.HasValue)
			{
				val = m_IssuerType.Value;
			}
			else if (string.IsNullOrEmpty(UserKey))
			{
				ULS.SendTraceTag(6173705u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Cookie Value: User key is null.");
				m_IssuerType = (SPOriginalIssuerType)0;
				val = m_IssuerType.Value;
			}
			else
			{
				try
				{
					SPClaim val2 = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(UserKey);
					m_IssuerType = SPOriginalIssuers.GetIssuerType(val2.OriginalIssuer);
					val = m_IssuerType.Value;
					ULS.SendTraceTag(6173706u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Cookie Value: Sucessfully set cookie issuer type. Type: '{0}'.", new object[1] { m_IssuerType });
				}
				catch (Exception)
				{
					ULS.SendTraceTag(6173707u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Cookie Value: Exception getting issuer type for cookie.");
					m_IssuerType = (SPOriginalIssuerType)0;
					val = m_IssuerType.Value;
				}
			}
			return val;
		}
	}

	internal virtual SPAudienceValidationMode ValidationMode => SPAudienceValidationMode.AbsoluteUri;

	public virtual void Initialize(IClaimsIdentity identity, SPSecurityTokenRequestContext context, DateTime expirationTime)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18712593u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18712594u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18712595u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "context.Request", context.Request);
		m_Value = null;
		SetUserName(identity);
		SetUserKey(identity);
		Expires = expirationTime;
		m_AudienceUri = ((WSTrustMessage)context.Request).AppliesTo.Uri;
		SetIsPersistent(context.Request);
		SetValidFromTime(identity, context);
	}

	[Obsolete("Being deprecated. Use Initialize(IClaimsIdentity, SPSecurityTokenRequestContext, DateTime) instead.")]
	public virtual void Initialize(IClaimsIdentity identity, RequestSecurityToken request, DateTime tokenLifeTime)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		m_UserName = ((IIdentity)identity).Name;
		m_UserKey = SPClaimProviderManager.GetProviderUserKey(identity, m_UserName);
		m_Expires = tokenLifeTime;
		m_AudienceUri = ((WSTrustMessage)request).AppliesTo.Uri;
		m_Value = null;
		m_IsPersisted = true;
		UserNameSecurityToken userNameSecurityToken = null;
		if (SPSecurityTokenServiceManager.Local.UseSessionCookies)
		{
			m_IsPersisted = false;
		}
		else if (request.OnBehalfOf != null && request.OnBehalfOf.GetSecurityToken() is UserNameSecurityToken token)
		{
			m_IsPersisted = SPFormsUserNameSecurityTokenHandler.GetIsPersisted(token);
		}
	}

	public virtual bool Initialize(string cookieValue)
	{
		return Initialize(cookieValue, SPSessionSecurityTokenCookieValueOption.None);
	}

	public virtual bool Initialize(string cookieValue, SPSessionSecurityTokenCookieValueOption options)
	{
		if (cookieValue == null)
		{
			throw new ArgumentNullException("cookieValue");
		}
		if (string.IsNullOrEmpty(cookieValue))
		{
			throw new ArgumentException(null, "cookieValue");
		}
		bool flag = false;
		m_Value = null;
		if (!ParseCookieValue(cookieValue, options))
		{
			m_IsValid = false;
			flag = false;
			Reset();
		}
		else if (SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation == (options & SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation))
		{
			m_IsValid = false;
			flag = true;
		}
		else
		{
			m_IsValid = true;
			flag = true;
		}
		return flag;
	}

	protected virtual void Reset()
	{
		m_IsValid = false;
		IsPersistent = true;
		m_UserKey = null;
		m_UserName = null;
		m_AuthenticationValidFromUtc = null;
		m_Expires = DateTime.MinValue;
		m_AudienceUri = null;
		m_Signature = null;
		m_Value = null;
	}

	protected virtual void ResetCalculatedFields()
	{
		m_Signature = null;
		m_Value = null;
	}

	protected virtual int GetCookieItemCount()
	{
		return 6;
	}

	protected virtual string BuildValueToSign(SPSessionSecurityTokenCookieValueOption options)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(m_UserKey);
		stringBuilder.Append(",");
		stringBuilder.Append(m_UserName);
		stringBuilder.Append(",");
		stringBuilder.Append(m_AudienceUri.ToString());
		stringBuilder.Append(",");
		stringBuilder.Append(GetSerializedTimeStampFields());
		stringBuilder.Append(",");
		stringBuilder.Append(m_IsPersisted ? bool.TrueString : bool.FalseString);
		return stringBuilder.ToString();
	}

	protected virtual string BuildCookieValue(SPSessionSecurityTokenCookieValueOption options)
	{
		if (m_Signature == null)
		{
			BuildSignature(SPSessionSecurityTokenCookieValueOption.None);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(m_UserKey);
		stringBuilder.Append(",");
		stringBuilder.Append(m_UserName);
		stringBuilder.Append(",");
		stringBuilder.Append(GetSerializedTimeStampFields());
		stringBuilder.Append(",");
		stringBuilder.Append(m_IsPersisted ? bool.TrueString : bool.FalseString);
		stringBuilder.Append(",");
		stringBuilder.Append(m_Signature);
		stringBuilder.Append(",");
		stringBuilder.Append(m_AudienceUri.ToString());
		return stringBuilder.ToString();
	}

	protected virtual bool ParseExpiry(string expiry, SPSessionSecurityTokenCookieValueOption options)
	{
		if (expiry == null)
		{
			throw new ArgumentNullException("expiry");
		}
		if (string.IsNullOrEmpty(expiry))
		{
			throw new ArgumentException(null, "expiry");
		}
		bool flag = false;
		if (expiry.Contains(';'.ToString()))
		{
			ULS.SendTraceTag(6113429u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ParseExpiry: Parsing multivalue timestamp field. Value: '{0}'.", new object[1] { expiry });
			flag = TryParseMultivalueTimeField(expiry);
			if (!flag)
			{
				AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702729u), "ParseExpiry: Failed to parse multivalue timestamp field. Input: '{0}'.", new object[1] { expiry });
			}
		}
		else
		{
			try
			{
				long fileTime = long.Parse(expiry, CultureInfo.InvariantCulture);
				m_Expires = DateTime.FromFileTimeUtc(fileTime);
				flag = true;
			}
			catch (Exception)
			{
				ULS.SendTraceTag(914569u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse expiry date in cookie.");
				flag = false;
			}
		}
		return flag;
	}

	protected virtual bool ParseAudienceUri(string audience, SPSessionSecurityTokenCookieValueOption options)
	{
		if (audience == null)
		{
			throw new ArgumentNullException("audience");
		}
		if (string.IsNullOrEmpty(audience))
		{
			throw new ArgumentException(null, "audience");
		}
		bool flag = false;
		try
		{
			m_AudienceUri = new Uri(audience);
			return true;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(914570u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse audience in cookie.");
			return false;
		}
	}

	[Obsolete("This logic should only be used in SPSessionSecurityTokenCookieValue.")]
	protected virtual bool ParsePersisted(string persisted, SPSessionSecurityTokenCookieValueOption options)
	{
		if (persisted == null)
		{
			throw new ArgumentNullException("persisted");
		}
		if (string.IsNullOrEmpty(persisted))
		{
			throw new ArgumentException(null, "persisted");
		}
		bool flag = false;
		if (string.Equals(persisted, bool.TrueString, StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
			m_IsPersisted = true;
		}
		else if (string.Equals(persisted, bool.FalseString, StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
			m_IsPersisted = false;
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	[Obsolete("This logic should only be used in SPSessionSecurityTokenCookieValue.")]
	protected virtual bool ParseAndValidateSignature(string signature, SPSessionSecurityTokenCookieValueOption options)
	{
		if (signature == null)
		{
			throw new ArgumentNullException("signature");
		}
		if (string.IsNullOrEmpty(signature))
		{
			throw new ArgumentException(null, "signature");
		}
		bool flag = false;
		if (SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation == (options & SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation))
		{
			m_Signature = signature;
			return true;
		}
		if (!ValidateSignature(signature, options))
		{
			ULS.SendTraceTag(914571u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to validate signature.");
			return false;
		}
		m_Signature = signature;
		return true;
	}

	protected virtual bool ParseCookieValue(string cookieValue, SPSessionSecurityTokenCookieValueOption options)
	{
		if (cookieValue == null)
		{
			throw new ArgumentNullException("cookieValue");
		}
		if (string.IsNullOrEmpty(cookieValue))
		{
			throw new ArgumentException(null, "cookieValue");
		}
		bool flag = false;
		char[] separator = new char[1] { ',' };
		int num = GetCookieItemCount() - 6;
		string[] array = cookieValue.Split(separator, GetCookieItemCount());
		if (array == null || GetCookieItemCount() != array.Length)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AuthZenExtendedCookieParseLogging))
			{
				ULS.SendTraceTag(16787042u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, $"Failed to parse cookie value. '{array.Length}' items found in cookie, '{GetCookieItemCount()}' items expected. First 4K of cookie='{cookieValue.Substring(0, Math.Min(cookieValue.Length, 4096))}'");
			}
			else
			{
				ULS.SendTraceTag(914572u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Failed to parse cookie value.");
			}
		}
		else if ((m_UserKey = array[num]) == null || string.IsNullOrEmpty(array[num]))
		{
			ULS.SendTraceTag(914573u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse cookie value: Missing user key.");
		}
		else if ((m_UserName = array[num + 1]) == null || string.IsNullOrEmpty(array[num + 1]))
		{
			ULS.SendTraceTag(914574u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse cookie value: Missing user name.");
		}
		else if (string.IsNullOrEmpty(array[num + 2]) || !ParseExpiry(array[num + 2], options))
		{
			ULS.SendTraceTag(914575u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse cookie value: Missing or invalid expiry date.");
		}
		else if (string.IsNullOrEmpty(array[num + 3]) || !ParsePersisted(array[num + 3], options))
		{
			ULS.SendTraceTag(914576u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse cookie value: Missing or invalid persisted flag.");
		}
		else if (string.IsNullOrEmpty(array[num + 5]) || !ParseAudienceUri(array[num + 5], options))
		{
			ULS.SendTraceTag(914577u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse cookie value: Missing audience uri.");
		}
		else if (string.IsNullOrEmpty(array[num + 4]) || !ParseAndValidateSignature(array[num + 4], options))
		{
			ULS.SendTraceTag(914578u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse cookie value: Missing or bad signature signature.");
		}
		else
		{
			flag = true;
		}
		if (!flag)
		{
			Reset();
		}
		return flag;
	}

	protected void BuildSignature(SPSessionSecurityTokenCookieValueOption options)
	{
		BuildSignature(options, null);
	}

	protected void BuildSignature(SPSessionSecurityTokenCookieValueOption options, string valueToSign)
	{
		if (HttpContext.Current != null)
		{
			ULS.SendTraceTag(5624396u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Building cookie signature with http context.");
		}
		else
		{
			ULS.SendTraceTag(5624397u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Building cookie signature.");
		}
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		X509Certificate2 signingCertificate = ((SPTrustedProviderBase)local.LocalLoginProvider).SigningCertificate;
		RSACryptoServiceProvider rSACryptoServiceProvider = signingCertificate.PrivateKey as RSACryptoServiceProvider;
		CspParameters cspParameters = new CspParameters();
		cspParameters.ProviderType = 24;
		cspParameters.KeyContainerName = rSACryptoServiceProvider.CspKeyContainerInfo.KeyContainerName;
		cspParameters.KeyNumber = (int)rSACryptoServiceProvider.CspKeyContainerInfo.KeyNumber;
		if (rSACryptoServiceProvider.CspKeyContainerInfo.MachineKeyStore)
		{
			cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
		}
		using RSACryptoServiceProvider rSACryptoServiceProvider2 = new RSACryptoServiceProvider(2048, cspParameters);
		if (string.IsNullOrEmpty(valueToSign))
		{
			valueToSign = BuildValueToSign(options);
		}
		byte[] inArray = rSACryptoServiceProvider2.SignData(m_EncodingScheme.GetBytes(valueToSign), m_SigningScheme);
		m_Signature = Convert.ToBase64String(inArray);
	}

	protected virtual bool ValidateSignature(string signature, SPSessionSecurityTokenCookieValueOption options)
	{
		if (signature == null)
		{
			throw new ArgumentNullException("signature");
		}
		if (string.IsNullOrEmpty(signature))
		{
			throw new ArgumentException(null, "signature");
		}
		if (SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation == (options & SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation))
		{
			throw new ArgumentException(null, "options");
		}
		bool flag = false;
		try
		{
			string text = BuildValueToSign(options);
			byte[] signature2 = Convert.FromBase64String(signature);
			byte[] bytes = m_EncodingScheme.GetBytes(text);
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			X509Certificate2 signingCertificate = ((SPTrustedProviderBase)local.LocalLoginProvider).SigningCertificate;
			flag = TryValidateSignature(bytes, signature2, signingCertificate);
			if (flag)
			{
				ULS.SendTraceTag(4012109u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Successfully validated signature using current signing certificate: '{0}'.", new object[1] { signingCertificate.Subject });
			}
			else
			{
				foreach (X509Certificate2 item in (ReadOnlyCollection<X509Certificate2>)(object)((SPTrustedProviderBase)local.LocalLoginProvider).AdditionalSigningCertificates)
				{
					if (flag = TryValidateSignature(bytes, signature2, item))
					{
						ULS.SendTraceTag(4012110u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Successfully validated signature using queued signing certificate: '{0}'.", new object[1] { item.Subject });
						break;
					}
				}
			}
			if (!flag)
			{
				ULSEvent.eventAuthentication_CookieSignatureValidationFailed.Send(text, signature);
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(914579u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to validate signature.");
			flag = false;
		}
		return flag;
	}

	private bool TryValidateSignature(byte[] inputValue, byte[] signature, X509Certificate2 signingCertificate)
	{
		bool flag = false;
		RSACryptoServiceProvider rSACryptoServiceProvider = (RSACryptoServiceProvider)signingCertificate.PublicKey.Key;
		CspParameters cspParameters = new CspParameters();
		cspParameters.ProviderType = 24;
		cspParameters.KeyNumber = (int)rSACryptoServiceProvider.CspKeyContainerInfo.KeyNumber;
		if (rSACryptoServiceProvider.CspKeyContainerInfo.MachineKeyStore)
		{
			cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
		}
		using RSACryptoServiceProvider rSACryptoServiceProvider2 = new RSACryptoServiceProvider(2048, cspParameters);
		rSACryptoServiceProvider2.ImportCspBlob(rSACryptoServiceProvider.ExportCspBlob(includePrivateParameters: false));
		return rSACryptoServiceProvider2.VerifyData(inputValue, m_SigningScheme, signature);
	}

	private string GetSerializedTimeStampFields()
	{
		string text = null;
		if (m_AuthenticationValidFromUtc.HasValue)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(m_Expires.ToFileTimeUtc().ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(';');
			stringBuilder.Append(m_AuthenticationValidFromUtc.Value.ToFileTimeUtc().ToString(CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}
		return m_Expires.ToFileTimeUtc().ToString(CultureInfo.InvariantCulture);
	}

	private bool TryParseMultivalueTimeField(string timeField)
	{
		bool flag = false;
		try
		{
			int num = 2;
			string[] array = timeField.Split(new char[1] { ';' }, num);
			if (array == null)
			{
				ULS.SendTraceTag(6113430u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "TryParseMultivalueTimeField: Split was null. Input: '{0}' Delimiter: '{1}'.", new object[2]
				{
					timeField,
					';'.ToString()
				});
				return false;
			}
			if (array.Length != num)
			{
				ULS.SendTraceTag(6113431u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "TryParseMultivalueTimeField: Unexpected element count after split. Input: '{0}' Delimiter: '{1}' Expected: '{2}' Actual: '{3}'.", new object[4]
				{
					timeField,
					';'.ToString(),
					num.ToString(CultureInfo.InvariantCulture),
					array.Length.ToString(CultureInfo.InvariantCulture)
				});
				return false;
			}
			long fileTime = long.Parse(array[0], CultureInfo.InvariantCulture);
			m_Expires = DateTime.FromFileTimeUtc(fileTime);
			long fileTime2 = long.Parse(array[1], CultureInfo.InvariantCulture);
			m_AuthenticationValidFromUtc = DateTime.FromFileTimeUtc(fileTime2);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6113432u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "TryParseMultivalueTimeField: Failed to parse multi value time field. Input: '{0}' Exception: '{1}'.", new object[2]
			{
				timeField,
				ex.ToString()
			});
			return false;
		}
	}

	public void InitializeOutgoingValidFromTime(IClaimsIdentity identity, SPSecurityTokenServiceOperationType operationType, DateTime? incomingAvfUtc)
	{
		DateTime? validFromUtc = null;
		if (TryGetAuthenticationValidFromTimeFromClaimsIdentity(identity, out validFromUtc))
		{
			switch (operationType)
			{
			case SPSecurityTokenServiceOperationType.FormsSignIn:
			case SPSecurityTokenServiceOperationType.OAuthRequest:
			case SPSecurityTokenServiceOperationType.OAuthS2SRequest:
				m_AuthenticationValidFromUtc = validFromUtc;
				break;
			case SPSecurityTokenServiceOperationType.FormsRebuild:
				if (incomingAvfUtc.HasValue)
				{
					m_AuthenticationValidFromUtc = incomingAvfUtc;
				}
				else
				{
					m_AuthenticationValidFromUtc = validFromUtc;
				}
				break;
			default:
				ULS.SendTraceTag(7996704u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Unexpected operation. Operation type: '{0}'.", new object[1] { operationType });
				break;
			}
		}
		else
		{
			ULS.SendTraceTag(7702730u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "No AVF time on the token. Not setting outgoing AVF.");
		}
		ULS.SendTraceTag(7702731u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Outgoing cookie AVF initialized. Operation type: '{0}' Incoming AVF: '{1}' New token AVF: '{2}' Outgoing AVF: '{3}'.", new object[4] { operationType, incomingAvfUtc, validFromUtc, m_AuthenticationValidFromUtc });
	}

	private bool TryGetAuthenticationValidFromTimeFromClaimsIdentity(IClaimsIdentity identity, out DateTime? validFromUtc)
	{
		validFromUtc = null;
		bool flag = false;
		if (identity == null)
		{
			ULS.SendTraceTag(6113435u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Output claims identity was null.");
		}
		else if (identity.Claims == null)
		{
			ULS.SendTraceTag(6113436u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Output claims identity claims were null.");
		}
		else
		{
			try
			{
				Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(identity.Claims, SPClaimTypes.AuthenticationValidFromUtc);
				if (singleClaim == null)
				{
					ULS.SendTraceTag(6113438u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "No token AVF claim in output claims.");
				}
				else
				{
					flag = SPClaimExtensions.TryGetValueAsFileTimeUtc(singleClaim, ref validFromUtc);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6113437u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to get token AVF from output claims with exception. Exception: '{0}'", new object[1] { ex });
			}
		}
		ULS.SendTraceTag(7702732u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Read token AVF from output claims. Token AVF: '{0}' Result: '{1}'.", new object[2] { validFromUtc, flag });
		return flag;
	}

	public virtual string LogString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Valid: '{0}', Username: <name>'{1}'</name>, UserKey: '{2}', Expires: '{3}', ValidFrom: '{4}', Audience: '{5}', IsPersistent: '{6}'", IsValid, UserName, UserKey, Expires, (!AuthenticationValidFromUtc.HasValue) ? "Null" : AuthenticationValidFromUtc.Value.ToFileTimeUtc().ToString(CultureInfo.InvariantCulture), AudienceUri, IsPersistent);
	}

	protected void SetUserName(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		UserName = ((IIdentity)identity).Name;
	}

	protected void SetUserKey(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		UserKey = SPClaimProviderManager.GetProviderUserKey(identity, ((IIdentity)identity).Name);
	}

	private void SetIsPersistent(RequestSecurityToken request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		IsPersistent = true;
		UserNameSecurityToken userNameSecurityToken = null;
		if (SPSecurityTokenServiceManager.Local.UseSessionCookies)
		{
			IsPersistent = false;
		}
		else if (request.OnBehalfOf != null && request.OnBehalfOf.GetSecurityToken() is UserNameSecurityToken token)
		{
			IsPersistent = SPFormsUserNameSecurityTokenHandler.GetIsPersisted(token);
		}
	}

	private void SetValidFromTime(IClaimsIdentity identity, SPSecurityTokenRequestContext context)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.OperationType.HasValue)
		{
			InitializeOutgoingValidFromTime(identity, context.OperationType.Value, context.AuthenticationValidFromTimeUtc);
		}
	}

	internal static bool CreateAndValidateCookieValue(string cookieValue, out ISPSessionSecurityTokenCookieValue resultCookie)
	{
		bool result = false;
		resultCookie = null;
		if (string.IsNullOrEmpty(cookieValue))
		{
			ULS.SendTraceTag(18712596u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "CreateAndValidateCookieValue: Empty cookie string received.");
		}
		else if ((resultCookie = SPClaimsUtility.GetCookieValueHandler()) == null)
		{
			ULS.SendTraceTag(18712597u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "CreateAndValidateCookieValue: Failed to get cookie handler.");
		}
		else if (!resultCookie.Initialize(cookieValue))
		{
			ULS.SendTraceTag(18712598u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "CreateAndValidateCookieValue: Failed to initialize cookie using the original cookie string. Length: '{0}'.", new object[1] { cookieValue.Length });
		}
		else if (!resultCookie.IsValid)
		{
			ULS.SendTraceTag(18712599u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "CreateAndValidateCookieValue: The cookie's value has been tampered with: <name>{0}</name>.", new object[1] { GetCookieStringForLogging(cookieValue) });
		}
		else if (resultCookie.IsExpired)
		{
			ULS.SendTraceTag(18712600u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "CreateAndValidateCookieValue: Cookie value has expired: '{0}'.", new object[1] { resultCookie.ExpireDateUtcFileTime });
		}
		else
		{
			ULS.SendTraceTag(18712601u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "CreateAndValidateCookieValue: Success.");
			result = true;
		}
		return result;
	}

	protected internal static string GetCookieStringForLogging(string cookieValue)
	{
		string result = string.Empty;
		try
		{
			if (string.IsNullOrEmpty(cookieValue))
			{
				return result;
			}
			result = ((cookieValue.Length > 50) ? cookieValue.Substring(0, Math.Min(cookieValue.Length - 50, 4096)) : cookieValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18905241u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "GetCookieStringForLogging: Exception encountered: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}
}

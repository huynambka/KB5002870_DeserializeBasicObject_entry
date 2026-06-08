using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200126F RID: 4719
	[ClientCallableType(Name = "AppPrincipalIdentityProvider", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "{3cc457ae-d404-4747-8b95-c6f86bfd1842}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipalIdentityProvider
	{
		// Token: 0x0600BACC RID: 47820 RVA: 0x004BCFF4 File Offset: 0x004BB1F4
		private SPAppPrincipalIdentityProvider(SPAppPrincipalIdentityProviderType identityProviderType)
		{
			SPAppPrincipalIdentityProvider.ValidateIdentityProviderType(identityProviderType);
			this.m_IdentityProviderType = identityProviderType;
		}

		// Token: 0x170037D4 RID: 14292
		// (get) Token: 0x0600BACD RID: 47821 RVA: 0x004BD009 File Offset: 0x004BB209
		public static SPAppPrincipalIdentityProvider Internal
		{
			get
			{
				return SPAppPrincipalIdentityProvider.InternalIdentityProvider;
			}
		}

		// Token: 0x170037D5 RID: 14293
		// (get) Token: 0x0600BACE RID: 47822 RVA: 0x004BD010 File Offset: 0x004BB210
		[ClientCallable]
		public static SPAppPrincipalIdentityProvider External
		{
			get
			{
				return SPAppPrincipalIdentityProvider.ExternalIdentityProvider;
			}
		}

		// Token: 0x170037D6 RID: 14294
		// (get) Token: 0x0600BACF RID: 47823 RVA: 0x004BD017 File Offset: 0x004BB217
		internal static SPAppPrincipalIdentityProvider Native
		{
			get
			{
				return SPAppPrincipalIdentityProvider.NativeIdentityProvider;
			}
		}

		// Token: 0x170037D7 RID: 14295
		// (get) Token: 0x0600BAD0 RID: 47824 RVA: 0x004BD01E File Offset: 0x004BB21E
		internal SPAppPrincipalIdentityProviderType IdentityProviderType
		{
			get
			{
				return this.m_IdentityProviderType;
			}
		}

		// Token: 0x170037D8 RID: 14296
		// (get) Token: 0x0600BAD1 RID: 47825 RVA: 0x004BD028 File Offset: 0x004BB228
		private string IdentityProviderShortName
		{
			get
			{
				string text = string.Empty;
				SPAppPrincipalIdentityProvider.ValidateIdentityProviderType(this.m_IdentityProviderType);
				if (this.m_IdentityProviderType == SPAppPrincipalIdentityProviderType.Internal)
				{
					text = "ms.sp.int";
				}
				else if (SPAppPrincipalIdentityProviderType.External == this.m_IdentityProviderType)
				{
					text = "ms.sp.ext";
				}
				else if (SPAppPrincipalIdentityProviderType.Native == this.m_IdentityProviderType)
				{
					text = "ms.sp.ntv";
				}
				return text;
			}
		}

		// Token: 0x0600BAD2 RID: 47826 RVA: 0x004BD078 File Offset: 0x004BB278
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "[{0} identity provider]", new object[] { this.IdentityProviderType.ToString() });
		}

		// Token: 0x0600BAD3 RID: 47827 RVA: 0x004BD0AF File Offset: 0x004BB2AF
		private static void ValidateIdentityProviderType(SPAppPrincipalIdentityProviderType identityProviderType)
		{
			if (identityProviderType != SPAppPrincipalIdentityProviderType.Internal && SPAppPrincipalIdentityProviderType.External != identityProviderType && SPAppPrincipalIdentityProviderType.Native != identityProviderType)
			{
				throw new ArgumentOutOfRangeException("identityProviderType");
			}
		}

		// Token: 0x0600BAD4 RID: 47828 RVA: 0x004BD0C8 File Offset: 0x004BB2C8
		private bool IsIdentityProviderFor(string originalIssuer)
		{
			if (string.IsNullOrWhiteSpace(originalIssuer))
			{
				throw new ArgumentNullException("originalIssuer");
			}
			if (!SPOriginalIssuers.IsValidIssuer(originalIssuer))
			{
				ULS.SendTraceTag(3526919U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Unrecognized app principal identity provider original issuer: '{0}'", new object[] { originalIssuer });
				throw new ArgumentException(null, "originalIssuer");
			}
			bool flag = true;
			string issuerIdentifier;
			if (SPOriginalIssuers.GetIssuerType(originalIssuer) != SPOriginalIssuerType.TrustedProvider)
			{
				ULS.SendTraceTag(3526920U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Unrecognized app principal identity provider original issuer: '{0}'. Not Trusted Provider type.", new object[] { originalIssuer });
				flag = false;
			}
			else if ((issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(originalIssuer)) == null)
			{
				ULS.SendTraceTag(3526921U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Unrecognized app principal identity provider original issuer: '{0}'. No Issuer Identifier.", new object[] { originalIssuer });
				flag = false;
			}
			else if (!string.Equals(this.IdentityProviderShortName, issuerIdentifier, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(3526922U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "app principal identity provider doesn't match. Original issuer: '{0}', Identity Provider Type: '{1}'", new object[] { originalIssuer, this.IdentityProviderType });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600BAD5 RID: 47829 RVA: 0x004BD1CC File Offset: 0x004BB3CC
		internal static SPAppPrincipalIdentityProvider GetAppPrincipalIdentityProviderForOriginalIssuer(string originalIssuer)
		{
			if (string.IsNullOrWhiteSpace(originalIssuer))
			{
				throw new ArgumentNullException("originalIssuer");
			}
			if (SPAppPrincipalIdentityProvider.External.IsIdentityProviderFor(originalIssuer))
			{
				return SPAppPrincipalIdentityProvider.External;
			}
			if (SPAppPrincipalIdentityProvider.Internal.IsIdentityProviderFor(originalIssuer))
			{
				return SPAppPrincipalIdentityProvider.Internal;
			}
			if (SPAppPrincipalIdentityProvider.Native.IsIdentityProviderFor(originalIssuer))
			{
				return SPAppPrincipalIdentityProvider.Native;
			}
			ULS.SendTraceTag(3526923U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Unrecognized app principal identity provider original issuer: '{0}'", new object[] { originalIssuer });
			throw new ArgumentException(null, "originalIssuer");
		}

		// Token: 0x0600BAD6 RID: 47830 RVA: 0x004BD254 File Offset: 0x004BB454
		internal string BuildEncodedClaimValue(string appIdentifier, string realm)
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				throw new ArgumentNullException("appIdentifier");
			}
			if (string.IsNullOrEmpty(realm))
			{
				throw new ArgumentNullException("realm");
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[] { appIdentifier, realm });
			return this.BuildEncodedClaimValue(text);
		}

		// Token: 0x0600BAD7 RID: 47831 RVA: 0x004BD2B0 File Offset: 0x004BB4B0
		internal string BuildEncodedClaimValue(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			string text;
			if (this.m_IdentityProviderType == SPAppPrincipalIdentityProviderType.Internal)
			{
				text = "ms.sp.int";
			}
			else if (SPAppPrincipalIdentityProviderType.External == this.m_IdentityProviderType)
			{
				text = "ms.sp.ext";
			}
			else
			{
				if (SPAppPrincipalIdentityProviderType.Native != this.m_IdentityProviderType)
				{
					throw new InvalidOperationException("Invalid identity provider.");
				}
				text = "ms.sp.ntv";
			}
			string text2 = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, text);
			string text3 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPServerToServerProtocolConstants.InternalNameIdClaimType, nameIdentifier, SPClaimValueTypes.String, text2);
			return SPUtility.FormatAccountName("i", text3);
		}

		// Token: 0x04006E1A RID: 28186
		private static SPAppPrincipalIdentityProvider InternalIdentityProvider = new SPAppPrincipalIdentityProvider(SPAppPrincipalIdentityProviderType.Internal);

		// Token: 0x04006E1B RID: 28187
		private static SPAppPrincipalIdentityProvider ExternalIdentityProvider = new SPAppPrincipalIdentityProvider(SPAppPrincipalIdentityProviderType.External);

		// Token: 0x04006E1C RID: 28188
		private static SPAppPrincipalIdentityProvider NativeIdentityProvider = new SPAppPrincipalIdentityProvider(SPAppPrincipalIdentityProviderType.Native);

		// Token: 0x04006E1D RID: 28189
		private SPAppPrincipalIdentityProviderType m_IdentityProviderType;
	}
}

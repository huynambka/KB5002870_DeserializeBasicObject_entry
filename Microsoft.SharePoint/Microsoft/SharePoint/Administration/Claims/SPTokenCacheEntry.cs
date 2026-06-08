using System;
using System.Globalization;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.IO;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B85 RID: 7045
	[Serializable]
	internal class SPTokenCacheEntry : ISerializable
	{
		// Token: 0x170055DF RID: 21983
		// (get) Token: 0x060118B6 RID: 71862 RVA: 0x006CEE5D File Offset: 0x006CD05D
		public DateTime? AuthenticationValidFromUtc
		{
			get
			{
				return this.m_authenticationValidFromUtc;
			}
		}

		// Token: 0x170055E0 RID: 21984
		// (get) Token: 0x060118B7 RID: 71863 RVA: 0x006CEE65 File Offset: 0x006CD065
		public SecurityToken Token
		{
			get
			{
				return this.m_securityToken;
			}
		}

		// Token: 0x170055E1 RID: 21985
		// (get) Token: 0x060118B8 RID: 71864 RVA: 0x006CEE6D File Offset: 0x006CD06D
		public Microsoft.IdentityModel.Tokens.SessionSecurityToken SessionToken
		{
			get
			{
				return this.m_securityToken as Microsoft.IdentityModel.Tokens.SessionSecurityToken;
			}
		}

		// Token: 0x060118B9 RID: 71865 RVA: 0x006CEE7C File Offset: 0x006CD07C
		public SPTokenCacheEntry(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			this.m_securityToken = token;
			if (!this.TryInitializeValidFromTime())
			{
				AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702738U), "Failed to initialize valid from time from the token.");
				this.m_authenticationValidFromUtc = null;
			}
		}

		// Token: 0x060118BA RID: 71866 RVA: 0x006CEECC File Offset: 0x006CD0CC
		public SPTokenCacheEntry(SecurityToken token, DateTime? authenticationValidFrom)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			this.m_securityToken = token;
			if (authenticationValidFrom == null)
			{
				this.m_authenticationValidFromUtc = null;
				return;
			}
			if (authenticationValidFrom.Value.Kind == DateTimeKind.Unspecified)
			{
				AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702739U), "Supplied timestamp has a DateTimeKind of unspecified. Throwing an exception because we cannot know what time this actually is. DateTime: '{0}'.", new object[] { authenticationValidFrom.Value.ToString() });
				throw new ArgumentException(null, "authenticationValidFrom");
			}
			this.m_authenticationValidFromUtc = new DateTime?(authenticationValidFrom.Value.ToUniversalTime());
		}

		// Token: 0x060118BB RID: 71867 RVA: 0x006CEF78 File Offset: 0x006CD178
		public void SerializeToken(SecurityTokenSerializer tokenSerializer)
		{
			if (tokenSerializer == null)
			{
				throw new ArgumentNullException("tokenSerializer");
			}
			if (!string.IsNullOrEmpty(this.m_serializedSecurityToken))
			{
				ULS.SendTraceTag(6113483U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTokenCacheEntry.SerializeToken: Token already serialized.");
				return;
			}
			ULS.SendTraceTag(6113484U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPTokenCacheEntry.SerializeToken: Pre-serializing token.");
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
			{
				tokenSerializer.WriteToken(xmlWriter, this.m_securityToken);
			}
			this.m_serializedSecurityToken = stringBuilder.ToString();
		}

		// Token: 0x060118BC RID: 71868 RVA: 0x006CF010 File Offset: 0x006CD210
		protected SPTokenCacheEntry(SerializationInfo info, StreamingContext context)
		{
			long @int = info.GetInt64(SPTokenCacheEntry.SerializationKeys.AuthenticationValidFrom);
			this.m_authenticationValidFromUtc = null;
			if (@int != -1L)
			{
				try
				{
					this.m_authenticationValidFromUtc = new DateTime?(DateTime.FromFileTimeUtc(@int));
				}
				catch (Exception ex)
				{
					AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702740U), "Failed to parse serialized file time. File time: '{0}' Exception: '{1}'.", new object[]
					{
						@int.ToString(CultureInfo.InvariantCulture),
						ex.ToString()
					});
				}
			}
			this.m_securityToken = null;
			this.m_serializedSecurityToken = info.GetString(SPTokenCacheEntry.SerializationKeys.Token);
			if (string.IsNullOrEmpty(this.m_serializedSecurityToken))
			{
				AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702741U), "Serialized token value was null or empty. Token instance will be null. Value: '{0}'.", new object[] { this.m_serializedSecurityToken ?? "Null" });
				return;
			}
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(this.m_serializedSecurityToken)))
			{
				SecurityToken securityToken = FederatedAuthentication.ServiceConfiguration.SecurityTokenHandlers.ReadToken(xmlReader);
				if (securityToken == null)
				{
					AuthAssert.SendEvent(TaggingUtilities.ReserveTag(7702742U), "ReadToken returned a null token. Token instance wil be null.");
				}
				this.m_securityToken = securityToken;
			}
		}

		// Token: 0x060118BD RID: 71869 RVA: 0x006CF150 File Offset: 0x006CD350
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (string.IsNullOrEmpty(this.m_serializedSecurityToken))
			{
				ULS.SendTraceTag(6113485U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTokenCacheEntry.GetObjectData: Token not pre-serialized. Serializing now.");
				SecurityTokenSerializerAdapter securityTokenSerializerAdapter = new SecurityTokenSerializerAdapter(FederatedAuthentication.ServiceConfiguration.SecurityTokenHandlers, MessageSecurityVersion.Default.SecurityVersion, false, new SamlSerializer(), null, null);
				this.SerializeToken(securityTokenSerializerAdapter);
			}
			long num = -1L;
			if (this.m_authenticationValidFromUtc != null)
			{
				num = this.m_authenticationValidFromUtc.Value.ToFileTimeUtc();
			}
			info.AddValue(SPTokenCacheEntry.SerializationKeys.AuthenticationValidFrom, num);
			info.AddValue(SPTokenCacheEntry.SerializationKeys.Token, this.m_serializedSecurityToken);
		}

		// Token: 0x060118BE RID: 71870 RVA: 0x006CF1EC File Offset: 0x006CD3EC
		private bool TryInitializeValidFromTime()
		{
			bool flag = false;
			if (this.SessionToken == null)
			{
				ULS.SendTraceTag(6113486U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "InitializeValidFromTime: Session token was null.");
				flag = true;
			}
			else
			{
				try
				{
					Claim singleClaim = this.SessionToken.GetSingleClaim(SPClaimTypes.AuthenticationValidFromUtc);
					if (singleClaim == null)
					{
						ULS.SendTraceTag(6113487U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "InitializeValidFromTime: No valid from claim present.");
						flag = true;
					}
					else
					{
						flag = singleClaim.TryGetValueAsFileTimeUtc(out this.m_authenticationValidFromUtc);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6113488U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "InitializeValidFromTime: Failed to get claim from claim set with exception. Exception: '{0}'.", new object[] { ex.ToString() });
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0400B8AF RID: 47279
		private const long NullValidFromTime = -1L;

		// Token: 0x0400B8B0 RID: 47280
		private DateTime? m_authenticationValidFromUtc;

		// Token: 0x0400B8B1 RID: 47281
		private SecurityToken m_securityToken;

		// Token: 0x0400B8B2 RID: 47282
		private string m_serializedSecurityToken;

		// Token: 0x02001B86 RID: 7046
		private static class SerializationKeys
		{
			// Token: 0x0400B8B3 RID: 47283
			public static readonly string AuthenticationValidFrom = "avf";

			// Token: 0x0400B8B4 RID: 47284
			public static readonly string Token = "token";
		}
	}
}

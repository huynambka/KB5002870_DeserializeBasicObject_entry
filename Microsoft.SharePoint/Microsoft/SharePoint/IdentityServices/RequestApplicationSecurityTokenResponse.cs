using System;
using System.Collections.ObjectModel;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityServices
{
	// Token: 0x02001B0A RID: 6922
	[DataContract(Name = "rstr", Namespace = "http://schemas.microsoft.com/sharepoint/2011/05/securitytokenservice")]
	internal sealed class RequestApplicationSecurityTokenResponse
	{
		// Token: 0x06011373 RID: 70515 RVA: 0x006AE6D4 File Offset: 0x006AC8D4
		public RequestApplicationSecurityTokenResponse(string securityTokenString, DateTime validFrom, DateTime validTo)
		{
			this._rawToken = securityTokenString;
			this._validFrom = validFrom;
			this._validTo = validTo;
		}

		// Token: 0x1700543B RID: 21563
		// (get) Token: 0x06011374 RID: 70516 RVA: 0x006AE6F1 File Offset: 0x006AC8F1
		public string RawToken
		{
			get
			{
				return this._rawToken;
			}
		}

		// Token: 0x1700543C RID: 21564
		// (get) Token: 0x06011375 RID: 70517 RVA: 0x006AE6F9 File Offset: 0x006AC8F9
		// (set) Token: 0x06011376 RID: 70518 RVA: 0x006AE701 File Offset: 0x006AC901
		public string RequestedProofKey
		{
			get
			{
				return this._requestedProofKey;
			}
			internal set
			{
				this._requestedProofKey = value;
			}
		}

		// Token: 0x1700543D RID: 21565
		// (get) Token: 0x06011377 RID: 70519 RVA: 0x006AE70C File Offset: 0x006AC90C
		public JsonWebSecurityToken Token
		{
			get
			{
				if (this._rawToken == null)
				{
					return null;
				}
				if (this._cachedToken == null)
				{
					JsonWebSecurityTokenHandler jsonWebSecurityTokenHandler = new RequestApplicationSecurityTokenResponse.NonValidatingJsonWebSecurityTokenHandler();
					this._cachedToken = (JsonWebSecurityToken)jsonWebSecurityTokenHandler.ReadToken(this._rawToken);
				}
				return this._cachedToken;
			}
		}

		// Token: 0x1700543E RID: 21566
		// (get) Token: 0x06011378 RID: 70520 RVA: 0x006AE74E File Offset: 0x006AC94E
		public DateTime ValidFrom
		{
			get
			{
				return this._validFrom;
			}
		}

		// Token: 0x1700543F RID: 21567
		// (get) Token: 0x06011379 RID: 70521 RVA: 0x006AE756 File Offset: 0x006AC956
		public DateTime ValidTo
		{
			get
			{
				return this._validTo;
			}
		}

		// Token: 0x0601137A RID: 70522 RVA: 0x006AE760 File Offset: 0x006AC960
		public override string ToString()
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(RequestApplicationSecurityTokenResponse));
			string @string;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractSerializer.WriteObject(memoryStream, this);
				@string = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			return @string;
		}

		// Token: 0x0400B6CD RID: 46797
		[DataMember(Name = "rawToken")]
		private string _rawToken;

		// Token: 0x0400B6CE RID: 46798
		[DataMember(Name = "validFrom")]
		private DateTime _validFrom;

		// Token: 0x0400B6CF RID: 46799
		[DataMember(Name = "validTo")]
		private DateTime _validTo;

		// Token: 0x0400B6D0 RID: 46800
		[DataMember(Name = "proofKey")]
		private string _requestedProofKey;

		// Token: 0x0400B6D1 RID: 46801
		private JsonWebSecurityToken _cachedToken;

		// Token: 0x02001B0B RID: 6923
		internal sealed class NonValidatingJsonWebSecurityTokenHandler : JsonWebSecurityTokenHandler
		{
			// Token: 0x0601137B RID: 70523 RVA: 0x006AE7BC File Offset: 0x006AC9BC
			internal NonValidatingJsonWebSecurityTokenHandler()
				: base(new JsonWebSecurityTokenRequirement
				{
					AllowActorToken = true
				})
			{
				base.Configuration = new Microsoft.IdentityModel.Tokens.SecurityTokenHandlerConfiguration();
				base.Configuration.IssuerTokenResolver = RequestApplicationSecurityTokenResponse.NonValidatingJsonWebSecurityTokenHandler.NonValidatingIssuerTokenResolver.Default;
				base.Configuration.AudienceRestriction = new Microsoft.IdentityModel.Tokens.AudienceRestriction(AudienceUriMode.Never);
			}

			// Token: 0x0601137C RID: 70524 RVA: 0x006AE809 File Offset: 0x006ACA09
			protected override SecurityToken VerifySignature(string signingInput, string signature, string algorithm, SecurityToken signingToken)
			{
				return null;
			}

			// Token: 0x02001B0C RID: 6924
			private sealed class NonValidatingIssuerTokenResolver : Microsoft.IdentityModel.Tokens.IssuerTokenResolver
			{
				// Token: 0x0601137D RID: 70525 RVA: 0x006AE80C File Offset: 0x006ACA0C
				private NonValidatingIssuerTokenResolver()
				{
				}

				// Token: 0x0601137E RID: 70526 RVA: 0x006AE814 File Offset: 0x006ACA14
				protected override bool TryResolveTokenCore(SecurityKeyIdentifier keyIdentifier, out SecurityToken token)
				{
					token = RequestApplicationSecurityTokenResponse.NonValidatingJsonWebSecurityTokenHandler.NonValidatingIssuerTokenResolver.NotImplementedSecurityToken.Singleton;
					return true;
				}

				// Token: 0x0400B6D2 RID: 46802
				internal static readonly RequestApplicationSecurityTokenResponse.NonValidatingJsonWebSecurityTokenHandler.NonValidatingIssuerTokenResolver Default = new RequestApplicationSecurityTokenResponse.NonValidatingJsonWebSecurityTokenHandler.NonValidatingIssuerTokenResolver();

				// Token: 0x02001B0D RID: 6925
				private sealed class NotImplementedSecurityToken : SecurityToken
				{
					// Token: 0x06011380 RID: 70528 RVA: 0x006AE82A File Offset: 0x006ACA2A
					private NotImplementedSecurityToken()
					{
					}

					// Token: 0x17005440 RID: 21568
					// (get) Token: 0x06011381 RID: 70529 RVA: 0x006AE832 File Offset: 0x006ACA32
					public override string Id
					{
						get
						{
							throw new NotImplementedException();
						}
					}

					// Token: 0x17005441 RID: 21569
					// (get) Token: 0x06011382 RID: 70530 RVA: 0x006AE839 File Offset: 0x006ACA39
					public override ReadOnlyCollection<SecurityKey> SecurityKeys
					{
						get
						{
							throw new NotImplementedException();
						}
					}

					// Token: 0x17005442 RID: 21570
					// (get) Token: 0x06011383 RID: 70531 RVA: 0x006AE840 File Offset: 0x006ACA40
					public override DateTime ValidFrom
					{
						get
						{
							throw new NotImplementedException();
						}
					}

					// Token: 0x17005443 RID: 21571
					// (get) Token: 0x06011384 RID: 70532 RVA: 0x006AE847 File Offset: 0x006ACA47
					public override DateTime ValidTo
					{
						get
						{
							throw new NotImplementedException();
						}
					}

					// Token: 0x0400B6D3 RID: 46803
					internal static readonly RequestApplicationSecurityTokenResponse.NonValidatingJsonWebSecurityTokenHandler.NonValidatingIssuerTokenResolver.NotImplementedSecurityToken Singleton = new RequestApplicationSecurityTokenResponse.NonValidatingJsonWebSecurityTokenHandler.NonValidatingIssuerTokenResolver.NotImplementedSecurityToken();
				}
			}
		}
	}
}

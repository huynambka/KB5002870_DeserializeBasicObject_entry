using System;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityServices
{
	// Token: 0x02001B09 RID: 6921
	[DataContract(Name = "rst", Namespace = "http://schemas.microsoft.com/sharepoint/2011/05/securitytokenservice")]
	internal sealed class RequestApplicationSecurityToken
	{
		// Token: 0x17005433 RID: 21555
		// (get) Token: 0x06011362 RID: 70498 RVA: 0x006AE554 File Offset: 0x006AC754
		// (set) Token: 0x06011363 RID: 70499 RVA: 0x006AE55C File Offset: 0x006AC75C
		public string RequestType
		{
			get
			{
				return this._requestType;
			}
			set
			{
				this._requestType = value;
			}
		}

		// Token: 0x17005434 RID: 21556
		// (get) Token: 0x06011364 RID: 70500 RVA: 0x006AE565 File Offset: 0x006AC765
		// (set) Token: 0x06011365 RID: 70501 RVA: 0x006AE56D File Offset: 0x006AC76D
		public string AppliesTo
		{
			get
			{
				return this._appliesTo;
			}
			set
			{
				this._appliesTo = value;
			}
		}

		// Token: 0x17005435 RID: 21557
		// (get) Token: 0x06011366 RID: 70502 RVA: 0x006AE576 File Offset: 0x006AC776
		// (set) Token: 0x06011367 RID: 70503 RVA: 0x006AE57E File Offset: 0x006AC77E
		public string NameId
		{
			get
			{
				return this._nameId;
			}
			set
			{
				this._nameId = value;
			}
		}

		// Token: 0x17005436 RID: 21558
		// (get) Token: 0x06011368 RID: 70504 RVA: 0x006AE587 File Offset: 0x006AC787
		// (set) Token: 0x06011369 RID: 70505 RVA: 0x006AE58F File Offset: 0x006AC78F
		public string HomeRealm
		{
			get
			{
				return this._homeRealm;
			}
			set
			{
				this._homeRealm = value;
			}
		}

		// Token: 0x17005437 RID: 21559
		// (get) Token: 0x0601136A RID: 70506 RVA: 0x006AE598 File Offset: 0x006AC798
		// (set) Token: 0x0601136B RID: 70507 RVA: 0x006AE5A0 File Offset: 0x006AC7A0
		public string TargetRealm
		{
			get
			{
				return this._targetRealm;
			}
			set
			{
				this._targetRealm = value;
			}
		}

		// Token: 0x17005438 RID: 21560
		// (get) Token: 0x0601136C RID: 70508 RVA: 0x006AE5AC File Offset: 0x006AC7AC
		// (set) Token: 0x0601136D RID: 70509 RVA: 0x006AE608 File Offset: 0x006AC808
		public JsonWebSecurityToken OnBehalfOf
		{
			get
			{
				if (this._onBehalfOf == null)
				{
					return null;
				}
				if (this._cachedOnBehalfOfToken == null)
				{
					this._cachedOnBehalfOfToken = (JsonWebSecurityToken)new JsonWebSecurityTokenHandler(new JsonWebSecurityTokenRequirement
					{
						AllowActorToken = true
					})
					{
						Configuration = new SecurityTokenHandlerConfiguration()
					}.ReadToken(this._onBehalfOf);
				}
				return this._cachedOnBehalfOfToken;
			}
			set
			{
				if (value == null)
				{
					this._onBehalfOf = null;
					return;
				}
				this._onBehalfOf = new JsonWebSecurityTokenHandler(new JsonWebSecurityTokenRequirement
				{
					AllowActorToken = true
				})
				{
					Configuration = new SecurityTokenHandlerConfiguration()
				}.WriteTokenAsString(value);
				this._cachedOnBehalfOfToken = null;
			}
		}

		// Token: 0x17005439 RID: 21561
		// (get) Token: 0x0601136E RID: 70510 RVA: 0x006AE653 File Offset: 0x006AC853
		// (set) Token: 0x0601136F RID: 70511 RVA: 0x006AE65B File Offset: 0x006AC85B
		public string ApplicationContext
		{
			get
			{
				return this._appContext;
			}
			set
			{
				this._appContext = value;
			}
		}

		// Token: 0x1700543A RID: 21562
		// (get) Token: 0x06011370 RID: 70512 RVA: 0x006AE664 File Offset: 0x006AC864
		// (set) Token: 0x06011371 RID: 70513 RVA: 0x006AE66C File Offset: 0x006AC86C
		public int LoopbackLifetime
		{
			get
			{
				return this._loopbackTTL;
			}
			set
			{
				this._loopbackTTL = value;
			}
		}

		// Token: 0x06011372 RID: 70514 RVA: 0x006AE678 File Offset: 0x006AC878
		public override string ToString()
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(RequestApplicationSecurityToken));
			string @string;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractSerializer.WriteObject(memoryStream, this);
				@string = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			return @string;
		}

		// Token: 0x0400B6C4 RID: 46788
		[DataMember(Name = "requestType")]
		private string _requestType;

		// Token: 0x0400B6C5 RID: 46789
		[DataMember(Name = "appliesTo")]
		private string _appliesTo;

		// Token: 0x0400B6C6 RID: 46790
		[DataMember(Name = "nameId")]
		private string _nameId;

		// Token: 0x0400B6C7 RID: 46791
		[DataMember(Name = "onBehalfOf")]
		private string _onBehalfOf;

		// Token: 0x0400B6C8 RID: 46792
		[DataMember(Name = "appContext")]
		private string _appContext;

		// Token: 0x0400B6C9 RID: 46793
		[DataMember(Name = "homeRealm")]
		private string _homeRealm;

		// Token: 0x0400B6CA RID: 46794
		[DataMember(Name = "targetRealm")]
		private string _targetRealm;

		// Token: 0x0400B6CB RID: 46795
		[DataMember(Name = "loopbackTTL")]
		private int _loopbackTTL;

		// Token: 0x0400B6CC RID: 46796
		private JsonWebSecurityToken _cachedOnBehalfOfToken;
	}
}

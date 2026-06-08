using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing.Internal
{
	// Token: 0x02001ECA RID: 7882
	internal class SPSharingLinkParsedParameters
	{
		// Token: 0x17005E86 RID: 24198
		// (get) Token: 0x06013812 RID: 79890 RVA: 0x0078B667 File Offset: 0x00789867
		internal string AuthKey
		{
			get
			{
				return this.m_authKey;
			}
		}

		// Token: 0x17005E87 RID: 24199
		// (get) Token: 0x06013813 RID: 79891 RVA: 0x0078B66F File Offset: 0x0078986F
		// (set) Token: 0x06013814 RID: 79892 RVA: 0x0078B677 File Offset: 0x00789877
		internal string EmailAddress { get; private set; }

		// Token: 0x17005E88 RID: 24200
		// (get) Token: 0x06013815 RID: 79893 RVA: 0x0078B680 File Offset: 0x00789880
		// (set) Token: 0x06013816 RID: 79894 RVA: 0x0078B688 File Offset: 0x00789888
		internal SPSharingLinkHandler.ErrorReason ParsingError { get; private set; }

		// Token: 0x17005E89 RID: 24201
		// (get) Token: 0x06013817 RID: 79895 RVA: 0x0078B691 File Offset: 0x00789891
		// (set) Token: 0x06013818 RID: 79896 RVA: 0x0078B699 File Offset: 0x00789899
		internal DateTime ExpirationTime { get; private set; }

		// Token: 0x17005E8A RID: 24202
		// (get) Token: 0x06013819 RID: 79897 RVA: 0x0078B6A2 File Offset: 0x007898A2
		// (set) Token: 0x0601381A RID: 79898 RVA: 0x0078B6AA File Offset: 0x007898AA
		internal string GuestAccessToken { get; private set; }

		// Token: 0x17005E8B RID: 24203
		// (get) Token: 0x0601381B RID: 79899 RVA: 0x0078B6B3 File Offset: 0x007898B3
		// (set) Token: 0x0601381C RID: 79900 RVA: 0x0078B6BB File Offset: 0x007898BB
		internal bool IsForceDownloadUrl { get; private set; }

		// Token: 0x17005E8C RID: 24204
		// (get) Token: 0x0601381D RID: 79901 RVA: 0x0078B6C4 File Offset: 0x007898C4
		// (set) Token: 0x0601381E RID: 79902 RVA: 0x0078B6CC File Offset: 0x007898CC
		internal bool IsFolder { get; private set; }

		// Token: 0x17005E8D RID: 24205
		// (get) Token: 0x0601381F RID: 79903 RVA: 0x0078B6D5 File Offset: 0x007898D5
		// (set) Token: 0x06013820 RID: 79904 RVA: 0x0078B6DD File Offset: 0x007898DD
		internal bool IsFormsEnabledLink { get; private set; }

		// Token: 0x17005E8E RID: 24206
		// (get) Token: 0x06013821 RID: 79905 RVA: 0x0078B6E6 File Offset: 0x007898E6
		// (set) Token: 0x06013822 RID: 79906 RVA: 0x0078B6EE File Offset: 0x007898EE
		internal bool IsPreAuthUrl { get; private set; }

		// Token: 0x17005E8F RID: 24207
		// (get) Token: 0x06013823 RID: 79907 RVA: 0x0078B6F7 File Offset: 0x007898F7
		// (set) Token: 0x06013824 RID: 79908 RVA: 0x0078B6FF File Offset: 0x007898FF
		internal bool IsReadWrite { get; private set; }

		// Token: 0x17005E90 RID: 24208
		// (get) Token: 0x06013825 RID: 79909 RVA: 0x0078B708 File Offset: 0x00789908
		// (set) Token: 0x06013826 RID: 79910 RVA: 0x0078B710 File Offset: 0x00789910
		internal bool IsShareByLinkRequest { get; private set; }

		// Token: 0x17005E91 RID: 24209
		// (get) Token: 0x06013827 RID: 79911 RVA: 0x0078B719 File Offset: 0x00789919
		// (set) Token: 0x06013828 RID: 79912 RVA: 0x0078B721 File Offset: 0x00789921
		internal bool IsShareTokenEnabledLink { get; private set; }

		// Token: 0x17005E92 RID: 24210
		// (get) Token: 0x06013829 RID: 79913 RVA: 0x0078B72A File Offset: 0x0078992A
		// (set) Token: 0x0601382A RID: 79914 RVA: 0x0078B732 File Offset: 0x00789932
		internal SharingLinkKind LinkKind { get; private set; }

		// Token: 0x17005E93 RID: 24211
		// (get) Token: 0x0601382B RID: 79915 RVA: 0x0078B73B File Offset: 0x0078993B
		// (set) Token: 0x0601382C RID: 79916 RVA: 0x0078B743 File Offset: 0x00789943
		internal SPShareByLinkHelper.SharingType SharingType { get; private set; }

		// Token: 0x17005E94 RID: 24212
		// (get) Token: 0x0601382D RID: 79917 RVA: 0x0078B74C File Offset: 0x0078994C
		// (set) Token: 0x0601382E RID: 79918 RVA: 0x0078B754 File Offset: 0x00789954
		internal int TokenSchemaRevision { get; private set; }

		// Token: 0x17005E95 RID: 24213
		// (get) Token: 0x0601382F RID: 79919 RVA: 0x0078B75D File Offset: 0x0078995D
		// (set) Token: 0x06013830 RID: 79920 RVA: 0x0078B765 File Offset: 0x00789965
		internal string UniqueIdString { get; private set; }

		// Token: 0x17005E96 RID: 24214
		// (get) Token: 0x06013831 RID: 79921 RVA: 0x0078B76E File Offset: 0x0078996E
		// (set) Token: 0x06013832 RID: 79922 RVA: 0x0078B776 File Offset: 0x00789976
		internal Uri Url { get; private set; }

		// Token: 0x17005E97 RID: 24215
		// (get) Token: 0x06013833 RID: 79923 RVA: 0x0078B77F File Offset: 0x0078997F
		// (set) Token: 0x06013834 RID: 79924 RVA: 0x0078B787 File Offset: 0x00789987
		internal string UserId { get; private set; }

		// Token: 0x17005E98 RID: 24216
		// (get) Token: 0x06013835 RID: 79925 RVA: 0x0078B790 File Offset: 0x00789990
		// (set) Token: 0x06013836 RID: 79926 RVA: 0x0078B798 File Offset: 0x00789998
		internal SPSharingLinkObjectParam SharedObject { get; private set; }

		// Token: 0x17005E99 RID: 24217
		// (get) Token: 0x06013837 RID: 79927 RVA: 0x0078B7A1 File Offset: 0x007899A1
		// (set) Token: 0x06013838 RID: 79928 RVA: 0x0078B7A9 File Offset: 0x007899A9
		internal SPSharingLinkObjectParam LinkTarget { get; private set; }

		// Token: 0x06013839 RID: 79929 RVA: 0x0078B7B2 File Offset: 0x007899B2
		internal SPSharingLinkParsedParameters()
		{
			this.Url = null;
			this.IsShareByLinkRequest = false;
			this.LinkKind = SharingLinkKind.Uninitialized;
			this.SharingType = SPShareByLinkHelper.SharingType.Default;
			this.ExpirationTime = DateTime.MinValue;
			this.ParsingError = SPSharingLinkHandler.ErrorReason.Unknown;
		}

		// Token: 0x0601383A RID: 79930 RVA: 0x0078B7E8 File Offset: 0x007899E8
		internal SPSharingLinkHandler.ErrorReason ParseFrom(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.Url = context.Request.Url;
			NameValueCollection queryString = context.Request.QueryString;
			this.ParsingError = this.Initialize(queryString);
			return this.ParsingError;
		}

		// Token: 0x0601383B RID: 79931 RVA: 0x0078B834 File Offset: 0x00789A34
		internal SPSharingLinkHandler.ErrorReason ParseFrom(Uri url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			this.Url = url;
			NameValueCollection nameValueCollection;
			if (string.IsNullOrEmpty(url.Query))
			{
				nameValueCollection = new NameValueCollection();
			}
			else
			{
				nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			}
			this.ParsingError = this.Initialize(nameValueCollection);
			return this.ParsingError;
		}

		// Token: 0x0601383C RID: 79932 RVA: 0x0078B890 File Offset: 0x00789A90
		private SPSharingLinkHandler.ErrorReason Initialize(NameValueCollection parsedQueryString)
		{
			Guid guid = Guid.Empty;
			SPSharedObjectType spsharedObjectType = SPSharedObjectType.Unknown;
			string text = parsedQueryString["docid"];
			string text2 = parsedQueryString["folderid"];
			string text3 = parsedQueryString["download"];
			string text4 = parsedQueryString["expiration"];
			string text5 = parsedQueryString["authurl"];
			string text6 = parsedQueryString["rev"];
			string text7 = parsedQueryString["share"];
			this.EmailAddress = parsedQueryString["email"];
			this.m_authKey = parsedQueryString["authkey"];
			this.GuestAccessToken = parsedQueryString["guestaccesstoken"];
			this.IsForceDownloadUrl = !string.IsNullOrEmpty(text3) && text3.Equals("1", StringComparison.OrdinalIgnoreCase);
			this.UserId = parsedQueryString["userid"];
			if (string.IsNullOrEmpty(this.GuestAccessToken) && string.IsNullOrEmpty(this.AuthKey) && string.IsNullOrEmpty(text7))
			{
				ULS.SendTraceTag(23696514U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkParsedParameters.Initialize: Not a ShareByLink request - missing access token, share token, or authkey");
				return SPSharingLinkHandler.ErrorReason.NoGuestAccessToken;
			}
			if (string.IsNullOrEmpty(text7))
			{
				if (!string.IsNullOrWhiteSpace(this.GuestAccessToken) && this.GuestAccessToken.Contains(" "))
				{
					ULS.SendTraceTag(23696516U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: GuestAccessToken is partially decoded, fixing up decoding on GuestAccessToken.");
					this.GuestAccessToken = this.GuestAccessToken.Replace(" ", "+");
				}
				if (!string.IsNullOrEmpty(text))
				{
					this.UniqueIdString = text;
					spsharedObjectType = SPSharedObjectType.File;
				}
				else
				{
					if (string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(23696517U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Invalid URL format - missing unique id");
						return SPSharingLinkHandler.ErrorReason.NoUniqueID;
					}
					this.UniqueIdString = text2;
					spsharedObjectType = SPSharedObjectType.Folder;
				}
				try
				{
					Regex regex = new Regex("[0-9\\-]+T[0-9\\.\\:]+Z", RegexOptions.IgnoreCase);
					if (string.IsNullOrEmpty(text4))
					{
						this.ExpirationTime = DateTime.MaxValue;
					}
					else if (regex.IsMatch(text4))
					{
						this.ExpirationTime = DateTime.Parse(text4, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
					}
					else
					{
						this.ExpirationTime = DateTime.Parse(text4);
						this.ExpirationTime = DateTime.SpecifyKind(this.ExpirationTime, DateTimeKind.Utc);
					}
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(23696518U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to parse the Expiration parameter. Exception: '{0}'.", new object[] { ex });
					return SPSharingLinkHandler.ErrorReason.ExpirationParseError;
				}
				if (string.IsNullOrEmpty(text6))
				{
					this.TokenSchemaRevision = 0;
				}
				else
				{
					int num = 0;
					if (!int.TryParse(text6, out num))
					{
						ULS.SendTraceTag(23696519U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to parse the TokenSchemaRevision parameter.");
						return SPSharingLinkHandler.ErrorReason.SchemaRevisionParseError;
					}
					this.TokenSchemaRevision = num;
				}
				if (string.IsNullOrEmpty(text5))
				{
					this.IsPreAuthUrl = false;
				}
				else
				{
					try
					{
						this.IsPreAuthUrl = bool.Parse(text5);
					}
					catch (FormatException ex2)
					{
						ULS.SendTraceTag(23696520U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to parse the isPreAuthUrl parameter. Exception: '{0}'.", new object[] { ex2 });
						return SPSharingLinkHandler.ErrorReason.PreauthParseError;
					}
				}
				string text8 = this.UniqueIdString;
				int num2 = text8.IndexOf('_');
				if (num2 != -1)
				{
					try
					{
						int num3 = int.Parse(text8.Substring(0, num2), CultureInfo.InvariantCulture);
						if (num3 < 0 || num3 >= 3)
						{
							ULS.SendTraceTag(23696521U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinkParsedParameters.Initialize: Link is not valid format.");
							throw new FormatException();
						}
						this.SharingType = (SPShareByLinkHelper.SharingType)num3;
						this.IsFormsEnabledLink = this.SharingType == SPShareByLinkHelper.SharingType.Forms;
					}
					catch (FormatException ex3)
					{
						ULS.SendTraceTag(23696522U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to find a valid type in unique id. Exception: '{0}'.", new object[] { ex3 });
						return SPSharingLinkHandler.ErrorReason.NoValidTypeInUniqueID;
					}
					if (text8.Length > num2 + 1)
					{
						text8 = text8.Substring(num2 + 1);
					}
				}
				else
				{
					this.SharingType = SPShareByLinkHelper.SharingType.Default;
				}
				if (text8.Length < 33)
				{
					ULS.SendTraceTag(23696523U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unexpectedly small size of unique id string");
					return SPSharingLinkHandler.ErrorReason.UniqueIDTooSmall;
				}
				if (text8.StartsWith("0", StringComparison.OrdinalIgnoreCase))
				{
					this.IsReadWrite = false;
				}
				else
				{
					if (!text8.StartsWith("1", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(23696524U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to read the read-write bit");
						return SPSharingLinkHandler.ErrorReason.NoReadWriteBit;
					}
					this.IsReadWrite = true;
				}
				try
				{
					guid = Guid.Parse(text8.Substring(1));
				}
				catch (FormatException ex4)
				{
					ULS.SendTraceTag(23696525U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to find a valid guid in unique id. Exception: '{0}'.", new object[] { ex4 });
					return SPSharingLinkHandler.ErrorReason.NoValidGUID;
				}
				this.SharedObject = new SPSharingLinkObjectParam(spsharedObjectType, guid);
				goto IL_047E;
			}
			this.IsShareTokenEnabledLink = true;
			if (!SPShareTokenConverter.GetValuesFromShareToken(text7, out spsharedObjectType, out guid, out this.m_authKey))
			{
				ULS.SendTraceTag(23696515U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkParsedParameters.Initialize: Not a ShareByLink request - share token is invalid");
				return SPSharingLinkHandler.ErrorReason.InvalidShareToken;
			}
			this.SharedObject = new SPSharingLinkObjectParam(spsharedObjectType, guid);
			IL_047E:
			this.LinkTarget = this.SharedObject;
			if (SPShareByLinkHelper.SharingLinkSupportsDeepLinkFlightEnabled())
			{
				string text9 = parsedQueryString["tdid"];
				string text10 = parsedQueryString["tfid"];
				SPSharedObjectType spsharedObjectType2 = SPSharedObjectType.Unknown;
				string text11 = null;
				if (!string.IsNullOrWhiteSpace(text9))
				{
					spsharedObjectType2 = SPSharedObjectType.File;
					text11 = text9;
				}
				else if (!string.IsNullOrWhiteSpace(text10))
				{
					spsharedObjectType2 = SPSharedObjectType.Folder;
					text11 = text10;
				}
				if (text11 != null)
				{
					Guid guid2;
					if (SPUtility.TryGetGuidFromShortOrFull(text11, out guid2))
					{
						this.LinkTarget = new SPSharingLinkObjectParam(spsharedObjectType2, guid2);
						ULS.SendTraceTag(35673474U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkParsedParameters.Initialize: Url has link target, {0} ID: ({0})", new object[]
						{
							spsharedObjectType2.ToString(),
							guid2
						});
					}
					else
					{
						ULS.SendTraceTag(35673475U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Invalid value in target parameter [{0}={1}].", new object[]
						{
							(spsharedObjectType2 == SPSharedObjectType.File) ? "tdid" : "tfid",
							text11
						});
					}
				}
			}
			this.IsShareByLinkRequest = true;
			return SPSharingLinkHandler.ErrorReason.Success;
		}

		// Token: 0x0400CBBB RID: 52155
		private string m_authKey;
	}
}

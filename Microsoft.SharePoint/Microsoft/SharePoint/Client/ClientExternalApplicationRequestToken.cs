using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Client
{
	// Token: 0x0200103A RID: 4154
	internal class ClientExternalApplicationRequestToken
	{
		// Token: 0x0600A875 RID: 43125 RVA: 0x004425B0 File Offset: 0x004407B0
		internal ClientExternalApplicationRequestToken(int tokenVersion, Guid siteId, int userId, Guid appId, string appPrincipal, DateTime dateTime, byte[] clientHash, byte[] serverHash)
		{
			this.m_tokenVersion = tokenVersion;
			this.m_siteId = siteId;
			this.m_userId = userId;
			this.m_appId = appId;
			this.m_appPrincipal = appPrincipal;
			this.m_dateTime = dateTime;
			this.m_clientHash = clientHash;
			this.m_serverHash = serverHash;
		}

		// Token: 0x0600A876 RID: 43126 RVA: 0x00442600 File Offset: 0x00440800
		public override string ToString()
		{
			return this.TokenString;
		}

		// Token: 0x17003320 RID: 13088
		// (get) Token: 0x0600A877 RID: 43127 RVA: 0x00442608 File Offset: 0x00440808
		public int Version
		{
			get
			{
				return this.m_tokenVersion;
			}
		}

		// Token: 0x17003321 RID: 13089
		// (get) Token: 0x0600A878 RID: 43128 RVA: 0x00442610 File Offset: 0x00440810
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
		}

		// Token: 0x17003322 RID: 13090
		// (get) Token: 0x0600A879 RID: 43129 RVA: 0x00442618 File Offset: 0x00440818
		public int UserId
		{
			get
			{
				return this.m_userId;
			}
		}

		// Token: 0x17003323 RID: 13091
		// (get) Token: 0x0600A87A RID: 43130 RVA: 0x00442620 File Offset: 0x00440820
		public Guid ApplicationId
		{
			get
			{
				return this.m_appId;
			}
		}

		// Token: 0x17003324 RID: 13092
		// (get) Token: 0x0600A87B RID: 43131 RVA: 0x00442628 File Offset: 0x00440828
		public string ApplicationPrincipalLogOnName
		{
			get
			{
				return this.m_appPrincipal;
			}
		}

		// Token: 0x17003325 RID: 13093
		// (get) Token: 0x0600A87C RID: 43132 RVA: 0x00442630 File Offset: 0x00440830
		public DateTime DateTime
		{
			get
			{
				return this.m_dateTime;
			}
		}

		// Token: 0x17003326 RID: 13094
		// (get) Token: 0x0600A87D RID: 43133 RVA: 0x00442638 File Offset: 0x00440838
		// (set) Token: 0x0600A87E RID: 43134 RVA: 0x00442640 File Offset: 0x00440840
		public byte[] ClientHash
		{
			get
			{
				return this.m_clientHash;
			}
			internal set
			{
				this.m_clientHash = value;
				this.m_tokenString = null;
			}
		}

		// Token: 0x17003327 RID: 13095
		// (get) Token: 0x0600A87F RID: 43135 RVA: 0x00442650 File Offset: 0x00440850
		// (set) Token: 0x0600A880 RID: 43136 RVA: 0x00442658 File Offset: 0x00440858
		public byte[] ServerHash
		{
			get
			{
				return this.m_serverHash;
			}
			internal set
			{
				this.m_serverHash = value;
				this.m_tokenString = null;
			}
		}

		// Token: 0x0600A881 RID: 43137 RVA: 0x00442668 File Offset: 0x00440868
		public static ClientExternalApplicationRequestToken TryParse(string str)
		{
			ClientExternalApplicationRequestToken clientExternalApplicationRequestToken = null;
			try
			{
				clientExternalApplicationRequestToken = ClientExternalApplicationRequestToken.TryParsePrivate(str);
			}
			catch (Exception)
			{
			}
			return clientExternalApplicationRequestToken;
		}

		// Token: 0x17003328 RID: 13096
		// (get) Token: 0x0600A882 RID: 43138 RVA: 0x00442694 File Offset: 0x00440894
		public string TokenPrefix
		{
			get
			{
				if (this.m_tokenPrefix == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0};{1};{2};{3};{4};{5}", new object[]
					{
						this.m_tokenVersion.ToString(CultureInfo.InvariantCulture),
						this.m_siteId.ToString("D"),
						this.m_userId.ToString(CultureInfo.InvariantCulture),
						this.m_appId.ToString("D"),
						this.m_appPrincipal,
						this.m_dateTime.ToString(CultureInfo.InvariantCulture)
					});
					this.m_tokenPrefix = stringBuilder.ToString();
				}
				return this.m_tokenPrefix;
			}
		}

		// Token: 0x17003329 RID: 13097
		// (get) Token: 0x0600A883 RID: 43139 RVA: 0x00442748 File Offset: 0x00440948
		private string TokenString
		{
			get
			{
				if (this.m_tokenString == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0};{1};{2};{3};{4};{5};{6};{7}", new object[]
					{
						this.m_tokenVersion.ToString(CultureInfo.InvariantCulture),
						this.m_siteId.ToString("D"),
						this.m_userId.ToString(CultureInfo.InvariantCulture),
						this.m_appId.ToString("D"),
						this.m_appPrincipal,
						this.m_dateTime.ToString(CultureInfo.InvariantCulture),
						(this.ClientHash == null) ? string.Empty : Convert.ToBase64String(this.ClientHash),
						(this.ServerHash == null) ? string.Empty : Convert.ToBase64String(this.ServerHash)
					});
					this.m_tokenString = stringBuilder.ToString();
				}
				return this.m_tokenString;
			}
		}

		// Token: 0x0600A884 RID: 43140 RVA: 0x00442834 File Offset: 0x00440A34
		private static ClientExternalApplicationRequestToken TryParsePrivate(string str)
		{
			ClientExternalApplicationRequestToken clientExternalApplicationRequestToken = null;
			if (string.IsNullOrEmpty(str))
			{
				return null;
			}
			string[] array = str.Split(new char[] { ';' });
			if (array.Length < 2)
			{
				return null;
			}
			int num;
			if (!int.TryParse(array[0], out num))
			{
				return null;
			}
			if (num == 1)
			{
				return ClientExternalApplicationRequestToken.TryParseToken1(array);
			}
			return clientExternalApplicationRequestToken;
		}

		// Token: 0x0600A885 RID: 43141 RVA: 0x00442884 File Offset: 0x00440A84
		private static ClientExternalApplicationRequestToken TryParseToken1(string[] parts)
		{
			if (parts.Length != 8)
			{
				return null;
			}
			int num = 1;
			Guid guid;
			if (!ClientExternalApplicationRequestToken.TryParseGuid(parts[num++], out guid))
			{
				return null;
			}
			int num2;
			if (!int.TryParse(parts[num++], out num2))
			{
				return null;
			}
			Guid guid2;
			if (!ClientExternalApplicationRequestToken.TryParseGuid(parts[num++], out guid2))
			{
				return null;
			}
			string text = parts[num++];
			DateTime dateTime;
			if (!DateTime.TryParse(parts[num++], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out dateTime))
			{
				return null;
			}
			byte[] array = Convert.FromBase64String(parts[num++]);
			byte[] array2 = Convert.FromBase64String(parts[num++]);
			return new ClientExternalApplicationRequestToken(1, guid, num2, guid2, text, dateTime, array, array2);
		}

		// Token: 0x0600A886 RID: 43142 RVA: 0x00442920 File Offset: 0x00440B20
		private static bool TryParseGuid(string str, out Guid guid)
		{
			guid = Guid.Empty;
			if (string.IsNullOrEmpty(str))
			{
				return false;
			}
			try
			{
				guid = new Guid(str);
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x040060CC RID: 24780
		internal const int TokenVersion1 = 1;

		// Token: 0x040060CD RID: 24781
		private const int TotalParts1 = 8;

		// Token: 0x040060CE RID: 24782
		private const char TokenPartSeparator = ';';

		// Token: 0x040060CF RID: 24783
		private int m_tokenVersion;

		// Token: 0x040060D0 RID: 24784
		private Guid m_siteId;

		// Token: 0x040060D1 RID: 24785
		private int m_userId;

		// Token: 0x040060D2 RID: 24786
		private Guid m_appId;

		// Token: 0x040060D3 RID: 24787
		private string m_appPrincipal;

		// Token: 0x040060D4 RID: 24788
		private DateTime m_dateTime;

		// Token: 0x040060D5 RID: 24789
		private byte[] m_clientHash;

		// Token: 0x040060D6 RID: 24790
		private byte[] m_serverHash;

		// Token: 0x040060D7 RID: 24791
		private string m_tokenString;

		// Token: 0x040060D8 RID: 24792
		private string m_tokenPrefix;
	}
}

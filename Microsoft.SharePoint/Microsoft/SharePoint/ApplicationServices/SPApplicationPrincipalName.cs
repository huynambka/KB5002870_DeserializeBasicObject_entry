using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FF9 RID: 4089
	internal sealed class SPApplicationPrincipalName
	{
		// Token: 0x17003271 RID: 12913
		// (get) Token: 0x0600A5EF RID: 42479 RVA: 0x00437BC2 File Offset: 0x00435DC2
		public static string SharePointApplicationName
		{
			get
			{
				if (SPSecurityTokenServiceManager.LocalOrThrow.PidEnabled)
				{
					return "00000003-0000-0ff1-ce00-000000000000";
				}
				return "microsoft.sharepoint";
			}
		}

		// Token: 0x0600A5F0 RID: 42480 RVA: 0x00437BDC File Offset: 0x00435DDC
		internal SPApplicationPrincipalName(string applicationName, Uri realm)
		{
			if (applicationName == null)
			{
				throw new ArgumentNullException("applicationName");
			}
			if (string.IsNullOrWhiteSpace(applicationName))
			{
				throw new ArgumentException(null, "applicationName");
			}
			if (null != realm && realm.IsAbsoluteUri)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "UriNotExpectedKind", new object[]
				{
					UriKind.Absolute,
					UriKind.Relative
				}), "realm");
			}
			this.ApplicationName = applicationName;
			this.Realm = realm;
		}

		// Token: 0x17003272 RID: 12914
		// (get) Token: 0x0600A5F1 RID: 42481 RVA: 0x00437C64 File Offset: 0x00435E64
		// (set) Token: 0x0600A5F2 RID: 42482 RVA: 0x00437C6C File Offset: 0x00435E6C
		internal string ApplicationName
		{
			get
			{
				return this.m_ApplicationName;
			}
			private set
			{
				this.m_ApplicationName = value;
			}
		}

		// Token: 0x17003273 RID: 12915
		// (get) Token: 0x0600A5F3 RID: 42483 RVA: 0x00437C75 File Offset: 0x00435E75
		// (set) Token: 0x0600A5F4 RID: 42484 RVA: 0x00437C7D File Offset: 0x00435E7D
		internal Uri Realm
		{
			get
			{
				return this.m_Realm;
			}
			private set
			{
				this.m_Realm = value;
				if (null == this.m_Realm)
				{
					this.HasRealm = false;
					return;
				}
				this.HasRealm = true;
			}
		}

		// Token: 0x17003274 RID: 12916
		// (get) Token: 0x0600A5F5 RID: 42485 RVA: 0x00437CA3 File Offset: 0x00435EA3
		// (set) Token: 0x0600A5F6 RID: 42486 RVA: 0x00437CAB File Offset: 0x00435EAB
		internal bool HasRealm
		{
			get
			{
				return this.m_HasRealm;
			}
			private set
			{
				this.m_HasRealm = value;
			}
		}

		// Token: 0x17003275 RID: 12917
		// (get) Token: 0x0600A5F7 RID: 42487 RVA: 0x00437CB4 File Offset: 0x00435EB4
		internal string ApplicationPrincipalName
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.ApplicationName);
				if (this.HasRealm)
				{
					stringBuilder.AppendFormat("@{0}", this.Realm);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17003276 RID: 12918
		// (get) Token: 0x0600A5F8 RID: 42488 RVA: 0x00437CF4 File Offset: 0x00435EF4
		internal static SPApplicationPrincipalName Current
		{
			get
			{
				string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
				if (string.IsNullOrWhiteSpace(text))
				{
					return new SPApplicationPrincipalName(SPApplicationPrincipalName.SharePointApplicationName, null);
				}
				return new SPApplicationPrincipalName(SPApplicationPrincipalName.SharePointApplicationName, new Uri(text, UriKind.Relative));
			}
		}

		// Token: 0x0600A5F9 RID: 42489 RVA: 0x00437D34 File Offset: 0x00435F34
		internal static bool TryParse(Uri uri, out SPApplicationPrincipalName applicationPricipalName)
		{
			if (null == uri)
			{
				throw new ArgumentNullException("uri");
			}
			if (string.IsNullOrWhiteSpace(uri.OriginalString))
			{
				throw new ArgumentException(null, "uri");
			}
			applicationPricipalName = null;
			if (uri.IsAbsoluteUri)
			{
				return false;
			}
			string originalString = uri.OriginalString;
			string[] array = originalString.Split(new char[] { '@' }, StringSplitOptions.RemoveEmptyEntries);
			Uri uri2 = null;
			if (array.Length > 2)
			{
				ULS.SendTraceTag(832263U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPApplicationPrincipalName: TryParse() failed! Found more than 1 '@' in uri.");
				return false;
			}
			string text;
			if (array.Length == 2)
			{
				if (!Uri.IsWellFormedUriString(array[1], UriKind.Relative))
				{
					ULS.SendTraceTag(832264U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPApplicationPrincipalName: Realm portion of the uri isn't a well formed uri.");
					return false;
				}
				text = array[0];
				uri2 = new Uri(array[1], UriKind.Relative);
			}
			else
			{
				text = array[0];
			}
			applicationPricipalName = new SPApplicationPrincipalName(text, uri2);
			return true;
		}

		// Token: 0x0600A5FA RID: 42490 RVA: 0x00437E08 File Offset: 0x00436008
		internal static SPApplicationPrincipalName Parse(string applicationId)
		{
			if (applicationId == null)
			{
				throw new ArgumentNullException("applicationId");
			}
			if (string.IsNullOrWhiteSpace(applicationId))
			{
				throw new ArgumentException(null, "applicationId");
			}
			SPApplicationPrincipalName spapplicationPrincipalName;
			if (!SPApplicationPrincipalName.TryParse(new Uri(applicationId, UriKind.Relative), out spapplicationPrincipalName))
			{
				ULS.SendTraceTag(832265U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPApplicationPrincipalName: Failed to parse ApplicationId, ApplicationId='{0}'", new object[] { applicationId });
				throw new ArgumentException(null, "applicationId");
			}
			return spapplicationPrincipalName;
		}

		// Token: 0x04005FC5 RID: 24517
		private Uri m_Realm;

		// Token: 0x04005FC6 RID: 24518
		private string m_ApplicationName;

		// Token: 0x04005FC7 RID: 24519
		private bool m_HasRealm;
	}
}

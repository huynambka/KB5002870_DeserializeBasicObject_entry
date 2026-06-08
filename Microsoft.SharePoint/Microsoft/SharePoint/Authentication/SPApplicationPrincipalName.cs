using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x0200102C RID: 4140
	internal sealed class SPApplicationPrincipalName
	{
		// Token: 0x0600A73C RID: 42812 RVA: 0x0043BD49 File Offset: 0x00439F49
		internal static SPApplicationPrincipalName CreateFromComponents(string applicationIdentifier, string endpointHostname, string realm)
		{
			return new SPApplicationPrincipalName(applicationIdentifier, endpointHostname, realm);
		}

		// Token: 0x0600A73D RID: 42813 RVA: 0x0043BD54 File Offset: 0x00439F54
		internal static SPApplicationPrincipalName CreateFromString(SPApplicationPrincipalNameType applicationPrincipalNameType, string applicationPrincipalName)
		{
			if (string.IsNullOrEmpty(applicationPrincipalName))
			{
				throw new ArgumentNullException("applicationPrincipalName");
			}
			SPApplicationPrincipalName spapplicationPrincipalName;
			switch (applicationPrincipalNameType)
			{
			case SPApplicationPrincipalNameType.ApplicationHost:
			{
				Uri uri = null;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIgnoreUriSPN) && Uri.TryCreate(applicationPrincipalName, UriKind.Absolute, out uri))
				{
					ULS.SendTraceTag(6944911U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Application principal name '{0}' is an Uri and is not a valid ApplicationHost.", new object[] { applicationPrincipalName });
					throw new NotSupportedException();
				}
				string[] array = applicationPrincipalName.Split(new char[] { '/' }, 2);
				if (2 != array.Length)
				{
					throw new NotSupportedException();
				}
				spapplicationPrincipalName = new SPApplicationPrincipalName(array[0], array[1], null);
				break;
			}
			case SPApplicationPrincipalNameType.ApplicationRealm:
			{
				string[] array2 = applicationPrincipalName.Split(new char[] { '@' }, 2);
				if (2 != array2.Length)
				{
					throw new NotSupportedException();
				}
				spapplicationPrincipalName = new SPApplicationPrincipalName(array2[0], null, array2[1]);
				break;
			}
			case SPApplicationPrincipalNameType.ApplicationHostRealm:
			{
				string[] array3 = applicationPrincipalName.Split(new char[] { '/', '@' }, 3);
				if (3 != array3.Length)
				{
					throw new NotSupportedException();
				}
				spapplicationPrincipalName = new SPApplicationPrincipalName(array3[0], array3[1], array3[2]);
				break;
			}
			default:
				throw new NotSupportedException();
			}
			return spapplicationPrincipalName;
		}

		// Token: 0x0600A73E RID: 42814 RVA: 0x0043BE82 File Offset: 0x0043A082
		private SPApplicationPrincipalName(string applicationIdentifier, string endpointHostname, string realm)
		{
			if (string.IsNullOrEmpty(applicationIdentifier))
			{
				throw new ArgumentNullException("applicationIdentifier");
			}
			this.m_ApplicationIdentifier = applicationIdentifier;
			this.m_EndpointHostname = endpointHostname;
			this.m_Realm = realm;
		}

		// Token: 0x170032D6 RID: 13014
		// (get) Token: 0x0600A73F RID: 42815 RVA: 0x0043BEB2 File Offset: 0x0043A0B2
		internal string ApplicationIdentifier
		{
			get
			{
				return this.m_ApplicationIdentifier;
			}
		}

		// Token: 0x170032D7 RID: 13015
		// (get) Token: 0x0600A740 RID: 42816 RVA: 0x0043BEBA File Offset: 0x0043A0BA
		internal string EndpointHostname
		{
			get
			{
				return this.m_EndpointHostname;
			}
		}

		// Token: 0x170032D8 RID: 13016
		// (get) Token: 0x0600A741 RID: 42817 RVA: 0x0043BEC2 File Offset: 0x0043A0C2
		internal string Realm
		{
			get
			{
				return this.m_Realm;
			}
		}

		// Token: 0x0600A742 RID: 42818 RVA: 0x0043BECC File Offset: 0x0043A0CC
		internal string ToString(SPApplicationPrincipalNameType applicationPrincipalNameType)
		{
			string text;
			switch (applicationPrincipalNameType)
			{
			case SPApplicationPrincipalNameType.ApplicationHost:
				if (string.IsNullOrEmpty(this.m_ApplicationIdentifier) || string.IsNullOrEmpty(this.m_EndpointHostname))
				{
					throw new NotSupportedException();
				}
				text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[] { this.m_ApplicationIdentifier, this.m_EndpointHostname });
				break;
			case SPApplicationPrincipalNameType.ApplicationRealm:
				if (string.IsNullOrEmpty(this.m_ApplicationIdentifier) || string.IsNullOrEmpty(this.m_Realm))
				{
					throw new NotSupportedException();
				}
				text = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[] { this.m_ApplicationIdentifier, this.m_Realm });
				break;
			case SPApplicationPrincipalNameType.ApplicationHostRealm:
				if (string.IsNullOrEmpty(this.m_ApplicationIdentifier) || string.IsNullOrEmpty(this.m_EndpointHostname) || string.IsNullOrEmpty(this.m_Realm))
				{
					throw new NotSupportedException();
				}
				text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}@{2}", new object[] { this.m_ApplicationIdentifier, this.m_EndpointHostname, this.m_Realm });
				break;
			default:
				throw new NotSupportedException();
			}
			return text;
		}

		// Token: 0x040060AB RID: 24747
		private string m_ApplicationIdentifier;

		// Token: 0x040060AC RID: 24748
		private string m_EndpointHostname;

		// Token: 0x040060AD RID: 24749
		private string m_Realm;
	}
}

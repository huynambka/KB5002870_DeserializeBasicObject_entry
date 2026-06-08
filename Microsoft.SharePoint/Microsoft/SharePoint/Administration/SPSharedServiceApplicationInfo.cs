using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B7D RID: 2941
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSharedServiceApplicationInfo
	{
		// Token: 0x17002459 RID: 9305
		// (get) Token: 0x06007D05 RID: 32005 RVA: 0x0039468B File Offset: 0x0039288B
		// (set) Token: 0x06007D06 RID: 32006 RVA: 0x00394693 File Offset: 0x00392893
		[DataMember]
		public Guid ApplicationClassId
		{
			get
			{
				return this.m_ApplicationClassId;
			}
			set
			{
				this.m_ApplicationClassId = value;
			}
		}

		// Token: 0x1700245A RID: 9306
		// (get) Token: 0x06007D07 RID: 32007 RVA: 0x0039469C File Offset: 0x0039289C
		// (set) Token: 0x06007D08 RID: 32008 RVA: 0x003946A4 File Offset: 0x003928A4
		[DataMember]
		public Version ApplicationVersion
		{
			get
			{
				return this.m_ApplicationVersion;
			}
			set
			{
				this.m_ApplicationVersion = value;
			}
		}

		// Token: 0x1700245B RID: 9307
		// (get) Token: 0x06007D09 RID: 32009 RVA: 0x003946AD File Offset: 0x003928AD
		// (set) Token: 0x06007D0A RID: 32010 RVA: 0x003946B5 File Offset: 0x003928B5
		[DataMember]
		public Uri Uri
		{
			get
			{
				return this.m_Uri;
			}
			set
			{
				this.m_Uri = value;
			}
		}

		// Token: 0x1700245C RID: 9308
		// (get) Token: 0x06007D0B RID: 32011 RVA: 0x003946BE File Offset: 0x003928BE
		// (set) Token: 0x06007D0C RID: 32012 RVA: 0x003946C6 File Offset: 0x003928C6
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
			set
			{
				this.m_DisplayName = value;
			}
		}

		// Token: 0x1700245D RID: 9309
		// (get) Token: 0x06007D0D RID: 32013 RVA: 0x003946CF File Offset: 0x003928CF
		// (set) Token: 0x06007D0E RID: 32014 RVA: 0x003946D7 File Offset: 0x003928D7
		[DataMember]
		public string Comments
		{
			get
			{
				return this.m_Comments;
			}
			set
			{
				this.m_Comments = value;
			}
		}

		// Token: 0x1700245E RID: 9310
		// (get) Token: 0x06007D0F RID: 32015 RVA: 0x003946E0 File Offset: 0x003928E0
		// (set) Token: 0x06007D10 RID: 32016 RVA: 0x003946E8 File Offset: 0x003928E8
		[DataMember]
		public Uri TermsOfServiceUri
		{
			get
			{
				return this.m_TermsOfServiceUri;
			}
			set
			{
				this.m_TermsOfServiceUri = value;
			}
		}

		// Token: 0x06007D11 RID: 32017 RVA: 0x003946F4 File Offset: 0x003928F4
		public SPSharedServiceApplicationInfo(ISharedServiceApplication sharedApplication)
		{
			if (sharedApplication == null)
			{
				throw new ArgumentNullException("sharedApplication");
			}
			this.m_Uri = sharedApplication.Uri;
			this.m_DisplayName = sharedApplication.DisplayName;
			this.m_Comments = sharedApplication.Comments;
			this.m_TermsOfServiceUri = sharedApplication.TermsOfServiceUri;
			this.m_ApplicationClassId = sharedApplication.ApplicationClassId;
			this.m_ApplicationVersion = sharedApplication.ApplicationVersion;
		}

		// Token: 0x06007D12 RID: 32018 RVA: 0x00394760 File Offset: 0x00392960
		internal List<Type> GetSupportingProxyTypes(IServiceProxyAdministration proxy)
		{
			if (proxy == null)
			{
				throw new ArgumentNullException("proxy");
			}
			List<Type> list = new List<Type>();
			object[] customAttributes = proxy.GetType().GetCustomAttributes(typeof(SupportedServiceApplicationAttribute), false);
			foreach (SupportedServiceApplicationAttribute supportedServiceApplicationAttribute in customAttributes)
			{
				if (this.ApplicationClassId == supportedServiceApplicationAttribute.ClassId && this.ApplicationVersion >= supportedServiceApplicationAttribute.MinimumVersion)
				{
					Type[] proxyTypes = proxy.GetProxyTypes();
					foreach (Type type in proxyTypes)
					{
						list.Add(type);
					}
					break;
				}
			}
			return list;
		}

		// Token: 0x04004658 RID: 18008
		private Guid m_ApplicationClassId;

		// Token: 0x04004659 RID: 18009
		private Version m_ApplicationVersion;

		// Token: 0x0400465A RID: 18010
		private Uri m_Uri;

		// Token: 0x0400465B RID: 18011
		private string m_DisplayName;

		// Token: 0x0400465C RID: 18012
		private string m_Comments;

		// Token: 0x0400465D RID: 18013
		private Uri m_TermsOfServiceUri;
	}
}

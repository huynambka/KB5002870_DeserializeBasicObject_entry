using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200201A RID: 8218
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPClaimsCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
	{
		// Token: 0x17006157 RID: 24919
		// (get) Token: 0x06014413 RID: 82963 RVA: 0x007D53C4 File Offset: 0x007D35C4
		public string Name
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPClaimsCounterName", new object[0]);
			}
		}

		// Token: 0x17006158 RID: 24920
		// (get) Token: 0x06014414 RID: 82964 RVA: 0x007D53DB File Offset: 0x007D35DB
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPClaimsCounterDescription", new object[0]);
			}
		}

		// Token: 0x17006159 RID: 24921
		// (get) Token: 0x06014415 RID: 82965 RVA: 0x007D53F2 File Offset: 0x007D35F2
		public object Value
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700615A RID: 24922
		// (get) Token: 0x06014416 RID: 82966 RVA: 0x007D53FA File Offset: 0x007D35FA
		public string ValueFieldName
		{
			get
			{
				return "ClaimCount";
			}
		}

		// Token: 0x1700615B RID: 24923
		// (get) Token: 0x06014417 RID: 82967 RVA: 0x007D5401 File Offset: 0x007D3601
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014418 RID: 82968 RVA: 0x007D5404 File Offset: 0x007D3604
		public string RenderValueForWeb()
		{
			return string.Empty;
		}

		// Token: 0x1700615C RID: 24924
		// (get) Token: 0x06014419 RID: 82969 RVA: 0x007D540C File Offset: 0x007D360C
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>("ClaimsAuthenticationTime", this.m_ClaimsAuthenticationTime),
					new KeyValuePair<string, object>("ClaimsAuthenticationTimeType", this.m_ClaimsAuthenticationTimeType)
				};
			}
		}

		// Token: 0x1700615D RID: 24925
		// (get) Token: 0x0601441A RID: 82970 RVA: 0x007D5456 File Offset: 0x007D3656
		public string Namespace
		{
			get
			{
				return "Claims";
			}
		}

		// Token: 0x0601441B RID: 82971 RVA: 0x007D545D File Offset: 0x007D365D
		public void Dispose()
		{
		}

		// Token: 0x1700615E RID: 24926
		// (get) Token: 0x0601441C RID: 82972 RVA: 0x007D545F File Offset: 0x007D365F
		// (set) Token: 0x0601441D RID: 82973 RVA: 0x007D5467 File Offset: 0x007D3667
		public long ClaimsAuthenticationTime
		{
			get
			{
				return this.m_ClaimsAuthenticationTime;
			}
			set
			{
				this.m_ClaimsAuthenticationTime = value;
			}
		}

		// Token: 0x1700615F RID: 24927
		// (get) Token: 0x0601441E RID: 82974 RVA: 0x007D5470 File Offset: 0x007D3670
		// (set) Token: 0x0601441F RID: 82975 RVA: 0x007D5478 File Offset: 0x007D3678
		public SPClaimsAuthenticationTimeCategory ClaimsAuthenticationTimeType
		{
			get
			{
				return this.m_ClaimsAuthenticationTimeType;
			}
			set
			{
				this.m_ClaimsAuthenticationTimeType = value;
			}
		}

		// Token: 0x17006160 RID: 24928
		// (get) Token: 0x06014420 RID: 82976 RVA: 0x007D5484 File Offset: 0x007D3684
		public string ClaimsAuthenticationTimeTypeString
		{
			get
			{
				string text = string.Empty;
				switch (this.m_ClaimsAuthenticationTimeType)
				{
				case SPClaimsAuthenticationTimeCategory.CacheMemoryMiss:
					text = "CacheMissMemroy";
					break;
				case SPClaimsAuthenticationTimeCategory.CacheMemoryHit:
					text = "CacheHitMemory";
					break;
				case SPClaimsAuthenticationTimeCategory.CacheMemoryHitWithTimeOut:
					text = "CacheHitWithTimeOutMemory";
					break;
				case SPClaimsAuthenticationTimeCategory.CacheVelocityMiss:
					text = "CacheMissVelocity";
					break;
				case SPClaimsAuthenticationTimeCategory.CacheVelocityHit:
					text = "CacheHitVelocity";
					break;
				case SPClaimsAuthenticationTimeCategory.CacheVelocityHitWithTimeOut:
					text = "CacheHitWithTimeVelocity";
					break;
				case SPClaimsAuthenticationTimeCategory.ClaimsIdentityNotSet:
					text = "ClaimsIdentityNotSet";
					break;
				default:
					ULS.SendTraceTag(2160789U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Not sign in operation.");
					break;
				}
				return text;
			}
		}

		// Token: 0x0400D413 RID: 54291
		private long m_ClaimsAuthenticationTime;

		// Token: 0x0400D414 RID: 54292
		private SPClaimsAuthenticationTimeCategory m_ClaimsAuthenticationTimeType;
	}
}

using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001604 RID: 5636
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPReusableAcl
	{
		// Token: 0x0600E584 RID: 58756 RVA: 0x005A4544 File Offset: 0x005A2744
		private SPReusableAcl()
		{
		}

		// Token: 0x0600E585 RID: 58757 RVA: 0x005A454C File Offset: 0x005A274C
		internal SPReusableAcl(SPRequest request, string webUrl, Guid scopeId, bool requirePermissionCheck)
		{
			request.GetAclForScope(webUrl, scopeId, requirePermissionCheck, out this.m_oAcl, out this.m_lAnonymousMask);
		}

		// Token: 0x0600E586 RID: 58758 RVA: 0x005A456A File Offset: 0x005A276A
		internal SPReusableAcl(SPWeb web, bool requirePermissionCheck)
		{
			web.Request.GetAclForCurrentWeb(web.DefaultUrl, requirePermissionCheck, out this.m_oAcl, out this.m_lAnonymousMask);
		}

		// Token: 0x0600E587 RID: 58759 RVA: 0x005A4590 File Offset: 0x005A2790
		internal SPReusableAcl(ulong lAnonymousMask, object oAcl)
		{
			this.m_oAcl = oAcl;
			this.m_lAnonymousMask = lAnonymousMask;
		}

		// Token: 0x0600E588 RID: 58760 RVA: 0x005A45A6 File Offset: 0x005A27A6
		internal SPBasePermissions GetEffectiveRightsForCurrentUser(SPRequest request, string webUrl)
		{
			return (SPBasePermissions)request.GetEffectiveRightsForCurrentUser(webUrl, this.m_oAcl, this.m_lAnonymousMask);
		}

		// Token: 0x17004614 RID: 17940
		// (get) Token: 0x0600E589 RID: 58761 RVA: 0x005A45BB File Offset: 0x005A27BB
		internal byte[] Buffer
		{
			get
			{
				return (byte[])this.m_oAcl;
			}
		}

		// Token: 0x17004615 RID: 17941
		// (get) Token: 0x0600E58A RID: 58762 RVA: 0x005A45C8 File Offset: 0x005A27C8
		internal ulong AnonymousMask
		{
			get
			{
				return this.m_lAnonymousMask;
			}
		}

		// Token: 0x0600E58B RID: 58763 RVA: 0x005A45D0 File Offset: 0x005A27D0
		internal static Dictionary<Guid, SPReusableAcl> GetAllReusableAclsForSite(SPSite site, int maxAclsToReturn)
		{
			Dictionary<Guid, SPReusableAcl> dictionary = new Dictionary<Guid, SPReusableAcl>();
			object[,] array;
			try
			{
				array = site.Request.GetAllAclsForCurrentSite(site.DefaultPageUrl, maxAclsToReturn) as object[,];
			}
			catch (ArgumentException ex)
			{
				throw new SPException(SPResource.GetString("MaxAclExceeded", new object[] { maxAclsToReturn }), ex);
			}
			int num = array.Length / (array.Rank + 1);
			int num2 = 0;
			while (num2 < num && array[0, num2] != null)
			{
				Guid guid = new Guid(array[0, num2] as byte[]);
				object obj = array[1, num2];
				ulong num3 = (ulong)((long)array[2, num2]);
				dictionary.Add(guid, new SPReusableAcl(num3, obj));
				num2++;
			}
			return dictionary;
		}

		// Token: 0x04009082 RID: 36994
		private object m_oAcl;

		// Token: 0x04009083 RID: 36995
		private ulong m_lAnonymousMask;
	}
}

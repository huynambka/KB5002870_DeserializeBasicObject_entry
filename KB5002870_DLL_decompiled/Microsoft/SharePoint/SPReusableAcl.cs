using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPReusableAcl
{
	private object m_oAcl;

	private ulong m_lAnonymousMask;

	internal byte[] Buffer => (byte[])m_oAcl;

	internal ulong AnonymousMask => m_lAnonymousMask;

	private SPReusableAcl()
	{
	}

	internal SPReusableAcl(SPRequest request, string webUrl, Guid scopeId, bool requirePermissionCheck)
	{
		request.GetAclForScope(webUrl, scopeId, requirePermissionCheck, out m_oAcl, out m_lAnonymousMask);
	}

	internal SPReusableAcl(SPWeb web, bool requirePermissionCheck)
	{
		web.Request.GetAclForCurrentWeb(web.DefaultUrl, requirePermissionCheck, out m_oAcl, out m_lAnonymousMask);
	}

	internal SPReusableAcl(ulong lAnonymousMask, object oAcl)
	{
		m_oAcl = oAcl;
		m_lAnonymousMask = lAnonymousMask;
	}

	internal SPBasePermissions GetEffectiveRightsForCurrentUser(SPRequest request, string webUrl)
	{
		return (SPBasePermissions)request.GetEffectiveRightsForCurrentUser(webUrl, m_oAcl, m_lAnonymousMask);
	}

	internal static Dictionary<Guid, SPReusableAcl> GetAllReusableAclsForSite(SPSite site, int maxAclsToReturn)
	{
		Dictionary<Guid, SPReusableAcl> dictionary = new Dictionary<Guid, SPReusableAcl>();
		object[,] array;
		try
		{
			array = site.Request.GetAllAclsForCurrentSite(site.DefaultPageUrl, maxAclsToReturn) as object[,];
		}
		catch (ArgumentException innerEx)
		{
			throw new SPException(SPResource.GetString("MaxAclExceeded", maxAclsToReturn), innerEx);
		}
		int num = array.Length / (array.Rank + 1);
		for (int i = 0; i < num && array[0, i] != null; i++)
		{
			Guid key = new Guid(array[0, i] as byte[]);
			object oAcl = array[1, i];
			ulong lAnonymousMask = (ulong)(long)array[2, i];
			dictionary.Add(key, new SPReusableAcl(lAnonymousMask, oAcl));
		}
		return dictionary;
	}
}

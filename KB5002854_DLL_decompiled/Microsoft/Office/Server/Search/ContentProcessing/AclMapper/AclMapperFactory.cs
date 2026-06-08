using System;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.ContentProcessing.Hybrid;
using Microsoft.Office.Server.Search.ContentProcessing.Util;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class AclMapperFactory
{
	internal const string DefaultOnPremiseSecurityIdentifierPropertyName = "msOnline-OnPremiseSecurityIdentifier";

	internal const string DefaultWindowsLiveNetIdPropertyName = "spo-windowslivenetid";

	internal const string DefaultObjectSidPropertyName = "objectSid";

	internal const string DefaultMsodsObjectIdentifierPropertyName = "msOnline-ObjectId";

	private const string DefaultSidEncoderType = "byteArray";

	private const string StringSidEncoderType = "string";

	private const string SsaPropertyCacheSize = "AclMapper_CacheSize";

	private const string SsaPropertyGroupIdStateCacheSize = "AclMapper_GroupIdStateCacheSize";

	private const string SsaPropertySourceAttribute = "AclMapper_SourceAttribute";

	private const string SsaPropertyPuidAttribute = "AclMapper_PUIDAttribute";

	private const string SsaPropertyGroupSidAttribute = "AclMapper_GroupSIDAttribute";

	private const string SsaPropertyMsodsObjectIdentifierAttribute = "AclMapper_MsodsObjectIdentifierAttribute";

	private const string SsaPropertyUseLdapS = "AclMapper_UseLdapS";

	private const string SsaPropertyMaxSidsPerQuery = "AclMapper_MaxSidsPerQuery";

	private const string SsaPropertyAllowUnmappedSids = "AclMapper_AllowUnmappedSids";

	private const string SsaPropertyMappedUserClaimType = "AclMapper_MappedUserClaimType";

	private const string SsaPropertyMappedGroupClaimType = "AclMapper_MappedGroupClaimType";

	private const string SsaPropertyMappedRoleClaimType = "AclMapper_MappedRoleClaimType";

	private const string SsaPropertyMappedGroupIdClaimType = "AclMapper_MappedGroupIdClaimType";

	private const string SsaPropertyMappedUserClaimIssuer = "AclMapper_MappedUserClaimIssuer";

	private const string SsaPropertyMappedGroupClaimIssuer = "AclMapper_MappedGroupClaimIssuer";

	private const string SsaPropertyMappedGroupIdClaimIssuer = "AclMapper_MappedGroupIdClaimIssuer";

	private const string SsaPropertySidEncoderType = "AclMapper_SidEncoderType";

	private const string SsaPropertyDisableMsoSpoMapping = "AclMapper_DisableMsoSpoMapping";

	private const string SsaPropertySidMapperOnPremisesSecurityIdentifier = "SidMapper_OnPremisesSecurityIdentifier";

	private const string SsaPropertySidMapperMail = "SidMapper_Mail";

	private const string SsaPropertySidMapperDisplayName = "SidMapper_DisplayName";

	private const string SsaPropertySidMapperUserPrincipalName = "SidMapper_UserPrincipalName";

	public static readonly int DefaultCacheSize = 10000;

	public static readonly int DefaultMaxSidsPerQuery = 50;

	public static readonly int DefaultGroupIdStateCacheLifetime = 900000;

	public static HybridSpoAclMapper CreateHybridSpoAclMapper(INodeLocal nodeLocal)
	{
		int num = DefaultCacheSize;
		int num2 = DefaultCacheSize;
		string text = "msOnline-OnPremiseSecurityIdentifier";
		string text2 = "spo-windowslivenetid";
		string text3 = "objectSid";
		string text4 = "msOnline-ObjectId";
		string text5 = "byteArray";
		bool flag = false;
		bool flag2 = true;
		int num3 = DefaultMaxSidsPerQuery;
		string text6 = "http://sharepoint.microsoft.com/claims/2009/08/provideruserkey";
		string text7 = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
		string text8 = "http://schemas.microsoft.com/office/2015/11/groupobjectid";
		string text9 = "Forms:membership";
		string text10 = "Forms:rolemanager";
		string text11 = "ClaimProvider:Tenant";
		if (nodeLocal != null)
		{
			num = SsaUtil.GetIntProperty(nodeLocal, "AclMapper_CacheSize", num);
			num2 = SsaUtil.GetIntProperty(nodeLocal, "AclMapper_CacheSize", num2);
			text = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_SourceAttribute", text);
			text2 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_PUIDAttribute", text2);
			text3 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_GroupSIDAttribute", text3);
			text4 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_MsodsObjectIdentifierAttribute", text4);
			text5 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_SidEncoderType", text5);
			flag = SsaUtil.GetBoolProperty(nodeLocal, "AclMapper_UseLdapS", flag);
			flag2 = SsaUtil.GetBoolProperty(nodeLocal, "AclMapper_AllowUnmappedSids", flag2);
			text6 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_MappedUserClaimType", text6);
			text7 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_MappedRoleClaimType", text7);
			text8 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_MappedGroupIdClaimType", text8);
			text9 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_MappedUserClaimIssuer", text9);
			text10 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_MappedGroupClaimIssuer", text10);
			text11 = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_MappedGroupIdClaimIssuer", text11);
			num3 = SsaUtil.GetIntProperty(nodeLocal, "AclMapper_MaxSidsPerQuery", num3);
		}
		SpoDsSearcher activeDirectorySearcher = new SpoDsSearcher();
		SpoTenantIdMapper tenantIdMapper = new SpoTenantIdMapper(nodeLocal);
		ISidEncoder sidEncoder = ((string.Compare(text5, "string", StringComparison.OrdinalIgnoreCase) != 0) ? ((ISidEncoder)new ByteArraySidEncoder()) : ((ISidEncoder)new StringSidEncoder()));
		return new HybridSpoAclMapper(activeDirectorySearcher, tenantIdMapper, sidEncoder, nodeLocal, num, num2, flag, flag2, num3, text6, text7, text8, text9, text10, text11, text, text3, text2, text4);
	}

	public static SpoMsoAclMapper CreateSpoMsoAclMapper(INodeLocal nodeLocal)
	{
		int num = DefaultCacheSize;
		int num2 = DefaultCacheSize;
		string text = "msOnline-ObjectId";
		string text2 = "objectSid";
		string text3 = "byteArray";
		bool flag = false;
		bool flag2 = true;
		int num3 = DefaultMaxSidsPerQuery;
		string text4 = "http://schemas.microsoft.com/ws/2008/06/identity/claims/group";
		string text5 = "http://schemas.microsoft.com/office/2015/11/groupobjectid";
		string text6 = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
		string msoDsClaimIssuer = "ClaimProvider:Tenant";
		string spoDsClaimIssuer = "Forms:rolemanager";
		if (nodeLocal != null)
		{
			num = SsaUtil.GetIntProperty(nodeLocal, "SpoMso_AclMapper_CacheSize", num);
			num2 = SsaUtil.GetIntProperty(nodeLocal, "AclMapper_CacheSize", num2);
			text = SsaUtil.GetStringProperty(nodeLocal, "SpoMso_AclMapper_SourceAttribute", text);
			text2 = SsaUtil.GetStringProperty(nodeLocal, "SpoMso_AclMapper_GroupSIDAttribute", text2);
			text3 = SsaUtil.GetStringProperty(nodeLocal, "SpoMso_AclMapper_SidEncoderType", text3);
			flag = SsaUtil.GetBoolProperty(nodeLocal, "SpoMso_AclMapper_UseLdapS", flag);
			flag2 = SsaUtil.GetBoolProperty(nodeLocal, "SpoMso_AclMapper_AllowUnmappedSids", flag2);
			text6 = SsaUtil.GetStringProperty(nodeLocal, "SpoMso_AclMapper_MappedRoleClaimType", text6);
			text4 = SsaUtil.GetStringProperty(nodeLocal, "SpoMso_AclMapper_MappedGroupClaimType", text4);
			text5 = SsaUtil.GetStringProperty(nodeLocal, "SpoMso_AclMapper_MappedGroupIdClaimType", text5);
			num3 = SsaUtil.GetIntProperty(nodeLocal, "SpoMso_AclMapper_MaxSidsPerQuery", num3);
		}
		SpoDsSearcher searcher = new SpoDsSearcher();
		TenantIdMapper tenantIdMapper = new TenantIdMapper(nodeLocal);
		ISidEncoder sidEncoder = ((string.Compare(text3, "string", StringComparison.OrdinalIgnoreCase) != 0) ? ((ISidEncoder)new ByteArraySidEncoder()) : ((ISidEncoder)new StringSidEncoder()));
		return new SpoMsoAclMapper(searcher, tenantIdMapper, sidEncoder, nodeLocal, num, num2, flag, flag2, num3, text4, text5, text6, msoDsClaimIssuer, spoDsClaimIssuer, text2, text);
	}

	public static MsoSpoAclMapper CreateMsoSpoAclMapper(INodeLocal nodeLocal)
	{
		int num = DefaultCacheSize;
		int num2 = DefaultCacheSize;
		string text = "msOnline-ObjectId";
		string text2 = "objectSid";
		string fallback = "byteArray";
		bool flag = false;
		bool flag2 = true;
		bool flag3 = false;
		int num3 = DefaultMaxSidsPerQuery;
		string text3 = "http://schemas.microsoft.com/ws/2008/06/identity/claims/group";
		string text4 = "http://schemas.microsoft.com/office/2015/11/groupobjectid";
		string text5 = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
		string msoDsClaimIssuer = "ClaimProvider:Tenant";
		string spoDsClaimIssuer = "Forms:rolemanager";
		if (nodeLocal != null)
		{
			num = SsaUtil.GetIntProperty(nodeLocal, "MsoSpo_AclMapper_CacheSize", num);
			num2 = SsaUtil.GetIntProperty(nodeLocal, "AclMapper_CacheSize", num2);
			text = SsaUtil.GetStringProperty(nodeLocal, "MsoSpo_AclMapper_SourceAttribute", text);
			text2 = SsaUtil.GetStringProperty(nodeLocal, "MsoSpo_AclMapper_GroupSIDAttribute", text2);
			fallback = SsaUtil.GetStringProperty(nodeLocal, "MsoSpo_AclMapper_SidEncoderType", fallback);
			flag = SsaUtil.GetBoolProperty(nodeLocal, "MsoSpo_AclMapper_UseLdapS", flag);
			flag2 = SsaUtil.GetBoolProperty(nodeLocal, "MsoSpo_AclMapper_AllowUnmappedSids", flag2);
			text5 = SsaUtil.GetStringProperty(nodeLocal, "MsoSpo_AclMapper_MappedRoleClaimType", text5);
			text3 = SsaUtil.GetStringProperty(nodeLocal, "MsoSpo_AclMapper_MappedGroupClaimType", text3);
			text4 = SsaUtil.GetStringProperty(nodeLocal, "MsoSpo_AclMapper_MappedGroupIdClaimType", text4);
			num3 = SsaUtil.GetIntProperty(nodeLocal, "MsoSpo_AclMapper_MaxSidsPerQuery", num3);
			flag3 = SsaUtil.GetBoolProperty(nodeLocal, "AclMapper_DisableMsoSpoMapping", flag3);
		}
		SpoDsSearcher searcher = new SpoDsSearcher();
		TenantIdMapper tenantIdMapper = new TenantIdMapper(nodeLocal);
		ISidEncoder sidEncoder = new ByteArrayGuidEncoder();
		return new MsoSpoAclMapper(searcher, tenantIdMapper, sidEncoder, nodeLocal, num, num2, flag, flag2, num3, text3, text4, text5, msoDsClaimIssuer, spoDsClaimIssuer, text2, text, flag3);
	}

	public static OnPremSidLookupService CreateOnPremSidLookupService(INodeLocal nodeLocal)
	{
		bool useLdapS = false;
		bool flag = false;
		string text = "msOnline-OnPremiseSecurityIdentifier";
		string text2 = "msOnline-UserPrincipalName";
		string text3 = "displayName";
		string text4 = "mail";
		if (nodeLocal != null)
		{
			useLdapS = SsaUtil.GetBoolProperty(nodeLocal, "AclMapper_UseLdapS", fallback: false);
			flag = SsaUtil.GetStringProperty(nodeLocal, "AclMapper_SidEncoderType", "byteArray") != "byteArray";
			text = SsaUtil.GetStringProperty(nodeLocal, "SidMapper_OnPremisesSecurityIdentifier", "msOnline-OnPremiseSecurityIdentifier");
			text2 = SsaUtil.GetStringProperty(nodeLocal, "SidMapper_UserPrincipalName", "msOnline-UserPrincipalName");
			text3 = SsaUtil.GetStringProperty(nodeLocal, "SidMapper_DisplayName", "displayName");
			text4 = SsaUtil.GetStringProperty(nodeLocal, "SidMapper_Mail", "mail");
		}
		SpoTenantIdMapper tenantIdMapper = new SpoTenantIdMapper(nodeLocal);
		SpoDsSearcher directorySearcher = new SpoDsSearcher();
		object obj;
		if (!flag)
		{
			ISidEncoder sidEncoder = new ByteArraySidEncoder();
			obj = sidEncoder;
		}
		else
		{
			obj = new StringSidEncoder();
		}
		ISidEncoder sidEncoder2 = (ISidEncoder)obj;
		ULS.SendTraceTag(17159523u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid SID lookup service created, with configuration: [{0}, {1}, {2}, {3}].", new object[4] { text4, text3, text2, text });
		OnPremSidLookupService onPremSidLookupService = new OnPremSidLookupService(tenantIdMapper, directorySearcher, sidEncoder2, useLdapS);
		onPremSidLookupService.MailPropertyName = text4;
		onPremSidLookupService.DisplayNamePropertyName = text3;
		onPremSidLookupService.UserPrincipalNamePropertyName = text2;
		onPremSidLookupService.OnPremisesSecurityIdentifierPropertyName = text;
		return onPremSidLookupService;
	}
}

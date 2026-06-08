using System;
using System.IO;
using System.Text;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.ContentProcessing.AclMapper;
using Microsoft.SharePoint.Administration.Claims;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.ContentProcessing.Util;

public class ContentPushHelper : IContentPushHelper, IContentPushHelperSPCompactClaimEncoder
{
	private const string SsaPropertyDoNotUseMigrationCompactClaims = "AclMapper_DoNotUseMigrationCompactClaims";

	private static readonly Encoding Utf16Encoding = new UnicodeEncoding(bigEndian: false, byteOrderMark: false, throwOnInvalidBytes: true);

	private INodeLocal nodeLocal;

	private SpoMsoAclMapper spoMsoAclMapper;

	private IContentPushHelperSPCompactClaimEncoder spCompactClaimEncoder;

	private bool doNotUseCompactClaims;

	public ContentPushHelper(INodeLocal nodeLocal)
	{
		bool boolProperty = SsaUtil.GetBoolProperty(nodeLocal, "AclMapper_DoNotUseMigrationCompactClaims", fallback: false);
		Initialize(nodeLocal, null, null, boolProperty);
	}

	public ContentPushHelper(INodeLocal nodeLocal, SpoMsoAclMapper mapper, IContentPushHelperSPCompactClaimEncoder encoder, bool doNotUseCompactClaims)
	{
		Initialize(nodeLocal, mapper, encoder, doNotUseCompactClaims);
	}

	private void Initialize(INodeLocal nodeLocal, SpoMsoAclMapper mapper, IContentPushHelperSPCompactClaimEncoder encoder, bool doNotUseCompactClaims)
	{
		this.nodeLocal = nodeLocal;
		spCompactClaimEncoder = encoder;
		this.doNotUseCompactClaims = doNotUseCompactClaims;
		if (mapper == null)
		{
			spoMsoAclMapper = AclMapperFactory.CreateSpoMsoAclMapper(nodeLocal);
		}
		else
		{
			spoMsoAclMapper = mapper;
		}
	}

	public bool GetSearchConfigurationBoolProperty(string propertyName, bool defaultValue)
	{
		return SsaUtil.GetBoolProperty(nodeLocal, propertyName, defaultValue);
	}

	public string TransformJsonDocumentForFeedingMigration(Guid tenantId, string jsonContents)
	{
		Guid.NewGuid();
		try
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(17182870u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "ContentPushHelper:  Transforming document for feeding migration");
			}
			JObject val = JObject.Parse(jsonContents);
			bool flag = false;
			JToken val2 = val["spacl"];
			if (val2 != null)
			{
				string text = ((object)val2[(object)"value"]).ToString();
				string text2 = ConvertSpoAclToMso(tenantId, text);
				if (string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) != 0)
				{
					val.Add("origspacl", val2);
					val2[(object)"value"] = JToken.op_Implicit(text2);
					flag = true;
				}
			}
			if (flag)
			{
				jsonContents = ((JToken)val).ToString((Formatting)0, (JsonConverter[])(object)new JsonConverter[0]);
			}
			return jsonContents;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17182871u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "ContentPushHelper:  Transforming exception {0}", new object[1] { ex.ToString() });
			throw;
		}
	}

	public string ConvertSpoAclToMso(Guid tenantId, string aclString)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		string empty = string.Empty;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(17182872u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "ContentPushHelper:  converting SPO to MSO for tenant <name>'{0}'</name>, <name>'{1}'</name>. DoNotUseCompactClaims = {2}", new object[3] { tenantId, aclString, doNotUseCompactClaims });
		}
		byte[] array = Convert.FromBase64String(aclString);
		ClaimsCollection val = new ClaimsCollection();
		SpAclDecoder.DecodeSpAcl(array, val, tenantId, SecurityConstants.SpDefaultClaimTypes);
		foreach (ClaimsCollectionEntry item in val)
		{
			Claim claim = item.Claim;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(17182873u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "ContentPushHelper:  dumping existing claim: <name>{0}</name> ; <name>{1}</name> ; <name>{2}</name> ; <name>{3}</name> ; <name>{4}</name>", new object[5] { claim.ClaimType, claim.Value, claim.ValueType, claim.Issuer, claim.OriginalIssuer });
			}
		}
		ClaimsCollection val2 = spoMsoAclMapper.Map(tenantId, val);
		AclHeaderProperties val3 = new AclHeaderProperties();
		SpAclHeaderUtils.HandleAclHeader(array, val3);
		MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Utf16Encoding))
		{
			if (val3 != null)
			{
				SpAclHeaderUtils.EncodeHeader(binaryWriter, val3);
			}
			foreach (ClaimsCollectionEntry item2 in val2)
			{
				Claim claim2 = item2.Claim;
				byte value = (byte)(item2.IsDeny ? 1 : 0);
				binaryWriter.Write(value);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(17182874u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "ContentPushHelper:  emitting claim: <name>{0}</name> ; <name>{1}</name> ; <name>{2}</name> ; <name>{3}</name> ; <name>{4}</name>", new object[5] { claim2.ClaimType, claim2.Value, claim2.ValueType, claim2.Issuer, claim2.OriginalIssuer });
				}
				if (string.Compare(claim2.ClaimType, "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid", StringComparison.OrdinalIgnoreCase) == 0)
				{
					binaryWriter.Write((byte)0);
					binaryWriter.Write(claim2.Value.Length);
					binaryWriter.Write(Utf16Encoding.GetBytes(claim2.Value));
					continue;
				}
				binaryWriter.Write((byte)1);
				string text = claim2.Value;
				if (!doNotUseCompactClaims && string.Compare(claim2.ClaimType, "http://schemas.microsoft.com/ws/2008/06/identity/claims/group", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(claim2.ClaimType, "http://schemas.microsoft.com/office/2015/11/groupobjectid", StringComparison.OrdinalIgnoreCase) != 0)
				{
					try
					{
						text = EncodeSPCompactClaim(claim2);
					}
					catch (ArgumentException)
					{
						text = claim2.Value;
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(17182875u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "ContentPushHelper:  failed to emit claim using SPClaimProviderManager. Falling back to original format");
						}
					}
				}
				binaryWriter.Write(text.Length);
				binaryWriter.Write(Utf16Encoding.GetBytes(text));
				if (!SpClaimsUtils.IsCompactClaim(text))
				{
					binaryWriter.Write(claim2.ClaimType.Length);
					binaryWriter.Write(Utf16Encoding.GetBytes(claim2.ClaimType));
					binaryWriter.Write(claim2.ValueType.Length);
					binaryWriter.Write(Utf16Encoding.GetBytes(claim2.ValueType));
					binaryWriter.Write(claim2.OriginalIssuer.Length);
					binaryWriter.Write(Utf16Encoding.GetBytes(claim2.OriginalIssuer));
				}
			}
		}
		byte[] inArray = memoryStream.ToArray();
		empty = Convert.ToBase64String(inArray);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(17182876u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "ContentPushHelper:  DONE converting converting SPO to MSO for tenant <name>'{0}'</name>, <name>'{1}'</name>", new object[2] { tenantId, empty });
		}
		return empty;
	}

	public string EncodeSPCompactClaim(Claim claim)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (spCompactClaimEncoder != null)
		{
			return spCompactClaimEncoder.EncodeSPCompactClaim(claim);
		}
		SPClaim val = new SPClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		return SPClaimProviderManager.Local.EncodeClaim(val);
	}

	public int GetSearchConfigurationIntProperty(string propertyName, int defaultValue)
	{
		return SsaUtil.GetIntProperty(nodeLocal, propertyName, defaultValue);
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

internal class DatabaseTenantClaimMapperFactory : AbstractTenantClaimMapperFactory
{
	private const string MappingStatusQuery = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCustomClaimsMapping')\r\n            AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\nSELECT S.[InputClaimType], COUNT(InputClaimType)\r\n  FROM [dbo].[MSSCustomClaimsMapping] S\r\n  WHERE S.[TenantId] = @TenantId\r\n  GROUP BY S.InputClaimType\r\nEND\r\n";

	private const string MappingEntryQuery = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCustomClaimsMapping')\r\n            AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\nSELECT [OutputClaimType],[OutputClaimValue],[OutputClaimOriginalIssuer],[OutputClaimValueType],[OutputClaimIssuer]\r\n  FROM [dbo].[MSSCustomClaimsMapping]\r\n  WHERE [TenantId] = @TenantId\r\n    and [InputClaimType] = @InputClaimType\r\n    and [InputClaimValue] = @InputClaimValue\r\n    and [InputClaimOriginalIssuer] = @InputClaimOriginalIssuer\r\n    and [InputClaimValueType] = @InputClaimValueType\r\n    and [InputClaimIssuer] = @InputClaimIssuer\r\nEND\r\n";

	private const string DecodingRulesQuery = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSHybridClaimMappingRules')\r\n            AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\nSELECT [ClaimMatch],[OutputClaimType],[OutputClaimValue],[OutputClaimOriginalIssuer],[OutputClaimValueType],[OutputClaimIssuer]\r\n  FROM [dbo].[MSSHybridClaimMappingRules]\r\n  WHERE [TenantId] = @TenantId\r\nEND\r\n";

	private INodeLocal _nodeLocal;

	protected SearchServiceApplication SearchServiceApplication => SsaUtil.GetSearchServiceApplication(_nodeLocal);

	public DatabaseTenantClaimMapperFactory(INodeLocal nodeLocal)
	{
		_nodeLocal = nodeLocal;
		SearchServiceApplication searchServiceApplication = SearchServiceApplication;
		base.TenantCacheLifetime = searchServiceApplication.ClaimMappingTenantCacheLifetime;
		base.TenantCacheSize = searchServiceApplication.ClaimMappingTenantCacheSize;
		base.ClaimCacheLifetime = searchServiceApplication.ClaimMappingClaimCacheLifetime;
		base.ClaimCacheMaxSize = searchServiceApplication.ClaimMappingClaimCacheMaxSize;
		base.ClaimCacheSizeRatio = searchServiceApplication.ClaimMappingClaimCacheSizeRatio;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50))
		{
			ULS.SendTraceTag(17360705u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Custom claims mapping: creating database-backed claim mapper factory for SSA {0}", new object[1] { ((SPPersistedObject)searchServiceApplication).Id });
		}
	}

	private static string GetNullableString(SqlDataReader reader, int position)
	{
		if (reader.IsDBNull(position))
		{
			return null;
		}
		return reader.GetString(position);
	}

	public override HybridFeaturesFlags GetHybridFeatures(Guid tenantId)
	{
		SearchServiceApplication searchServiceApplication = SearchServiceApplication;
		return searchServiceApplication.GetPushTenantInfo2(tenantId)?.HybridFeatures ?? ((HybridFeaturesFlags)0);
	}

	public override Claim LookupClaim(Guid tenantId, Claim unmappedClaim)
	{
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		if (unmappedClaim == null)
		{
			return null;
		}
		Claim result = null;
		ULS.SendTraceTag(17360706u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Custom claims mapping: lookup tenantId=<name>{0}</name>, claimType={1}, value=<name>{2}</name>, valueType={3}, issuer={4}, originalIssuer={5}", new object[6] { tenantId, unmappedClaim.ClaimType, unmappedClaim.Value, unmappedClaim.ValueType, unmappedClaim.Issuer, unmappedClaim.OriginalIssuer });
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		using (SqlCommand sqlCommand = new SqlCommand("\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCustomClaimsMapping')\r\n            AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\nSELECT [OutputClaimType],[OutputClaimValue],[OutputClaimOriginalIssuer],[OutputClaimValueType],[OutputClaimIssuer]\r\n  FROM [dbo].[MSSCustomClaimsMapping]\r\n  WHERE [TenantId] = @TenantId\r\n    and [InputClaimType] = @InputClaimType\r\n    and [InputClaimValue] = @InputClaimValue\r\n    and [InputClaimOriginalIssuer] = @InputClaimOriginalIssuer\r\n    and [InputClaimValueType] = @InputClaimValueType\r\n    and [InputClaimIssuer] = @InputClaimIssuer\r\nEND\r\n"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@TenantId", tenantId);
			sqlCommand.Parameters.AddWithValue("@InputClaimType", unmappedClaim.ClaimType.ToLowerInvariant());
			sqlCommand.Parameters.AddWithValue("@InputClaimValue", unmappedClaim.Value.ToLowerInvariant());
			sqlCommand.Parameters.AddWithValue("@InputClaimValueType", unmappedClaim.ValueType.ToLowerInvariant());
			sqlCommand.Parameters.AddWithValue("@InputClaimIssuer", unmappedClaim.Issuer.ToLowerInvariant());
			sqlCommand.Parameters.AddWithValue("@InputClaimOriginalIssuer", unmappedClaim.OriginalIssuer.ToLowerInvariant());
			using SqlDataReader sqlDataReader = SearchServiceApplication.SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					string nullableString = GetNullableString(sqlDataReader, 0);
					string nullableString2 = GetNullableString(sqlDataReader, 1);
					string nullableString3 = GetNullableString(sqlDataReader, 2);
					string nullableString4 = GetNullableString(sqlDataReader, 3);
					string nullableString5 = GetNullableString(sqlDataReader, 4);
					result = new Claim(nullableString, nullableString2, nullableString4, nullableString5, nullableString3);
					ULS.SendTraceTag(17360707u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Custom claims mapping:  result ({0} ms): claimType={1}, value=<name>{2}</name>, valueType={3}, issuer={4}, originalIssuer={5}", new object[6]
					{
						stopwatch.ElapsedMilliseconds,
						nullableString ?? "(null)",
						nullableString2 ?? "(null)",
						nullableString4 ?? "(null)",
						nullableString5 ?? "(null)",
						nullableString3 ?? "(null)"
					});
				}
				else
				{
					ULS.SendTraceTag(17360708u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Custom claims mapping: null result ({0} ms)", new object[1] { stopwatch.ElapsedMilliseconds });
				}
			}
			else
			{
				ULS.SendTraceTag(17360709u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Custom claims mapping: not mapped ({0} ms)", new object[1] { stopwatch.ElapsedMilliseconds });
			}
			if (sqlDataReader.Read())
			{
				ULS.SendTraceTag(17360710u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Custom claims mapping: more than one result for given input claim, ignoring remaining results");
			}
		}
		return result;
	}

	public override IDictionary<string, int> GetMapCounts(Guid tenantId)
	{
		IDictionary<string, int> dictionary = null;
		ULS.SendTraceTag(17360711u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Custom claims mapping: refreshing map status for tenant <name>{0}</name>", new object[1] { tenantId });
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		using (SqlCommand sqlCommand = new SqlCommand("\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCustomClaimsMapping')\r\n            AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\nSELECT S.[InputClaimType], COUNT(InputClaimType)\r\n  FROM [dbo].[MSSCustomClaimsMapping] S\r\n  WHERE S.[TenantId] = @TenantId\r\n  GROUP BY S.InputClaimType\r\nEND\r\n"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@TenantId", tenantId);
			using SqlDataReader sqlDataReader = SearchServiceApplication.SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					string text = sqlDataReader.GetString(0);
					if (text != null)
					{
						int @int = sqlDataReader.GetInt32(1);
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, int>();
						}
						dictionary.Add(text, @int);
						ULS.SendTraceTag(17360712u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Custom claims mapping: claim type: {0} entries: {1} ({2} ms)", new object[3] { text, @int, stopwatch.ElapsedMilliseconds });
					}
					else
					{
						ULS.SendTraceTag(17360713u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Custom claims mapping: null claim type when requesting map status for tenant <name>{0}</name> ({1} ms)", new object[2] { tenantId, stopwatch.ElapsedMilliseconds });
					}
				}
				else
				{
					ULS.SendTraceTag(17360714u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Custom claims mapping: (DB) null claim type when requesting map status for tenant <name>{0}</name> ({1} ms)", new object[2] { tenantId, stopwatch.ElapsedMilliseconds });
				}
			}
		}
		if (dictionary == null)
		{
			ULS.SendTraceTag(17360715u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Custom claims mapping: no mappings for tenant <name>{0}</name> ({1} ms)", new object[2] { tenantId, stopwatch.ElapsedMilliseconds });
		}
		else
		{
			ULS.SendTraceTag(17360716u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Custom claims mapping: map status refresh for tenant <name>{0}</name> ({1} ms)", new object[2] { tenantId, stopwatch.ElapsedMilliseconds });
		}
		return dictionary;
	}

	public override IDictionary<string, Claim> GetDecodingRules(Guid tenantId)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		Dictionary<string, Claim> dictionary = new Dictionary<string, Claim>();
		using SqlCommand sqlCommand = new SqlCommand("\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSHybridClaimMappingRules')\r\n            AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\nSELECT [ClaimMatch],[OutputClaimType],[OutputClaimValue],[OutputClaimOriginalIssuer],[OutputClaimValueType],[OutputClaimIssuer]\r\n  FROM [dbo].[MSSHybridClaimMappingRules]\r\n  WHERE [TenantId] = @TenantId\r\nEND\r\n");
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.AddWithValue("@TenantId", tenantId);
		using SqlDataReader sqlDataReader = SearchServiceApplication.SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			if (!sqlDataReader.IsDBNull(0))
			{
				string nullableString = GetNullableString(sqlDataReader, 0);
				string nullableString2 = GetNullableString(sqlDataReader, 1);
				string nullableString3 = GetNullableString(sqlDataReader, 2);
				string nullableString4 = GetNullableString(sqlDataReader, 3);
				string nullableString5 = GetNullableString(sqlDataReader, 4);
				string nullableString6 = GetNullableString(sqlDataReader, 5);
				if (nullableString != null)
				{
					if (dictionary.ContainsKey(nullableString))
					{
						ULS.SendTraceTag(34616672u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Hybrid claim mapping rule: multiple rules for same claimMatch=<name>{0}</name> for tenant {1}", new object[2]
						{
							nullableString ?? "(null)",
							tenantId
						});
					}
					else
					{
						dictionary.Add(nullableString, new Claim(nullableString2, nullableString3, nullableString5, nullableString6, nullableString4));
					}
				}
				ULS.SendTraceTag(34616673u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid claim mapping rule: claimMatch=<name>{0}</name>: claimType={1}, value=<name>{2}</name>, valueType={3}, issuer={4}, originalIssuer={5}", new object[6]
				{
					nullableString ?? "(null)",
					nullableString2 ?? "(null)",
					nullableString3 ?? "(null)",
					nullableString5 ?? "(null)",
					nullableString6 ?? "(null)",
					nullableString4 ?? "(null)"
				});
			}
			else
			{
				ULS.SendTraceTag(34616674u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Hybrid claim mapping rule: (DB) null claim match pattern when requesting map status for tenant <name>{0}</name>", new object[1] { tenantId });
			}
		}
		return dictionary;
	}

	public override IDirectoryConnector GetDirectoryConnector(Guid tenantId)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		ClientAssertionCertificate val = null;
		string text = "d021bb27-ea8a-490c-b71e-ab17f94b9e71";
		SearchServiceApplication searchServiceApplication = SearchServiceApplication;
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null && !string.IsNullOrWhiteSpace(searchServiceApplication.AadCredentialThumbprint))
		{
			X509Store x509Store = null;
			try
			{
				x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
				x509Store.Open(OpenFlags.ReadOnly);
				X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, searchServiceApplication.AadCredentialThumbprint, validOnly: true);
				X509Certificate2Enumerator enumerator = x509Certificate2Collection.GetEnumerator();
				while (enumerator.MoveNext())
				{
					X509Certificate2 current = enumerator.Current;
					if (current.HasPrivateKey)
					{
						if (!string.IsNullOrWhiteSpace(searchServiceApplication.SearchClientId))
						{
							text = searchServiceApplication.SearchClientId;
						}
						val = new ClientAssertionCertificate(text, current);
						break;
					}
				}
				if (val == null)
				{
					ULS.SendTraceTag(36512201u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Hybrid claims mapping:  No AAD credential certificate with thumbprint {0} and private key found.", new object[1] { searchServiceApplication.AadCredentialThumbprint });
				}
				else
				{
					ULS.SendTraceTag(36716955u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid claims mapping:  Authenticating to AAD with certificate thumbprint:{0} and client ID {1}.", new object[2] { searchServiceApplication.AadCredentialThumbprint, text });
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(36512202u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Hybrid claims mapping:  Couldn't create client assertion certificate: thumbprint={0}, client ID={1}, exception={2}.", new object[3]
				{
					searchServiceApplication.AadCredentialThumbprint,
					text,
					Logs.ExceptionInfo(ex2)
				});
			}
			finally
			{
				x509Store?.Close();
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(36716956u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid claims mapping:  Authenticating to AAD with SharePoint 1st party principal");
		}
		return new MsodsDirectoryConnector(tenantId, val);
	}
}

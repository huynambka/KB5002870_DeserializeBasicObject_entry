using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Data;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public abstract class AbstractMsodsDirectoryConnector : IDirectoryConnector
{
	public enum SpoEnvironment
	{
		Unset,
		Unknown,
		Ppe,
		Prod,
		Gallatin,
		BlackForest,
		TestInt
	}

	internal class WorkListEntry
	{
		internal string mapExpression;

		internal string mapValue;

		internal string result;

		internal bool ambiguous;

		internal WorkListEntry(string mapExpression, string mapValue)
		{
			this.mapExpression = mapExpression;
			this.mapValue = mapValue;
			result = null;
			ambiguous = false;
		}
	}

	public static SpoEnvironment Environment = SpoEnvironment.Unset;

	internal static string stsBaseUrlPpe = "https://login.windows-ppe.net/";

	internal static string stsBaseUrlProd = "https://login.windows.net/";

	internal static string stsBaseUrlGallatin = "https://login.partner.microsoftonline.cn/";

	internal static string stsBaseUrlBlackForest = "https://login.microsoftonline.de/";

	internal static string aadGraphBaseUrlPpe = "https://graph.ppe.windows.net";

	internal static string aadGraphBaseUrlProd = "https://graph.windows.net";

	internal static string aadGraphBaseUrlGallatin = "https://graph.chinacloudapi.cn";

	internal static string aadGraphBaseUrlTestInt = "https://graph.msol-test.com";

	internal static string aadGraphVersion = "1.6-internal";

	internal static string aadGraphMetadataKey = "odata.metadata";

	internal static string aadGraphMetadataResource = "$metadata#directoryObjects";

	internal static string aadGraphUsersResource = "users";

	internal static string aadGraphGroupsResource = "groups";

	internal static string aadGraphOdataTypeKey = "odata.type";

	internal static string aadGraphOdataTypeUser = "Microsoft.DirectoryServices.User";

	internal static string aadGraphOdataTypeGroup = "Microsoft.DirectoryServices.Group";

	internal static string aadGraphObjectTypeKey = "objectType";

	internal static string aadGraphObjectTypeUser = "User";

	internal static string aadGraphObjectTypeGroup = "Group";

	internal static string msGraphBaseUrlPpe = "https://graph.microsoft-ppe.com";

	internal static string msGraphBaseUrlProd = "https://graph.microsoft.com";

	internal static string msGraphBaseUrlGallatin = "https://microsoftgraph.chinacloudapi.cn";

	internal static string msGraphBaseUrlBlackForest = "https://graph.microsoft.de";

	internal static string msGraphVersion = "beta";

	internal static string msGraphMetadataKey = "@odata.context";

	internal static string msGraphMetadataResourceUsers = "$metadata#users";

	internal static string msGraphMetadataResourceGroups = "$metadata#groups";

	internal static string msGraphUsersResource = "users";

	internal static string msGraphGroupsResource = "groups";

	internal static string userPrincipalNameKey = "userPrincipalName";

	internal static string displayNameKey = "displayName";

	internal static string idKey = "id";

	internal static string netIdKey = "netId";

	internal static string onPremisesSamAccountNameKey = "onPremisesSamAccountName";

	internal static string onPremisesSecurityIdentifierKey = "onPremisesSecurityIdentifier";

	internal static string odataValueKey = "value";

	protected string realm;

	protected string aadTenantId;

	protected int filterLengthLimit = 2000;

	private string _aadGraphMetadataUrl;

	private string _msGraphMetadataUsers;

	private string _msGraphMetadataGroups;

	internal readonly IThrottlingManager MsGraphThrottlingManager;

	internal readonly IThrottlingManager AadGraphThrottlingManager;

	private static readonly char[] escapedChars = new char[5] { '^', '(', ')', '$', ',' };

	internal static string AadGraphBaseUrl => Environment switch
	{
		SpoEnvironment.Ppe => aadGraphBaseUrlPpe, 
		SpoEnvironment.Prod => aadGraphBaseUrlProd, 
		SpoEnvironment.Gallatin => aadGraphBaseUrlGallatin, 
		SpoEnvironment.TestInt => aadGraphBaseUrlTestInt, 
		_ => null, 
	};

	internal static string MsGraphBaseUrl => Environment switch
	{
		SpoEnvironment.Ppe => msGraphBaseUrlPpe, 
		SpoEnvironment.Prod => msGraphBaseUrlProd, 
		SpoEnvironment.Gallatin => msGraphBaseUrlGallatin, 
		SpoEnvironment.BlackForest => msGraphBaseUrlBlackForest, 
		_ => null, 
	};

	public string AadGraphMetadataUrl
	{
		get
		{
			if (_aadGraphMetadataUrl == null)
			{
				_aadGraphMetadataUrl = $"{AadGraphBaseUrl}/{aadTenantId}/{aadGraphMetadataResource}";
			}
			return _aadGraphMetadataUrl;
		}
	}

	public string MsGraphMetadataUsers
	{
		get
		{
			if (_msGraphMetadataUsers == null)
			{
				_msGraphMetadataUsers = $"{MsGraphBaseUrl}/{msGraphVersion}/{msGraphMetadataResourceUsers}";
			}
			return _msGraphMetadataUsers;
		}
	}

	public string MsGraphMetadataGroups
	{
		get
		{
			SqlSession.GetConnectionStringForLogging("asf");
			if (_msGraphMetadataGroups == null)
			{
				_msGraphMetadataGroups = $"{MsGraphBaseUrl}/{msGraphVersion}/{msGraphMetadataResourceGroups}";
			}
			return _msGraphMetadataGroups;
		}
	}

	public bool SupportsOnPremisesSamAccountName { get; protected set; }

	internal static string GetStsUrl(string tenantId)
	{
		return Environment switch
		{
			SpoEnvironment.Ppe => stsBaseUrlPpe + tenantId, 
			SpoEnvironment.Prod => stsBaseUrlProd + tenantId, 
			SpoEnvironment.Gallatin => stsBaseUrlGallatin + tenantId, 
			SpoEnvironment.BlackForest => stsBaseUrlBlackForest + tenantId, 
			_ => null, 
		};
	}

	public AbstractMsodsDirectoryConnector()
		: this(Guid.Empty.ToString(), Guid.Empty.ToString())
	{
	}

	public AbstractMsodsDirectoryConnector(string aadTenantId, string realm)
	{
		this.aadTenantId = aadTenantId;
		this.realm = realm;
		SupportsOnPremisesSamAccountName = true;
		MsGraphThrottlingManager = new MsodsThrottlingManager("Microsoft Graph");
		AadGraphThrottlingManager = new MsodsThrottlingManager("AAD Graph");
	}

	public abstract string ExecuteRequest(string url, IThrottlingManager throttlingManager);

	public abstract JToken ExecuteRequestAndParse(string url, IThrottlingManager throttlingManager);

	public static void AppendOdataLiteral(StringBuilder builder, string stringValue)
	{
		builder.Append('\'');
		if (stringValue != null)
		{
			if (stringValue.IndexOf('\'') >= 0)
			{
				stringValue = stringValue.Replace("'", "''");
			}
			stringValue = Uri.EscapeDataString(stringValue);
			builder.Append(stringValue);
		}
		builder.Append('\'');
	}

	public static string EscapeTemplateLiteral(string stringValue)
	{
		if (stringValue == null)
		{
			return string.Empty;
		}
		if (stringValue.IndexOfAny(escapedChars) >= 0)
		{
			stringValue = stringValue.Replace("^", "^^");
			stringValue = stringValue.Replace("(", "^(");
			stringValue = stringValue.Replace(")", "^)");
			stringValue = stringValue.Replace("$", "^$");
			stringValue = stringValue.Replace(",", "^,");
		}
		return stringValue;
	}

	public static string UnescapeTemplateLiteral(string stringValue)
	{
		if (stringValue == null)
		{
			return string.Empty;
		}
		if (stringValue.IndexOfAny(escapedChars) >= 0)
		{
			stringValue = stringValue.Replace("^(", "(");
			stringValue = stringValue.Replace("^)", ")");
			stringValue = stringValue.Replace("^$", "$");
			stringValue = stringValue.Replace("^,", ",");
			stringValue = stringValue.Replace("^^", "^");
		}
		return stringValue;
	}

	internal static string GetUrlBase(string url)
	{
		if (url == null)
		{
			return "";
		}
		int startIndex = (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ? "https://".Length : 0);
		int num = url.IndexOf("/", startIndex, StringComparison.Ordinal);
		if (num < 0)
		{
			return url;
		}
		return url.Substring(0, num);
	}

	public string CreateMsGraphUrl(string path, string properties)
	{
		if (!string.IsNullOrWhiteSpace(properties))
		{
			return $"{MsGraphBaseUrl}/{msGraphVersion}/{aadTenantId}/{path}?{properties}";
		}
		return $"{MsGraphBaseUrl}/{msGraphVersion}/{aadTenantId}/{path}";
	}

	public string CreateAadGraphUrl(string path, string properties)
	{
		if (!string.IsNullOrWhiteSpace(properties))
		{
			return string.Format("{0}/{1}/{3}?api-version={2}&{4}", AadGraphBaseUrl, aadTenantId, aadGraphVersion, path, properties);
		}
		return string.Format("{0}/{1}/{3}?api-version={2}", AadGraphBaseUrl, aadTenantId, aadGraphVersion, path);
	}

	public string InvokeMsGraph(string path, string properties)
	{
		return ExecuteRequest(CreateMsGraphUrl(path, properties), MsGraphThrottlingManager);
	}

	public JArray VerifyMsGraphResponse(JToken response)
	{
		if (response == null)
		{
			throw new DirectoryUnavailableException("Invalid JSON response for Microsoft Graph request: null response");
		}
		string text = response.Value<string>((object)msGraphMetadataKey);
		if (text == null)
		{
			throw new DirectoryUnavailableException("Invalid JSON response for Microsoft Graph request: missing @odata.context item");
		}
		if (!MsGraphMetadataGroups.Equals(text, StringComparison.OrdinalIgnoreCase) && !MsGraphMetadataUsers.Equals(text, StringComparison.OrdinalIgnoreCase))
		{
			throw new DirectoryUnavailableException("Invalid JSON response for Microsoft Graph request: @odata.context should indicate either users or groups");
		}
		JArray val = response.Value<JArray>((object)odataValueKey);
		if (val == null)
		{
			throw new DirectoryUnavailableException("Invalid JSON response for Microsoft Graph request: missing value item");
		}
		return val;
	}

	public JArray InvokeMsGraphAndParse(string path, string properties)
	{
		JToken response = ExecuteRequestAndParse(CreateMsGraphUrl(path, properties), MsGraphThrottlingManager);
		return VerifyMsGraphResponse(response);
	}

	public string InvokeAadGraph(string path, string properties)
	{
		return ExecuteRequest(CreateAadGraphUrl(path, properties), AadGraphThrottlingManager);
	}

	public JArray VerifyAadGraphResponse(JToken response)
	{
		if (response == null)
		{
			throw new DirectoryUnavailableException("Invalid JSON response for AAD Graph request: null response");
		}
		string text = response.Value<string>((object)aadGraphMetadataKey);
		if (text == null || !text.StartsWith(AadGraphMetadataUrl, StringComparison.OrdinalIgnoreCase))
		{
			throw new DirectoryUnavailableException("Invalid JSON response for AAD Graph request: missing or invalid odata.metadata item");
		}
		JArray val = response.Value<JArray>((object)odataValueKey);
		if (val == null)
		{
			throw new DirectoryUnavailableException("Invalid JSON response for AAD Graph request: missing value item");
		}
		return val;
	}

	public JArray InvokeAadGraphAndParse(string path, string properties)
	{
		JToken response = ExecuteRequestAndParse(CreateAadGraphUrl(path, properties), AadGraphThrottlingManager);
		return VerifyAadGraphResponse(response);
	}

	internal void ScanWorkList(IList<WorkListEntry> workList, Action<WorkListEntry, StringBuilder> appendFilterClause, bool useAadGraph, string resourcePath, Func<JObject, WorkListEntry, bool> matchResult)
	{
		int num = 0;
		int count = workList.Count;
		while (num < count)
		{
			int num2 = num;
			StringBuilder stringBuilder = null;
			while (num < count)
			{
				WorkListEntry workListEntry = workList[num];
				num++;
				if (workListEntry.result == null)
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder("$filter=");
					}
					else
					{
						stringBuilder.Append(" or ");
					}
					appendFilterClause(workListEntry, stringBuilder);
					if (stringBuilder.Length > filterLengthLimit)
					{
						break;
					}
				}
			}
			if (stringBuilder == null)
			{
				continue;
			}
			JArray val = ((!useAadGraph) ? InvokeMsGraphAndParse(resourcePath, stringBuilder.ToString()) : InvokeAadGraphAndParse(resourcePath, stringBuilder.ToString()));
			foreach (JToken item in val)
			{
				JObject arg = ValidateResultObject(item, useAadGraph);
				for (int i = num2; i < num && !matchResult(arg, workList[i]); i++)
				{
				}
			}
		}
	}

	internal JObject ValidateResultObject(JToken jToken, bool isAadGraph)
	{
		JObject val = (JObject)(object)((jToken is JObject) ? jToken : null);
		if (val == null)
		{
			string text = string.Format("MSODS hybrid claim mapping: (internal error) tenant {0}: invalid JSON object in {1} Graph response", aadTenantId, isAadGraph ? "AAD" : "Microsoft");
			ULS.SendTraceTag(34616664u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, text);
			throw new DirectoryUnavailableException(text);
		}
		if (isAadGraph)
		{
			string text2 = ((JToken)val).Value<string>((object)aadGraphOdataTypeKey);
			string text3 = ((JToken)val).Value<string>((object)aadGraphObjectTypeKey);
			if (text2 == null || text3 == null || ((!text2.Equals(aadGraphOdataTypeGroup, StringComparison.OrdinalIgnoreCase) || !text3.Equals(aadGraphObjectTypeGroup, StringComparison.OrdinalIgnoreCase)) && (!text2.Equals(aadGraphOdataTypeUser, StringComparison.OrdinalIgnoreCase) || !text3.Equals(aadGraphObjectTypeUser, StringComparison.OrdinalIgnoreCase))))
			{
				string text4 = $"MSODS hybrid claim mapping: (internal error) tenant {aadTenantId}: invalid directory object type in AAD Graph response (must be user or group)";
				ULS.SendTraceTag(34616665u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, text4);
				throw new DirectoryUnavailableException(text4);
			}
		}
		return val;
	}

	internal int ReturnResults(IDictionary<string, string> batch, IList<WorkListEntry> workList)
	{
		int num = 0;
		foreach (WorkListEntry work in workList)
		{
			if (work.result != null)
			{
				string value = null;
				if (!batch.TryGetValue(work.mapExpression, out value))
				{
					string text = $"MSODS hybrid claim mapping: (internal error) unexpected mapping for {aadTenantId}: <name>{work.mapExpression}</name>";
					ULS.SendTraceTag(34616666u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, text);
					throw new DirectoryUnavailableException(text);
				}
				if (value != null && (value.Equals(work.result, StringComparison.Ordinal) || string.IsNullOrEmpty(value)))
				{
					value = null;
				}
				if (value != null)
				{
					string text2 = $"MSODS hybrid claim mapping: ambiguous mapping for tenant {aadTenantId}: <name>{work.mapExpression}</name>";
					ULS.SendTraceTag(34616667u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, text2);
					throw new UnmappableClaimException(text2);
				}
				batch[work.mapExpression] = work.result;
				num++;
			}
		}
		return num;
	}

	internal void LookupGroup(IList<WorkListEntry> workList)
	{
		ScanWorkList(workList, delegate(WorkListEntry wle, StringBuilder sb)
		{
			sb.Append('(');
			sb.Append(displayNameKey);
			sb.Append(" eq ");
			AppendOdataLiteral(sb, wle.mapValue);
			sb.Append(')');
		}, useAadGraph: false, msGraphGroupsResource, delegate(JObject j, WorkListEntry wle)
		{
			if (wle.mapValue.Equals(((JToken)j).Value<string>((object)displayNameKey), StringComparison.OrdinalIgnoreCase))
			{
				string text = ((JToken)j).Value<string>((object)idKey);
				if (wle.result != null)
				{
					if (!wle.result.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						wle.ambiguous = true;
						string text2 = $"MSODS hybrid claim mapping for {aadTenantId}: can't map group with {displayNameKey}=<name>{wle.mapValue}</name>, name is not unique.";
						ULS.SendTraceTag(34616668u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, text2);
						throw new UnmappableClaimException(text2);
					}
				}
				else
				{
					wle.result = text;
				}
			}
			return false;
		});
	}

	internal string GetNetIdForSpo(JObject jObject, string key, string name)
	{
		string text = ((JToken)jObject).Value<string>((object)netIdKey);
		if (text == null)
		{
			string text2 = $"MSODS hybrid claim mapping for {aadTenantId}: can't map user with {key}=<name>{name}</name>, netId null or not available.";
			ULS.SendTraceTag(34927843u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, text2);
			throw new UnmappableClaimException(text2);
		}
		return text + "@live.com";
	}

	internal void LookupUserBySimpleName(IList<WorkListEntry> workList)
	{
		ScanWorkList(workList, delegate(WorkListEntry wle, StringBuilder sb)
		{
			sb.Append("startswith(");
			sb.Append(userPrincipalNameKey);
			sb.Append(',');
			AppendOdataLiteral(sb, wle.mapValue);
			sb.Append(')');
		}, useAadGraph: true, aadGraphUsersResource, delegate(JObject j, WorkListEntry wle)
		{
			string text = ((JToken)j).Value<string>((object)userPrincipalNameKey);
			if (!wle.ambiguous && text != null && text.StartsWith(wle.mapValue, StringComparison.OrdinalIgnoreCase))
			{
				string netIdForSpo = GetNetIdForSpo(j, userPrincipalNameKey, text);
				if (wle.result != null)
				{
					if (!wle.result.Equals(netIdForSpo, StringComparison.OrdinalIgnoreCase))
					{
						wle.ambiguous = true;
						wle.result = null;
					}
				}
				else
				{
					wle.result = netIdForSpo;
				}
			}
			return false;
		});
		if (!SupportsOnPremisesSamAccountName)
		{
			return;
		}
		bool flag = true;
		foreach (WorkListEntry work in workList)
		{
			work.ambiguous = false;
			if (work.result == null)
			{
				work.mapValue = work.mapValue.Substring(0, work.mapValue.Length - 1);
				flag = false;
			}
		}
		if (flag)
		{
			return;
		}
		ScanWorkList(workList, delegate(WorkListEntry wle, StringBuilder sb)
		{
			sb.Append('(');
			sb.Append(onPremisesSamAccountNameKey);
			sb.Append(" eq ");
			AppendOdataLiteral(sb, wle.mapValue);
			sb.Append(')');
		}, useAadGraph: true, aadGraphUsersResource, delegate(JObject j, WorkListEntry wle)
		{
			if (wle.mapValue.Equals(((JToken)j).Value<string>((object)onPremisesSamAccountNameKey), StringComparison.OrdinalIgnoreCase))
			{
				string netIdForSpo = GetNetIdForSpo(j, onPremisesSamAccountNameKey, wle.mapValue);
				if (wle.result != null)
				{
					if (!wle.result.Equals(netIdForSpo, StringComparison.OrdinalIgnoreCase))
					{
						wle.ambiguous = true;
						string text = $"MSODS hybrid claim mapping for {aadTenantId}: can't map user with {onPremisesSamAccountNameKey}=<name>{wle.mapValue}</name>, name is not unique.";
						ULS.SendTraceTag(34616669u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, text);
						throw new UnmappableClaimException(text);
					}
				}
				else
				{
					wle.result = netIdForSpo;
				}
			}
			return false;
		});
	}

	internal void LookupUserByUserPrincipalName(IList<WorkListEntry> workList)
	{
		ScanWorkList(workList, delegate(WorkListEntry wle, StringBuilder sb)
		{
			sb.Append('(');
			sb.Append(userPrincipalNameKey);
			sb.Append(" eq ");
			AppendOdataLiteral(sb, wle.mapValue);
			sb.Append(')');
		}, useAadGraph: true, aadGraphUsersResource, delegate(JObject j, WorkListEntry wle)
		{
			if (wle.mapValue.Equals(((JToken)j).Value<string>((object)userPrincipalNameKey), StringComparison.OrdinalIgnoreCase))
			{
				string netIdForSpo = GetNetIdForSpo(j, userPrincipalNameKey, wle.mapValue);
				if (wle.result != null)
				{
					if (!wle.result.Equals(netIdForSpo, StringComparison.OrdinalIgnoreCase))
					{
						wle.ambiguous = true;
						string text = $"MSODS hybrid claim mapping for {aadTenantId}: can't map user with {userPrincipalNameKey}=<name>{wle.mapValue}</name>, name is not unique.";
						ULS.SendTraceTag(34616670u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, text);
						throw new UnmappableClaimException(text);
					}
				}
				else
				{
					wle.result = netIdForSpo;
				}
			}
			return false;
		});
	}

	internal void LookupUserOrGroupByOnPremSid(IList<WorkListEntry> workList)
	{
		ScanWorkList(workList, delegate(WorkListEntry wle, StringBuilder sb)
		{
			sb.Append('(');
			sb.Append(onPremisesSecurityIdentifierKey);
			sb.Append(" eq ");
			AppendOdataLiteral(sb, wle.mapValue);
			sb.Append(')');
		}, useAadGraph: true, aadGraphUsersResource, delegate(JObject j, WorkListEntry wle)
		{
			if (wle.mapValue.Equals(((JToken)j).Value<string>((object)onPremisesSecurityIdentifierKey), StringComparison.OrdinalIgnoreCase))
			{
				string netIdForSpo = GetNetIdForSpo(j, userPrincipalNameKey, wle.mapValue);
				if (wle.result != null)
				{
					if (!wle.result.Equals(netIdForSpo, StringComparison.OrdinalIgnoreCase))
					{
						wle.ambiguous = true;
						string text = $"MSODS hybrid claim mapping for {aadTenantId}: can't map user with {onPremisesSecurityIdentifierKey}=<name>{wle.mapValue}</name>, SID is not unique.";
						ULS.SendTraceTag(36560906u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, text);
						throw new UnmappableClaimException(text);
					}
				}
				else
				{
					wle.result = "user:" + netIdForSpo;
				}
			}
			return false;
		});
		bool flag = true;
		foreach (WorkListEntry work in workList)
		{
			work.ambiguous = false;
			if (work.result == null)
			{
				flag = false;
			}
		}
		if (flag)
		{
			return;
		}
		ScanWorkList(workList, delegate(WorkListEntry wle, StringBuilder sb)
		{
			sb.Append('(');
			sb.Append(onPremisesSecurityIdentifierKey);
			sb.Append(" eq ");
			AppendOdataLiteral(sb, wle.mapValue);
			sb.Append(')');
		}, useAadGraph: false, msGraphGroupsResource, delegate(JObject j, WorkListEntry wle)
		{
			if (wle.mapValue.Equals(((JToken)j).Value<string>((object)onPremisesSecurityIdentifierKey), StringComparison.OrdinalIgnoreCase))
			{
				string text = ((JToken)j).Value<string>((object)idKey);
				if (wle.result != null)
				{
					if (!wle.result.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						wle.ambiguous = true;
						string text2 = $"MSODS hybrid claim mapping for {aadTenantId}: can't map group with {displayNameKey}=<name>{wle.mapValue}</name>, SID is not unique.";
						ULS.SendTraceTag(36560907u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, text2);
						throw new UnmappableClaimException(text2);
					}
				}
				else
				{
					wle.result = "group:" + text;
				}
			}
			return false;
		});
	}

	private string CheckMappingFunction(string value, string functionName)
	{
		if (value.StartsWith(functionName, StringComparison.OrdinalIgnoreCase))
		{
			int length = functionName.Length;
			int length2 = value.Length;
			if (length2 >= length + 2 && value[length] == '(' && value[length2 - 1] == ')')
			{
				return UnescapeTemplateLiteral(value.Substring(length + 1, length2 - length - 2));
			}
		}
		return null;
	}

	public void LookupBatch(IDictionary<string, string> batch)
	{
		List<WorkListEntry> list = new List<WorkListEntry>(batch.Count);
		List<WorkListEntry> list2 = new List<WorkListEntry>(batch.Count);
		List<WorkListEntry> list3 = new List<WorkListEntry>(batch.Count);
		List<WorkListEntry> list4 = new List<WorkListEntry>(batch.Count);
		foreach (KeyValuePair<string, string> item in batch)
		{
			string text;
			if ((text = CheckMappingFunction(item.Key, "$user")) != null)
			{
				if (text.Contains("@"))
				{
					list2.Add(new WorkListEntry(item.Key, text));
				}
				else
				{
					list.Add(new WorkListEntry(item.Key, text + "@"));
				}
				continue;
			}
			if ((text = CheckMappingFunction(item.Key, "$group")) != null)
			{
				int num = text.IndexOf("\\", StringComparison.OrdinalIgnoreCase);
				if (num >= 0)
				{
					text = text.Substring(num + 1);
				}
				list3.Add(new WorkListEntry(item.Key, text));
				continue;
			}
			if ((text = CheckMappingFunction(item.Key, "$onPremSid")) != null)
			{
				list4.Add(new WorkListEntry(item.Key, text));
				continue;
			}
			string text2 = $"MSODS hybrid claim mapping: unsupported mapping type for tenant {aadTenantId}: <name>{item.Key}</name>";
			ULS.SendTraceTag(34616671u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, text2);
			throw new UnmappableClaimException(text2);
		}
		if (list3.Count > 0)
		{
			LookupGroup(list3);
			ReturnResults(batch, list3);
		}
		if (list.Count > 0)
		{
			LookupUserBySimpleName(list);
			ReturnResults(batch, list);
		}
		if (list2.Count > 0)
		{
			LookupUserByUserPrincipalName(list2);
			ReturnResults(batch, list2);
		}
		if (list4.Count > 0)
		{
			LookupUserOrGroupByOnPremSid(list4);
			ReturnResults(batch, list4);
		}
	}
}

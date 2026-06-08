using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ResultSourcePipeBind : SPCmdletPipeBind<Source>
{
	private Guid? id;

	private string name;

	private Source pipedObject;

	private bool ownerIgnored = true;

	public ResultSourcePipeBind(string stringValue)
	{
		if (Guid.TryParse(stringValue, out var result))
		{
			id = result;
		}
		else
		{
			name = stringValue;
		}
	}

	public ResultSourcePipeBind(Source inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(Source resultSource)
	{
		pipedObject = resultSource;
		id = resultSource.Id;
		name = resultSource.Name;
	}

	public override Source Read()
	{
		return pipedObject;
	}

	public Source Read(SearchServiceApplicationPipeBind searchAppPipeBind, SearchObjectOwner owner)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		if (owner == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2089));
		}
		FederationManager val2 = new FederationManager(val);
		ownerIgnored = false;
		if (!id.HasValue)
		{
			return val2.GetSourceByName(name, owner);
		}
		return val2.GetSource(id.Value, owner);
	}

	internal void CheckOwnerIgnored(SPCmdlet cmdlet)
	{
		if (ownerIgnored)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2126), new object[1] { "-Owner" });
			((Cmdlet)cmdlet).WriteWarning(text);
		}
	}

	internal static void VerifyParameters(Guid providerId, FederationAuthType? authenticationType, string name, string description, string queryTemplate, string remoteUrl, bool? autoDiscover, string userName, string password, string ssoId, out List<string> warningList)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Invalid comparison between Unknown and I4
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Invalid comparison between Unknown and I4
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Invalid comparison between Unknown and I4
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Invalid comparison between Unknown and I4
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Invalid comparison between Unknown and I4
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Invalid comparison between Unknown and I4
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Invalid comparison between Unknown and I4
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Invalid comparison between Unknown and I4
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Invalid comparison between Unknown and I4
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		if (!(providerId == SearchProvider.LocalSharePointProviderGuid) && !(providerId == SearchProvider.LocalPeopleProviderGuid) && !(providerId == SearchProvider.RemoteSharePointProviderGuid) && !(providerId == SearchProvider.RemotePeopleProviderGuid) && !(providerId == SearchProvider.OpenSearchProviderGuid) && !(providerId == SearchProvider.ExchangeSearchProviderGuid))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2085));
		}
		if (authenticationType.HasValue && (int)authenticationType.Value != 0 && (int)authenticationType.Value != 1 && (int)authenticationType.Value != 2 && (int)authenticationType.Value != 15 && (int)authenticationType.Value != 10 && (int)authenticationType.Value != 13 && (int)authenticationType.Value != 11 && (int)authenticationType.Value != 5)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2087));
		}
		warningList = new List<string>();
		if (providerId == SearchProvider.ExchangeSearchProviderGuid)
		{
			if (autoDiscover.HasValue && autoDiscover.Value)
			{
				if (!string.IsNullOrEmpty(remoteUrl))
				{
					warningList.Add("-RemoteUrl");
				}
			}
			else if (string.IsNullOrEmpty(remoteUrl))
			{
				ThrowIncorrectRemoteUrlException();
			}
			if (authenticationType.HasValue)
			{
				warningList.Add("-AuthenticationType");
			}
		}
		else
		{
			if (autoDiscover.HasValue && autoDiscover.Value)
			{
				warningList.Add("-AutoDiscover");
			}
			if (providerId == SearchProvider.LocalSharePointProviderGuid || providerId == SearchProvider.LocalPeopleProviderGuid)
			{
				if (!string.IsNullOrEmpty(remoteUrl))
				{
					warningList.Add("-RemoteUrl");
				}
				if (authenticationType.HasValue && (int)authenticationType.Value != 1 && (int)authenticationType.Value != 2)
				{
					ThrowIncorrectAuthenticationTypeException(authenticationType.Value, providerId);
				}
			}
			else if (providerId == SearchProvider.RemoteSharePointProviderGuid || providerId == SearchProvider.RemotePeopleProviderGuid)
			{
				if (string.IsNullOrEmpty(remoteUrl))
				{
					ThrowIncorrectRemoteUrlException();
				}
				if (authenticationType.HasValue)
				{
					if ((int)authenticationType.Value == 10)
					{
						if (string.IsNullOrEmpty(ssoId))
						{
							ThrowIncorrectSsoIdException();
						}
					}
					else if ((int)authenticationType.Value != 15)
					{
						ThrowIncorrectAuthenticationTypeException(authenticationType.Value, providerId);
					}
				}
			}
			else if (providerId == SearchProvider.OpenSearchProviderGuid)
			{
				if (string.IsNullOrEmpty(remoteUrl))
				{
					ThrowIncorrectRemoteUrlException();
				}
				if (authenticationType.HasValue && (int)authenticationType.Value != 0 && (int)authenticationType.Value != 5 && (int)authenticationType.Value != 2 && (int)authenticationType.Value != 13 && (int)authenticationType.Value != 11)
				{
					ThrowIncorrectAuthenticationTypeException(authenticationType.Value, providerId);
				}
			}
		}
		if (ssoId != null && authenticationType.HasValue && (int)authenticationType.Value != 10)
		{
			warningList.Add("-SsoId");
		}
		if (authenticationType.HasValue && (int)authenticationType.Value != 2 && (int)authenticationType.Value != 13 && (int)authenticationType.Value != 11)
		{
			if (userName != null)
			{
				warningList.Add("-UserName");
			}
			if (password != null)
			{
				warningList.Add("-Password");
			}
		}
	}

	internal static void UpdateResultSource(Source source, Guid providerId, FederationAuthType? authenticationType, string name, string description, string queryTemplate, string remoteUrl, bool? autoDiscover, string userName, string password, string ssoId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Invalid comparison between Unknown and I4
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Invalid comparison between Unknown and I4
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Invalid comparison between Unknown and I4
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected O, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Invalid comparison between Unknown and I4
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Invalid comparison between Unknown and I4
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Invalid comparison between Unknown and I4
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		source.Name = name;
		source.Description = description ?? string.Empty;
		source.ProviderId = providerId;
		source.ConnectionUrlTemplate = remoteUrl ?? string.Empty;
		source.AuthInfo = ((!authenticationType.HasValue) ? ((AuthenticationInformation)null) : new AuthenticationInformation(authenticationType.Value));
		if (providerId == SearchProvider.ExchangeSearchProviderGuid)
		{
			if (autoDiscover.HasValue && autoDiscover.Value)
			{
				source.ConnectionUrlTemplate = "http://auto?autodiscover=true";
			}
			source.AuthInfo = null;
		}
		else if (providerId == SearchProvider.LocalSharePointProviderGuid || providerId == SearchProvider.LocalPeopleProviderGuid)
		{
			source.ConnectionUrlTemplate = string.Empty;
			if (source.AuthInfo == null)
			{
				source.AuthInfo = new AuthenticationInformation((FederationAuthType)1);
			}
			else if ((int)source.AuthInfo.AuthenticationType == 2)
			{
				AuthenticationInformation authInfo = source.AuthInfo;
				AccountAuthCredentials val = new AccountAuthCredentials();
				val.UserName = userName;
				val.Password = password;
				authInfo.Data = (AuthenticationData)(object)val;
			}
			else if ((int)source.AuthInfo.AuthenticationType != 1)
			{
				ThrowIncorrectAuthenticationTypeException(source.AuthInfo.AuthenticationType, providerId);
			}
		}
		else if (providerId == SearchProvider.RemoteSharePointProviderGuid || providerId == SearchProvider.RemotePeopleProviderGuid)
		{
			if (source.AuthInfo == null)
			{
				source.AuthInfo = new AuthenticationInformation((FederationAuthType)15);
			}
			else if ((int)source.AuthInfo.AuthenticationType == 10)
			{
				if (ssoId != null)
				{
					AuthenticationInformation authInfo2 = source.AuthInfo;
					SsoAuthData val2 = new SsoAuthData();
					val2.SsoAppId = ssoId;
					authInfo2.Data = (AuthenticationData)(object)val2;
				}
			}
			else if ((int)source.AuthInfo.AuthenticationType != 15)
			{
				ThrowIncorrectAuthenticationTypeException(source.AuthInfo.AuthenticationType, providerId);
			}
		}
		else if (providerId == SearchProvider.OpenSearchProviderGuid)
		{
			if (source.AuthInfo == null)
			{
				source.AuthInfo = new AuthenticationInformation((FederationAuthType)0);
			}
			else if ((int?)authenticationType == 2 || (int?)authenticationType == 13 || (int?)authenticationType == 11)
			{
				AuthenticationInformation authInfo3 = source.AuthInfo;
				AccountAuthCredentials val3 = new AccountAuthCredentials();
				val3.UserName = userName;
				val3.Password = password;
				authInfo3.Data = (AuthenticationData)(object)val3;
			}
			else if ((int)source.AuthInfo.AuthenticationType != 5 && (int)source.AuthInfo.AuthenticationType != 0)
			{
				ThrowIncorrectAuthenticationTypeException(source.AuthInfo.AuthenticationType, providerId);
			}
		}
		source.CreateQueryTransform(queryTemplate ?? "{searchTerms}");
		source.Commit();
	}

	private static void ThrowIncorrectAuthenticationTypeException(FederationAuthType authenticationType, Guid providerId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2088), new object[2] { authenticationType, providerId });
		throw new InvalidOperationException(message);
	}

	private static void ThrowIncorrectRemoteUrlException()
	{
		string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2090));
		throw new InvalidOperationException(message);
	}

	private static void ThrowIncorrectSsoIdException()
	{
		string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2091));
		throw new InvalidOperationException(message);
	}
}

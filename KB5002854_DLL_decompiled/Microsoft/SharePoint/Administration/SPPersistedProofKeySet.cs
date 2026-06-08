using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("F5DB12D5-1C7F-49FC-AB0B-06ADAD30607C")]
internal class SPPersistedProofKeySet : SPPersistedObject
{
	private const string ProofKeyNamePrefix = "WopiProofKeySet_";

	[Persisted]
	private string _old;

	[Persisted]
	private string _current;

	[Persisted]
	private string _discoveryEndpoint;

	[Persisted]
	private readonly string _serverHash;

	internal string Old => _old;

	internal string Current => _current;

	internal string DiscoveryEndpoint
	{
		get
		{
			return _discoveryEndpoint;
		}
		set
		{
			_discoveryEndpoint = value;
			Update();
		}
	}

	internal string ServerHash => _serverHash;

	internal string ServerName => Name.Substring("WopiProofKeySet_".Length);

	internal static string NameFromServerName(string serverName)
	{
		return "WopiProofKeySet_" + serverName;
	}

	public SPPersistedProofKeySet()
	{
	}

	internal SPPersistedProofKeySet(string serverName, ProofKeySet keys, string discoveryEndpoint)
		: base(NameFromServerName(serverName), SPFileUrlRedirectManager.Local)
	{
		_old = keys.Old;
		_current = keys.Current;
		_discoveryEndpoint = discoveryEndpoint;
		byte[] bytes = new UTF8Encoding().GetBytes(serverName);
		byte[] inArray = SHA1.Create().ComputeHash(bytes);
		_serverHash = Convert.ToBase64String(inArray);
	}

	internal void UpdateKeyData(ProofKeySet proofKeys)
	{
		if (_old == proofKeys.Old && _current == proofKeys.Current)
		{
			ULS.SendTraceTag(2212307u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "WOPI Proof Keys - Existing keys match updated values for server {0}", ServerName);
		}
		else
		{
			_old = proofKeys.Old;
			_current = proofKeys.Current;
			Update();
		}
	}
}

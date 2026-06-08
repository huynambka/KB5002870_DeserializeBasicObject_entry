using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IdentityModel.Claims;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("8990FD20-76A5-486d-84B1-489D58B820D9")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPClaimEncodingManager : SPPersistedObject, IBackupRestore
{
	internal abstract class Encoding : SPAutoSerializingObject
	{
		private const int StartIndex = 500;

		[Persisted]
		private int m_NextIndex;

		private static readonly Guid ClaimEncodingManagerPerfKillSwitch = new Guid("B024AFE6-F07D-4231-A6EA-E43C1F3547AE");

		[Persisted]
		protected Hashtable m_EncodingScheme;

		[Persisted]
		protected Dictionary<int, string> m_ShadowEncodingScheme;

		protected Dictionary<string, int> m_ReverseEncodingScheme;

		[Persisted]
		protected bool m_Initialized;

		public Encoding()
		{
			m_ReverseEncodingScheme = new Dictionary<string, int>();
			m_ShadowEncodingScheme = m_ShadowEncodingScheme ?? new Dictionary<int, string>();
		}

		protected internal Encoding(bool initialize)
		{
			m_EncodingScheme = new Hashtable();
			m_ReverseEncodingScheme = new Dictionary<string, int>();
			m_ShadowEncodingScheme = new Dictionary<int, string>();
			m_NextIndex = 500;
			if (initialize)
			{
				Initialize();
			}
		}

		protected override void OnDeserialization()
		{
			foreach (DictionaryEntry item in m_EncodingScheme)
			{
				int num = (int)item.Key;
				string text = (string)item.Value;
				m_ShadowEncodingScheme[num] = text;
				m_ReverseEncodingScheme[text] = num;
			}
		}

		private int GetNextSafeIndex()
		{
			m_NextIndex = GenerateNextSafeIndex(m_NextIndex);
			return m_NextIndex;
		}

		private int GenerateNextSafeIndex(int index)
		{
			int result = 0;
			result = GenerateNextSafeIndexWithRangeCheck(index, result);
			char c = (char)result;
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				if (c == ':' || c == ',' || c == ';' || c == '|' || char.IsWhiteSpace(c) || char.IsUpper(c) || m_ShadowEncodingScheme.ContainsKey(result))
				{
					result = GenerateNextSafeIndex(result);
				}
			}
			else if (c == ':' || c == ',' || c == ';' || c == '|' || char.IsWhiteSpace(c) || char.IsUpper(c) || m_EncodingScheme.ContainsKey(result))
			{
				result = GenerateNextSafeIndex(result);
			}
			return result;
		}

		private static int GenerateNextSafeIndexWithRangeCheck(int index, int result)
		{
			if (index >= 32)
			{
				result = ((32 <= index && index < 55295) ? (index + 1) : ((55295 <= index && index < 57343) ? 57344 : ((57344 <= index && index < 65533) ? (index + 1) : ((65533 <= index && index < 65536) ? 65536 : ((65536 > index || index >= 1114111) ? (-1) : (index + 1))))));
			}
			else if (index < 9)
			{
				result = 9;
			}
			else if (9 <= index)
			{
				result = 32;
			}
			return result;
		}

		protected bool IsValueInScheme(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(null, "value");
			}
			bool flag = false;
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				return m_ShadowEncodingScheme.ContainsValue(value);
			}
			return m_EncodingScheme.ContainsValue(value);
		}

		protected bool IsKeyInScheme(int key)
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				return m_ShadowEncodingScheme.ContainsKey(key);
			}
			return m_EncodingScheme.ContainsKey(key);
		}

		protected bool IsValidKey(int key)
		{
			bool result = false;
			if (key < 500)
			{
				result = false;
			}
			else
			{
				int num = GenerateNextSafeIndex(key - 1);
				if (num == key)
				{
					result = true;
				}
			}
			return result;
		}

		protected bool AddValueToScheme(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			bool result = false;
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				if (!m_ShadowEncodingScheme.ContainsValue(value))
				{
					int nextSafeIndex = GetNextSafeIndex();
					m_EncodingScheme[nextSafeIndex] = value;
					m_ShadowEncodingScheme[nextSafeIndex] = value;
					result = true;
				}
			}
			else if (!m_EncodingScheme.ContainsValue(value))
			{
				int nextSafeIndex2 = GetNextSafeIndex();
				m_EncodingScheme[nextSafeIndex2] = value;
				result = true;
			}
			return result;
		}

		protected bool AddValueToScheme(int key, string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				if (m_ShadowEncodingScheme.TryGetValue(key, out var value2) && !string.IsNullOrEmpty(value2) && string.Equals(value, value2, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				if (m_ShadowEncodingScheme.ContainsKey(key))
				{
					throw new ArgumentException(null, "key");
				}
				if (m_ShadowEncodingScheme.ContainsValue(value))
				{
					throw new ArgumentException(null, "value");
				}
				m_EncodingScheme[key] = value;
				m_ShadowEncodingScheme[key] = value;
				return true;
			}
			if (m_EncodingScheme.ContainsKey(key))
			{
				string text = m_EncodingScheme[key] as string;
				if (!string.IsNullOrEmpty(text) && string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			if (m_EncodingScheme.ContainsKey(key))
			{
				throw new ArgumentException(null, "key");
			}
			if (m_EncodingScheme.ContainsValue(value))
			{
				throw new ArgumentException(null, "value");
			}
			m_EncodingScheme[key] = value;
			return true;
		}

		public static string DecodeForFormsClaimsSafety(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				if (!input.Contains("%"))
				{
					return input;
				}
				StringBuilder stringBuilder = new StringBuilder(input);
				stringBuilder = stringBuilder.Replace("%2C", ",");
				stringBuilder = stringBuilder.Replace("%2c", ",");
				stringBuilder = stringBuilder.Replace("%3A", ":");
				stringBuilder = stringBuilder.Replace("%3a", ":");
				stringBuilder = stringBuilder.Replace("%3B", ";");
				stringBuilder = stringBuilder.Replace("%3b", ";");
				stringBuilder = stringBuilder.Replace("%0A", "\n");
				stringBuilder = stringBuilder.Replace("%0a", "\n");
				stringBuilder = stringBuilder.Replace("%0D", "\r");
				stringBuilder = stringBuilder.Replace("%0d", "\r");
				stringBuilder = stringBuilder.Replace("%7C", new string(new char[1] { '|' }));
				stringBuilder = stringBuilder.Replace("%7c", new string(new char[1] { '|' }));
				stringBuilder = stringBuilder.Replace("%25", "%");
				return stringBuilder.ToString();
			}
			string text = input;
			text = text.Replace("%2C", ",");
			text = text.Replace("%2c", ",");
			text = text.Replace("%3A", ":");
			text = text.Replace("%3a", ":");
			text = text.Replace("%3B", ";");
			text = text.Replace("%3b", ";");
			text = text.Replace("%0A", "\n");
			text = text.Replace("%0a", "\n");
			text = text.Replace("%0D", "\r");
			text = text.Replace("%0d", "\r");
			text = text.Replace("%7C", new string(new char[1] { '|' }));
			text = text.Replace("%7c", new string(new char[1] { '|' }));
			return text.Replace("%25", "%");
		}

		public static string EncodeForFormsClaimsSafety(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				StringBuilder stringBuilder = new StringBuilder(input);
				stringBuilder = stringBuilder.Replace("%", "%25");
				stringBuilder = stringBuilder.Replace(",", "%2C");
				stringBuilder = stringBuilder.Replace(":", "%3A");
				stringBuilder = stringBuilder.Replace(";", "%3B");
				stringBuilder = stringBuilder.Replace("\n", "%0A");
				stringBuilder = stringBuilder.Replace("\r", "%0D");
				stringBuilder = stringBuilder.Replace(new string(new char[1] { '|' }), "%7C");
				return stringBuilder.ToString();
			}
			string text = input;
			text = text.Replace("%", "%25");
			text = text.Replace(",", "%2C");
			text = text.Replace(":", "%3A");
			text = text.Replace(";", "%3B");
			text = text.Replace("\n", "%0A");
			text = text.Replace("\r", "%0D");
			return text.Replace(new string(new char[1] { '|' }), "%7C");
		}

		public virtual bool Initialize()
		{
			bool flag = false;
			if (!m_Initialized)
			{
				m_Initialized = true;
				return true;
			}
			return false;
		}

		public abstract bool Refresh(SPClaimProviderManager manager);

		public virtual int EncodeValue(string value)
		{
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				if (!m_ReverseEncodingScheme.TryGetValue(value, out var value2))
				{
					return -1;
				}
				return value2;
			}
			int result = -1;
			if (m_ReverseEncodingScheme.ContainsKey(value))
			{
				result = m_ReverseEncodingScheme[value];
			}
			return result;
		}

		public virtual string DecodeValue(int encodedValue)
		{
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				if (!m_ShadowEncodingScheme.TryGetValue(encodedValue, out var value))
				{
					throw new ArgumentException(null, "encodedValue");
				}
				return value;
			}
			if (!m_EncodingScheme.ContainsKey(encodedValue))
			{
				throw new ArgumentException(null, "encodedValue");
			}
			return (string)m_EncodingScheme[encodedValue];
		}

		public IEnumerable<KeyValuePair<char, string>> GetEncodings()
		{
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				foreach (KeyValuePair<int, string> entry in m_ShadowEncodingScheme)
				{
					KeyValuePair<int, string> keyValuePair = entry;
					char charValue = (char)keyValuePair.Key;
					char key = charValue;
					KeyValuePair<int, string> keyValuePair2 = entry;
					yield return new KeyValuePair<char, string>(key, keyValuePair2.Value);
				}
				yield break;
			}
			foreach (DictionaryEntry entry2 in m_EncodingScheme)
			{
				DictionaryEntry dictionaryEntry = entry2;
				int intValue = (int)dictionaryEntry.Key;
				char charValue = (char)intValue;
				char key2 = charValue;
				DictionaryEntry dictionaryEntry2 = entry2;
				yield return new KeyValuePair<char, string>(key2, (string)dictionaryEntry2.Value);
			}
		}
	}

	internal sealed class ClaimsTypeEncoding : Encoding
	{
		private static readonly Guid ClaimEncodingManagerPerfKillSwitch = new Guid("B024AFE6-F07D-4231-A6EA-E43C1F3547AE");

		public static Dictionary<char, string> BasicClaimTypes
		{
			get
			{
				Dictionary<char, string> dictionary = new Dictionary<char, string>();
				dictionary.Add('!', SPClaimTypes.IdentityProvider);
				dictionary.Add('"', SPClaimTypes.UserIdentifier);
				dictionary.Add('#', SPClaimTypes.UserLogonName);
				dictionary.Add('$', SPClaimTypes.DistributionListClaimType);
				dictionary.Add('%', SPClaimTypes.FarmId);
				dictionary.Add('&', "http://schemas.microsoft.com/sharepoint/2009/08/claims/processidentitysid");
				dictionary.Add('\'', "http://schemas.microsoft.com/sharepoint/2009/08/claims/processidentitylogonname");
				dictionary.Add('(', SPClaimTypes.IsAuthenticated);
				dictionary.Add(')', SPClaimTypes.PrimarySid);
				dictionary.Add('*', SPClaimTypes.PrimaryGroupSid);
				dictionary.Add('+', SPClaimTypes.GroupSid);
				dictionary.Add('-', SPClaimTypes.Role);
				dictionary.Add('.', ClaimTypes.Anonymous);
				dictionary.Add('/', ClaimTypes.Authentication);
				dictionary.Add('0', ClaimTypes.AuthorizationDecision);
				dictionary.Add('1', ClaimTypes.Country);
				dictionary.Add('2', ClaimTypes.DateOfBirth);
				dictionary.Add('3', ClaimTypes.DenyOnlySid);
				dictionary.Add('4', ClaimTypes.Dns);
				dictionary.Add('5', ClaimTypes.Email);
				dictionary.Add('6', ClaimTypes.Gender);
				dictionary.Add('7', ClaimTypes.GivenName);
				dictionary.Add('8', ClaimTypes.Hash);
				dictionary.Add('9', ClaimTypes.HomePhone);
				dictionary.Add('<', ClaimTypes.Locality);
				dictionary.Add('=', ClaimTypes.MobilePhone);
				dictionary.Add('>', ClaimTypes.Name);
				dictionary.Add('?', ClaimTypes.NameIdentifier);
				dictionary.Add('@', ClaimTypes.OtherPhone);
				dictionary.Add('[', ClaimTypes.PostalCode);
				dictionary.Add('\\', ClaimTypes.PPID);
				dictionary.Add(']', ClaimTypes.Rsa);
				dictionary.Add('^', ClaimTypes.Sid);
				dictionary.Add('_', ClaimTypes.Spn);
				dictionary.Add('`', ClaimTypes.StateOrProvince);
				dictionary.Add('a', ClaimTypes.StreetAddress);
				dictionary.Add('b', ClaimTypes.Surname);
				dictionary.Add('c', ClaimTypes.System);
				dictionary.Add('d', ClaimTypes.Thumbprint);
				dictionary.Add('e', ClaimTypes.Upn);
				dictionary.Add('f', ClaimTypes.Uri);
				dictionary.Add('g', ClaimTypes.Webpage);
				dictionary.Add('h', SPClaimTypes.ProviderUserKey);
				dictionary.Add('i', SPClaimTypes.NameId);
				dictionary.Add('j', SPClaimTypes.UserPrincipalName);
				dictionary.Add('k', SPClaimTypes.NameIdIssuer);
				dictionary.Add('l', SPClaimTypes.SMTP);
				dictionary.Add('m', SPClaimTypes.SIP);
				dictionary.Add('n', SPClaimTypes.ClaimProviderContext);
				dictionary.Add('o', SPClaimTypes.ModernGroupClaimType);
				dictionary.Add('p', SPClaimTypes.FederatedDirectoryUserId);
				dictionary.Add('q', SPClaimTypes.AlternativeNameId);
				dictionary.Add('r', SPClaimTypes.AlternativeNameIdIssuer);
				dictionary.Add('s', SPClaimTypes.ReleaseProgram);
				dictionary.Add('t', SPClaimTypes.GroupObjectId);
				dictionary.Add('u', SPClaimTypes.Sharing);
				dictionary.Add('v', SPClaimTypes.UserObjectId);
				dictionary.Add('w', SPClaimTypes.SPUserPolicyAttributes);
				return dictionary;
			}
		}

		public ClaimsTypeEncoding()
		{
		}

		internal ClaimsTypeEncoding(bool initialize)
			: base(initialize)
		{
		}

		private bool RefreshTrustedClaimTypeByShadowEncodingScheme(SPClaimProviderManager manager, bool result)
		{
			foreach (SPTrustedClaimProvider trustedClaimProvider in manager.TrustedClaimProviders)
			{
				string[] array = trustedClaimProvider.ClaimTypes();
				foreach (string value in array)
				{
					if (!m_ShadowEncodingScheme.ContainsValue(value) && AddValueToScheme(value))
					{
						result = true;
					}
				}
			}
			return result;
		}

		private bool RefreshClaimTypeByShadowEncodingScheme(SPClaimProviderManager manager, bool result)
		{
			foreach (SPClaimProviderDefinition claimProvider in manager.ClaimProviders)
			{
				if (!claimProvider.IsEnabled)
				{
					continue;
				}
				string[] array = claimProvider.ClaimProvider.ClaimTypes();
				foreach (string value in array)
				{
					if (!m_ShadowEncodingScheme.ContainsValue(value) && AddValueToScheme(value))
					{
						result = true;
					}
				}
			}
			return result;
		}

		public override bool Initialize()
		{
			bool flag = false;
			foreach (KeyValuePair<char, string> basicClaimType in BasicClaimTypes)
			{
				if (AddValueToScheme(basicClaimType.Key, basicClaimType.Value))
				{
					flag = true;
				}
			}
			return flag || base.Initialize();
		}

		public override bool Refresh(SPClaimProviderManager manager)
		{
			bool flag = false;
			if (!m_Initialized)
			{
				flag = flag || Initialize();
			}
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				flag = RefreshClaimTypeByShadowEncodingScheme(manager, flag);
				flag = RefreshTrustedClaimTypeByShadowEncodingScheme(manager, flag);
			}
			else
			{
				foreach (SPClaimProviderDefinition claimProvider in manager.ClaimProviders)
				{
					if (!claimProvider.IsEnabled)
					{
						continue;
					}
					string[] array = claimProvider.ClaimProvider.ClaimTypes();
					foreach (string value in array)
					{
						if (!m_EncodingScheme.ContainsValue(value) && AddValueToScheme(value))
						{
							flag = true;
						}
					}
				}
				foreach (SPTrustedClaimProvider trustedClaimProvider in manager.TrustedClaimProviders)
				{
					string[] array2 = trustedClaimProvider.ClaimTypes();
					foreach (string value2 in array2)
					{
						if (!m_EncodingScheme.ContainsValue(value2) && AddValueToScheme(value2))
						{
							flag = true;
						}
					}
				}
			}
			return flag;
		}

		public bool IsClaimTypeRegistered(string claimType)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (string.IsNullOrEmpty(claimType))
			{
				throw new ArgumentException(null, "claimType");
			}
			return IsValueInScheme(claimType);
		}

		public bool IsEncodingCharacterAssigned(char encodingCharacter)
		{
			return IsKeyInScheme(encodingCharacter);
		}

		public bool IsEncodingCharacterValid(char encodingCharacter)
		{
			return IsValidKey(encodingCharacter);
		}

		public void AddEncodingForClaimType(char encodingCharacter, string claimType)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (string.IsNullOrEmpty(claimType))
			{
				throw new ArgumentException(null, "claimType");
			}
			if (IsEncodingCharacterAssigned(encodingCharacter))
			{
				throw new ArgumentException(null, "encodingCharacter");
			}
			if (!IsEncodingCharacterValid(encodingCharacter))
			{
				throw new ArgumentException(null, "encodingCharacter");
			}
			AddValueToScheme(encodingCharacter, claimType);
		}
	}

	internal sealed class ClaimsValueTypeEncoding : Encoding
	{
		private static readonly Guid ClaimEncodingManagerPerfKillSwitch = new Guid("B024AFE6-F07D-4231-A6EA-E43C1F3547AE");

		public static Dictionary<char, string> BasicClaimValueTypes
		{
			get
			{
				Dictionary<char, string> dictionary = new Dictionary<char, string>();
				dictionary.Add('!', SPClaimValueTypes.Base64Binary);
				dictionary.Add('"', SPClaimValueTypes.Boolean);
				dictionary.Add('#', SPClaimValueTypes.Date);
				dictionary.Add('$', SPClaimValueTypes.Datetime);
				dictionary.Add('%', SPClaimValueTypes.DaytimeDuration);
				dictionary.Add('&', SPClaimValueTypes.Double);
				dictionary.Add('\'', SPClaimValueTypes.DsaKeyValue);
				dictionary.Add('(', SPClaimValueTypes.HexBinary);
				dictionary.Add(')', SPClaimValueTypes.Integer);
				dictionary.Add('*', SPClaimValueTypes.KeyInfo);
				dictionary.Add('+', SPClaimValueTypes.Rfc822Name);
				dictionary.Add('-', SPClaimValueTypes.RsaKeyValue);
				dictionary.Add('.', SPClaimValueTypes.String);
				dictionary.Add('/', SPClaimValueTypes.Time);
				dictionary.Add('0', SPClaimValueTypes.X500Name);
				dictionary.Add('1', SPClaimValueTypes.YearMonthDuration);
				return dictionary;
			}
		}

		public ClaimsValueTypeEncoding()
		{
		}

		internal ClaimsValueTypeEncoding(bool initialize)
			: base(initialize)
		{
		}

		private bool RefreshTrustedClaimValueTypesByShadowEncodingScheme(SPClaimProviderManager manager)
		{
			bool result = false;
			foreach (SPTrustedClaimProvider trustedClaimProvider in manager.TrustedClaimProviders)
			{
				string[] array = trustedClaimProvider.ClaimValueTypes();
				foreach (string value in array)
				{
					if (!m_ShadowEncodingScheme.ContainsValue(value) && AddValueToScheme(value))
					{
						result = true;
					}
				}
			}
			return result;
		}

		private bool RefreshClaimValueTypesByShadowEncodingScheme(SPClaimProviderManager manager)
		{
			bool result = false;
			foreach (SPClaimProviderDefinition claimProvider in manager.ClaimProviders)
			{
				if (!claimProvider.IsEnabled)
				{
					continue;
				}
				string[] array = claimProvider.ClaimProvider.ClaimValueTypes();
				foreach (string value in array)
				{
					if (!m_ShadowEncodingScheme.ContainsValue(value) && AddValueToScheme(value))
					{
						result = true;
					}
				}
			}
			return result;
		}

		public override bool Initialize()
		{
			bool flag = false;
			foreach (KeyValuePair<char, string> basicClaimValueType in BasicClaimValueTypes)
			{
				if (AddValueToScheme(basicClaimValueType.Key, basicClaimValueType.Value))
				{
					flag = true;
				}
			}
			return flag || base.Initialize();
		}

		public override bool Refresh(SPClaimProviderManager manager)
		{
			bool flag = false;
			if (!m_Initialized)
			{
				flag = flag || Initialize();
			}
			if (!SPKillSwitch.IsActivated(ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
			{
				flag = flag || RefreshClaimValueTypesByShadowEncodingScheme(manager) || RefreshTrustedClaimValueTypesByShadowEncodingScheme(manager);
			}
			else
			{
				foreach (SPClaimProviderDefinition claimProvider in manager.ClaimProviders)
				{
					if (!claimProvider.IsEnabled)
					{
						continue;
					}
					string[] array = claimProvider.ClaimProvider.ClaimValueTypes();
					foreach (string value in array)
					{
						if (!m_EncodingScheme.ContainsValue(value) && AddValueToScheme(value))
						{
							flag = true;
						}
					}
				}
				foreach (SPTrustedClaimProvider trustedClaimProvider in manager.TrustedClaimProviders)
				{
					string[] array2 = trustedClaimProvider.ClaimValueTypes();
					foreach (string value2 in array2)
					{
						if (!m_EncodingScheme.ContainsValue(value2) && AddValueToScheme(value2))
						{
							flag = true;
						}
					}
				}
			}
			return flag;
		}
	}

	internal const string ObjectName = "ClaimEncodingManager";

	private const char ClaimEncodingSeperator = '|';

	private const int MaxEncodedClaimSize = 500;

	[Persisted]
	private ClaimsTypeEncoding m_ClaimTypeEncoding;

	[Persisted]
	private ClaimsValueTypeEncoding m_ClaimValueTypeEncoding;

	private static SPClaimEncodingManager s_LocalInstance;

	public static SPClaimEncodingManager Local
	{
		get
		{
			SPClaimEncodingManager sPClaimEncodingManager = s_LocalInstance;
			if (null == sPClaimEncodingManager)
			{
				sPClaimEncodingManager = (s_LocalInstance = GetCurrentEncodingManager());
			}
			return sPClaimEncodingManager;
		}
	}

	private ClaimsTypeEncoding ClaimsTypeEncodingObject => m_ClaimTypeEncoding;

	private ClaimsValueTypeEncoding ClaimsValueTypeEncodingObject => m_ClaimValueTypeEncoding;

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	Guid IBackupRestore.Id
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return base.Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			base.Id = value;
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return Name;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			Name = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPClaimEncodingManager()
	{
	}

	internal SPClaimEncodingManager(SPPersistedObject parent)
		: base("ClaimEncodingManager", parent)
	{
		m_ClaimTypeEncoding = new ClaimsTypeEncoding(initialize: true);
		m_ClaimValueTypeEncoding = new ClaimsValueTypeEncoding(initialize: true);
	}

	private static bool IsClaimValueEncodable(string claimValue, int maxLength)
	{
		bool result = true;
		if (Encoding.EncodeForFormsClaimsSafety(claimValue).Length > maxLength)
		{
			result = false;
		}
		return result;
	}

	private static string EncodeClaimValue(string claimValue, int maxLength)
	{
		string text = Encoding.EncodeForFormsClaimsSafety(claimValue);
		if (text.Length > maxLength)
		{
			throw new ArgumentException(null, "claimValue");
		}
		return text;
	}

	private static bool TryEncodeClaimValue(string claimValue, int maxLength, out string encodedClaimValue)
	{
		bool flag = false;
		encodedClaimValue = null;
		try
		{
			if (claimValue == null)
			{
				return false;
			}
			encodedClaimValue = Encoding.EncodeForFormsClaimsSafety(claimValue);
			if (encodedClaimValue.Length > maxLength)
			{
				encodedClaimValue = null;
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string DecodeClaimValue(string encodedValue)
	{
		return Encoding.DecodeForFormsClaimsSafety(encodedValue);
	}

	private static bool IsOriginalIssuerEncodable(string originalIssuer)
	{
		return SPOriginalIssuers.IsValidIssuer(originalIssuer);
	}

	private static void EncodeOriginalIssuer(string originalIssuer, out char originalIssuerIndex, out string originalIssuerEncoded)
	{
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(originalIssuer);
		originalIssuerEncoded = string.Empty;
		switch (issuerType)
		{
		case SPOriginalIssuerType.SecurityTokenService:
		case SPOriginalIssuerType.Windows:
			originalIssuerEncoded = string.Empty;
			break;
		case SPOriginalIssuerType.ClaimProvider:
		case SPOriginalIssuerType.Forms:
		case SPOriginalIssuerType.TrustedProvider:
			originalIssuerEncoded = SPOriginalIssuers.GetIssuerIdentifier(originalIssuer);
			break;
		default:
			throw new ArgumentException(null, "originalIssuer");
		}
		originalIssuerIndex = (char)issuerType;
	}

	private static bool TryEncodeOriginalIssuer(string originalIssuer, out char originalIssuerIndex, out string originalIssuerEncoded)
	{
		bool flag = false;
		originalIssuerEncoded = string.Empty;
		originalIssuerIndex = ' ';
		try
		{
			if (string.IsNullOrEmpty(originalIssuer))
			{
				return false;
			}
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(originalIssuer);
			originalIssuerEncoded = string.Empty;
			switch (issuerType)
			{
			case SPOriginalIssuerType.SecurityTokenService:
			case SPOriginalIssuerType.Windows:
				originalIssuerEncoded = string.Empty;
				originalIssuerIndex = (char)issuerType;
				return true;
			case SPOriginalIssuerType.ClaimProvider:
			case SPOriginalIssuerType.Forms:
			case SPOriginalIssuerType.TrustedProvider:
				originalIssuerEncoded = SPOriginalIssuers.GetIssuerIdentifier(originalIssuer);
				originalIssuerIndex = (char)issuerType;
				return true;
			default:
				return false;
			}
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string DecodeOriginalIssuer(char originalIssuerIndex, string originalIssuerEncoded)
	{
		return SPOriginalIssuers.Format((SPOriginalIssuerType)originalIssuerIndex, originalIssuerEncoded);
	}

	private static SPClaimEncodingManager GetCurrentEncodingManager()
	{
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		SPSecurityTokenService local2 = SPSecurityTokenService.Local;
		if (null == local2)
		{
			throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject"));
		}
		SPClaimEncodingManager sPClaimEncodingManager = local.GetObject("ClaimEncodingManager", local2.Id, typeof(SPClaimEncodingManager)) as SPClaimEncodingManager;
		if (null == sPClaimEncodingManager)
		{
			throw new InvalidOperationException(SPResource.GetString("NoClaimEncodingManagerObject"));
		}
		return sPClaimEncodingManager;
	}

	public static IEnumerable<KeyValuePair<char, string>> GetClaimTypeEncodings()
	{
		SPClaimEncodingManager local = Local;
		return local.ClaimsTypeEncodingObject.GetEncodings();
	}

	public static void AddEncodingForClaimType(char encodingCharacter, string claimType)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrEmpty(claimType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "claimType");
		}
		SPClaimEncodingManager local = Local;
		local.ClaimsTypeEncodingObject.AddEncodingForClaimType(encodingCharacter, claimType);
	}

	public static char GetEncodingForClaimType(string claimType)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrEmpty(claimType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "claimType");
		}
		SPClaimEncodingManager local = Local;
		int num = local.ClaimsTypeEncodingObject.EncodeValue(claimType);
		if (-1 == num)
		{
			throw new ArgumentException(null, "claimType");
		}
		return (char)num;
	}

	public static string GetClaimTypeForEncoding(char encodingValue)
	{
		SPClaimEncodingManager local = Local;
		return local.ClaimsTypeEncodingObject.DecodeValue(encodingValue);
	}

	public static bool IsClaimEncodable(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return IsClaimEncodable(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	public static bool IsClaimEncodable(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		bool flag = true;
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (claimValue == null)
		{
			throw new ArgumentNullException("claimValue");
		}
		if (claimValueType == null)
		{
			throw new ArgumentNullException("claimValueType");
		}
		if (claimOriginalIssuer == null)
		{
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		SPClaimEncodingManager local = Local;
		if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType))
		{
			return false;
		}
		if (SPClaimTypes.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", claimType))
		{
			return false;
		}
		if (SPClaimTypes.Equals(SPClaimTypes.ProviderUserKey, claimType))
		{
			return false;
		}
		if (-1 == local.ClaimsTypeEncodingObject.EncodeValue(claimType) || -1 == local.ClaimsValueTypeEncodingObject.EncodeValue(claimValueType) || !IsOriginalIssuerEncodable(claimOriginalIssuer))
		{
			return false;
		}
		EncodeOriginalIssuer(claimOriginalIssuer, out var originalIssuerIndex, out var originalIssuerEncoded);
		int maxLength = CalculateMaximumEncodedClaimValueSize(originalIssuerIndex, originalIssuerEncoded);
		return IsClaimValueEncodable(claimValue, maxLength);
	}

	public static string EncodeClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return EncodeClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	public static string EncodeClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType))
		{
			throw new ArgumentException(null, "claimType");
		}
		if (SPClaimTypes.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", claimType))
		{
			throw new ArgumentException(null, "claimType");
		}
		if (claimValue == null)
		{
			throw new ArgumentNullException("claimValue");
		}
		if (claimValueType == null)
		{
			throw new ArgumentNullException("claimValueType");
		}
		if (claimOriginalIssuer == null)
		{
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		string text = null;
		if (SPClaimProviderManager.IsIdentityClaim(claimType, claimOriginalIssuer))
		{
			return ConvertClaimToMembership(claimType, claimValue, claimValueType, claimOriginalIssuer);
		}
		return ConvertClaimToRole(claimType, claimValue, claimValueType, claimOriginalIssuer);
	}

	public static SPClaim DecodeClaim(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (!IsEncodedClaim(value))
		{
			throw new ArgumentException(null, "value");
		}
		SPClaim sPClaim = null;
		string accountName = SPUtility.GetAccountName(value);
		return DecodeClaimFromFormsSuffix(accountName);
	}

	public static string EncodeClaimIntoFormsSuffix(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		int num = -1;
		int num2 = -1;
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (claimValue == null)
		{
			throw new ArgumentNullException("claimValue");
		}
		if (claimValueType == null)
		{
			throw new ArgumentNullException("claimValueType");
		}
		if (claimOriginalIssuer == null)
		{
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		SPClaimEncodingManager local = Local;
		if (-1 == (num = local.ClaimsTypeEncodingObject.EncodeValue(claimType)))
		{
			throw new ArgumentException(null, "claimType: " + claimType);
		}
		if (-1 == (num2 = local.ClaimsValueTypeEncodingObject.EncodeValue(claimValueType)))
		{
			throw new ArgumentException(null, "claimValueType: " + claimValueType);
		}
		string text = null;
		int num3 = 48;
		char originalIssuerIndex = '0';
		string originalIssuerEncoded = null;
		EncodeOriginalIssuer(claimOriginalIssuer, out originalIssuerIndex, out originalIssuerEncoded);
		int maxLength = CalculateMaximumEncodedClaimValueSize(originalIssuerIndex, originalIssuerEncoded);
		string value = EncodeClaimValue(claimValue, maxLength);
		StringBuilder stringBuilder = new StringBuilder("");
		stringBuilder.Append((char)num3);
		stringBuilder.Append((char)num);
		stringBuilder.Append((char)num2);
		stringBuilder.Append(originalIssuerIndex);
		if (!string.IsNullOrEmpty(originalIssuerEncoded))
		{
			stringBuilder.Append('|');
			stringBuilder.Append(originalIssuerEncoded);
		}
		stringBuilder.Append('|');
		stringBuilder.Append(value);
		text = stringBuilder.ToString();
		return text.ToLowerInvariant();
	}

	public bool TryToEncodeClaimIntoFormsSuffix(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer, out string encodeClaimIntoFormsSuffix)
	{
		bool flag = false;
		encodeClaimIntoFormsSuffix = null;
		try
		{
			if (claimType == null)
			{
				return false;
			}
			if (claimValue == null)
			{
				return false;
			}
			if (claimValueType == null)
			{
				return false;
			}
			if (claimOriginalIssuer == null)
			{
				return false;
			}
			if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType) || SPClaimTypes.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", claimType) || SPClaimTypes.Equals(SPClaimTypes.ProviderUserKey, claimType))
			{
				return false;
			}
			int num = ClaimsTypeEncodingObject.EncodeValue(claimType);
			int num2 = ClaimsValueTypeEncodingObject.EncodeValue(claimValueType);
			char originalIssuerIndex = '0';
			string originalIssuerEncoded = null;
			if (-1 == num || -1 == num2)
			{
				return false;
			}
			if (!TryEncodeOriginalIssuer(claimOriginalIssuer, out originalIssuerIndex, out originalIssuerEncoded))
			{
				return false;
			}
			int num3 = 48;
			int maxLength = CalculateMaximumEncodedClaimValueSize(originalIssuerIndex, originalIssuerEncoded);
			string encodedClaimValue = null;
			if (!TryEncodeClaimValue(claimValue, maxLength, out encodedClaimValue))
			{
				return false;
			}
			StringBuilder stringBuilder = new StringBuilder("");
			stringBuilder.Append((char)num3);
			stringBuilder.Append((char)num);
			stringBuilder.Append((char)num2);
			stringBuilder.Append(originalIssuerIndex);
			if (!string.IsNullOrEmpty(originalIssuerEncoded))
			{
				stringBuilder.Append('|');
				stringBuilder.Append(originalIssuerEncoded);
			}
			stringBuilder.Append('|');
			stringBuilder.Append(encodedClaimValue);
			encodeClaimIntoFormsSuffix = stringBuilder.ToString();
			encodeClaimIntoFormsSuffix = encodeClaimIntoFormsSuffix.ToLowerInvariant();
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static bool IsFormsEncodedClaimSafeCharacter(char character)
	{
		bool flag = SPClaim.IsClaimXmlSafeCharacter(character);
		if (flag && (character == ':' || character == ',' || character == ';' || character == '|' || char.IsControl(character)))
		{
			flag = false;
		}
		return flag;
	}

	public static bool IsEncodedClaim(string value)
	{
		bool result = true;
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		string providerName = SPUtility.GetProviderName(value);
		if (!string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase) && !string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
		{
			result = false;
		}
		else
		{
			string accountName = SPUtility.GetAccountName(value);
			if (string.IsNullOrEmpty(accountName))
			{
				result = false;
			}
		}
		return result;
	}

	internal static bool IsEncodedClaimUser(string value)
	{
		bool result = false;
		string providerName = SPUtility.GetProviderName(value);
		if (string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	internal static bool IsEncodedClaimNonUser(string value)
	{
		bool flag = true;
		if (value == null)
		{
			return false;
		}
		string providerName = SPUtility.GetProviderName(value);
		if (!string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string accountName = SPUtility.GetAccountName(value);
		if (string.IsNullOrEmpty(accountName))
		{
			return false;
		}
		return true;
	}

	public static SPClaim DecodeClaimFromFormsSuffix(string encodedValue)
	{
		if (encodedValue == null)
		{
			throw new ArgumentNullException("encodedValue");
		}
		if (encodedValue.Length < 6)
		{
			throw new ArgumentException(null, "encodedValue");
		}
		if (encodedValue[4] != '|')
		{
			throw new ArgumentException(null, "encodedValue");
		}
		string text = encodedValue.Substring(5);
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException(null, "encodedValue");
		}
		int num = text.IndexOf('|');
		string originalIssuerEncoded = null;
		string encodedValue2 = text;
		if (num != -1)
		{
			originalIssuerEncoded = text.Substring(0, num);
			encodedValue2 = text.Substring(num + 1);
		}
		else if (encodedValue[3] != 'w' && encodedValue[3] != 's')
		{
			throw new ArgumentException(null, "encodedValue");
		}
		SPClaimEncodingManager local = Local;
		string type = local.ClaimsTypeEncodingObject.DecodeValue(encodedValue[1]);
		string valueType = local.ClaimsValueTypeEncodingObject.DecodeValue(encodedValue[2]);
		string originalIssuer = DecodeOriginalIssuer(encodedValue[3], originalIssuerEncoded);
		string value = DecodeClaimValue(encodedValue2);
		return new SPClaim(type, value, valueType, originalIssuer);
	}

	public static bool TryDecodeClaimFromFormsSuffix(string encodedValue, out SPClaim decodedClaim)
	{
		bool result = false;
		decodedClaim = null;
		try
		{
			if (encodedValue == null)
			{
				return result;
			}
			if (encodedValue.Length < 6)
			{
				return result;
			}
			if (encodedValue[4] != '|')
			{
				return result;
			}
			string text = encodedValue.Substring(5);
			if (string.IsNullOrEmpty(text))
			{
				return result;
			}
			int num = text.IndexOf('|');
			string originalIssuerEncoded = null;
			string encodedValue2 = text;
			if (num != -1)
			{
				originalIssuerEncoded = text.Substring(0, num);
				encodedValue2 = text.Substring(num + 1);
			}
			else if (encodedValue[3] != 'w' && encodedValue[3] != 's')
			{
				return result;
			}
			SPClaimEncodingManager local = Local;
			string type = local.ClaimsTypeEncodingObject.DecodeValue(encodedValue[1]);
			string valueType = local.ClaimsValueTypeEncodingObject.DecodeValue(encodedValue[2]);
			string originalIssuer = DecodeOriginalIssuer(encodedValue[3], originalIssuerEncoded);
			string value = DecodeClaimValue(encodedValue2);
			decodedClaim = new SPClaim(type, value, valueType, originalIssuer);
			result = true;
		}
		catch (Exception ex)
		{
			result = false;
			decodedClaim = null;
			ULS.SendTraceTag(25031184u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Exception in TryDecodeClaimFromFormsSuffix. Exception: '{0}'.", ex);
		}
		return result;
	}

	public static string ConvertClaimToMembership(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		string result = null;
		string text = EncodeClaimIntoFormsSuffix(claimType, claimValue, claimValueType, claimOriginalIssuer);
		if (text != null)
		{
			result = SPUtility.FormatAccountName("i", text);
		}
		return result;
	}

	public static string ConvertClaimToRole(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		string result = null;
		string text = EncodeClaimIntoFormsSuffix(claimType, claimValue, claimValueType, claimOriginalIssuer);
		if (text != null)
		{
			result = SPUtility.FormatAccountName("c", text);
		}
		return result;
	}

	public static int CalculateMaximumEncodedClaimValueSize(char claimOriginalIssuerIndex, string claimOriginalIssuerEncoded)
	{
		int num = 2;
		if ('w' == claimOriginalIssuerIndex || 's' == claimOriginalIssuerIndex)
		{
			num = 1;
		}
		return 494 - num - claimOriginalIssuerEncoded.Length;
	}

	public void Refresh(SPClaimProviderManager claimProviderManager)
	{
		m_ClaimTypeEncoding.Refresh(claimProviderManager);
		m_ClaimValueTypeEncoding.Refresh(claimProviderManager);
		Update();
	}

	internal bool RefreshWithoutUpdate(SPClaimProviderManager claimProviderManager)
	{
		return m_ClaimTypeEncoding.Refresh(claimProviderManager) || m_ClaimValueTypeEncoding.Refresh(claimProviderManager);
	}

	internal bool Initialize()
	{
		return m_ClaimTypeEncoding.Initialize() || m_ClaimValueTypeEncoding.Initialize();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("ClaimEncodingManagerTypeName"));
		sPBackupRestoreObject.Information.SetParameter("SPDescription", string.Empty);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		args.CurrentProgress = 50;
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		SPClaimEncodingManager sPClaimEncodingManager = args.Self.IBackupRestore as SPClaimEncodingManager;
		SPClaimEncodingManager local2 = Local;
		bool result = true;
		if (local2 == null)
		{
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRClaimsEncodingManagerNotFound"));
			args.ChangePersistedObjectParentId(local.Id);
			sPClaimEncodingManager.Update();
		}
		else
		{
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRClaimsEncodingManagerFoundAndOverwritten"));
			args.MergeSPPersistedObjectState(local2);
			local2.Update();
		}
		args.CurrentProgress = 100;
		return result;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}

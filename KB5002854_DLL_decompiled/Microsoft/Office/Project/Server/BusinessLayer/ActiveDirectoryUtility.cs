using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ActiveDirectoryUtility
{
	public enum AdObjectValidationResult
	{
		OK,
		ActiveDirectoryFailedToResolve,
		OutsideDistinguishedNameFilter
	}

	private class ActiveDirectoryMembershipQuery
	{
		private enum QueryType
		{
			DistinguishedName,
			Sid
		}

		private class ADObjectQuery
		{
			public QueryType Type;

			public string Value;
		}

		private class ADQueryBatch
		{
			public string fqdn;

			public ICollection<string> distinguishedNames;

			public ICollection<string> sids;

			public string filter;
		}

		private const int _maxQueryBatchSize = 300;

		private const int _maxFilterSize = 102400;

		private const int _searcherPageSize = 1000;

		private IPlatformContext _context;

		private IEnumerable<string> _groupDistinguishedNames;

		private string _distinguishedNameFilter;

		private string _userAccountPropertyName;

		private ConcurrentBag<ActiveDirectoryUser> _users = new ConcurrentBag<ActiveDirectoryUser>();

		private ConcurrentDictionary<string, bool> _batchedObjects = new ConcurrentDictionary<string, bool>();

		private ConcurrentDictionary<string, bool> _queriedObjects = new ConcurrentDictionary<string, bool>();

		private ConcurrentDictionary<string, ConcurrentQueue<ADObjectQuery>> _queryQueuesByFqdn = new ConcurrentDictionary<string, ConcurrentQueue<ADObjectQuery>>();

		private DomainResolver _domainResolver;

		private SidResolver _sidResolver;

		private Guid _correlationUid;

		private bool UseOnlineUPN => !string.IsNullOrEmpty(_distinguishedNameFilter);

		private IEnumerable<ADQueryBatch> Batches
		{
			get
			{
				while (true)
				{
					List<string> distinguishedNames = new List<string>();
					List<string> sids = new List<string>();
					StringBuilder filter = new StringBuilder();
					filter.Append("(|");
					KeyValuePair<string, ConcurrentQueue<ADObjectQuery>> domainQueueEntry = _queryQueuesByFqdn.OrderBy((KeyValuePair<string, ConcurrentQueue<ADObjectQuery>> dq) => dq.Value.Count).Last();
					ConcurrentQueue<ADObjectQuery> domainQueue = domainQueueEntry.Value;
					if (!domainQueue.Any())
					{
						break;
					}
					ADObjectQuery result;
					while (distinguishedNames.Count < 300 && domainQueue.TryDequeue(out result))
					{
						string text = ((result.Type != QueryType.DistinguishedName) ? ("(objectSid=" + Utility.EscapeForLdapFilter(result.Value) + ")") : ("(distinguishedName=" + Utility.EscapeForLdapFilter(result.Value) + ")"));
						if (filter.Length + text.Length > 102400)
						{
							_context.Error.SendTraceTag(1451350u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Hit max AD filter length of {0} constructing an ADQueryBatch", 102400);
							domainQueue.Enqueue(result);
							break;
						}
						if (_batchedObjects.TryAdd(result.Value, value: true))
						{
							if (result.Type == QueryType.DistinguishedName)
							{
								distinguishedNames.Add(result.Value);
							}
							else
							{
								sids.Add(result.Value);
							}
							filter.Append(text);
						}
					}
					filter.Append(")");
					if (distinguishedNames.Any() || sids.Any())
					{
						yield return new ADQueryBatch
						{
							fqdn = domainQueueEntry.Key,
							distinguishedNames = distinguishedNames,
							sids = sids,
							filter = filter.ToString()
						};
						continue;
					}
					break;
				}
			}
		}

		public ActiveDirectoryMembershipQuery(IPlatformContext context, IEnumerable<string> groupDistinguishedNames, string distinguishedNameFilter, DomainResolver domainResolver, SidResolver sidResolver)
		{
			_context = context;
			_groupDistinguishedNames = groupDistinguishedNames;
			_distinguishedNameFilter = distinguishedNameFilter;
			_domainResolver = domainResolver;
			_sidResolver = sidResolver;
			_correlationUid = ULS.CorrelationGetVisibleID();
			if (UseOnlineUPN)
			{
				_userAccountPropertyName = "msonline-UserPrincipalName";
				_context.Error.SendTraceTag(1451346u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AD Sync: SPO operation - using UserAccountPropertyName '{0}'", _userAccountPropertyName);
			}
			else
			{
				_userAccountPropertyName = "samAccountName";
				_context.Error.SendTraceTag(1451347u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AD Sync: On-prem operation - using SamAccountName");
			}
		}

		public Dictionary<Guid, ActiveDirectoryUser> GetMembers()
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ActiveDirectoryMembershipQuery::GetMembers, AD Groups={0}", new object[1] { string.Join(" ", _groupDistinguishedNames) }), (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				foreach (string groupDistinguishedName in _groupDistinguishedNames)
				{
					AddToQueryQueue(QueryType.DistinguishedName, groupDistinguishedName);
				}
				ProcessQueryQueue();
				ConvertUserNames();
				return _users.ToDictionary((ActiveDirectoryUser u) => u.AdGuid);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private void ProcessQueryQueue()
		{
			_context.Error.SendTraceTag(1451348u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Entered ActiveDirectoryUtility::ProcessQueryQueue");
			while (_queryQueuesByFqdn.Values.Any((ConcurrentQueue<ADObjectQuery> q) => !q.IsEmpty))
			{
				_context.Error.SendTraceTag(1451349u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Started parallel query operation");
				Parallel.ForEach(Batches, QueryForDirectoryObjectBatch);
			}
		}

		private void QueryForDirectoryObjectBatch(ADQueryBatch objectQuery)
		{
			ULS.CorrelationStart(_correlationUid);
			using (DirectoryEntry searchRoot = Utility.GetDirectoryEntry(objectQuery.fqdn, "", useGC: false))
			{
				using DirectorySearcher directorySearcher = new DirectorySearcher(searchRoot);
				string text = "(|(samAccountType=" + 268435456 + ")(samAccountType=" + 268435457 + ")(samAccountType=" + 536870912 + ")(samAccountType=" + 536870913 + ")(samAccountType=" + 805306368 + "))";
				directorySearcher.Filter = "(&" + text + objectQuery.filter + ")";
				directorySearcher.PropertiesToLoad.AddRange(new string[8] { "objectGuid", "cn", "displayName", "mail", "department", _userAccountPropertyName, "samAccountType", "member;range=0-*" });
				if (objectQuery.sids.Any())
				{
					directorySearcher.PropertiesToLoad.Add("objectSid");
				}
				directorySearcher.SizeLimit = 2147483646;
				directorySearcher.PageSize = 1000;
				directorySearcher.Asynchronous = true;
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				_context.Error.SendTraceTag(1451351u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Querying for AD objects from domain {0} ({1} DNs, {2} SIDs)", objectQuery.fqdn, objectQuery.distinguishedNames.Count, objectQuery.sids.Count);
				foreach (SearchResult item2 in directorySearcher.FindAll())
				{
					string distinguishedNameFromSearchPath = Utility.GetDistinguishedNameFromSearchPath(item2);
					list.Add(distinguishedNameFromSearchPath);
					if (objectQuery.sids.Any())
					{
						try
						{
							string item = new SecurityIdentifier(item2.GetSingleValue<byte[]>("objectSid"), 0).ToString();
							list2.Add(item);
						}
						catch (Exception ex)
						{
							_context.Error.SendTraceTag(2883658u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to parse SID returned from AD for DN {0}.  {1}", PIIUtility.FormatForPIIScrub(distinguishedNameFromSearchPath), ex);
						}
					}
					if (!_queriedObjects.TryAdd(distinguishedNameFromSearchPath, value: true))
					{
						continue;
					}
					if (!Utility.IsWithinDistinguishedNameFilter(distinguishedNameFromSearchPath, _distinguishedNameFilter))
					{
						_context.Error.SendTraceTag(1644163u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "*NOT* processing AD object '{0}' because it is outside of the distinguished name filter", PIIUtility.FormatForPIIScrub(distinguishedNameFromSearchPath));
						continue;
					}
					SamAccountType singleValue = (SamAccountType)item2.GetSingleValue<int>("samAccountType");
					if (singleValue == SamAccountType.User)
					{
						ProcessUser(item2, objectQuery.fqdn);
					}
					else if (singleValue.IsGroup())
					{
						ProcessGroup(item2);
					}
				}
				string[] array = (from member in objectQuery.distinguishedNames.Except(list).Union(objectQuery.sids.Except(list2))
					select "'" + member + "'").ToArray();
				if (array.Any())
				{
					_context.Error.SendTraceTag(1451352u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Group members not found or filtered out: ({0}) {1}", array.Length, PIIUtility.FormatForPIIScrub(string.Join(", ", array)));
				}
			}
			ULS.CorrelationEnd();
		}

		private void ProcessUser(SearchResult searchResult, string fqdn)
		{
			string displayNameWithFallbackToCN = Utility.GetDisplayNameWithFallbackToCN(searchResult);
			string singleValue = searchResult.GetSingleValue<string>(_userAccountPropertyName);
			string singleValue2 = searchResult.GetSingleValue<string>("mail");
			Guid guid = new Guid(searchResult.GetSingleValue<byte[]>("objectGuid"));
			string singleValue3 = searchResult.GetSingleValue<string>("department");
			string distinguishedNameFromSearchPath = Utility.GetDistinguishedNameFromSearchPath(searchResult);
			if (string.IsNullOrWhiteSpace(singleValue))
			{
				_context.Error.SendTraceTag(2422680u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Ignoring user with AD guid {0}, display name {1} because the account field is empty.", guid, PIIUtility.FormatForPIIScrub(displayNameWithFallbackToCN));
				return;
			}
			ActiveDirectoryUser item = new ActiveDirectoryUser(displayNameWithFallbackToCN, singleValue, singleValue2, guid, singleValue3, distinguishedNameFromSearchPath, fqdn);
			_context.Error.SendTraceTag(1451353u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Retrieved user with AD guid {0}, display name '{1}', user account '{2}', email address '{3}', department '{4}'", guid, PIIUtility.FormatForPIIScrub(displayNameWithFallbackToCN), PIIUtility.FormatForPIIScrub(singleValue), PIIUtility.FormatForPIIScrub(singleValue2), PIIUtility.FormatForPIIScrub(singleValue3));
			_users.Add(item);
		}

		private void ProcessGroup(SearchResult searchResult)
		{
			string distinguishedNameFromSearchPath = Utility.GetDistinguishedNameFromSearchPath(searchResult);
			string displayNameWithFallbackToCN = Utility.GetDisplayNameWithFallbackToCN(searchResult);
			_context.Error.SendTraceTag(1451354u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Processing group members for {0}, display name {1}", PIIUtility.FormatForPIIScrub(distinguishedNameFromSearchPath), PIIUtility.FormatForPIIScrub(displayNameWithFallbackToCN));
			while (true)
			{
				string text = (from name in searchResult.Properties.PropertyNames.OfType<string>()
					where name.StartsWith("member;", StringComparison.OrdinalIgnoreCase)
					select name).FirstOrDefault();
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				foreach (string value in searchResult.GetValues<string>(text))
				{
					if (Utility.IsForeignSecurityPrincipal(value))
					{
						string item = Utility.GetRelativeDistinguishedNames(value).First().Item2;
						AddToQueryQueue(QueryType.Sid, item);
					}
					else
					{
						AddToQueryQueue(QueryType.DistinguishedName, value);
					}
				}
				if (text.EndsWith("*", StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				int num = int.Parse(text.Substring(text.LastIndexOf("-", StringComparison.OrdinalIgnoreCase) + 1), CultureInfo.InvariantCulture) + 1;
				using DirectoryEntry searchRoot = Utility.GetDirectoryEntry(Utility.GetFqdnFromDistinguishedName(distinguishedNameFromSearchPath), "", useGC: false);
				using DirectorySearcher directorySearcher = new DirectorySearcher(searchRoot);
				directorySearcher.Filter = "(distinguishedName=" + Utility.EscapeForLdapFilter(distinguishedNameFromSearchPath) + ")";
				directorySearcher.PageSize = 1000;
				directorySearcher.Asynchronous = true;
				directorySearcher.PropertiesToLoad.Add(string.Format(CultureInfo.InvariantCulture, "member;range={0}-*", new object[1] { num }));
				_context.Error.SendTraceTag(1451355u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Querying for additional group members {0}, range {1}+", PIIUtility.FormatForPIIScrub(distinguishedNameFromSearchPath), num);
				searchResult = directorySearcher.FindOne();
			}
		}

		private void AddToQueryQueue(QueryType queryType, string value)
		{
			string text = null;
			switch (queryType)
			{
			case QueryType.DistinguishedName:
				text = Utility.GetFqdnFromDistinguishedName(value);
				break;
			case QueryType.Sid:
				text = _sidResolver.GetFqdnFromSid(value);
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				_queryQueuesByFqdn.GetOrAdd(text, (string d) => new ConcurrentQueue<ADObjectQuery>()).Enqueue(new ADObjectQuery
				{
					Type = queryType,
					Value = value
				});
			}
			else
			{
				_context.Error.SendTraceTag(2883659u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to determine the fqdn for the AD object {0} (query type {1}).  This group member will be ignored.", value, queryType);
			}
		}

		private void ConvertUserNames()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			_context.Error.SendTraceTag(1451356u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Entered ActiveDirectoryUtility::ConvertUserNames");
			bool useClaimsAuthentication = _context.Site.WebApplication.UseClaimsAuthentication;
			string formsAuthenticationProviderName = ClaimsHelper.GetFormsAuthenticationProviderName(new Uri(_context.Site.Url), _context.UrlZone);
			string text = ((!string.IsNullOrEmpty(formsAuthenticationProviderName)) ? (formsAuthenticationProviderName + ":") : string.Empty);
			List<ActiveDirectoryUser> list = new List<ActiveDirectoryUser>();
			if (UseOnlineUPN)
			{
				foreach (ActiveDirectoryUser item in _users.Where((ActiveDirectoryUser u) => !string.IsNullOrEmpty(u.UserAccount)))
				{
					string text2 = text + item.UserAccount;
					if (useClaimsAuthentication)
					{
						text2 = ClaimsHelper.ConvertAccountFormat(text2);
					}
					item.UserAccount = text2;
				}
			}
			else
			{
				_domainResolver.BatchResolveServers(_users.Select((ActiveDirectoryUser u) => u.FullyQualifiedDomainName).Distinct(StringComparer.OrdinalIgnoreCase));
				foreach (ActiveDirectoryUser item2 in _users.Where((ActiveDirectoryUser u) => !string.IsNullOrEmpty(u.UserAccount)))
				{
					if (!_domainResolver.TryGetNetbiosDomain(item2.FullyQualifiedDomainName, out var netbiosDomain))
					{
						_context.Error.SendTraceTag(2883660u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to resolve the domain {0} for user {1}.  This group member will be ignored.", item2.FullyQualifiedDomainName, PIIUtility.FormatForPIIScrub(item2.UserAccount));
						list.Add(item2);
						continue;
					}
					string text3 = text + netbiosDomain + "\\" + item2.UserAccount.ToLowerInvariant();
					if (useClaimsAuthentication)
					{
						text3 = ClaimsHelper.ConvertAccountFormat(text3);
					}
					item2.UserAccount = text3;
				}
			}
			if (list.Any())
			{
				_users = new ConcurrentBag<ActiveDirectoryUser>(_users.Except(list));
			}
		}
	}

	private class DomainResolver
	{
		private ConcurrentDictionary<string, string> netbiosToFqdn = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private ConcurrentDictionary<string, string> fqdnToNetbios = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private IPSError _error;

		private Guid _correlationUid;

		public DomainResolver(IPlatformContext context)
		{
			_correlationUid = ULS.CorrelationGetVisibleID();
			_error = context.Error;
		}

		public void BatchResolveServers(IEnumerable<string> servers)
		{
			servers = servers.Distinct(StringComparer.OrdinalIgnoreCase).Except(netbiosToFqdn.Keys, StringComparer.OrdinalIgnoreCase).Except(fqdnToNetbios.Keys, StringComparer.OrdinalIgnoreCase)
				.ToArray();
			Parallel.ForEach(servers, ResolveServerTask);
		}

		public bool TryGetNetbiosDomain(string fqdn, out string netbiosDomain)
		{
			if (!fqdnToNetbios.ContainsKey(fqdn))
			{
				ResolveServer(fqdn);
			}
			return fqdnToNetbios.TryGetValue(fqdn, out netbiosDomain);
		}

		public bool TryGetFQDN(string netbiosDomain, out string fqdn)
		{
			if (!netbiosToFqdn.ContainsKey(netbiosDomain))
			{
				ResolveServer(netbiosDomain);
			}
			return netbiosToFqdn.TryGetValue(netbiosDomain, out fqdn);
		}

		private void ResolveServerTask(string server)
		{
			try
			{
				ULS.CorrelationStart(_correlationUid);
				ResolveServer(server);
			}
			finally
			{
				ULS.CorrelationEnd();
			}
		}

		private void ResolveServer(string server)
		{
			try
			{
				_error.SendTraceTag(2883661u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Querying for fqdn/netbios mapping of server {0}", server);
				string singleValue;
				using (DirectoryEntry de = Utility.GetDirectoryEntry(server, "RootDSE", useGC: false))
				{
					singleValue = de.GetSingleValue<string>("configurationNamingContext");
				}
				using DirectoryEntry searchRoot = Utility.GetDirectoryEntry(server, "CN=Partitions," + singleValue, useGC: false);
				using DirectorySearcher directorySearcher = new DirectorySearcher(searchRoot);
				if (server.IndexOf(".", StringComparison.OrdinalIgnoreCase) != -1)
				{
					directorySearcher.Filter = "(&(objectCategory=crossref)(netBiosName=*)(ncName=" + Utility.EscapeForLdapFilter(Utility.GetDistinguishedNameFromFqdn(server)) + "))";
				}
				else
				{
					directorySearcher.Filter = "(&(objectCategory=crossref)(ncName=*)(netBiosName=" + Utility.EscapeForLdapFilter(server) + "))";
				}
				directorySearcher.PropertiesToLoad.Add("ncName");
				directorySearcher.PropertiesToLoad.Add("netBiosName");
				bool flag = false;
				foreach (SearchResult item in directorySearcher.FindAll())
				{
					flag = true;
					string fqdnFromDistinguishedName = Utility.GetFqdnFromDistinguishedName(item.GetSingleValue<string>("ncName"));
					string text = item.GetSingleValue<string>("netBiosName").ToUpperInvariant();
					netbiosToFqdn[text] = fqdnFromDistinguishedName;
					fqdnToNetbios[fqdnFromDistinguishedName] = text;
				}
				if (!flag)
				{
					_error.SendTraceTag(2883662u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to determine fqdn/netbios mapping of server {0}.", server);
				}
			}
			catch (COMException ex)
			{
				_error.SendTraceTag(2883663u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to determine fqdn/netbios mapping of server {0}.  exception: {1}", server, ex);
			}
		}
	}

	private class SidResolver
	{
		private ConcurrentDictionary<string, string> _domainSidToFqdnMap = new ConcurrentDictionary<string, string>();

		private DomainResolver _domainResolver;

		private IPSError _error;

		public SidResolver(IPlatformContext context, DomainResolver domainResolver)
		{
			_error = context.Error;
			_domainResolver = domainResolver;
		}

		public string GetFqdnFromSid(string sid)
		{
			SecurityIdentifier securityIdentifier;
			try
			{
				securityIdentifier = new SecurityIdentifier(sid);
			}
			catch (Exception)
			{
				_error.SendTraceTag(2883664u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to parse SID '{0}'", sid);
				return string.Empty;
			}
			string key = securityIdentifier.AccountDomainSid.ToString();
			if (!_domainSidToFqdnMap.TryGetValue(key, out var value))
			{
				string netbiosDomain;
				try
				{
					NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
					netbiosDomain = nTAccount.ToString().Split('\\').First();
				}
				catch (IdentityNotMappedException ex2)
				{
					_error.SendTraceTag(2883665u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to convert the SID {0} into an NT account. {1}", sid, ex2);
					return string.Empty;
				}
				catch (SystemException ex3)
				{
					_error.SendTraceTag(2883666u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to convert the SID {0} into an NT account. {1}", sid, ex3);
					return string.Empty;
				}
				if (_domainResolver.TryGetFQDN(netbiosDomain, out value))
				{
					_domainSidToFqdnMap.TryAdd(key, value);
				}
			}
			return value;
		}
	}

	private static class Utility
	{
		private static readonly char[] _ldapFilterEscapeChars = new char[6] { '\\', '*', '(', ')', '/', '\0' };

		private static Lazy<Regex> s_distinguishedNameRegex = new Lazy<Regex>(delegate
		{
			string text = "( \\\\\" | \\\\, | [^\",] | (?<!\\\\)\" .*? (?<!\\\\)\" )+?";
			string pattern = "^ (( LDAP:// | GC:// ) ( .+ (?<!\\\\)/ )? )? (?<dn> (?<rdn> " + text + ") ((?<!\\\\), (?<rdn> " + text + "))* ) $";
			return new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace | RegexOptions.CultureInvariant);
		});

		public static string EscapeForLdapFilter(string str)
		{
			if (str.IndexOfAny(_ldapFilterEscapeChars) != -1)
			{
				str = str.Replace("\\", "\\5C").Replace("*", "\\2A").Replace("(", "\\28")
					.Replace(")", "\\29")
					.Replace("/", "\\2F")
					.Replace("\0", "\\00");
			}
			return str;
		}

		public static string BuildPathOctetString(byte[] bytes)
		{
			return string.Join(string.Empty, bytes.Select((byte b) => string.Format(CultureInfo.InvariantCulture, "{0:X2}", new object[1] { b })));
		}

		public static IEnumerable<Tuple<string, string>> GetRelativeDistinguishedNames(string distinguishedName)
		{
			IEnumerable<string> source = from c in s_distinguishedNameRegex.Value.Match(distinguishedName).Groups["rdn"].Captures.OfType<Capture>()
				select c.Value;
			return source.Select(delegate(string r)
			{
				string[] array = r.Split(new char[1] { '=' }, 2);
				return Tuple.Create(array[0], array[1]);
			});
		}

		public static bool IsForeignSecurityPrincipal(string distinguishedName)
		{
			return GetRelativeDistinguishedNames(distinguishedName).Skip(1).Take(1).Any((Tuple<string, string> t) => t.Item2.Equals("ForeignSecurityPrincipals", StringComparison.OrdinalIgnoreCase));
		}

		public static string GetFqdnFromDistinguishedName(string distinguishedName)
		{
			return string.Join(".", from rdn in GetRelativeDistinguishedNames(distinguishedName)
				where rdn.Item1.Equals("DC", StringComparison.OrdinalIgnoreCase)
				select rdn.Item2);
		}

		public static string GetDisplayNameWithFallbackToCN(SearchResult searchResult)
		{
			string text = searchResult.GetSingleValue<string>("displayName");
			if (string.IsNullOrEmpty(text))
			{
				string singleValue = searchResult.GetSingleValue<string>("cn");
				text = singleValue;
			}
			return text;
		}

		public static string GetDistinguishedNameFromSearchPath(SearchResult sr)
		{
			return s_distinguishedNameRegex.Value.Match(sr.Path).Groups["dn"].Value.Replace("\\/", "/");
		}

		public static string GetDistinguishedNameFromFqdn(string fqdn)
		{
			return "DC=" + fqdn.Replace(".", ",DC=");
		}

		public static bool IsWithinDistinguishedNameFilter(string distinguishedName, string distinguishedNameFilter)
		{
			if (!string.IsNullOrEmpty(distinguishedNameFilter) && !distinguishedName.EndsWith(distinguishedNameFilter, StringComparison.OrdinalIgnoreCase))
			{
				return distinguishedName.MatchesOUs(distinguishedNameFilter);
			}
			return true;
		}

		public static DirectoryEntry GetDirectoryEntry(string fqdn, string path, bool useGC)
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				path = string.Empty;
			}
			else if (path[0] != '/')
			{
				path = '/' + path;
			}
			string text = (useGC ? "GC://" : "LDAP://");
			return new DirectoryEntry(text + fqdn + path);
		}
	}

	internal enum SamAccountType
	{
		UniversalOrGlobalSecurityGroup = 268435456,
		UniversalOrGlobalDistributionList = 268435457,
		DomainLocalSecurityGroup = 536870912,
		DomainLocalDistributionList = 536870913,
		User = 805306368
	}

	private IPlatformContext _context;

	private string _distinguishedNameFilter;

	private DomainResolver _domainResolver;

	private SidResolver _sidResolver;

	private ICollection<SPPeoplePickerSearchActiveDirectoryDomain> _searchDomains;

	private ICollection<SPPeoplePickerSearchActiveDirectoryDomain> SearchDomains
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			if (_searchDomains == null)
			{
				if (!string.IsNullOrWhiteSpace(_distinguishedNameFilter))
				{
					string fqdnFromDistinguishedName = Utility.GetFqdnFromDistinguishedName(_distinguishedNameFilter);
					SPPeoplePickerSearchActiveDirectoryDomain[] array = (SPPeoplePickerSearchActiveDirectoryDomain[])(object)new SPPeoplePickerSearchActiveDirectoryDomain[1];
					SPPeoplePickerSearchActiveDirectoryDomain val = new SPPeoplePickerSearchActiveDirectoryDomain();
					val.DomainName = fqdnFromDistinguishedName;
					val.IsForest = false;
					array[0] = val;
					_searchDomains = array;
					_context.Error.SendTraceTag(2883652u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AD Sync: using SPO settings to search for AD Guids");
				}
				else
				{
					_searchDomains = _context.Site.WebApplication.PeoplePickerSettings.SearchActiveDirectoryDomains;
					if (_searchDomains != null && _searchDomains.Any())
					{
						_context.Error.SendTraceTag(2883653u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AD Sync: using people picker settings to search for AD Guids");
					}
				}
				if (_searchDomains == null || !_searchDomains.Any())
				{
					IEnumerable<TrustRelationshipInformation> source = from t in Forest.GetCurrentForest().GetAllTrustRelationships().OfType<TrustRelationshipInformation>()
						where t.TrustDirection == TrustDirection.Bidirectional && t.TrustType == TrustType.Forest
						select t;
					_searchDomains = new string[1] { Forest.GetCurrentForest().Name }.Union(source.Select((TrustRelationshipInformation t) => t.SourceName), StringComparer.OrdinalIgnoreCase).Union(source.Select((TrustRelationshipInformation t) => t.TargetName), StringComparer.OrdinalIgnoreCase).Select(delegate(string f)
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0006: Expected O, but got Unknown
						SPPeoplePickerSearchActiveDirectoryDomain val2 = new SPPeoplePickerSearchActiveDirectoryDomain();
						val2.DomainName = f;
						val2.IsForest = true;
						return val2;
					})
						.ToArray();
					_context.Error.SendTraceTag(2883654u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AD Sync: using current forest and 2-way forest trusts to search for AD Guids");
				}
			}
			return _searchDomains;
		}
	}

	public ActiveDirectoryUtility(IPlatformContext context)
	{
		using (SecurityContext.RevertToSelf())
		{
			_context = context;
			_domainResolver = new DomainResolver(_context);
			_sidResolver = new SidResolver(_context, _domainResolver);
			ADSyncERPSettings3 activeDirectorySyncEnterpriseResourcePoolSettings = new Admin(_context).GetActiveDirectorySyncEnterpriseResourcePoolSettings3();
			_distinguishedNameFilter = activeDirectorySyncEnterpriseResourcePoolSettings.OnlineTenantDistinguishedName;
			if (!string.IsNullOrEmpty(_distinguishedNameFilter))
			{
				_context.Error.SendTraceTag(1644160u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AD Sync: Limiting search results to DN filter '{0}'", _distinguishedNameFilter);
			}
		}
	}

	public ActiveDirectoryGroup TryGetGroupInfoByClaim(string encodedClaim)
	{
		_context.Error.SendTraceTag(1451337u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Entered ActiveDirectoryUtility::TryGetGroupInfoByClaim");
		using (SecurityContext.RevertToSelf())
		{
			string value = SPClaimProviderManager.Local.DecodeClaim(encodedClaim).Value;
			Guid result = Guid.Empty;
			string empty = string.Empty;
			if (Guid.TryParse(value, out result))
			{
				_context.Error.SendTraceTag(20731235u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "ActiveDirectoryUtility::TryGetGroupInfoByClaim: Claim value is a Guid, using it to search by the canonical name.");
				string text = $"(cn={result})";
				empty = Utility.GetFqdnFromDistinguishedName(_distinguishedNameFilter);
				_context.Error.SendTraceTag(21083910u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "ActiveDirectoryUtility::TryGetGroupInfoByClaim: Calling TryGetGroupInfo({0}, null, {1})", empty, text);
				return TryGetGroupInfo(empty, null, text);
			}
			_context.Error.SendTraceTag(21083911u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "ActiveDirectoryUtility::TryGetGroupInfoByClaim: Calling GetFqdnFromSid({0})", PIIUtility.FormatForPIIScrub(value));
			empty = _sidResolver.GetFqdnFromSid(value);
			string text2 = string.Format(CultureInfo.InvariantCulture, "<SID={0}>", new object[1] { value });
			_context.Error.SendTraceTag(21083912u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "ActiveDirectoryUtility::TryGetGroupInfoByClaim: Calling TryGetGroupInfo({0}, {1}, null)", PIIUtility.FormatForPIIScrub(empty), PIIUtility.FormatForPIIScrub(text2));
			return TryGetGroupInfo(empty, text2, null);
		}
	}

	public ActiveDirectoryGroup TryGetGroupInfoByGuid(Guid groupAdGuid)
	{
		_context.Error.SendTraceTag(1451338u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Entered ActiveDirectoryUtility::TryGetGroupInfoByGuid");
		using (SecurityContext.RevertToSelf())
		{
			string text = TryConvertGroupAdGuidToDistinguishedName(groupAdGuid);
			if (string.IsNullOrEmpty(text))
			{
				_context.Error.SendTraceTag(2883651u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to retrieve information about Active Directory Group on the AD server. Check with your Active Directory admin to see if the AD object still exists. Also check to see that the People Picker configuration settings are correct.  AD group objectGuid: {0}", groupAdGuid);
				return null;
			}
			string fqdnFromDistinguishedName = Utility.GetFqdnFromDistinguishedName(text);
			string searchFilter = string.Format(CultureInfo.InvariantCulture, "(distinguishedName={0})", new object[1] { Utility.EscapeForLdapFilter(text) });
			return TryGetGroupInfo(fqdnFromDistinguishedName, null, searchFilter);
		}
	}

	private ActiveDirectoryGroup TryGetGroupInfo(string domain, string searchPath, string searchFilter)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		_context.Error.SendTraceTag(1451339u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Entered ActiveDirectoryUtility::TryGetGroupInfo");
		searchPath = searchPath ?? string.Empty;
		searchFilter = searchFilter ?? string.Empty;
		using DirectoryEntry searchRoot = Utility.GetDirectoryEntry(domain, searchPath, useGC: false);
		using DirectorySearcher directorySearcher = new DirectorySearcher(searchRoot);
		directorySearcher.Filter = searchFilter;
		directorySearcher.SearchScope = SearchScope.Subtree;
		directorySearcher.PropertiesToLoad.AddRange(new string[6] { "objectGuid", "cn", "displayName", "objectSid", "samAccountType", "samAccountName" });
		try
		{
			SearchResult searchResult = directorySearcher.FindOne();
			string text = new SecurityIdentifier(searchResult.GetSingleValue<byte[]>("objectSid"), 0).ToString();
			SamAccountType singleValue = (SamAccountType)searchResult.GetSingleValue<int>("samAccountType");
			SPClaim val = null;
			string formsAuthenticationProviderName = ClaimsHelper.GetFormsAuthenticationProviderName(new Uri(_context.Site.Url), _context.UrlZone);
			if (!string.IsNullOrEmpty(formsAuthenticationProviderName))
			{
				if (ShouldUseSid())
				{
					val = SPClaimProviderManager.Local.ConvertIdentifierToClaim(formsAuthenticationProviderName + ":" + text, (SPIdentifierTypes)5);
					_context.Error.SendTraceTag(21083913u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Will use group claim {0}.", PIIUtility.FormatForPIIScrub(val.Value));
				}
				else
				{
					val = new SPClaim(SPClaimTypes.GroupObjectId, searchResult.GetSingleValue<string>("cn"), "http://www.w3.org/2001/XMLSchema#string", SPOriginalIssuers.Format((SPOriginalIssuerType)99, "Tenant"));
					_context.Error.SendTraceTag(21083914u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Will use group claim {0}.", PIIUtility.FormatForPIIScrub(val.Value));
				}
			}
			else if (singleValue.IsSecurityGroup())
			{
				val = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(text);
				_context.Error.SendTraceTag(21083915u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Will use group claim {0}.", PIIUtility.FormatForPIIScrub(val.Value));
			}
			else if (singleValue.IsDistributionList())
			{
				val = SPActiveDirectoryClaimProvider.CreateDistributionListClaim(text);
				_context.Error.SendTraceTag(21083916u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Will use group claim {0}.", PIIUtility.FormatForPIIScrub(val.Value));
			}
			if (val == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The AD object specified by searchPath/searchFilter was found, but it is not a group.  searchPath={0}, searchFilter={1}, samAccountType is {2}", new object[3] { searchPath, searchFilter, singleValue }));
			}
			ActiveDirectoryGroup activeDirectoryGroup = new ActiveDirectoryGroup();
			activeDirectoryGroup.Guid = new Guid(searchResult.GetSingleValue<byte[]>("objectGuid"));
			activeDirectoryGroup.DisplayName = Utility.GetDisplayNameWithFallbackToCN(searchResult);
			activeDirectoryGroup.DistinguishedName = Utility.GetDistinguishedNameFromSearchPath(searchResult);
			activeDirectoryGroup.EncodedClaim = SPClaimProviderManager.Local.EncodeClaim(val);
			ActiveDirectoryGroup activeDirectoryGroup2 = activeDirectoryGroup;
			_context.Error.SendTraceTag(1451340u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Retrieved Active Directory Group {0}, display name '{1}', distinguishedName '{2}', encoded claim '{3}'", activeDirectoryGroup2.Guid, PIIUtility.FormatForPIIScrub(activeDirectoryGroup2.DisplayName), PIIUtility.FormatForPIIScrub(activeDirectoryGroup2.DistinguishedName), PIIUtility.FormatForPIIScrub(activeDirectoryGroup2.EncodedClaim));
			return activeDirectoryGroup2;
		}
		catch (COMException ex)
		{
			_context.Error.SendTraceTag(1451342u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to retrieve information about Active Directory Group on the AD server. Check with your Active Directory admin to see if the AD object still exists. domain: {0}, searchPath: '{1}', searchFilter: '{2}', exception: {3}", domain, searchPath, searchFilter, ex);
			return null;
		}
	}

	private bool ShouldUseSid()
	{
		_context.Error.SendTraceTag(25260102u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Always using SID for on-prem.");
		return true;
	}

	private string TryConvertGroupAdGuidToDistinguishedName(Guid groupAdGuid)
	{
		_context.Error.SendTraceTag(2883655u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Entered ActiveDirectoryUtility::TryConvertGroupAdGuidToDistinguishedName");
		string path = string.Format(CultureInfo.InvariantCulture, "<GUID={0}>", new object[1] { Utility.BuildPathOctetString(groupAdGuid.ToByteArray()) });
		_context.Error.SendTraceTag(21083922u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Path =  {0}", path);
		string text = null;
		text = SearchDomains.AsParallel().WithDegreeOfParallelism(SearchDomains.Count).Select(delegate(SPPeoplePickerSearchActiveDirectoryDomain entry)
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected O, but got Unknown
			try
			{
				return ConvertGroupAdGuidToDistinguishedName(entry, path);
			}
			catch (Exception)
			{
				CodeToRunElevated val = null;
				string dn = null;
				try
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							dn = ConvertGroupAdGuidToDistinguishedName(entry, path);
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				catch (Exception ex2)
				{
					_context.Error.SendTraceTag(22579295u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Caught exception: FQDN: '{0}' Path: '{1}' useGC: '{2}' Exception: {3}", entry.DomainName, path, entry.IsForest, ex2);
				}
				return dn;
			}
		})
			.FirstOrDefault((string dn) => !string.IsNullOrEmpty(dn)) ?? string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			_context.Error.SendTraceTag(2883656u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Failed to find objectGuid {0} in forests '{1}' and domains '{2}'", groupAdGuid, string.Join(",", from t in SearchDomains
				where t.IsForest
				select t.DomainName), string.Join(",", from t in SearchDomains
				where !t.IsForest
				select t.DomainName));
		}
		return text;
	}

	private string ConvertGroupAdGuidToDistinguishedName(SPPeoplePickerSearchActiveDirectoryDomain entry, string path)
	{
		try
		{
			using DirectoryEntry de = Utility.GetDirectoryEntry(entry.DomainName, path, entry.IsForest);
			_context.Error.SendTraceTag(22579296u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Getting Directory Entry for Domain: {0}, path: {1}, useGC: {2}", entry.DomainName, path, entry.IsForest);
			string singleValue = de.GetSingleValue<string>("distinguishedName");
			_context.Error.SendTraceTag(22579297u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Returning {0}", PIIUtility.FormatForPIIScrub(singleValue));
			return singleValue;
		}
		catch (DirectoryServicesCOMException ex)
		{
			if (ex.ErrorCode == -2147016656)
			{
				_context.Error.SendTraceTag(22579298u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Exception: {3} FQDN: '{0}' Path: '{1}' useGC: '{2}'", entry.DomainName, path, entry.IsForest, ex.Message);
				return null;
			}
			throw;
		}
	}

	public Dictionary<Guid, ActiveDirectoryUser> GetGroupMembers(IEnumerable<Guid> groupGuids)
	{
		using (SecurityContext.RevertToSelf())
		{
			_context.Error.SendTraceTag(1451343u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "Entered ActiveDirectoryUtility::GetGroupMembers, groups={0}", string.Join(" ", groupGuids));
			string[] array = (from g in groupGuids
				select TryConvertGroupAdGuidToDistinguishedName(g) into dn
				where !string.IsNullOrEmpty(dn)
				select dn).ToArray();
			if (array.Length != groupGuids.Count())
			{
				_context.Error.SendTraceTag(2883657u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "ActiveDirectoryUtility::GetGroupMembers - Failed to resolve one or more AD Group GUIDs, so all group members will not be returned");
			}
			Dictionary<Guid, ActiveDirectoryUser> members;
			try
			{
				ActiveDirectoryMembershipQuery activeDirectoryMembershipQuery = new ActiveDirectoryMembershipQuery(_context, array, _distinguishedNameFilter, _domainResolver, _sidResolver);
				members = activeDirectoryMembershipQuery.GetMembers();
				_context.Error.SendTraceTag(1451344u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "ActiveDirectoryUtility::GetGroupMembers - AD Groups '{0}' contained a total of {1} user-members", string.Join(" ", array), members.Count);
			}
			catch (COMException ex)
			{
				_context.Error.SendTraceTag(1451345u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "Active Directory server communication error, {0}", ex);
				throw;
			}
			return members;
		}
	}

	public AdObjectValidationResult ValidateADObjectIsWithinTenancy(Guid adObjectGuid)
	{
		ActiveDirectoryGroup adgroup = TryGetGroupInfoByGuid(adObjectGuid);
		return ValidateADObjectIsWithinTenancy(adgroup);
	}

	public AdObjectValidationResult ValidateADObjectIsWithinTenancy(ActiveDirectoryGroup adgroup)
	{
		if (adgroup == null)
		{
			return AdObjectValidationResult.ActiveDirectoryFailedToResolve;
		}
		if (!Utility.IsWithinDistinguishedNameFilter(adgroup.DistinguishedName, _distinguishedNameFilter))
		{
			return AdObjectValidationResult.OutsideDistinguishedNameFilter;
		}
		return AdObjectValidationResult.OK;
	}
}

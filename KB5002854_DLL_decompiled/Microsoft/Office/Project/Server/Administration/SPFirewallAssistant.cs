using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Administration;

internal static class SPFirewallAssistant
{
	[ComImport]
	[ComVisible(false)]
	[Guid("98325047-C671-4174-8D81-DEFCD3F03186")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	private interface INetFwPolicy2
	{
		long CurrentProfileTypes { get; }

		bool get_FirewallEnabled(FirewallProfileType2 profileType);

		void set_FirewallEnabled(FirewallProfileType2 profileType, bool enabled);

		object get_ExcludedInterfaces(FirewallProfileType2 profileType);

		void set_ExcludedInterfaces(FirewallProfileType2 profileType, object interfaces);

		bool get_BlockAllInboundTraffic(FirewallProfileType2 profileType);

		void set_BlockAllInboundTraffic(FirewallProfileType2 profileType, bool block);

		bool get_NotificationsDisabled(FirewallProfileType2 profileType);

		void set_NotificationsDisabled(FirewallProfileType2 profileType, bool disabled);

		bool get_UnicastResponsesToMulticastBroadcastDisabled(FirewallProfileType2 profileType);

		void set_UnicastResponsesToMulticastBroadcastDisabled(FirewallProfileType2 profileType, bool disabled);

		INetFwRules Rules { get; }

		INetFwServiceRestriction ServiceRestriction { get; }

		void EnableRuleGroup(long profileTypesBitmask, string group, bool enable);

		bool IsRuleGroupEnabled(long profileTypesMask, string group);

		void RestoreLocalFirewallDefaults();

		FirewallAction get_DefaultInboundAction(FirewallProfileType2 profileType);

		void set_DefaultInboundAction(FirewallProfileType2 profileType, FirewallAction action);

		FirewallAction get_DefaultOutboundAction(FirewallProfileType2 profileType);

		void set_DefaultOutboundAction(FirewallProfileType2 profileType, FirewallAction action);

		bool get_IsRuleGroupCurrentlyEnabled(string group);

		void set_IsRuleGroupCurrentlyEnabled(string group, bool enabled);

		ModifyState LocalPolicyModifyState { get; }
	}

	[ComImport]
	[ComVisible(false)]
	[Guid("9C4C6277-5027-441E-AFAE-CA1F542DA009")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	private interface INetFwRules
	{
		long Count { get; }

		void Add(INetFwRule rule);

		void Remove(string name);

		INetFwRule Item(string name);

		IEnumerator _NewEnum { get; }
	}

	[ComImport]
	[ComVisible(false)]
	[Guid("8267BBE3-F890-491C-B7B6-2DB1EF0E5D2B")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	private interface INetFwServiceRestriction
	{
		void RestrictService(string serviceName, string appName, bool restrictService, bool serviceSidRestricted);

		bool ServiceRestricted(string serviceName, string appName);

		INetFwRules Rules { get; }
	}

	[ComImport]
	[ComVisible(false)]
	[Guid("AF230D27-BABA-4E42-ACED-F524F22CFCE2")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	private interface INetFwRule
	{
		string Name { get; set; }

		string Description { get; set; }

		string ApplicationName { get; set; }

		string ServiceName { get; set; }

		IPProtocol Protocol { get; set; }

		string LocalPorts { get; set; }

		string RemotePorts { get; set; }

		string LocalAddresses { get; set; }

		string RemoteAddresses { get; set; }

		string IcmpTypesAndCodes { get; set; }

		RuleDirection Direction { get; set; }

		object Interfaces { get; set; }

		string InterfaceTypes { get; set; }

		bool Enabled { get; set; }

		string Grouping { get; set; }

		FirewallProfileType2 Profiles { get; set; }

		bool EdgeTraversal { get; set; }

		FirewallAction Action { get; set; }
	}

	[ComImport]
	[ComVisible(false)]
	[Guid("E2B3C97F-6AE1-41AC-817A-F6F92166D7DD")]
	private class NetFwPolicy2
	{
	}

	[ComImport]
	[ComVisible(false)]
	[Guid("2C5BC43E-3369-4C33-AB0C-BE9469677AF4")]
	private class NetFwRule
	{
	}

	private enum FirewallProfileType
	{
		Domain,
		Standard,
		Current
	}

	[Flags]
	private enum FirewallProfileType2 : long
	{
		Domain = 1L,
		Private = 2L,
		Public = 4L,
		All = 0x7FFFFFFFL
	}

	private enum ModifyState
	{
		Ok,
		GroupPolicyOverride,
		InboundBlocked
	}

	private enum RuleDirection
	{
		In = 1,
		Out
	}

	private enum FirewallAction
	{
		Block,
		Allow
	}

	private enum IPVersion
	{
		IPv4,
		IPv6,
		IPAny
	}

	private enum IPProtocol : long
	{
		ICMPv4 = 1L,
		Tcp = 6L,
		Udp = 17L,
		ICMPv6 = 58L,
		Any = 256L
	}

	private enum Scope
	{
		All,
		Subnet,
		Custom
	}

	private enum ServiceType
	{
		FileAndPrint,
		UPnP,
		RemoteDesktop,
		None
	}

	private static readonly ULSCat ULS_Category = ULSCat.msoulscat_PS_ProjectServerProvisioning;

	public static void CreateOpenTcpPortRule(string name, IEnumerable<string> addresses, IEnumerable<int> ports, bool edgeTraversal)
	{
		INetFwPolicy2 netFwPolicy = null;
		INetFwRule netFwRule = null;
		try
		{
			string text = BuildPortString(ports);
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException("Port(s) not specified when creating firewall rule.");
			}
			ULS.SendTraceTag(7878472u, ULS_Category, ULSTraceLevel.Medium, "Looking up firewall rule '{0}'", name);
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			try
			{
				if (netFwPolicy.Rules.Item(name) != null)
				{
					ULS.SendTraceTag(7878473u, ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' already exists and will be overwritten.", name);
					netFwPolicy.Rules.Remove(name);
				}
			}
			catch (FileNotFoundException)
			{
			}
			string text2 = BuildAddressString(addresses);
			ULS.SendTraceTag(7878474u, ULS_Category, ULSTraceLevel.Medium, "Creating firewall rule '{0}' for ports '{1}'.", name, text);
			netFwRule = (INetFwRule)new NetFwRule();
			netFwRule.Name = name;
			netFwRule.Grouping = "SharePoint";
			netFwRule.Protocol = IPProtocol.Tcp;
			netFwRule.LocalPorts = text;
			if (!string.IsNullOrEmpty(text2))
			{
				netFwRule.LocalAddresses = text2;
			}
			netFwRule.Direction = RuleDirection.In;
			netFwRule.Action = FirewallAction.Allow;
			netFwRule.EdgeTraversal = edgeTraversal;
			netFwRule.Enabled = true;
			netFwPolicy.Rules.Add(netFwRule);
			ULS.SendTraceTag(7878475u, ULS_Category, ULSTraceLevel.High, "Created firewall rule '{0}' for ports '{1}'.", name, text);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7878476u, ULS_Category, ULSTraceLevel.High, "The following error happened while adding a firewall rule named '{0}'. Add the rule manually.  {1}", name, ex2.ToString());
		}
		finally
		{
			if (netFwPolicy != null)
			{
				Marshal.FinalReleaseComObject(netFwPolicy);
			}
			if (netFwRule != null)
			{
				Marshal.FinalReleaseComObject(netFwRule);
			}
		}
	}

	public static void DeleteRule(string name)
	{
		INetFwPolicy2 netFwPolicy = null;
		try
		{
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			netFwPolicy.Rules.Remove(name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7878477u, ULS_Category, ULSTraceLevel.High, "The following error happened while removing the firewall rule named {0}. Remove the rule manually.  {1}", name, ex.ToString());
		}
		finally
		{
			if (netFwPolicy != null)
			{
				Marshal.FinalReleaseComObject(netFwPolicy);
			}
		}
	}

	private static void ValidatePort(int port)
	{
		if (port < 1023 && port != 80)
		{
			ULS.SendTraceTag(7878478u, ULS_Category, ULSTraceLevel.High, "{0} is not a valid port to open in the firewall.  Ports must be greater than 1022.", port);
			throw new ArgumentException();
		}
	}

	private static string BuildPortString(IEnumerable<int> ports)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int port in ports)
		{
			ValidatePort(port);
			stringBuilder.Append(port);
			stringBuilder.Append(',');
		}
		if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == ',')
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		return stringBuilder.ToString();
	}

	private static string BuildAddressString(IEnumerable<string> addresses)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string address in addresses)
		{
			stringBuilder.Append(address);
			stringBuilder.Append(',');
		}
		if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == ',')
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		return stringBuilder.ToString();
	}

	public static void EnableFirewallRule(string name)
	{
		INetFwPolicy2 netFwPolicy = null;
		INetFwRule netFwRule = null;
		try
		{
			ULS.SendTraceTag(7878479u, ULS_Category, ULSTraceLevel.Medium, "Looking up firewall rule '{0}'", name);
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			try
			{
				netFwRule = netFwPolicy.Rules.Item(name);
				if (netFwRule != null)
				{
					ULS.SendTraceTag(7878480u, ULS_Category, ULSTraceLevel.Medium, "Enabling Firewall rule named '{0}'.", name);
					if (netFwRule.Enabled)
					{
						ULS.SendTraceTag(7878481u, ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' is already enabled.", name);
					}
					else
					{
						netFwRule.Enabled = true;
						ULS.SendTraceTag(7878482u, ULS_Category, ULSTraceLevel.High, "Enabled firewall rule named '{0}'.", name);
					}
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(7878483u, ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' does not exist.", name);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7878484u, ULS_Category, ULSTraceLevel.High, "The following error happened while enabling a firewall rule named '{0}'. Enable the rule manually.  {1}", name, ex2.ToString());
		}
		finally
		{
			if (netFwPolicy != null)
			{
				Marshal.FinalReleaseComObject(netFwPolicy);
			}
			if (netFwRule != null)
			{
				Marshal.FinalReleaseComObject(netFwRule);
			}
		}
	}

	internal static void EnableFirewallRule(string name, HashSet<string> translatedNames)
	{
		INetFwPolicy2 netFwPolicy = null;
		INetFwRule netFwRule = null;
		try
		{
			ULS.SendTraceTag(24171521u, ULS_Category, ULSTraceLevel.Medium, "Looking up firewall rule '{0}'", name);
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			try
			{
				netFwRule = netFwPolicy.Rules.Item(name);
				if (netFwRule != null)
				{
					ULS.SendTraceTag(24171522u, ULS_Category, ULSTraceLevel.Medium, "Enabling Firewall rule named '{0}'.", name);
					if (netFwRule.Enabled)
					{
						ULS.SendTraceTag(24171523u, ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' is already enabled.", name);
					}
					else
					{
						netFwRule.Enabled = true;
						ULS.SendTraceTag(24171524u, ULS_Category, ULSTraceLevel.High, "Enabled firewall rule named '{0}'.", name);
					}
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(24171525u, ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' does not exist.", name);
				if (translatedNames.Count <= 0)
				{
					return;
				}
				IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
				while (newEnum.MoveNext())
				{
					netFwRule = (INetFwRule)newEnum.Current;
					try
					{
						if (netFwRule != null && translatedNames.Contains(netFwRule.Name))
						{
							string name2 = netFwRule.Name;
							if (netFwRule.Enabled)
							{
								ULS.SendTraceTag(24171526u, ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' is already enabled.", name2);
							}
							else
							{
								netFwRule.Enabled = true;
								ULS.SendTraceTag(24171527u, ULS_Category, ULSTraceLevel.High, "Enabled firewall rule named '{0}'.", name2);
							}
							break;
						}
					}
					finally
					{
						if (netFwRule != null)
						{
							Marshal.ReleaseComObject(netFwRule);
							netFwRule = null;
						}
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24171528u, ULS_Category, ULSTraceLevel.High, "The following error happened while enabling a firewall rule named '{0}'. Enable the rule manually.  {1}", name, ex2.ToString());
		}
		finally
		{
			if (netFwPolicy != null)
			{
				Marshal.FinalReleaseComObject(netFwPolicy);
			}
			if (netFwRule != null)
			{
				Marshal.FinalReleaseComObject(netFwRule);
			}
		}
	}

	internal static void EnableFirewallRules(string groupName)
	{
		INetFwPolicy2 netFwPolicy = null;
		INetFwRule netFwRule = null;
		if (string.IsNullOrEmpty(groupName))
		{
			ULS.SendTraceTag(24171529u, ULS_Category, ULSTraceLevel.High, "Firewall rule group name is null or empty.");
			return;
		}
		try
		{
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
			while (newEnum.MoveNext())
			{
				netFwRule = (INetFwRule)newEnum.Current;
				try
				{
					if (netFwRule != null && string.Compare(netFwRule.Grouping, groupName, CultureInfo.InvariantCulture, CompareOptions.Ordinal) == 0)
					{
						string name = netFwRule.Name;
						ULS.SendTraceTag(24171530u, ULS_Category, ULSTraceLevel.High, "Enabling firewall rule named '{0}'.", name);
						if (netFwRule.Enabled)
						{
							ULS.SendTraceTag(24171531u, ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' is already enabled.", name);
						}
						else
						{
							netFwRule.Enabled = true;
							ULS.SendTraceTag(24171532u, ULS_Category, ULSTraceLevel.High, "Enabled firewall rule named '{0}'.", name);
						}
					}
				}
				finally
				{
					if (netFwRule != null)
					{
						Marshal.ReleaseComObject(netFwRule);
						netFwRule = null;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24171533u, ULS_Category, ULSTraceLevel.High, "The following error happened while enabling firewall rule group named '{0}'. Enable the rule manually.  {1}", groupName, ex.ToString());
		}
		finally
		{
			if (netFwPolicy != null)
			{
				Marshal.FinalReleaseComObject(netFwPolicy);
			}
			if (netFwRule != null)
			{
				Marshal.FinalReleaseComObject(netFwRule);
			}
		}
	}

	public static bool IsFirewallRuleEnabled(string name)
	{
		bool result = false;
		INetFwPolicy2 netFwPolicy = null;
		INetFwRule netFwRule = null;
		try
		{
			ULS.SendTraceTag(7878485u, ULS_Category, ULSTraceLevel.Verbose, "Looking up firewall rule '{0}'", name);
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			try
			{
				netFwRule = netFwPolicy.Rules.Item(name);
				if (netFwRule != null)
				{
					if (netFwRule.Enabled)
					{
						ULS.SendTraceTag(7878486u, ULS_Category, ULSTraceLevel.Verbose, "Firewall rule named '{0}' is already enabled.", name);
					}
					else
					{
						ULS.SendTraceTag(7878487u, ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' is not enabled.", name);
					}
					result = netFwRule.Enabled;
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(7878488u, ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' does not exist.", name);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7878489u, ULS_Category, ULSTraceLevel.High, "The following error happened while reading a firewall rule named '{0}'. Exception {1}", name, ex2.ToString());
		}
		finally
		{
			if (netFwPolicy != null)
			{
				Marshal.FinalReleaseComObject(netFwPolicy);
			}
			if (netFwRule != null)
			{
				Marshal.FinalReleaseComObject(netFwRule);
			}
		}
		return result;
	}

	internal static bool IsFirewallRuleEnabled(string name, HashSet<string> translatedNames)
	{
		bool result = false;
		INetFwPolicy2 netFwPolicy = null;
		INetFwRule netFwRule = null;
		try
		{
			ULS.SendTraceTag(24171534u, ULS_Category, ULSTraceLevel.Verbose, "Looking up firewall rule '{0}'", name);
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			try
			{
				netFwRule = netFwPolicy.Rules.Item(name);
				if (netFwRule != null)
				{
					if (netFwRule.Enabled)
					{
						ULS.SendTraceTag(24171535u, ULS_Category, ULSTraceLevel.Verbose, "Firewall rule named '{0}' is already enabled.", name);
					}
					else
					{
						ULS.SendTraceTag(24171536u, ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' is not enabled.", name);
					}
					result = netFwRule.Enabled;
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(24171537u, ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' does not exist.", name);
				if (translatedNames.Count > 0)
				{
					IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
					while (newEnum.MoveNext())
					{
						netFwRule = (INetFwRule)newEnum.Current;
						try
						{
							if (netFwRule != null && translatedNames.Contains(netFwRule.Name))
							{
								result = netFwRule.Enabled;
								break;
							}
						}
						finally
						{
							if (netFwRule != null)
							{
								Marshal.ReleaseComObject(netFwRule);
								netFwRule = null;
							}
						}
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24171538u, ULS_Category, ULSTraceLevel.High, "The following error happened while reading a firewall rule named '{0}'. Exception {1}", name, ex2.ToString());
		}
		finally
		{
			if (netFwPolicy != null)
			{
				Marshal.FinalReleaseComObject(netFwPolicy);
			}
			if (netFwRule != null)
			{
				Marshal.FinalReleaseComObject(netFwRule);
			}
		}
		return result;
	}

	internal static bool IsFirewallRulesEnabled(string groupName)
	{
		bool result = true;
		INetFwPolicy2 netFwPolicy = null;
		INetFwRule netFwRule = null;
		try
		{
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
			while (newEnum.MoveNext())
			{
				netFwRule = (INetFwRule)newEnum.Current;
				try
				{
					if (netFwRule != null && string.Compare(netFwRule.Grouping, groupName, CultureInfo.InvariantCulture, CompareOptions.Ordinal) == 0 && !netFwRule.Enabled)
					{
						ULS.SendTraceTag(24171539u, ULS_Category, ULSTraceLevel.Verbose, "Firewall rule '{0}' of group '{1}' not enabled", netFwRule.Name, netFwRule.Grouping);
						result = false;
						break;
					}
				}
				finally
				{
					if (netFwRule != null)
					{
						Marshal.ReleaseComObject(netFwRule);
						netFwRule = null;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24171540u, ULS_Category, ULSTraceLevel.High, "The following error happened while reading firewall rule group named '{0}'. Exception {1}", groupName, ex.ToString());
		}
		finally
		{
			if (netFwPolicy != null)
			{
				Marshal.FinalReleaseComObject(netFwPolicy);
			}
			if (netFwRule != null)
			{
				Marshal.FinalReleaseComObject(netFwRule);
			}
		}
		return result;
	}
}

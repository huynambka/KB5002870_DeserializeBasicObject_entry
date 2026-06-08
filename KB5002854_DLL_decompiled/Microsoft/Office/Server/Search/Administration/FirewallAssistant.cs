using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class FirewallAssistant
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
			ULS.SendTraceTag(2623304u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Looking up firewall rule '{0}'", name);
			netFwPolicy = (INetFwPolicy2)new NetFwPolicy2();
			try
			{
				if (netFwPolicy.Rules.Item(name) != null)
				{
					IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
					while (newEnum.MoveNext())
					{
						INetFwRule netFwRule2 = newEnum.Current as INetFwRule;
						if (name.Equals(netFwRule2.Name) && "SharePoint".Equals(netFwRule2.Grouping))
						{
							ULS.SendTraceTag(2623305u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Firewall rule named '{0}' in group '{1}' already exists and will be overwritten.", name, "SharePoint");
							string name2 = (netFwRule2.Name = Guid.NewGuid().ToString());
							netFwPolicy.Rules.Remove(name2);
						}
					}
				}
			}
			catch (FileNotFoundException)
			{
			}
			string text3 = BuildAddressString(addresses);
			ULS.SendTraceTag(2623306u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating firewall rule '{0}' for ports '{1}'.", name, text);
			netFwRule = (INetFwRule)new NetFwRule();
			netFwRule.Name = name;
			netFwRule.Grouping = "SharePoint";
			netFwRule.Protocol = IPProtocol.Tcp;
			netFwRule.LocalPorts = text;
			if (!string.IsNullOrEmpty(text3))
			{
				netFwRule.LocalAddresses = text3;
			}
			netFwRule.Direction = RuleDirection.In;
			netFwRule.Action = FirewallAction.Allow;
			netFwRule.EdgeTraversal = edgeTraversal;
			netFwRule.Enabled = true;
			netFwPolicy.Rules.Add(netFwRule);
			ULS.SendTraceTag(2623307u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Created firewall rule '{0}' for ports '{1}'.", name, text);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2623308u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The following error happened while adding a firewall rule named '{0}'. Add the rule manually.  {1}", name, ex2.ToString());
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
			ULS.SendTraceTag(2623309u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The following error happened while removing the firewall rule named {0}. Remove the rule manually.  {1}", name, ex.ToString());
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
			ULS.SendTraceTag(2623310u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0} is not a valid port to open in the firewall.  Ports must be greater than 1022.", port);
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
}

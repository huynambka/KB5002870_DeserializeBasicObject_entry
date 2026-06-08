using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C5B RID: 3163
	internal static class SPFirewallAssistant
	{
		// Token: 0x0600884A RID: 34890 RVA: 0x003C3FC0 File Offset: 0x003C21C0
		public static void CreateOpenTcpPortRule(string name, IEnumerable<string> addresses, IEnumerable<int> ports, bool edgeTraversal)
		{
			SPFirewallAssistant.INetFwPolicy2 netFwPolicy = null;
			SPFirewallAssistant.INetFwRule netFwRule = null;
			try
			{
				string text = SPFirewallAssistant.BuildPortString(ports);
				if (string.IsNullOrEmpty(text))
				{
					throw new ArgumentException("Port(s) not specified when creating firewall rule.");
				}
				ULS.SendTraceTag(7878472U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Looking up firewall rule '{0}'", new object[] { name });
				netFwPolicy = (SPFirewallAssistant.INetFwPolicy2)new SPFirewallAssistant.NetFwPolicy2();
				try
				{
					if (netFwPolicy.Rules.Item(name) != null)
					{
						ULS.SendTraceTag(7878473U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' already exists and will be overwritten.", new object[] { name });
						netFwPolicy.Rules.Remove(name);
					}
				}
				catch (FileNotFoundException)
				{
				}
				string text2 = SPFirewallAssistant.BuildAddressString(addresses);
				ULS.SendTraceTag(7878474U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Creating firewall rule '{0}' for ports '{1}'.", new object[] { name, text });
				netFwRule = (SPFirewallAssistant.INetFwRule)new SPFirewallAssistant.NetFwRule();
				netFwRule.Name = name;
				netFwRule.Grouping = "SharePoint";
				netFwRule.Protocol = SPFirewallAssistant.IPProtocol.Tcp;
				netFwRule.LocalPorts = text;
				if (!string.IsNullOrEmpty(text2))
				{
					netFwRule.LocalAddresses = text2;
				}
				netFwRule.Direction = SPFirewallAssistant.RuleDirection.In;
				netFwRule.Action = SPFirewallAssistant.FirewallAction.Allow;
				netFwRule.EdgeTraversal = edgeTraversal;
				netFwRule.Enabled = true;
				netFwPolicy.Rules.Add(netFwRule);
				ULS.SendTraceTag(7878475U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Created firewall rule '{0}' for ports '{1}'.", new object[] { name, text });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7878476U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "The following error happened while adding a firewall rule named '{0}'. Add the rule manually.  {1}", new object[]
				{
					name,
					ex.ToString()
				});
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

		// Token: 0x0600884B RID: 34891 RVA: 0x003C41B8 File Offset: 0x003C23B8
		public static void DeleteRule(string name)
		{
			SPFirewallAssistant.INetFwPolicy2 netFwPolicy = null;
			try
			{
				netFwPolicy = (SPFirewallAssistant.INetFwPolicy2)new SPFirewallAssistant.NetFwPolicy2();
				netFwPolicy.Rules.Remove(name);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7878477U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "The following error happened while removing the firewall rule named {0}. Remove the rule manually.  {1}", new object[]
				{
					name,
					ex.ToString()
				});
			}
			finally
			{
				if (netFwPolicy != null)
				{
					Marshal.FinalReleaseComObject(netFwPolicy);
				}
			}
		}

		// Token: 0x0600884C RID: 34892 RVA: 0x003C4238 File Offset: 0x003C2438
		private static void ValidatePort(int port)
		{
			if (port < 1023 && port != 80)
			{
				ULS.SendTraceTag(7878478U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "{0} is not a valid port to open in the firewall.  Ports must be greater than 1022.", new object[] { port });
				throw new ArgumentException();
			}
		}

		// Token: 0x0600884D RID: 34893 RVA: 0x003C4280 File Offset: 0x003C2480
		private static string BuildPortString(IEnumerable<int> ports)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int num in ports)
			{
				SPFirewallAssistant.ValidatePort(num);
				stringBuilder.Append(num);
				stringBuilder.Append(',');
			}
			if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == ',')
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600884E RID: 34894 RVA: 0x003C4310 File Offset: 0x003C2510
		private static string BuildAddressString(IEnumerable<string> addresses)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in addresses)
			{
				stringBuilder.Append(text);
				stringBuilder.Append(',');
			}
			if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == ',')
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600884F RID: 34895 RVA: 0x003C439C File Offset: 0x003C259C
		public static void EnableFirewallRule(string name)
		{
			SPFirewallAssistant.INetFwPolicy2 netFwPolicy = null;
			SPFirewallAssistant.INetFwRule netFwRule = null;
			try
			{
				ULS.SendTraceTag(7878479U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Looking up firewall rule '{0}'", new object[] { name });
				netFwPolicy = (SPFirewallAssistant.INetFwPolicy2)new SPFirewallAssistant.NetFwPolicy2();
				try
				{
					netFwRule = netFwPolicy.Rules.Item(name);
					if (netFwRule != null)
					{
						ULS.SendTraceTag(7878480U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Enabling Firewall rule named '{0}'.", new object[] { name });
						if (netFwRule.Enabled)
						{
							ULS.SendTraceTag(7878481U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' is already enabled.", new object[] { name });
						}
						else
						{
							netFwRule.Enabled = true;
							ULS.SendTraceTag(7878482U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Enabled firewall rule named '{0}'.", new object[] { name });
						}
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(7878483U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' does not exist.", new object[] { name });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7878484U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "The following error happened while enabling a firewall rule named '{0}'. Enable the rule manually.  {1}", new object[]
				{
					name,
					ex.ToString()
				});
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

		// Token: 0x06008850 RID: 34896 RVA: 0x003C4530 File Offset: 0x003C2730
		internal static void EnableFirewallRule(string name, HashSet<string> translatedNames)
		{
			SPFirewallAssistant.INetFwPolicy2 netFwPolicy = null;
			SPFirewallAssistant.INetFwRule netFwRule = null;
			try
			{
				ULS.SendTraceTag(24171521U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Looking up firewall rule '{0}'", new object[] { name });
				netFwPolicy = (SPFirewallAssistant.INetFwPolicy2)new SPFirewallAssistant.NetFwPolicy2();
				try
				{
					netFwRule = netFwPolicy.Rules.Item(name);
					if (netFwRule != null)
					{
						ULS.SendTraceTag(24171522U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Enabling Firewall rule named '{0}'.", new object[] { name });
						if (netFwRule.Enabled)
						{
							ULS.SendTraceTag(24171523U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' is already enabled.", new object[] { name });
						}
						else
						{
							netFwRule.Enabled = true;
							ULS.SendTraceTag(24171524U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Enabled firewall rule named '{0}'.", new object[] { name });
						}
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(24171525U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' does not exist.", new object[] { name });
					if (translatedNames.Count > 0)
					{
						IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
						while (newEnum.MoveNext())
						{
							object obj = newEnum.Current;
							netFwRule = (SPFirewallAssistant.INetFwRule)obj;
							try
							{
								if (netFwRule != null && translatedNames.Contains(netFwRule.Name))
								{
									string name2 = netFwRule.Name;
									if (netFwRule.Enabled)
									{
										ULS.SendTraceTag(24171526U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' is already enabled.", new object[] { name2 });
									}
									else
									{
										netFwRule.Enabled = true;
										ULS.SendTraceTag(24171527U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Enabled firewall rule named '{0}'.", new object[] { name2 });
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
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24171528U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "The following error happened while enabling a firewall rule named '{0}'. Enable the rule manually.  {1}", new object[]
				{
					name,
					ex.ToString()
				});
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

		// Token: 0x06008851 RID: 34897 RVA: 0x003C479C File Offset: 0x003C299C
		internal static void EnableFirewallRules(string groupName)
		{
			SPFirewallAssistant.INetFwPolicy2 netFwPolicy = null;
			SPFirewallAssistant.INetFwRule netFwRule = null;
			if (string.IsNullOrEmpty(groupName))
			{
				ULS.SendTraceTag(24171529U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Firewall rule group name is null or empty.");
				return;
			}
			try
			{
				netFwPolicy = (SPFirewallAssistant.INetFwPolicy2)new SPFirewallAssistant.NetFwPolicy2();
				IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
				while (newEnum.MoveNext())
				{
					object obj = newEnum.Current;
					netFwRule = (SPFirewallAssistant.INetFwRule)obj;
					try
					{
						if (netFwRule != null && string.Compare(netFwRule.Grouping, groupName, CultureInfo.InvariantCulture, CompareOptions.Ordinal) == 0)
						{
							string name = netFwRule.Name;
							ULS.SendTraceTag(24171530U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Enabling firewall rule named '{0}'.", new object[] { name });
							if (netFwRule.Enabled)
							{
								ULS.SendTraceTag(24171531U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Firewall rule named '{0}' is already enabled.", new object[] { name });
							}
							else
							{
								netFwRule.Enabled = true;
								ULS.SendTraceTag(24171532U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "Enabled firewall rule named '{0}'.", new object[] { name });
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
				ULS.SendTraceTag(24171533U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "The following error happened while enabling firewall rule group named '{0}'. Enable the rule manually.  {1}", new object[]
				{
					groupName,
					ex.ToString()
				});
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

		// Token: 0x06008852 RID: 34898 RVA: 0x003C4950 File Offset: 0x003C2B50
		public static bool IsFirewallRuleEnabled(string name)
		{
			bool flag = false;
			SPFirewallAssistant.INetFwPolicy2 netFwPolicy = null;
			SPFirewallAssistant.INetFwRule netFwRule = null;
			try
			{
				ULS.SendTraceTag(7878485U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Verbose, "Looking up firewall rule '{0}'", new object[] { name });
				netFwPolicy = (SPFirewallAssistant.INetFwPolicy2)new SPFirewallAssistant.NetFwPolicy2();
				try
				{
					netFwRule = netFwPolicy.Rules.Item(name);
					if (netFwRule != null)
					{
						if (netFwRule.Enabled)
						{
							ULS.SendTraceTag(7878486U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Verbose, "Firewall rule named '{0}' is already enabled.", new object[] { name });
						}
						else
						{
							ULS.SendTraceTag(7878487U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' is not enabled.", new object[] { name });
						}
						flag = netFwRule.Enabled;
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(7878488U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' does not exist.", new object[] { name });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7878489U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "The following error happened while reading a firewall rule named '{0}'. Exception {1}", new object[]
				{
					name,
					ex.ToString()
				});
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
			return flag;
		}

		// Token: 0x06008853 RID: 34899 RVA: 0x003C4A9C File Offset: 0x003C2C9C
		internal static bool IsFirewallRuleEnabled(string name, HashSet<string> translatedNames)
		{
			bool flag = false;
			SPFirewallAssistant.INetFwPolicy2 netFwPolicy = null;
			SPFirewallAssistant.INetFwRule netFwRule = null;
			try
			{
				ULS.SendTraceTag(24171534U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Verbose, "Looking up firewall rule '{0}'", new object[] { name });
				netFwPolicy = (SPFirewallAssistant.INetFwPolicy2)new SPFirewallAssistant.NetFwPolicy2();
				try
				{
					netFwRule = netFwPolicy.Rules.Item(name);
					if (netFwRule != null)
					{
						if (netFwRule.Enabled)
						{
							ULS.SendTraceTag(24171535U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Verbose, "Firewall rule named '{0}' is already enabled.", new object[] { name });
						}
						else
						{
							ULS.SendTraceTag(24171536U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' is not enabled.", new object[] { name });
						}
						flag = netFwRule.Enabled;
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(24171537U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Medium, "Firewall rule named '{0}' does not exist.", new object[] { name });
					if (translatedNames.Count > 0)
					{
						IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
						while (newEnum.MoveNext())
						{
							object obj = newEnum.Current;
							netFwRule = (SPFirewallAssistant.INetFwRule)obj;
							try
							{
								if (netFwRule != null && translatedNames.Contains(netFwRule.Name))
								{
									flag = netFwRule.Enabled;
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
			catch (Exception ex)
			{
				ULS.SendTraceTag(24171538U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "The following error happened while reading a firewall rule named '{0}'. Exception {1}", new object[]
				{
					name,
					ex.ToString()
				});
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
			return flag;
		}

		// Token: 0x06008854 RID: 34900 RVA: 0x003C4C7C File Offset: 0x003C2E7C
		internal static bool IsFirewallRulesEnabled(string groupName)
		{
			bool flag = true;
			SPFirewallAssistant.INetFwPolicy2 netFwPolicy = null;
			SPFirewallAssistant.INetFwRule netFwRule = null;
			try
			{
				netFwPolicy = (SPFirewallAssistant.INetFwPolicy2)new SPFirewallAssistant.NetFwPolicy2();
				IEnumerator newEnum = netFwPolicy.Rules._NewEnum;
				while (newEnum.MoveNext())
				{
					object obj = newEnum.Current;
					netFwRule = (SPFirewallAssistant.INetFwRule)obj;
					try
					{
						if (netFwRule != null && string.Compare(netFwRule.Grouping, groupName, CultureInfo.InvariantCulture, CompareOptions.Ordinal) == 0 && !netFwRule.Enabled)
						{
							ULS.SendTraceTag(24171539U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.Verbose, "Firewall rule '{0}' of group '{1}' not enabled", new object[] { netFwRule.Name, netFwRule.Grouping });
							flag = false;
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
				ULS.SendTraceTag(24171540U, SPFirewallAssistant.ULS_Category, ULSTraceLevel.High, "The following error happened while reading firewall rule group named '{0}'. Exception {1}", new object[]
				{
					groupName,
					ex.ToString()
				});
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
			return flag;
		}

		// Token: 0x04004C6D RID: 19565
		private static readonly ULSCat ULS_Category = ULSCat.msoulscat_WSS_Topology;

		// Token: 0x02000C5C RID: 3164
		[Guid("98325047-C671-4174-8D81-DEFCD3F03186")]
		[ComVisible(false)]
		[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
		[ComImport]
		private interface INetFwPolicy2
		{
			// Token: 0x170028C3 RID: 10435
			// (get) Token: 0x06008856 RID: 34902
			long CurrentProfileTypes { get; }

			// Token: 0x06008857 RID: 34903
			bool get_FirewallEnabled(SPFirewallAssistant.FirewallProfileType2 profileType);

			// Token: 0x06008858 RID: 34904
			void set_FirewallEnabled(SPFirewallAssistant.FirewallProfileType2 profileType, bool enabled);

			// Token: 0x06008859 RID: 34905
			object get_ExcludedInterfaces(SPFirewallAssistant.FirewallProfileType2 profileType);

			// Token: 0x0600885A RID: 34906
			void set_ExcludedInterfaces(SPFirewallAssistant.FirewallProfileType2 profileType, object interfaces);

			// Token: 0x0600885B RID: 34907
			bool get_BlockAllInboundTraffic(SPFirewallAssistant.FirewallProfileType2 profileType);

			// Token: 0x0600885C RID: 34908
			void set_BlockAllInboundTraffic(SPFirewallAssistant.FirewallProfileType2 profileType, bool block);

			// Token: 0x0600885D RID: 34909
			bool get_NotificationsDisabled(SPFirewallAssistant.FirewallProfileType2 profileType);

			// Token: 0x0600885E RID: 34910
			void set_NotificationsDisabled(SPFirewallAssistant.FirewallProfileType2 profileType, bool disabled);

			// Token: 0x0600885F RID: 34911
			bool get_UnicastResponsesToMulticastBroadcastDisabled(SPFirewallAssistant.FirewallProfileType2 profileType);

			// Token: 0x06008860 RID: 34912
			void set_UnicastResponsesToMulticastBroadcastDisabled(SPFirewallAssistant.FirewallProfileType2 profileType, bool disabled);

			// Token: 0x170028C4 RID: 10436
			// (get) Token: 0x06008861 RID: 34913
			SPFirewallAssistant.INetFwRules Rules { get; }

			// Token: 0x170028C5 RID: 10437
			// (get) Token: 0x06008862 RID: 34914
			SPFirewallAssistant.INetFwServiceRestriction ServiceRestriction { get; }

			// Token: 0x06008863 RID: 34915
			void EnableRuleGroup(long profileTypesBitmask, string group, bool enable);

			// Token: 0x06008864 RID: 34916
			bool IsRuleGroupEnabled(long profileTypesMask, string group);

			// Token: 0x06008865 RID: 34917
			void RestoreLocalFirewallDefaults();

			// Token: 0x06008866 RID: 34918
			SPFirewallAssistant.FirewallAction get_DefaultInboundAction(SPFirewallAssistant.FirewallProfileType2 profileType);

			// Token: 0x06008867 RID: 34919
			void set_DefaultInboundAction(SPFirewallAssistant.FirewallProfileType2 profileType, SPFirewallAssistant.FirewallAction action);

			// Token: 0x06008868 RID: 34920
			SPFirewallAssistant.FirewallAction get_DefaultOutboundAction(SPFirewallAssistant.FirewallProfileType2 profileType);

			// Token: 0x06008869 RID: 34921
			void set_DefaultOutboundAction(SPFirewallAssistant.FirewallProfileType2 profileType, SPFirewallAssistant.FirewallAction action);

			// Token: 0x0600886A RID: 34922
			bool get_IsRuleGroupCurrentlyEnabled(string group);

			// Token: 0x0600886B RID: 34923
			void set_IsRuleGroupCurrentlyEnabled(string group, bool enabled);

			// Token: 0x170028C6 RID: 10438
			// (get) Token: 0x0600886C RID: 34924
			SPFirewallAssistant.ModifyState LocalPolicyModifyState { get; }
		}

		// Token: 0x02000C5D RID: 3165
		[ComVisible(false)]
		[Guid("9C4C6277-5027-441E-AFAE-CA1F542DA009")]
		[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
		[ComImport]
		private interface INetFwRules
		{
			// Token: 0x170028C7 RID: 10439
			// (get) Token: 0x0600886D RID: 34925
			long Count { get; }

			// Token: 0x0600886E RID: 34926
			void Add(SPFirewallAssistant.INetFwRule rule);

			// Token: 0x0600886F RID: 34927
			void Remove(string name);

			// Token: 0x06008870 RID: 34928
			SPFirewallAssistant.INetFwRule Item(string name);

			// Token: 0x170028C8 RID: 10440
			// (get) Token: 0x06008871 RID: 34929
			IEnumerator _NewEnum { get; }
		}

		// Token: 0x02000C5E RID: 3166
		[Guid("8267BBE3-F890-491C-B7B6-2DB1EF0E5D2B")]
		[ComVisible(false)]
		[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
		[ComImport]
		private interface INetFwServiceRestriction
		{
			// Token: 0x06008872 RID: 34930
			void RestrictService(string serviceName, string appName, bool restrictService, bool serviceSidRestricted);

			// Token: 0x06008873 RID: 34931
			bool ServiceRestricted(string serviceName, string appName);

			// Token: 0x170028C9 RID: 10441
			// (get) Token: 0x06008874 RID: 34932
			SPFirewallAssistant.INetFwRules Rules { get; }
		}

		// Token: 0x02000C5F RID: 3167
		[ComVisible(false)]
		[Guid("AF230D27-BABA-4E42-ACED-F524F22CFCE2")]
		[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
		[ComImport]
		private interface INetFwRule
		{
			// Token: 0x170028CA RID: 10442
			// (get) Token: 0x06008875 RID: 34933
			// (set) Token: 0x06008876 RID: 34934
			string Name { get; set; }

			// Token: 0x170028CB RID: 10443
			// (get) Token: 0x06008877 RID: 34935
			// (set) Token: 0x06008878 RID: 34936
			string Description { get; set; }

			// Token: 0x170028CC RID: 10444
			// (get) Token: 0x06008879 RID: 34937
			// (set) Token: 0x0600887A RID: 34938
			string ApplicationName { get; set; }

			// Token: 0x170028CD RID: 10445
			// (get) Token: 0x0600887B RID: 34939
			// (set) Token: 0x0600887C RID: 34940
			string ServiceName { get; set; }

			// Token: 0x170028CE RID: 10446
			// (get) Token: 0x0600887D RID: 34941
			// (set) Token: 0x0600887E RID: 34942
			SPFirewallAssistant.IPProtocol Protocol { get; set; }

			// Token: 0x170028CF RID: 10447
			// (get) Token: 0x0600887F RID: 34943
			// (set) Token: 0x06008880 RID: 34944
			string LocalPorts { get; set; }

			// Token: 0x170028D0 RID: 10448
			// (get) Token: 0x06008881 RID: 34945
			// (set) Token: 0x06008882 RID: 34946
			string RemotePorts { get; set; }

			// Token: 0x170028D1 RID: 10449
			// (get) Token: 0x06008883 RID: 34947
			// (set) Token: 0x06008884 RID: 34948
			string LocalAddresses { get; set; }

			// Token: 0x170028D2 RID: 10450
			// (get) Token: 0x06008885 RID: 34949
			// (set) Token: 0x06008886 RID: 34950
			string RemoteAddresses { get; set; }

			// Token: 0x170028D3 RID: 10451
			// (get) Token: 0x06008887 RID: 34951
			// (set) Token: 0x06008888 RID: 34952
			string IcmpTypesAndCodes { get; set; }

			// Token: 0x170028D4 RID: 10452
			// (get) Token: 0x06008889 RID: 34953
			// (set) Token: 0x0600888A RID: 34954
			SPFirewallAssistant.RuleDirection Direction { get; set; }

			// Token: 0x170028D5 RID: 10453
			// (get) Token: 0x0600888B RID: 34955
			// (set) Token: 0x0600888C RID: 34956
			object Interfaces { get; set; }

			// Token: 0x170028D6 RID: 10454
			// (get) Token: 0x0600888D RID: 34957
			// (set) Token: 0x0600888E RID: 34958
			string InterfaceTypes { get; set; }

			// Token: 0x170028D7 RID: 10455
			// (get) Token: 0x0600888F RID: 34959
			// (set) Token: 0x06008890 RID: 34960
			bool Enabled { get; set; }

			// Token: 0x170028D8 RID: 10456
			// (get) Token: 0x06008891 RID: 34961
			// (set) Token: 0x06008892 RID: 34962
			string Grouping { get; set; }

			// Token: 0x170028D9 RID: 10457
			// (get) Token: 0x06008893 RID: 34963
			// (set) Token: 0x06008894 RID: 34964
			SPFirewallAssistant.FirewallProfileType2 Profiles { get; set; }

			// Token: 0x170028DA RID: 10458
			// (get) Token: 0x06008895 RID: 34965
			// (set) Token: 0x06008896 RID: 34966
			bool EdgeTraversal { get; set; }

			// Token: 0x170028DB RID: 10459
			// (get) Token: 0x06008897 RID: 34967
			// (set) Token: 0x06008898 RID: 34968
			SPFirewallAssistant.FirewallAction Action { get; set; }
		}

		// Token: 0x02000C60 RID: 3168
		[Guid("E2B3C97F-6AE1-41AC-817A-F6F92166D7DD")]
		[ComVisible(false)]
		[ComImport]
		private class NetFwPolicy2
		{
			// Token: 0x06008899 RID: 34969
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			public extern NetFwPolicy2();
		}

		// Token: 0x02000C61 RID: 3169
		[ComVisible(false)]
		[Guid("2C5BC43E-3369-4C33-AB0C-BE9469677AF4")]
		[ComImport]
		private class NetFwRule
		{
			// Token: 0x0600889A RID: 34970
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			public extern NetFwRule();
		}

		// Token: 0x02000C62 RID: 3170
		private enum FirewallProfileType
		{
			// Token: 0x04004C6F RID: 19567
			Domain,
			// Token: 0x04004C70 RID: 19568
			Standard,
			// Token: 0x04004C71 RID: 19569
			Current
		}

		// Token: 0x02000C63 RID: 3171
		[Flags]
		private enum FirewallProfileType2 : long
		{
			// Token: 0x04004C73 RID: 19571
			Domain = 1L,
			// Token: 0x04004C74 RID: 19572
			Private = 2L,
			// Token: 0x04004C75 RID: 19573
			Public = 4L,
			// Token: 0x04004C76 RID: 19574
			All = 2147483647L
		}

		// Token: 0x02000C64 RID: 3172
		private enum ModifyState
		{
			// Token: 0x04004C78 RID: 19576
			Ok,
			// Token: 0x04004C79 RID: 19577
			GroupPolicyOverride,
			// Token: 0x04004C7A RID: 19578
			InboundBlocked
		}

		// Token: 0x02000C65 RID: 3173
		private enum RuleDirection
		{
			// Token: 0x04004C7C RID: 19580
			In = 1,
			// Token: 0x04004C7D RID: 19581
			Out
		}

		// Token: 0x02000C66 RID: 3174
		private enum FirewallAction
		{
			// Token: 0x04004C7F RID: 19583
			Block,
			// Token: 0x04004C80 RID: 19584
			Allow
		}

		// Token: 0x02000C67 RID: 3175
		private enum IPVersion
		{
			// Token: 0x04004C82 RID: 19586
			IPv4,
			// Token: 0x04004C83 RID: 19587
			IPv6,
			// Token: 0x04004C84 RID: 19588
			IPAny
		}

		// Token: 0x02000C68 RID: 3176
		private enum IPProtocol : long
		{
			// Token: 0x04004C86 RID: 19590
			ICMPv4 = 1L,
			// Token: 0x04004C87 RID: 19591
			Tcp = 6L,
			// Token: 0x04004C88 RID: 19592
			Udp = 17L,
			// Token: 0x04004C89 RID: 19593
			ICMPv6 = 58L,
			// Token: 0x04004C8A RID: 19594
			Any = 256L
		}

		// Token: 0x02000C69 RID: 3177
		private enum Scope
		{
			// Token: 0x04004C8C RID: 19596
			All,
			// Token: 0x04004C8D RID: 19597
			Subnet,
			// Token: 0x04004C8E RID: 19598
			Custom
		}

		// Token: 0x02000C6A RID: 3178
		private enum ServiceType
		{
			// Token: 0x04004C90 RID: 19600
			FileAndPrint,
			// Token: 0x04004C91 RID: 19601
			UPnP,
			// Token: 0x04004C92 RID: 19602
			RemoteDesktop,
			// Token: 0x04004C93 RID: 19603
			None
		}
	}
}

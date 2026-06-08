using System;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009C2 RID: 2498
	internal static class SPServiceConnectionPoint
	{
		// Token: 0x17001D57 RID: 7511
		// (get) Token: 0x0600676D RID: 26477 RVA: 0x0030C320 File Offset: 0x0030A520
		internal static string LocalFarmScpUrl
		{
			get
			{
				string sharePointContainerDistinguishedName = SPServiceConnectionPoint.GetSharePointContainerDistinguishedName();
				return SPServiceConnectionPoint.GetLdapUrlForLocalFarmScp(sharePointContainerDistinguishedName);
			}
		}

		// Token: 0x17001D58 RID: 7512
		// (get) Token: 0x0600676E RID: 26478 RVA: 0x0030C33C File Offset: 0x0030A53C
		internal static string SharePointContainerUrl
		{
			get
			{
				string sharePointContainerDistinguishedName = SPServiceConnectionPoint.GetSharePointContainerDistinguishedName();
				return SPServiceConnectionPoint.GetLdapUrl(sharePointContainerDistinguishedName);
			}
		}

		// Token: 0x0600676F RID: 26479 RVA: 0x0030C358 File Offset: 0x0030A558
		internal static string RetrieveServiceBindingInformation()
		{
			string text = string.Empty;
			if (SPServiceConnectionPoint.JoinedToDomain())
			{
				string localFarmScpUrl = SPServiceConnectionPoint.LocalFarmScpUrl;
				if (DirectoryEntry.Exists(localFarmScpUrl))
				{
					using (DirectoryEntry directoryEntry = new DirectoryEntry(localFarmScpUrl, null, null, AuthenticationTypes.Secure))
					{
						text = directoryEntry.Properties["serviceBindingInformation"].Value as string;
					}
				}
			}
			return text;
		}

		// Token: 0x06006770 RID: 26480 RVA: 0x0030C3C4 File Offset: 0x0030A5C4
		internal static void Ensure(string serviceBindingInformation)
		{
			if (!SPServiceConnectionPoint.JoinedToDomain())
			{
				ULS.SendTraceTag(946694515U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Computer is not joined to domain. Will not attempt to add service connection point");
				return;
			}
			string sharePointContainerDistinguishedName = SPServiceConnectionPoint.GetSharePointContainerDistinguishedName();
			string ldapUrl = SPServiceConnectionPoint.GetLdapUrl(sharePointContainerDistinguishedName);
			if (!DirectoryEntry.Exists(ldapUrl))
			{
				throw new SPException(SPResource.GetString("SharePointADContainerNotFound", new object[] { ldapUrl }));
			}
			string ldapUrlForLocalFarmScp = SPServiceConnectionPoint.GetLdapUrlForLocalFarmScp(sharePointContainerDistinguishedName);
			DirectoryEntry directoryEntry = null;
			if (!DirectoryEntry.Exists(ldapUrlForLocalFarmScp))
			{
				ULS.SendTraceTag(946694516U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the Service Connection Point for local farm at '{0}'.", new object[] { ldapUrlForLocalFarmScp });
				using (DirectoryEntry directoryEntry2 = new DirectoryEntry(ldapUrl, null, null, AuthenticationTypes.Secure))
				{
					directoryEntry = directoryEntry2.Children.Add("CN=" + SPFarm.Local.Id, "serviceConnectionPoint");
					goto IL_00FB;
				}
			}
			ULS.SendTraceTag(946694517U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating the Service Connection Point for local farm at '{0}'.", new object[] { ldapUrlForLocalFarmScp });
			directoryEntry = new DirectoryEntry(ldapUrlForLocalFarmScp, null, null, AuthenticationTypes.Secure);
			IL_00FB:
			using (directoryEntry)
			{
				ULS.SendTraceTag(946694519U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Setting the serviceBindingInformation in Service Connection Point to '{0}'.", new object[] { serviceBindingInformation });
				directoryEntry.Properties["serviceBindingInformation"].Value = serviceBindingInformation;
				directoryEntry.CommitChanges();
			}
			ULS.SendTraceTag(946695021U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully ensured the Service Connection Point for local farm at '{0}'.", new object[] { ldapUrlForLocalFarmScp });
		}

		// Token: 0x06006771 RID: 26481 RVA: 0x0030C560 File Offset: 0x0030A760
		internal static void Delete()
		{
			if (!SPServiceConnectionPoint.JoinedToDomain())
			{
				ULS.SendTraceTag(946695028U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Computer is not joined to domain. Will not attempt to delete service connection point");
				return;
			}
			string localFarmScpUrl = SPServiceConnectionPoint.LocalFarmScpUrl;
			if (DirectoryEntry.Exists(localFarmScpUrl))
			{
				ULS.SendTraceTag(946695029U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting the Service Connection Point for local farm at '{0}'.", new object[] { localFarmScpUrl });
				using (DirectoryEntry directoryEntry = new DirectoryEntry(localFarmScpUrl, null, null, AuthenticationTypes.Secure))
				{
					directoryEntry.DeleteTree();
					directoryEntry.CommitChanges();
				}
			}
		}

		// Token: 0x06006772 RID: 26482 RVA: 0x0030C5F0 File Offset: 0x0030A7F0
		internal static bool JoinedToDomain()
		{
			bool flag;
			try
			{
				using (Domain.GetComputerDomain())
				{
					flag = true;
				}
			}
			catch (ActiveDirectoryObjectNotFoundException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06006773 RID: 26483 RVA: 0x0030C634 File Offset: 0x0030A834
		private static string GetLdapUrl(string path)
		{
			return string.Format(CultureInfo.InvariantCulture, SPServiceConnectionPoint.LdapUrlFormatString, new object[] { path });
		}

		// Token: 0x06006774 RID: 26484 RVA: 0x0030C65C File Offset: 0x0030A85C
		private static string GetLdapUrlForLocalFarmScp(string containerName)
		{
			return SPServiceConnectionPoint.GetLdapUrl(string.Concat(new object[]
			{
				"CN=",
				SPFarm.Local.Id,
				",",
				containerName
			}));
		}

		// Token: 0x06006775 RID: 26485 RVA: 0x0030C6A4 File Offset: 0x0030A8A4
		private static string GetSharePointContainerDistinguishedName()
		{
			string text = string.Empty;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPServiceConnectionPoint.SharePointContainerDistinguishedNameRegistryKey))
			{
				if (registryKey != null)
				{
					text = registryKey.GetValue(SPServiceConnectionPoint.SharePointContainerDistinguishedNameRegistryValue) as string;
					ULS.SendTraceTag(946695030U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found ContainerDistinguished name in the registry key with value : {0}", new object[] { text });
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "CN=Microsoft SharePoint Products,CN=System";
			}
			else if (-1 == text.IndexOf("CN", StringComparison.OrdinalIgnoreCase))
			{
				throw new SPException(SPResource.GetString("InvalidADContainerName", new object[0]));
			}
			if (-1 == text.IndexOf("DC", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					using (Domain computerDomain = Domain.GetComputerDomain())
					{
						string text2 = string.Empty;
						using (DirectoryEntry directoryEntry = computerDomain.GetDirectoryEntry())
						{
							text2 = directoryEntry.Properties["distinguishedName"].Value as string;
						}
						text = text + "," + text2;
					}
				}
				catch (ActiveDirectoryObjectNotFoundException ex)
				{
					ULS.SendTraceTag(946695031U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to find the Microsoft SharePoint Products container in AD: {0}", new object[] { ex });
					throw;
				}
			}
			ULS.SendTraceTag(946695224U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Returning ContainerDistinguishedName value: {0}", new object[] { text });
			return text;
		}

		// Token: 0x04003D7F RID: 15743
		private static string LdapUrlFormatString = "LDAP://{0}";

		// Token: 0x04003D80 RID: 15744
		private static string SharePointContainerDistinguishedNameRegistryKey = "Software\\Policies\\Microsoft\\SharePoint";

		// Token: 0x04003D81 RID: 15745
		private static string SharePointContainerDistinguishedNameRegistryValue = "ContainerDistinguishedName";
	}
}

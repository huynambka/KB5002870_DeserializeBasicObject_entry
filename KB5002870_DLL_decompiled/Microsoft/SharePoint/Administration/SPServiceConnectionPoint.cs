using System;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal static class SPServiceConnectionPoint
{
	private static string LdapUrlFormatString = "LDAP://{0}";

	private static string SharePointContainerDistinguishedNameRegistryKey = "Software\\Policies\\Microsoft\\SharePoint";

	private static string SharePointContainerDistinguishedNameRegistryValue = "ContainerDistinguishedName";

	internal static string LocalFarmScpUrl
	{
		get
		{
			string sharePointContainerDistinguishedName = GetSharePointContainerDistinguishedName();
			return GetLdapUrlForLocalFarmScp(sharePointContainerDistinguishedName);
		}
	}

	internal static string SharePointContainerUrl
	{
		get
		{
			string sharePointContainerDistinguishedName = GetSharePointContainerDistinguishedName();
			return GetLdapUrl(sharePointContainerDistinguishedName);
		}
	}

	internal static string RetrieveServiceBindingInformation()
	{
		string result = string.Empty;
		if (JoinedToDomain())
		{
			string localFarmScpUrl = LocalFarmScpUrl;
			if (DirectoryEntry.Exists(localFarmScpUrl))
			{
				using DirectoryEntry directoryEntry = new DirectoryEntry(localFarmScpUrl, null, null, AuthenticationTypes.Secure);
				result = directoryEntry.Properties["serviceBindingInformation"].Value as string;
			}
		}
		return result;
	}

	internal static void Ensure(string serviceBindingInformation)
	{
		if (!JoinedToDomain())
		{
			ULS.SendTraceTag(946694515u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Computer is not joined to domain. Will not attempt to add service connection point");
			return;
		}
		string sharePointContainerDistinguishedName = GetSharePointContainerDistinguishedName();
		string ldapUrl = GetLdapUrl(sharePointContainerDistinguishedName);
		if (!DirectoryEntry.Exists(ldapUrl))
		{
			throw new SPException(SPResource.GetString("SharePointADContainerNotFound", ldapUrl));
		}
		string ldapUrlForLocalFarmScp = GetLdapUrlForLocalFarmScp(sharePointContainerDistinguishedName);
		DirectoryEntry directoryEntry = null;
		if (!DirectoryEntry.Exists(ldapUrlForLocalFarmScp))
		{
			ULS.SendTraceTag(946694516u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the Service Connection Point for local farm at '{0}'.", ldapUrlForLocalFarmScp);
			using DirectoryEntry directoryEntry2 = new DirectoryEntry(ldapUrl, null, null, AuthenticationTypes.Secure);
			directoryEntry = directoryEntry2.Children.Add("CN=" + SPFarm.Local.Id, "serviceConnectionPoint");
		}
		else
		{
			ULS.SendTraceTag(946694517u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating the Service Connection Point for local farm at '{0}'.", ldapUrlForLocalFarmScp);
			directoryEntry = new DirectoryEntry(ldapUrlForLocalFarmScp, null, null, AuthenticationTypes.Secure);
		}
		using (directoryEntry)
		{
			ULS.SendTraceTag(946694519u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Setting the serviceBindingInformation in Service Connection Point to '{0}'.", serviceBindingInformation);
			directoryEntry.Properties["serviceBindingInformation"].Value = serviceBindingInformation;
			directoryEntry.CommitChanges();
		}
		ULS.SendTraceTag(946695021u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully ensured the Service Connection Point for local farm at '{0}'.", ldapUrlForLocalFarmScp);
	}

	internal static void Delete()
	{
		if (!JoinedToDomain())
		{
			ULS.SendTraceTag(946695028u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Computer is not joined to domain. Will not attempt to delete service connection point");
			return;
		}
		string localFarmScpUrl = LocalFarmScpUrl;
		if (!DirectoryEntry.Exists(localFarmScpUrl))
		{
			return;
		}
		ULS.SendTraceTag(946695029u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting the Service Connection Point for local farm at '{0}'.", localFarmScpUrl);
		using DirectoryEntry directoryEntry = new DirectoryEntry(localFarmScpUrl, null, null, AuthenticationTypes.Secure);
		directoryEntry.DeleteTree();
		directoryEntry.CommitChanges();
	}

	internal static bool JoinedToDomain()
	{
		try
		{
			using (Domain.GetComputerDomain())
			{
				return true;
			}
		}
		catch (ActiveDirectoryObjectNotFoundException)
		{
			return false;
		}
	}

	private static string GetLdapUrl(string path)
	{
		return string.Format(CultureInfo.InvariantCulture, LdapUrlFormatString, new object[1] { path });
	}

	private static string GetLdapUrlForLocalFarmScp(string containerName)
	{
		return GetLdapUrl(string.Concat("CN=", SPFarm.Local.Id, ",", containerName));
	}

	private static string GetSharePointContainerDistinguishedName()
	{
		string text = string.Empty;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SharePointContainerDistinguishedNameRegistryKey))
		{
			if (registryKey != null)
			{
				text = registryKey.GetValue(SharePointContainerDistinguishedNameRegistryValue) as string;
				ULS.SendTraceTag(946695030u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found ContainerDistinguished name in the registry key with value : {0}", text);
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "CN=Microsoft SharePoint Products,CN=System";
		}
		else if (-1 == text.IndexOf("CN", StringComparison.OrdinalIgnoreCase))
		{
			throw new SPException(SPResource.GetString("InvalidADContainerName"));
		}
		if (-1 == text.IndexOf("DC", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				using Domain domain = Domain.GetComputerDomain();
				string text2 = string.Empty;
				using (DirectoryEntry directoryEntry = domain.GetDirectoryEntry())
				{
					text2 = directoryEntry.Properties["distinguishedName"].Value as string;
				}
				text = text + "," + text2;
			}
			catch (ActiveDirectoryObjectNotFoundException ex)
			{
				ULS.SendTraceTag(946695031u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to find the Microsoft SharePoint Products container in AD: {0}", ex);
				throw;
			}
		}
		ULS.SendTraceTag(946695224u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Returning ContainerDistinguishedName value: {0}", text);
		return text;
	}
}

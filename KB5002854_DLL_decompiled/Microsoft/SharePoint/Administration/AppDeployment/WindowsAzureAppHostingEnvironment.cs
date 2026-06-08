using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WindowsAzureAppHostingEnvironment : SPPersistedObject
{
	private static Guid persistedObjectGuid = new Guid("6F2F4EEA-5807-4D9D-A9E7-817B595AC3D3");

	private static string persistedObjectName = "WindowsAzureAppHostingEnvironmentPersistedObject";

	private static WindowsAzureAppHostingEnvironment local = null;

	[Persisted]
	private string webSpaceRegion;

	[Persisted]
	private string webSpaceName;

	[Persisted]
	private Uri azureManagementPortal;

	[Persisted]
	private Uri azureAccountPortal;

	[Persisted]
	private Uri webSiteManagementEndpoint;

	[Persisted]
	private string hostNameFormat;

	[Persisted]
	private Uri databaseManagementEndpoint;

	[Persisted]
	private string databaseFirewallIpAddressRanges;

	public static WindowsAzureAppHostingEnvironment Local
	{
		get
		{
			if (local == null)
			{
				SPFarm sPFarm = SPFarm.Local;
				local = sPFarm.GetObject(persistedObjectGuid) as WindowsAzureAppHostingEnvironment;
				if (local == null)
				{
					local = new WindowsAzureAppHostingEnvironment(persistedObjectName, SPFarm.Local, persistedObjectGuid);
					string value = sPFarm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
					string format = (value.Equals("DataCenter") ? "NetworkAppProperties_{0}" : "DefaultNetworkAppProperties_{0}");
					string format2 = "DefaultServiceAppProperties_{0}";
					local.WebSpaceGeoRegion = sPFarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, format, new object[1] { "PublicAzureAppDeployment.WebSpaceGeoRegion" }));
					local.WebSpaceName = sPFarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, format, new object[1] { "PublicAzureAppDeployment.WebSpaceName" }));
					local.WebSiteHostNameFormat = sPFarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { "PublicAzureAppDeployment.WebSiteHostNameFormat" }));
					Uri result = null;
					if (Uri.TryCreate(sPFarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { "PublicAzureAppDeployment.ManagementPortalUri" })), UriKind.Absolute, out result))
					{
						local.ManagementPortalUri = result;
					}
					Uri result2 = null;
					if (Uri.TryCreate(sPFarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { "PublicAzureAppDeployment.AccountPortalUri" })), UriKind.Absolute, out result2))
					{
						local.AccountPortalUri = result2;
					}
					Uri result3 = null;
					if (Uri.TryCreate(sPFarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { "PublicAzureAppDeployment.WebSiteManagementEndPointUri" })), UriKind.Absolute, out result3))
					{
						local.WebSiteManagementEndpointUri = result3;
					}
					local.Update();
				}
			}
			return local;
		}
	}

	public string WebSpaceGeoRegion
	{
		get
		{
			return webSpaceRegion;
		}
		set
		{
			webSpaceRegion = value;
		}
	}

	public string WebSpaceName
	{
		get
		{
			return webSpaceName;
		}
		set
		{
			webSpaceName = value;
		}
	}

	public Uri ManagementPortalUri
	{
		get
		{
			return azureManagementPortal;
		}
		set
		{
			azureManagementPortal = value;
		}
	}

	public Uri AccountPortalUri
	{
		get
		{
			return azureAccountPortal;
		}
		set
		{
			azureAccountPortal = value;
		}
	}

	public Uri WebSiteManagementEndpointUri
	{
		get
		{
			return webSiteManagementEndpoint;
		}
		set
		{
			webSiteManagementEndpoint = value;
		}
	}

	public string WebSiteHostNameFormat
	{
		get
		{
			return hostNameFormat;
		}
		set
		{
			hostNameFormat = value;
		}
	}

	public Uri DatabaseManagementEndpointUri
	{
		get
		{
			return databaseManagementEndpoint;
		}
		set
		{
			databaseManagementEndpoint = value;
		}
	}

	public IEnumerable<IPAddressRange> DatabaseFirewallIpAddressRanges
	{
		get
		{
			List<IPAddressRange> list = new List<IPAddressRange>();
			string[] array = databaseFirewallIpAddressRanges.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split('-');
				IPAddress startAddress = IPAddress.Parse(array3[0]);
				IPAddress endAddress = IPAddress.Parse(array3[1]);
				list.Add(new IPAddressRange(startAddress, endAddress));
			}
			return list;
		}
		set
		{
			foreach (IPAddressRange item in value)
			{
				string text = databaseFirewallIpAddressRanges;
				databaseFirewallIpAddressRanges = text + item.StartIPAddress.ToString() + "-" + item.EndIPAddress.ToString() + ";";
			}
		}
	}

	public WindowsAzureAppHostingEnvironment()
	{
	}

	private WindowsAzureAppHostingEnvironment(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}

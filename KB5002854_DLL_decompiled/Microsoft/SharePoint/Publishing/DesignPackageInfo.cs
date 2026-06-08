using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ClientCallableType(ServerTypeId = "5332B37D-A6D1-4231-83CD-D7DD274540B7", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DesignPackageInfo : IEquatable<DesignPackageInfo>
{
	internal static readonly int DefaultMajorVersion = 1;

	internal static readonly int DefaultMinorVersion = 0;

	internal string PackageFileName { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string PackageName { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid PackageGuid { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int MinorVersion { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int MajorVersion { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal DesignPackageInfo()
	{
		PackageGuid = Guid.Empty;
	}

	[ClientCallableMethod(Name = "DesignPackageInfoForSmallBusiness", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DesignPackageInfo(string name, Guid id, int majorVersion, int minorVersion)
	{
		PackageName = name;
		PackageGuid = id;
		MajorVersion = majorVersion;
		MinorVersion = minorVersion;
	}

	internal DesignPackageInfo(string packageFileName)
	{
		PackageFileName = packageFileName;
		PackageGuid = Guid.Empty;
		MajorVersion = DefaultMajorVersion;
		MinorVersion = DefaultMinorVersion;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		string text = " v" + MajorVersion + "." + MinorVersion;
		if (PackageGuid != Guid.Empty)
		{
			return string.Concat(PackageGuid, text);
		}
		return PackageName + text;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Equals(DesignPackageInfo info)
	{
		if (PackageGuid.Equals(info.PackageGuid) && MajorVersion.Equals(info.MajorVersion))
		{
			return MinorVersion.Equals(info.MinorVersion);
		}
		return false;
	}

	internal bool IsEnterprise(SPSite site)
	{
		if (!site.IsSmallBusinessWebsite())
		{
			return PackageGuid == Guid.Empty;
		}
		return false;
	}

	internal bool IsPackageAppliedInSmallBusinessWebsite(SPSite site)
	{
		if (site.IsSmallBusinessWebsite())
		{
			return PackageGuid != Guid.Empty;
		}
		return false;
	}
}

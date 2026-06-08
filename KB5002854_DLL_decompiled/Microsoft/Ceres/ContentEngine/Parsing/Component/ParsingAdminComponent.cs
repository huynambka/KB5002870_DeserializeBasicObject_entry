using System;
using Microsoft.Ceres.CoreServices.AdminService;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Management;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Services.Package;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

public class ParsingAdminComponent : AbstractManageableCoreClient
{
	private const string ComponentName = "ParsingAdminComponent - ";

	private bool agentsRegistered;

	public override Type ConfigurationType => null;

	[Injected]
	public INodeLocal NodeLocal { get; set; }

	[Injected(Optional = true)]
	public IBasicAdminService BasicAdminService { get; set; }

	[Injected]
	public IPackageManager PackageManager { get; set; }

	public override void Activating()
	{
		if (!agentsRegistered)
		{
			agentsRegistered = true;
			IParsingAdminService adminService = new ParsingAdminService(PackageManager, this);
			((AbstractManageableCoreClient)this).RegisterManagementAgent((IManagementAgent)(object)new ParsingManagementAgent("Parsing/Admin", adminService));
			ULS.SendTraceTag(2216129u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, "ParsingAdminComponent - Registered parsing admin agent.");
		}
	}

	internal void CheckPrimary()
	{
		if (!BasicAdminService.IsPrimary)
		{
			throw new InvalidOperationException(Resources.SF_ComponentNotOnPrimaryAdminNode);
		}
	}
}

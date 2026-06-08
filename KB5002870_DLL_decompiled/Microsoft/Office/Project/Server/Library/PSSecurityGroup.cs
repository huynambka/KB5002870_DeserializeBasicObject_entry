using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct PSSecurityGroup
{
	public static readonly Guid Administrators = new Guid("69FC9D0D-0B5F-4F4A-A9EF-C05A60EB5236");

	[Obsolete("Use PortfolioViewers instead")]
	public static readonly Guid Executives = new Guid("D04E3835-AC77-4F18-BFA2-5EFF8EDB7917");

	public static readonly Guid PortfolioViewers = new Guid("D04E3835-AC77-4F18-BFA2-5EFF8EDB7917");

	public static readonly Guid PortfolioManagers = new Guid("C18B1372-24A4-4C4E-B8AC-C9AC7AD5037A");

	public static readonly Guid ProjectManagers = new Guid("13EA50FF-DCD1-455A-844A-4DF08AF90808");

	public static readonly Guid ProposalReviewers = new Guid("87983F58-F88A-4FBC-95ED-9B65D55EC388");

	public static readonly Guid ResourceManagers = new Guid("211F355D-10BB-40ED-AB3D-C123639867D2");

	public static readonly Guid TeamLeads = new Guid("37B22009-0EAB-44C0-A475-8FA0F2A96EE9");

	public static readonly Guid TeamMembers = new Guid("52C15C90-0378-4650-BA4F-05AED6B9493A");

	[Obsolete("The TenantAdministrators no longer exists as an built-in security group.")]
	public static readonly Guid TenantAdministrators = new Guid("2B5FE2C1-7B9B-499b-BD38-AE3E52F3D36A");

	public static bool IsDefault(Guid guid)
	{
		if (!Administrators.Equals(guid) && !PortfolioViewers.Equals(guid) && !PortfolioManagers.Equals(guid) && !ProjectManagers.Equals(guid) && !ProposalReviewers.Equals(guid) && !ResourceManagers.Equals(guid) && !TeamLeads.Equals(guid))
		{
			return TeamMembers.Equals(guid);
		}
		return true;
	}
}

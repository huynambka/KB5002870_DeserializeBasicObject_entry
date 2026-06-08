using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Security;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UserProfileClaimProvider : SPClaimProvider
{
	public override string Name
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool SupportsEntityInformation
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool SupportsHierarchy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool SupportsResolve
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool SupportsSearch
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string UserProfileClaimProviderName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileClaimProvider(string displayName)
	{
	}

	protected override void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
	{
	}

	protected override void FillClaimsForEntity(Uri context, SPClaim entity, SPClaimProviderContext claimProviderContext, List<SPClaim> claims)
	{
	}

	protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
	{
	}

	protected override void FillClaimTypes(List<string> claimTypes)
	{
	}

	protected override void FillClaimValueTypes(List<string> claimValueTypes)
	{
	}

	protected override void FillEntityTypes(List<string> entityTypes)
	{
	}

	protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
	{
	}

	protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
	{
	}

	protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
	{
	}

	protected override void FillSchema(SPProviderSchema schema)
	{
	}

	protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
	{
	}
}

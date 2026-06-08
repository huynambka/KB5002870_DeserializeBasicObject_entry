using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPClaimHierarchyProvider
{
	internal static string ProviderNamePrefix = "_HierarchyProvider_";

	public abstract string Name { get; }

	public SPProviderSchema Schema
	{
		get
		{
			SPProviderSchema sPProviderSchema = new SPProviderSchema();
			try
			{
				FillSchema(sPProviderSchema);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731343981u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error retrieving schema for hierarchy provider: {0}, {1)", Name, ex);
				throw;
			}
			sPProviderSchema.ProviderName = ProviderNamePrefix + Name;
			sPProviderSchema.DisplayName = GetLocalizedDisplayName();
			sPProviderSchema.SupportsHierarchy = true;
			return sPProviderSchema;
		}
	}

	protected virtual void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
	{
		if (culture == null)
		{
			throw new ArgumentNullException("culture");
		}
		localizedName = null;
	}

	public abstract void FillSchema(SPProviderSchema schema);

	public abstract void FillHierarchy(Uri context, List<SPProviderHierarchyTree> inHierarchies, SPProviderHierarchyTree result);

	public abstract void FillMetadata(Uri context, SPProviderHierarchyTree hierarchy);

	public abstract SPProviderHierarchyTree GetHierarchy(Uri context, string hierarchyNodeID, int numberOfLevels);

	public string GetLocalizedDisplayName()
	{
		string localizedName = null;
		SPResource.GetString("AllUserClaimProviderName");
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		if (currentUICulture == null)
		{
			ULS.SendTraceTag(898125u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Thread has no ui culture using default non localized name.");
			localizedName = Name;
		}
		else
		{
			using (new SPMonitoredScope("SPClaimHierarchyProvider.GetLocalizedDisplayName()"))
			{
				try
				{
					FillDefaultLocalizedDisplayName(currentUICulture, out localizedName);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.GetLocalizedDisplayName()", ex.Message);
					throw;
				}
			}
			if (string.IsNullOrEmpty(localizedName))
			{
				ULS.SendTraceTag(898126u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "No localized display name found so using default non localized name.");
				localizedName = Name;
			}
		}
		return localizedName;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B1B RID: 6939
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPClaimHierarchyProvider
	{
		// Token: 0x17005453 RID: 21587
		// (get) Token: 0x06011406 RID: 70662
		public abstract string Name { get; }

		// Token: 0x06011407 RID: 70663 RVA: 0x006B217C File Offset: 0x006B037C
		protected virtual void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			localizedName = null;
		}

		// Token: 0x06011408 RID: 70664
		public abstract void FillSchema(SPProviderSchema schema);

		// Token: 0x06011409 RID: 70665
		public abstract void FillHierarchy(Uri context, List<SPProviderHierarchyTree> inHierarchies, SPProviderHierarchyTree result);

		// Token: 0x0601140A RID: 70666
		public abstract void FillMetadata(Uri context, SPProviderHierarchyTree hierarchy);

		// Token: 0x0601140B RID: 70667
		public abstract SPProviderHierarchyTree GetHierarchy(Uri context, string hierarchyNodeID, int numberOfLevels);

		// Token: 0x0601140C RID: 70668 RVA: 0x006B2190 File Offset: 0x006B0390
		public string GetLocalizedDisplayName()
		{
			string text = null;
			SPResource.GetString("AllUserClaimProviderName", new object[0]);
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			if (currentUICulture == null)
			{
				ULS.SendTraceTag(898125U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Thread has no ui culture using default non localized name.");
				text = this.Name;
			}
			else
			{
				using (new SPMonitoredScope("SPClaimHierarchyProvider.GetLocalizedDisplayName()"))
				{
					try
					{
						this.FillDefaultLocalizedDisplayName(currentUICulture, out text);
					}
					catch (Exception ex)
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.GetLocalizedDisplayName()", ex.Message);
						throw;
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(898126U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "No localized display name found so using default non localized name.");
					text = this.Name;
				}
			}
			return text;
		}

		// Token: 0x17005454 RID: 21588
		// (get) Token: 0x0601140D RID: 70669 RVA: 0x006B2260 File Offset: 0x006B0460
		public SPProviderSchema Schema
		{
			get
			{
				SPProviderSchema spproviderSchema = new SPProviderSchema();
				try
				{
					this.FillSchema(spproviderSchema);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1731343981U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error retrieving schema for hierarchy provider: {0}, {1)", new object[] { this.Name, ex });
					throw;
				}
				spproviderSchema.ProviderName = SPClaimHierarchyProvider.ProviderNamePrefix + this.Name;
				spproviderSchema.DisplayName = this.GetLocalizedDisplayName();
				spproviderSchema.SupportsHierarchy = true;
				return spproviderSchema;
			}
		}

		// Token: 0x0400B6E7 RID: 46823
		internal static string ProviderNamePrefix = "_HierarchyProvider_";
	}
}

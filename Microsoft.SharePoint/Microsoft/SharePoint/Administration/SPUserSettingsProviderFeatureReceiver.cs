using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A4F RID: 2639
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public abstract class SPUserSettingsProviderFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17001F31 RID: 7985
		// (get) Token: 0x06006E29 RID: 28201
		public abstract Guid UserSettingsProviderIdentifier { get; }

		// Token: 0x17001F32 RID: 7986
		// (get) Token: 0x06006E2A RID: 28202
		public abstract string UserSettingsProviderAssemblyName { get; }

		// Token: 0x17001F33 RID: 7987
		// (get) Token: 0x06006E2B RID: 28203
		public abstract string UserSettingsProviderTypeName { get; }

		// Token: 0x17001F34 RID: 7988
		// (get) Token: 0x06006E2C RID: 28204
		public abstract string UserSettingsProviderDisplayName { get; }

		// Token: 0x06006E2D RID: 28205 RVA: 0x00338B4C File Offset: 0x00336D4C
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(820610U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Verbose, "Registering User Settings Provider '{0}'", new object[] { this.UserSettingsProviderDisplayName });
			SPUserSettingsProviderManager local = SPUserSettingsProviderManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(820611U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Unexpected, "SPUserSettingsProviderManager has not been provisioned.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderManagerNotAvailable", new object[0]));
			}
			try
			{
				SPUserSettingsProviderDefinition spuserSettingsProviderDefinition = new SPUserSettingsProviderDefinition(this.UserSettingsProviderDisplayName, this.UserSettingsProviderAssemblyName, this.UserSettingsProviderTypeName);
				local.AddUserSettingsProvider(this.UserSettingsProviderIdentifier, spuserSettingsProviderDefinition);
				local.Update();
				SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(local.Farm);
				List<SPWebApplication> list = new List<SPWebApplication>();
				foreach (SPWebService spwebService in spwebServiceCollection)
				{
					SPWebApplicationCollection webApplications = spwebService.WebApplications;
					foreach (SPWebApplication spwebApplication in webApplications)
					{
						if (spwebApplication.IsAdministrationWebApplication)
						{
							list.Add(spwebApplication);
						}
					}
				}
				foreach (SPWebApplication spwebApplication2 in list)
				{
					List<SPUserSettingsProvider> list2 = new List<SPUserSettingsProvider>();
					if (local.UserSettingsProviders != null)
					{
						list2.AddRange(local.UserSettingsProviders);
					}
					if (list2.Count == 1 && spwebApplication2.UserSettingsProvider == null)
					{
						spwebApplication2.UserSettingsProvider = list2[0];
						spwebApplication2.Update();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(820612U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error registering User Settings Provider '{0}'", new object[] { this.UserSettingsProviderDisplayName, ex });
				throw;
			}
			ULS.SendTraceTag(820613U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Verbose, "Done registering User Settings Provider '{0}'", new object[] { this.UserSettingsProviderDisplayName });
		}

		// Token: 0x06006E2E RID: 28206 RVA: 0x00338DA8 File Offset: 0x00336FA8
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(820614U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Verbose, "Unregistering User Settings Provider '{0}'", new object[] { this.UserSettingsProviderDisplayName });
			SPUserSettingsProviderManager local = SPUserSettingsProviderManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(820615U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Unexpected, "SPUserSettingsProviderManager has not been provisioned.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderManagerNotAvailable", new object[0]));
			}
			try
			{
				local.RemoveUserSettingsProvider(this.UserSettingsProviderIdentifier);
				local.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(820616U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error unregistering User Settings Provider '{0}'", new object[] { this.UserSettingsProviderDisplayName, ex });
				throw;
			}
			ULS.SendTraceTag(820617U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Verbose, "Done unregistering User Settings Provider '{0}'", new object[] { this.UserSettingsProviderDisplayName });
		}
	}
}

using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A84 RID: 2692
	[Guid("6202ECE3-51CB-4890-B3F7-854FAF3BA9D6")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPWOPISuppressionSetting : SPPersistedUpgradableObject
	{
		// Token: 0x1700213E RID: 8510
		// (get) Token: 0x060072E6 RID: 29414 RVA: 0x0034E5D3 File Offset: 0x0034C7D3
		internal string ExtOrProgId
		{
			get
			{
				return this.m_ExtOrProgId;
			}
		}

		// Token: 0x1700213F RID: 8511
		// (get) Token: 0x060072E7 RID: 29415 RVA: 0x0034E5DB File Offset: 0x0034C7DB
		internal string Action
		{
			get
			{
				return this.m_Action;
			}
		}

		// Token: 0x060072E8 RID: 29416 RVA: 0x0034E5E3 File Offset: 0x0034C7E3
		public SPWOPISuppressionSetting()
		{
			this.RegistChangeEventHandler();
		}

		// Token: 0x060072E9 RID: 29417 RVA: 0x0034E5FC File Offset: 0x0034C7FC
		public SPWOPISuppressionSetting(string extOrProgId, string action, SPFileUrlRedirectManager manager)
			: base(SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(extOrProgId, action), manager)
		{
			if (extOrProgId.StartsWith(".", StringComparison.OrdinalIgnoreCase))
			{
				extOrProgId = extOrProgId.Substring(1);
			}
			this.m_ExtOrProgId = extOrProgId.ToUpper(CultureInfo.InvariantCulture);
			this.m_Action = action.ToUpper(CultureInfo.InvariantCulture);
			this.RegistChangeEventHandler();
		}

		// Token: 0x060072EA RID: 29418 RVA: 0x0034E664 File Offset: 0x0034C864
		internal static string GetWOPISuppressionSettingKey(string extOrProgId, string wopiAction)
		{
			if (extOrProgId.StartsWith(".", StringComparison.OrdinalIgnoreCase))
			{
				extOrProgId = extOrProgId.Substring(1);
			}
			extOrProgId = extOrProgId.ToUpper(CultureInfo.InvariantCulture);
			wopiAction = wopiAction.ToUpper(CultureInfo.InvariantCulture);
			return extOrProgId + '_' + wopiAction;
		}

		// Token: 0x060072EB RID: 29419 RVA: 0x0034E6B0 File Offset: 0x0034C8B0
		private void RegistChangeEventHandler()
		{
			if (this.ChangeEventHandlerInitialized)
			{
				return;
			}
			this.m_DeleteHandler = new SPConfigurationChangeEventHandler(this.OnConfigurationChanged);
			SPFarm.ObjectDeleted += this.m_DeleteHandler;
			this.ChangeEventHandlerInitialized = true;
		}

		// Token: 0x060072EC RID: 29420 RVA: 0x0034E6DF File Offset: 0x0034C8DF
		private void UnregistChangeEventHandler()
		{
			if (!this.ChangeEventHandlerInitialized)
			{
				return;
			}
			if (this.m_DeleteHandler != null)
			{
				SPFarm.ObjectDeleted -= this.m_DeleteHandler;
			}
			this.ChangeEventHandlerInitialized = false;
		}

		// Token: 0x060072ED RID: 29421 RVA: 0x0034E704 File Offset: 0x0034C904
		private void OnConfigurationChanged(object sender, SPConfigurationChangeEventArgs eventArgs)
		{
			if (eventArgs == null || null == eventArgs.Farm)
			{
				return;
			}
			if (eventArgs.ObjectId == base.Id && SPPersistedObjectChangeEvent.Delete == eventArgs.ChangeEvent)
			{
				this.RefreshWopiDefaultClickCache(false);
				this.UnregistChangeEventHandler();
			}
		}

		// Token: 0x060072EE RID: 29422 RVA: 0x0034E744 File Offset: 0x0034C944
		internal void RefreshWopiDefaultClickCache(bool isCreate)
		{
			if (!SPWOPIHost.AttemptedGetWopiRedirectXml)
			{
				return;
			}
			if (isCreate)
			{
				if (this.WopiRedirRefreshedForCreate)
				{
					return;
				}
			}
			else if (this.WopiRedirRefreshedForDelete)
			{
				return;
			}
			lock (this.RefreshWopiRedirLock)
			{
				using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
				{
					ULS.SendTraceTag(2475796U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Refresh default-click cache for WOPI, because WOPI suppression settings for '{0} {1}' have been {2}.", new object[]
					{
						this.ExtOrProgId,
						this.Action,
						isCreate ? "created" : "deleted"
					});
					requestNoAuth.RefreshWOPIRedir();
				}
				if (isCreate)
				{
					this.WopiRedirRefreshedForCreate = true;
				}
				else
				{
					this.WopiRedirRefreshedForDelete = true;
				}
			}
		}

		// Token: 0x040042A1 RID: 17057
		[Persisted]
		private string m_ExtOrProgId;

		// Token: 0x040042A2 RID: 17058
		[Persisted]
		private string m_Action;

		// Token: 0x040042A3 RID: 17059
		private bool ChangeEventHandlerInitialized;

		// Token: 0x040042A4 RID: 17060
		private bool WopiRedirRefreshedForCreate;

		// Token: 0x040042A5 RID: 17061
		private bool WopiRedirRefreshedForDelete;

		// Token: 0x040042A6 RID: 17062
		private object RefreshWopiRedirLock = new object();

		// Token: 0x040042A7 RID: 17063
		private SPConfigurationChangeEventHandler m_DeleteHandler;
	}
}

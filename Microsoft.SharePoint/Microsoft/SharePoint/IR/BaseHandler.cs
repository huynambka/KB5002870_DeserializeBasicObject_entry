using System;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD3 RID: 7123
	internal abstract class BaseHandler
	{
		// Token: 0x170056A1 RID: 22177
		// (get) Token: 0x06011B3B RID: 72507 RVA: 0x006D84FB File Offset: 0x006D66FB
		// (set) Token: 0x06011B3C RID: 72508 RVA: 0x006D8503 File Offset: 0x006D6703
		internal bool ContinueOnError { get; set; }

		// Token: 0x06011B3D RID: 72509 RVA: 0x006D850C File Offset: 0x006D670C
		internal void SetSuccessor(BaseHandler successor)
		{
			this.successor = successor;
		}

		// Token: 0x06011B3E RID: 72510 RVA: 0x006D8515 File Offset: 0x006D6715
		public virtual bool PreExecute(SharedWithContext context)
		{
			return true;
		}

		// Token: 0x06011B3F RID: 72511
		internal abstract void HandleRequestImpl(SharedWithContext context, IRReference aIRReference);

		// Token: 0x06011B40 RID: 72512 RVA: 0x006D8518 File Offset: 0x006D6718
		public void HandleRequest(SharedWithContext context, IRReference aIRReference)
		{
			try
			{
				if (this.PreExecute(context))
				{
					this.HandleRequestImpl(context, aIRReference);
				}
				else if (!this.ContinueOnError)
				{
					throw new InvalidOperationException("PreExecute failure when ContinueOnError is not set.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23130779U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "HandleRequest:: Exception while creating IRReference form SharedWithContext. Exception: {0}", new object[] { ex });
				if (!this.ContinueOnError)
				{
					throw ex;
				}
			}
			if (this.successor != null)
			{
				this.successor.HandleRequest(context, aIRReference);
			}
		}

		// Token: 0x06011B41 RID: 72513 RVA: 0x006D85A4 File Offset: 0x006D67A4
		protected static SPUser GetUser(SPListItem listItem, Guid userFieldId)
		{
			SPFieldUserValue spfieldUserValue = new SPFieldUserValue(listItem.Web, listItem[userFieldId] as string);
			return spfieldUserValue.User;
		}

		// Token: 0x06011B42 RID: 72514 RVA: 0x006D85D0 File Offset: 0x006D67D0
		protected DateTime? GetDateTimeUtc(SPListItem listItem, Guid dateTimeFieldId, SPTimeZone timeZone)
		{
			object obj = listItem[dateTimeFieldId];
			if (obj == null)
			{
				return null;
			}
			if (timeZone != null)
			{
				return new DateTime?(timeZone.LocalTimeToUTC((DateTime)obj));
			}
			ULS.SendTraceTag(23909637U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetDateTimeUtc:: Assuming field is already in UTC since no time zone passed in.");
			return new DateTime?((DateTime)obj);
		}

		// Token: 0x06011B43 RID: 72515 RVA: 0x006D8628 File Offset: 0x006D6828
		protected string GetCurrentTenantDisplayName()
		{
			string text = string.Empty;
			try
			{
				DirectorySession directorySession = new DirectorySession();
				Tenant tenant = directorySession.GetTenant(new TenantRequestSchema
				{
					Properties = { Tenant.BuiltInSchema.Properties.DisplayName }
				});
				text = tenant.DisplayName;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23130780U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot get the display name for the current tenant. Error: {0}", new object[] { ex });
			}
			return text;
		}

		// Token: 0x0400B9DC RID: 47580
		protected BaseHandler successor;
	}
}

using System;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal abstract class BaseHandler
{
	protected BaseHandler successor;

	internal bool ContinueOnError { get; set; }

	internal void SetSuccessor(BaseHandler successor)
	{
		this.successor = successor;
	}

	public virtual bool PreExecute(SharedWithContext context)
	{
		return true;
	}

	internal abstract void HandleRequestImpl(SharedWithContext context, IRReference aIRReference);

	public void HandleRequest(SharedWithContext context, IRReference aIRReference)
	{
		try
		{
			if (PreExecute(context))
			{
				HandleRequestImpl(context, aIRReference);
			}
			else if (!ContinueOnError)
			{
				throw new InvalidOperationException("PreExecute failure when ContinueOnError is not set.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23130779u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "HandleRequest:: Exception while creating IRReference form SharedWithContext. Exception: {0}", ex);
			if (!ContinueOnError)
			{
				throw ex;
			}
		}
		if (successor != null)
		{
			successor.HandleRequest(context, aIRReference);
		}
	}

	protected static SPUser GetUser(SPListItem listItem, Guid userFieldId)
	{
		SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(listItem.Web, listItem[userFieldId] as string);
		return sPFieldUserValue.User;
	}

	protected DateTime? GetDateTimeUtc(SPListItem listItem, Guid dateTimeFieldId, SPTimeZone timeZone)
	{
		object obj = listItem[dateTimeFieldId];
		if (obj == null)
		{
			return null;
		}
		if (timeZone != null)
		{
			return timeZone.LocalTimeToUTC((DateTime)obj);
		}
		ULS.SendTraceTag(23909637u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetDateTimeUtc:: Assuming field is already in UTC since no time zone passed in.");
		return (DateTime)obj;
	}

	protected string GetCurrentTenantDisplayName()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		string result = string.Empty;
		try
		{
			DirectorySession val = new DirectorySession();
			TenantRequestSchema val2 = new TenantRequestSchema();
			((RequestSchema)val2).Properties.Add(((BuiltInProperties)Tenant.BuiltInSchema.Properties).DisplayName);
			Tenant tenant = val.GetTenant(val2);
			result = tenant.DisplayName;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23130780u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot get the display name for the current tenant. Error: {0}", ex);
		}
		return result;
	}
}

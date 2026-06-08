using System;
using System.Security.Permissions;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
public class EntityListEventReceiver : SPListEventReceiver
{
	private static readonly XName DisplayNameAttributeName = "DisplayName";

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FieldAdding(SPListEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			CancelEventIfDuplicateFieldName(properties, isUpdate: false);
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275727u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "EntityListEventReceiver.FieldAdding: Unhandled exception when checking for duplicate field names.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FieldUpdating(SPListEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			CancelEventIfDuplicateFieldName(properties, isUpdate: true);
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275729u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "EntityListEventReceiver.FieldUpdating: Unhandled exception when checking for duplicate field names.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FieldAdded(SPListEventProperties properties)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPListEventReceiver)this).FieldAdded(properties);
		if ((int)properties.Field.Type != 28)
		{
			TriggerCompilation(properties, retry: true);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FieldUpdated(SPListEventProperties properties)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPListEventReceiver)this).FieldUpdated(properties);
		if ((int)properties.Field.Type != 28)
		{
			TriggerCompilation(properties, retry: true);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FieldDeleted(SPListEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPListEventReceiver)this).FieldDeleted(properties);
		TriggerCompilation(properties, retry: true);
	}

	private static void CancelEventIfDuplicateFieldName(SPListEventProperties properties, bool isUpdate)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		XDocument xDocument = XDocument.Parse(properties.FieldXml);
		XAttribute xAttribute = xDocument.Root.Attribute(DisplayNameAttributeName);
		if (xAttribute == null)
		{
			return;
		}
		string value = xAttribute.Value;
		if (isUpdate && string.Equals(properties.Field.Title, value, StringComparison.Ordinal))
		{
			return;
		}
		foreach (SPField item in (SPBaseCollection)properties.List.Fields)
		{
			SPField val = item;
			if (string.Equals(val.Title, value, StringComparison.Ordinal))
			{
				((SPEventPropertiesBase)properties).ErrorMessage = null;
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				ULS.SendTraceTag(1735275106u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "EntityListEventReceiver.CancelEventIfDuplicateFieldName: Duplicate field found: '{0}'", val.Title);
				break;
			}
		}
	}

	private static void TriggerCompilation(SPListEventProperties properties, bool retry)
	{
		//IL_01be: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		using (new AutoThreadCulture(properties.Web))
		{
			try
			{
				ULS.SendTraceTag(1718563640u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "EntityListEventReceiver.TriggerCompilation: {0}. Field name: '{1}'. Retry: '{2}'.", ((SPEventPropertiesBase)properties).EventType, properties.FieldName, retry);
				if (properties.ListTitle == null)
				{
					ULS.SendTraceTag(1664180592u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "EntityListEventReceiver.TriggerCompilation: properties.ListTitle can not be null.");
					throw new SPException(StringManager.GetString(StringManager.StringId.AccessArgumentException_InvalidArgument, StringManager.EncodingType.NoEncoding, "SPListEventProperties.ListTitle"));
				}
				MSysAso mSysAso = new MSysAso(properties.Web);
				MSysAsoItem mSysAsoItem = (MSysAsoItem)mSysAso.FindItem(properties.ListTitle, AccessServerObjectType.Entity);
				if (mSysAsoItem == null)
				{
					ULS.SendTraceTag(1664180593u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.High, "EntityListEventReceiver.TriggerCompilation: can't find the item named '{0}' in MSysASO table.", properties.ListTitle);
					LoggingTable.LogEvent(properties.Web, LoggingCategory.Validation, AccessServerObjectType.Entity, properties.ListTitle, StringManager.StringId.FieldSchemaChange_ListNotFoundInMSysASO, properties.ListTitle);
					return;
				}
				ULS.SendTraceTag(1664180594u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "EntityListEventReceiver.TriggerCompilation: Table '{0}' needs to be compiled.", properties.ListTitle);
				mSysAsoItem.Revision++;
				if (mSysAsoItem.UpdateStatusAndTimeStamp(AccessServerObjectStatus.NeedsCompile))
				{
					ObjectCompilationEngine.CompileObjects(properties.Web);
				}
				else if (retry)
				{
					ULS.SendTraceTag(1664180595u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "EntityListEventReceiver.TriggerCompilation: Version conflict during item update. Entity name ={0}. Retry update.", properties.ListTitle);
					TriggerCompilation(properties, retry: false);
				}
				else
				{
					LoggingTable.LogEvent(properties.Web, LoggingCategory.Validation, AccessServerObjectType.Entity, properties.ListTitle, StringManager.StringId.FieldSchemaChange_UpdateConflict, properties.ListTitle);
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendExceptionTag(1664180596u, ULSCat.msoulscat_ACCSRV14_Publish, (Exception)(object)ex2, "EntityListEventReceiver.TriggerCompilation: compilation failed.");
				LoggingTable.LogEvent(properties.Web, LoggingCategory.Validation, AccessServerObjectType.Entity, properties.ListTitle, StringManager.StringId.FieldSchemaChange_CompilationFailed, properties.ListTitle);
			}
		}
	}
}

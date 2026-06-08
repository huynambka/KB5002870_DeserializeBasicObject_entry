using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
public class MSysAsoEventReceiver : SPItemEventReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdding(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			((SPItemEventReceiver)this).ItemAdding(properties);
			ULS.PerfmonEvent(PCID.As14ObjInsertsTotal);
			ULS.PerfmonEvent(PCID.As14ObjInsertsPerSecond);
			int num = -1;
			string text = string.Empty;
			AccessServerObjectType accessServerObjectType = AccessServerObjectType.Unknown;
			SPWeb web = properties.Web;
			using (new AutoThreadCulture(web))
			{
				try
				{
					MSysAso mSysAso = new MSysAso(web);
					if (!mSysAso.CurrentUserCanEdit())
					{
						CancelInsertWithError(properties, StringManager.GetString(StringManager.StringId.AuthorizationError_NotMemberOfRole));
						return;
					}
					if (mSysAso.ExceedMaxRecordsThrottle())
					{
						CancelInsertWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_ListSizeThrottleExceeded));
						return;
					}
					MSysAsoItem mSysAsoItem = new MSysAsoItem(mSysAso, properties);
					num = mSysAsoItem.ID;
					text = mSysAsoItem.Name;
					accessServerObjectType = mSysAsoItem.ObjectType;
					bool flag = mSysAsoItem.IsServerObject();
					ULS.SendTraceTag(913601382u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemAdding called: ID={0}, Name={1}, Type={2}.", num, text, accessServerObjectType);
					SetUniqueName(mSysAsoItem, accessServerObjectType);
					mSysAsoItem.ServerObjectProperties = string.Empty;
					if (flag && !mSysAsoItem.HasValidObjectName())
					{
						CancelInsertWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_InvalidItemName, mSysAsoItem.Name));
						return;
					}
					if (flag)
					{
						try
						{
							mSysAsoItem.Validate = true;
							SystemTableHandler handler = SystemTableHandler.GetHandler(web, mSysAsoItem.ObjectType);
							if (handler != null)
							{
								ItemAddingWrapper(handler, mSysAsoItem);
								if (handler.CancelEventWithError)
								{
									CancelInsertWithError(properties, handler.ErrorMessage);
									return;
								}
								mSysAsoItem.SupportingObjects = GetSupportingObjectsWrapper(handler, mSysAsoItem);
							}
							mSysAsoItem.UpdateStatusAndTimeStamp(AccessServerObjectStatus.NeedsCompile);
							return;
						}
						catch (XmlSchemaException ex)
						{
							ULS.SendTraceTag(842479720u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemAdding failed because of invalid XML for object: {0}, {1}, {2}. {{{3}}}", mSysAsoItem.ID, mSysAsoItem.Name, mSysAsoItem.ObjectType, ex);
							CancelInsertWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_ItemAddingFailed, ex.Message));
							return;
						}
						catch (XmlException ex2)
						{
							ULS.SendTraceTag(1635346274u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemAdding failed because of invalid XML for object: {0}, {1}. {{{2}}}", mSysAsoItem.Name, mSysAsoItem.ObjectType, ex2);
							CancelInsertWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_ItemAddingFailed, ex2.Message));
							return;
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(1635346275u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "MSysASOEventReceiver.ItemAdding failed for object: {0}, {1}. {{{2}}}", mSysAsoItem.Name, mSysAsoItem.ObjectType, ex3);
							CancelInsertWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_ItemAddingFailed, ex3.Message));
							return;
						}
					}
					mSysAsoItem.UpdateStatusAndTimeStamp(AccessServerObjectStatus.CompileNotRequired);
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1635346276u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "MSysASOEventReceiver.ItemAdding failed. {{{0}}}", ex4);
					CancelInsertWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_CancelWithUnknownError, ex4.Message));
				}
				finally
				{
					ULS.SendTraceTag(926247279u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemAdding finished: ID={0}, Name={1}, Type={2}.", num, text, accessServerObjectType);
				}
			}
		}
		catch (Exception ex5)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275730u, ULSCat.msoulscat_ACCSRV14_Publish, ex5, "MSysASOEventReceiver.ItemAdding failed.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemUpdating(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			if (IsListItemDeleted(properties))
			{
				return;
			}
			((SPItemEventReceiver)this).ItemUpdating(properties);
			ULS.PerfmonEvent(PCID.As14ObjUpdatesTotal);
			ULS.PerfmonEvent(PCID.As14ObjUpdatesPerSecond);
			int num = -1;
			string text = string.Empty;
			AccessServerObjectType accessServerObjectType = AccessServerObjectType.Unknown;
			using (new AutoThreadCulture(properties.Web))
			{
				try
				{
					MSysAso mSysAso = new MSysAso(properties.Web);
					if (!mSysAso.CurrentUserCanEdit())
					{
						CancelUpdateWithError(properties, StringManager.GetString(StringManager.StringId.AuthorizationError_NotMemberOfRole));
						return;
					}
					MSysAsoItem mSysAsoItem = new MSysAsoItem(mSysAso, properties.ListItem);
					MSysAsoItem mSysAsoItem2 = new MSysAsoItem(mSysAso, properties);
					num = mSysAsoItem2.ID;
					text = mSysAsoItem2.Name;
					accessServerObjectType = mSysAsoItem2.ObjectType;
					ULS.SendTraceTag(913601386u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemUpdating called: ID={0}, Name={1}, Type={2}, Status={3}.", num, text, accessServerObjectType, mSysAsoItem2.ObjectStatus);
					if (!mSysAsoItem.ServerObjectProperties.Equals(mSysAsoItem2.ServerObjectProperties, StringComparison.Ordinal))
					{
						mSysAsoItem2.ServerObjectProperties = mSysAsoItem.ServerObjectProperties;
					}
					if (mSysAsoItem.ObjectType != accessServerObjectType)
					{
						CancelUpdateWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_CancelObjectTypeUpdate));
						return;
					}
					if (properties.AfterProperties["Title"] != null)
					{
						if (!mSysAsoItem.IsUserDefinedEntity && !string.Equals(mSysAsoItem.Name, text, StringComparison.CurrentCultureIgnoreCase))
						{
							CancelUpdateWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_CancelNonEntityNameUpdate));
							return;
						}
						if (!mSysAsoItem2.HasValidObjectName())
						{
							CancelUpdateWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_InvalidItemName, text));
							return;
						}
						SetUniqueName(mSysAsoItem2, accessServerObjectType);
					}
					if (mSysAsoItem2.IsSystemObject != mSysAsoItem.IsSystemObject)
					{
						mSysAsoItem2.Flags = mSysAsoItem.Flags;
					}
					if (mSysAsoItem2.IsServerObject())
					{
						if (!IsObjectUpdated(mSysAsoItem, mSysAsoItem2))
						{
							return;
						}
						ULS.PerfmonEvent(PCID.As14ObjServerUpdatesTotal);
						ULS.PerfmonEvent(PCID.As14ObjServerUpdatesPerSecond);
						try
						{
							SystemTableHandler handler = SystemTableHandler.GetHandler(properties.Web, mSysAsoItem2.ObjectType);
							if (handler != null)
							{
								mSysAsoItem2.Validate = true;
								mSysAsoItem2.SupportingObjects = GetSupportingObjectsWrapper(handler, mSysAsoItem2);
								ItemUpdatingWrapper(handler, mSysAsoItem, mSysAsoItem2);
								if (handler.CancelEventWithError)
								{
									CancelUpdateWithError(properties, handler.ErrorMessage);
								}
								else
								{
									mSysAsoItem2.UpdateStatusAndTimeStamp(AccessServerObjectStatus.NeedsCompile);
								}
							}
							return;
						}
						catch (XmlSchemaException ex)
						{
							ULS.SendTraceTag(842479721u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemUpdating failed because of invalid XML for object: ID={0}, Name={1}, Type={2}. {{{3}}}", mSysAsoItem2.ID, mSysAsoItem2.Name, mSysAsoItem2.ObjectType, ex);
							CancelUpdateWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_ItemUpdatingFailed, ex.Message));
							return;
						}
						catch (XmlException ex2)
						{
							ULS.SendTraceTag(1635346277u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemUpdating failed because of invalid XML for object: ID={0}, Name={1}, Type={2}. {{{3}}}", mSysAsoItem2.ID, mSysAsoItem2.Name, mSysAsoItem2.ObjectType, ex2);
							CancelUpdateWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_ItemUpdatingFailed, ex2.Message));
							return;
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(1635346278u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "MSysASOEventReceiver.ItemUpdating failed for object: ID={0}, Name={1}, Type={2}. {{{3}}}", mSysAsoItem2.ID, mSysAsoItem2.Name, mSysAsoItem2.ObjectType, ex3);
							CancelUpdateWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_ItemUpdatingFailed, ex3.Message));
							return;
						}
					}
					if (mSysAsoItem.IsServerObject())
					{
						ULS.SendTraceTag(1718581047u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemUpdating: Try to clean up server generated files for object: ID={0}, Name={1}, Type={2}.", mSysAsoItem2.ID, mSysAsoItem2.Name, mSysAsoItem2.ObjectType);
						SystemTableHandler handler2 = SystemTableHandler.GetHandler(properties.Web, mSysAsoItem.ObjectType);
						handler2.ItemDeleting(mSysAsoItem2);
					}
					mSysAsoItem2.UpdateStatusAndTimeStamp(AccessServerObjectStatus.CompileNotRequired);
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1635346279u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "MSysASOEventReceiver.ItemUpdating failed. {{{0}}}", ex4);
					CancelUpdateWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_CancelWithUnknownError, ex4.Message));
				}
				finally
				{
					ULS.SendTraceTag(926247280u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemUpdating completed: ID={0}, Name={1}, Type={2}.", num, text, accessServerObjectType);
				}
			}
		}
		catch (Exception ex5)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275731u, ULSCat.msoulscat_ACCSRV14_Publish, ex5, "MSysASOEventReceiver.ItemUpdating failed.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemDeleting(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			if (IsListItemDeleted(properties))
			{
				return;
			}
			((SPItemEventReceiver)this).ItemDeleting(properties);
			ULS.PerfmonEvent(PCID.As14ObjDeletesTotal);
			ULS.PerfmonEvent(PCID.As14ObjDeletesPerSecond);
			using (new AutoThreadCulture(properties.Web))
			{
				MSysAso mSysAso = new MSysAso(properties.ListItem.Web);
				if (!mSysAso.CurrentUserCanEdit())
				{
					CancelWithError(properties, StringManager.GetString(StringManager.StringId.AuthorizationError_NotMemberOfRole));
					return;
				}
				MSysAsoItem mSysAsoItem = new MSysAsoItem(mSysAso, properties.ListItem);
				int iD = mSysAsoItem.ID;
				string name = mSysAsoItem.Name;
				AccessServerObjectType objectType = mSysAsoItem.ObjectType;
				mSysAsoItem.Validate = false;
				bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
				if (objectType == AccessServerObjectType.CompilationStatus)
				{
					CancelWithError(properties, StringManager.GetString(StringManager.StringId.MSysASO_CancelSystemObjectDelete));
					return;
				}
				ULS.SendTraceTag(913601389u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemDeleting called: ID={0}, Name={1}, Type={2}.", iD, name, objectType);
				try
				{
					((SPEventReceiverBase)this).EventFiringEnabled = false;
					SystemTableHandler handler = SystemTableHandler.GetHandler(properties.Web, mSysAsoItem.ObjectType);
					if (handler != null)
					{
						ItemDeletingWrapper(handler, mSysAsoItem);
						if (handler.CancelEventWithError)
						{
							CancelWithError(properties, handler.ErrorMessage);
							return;
						}
						((SPItem)properties.ListItem).Delete();
						((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)1;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1635346280u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "MSysASOEventReceiver.ItemDeleting failed for object: ID={0}, Name={1}, Type={2}. {{{3}}}", iD, name, objectType, ex);
				}
				finally
				{
					((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
					ULS.SendTraceTag(926247281u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemDeleting completed: ID={0}, Name={1}, Type={2}.", iD, name, objectType);
				}
			}
		}
		catch (Exception ex2)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275732u, ULSCat.msoulscat_ACCSRV14_Publish, ex2, "MSysASOEventReceiver.ItemDeleting failed.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAttachmentAdded(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (IsListItemDeleted(properties))
		{
			return;
		}
		((SPItemEventReceiver)this).ItemAttachmentAdded(properties);
		using (new AutoThreadCulture(properties.Web))
		{
			MSysAso msysAso = new MSysAso(properties.ListItem.Web);
			MSysAsoItem mSysAsoItem = new MSysAsoItem(msysAso, properties.ListItem);
			try
			{
				mSysAsoItem.Validate = false;
				if (mSysAsoItem.ObjectType != AccessServerObjectType.Image)
				{
					return;
				}
				try
				{
					SPAttachmentCollection attachments = properties.ListItem.Attachments;
					if (attachments.Count >= 1)
					{
						SPFile val = properties.Web.Folders["Lists"].SubFolders[properties.List.Title].SubFolders["Attachments"].SubFolders[properties.ListItemId.ToString(CultureInfo.InvariantCulture)].Files[0];
						string text = ImageObjectHandler.GetDocumentLibraryFolder(properties.Web).Url + "/" + val.Name;
						val.CopyTo(text, true);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1667774513u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "MSysAsoEventReceiver.ItemAttachmentAdded: Failure copying image attachment '{0}' to Report Definitions folder. {{{1}}}", mSysAsoItem.Name, ex);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1651665972u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "MSysASOEventReceiver.ItemAttachmentAdded failed for object: ID={0}, Name={1}, Type={2}. {{{3}}}", mSysAsoItem.ID, mSysAsoItem.Name, mSysAsoItem.ObjectType, ex2);
			}
		}
	}

	private static void CancelInsertWithError(SPItemEventProperties properties, string errorMessage)
	{
		ULS.PerfmonEvent(PCID.As14ObjInsertsFailedTotal);
		ULS.PerfmonEvent(PCID.As14ObjInsertsFailedPerSecond);
		CancelWithError(properties, errorMessage);
	}

	private static void CancelUpdateWithError(SPItemEventProperties properties, string errorMessage)
	{
		ULS.PerfmonEvent(PCID.As14ObjUpdatesFailedTotal);
		ULS.PerfmonEvent(PCID.As14ObjUpdatesFailedPerSecond);
		CancelWithError(properties, errorMessage);
	}

	private static void CancelWithError(SPItemEventProperties properties, string errorMessage)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((SPEventPropertiesBase)properties).ErrorMessage = errorMessage;
		((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
		ULS.SendTraceTag(1718563641u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.CancelWithError: {0} event cancelled. Error message: {1}", ((SPEventPropertiesBase)properties).EventType, errorMessage);
		LoggingTable.LogEvent(properties.Web, LoggingCategory.Data, AccessServerObjectType.Entity, "MSysASO", errorMessage);
	}

	private static bool IsObjectUpdated(MSysAsoItem oldItem, MSysAsoItem newItem)
	{
		if (newItem.ObjectStatus == AccessServerObjectStatus.NeedsCompile)
		{
			return true;
		}
		if (!oldItem.Name.Equals(newItem.Name, StringComparison.Ordinal))
		{
			return true;
		}
		if (!oldItem.ServerObject.Equals(newItem.ServerObject, StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	private static void ItemUpdatingWrapper(SystemTableHandler handler, MSysAsoItem oldItem, MSysAsoItem newItem)
	{
		ULS.SendTraceTag(1920038762u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemUpdating handler called: ID={0}, Old name={1}, New name={2}, Type={3}.", newItem.ID, oldItem.Name, newItem.Name, newItem.ObjectType);
		handler.ItemUpdating(oldItem, newItem);
		ULS.SendTraceTag(1920038763u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemUpdating handler completed: ID={0}, Old name={1}, New name={2}, Type={3}.", newItem.ID, oldItem.Name, newItem.Name, newItem.ObjectType);
	}

	private static void ItemAddingWrapper(SystemTableHandler handler, MSysAsoItem item)
	{
		ULS.SendTraceTag(1920038764u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemAdding handler called: ID={0}, Name={1}, Type={2}.", item.ID, item.Name, item.ObjectType);
		handler.ItemAdding(item);
		ULS.SendTraceTag(1920038765u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemAdding handler completed: ID={0}, Name={1}, Type={2}.", item.ID, item.Name, item.ObjectType);
	}

	private static void ItemDeletingWrapper(SystemTableHandler handler, MSysAsoItem item)
	{
		ULS.SendTraceTag(1920038766u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemDeleting handler called: ID={0}, Name={1}, Type={2}.", item.ID, item.Name, item.ObjectType);
		handler.ItemDeleting(item);
		ULS.SendTraceTag(1920038767u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.ItemDeleting handler completed: ID={0}, Name={1}, Type={2}.", item.ID, item.Name, item.ObjectType);
	}

	private static UniqueList<Dependency> GetSupportingObjectsWrapper(SystemTableHandler handler, MSysAsoItem item)
	{
		ULS.SendTraceTag(1920038768u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.GetSupportingObjects called: ID={0}, Name={1}, Type={2}.", item.ID, item.Name, item.ObjectType);
		if (string.IsNullOrEmpty(item.ServerObject))
		{
			return new UniqueList<Dependency>();
		}
		UniqueList<Dependency> supportingObjects = handler.GetSupportingObjects(item);
		ULS.SendTraceTag(1920038769u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.GetSupportingObjects completed: ID={0}, Name={1}, Type={2}, SupportingObjects Count={3}.", item.ID, item.Name, item.ObjectType, supportingObjects?.Count ?? 0);
		return supportingObjects;
	}

	private static void SetUniqueName(MSysAsoItem item, AccessServerObjectType type)
	{
		item.UniqueNameType = MSysAso.GetUniqueNameFromType(item.Name, type);
	}

	private static bool IsListItemDeleted(SPItemEventProperties properties)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (properties.ListItem == null)
		{
			ULS.SendTraceTag(1714631788u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOEventReceiver.IsListItemDeleted: properties.ListItem is null in {0} event.", ((SPEventPropertiesBase)properties).EventType);
			return true;
		}
		return false;
	}
}

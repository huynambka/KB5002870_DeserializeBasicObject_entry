using System;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Compiler;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class EntityObjectHandler : SystemTableHandler
{
	private MacroCompilationUtility m_macroHandler;

	private MacroCompilationUtility MacroHandler
	{
		get
		{
			if (m_macroHandler == null)
			{
				m_macroHandler = new MacroCompilationUtility(base.Web);
			}
			return m_macroHandler;
		}
	}

	public EntityObjectHandler(SPWeb web)
		: base(web, null)
	{
	}

	public override UniqueList<Dependency> GetSupportingObjects(MSysAsoItem item)
	{
		UniqueList<Dependency> uniqueList = new UniqueList<Dependency>();
		using XmlReader reader = Axl.CreateAxlReader(item.ServerObject, validate: true);
		MacroObjectHandler.AddSupportingMacros(item.Name, isUIMacro: false, reader, uniqueList);
		return uniqueList;
	}

	public override void CompileItem(MSysAsoItem item)
	{
		string name = item.Name;
		try
		{
			SPList bindableList = base.Web.GetBindableList(name);
			bool flag = ((SPBaseCollection)bindableList.WorkflowAssociations).Count == 0;
			MacroHandler.EnsureAllEntityMacrosDeleted(name);
			if (string.IsNullOrEmpty(item.ServerObject))
			{
				return;
			}
			if (item.IsUserDefinedEntity)
			{
				MacroHandler.CompileEntityItem(item);
				if (flag)
				{
					item.Revision++;
				}
			}
			else
			{
				ULS.SendTraceTag(1701275960u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "EntityObjectHandler.CompileItem: Attempted to add a data macro to a system table.");
				item.ServerObject = null;
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1701275961u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "EntityObjectHandler.CompileItem: Could not store Object GUID for object '{0}' in MSysASO. {{{1}}}", name, ex);
			throw new CompilationException(AccessServerMessageId.ObjectCompilation_ListNotFound, name);
		}
	}

	public override void ItemAdding(MSysAsoItem item)
	{
		try
		{
			SPList bindableList = base.Web.GetBindableList(item.Name);
			item.ObjectGuid = bindableList.ID;
			if (item.IsUserDefinedEntity)
			{
				EventReceiverUtilities.AttachReceiver(bindableList, (SPEventReceiverType)101, typeof(EntityListEventReceiver));
				EventReceiverUtilities.AttachReceiver(bindableList, (SPEventReceiverType)102, typeof(EntityListEventReceiver));
				EventReceiverUtilities.AttachReceiver(bindableList, (SPEventReceiverType)10101, typeof(EntityListEventReceiver));
				EventReceiverUtilities.AttachReceiver(bindableList, (SPEventReceiverType)10102, typeof(EntityListEventReceiver));
				EventReceiverUtilities.AttachReceiver(bindableList, (SPEventReceiverType)10103, typeof(EntityListEventReceiver));
			}
		}
		catch (ArgumentException)
		{
			base.CancelEventWithError = true;
			base.ErrorMessage = StringManager.GetString(StringManager.StringId.MSysASO_ListNotFound, item.Name);
		}
	}

	public override void ItemUpdating(MSysAsoItem oldItem, MSysAsoItem newItem)
	{
		try
		{
			SPList bindableList = base.Web.GetBindableList(newItem.Name);
			if (!object.Equals(newItem.ObjectGuid, bindableList.ID))
			{
				newItem.ObjectGuid = bindableList.ID;
			}
		}
		catch (ArgumentException)
		{
			base.CancelEventWithError = true;
			base.ErrorMessage = StringManager.GetString(StringManager.StringId.MSysASO_ListNotFound, newItem.Name);
		}
	}

	public override void ItemDeleting(MSysAsoItem item)
	{
		//IL_005b: Expected O, but got Unknown
		MacroHandler.EnsureAllEntityMacrosDeleted(item.Name);
		try
		{
			if (item.IsUserDefinedEntity)
			{
				SPList val = base.Web.Lists.TryGetList(item.Name);
				if (val != null)
				{
					val.Delete();
				}
			}
			else
			{
				base.CancelEventWithError = true;
				base.ErrorMessage = StringManager.GetString(StringManager.StringId.MSysASO_CancelSystemObjectDelete);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode != -2130575322)
			{
				throw;
			}
		}
	}
}

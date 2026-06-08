using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
internal class ListItemStackEntry : DataItemStackEntry
{
	private bool m_changesUndone;

	[NonSerialized]
	private SPListItem m_listItem;

	[NonSerialized]
	private SPList m_list;

	private Guid m_listId;

	private int m_listItemId;

	private bool m_afterEventsRetrieved;

	private AfterEvents m_afterEvents;

	private Dictionary<string, string> m_fieldNameMap;

	private Dictionary<string, ColumnValue> m_changes;

	public ListItemStackEntry(SPList list, string alias, StringComparer comparer)
		: this(list, -1, alias, comparer)
	{
	}

	public ListItemStackEntry(SPList list, int itemId, string alias, StringComparer comparer)
		: base(list.ParentWeb.Locale, alias)
	{
		InitializeInstance(list, comparer);
		m_listItemId = itemId;
		AddFieldsToValuesCache(list);
	}

	public override void SetFieldValue(string fieldName, object value)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		if (!m_fieldNameMap.ContainsKey(fieldName))
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8987, AccessServerMessageId.MacroExecutionException_CannotFindField, fieldName);
		}
		string text = m_fieldNameMap[fieldName];
		SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(text);
		Type type = null;
		object value2 = MacroExecutionHelper.CoerceValueToFieldType(destinationType: ((int)fieldByInternalName.Type != 7) ? fieldByInternalName.FieldValueType : typeof(int), locale: m_list.ParentWeb.Locale, fieldOrParamName: fieldByInternalName.Title, value: value);
		if (m_changes.ContainsKey(fieldName))
		{
			m_changes[fieldName].Value = value2;
		}
		else
		{
			ItemStackEntryBase.EnsureValidFieldReference(m_list, fieldName, text);
			m_changes.Add(fieldName, new ColumnValue(text, value2));
		}
		m_changesUndone = false;
	}

	internal static object AdjustValueTypeUnderDestination(SPList list, string fieldName, object value, bool internalName)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		object result = value;
		SPField val = ((!internalName) ? list.Fields.GetField(fieldName) : list.Fields.GetFieldByInternalName(fieldName));
		if (val.FieldValueType.Equals(typeof(DateTime)))
		{
			if (value != null && value.GetType().Equals(typeof(double)))
			{
				result = DateTime.FromOADate((double)value);
			}
		}
		else if ((int)val.Type == 11 && value != null && value is string value2)
		{
			result = DataUtilities.ConvertToUrlValue(value2);
		}
		return result;
	}

	internal override void EnsureInitialized(SPWeb web, MacroExecutionContext executionContext)
	{
		if (m_list != null)
		{
			return;
		}
		try
		{
			m_list = web.Lists[m_listId];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1718776371u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "ListItemStackEntry.EnsureInitialized: List not found, may have been deleted before workflow rehydration.");
		}
		if (m_listItem == null && m_listItemId != -1 && m_list != null)
		{
			try
			{
				m_listItem = m_list.GetItemById(m_listItemId);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1718776372u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "ListItemStackEntry.EnsureInitialized: List item not found, may have been deleted before workflow rehydration.");
			}
		}
	}

	internal override void UndoItem()
	{
		EnsureListItem();
		m_changesUndone = true;
		m_changes.Clear();
	}

	internal override void UpdateItem(SPWeb web, MacroExecutionContext executionContext)
	{
		//IL_027e: Expected O, but got Unknown
		if (!m_changesUndone)
		{
			bool flag = false;
			bool flag2 = false;
			EnsureListItem();
			if (m_listItemId == -1)
			{
				if (m_list.ItemCount >= ServerSettings.GetApplication(web.Site).RecordsInTableMax)
				{
					ULS.SendTraceTag(1681026914u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Failed to add item because the list '{0}' would exceed the maximum number of items. ", m_list.Title);
					throw MacroExecutionException.CreateMacroExecutionException(-4001, AccessServerMessageId.DataException_MaxRecordsInTableExceeded, m_list.Title);
				}
				try
				{
					flag = true;
					m_listItem = m_list.AddItem();
					flag2 = true;
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(1731229305u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "ListItemStackEntry.UpdateItem: No permissions.");
					throw MacroExecutionException.CreateMacroExecutionException(-1809, AccessServerMessageId.WriteRecordsPermissionsFailure);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(1650995250u, ULSCat.msoulscat_ACCSRV14_Data, ex2, "Failed to add item to the list {0}", m_list.Title);
					throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_FailedToAddItem, m_list.Title);
				}
			}
			try
			{
				if (m_changes != null)
				{
					foreach (KeyValuePair<string, ColumnValue> change in m_changes)
					{
						object obj = AdjustValueTypeUnderDestination(m_list, change.Value.Key, change.Value.Value, internalName: true);
						((SPItem)m_listItem)[change.Value.Key] = obj;
						flag = true;
					}
				}
				if (flag)
				{
					string macroInstanceId = null;
					using (new DataMacroHttpContext(web, executionContext.MacroLimit, executionContext.SessionId))
					{
						try
						{
							macroInstanceId = PrepareForAfterEvent(flag2 ? AfterEvents.AfterInsert : AfterEvents.AfterUpdate);
							((SPItem)m_listItem).Update();
							if (flag2)
							{
								MacroExecutionContextFrame macroExecutionContextFrame = executionContext.Stack.Peek();
								macroExecutionContextFrame.Locals["LastCreateRecordIdentity"] = ((SPItem)m_listItem).ID;
							}
						}
						catch (UnauthorizedAccessException)
						{
							ULS.SendTraceTag(1731229306u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "ListItemStackEntry.UpdateItem: No permissions.");
							throw MacroExecutionException.CreateMacroExecutionException(-1809, AccessServerMessageId.WriteRecordsPermissionsFailure);
						}
						catch
						{
							DataMacrosHelper.OnAfterEventFailure(macroInstanceId);
							throw;
						}
						finally
						{
							DataMacrosHelper.ThrowExceptionFromContextIfPresent(m_list.Title, flag2 ? "Insert" : "Update");
						}
					}
				}
			}
			catch (MacroExecutionException)
			{
				throw;
			}
			catch (SPException ex5)
			{
				SPException ex6 = ex5;
				if (DataUtilities.IsVersionConflictException(ex6))
				{
					ULS.SendTraceTag(1718969904u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Change conflict detected on list item stack entry with alias '{0}'", (!string.IsNullOrEmpty(base.Alias)) ? base.Alias : "<alias not specified>");
					throw new UpdateConflictException(deleted: false);
				}
				ULS.SendTraceTag(1731290724u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Update of the list item failed. Exception Type={0},Description={1}", ((Exception)(object)ex6).GetType(), ((Exception)(object)ex6).Message);
				throw new MacroException(AccessServerMessageId.MacroExecutionException_FailedToUpdateListItem, (Exception)(object)ex6, m_list.Title);
			}
			catch (Exception ex7)
			{
				ULS.SendExceptionTag(913781297u, ULSCat.msoulscat_ACCSRV14_Data, ex7, "Update of the list item failed. Please ensure that all of the specified fields in the item exist in the list.");
				throw new MacroException(AccessServerMessageId.MacroExecutionException_FailedToUpdateListItem, ex7, m_list.Title);
			}
		}
		m_changes.Clear();
	}

	internal override void ResyncEntry(SPWeb web, MacroExecutionContext executionContext)
	{
		EnsureListItem();
		m_listItem = m_list.GetItemById(((SPItem)m_listItem).ID);
		m_changes.Clear();
	}

	internal override bool TryGetFieldValue(SPWeb web, string fieldName, out object result)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		result = null;
		bool result2 = false;
		EnsureListItem();
		if (m_changes != null && m_changes.ContainsKey(fieldName))
		{
			result = m_changes[fieldName].Value;
			result2 = true;
		}
		else if (m_fieldNameMap.ContainsKey(fieldName))
		{
			string text = m_fieldNameMap[fieldName];
			ItemStackEntryBase.EnsureValidFieldReference(m_list, fieldName, text);
			if (m_listItem != null)
			{
				result = ItemStackEntryBase.GetFieldValue(m_listItem, text);
			}
			else
			{
				SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(text);
				if (IsFieldIDField(fieldByInternalName))
				{
					throw MacroExecutionException.CreateMacroExecutionException(-8427, AccessServerMessageId.MacroExecutionException_CannotQueryIDInCreateRecord, MacroExecutionHelper.FormatFullObjectName(MacroExecutionHelper.FormatAliasArgument(base.Alias), fieldByInternalName.Title));
				}
				if ((int)fieldByInternalName.Type == 17)
				{
					EvaluateCalculatedField((SPFieldCalculated)(object)((fieldByInternalName is SPFieldCalculated) ? fieldByInternalName : null), DataUtilities.CollationLCIDFromWeb(web), out result);
				}
				else
				{
					result = ItemStackEntryBase.AdjustFieldValue(fieldByInternalName, fieldByInternalName.DefaultValueTyped);
				}
			}
			result2 = true;
		}
		return result2;
	}

	internal override void DeleteItem(SPWeb web, MacroExecutionContext executionContext)
	{
		EnsureListItem();
		try
		{
			string macroInstanceId = null;
			using (new DataMacroHttpContext(web, executionContext.MacroLimit, executionContext.SessionId))
			{
				try
				{
					macroInstanceId = PrepareForAfterEvent(AfterEvents.AfterDelete);
					((SPItem)m_listItem).Delete();
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(1731229488u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "ListItemStackEntry.DeleteItem: No permissions.");
					throw MacroExecutionException.CreateMacroExecutionException(-1809, AccessServerMessageId.WriteRecordsPermissionsFailure);
				}
				catch
				{
					DataMacrosHelper.OnAfterEventFailure(macroInstanceId);
					throw;
				}
				finally
				{
					DataMacrosHelper.ThrowExceptionFromContextIfPresent(m_list.Title, "Delete");
				}
			}
			m_listItem = null;
			m_listItemId = -1;
		}
		catch (MacroExecutionException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(1650995252u, ULSCat.msoulscat_ACCSRV14_Data, ex3, "Failed to delete an item with ID {0} from the list {1}", ((SPItem)m_listItem).ID, m_list.Title);
			throw new MacroException(AccessServerMessageId.MacroExecutionException_FailedToUpdateListItem, ex3, m_list.Title);
		}
	}

	internal override void MoveNext(SPWeb web, MacroExecutionContext executionContext)
	{
	}

	protected static bool IsFieldIDField(SPField field)
	{
		return field.InternalName.Equals("ID", StringComparison.OrdinalIgnoreCase);
	}

	private void InitializeInstance(SPList list, StringComparer comparer)
	{
		m_list = list;
		m_listId = list.ID;
		int count = ((SPBaseCollection)list.Fields).Count;
		m_fieldNameMap = new Dictionary<string, string>(count, comparer);
		m_changes = new Dictionary<string, ColumnValue>(count, comparer);
	}

	private void AddFieldsToValuesCache(SPList list)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPField item in (SPBaseCollection)list.Fields)
		{
			SPField val = item;
			if (!m_fieldNameMap.ContainsKey(val.Title))
			{
				m_fieldNameMap.Add(val.Title, val.InternalName);
			}
		}
	}

	private string PrepareForAfterEvent(AfterEvents eventToPrepareFor)
	{
		if (!m_afterEventsRetrieved)
		{
			m_afterEvents = DataMacrosHelper.GetAfterEventsForList(m_list);
			m_afterEventsRetrieved = true;
		}
		return DataMacrosHelper.PrepareForAfterEvent(m_afterEvents, eventToPrepareFor, m_list.Title, m_listItemId);
	}

	private void EnsureListItem()
	{
		if (m_listItemId != -1 && m_listItem == null)
		{
			try
			{
				m_listItem = m_list.GetItemById(m_listItemId);
			}
			catch (ArgumentException)
			{
				throw MacroExecutionException.CreateMacroExecutionException(-4003, AccessServerMessageId.MacroExecutionException_ListItemNotFound, null);
			}
		}
	}
}

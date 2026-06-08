using System;
using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerLookup : ColumnToSPFieldHandlerWithAccessObject
{
	private string m_lookupIdFieldName;

	private string m_lookupFieldName;

	protected override string FieldName
	{
		get
		{
			if (string.IsNullOrEmpty(m_fieldName))
			{
				m_fieldName = ExportToSharePointListSPObjectManager.GetSPLookupReferenceFieldNameFromColumnName(base.Datacolumn.ColumnName);
			}
			return m_fieldName;
		}
	}

	protected string LookupIdFieldName
	{
		get
		{
			if (string.IsNullOrEmpty(m_lookupIdFieldName))
			{
				if (string.IsNullOrEmpty(DisplayFieldName))
				{
					m_lookupIdFieldName = ExportToSharePointListSPObjectManager.GetSPFieldNameFromColumnName(base.Datacolumn.ColumnName);
				}
				else
				{
					m_lookupIdFieldName = ExportToSharePointListSPObjectManager.GetSPLookupSPItemFieldNameFromColumnName(base.Datacolumn.ColumnName, ReferencedListUrlName);
				}
			}
			return m_lookupIdFieldName;
		}
	}

	protected string LookupFieldName
	{
		get
		{
			if (string.IsNullOrEmpty(DisplayFieldName))
			{
				m_lookupFieldName = string.Empty;
			}
			else if (string.IsNullOrEmpty(m_lookupFieldName))
			{
				m_lookupFieldName = ExportToSharePointListSPObjectManager.GetSPFieldNameFromColumnName(base.Datacolumn.ColumnName);
			}
			return m_lookupFieldName;
		}
	}

	protected string ReferencedListUrlName => ExportToSharePointListSPObjectManager.GetSPListUrlNameFromTableName(AccessObjectProperties.Lookup.ReferencedTable);

	protected string BoundFieldName => ExportToSharePointListSPObjectManager.GetSPFieldNameFromColumnName(AccessObjectProperties.Lookup.BoundColumn);

	protected string DisplayFieldName
	{
		get
		{
			if (string.IsNullOrEmpty(AccessObjectProperties.Lookup.DisplayColumn))
			{
				return string.Empty;
			}
			return ExportToSharePointListSPObjectManager.GetSPFieldNameFromColumnName(AccessObjectProperties.Lookup.DisplayColumn);
		}
	}

	internal ColumnToSPFieldHandlerLookup(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
		: base(tableIdentifier, dataColumn, accessProperties, (SPFieldType)1)
	{
		ShowOriginalFieldToDefaultView = false;
	}

	protected override bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		ULS.SendTraceTag(21284959u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.SetValue: Start    Transfer lookup id from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		SPField val = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
		spListItem[val.Id] = dataRow[base.ColumnName];
		ULS.SendTraceTag(21284960u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.SetValue: Complete Transfer lookup id from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return true;
	}

	internal SPField PrepareLookupField(SPList spList, SPRelationshipDeleteBehavior deleteBehavior)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(21284961u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.PrepareLookupField: Start    Preparing SharePoint Lookup field for Field ='{0}' on the SharePoint List='{1}'; ListId='{2}'", FieldName, spList.Title, spList.ID);
		SPList val = ExportToSharePointListSPObjectManager.TryGetSPList(spList.ParentWeb, ReferencedListUrlName);
		if (val == null)
		{
			ULS.SendTraceTag(21284962u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.PrepareLookupField: Failed to find Lookup Source list with name '{0}' for Field ='{1}' on the SharePoint List='{2}'; ListId='{3}'", ReferencedListUrlName, FieldName, spList.Title, spList.ID);
			return null;
		}
		if (!ExportToSharePointListSPObjectManager.EnsureSPLookupField(spList, LookupIdFieldName, LookupFieldName, deleteBehavior, val, DisplayFieldName, out var spFieldLookupId, out var spFieldLookupDisplay))
		{
			ULS.SendTraceTag(21337186u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.PrepareLookupField: Failed to setup lookup fields for Lookup ID Field '{0}' on the SharePoint List='{1}'; ListId='{2}'", FieldName, spList.Title, spList.ID);
			return null;
		}
		if (spFieldLookupId == null)
		{
			ULS.SendTraceTag(21284963u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.PrepareLookupField: Unable setup lookup field linking to ID Field for the source field '{0}' on SharePoint source list, for Lookup ID Field '{1}' on the SharePoint List='{2}'; ListId='{3}'", BoundFieldName, FieldName, spList.Title, spList.ID);
			return null;
		}
		string sPLookupSPItemFieldNameFromColumnName = ExportToSharePointListSPObjectManager.GetSPLookupSPItemFieldNameFromColumnName(base.ColumnName, val.Title);
		ExportToSharePointListSPObjectManager.SetSPFieldTitle(spFieldLookupId, sPLookupSPItemFieldNameFromColumnName, LookupIdFieldName);
		SPField result;
		if (string.IsNullOrEmpty(LookupFieldName))
		{
			ULS.SendTraceTag(21337187u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.PrepareLookupField: Returning Lookup Bound Field '{0}' for Lookup ID Field '{1}' on the SharePoint List='{2}'; ListId='{3}'", LookupIdFieldName, FieldName, spList.Title, spList.ID);
			result = spFieldLookupId;
		}
		else
		{
			if (spFieldLookupDisplay == null)
			{
				ULS.SendTraceTag(21284992u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.PrepareLookupField: Unable to prepare Lookup Display Field '{0}' for Lookup ID Field '{1}' on the SharePoint List='{2}'; ListId='{3}'", DisplayFieldName, FieldName, spList.Title, spList.ID);
				return null;
			}
			ULS.SendTraceTag(21337216u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.PrepareLookupField: returning Lookup Display Field '{0}' for Lookup ID Field '{1}' on the SharePoint List='{2}'; ListId='{3}'", LookupIdFieldName, FieldName, spList.Title, spList.ID);
			ExportToSharePointListSPObjectManager.SetSPFieldTitle(spFieldLookupDisplay, base.ColumnName, LookupFieldName);
			result = spFieldLookupDisplay;
		}
		ULS.SendTraceTag(21284993u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.PrepareLookupField: Complete Preparing SharePoint Lookup field for Lookup ID Field ='{0}' on the SharePoint List='{1}'; ListId='{2}'", FieldName, spList.Title, spList.ID);
		return result;
	}

	internal bool AssociateIndexToLookupField(SPListItem spListItem)
	{
		ULS.SendTraceTag(21284994u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: Start    Preparing SharePoint Lookup field for Field ='{0}' on the SharePoint List='{1}'; ListId='{2}'", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		SPList val = ExportToSharePointListSPObjectManager.TryGetSPList(spListItem.ParentList.ParentWeb, ReferencedListUrlName);
		if (val == null)
		{
			ULS.SendTraceTag(21284995u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: Unable to find Lookup Source list with name '{0}' for Field ='{1}' on the SharePoint List='{2}'; ListId='{3}'", ReferencedListUrlName, FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
			return true;
		}
		try
		{
			SPField val2 = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
			if (val2 == null || spListItem[val2.Id] == null)
			{
				ULS.SendTraceTag(21337217u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: No data exists on Lookup Field '{0}' of SharePoint Item '{1}' of the SharePoint List='{2}'; ListId='{3}'", FieldName, ((SPItem)spListItem).ID, val.Title, val.ID);
				return true;
			}
			int num = (int)spListItem[val2.Id];
			ULS.SendTraceTag(21284996u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: Trying to find Lookup Source item Id '{0}' from Field name '{1}' on the SharePoint List='{2}'; ListId='{3}'", num, BoundFieldName, val.Title, val.ID);
			SPListItem val3 = ExportToSharePointListSPObjectManager.FindItemByFieldValue(val, BoundFieldName, num);
			if (val3 != null)
			{
				ULS.SendTraceTag(21284997u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: Start to add reference for Field '{0}' on the SharePoint List='{1}'; ListId='{2}' to Lookup Source Field '{3}' of the Lookup Source SharePoint List='{4}'; ListId='{5}'", LookupIdFieldName, spListItem.ParentList.Title, spListItem.ParentList.ID, BoundFieldName, val.Title, val.ID);
				SPField val4 = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, LookupIdFieldName);
				if (spListItem[val4.Id] == null)
				{
					spListItem[val4.Id] = ((SPItem)val3)["ID"];
					((SPItem)spListItem).Update();
					ULS.SendTraceTag(21284998u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: Finish adding reference for Field '{0}' on the SharePoint List='{1}'; ListId='{2}' to Lookup Source Field '{3}' of the Lookup Source SharePoint List='{4}'; ListId='{5}'", LookupIdFieldName, spListItem.ParentList.Title, spListItem.ParentList.ID, BoundFieldName, val.Title, val.ID);
				}
				else
				{
					ULS.SendTraceTag(22630665u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: Already Set. reference for Field '{0}' on the SharePoint List='{1}'; ListId='{2}' to Lookup Source Field '{3}' of the Lookup Source SharePoint List='{4}'; ListId='{5}'", LookupIdFieldName, spListItem.ParentList.Title, spListItem.ParentList.ID, BoundFieldName, val.Title, val.ID);
				}
			}
			else
			{
				ULS.SendTraceTag(21284999u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: Unable to find Lookup Source item Id '{0}' from Field name '{1}' on the SharePoint List='{2}'; ListId='{3}'", num, BoundFieldName, val.Title, val.ID);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21285000u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerLookup.AssociateIndexToLookupField: Failed to find Lookup Source item and update lookup for Field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", LookupIdFieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
			return false;
		}
		return true;
	}
}

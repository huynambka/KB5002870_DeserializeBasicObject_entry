using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LookupTableInfo
{
	public byte SortOrder { get; internal set; }

	public string CheckedOutDate { get; internal set; }

	public string CheckedOutBy { get; internal set; }

	public string UpdatedDate { get; internal set; }

	public Guid Guid { get; internal set; }

	public LookupTableDataSet.LookupTablesRow LookupTableRow { get; internal set; }

	public string Name { get; set; }

	public CustomField.Type Type { get; set; }

	public int PSErrorCode { get; set; }

	public LookupTableInfo(Guid guid)
	{
		PSErrorCode = 0;
		CFHelpers instance = CFHelpers.GetInstance(PJContext.Current);
		LookupTableDataSet lookupTableDataSet = null;
		lookupTableDataSet = ((!(guid != Guid.Empty)) ? new LookupTableDataSet() : instance.ReadLookupTablesByUids(new Guid[1] { guid }, -1));
		LookupTableRow = lookupTableDataSet.LookupTables.FindByLT_UID(guid);
		if (LookupTableRow == null)
		{
			Guid = Guid.Empty;
			Name = "";
			Type = CustomField.Type.TEXT;
			SortOrder = 0;
			LookupTableRow = lookupTableDataSet.LookupTables.NewLookupTablesRow();
			CheckedOutBy = string.Empty;
			CheckedOutDate = string.Empty;
			UpdatedDate = string.Empty;
			return;
		}
		Guid = LookupTableRow.LT_UID;
		Name = LookupTableRow.LT_NAME;
		Type = CustomFieldUtil.GetCFType(LookupTableRow);
		SortOrder = LookupTableRow.LT_SORT_ORDER_ENUM;
		TextConverter textConverter = new TextConverter(PJContext.Current);
		if (!LookupTableRow.IsLT_CHECKOUTBYNull())
		{
			DataRow dataRow = instance.ResourceUserGuidsToNames(new Guid[1] { LookupTableRow.LT_CHECKOUTBY }).Tables[0].Rows[0];
			if (dataRow != null)
			{
				CheckedOutBy = (string)dataRow["RES_NAME"];
			}
			else
			{
				CheckedOutBy = string.Empty;
			}
			if (!LookupTableRow.IsLT_CHECKOUTDATENull())
			{
				CheckedOutDate = textConverter.Date.ToString(LookupTableRow.LT_CHECKOUTDATE, DateFormatType.ShortDate) + ' ' + textConverter.Date.ToString(LookupTableRow.LT_CHECKOUTDATE, DateFormatType.ShortTime);
			}
			else
			{
				CheckedOutDate = string.Empty;
			}
		}
		else
		{
			CheckedOutBy = PJContext.Current.UserName;
			CheckedOutDate = textConverter.Date.ToString(PJUtility.GetTodaysLocalDate(), DateFormatType.ShortDate);
		}
		if (!LookupTableRow.IsMOD_DATENull())
		{
			UpdatedDate = textConverter.Date.ToString(LookupTableRow.MOD_DATE, DateFormatType.ShortDate) + ' ' + textConverter.Date.ToString(LookupTableRow.MOD_DATE, DateFormatType.ShortTime);
		}
		else
		{
			UpdatedDate = string.Empty;
		}
	}
}

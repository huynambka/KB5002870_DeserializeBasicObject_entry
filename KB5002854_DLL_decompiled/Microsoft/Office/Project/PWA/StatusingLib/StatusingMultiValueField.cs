using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.StatusingLib;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class StatusingMultiValueField : List<object>
{
	private Guid _fieldid;

	private Guid _lookuptableid;

	private ConversionType _convtype;

	public Guid FieldID => _fieldid;

	public Guid LookupTableID => _lookuptableid;

	public ConversionType ConvType => _convtype;

	public StatusingMultiValueField(Guid fieldID, Guid lookupTableID, ConversionType convtype)
	{
		_fieldid = fieldID;
		_lookuptableid = lookupTableID;
		_convtype = convtype;
	}

	public static Dictionary<Guid, string> GetFormattedListFromDataSet(LookupTableDataSet ds, int formatType, string currencyCode, PJContext pjContext)
	{
		if (ds == null || ds.LookupTableTrees == null || ds.LookupTableTrees.Rows == null || ds.LookupTableMasks == null || ds.LookupTableMasks[0] == null)
		{
			throw new ArgumentException("The input dataset has no data.", "ds");
		}
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>(ds.LookupTableTrees.Rows.Count);
		TextConverter textConverter = new TextConverter(pjContext);
		LookupTables.MaskSequence lT_MASK_STRUCT_TYPE_ENUM = (LookupTables.MaskSequence)ds.LookupTableMasks[0].LT_MASK_STRUCT_TYPE_ENUM;
		ConversionType conversionType;
		switch (lT_MASK_STRUCT_TYPE_ENUM)
		{
		case LookupTables.MaskSequence.COST:
			conversionType = ConversionType.Cost;
			textConverter.SetCurrency((!string.IsNullOrEmpty(currencyCode)) ? currencyCode : pjContext.ServerCurrency);
			break;
		case LookupTables.MaskSequence.DATE:
			conversionType = ConversionType.Date;
			textConverter.Date.DefaultFormat = ((formatType == 0) ? DateFormatType.ShortDate : ((DateFormatType)formatType));
			break;
		case LookupTables.MaskSequence.DURATION:
			conversionType = ConversionType.Duration;
			if (formatType != 0)
			{
				textConverter.Duration.DefaultFormat = (DurationFormatType)formatType;
			}
			break;
		case LookupTables.MaskSequence.NUMBER_DECIMAL:
			conversionType = ConversionType.Number;
			break;
		case LookupTables.MaskSequence.FLAG:
			conversionType = ConversionType.YesNo;
			break;
		default:
			conversionType = ConversionType.String;
			break;
		}
		foreach (LookupTableDataSet.LookupTableTreesRow row in ds.LookupTableTrees.Rows)
		{
			dictionary.Add(value: (lT_MASK_STRUCT_TYPE_ENUM != LookupTables.MaskSequence.DURATION || formatType != 0) ? textConverter.ToString(conversionType, StatusingDataEdit.GetValueForLookupTableRow(row)) : textConverter.Duration.ToString(StatusingDataEdit.GetValueForLookupTableRow(row), (DurationFormatType)row.LT_VALUE_DUR_FMT), key: row.LT_STRUCT_UID);
		}
		return dictionary;
	}
}

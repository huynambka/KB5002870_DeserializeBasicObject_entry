using System;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ExcelKpi : Kpi
{
	public override bool SupportsFiltering => false;

	public string GoalCell
	{
		get
		{
			object obj = base.ListItem[new Guid("4181B96A-3125-4f75-B823-3A4D675C6B19")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
	}

	public string ValueCell
	{
		get
		{
			object obj = base.ListItem[new Guid("3B32F47B-F1A1-45ff-B5AD-7B28B84C720A")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ListItem[new Guid("3B32F47B-F1A1-45ff-B5AD-7B28B84C720A")] = value;
		}
	}

	public string WarningCell
	{
		get
		{
			object obj = base.ListItem[new Guid("EEAABF1D-F6AE-4dc6-873F-7397A17C36F0")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
	}

	public bool GoalFromWorkbook
	{
		get
		{
			object obj = base.ListItem[new Guid("20906227-D1C8-430c-989A-30A62E3E40B2")];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			base.ListItem[new Guid("20906227-D1C8-430c-989A-30A62E3E40B2")] = value;
		}
	}

	public bool WarningFromWorkbook
	{
		get
		{
			object obj = base.ListItem[new Guid("3C6188A0-2761-4e0a-9FC0-EE32D47E4D49")];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			base.ListItem[new Guid("3C6188A0-2761-4e0a-9FC0-EE32D47E4D49")] = value;
		}
	}

	public ExcelKpi(SPListItem item)
		: base(item)
	{
	}

	public override KPIConsts.KPIData CalculateKpiData(KpiFilterProvider filterProvider, string multiColumnParameter, string multiColumnParameterValue)
	{
		KPIConsts.KPIData kPIData = null;
		kPIData = new KPIConsts.KPIData();
		kPIData.Name = base.Title;
		kPIData.Description = base.Description;
		string formattedValue = null;
		string formattedValue2 = null;
		string formattedValue3 = null;
		string sessionIDFromWorkbook = KPIHelper.GetSessionIDFromWorkbook(base.DataSource);
		double value;
		double value2;
		double value3;
		try
		{
			KPIHelper.GetValueFromWorkbook(sessionIDFromWorkbook, ValueCell, out value, out formattedValue3);
			if (GoalFromWorkbook)
			{
				KPIHelper.GetValueFromWorkbook(sessionIDFromWorkbook, GoalCell, out value2, out formattedValue);
			}
			else
			{
				value2 = base.Goal;
				formattedValue = ((SPItem)base.ListItem).Fields[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")].GetFieldValueAsText((object)value2);
			}
			if (WarningFromWorkbook)
			{
				KPIHelper.GetValueFromWorkbook(sessionIDFromWorkbook, WarningCell, out value3, out formattedValue2);
			}
			else
			{
				value3 = base.Warning;
				formattedValue2 = ((SPItem)base.ListItem).Fields[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")].GetFieldValueAsText((object)value3);
			}
		}
		finally
		{
			KPIHelper.CloseExcelSession(sessionIDFromWorkbook);
		}
		if (base.LowerValuesAreBetter && value2 > value3)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2476));
		}
		if (!base.LowerValuesAreBetter && value2 < value3)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2475));
		}
		kPIData.StatusIcon = KPIHelper.getIcon(value, value2, value3, base.LowerValuesAreBetter);
		kPIData.Goal = value2;
		kPIData.FormattedGoal = formattedValue;
		kPIData.Value = Math.Round(value, 2);
		kPIData.FormattedValue = formattedValue3;
		kPIData.Warning = value3;
		kPIData.FormattedWarning = formattedValue2;
		kPIData.DetailLink = base.DisplayFormLinkNoParams;
		return kPIData;
	}
}

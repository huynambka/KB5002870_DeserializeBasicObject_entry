using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SharePointKpi : Kpi, IDisposable
{
	private bool disposed;

	private string valueExpressionOption;

	private string valueExpressionColumn;

	private SPWeb web;

	private SPList list;

	public bool PercentExpression
	{
		get
		{
			object obj = base.ListItem[new Guid("D43E8A19-F4F3-4e6a-B8C1-02E972C3ED6F")];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			base.ListItem[new Guid("D43E8A19-F4F3-4e6a-B8C1-02E972C3ED6F")] = value;
		}
	}

	public Guid ListViewGuid
	{
		get
		{
			string text = base.ListItem[new Guid("2C7DB8AF-02B0-4177-B77F-15C942C08427")] as string;
			Guid result = Guid.Empty;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					result = new Guid(text);
				}
				catch (ArgumentException ex)
				{
					ULS.SendExceptionTag(946108528u, ULSCat.msoulscat_SPS_BusinessData, ex, "Could not retrieve the ID of the view to which the SharePoint KPI is bound. KPI is ID {0} in ist {1}", ((SPItem)base.ListItem).ID.ToString(CultureInfo.InvariantCulture), List.DefaultViewUrl);
				}
			}
			return result;
		}
	}

	public string ListViewName
	{
		get
		{
			object obj = base.ListItem[new Guid("FC315A3F-6979-4da9-B5D5-3DC325556603")] as string;
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
	}

	public string ValueExpression
	{
		get
		{
			object obj = base.ListItem[new Guid("93DF9772-1E34-40c5-8C54-4BF3CDD56B34")] as string;
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
	}

	public string ValueExpressionColumn
	{
		get
		{
			InflateValueExpression();
			return valueExpressionColumn;
		}
	}

	public string ValueExpressionOption
	{
		get
		{
			InflateValueExpression();
			return valueExpressionOption;
		}
	}

	public override bool SupportsFiltering => true;

	private SPList List
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			try
			{
				SPSecurity.CatchAccessDeniedException = false;
				if (list == null)
				{
					SPSite val = new SPSite(base.DataSource);
					try
					{
						web = val.OpenWeb();
						list = web.GetList(base.DataSource);
						KPIHelper.RegisterWebForClosingOnSessionEnd(web);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
			return list;
		}
	}

	public SharePointKpi(SPListItem item)
		: base(item)
	{
	}

	~SharePointKpi()
	{
		Dispose(disposing: false);
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (disposed || !disposing)
		{
			return;
		}
		list = null;
		if (web != null)
		{
			KPIHelper.UnRegisterWebForClosingOnSessionEnd(web);
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					web.Close();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			web = null;
		}
		disposed = true;
	}

	private void InflateValueExpression()
	{
		if (string.IsNullOrEmpty(valueExpressionOption) || string.IsNullOrEmpty(valueExpressionColumn))
		{
			string valueExpression = ValueExpression;
			int num = valueExpression.IndexOf(";", StringComparison.Ordinal);
			if (num < 0)
			{
				ULS.SendTraceTag(959734578u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The aggregation value: {0} is not correct.  There is no ';'.", valueExpression);
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)6006));
			}
			valueExpressionOption = valueExpression.Substring(0, num);
			string text = valueExpression.Substring(checked(num + 1));
			num = text.LastIndexOf(":", StringComparison.Ordinal);
			if (num < 0)
			{
				ULS.SendTraceTag(959734579u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The aggregation value column: {0} is not correct.  There is no ':'.", text);
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)6006));
			}
			valueExpressionColumn = text.Remove(num);
		}
	}

	public override KPIConsts.KPIData CalculateKpiData(KpiFilterProvider filterProvider, string multiColumnParameter, string multiColumnParameterValue)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Invalid comparison between Unknown and I4
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Invalid comparison between Unknown and I4
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Invalid comparison between Unknown and I4
		KPIConsts.KPIData kPIData = null;
		kPIData = new KPIConsts.KPIData();
		kPIData.Name = base.Title;
		kPIData.Description = base.Description;
		kPIData.Goal = base.Goal;
		kPIData.Warning = base.Warning;
		string camlWhereExpressionFromFilters = GetCamlWhereExpressionFromFilters(filterProvider);
		kPIData.Value = KPIHelper.GetValueFromList(base.ListItem, camlWhereExpressionFromFilters, out var isFiltered, multiColumnParameter, multiColumnParameterValue);
		kPIData.Filtered = isFiltered;
		kPIData.StatusIcon = KPIHelper.getIcon(kPIData.Value, kPIData.Goal, base.Warning, base.LowerValuesAreBetter);
		if (PercentExpression)
		{
			kPIData.Value = Math.Round(kPIData.Value, 2);
			kPIData.FormatString = StringResourceManager.GetString((LocStringId)5977);
		}
		else if (!string.IsNullOrEmpty(ValueExpression))
		{
			SPField fieldByInternalName = List.Fields.GetFieldByInternalName(ValueExpressionColumn);
			SPFieldCalculated val = (SPFieldCalculated)(object)((fieldByInternalName is SPFieldCalculated) ? fieldByInternalName : null);
			SPFieldCurrency val2;
			SPFieldNumber val3;
			if ((val2 = (SPFieldCurrency)(object)((fieldByInternalName is SPFieldCurrency) ? fieldByInternalName : null)) != null)
			{
				int lcid = val2.CurrencyLocaleId;
				SPNumberFormatTypes numberFormat = ((SPFieldNumber)val2).DisplayFormat;
				kPIData.FormatProvider = (double value) => SPFieldCurrency.GetFieldValueAsText(value, CultureInfo.CurrentCulture, lcid, numberFormat);
			}
			else if (val != null && (int)val.OutputType == 10)
			{
				int lcid2 = val.CurrencyLocaleId;
				SPNumberFormatTypes numberFormat2 = val.DisplayFormat;
				kPIData.FormatProvider = (double value) => SPFieldCurrency.GetFieldValueAsText(value, CultureInfo.CurrentCulture, lcid2, numberFormat2);
			}
			else if ((val3 = (SPFieldNumber)(object)((fieldByInternalName is SPFieldNumber) ? fieldByInternalName : null)) != null)
			{
				bool asPercent = val3.ShowAsPercentage;
				SPNumberFormatTypes numberFormat3 = val3.DisplayFormat;
				kPIData.FormatProvider = (double value) => SPFieldNumber.GetFieldValueAsText(value, CultureInfo.CurrentCulture, asPercent, numberFormat3);
			}
			else if (val != null && ((int)val.OutputType == 9 || (int)val.OutputType == 1))
			{
				bool asPercent2 = val.ShowAsPercentage;
				SPNumberFormatTypes numberFormat4 = val.DisplayFormat;
				kPIData.FormatProvider = (double value) => SPFieldNumber.GetFieldValueAsText(value, CultureInfo.CurrentCulture, asPercent2, numberFormat4);
			}
		}
		kPIData.DetailLink = base.DisplayFormLinkNoParams;
		return kPIData;
	}

	protected override IEnumerable<ConsumerParameter> GetConsumerParameters()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		List<ConsumerParameter> list = new List<ConsumerParameter>();
		try
		{
			if (List != null)
			{
				SPFieldCollection fields = this.list.Fields;
				foreach (SPField item in (SPBaseCollection)fields)
				{
					SPField val = item;
					if (!SharePointFilterUtil.IgnoreField(val) && val.Filterable)
					{
						list.Add(new ConsumerParameter(val.Title, (ConsumerParameterCapabilities)7));
					}
				}
			}
		}
		catch (FileNotFoundException)
		{
		}
		return list;
	}

	private string GetCamlWhereExpressionFromFilters(KpiFilterProvider filterProvider)
	{
		string text = string.Empty;
		if (filterProvider != null)
		{
			foreach (IFilterValues applicableFilterValue in GetApplicableFilterValues(filterProvider.Filters))
			{
				if (applicableFilterValue.ParameterValues == null)
				{
					continue;
				}
				SPField val = List.Fields[applicableFilterValue.ParameterName];
				string fieldNameAndType = val.InternalName + ":" + KPIHelper.GetFieldTypeAsString(val);
				string text2 = string.Empty;
				foreach (string parameterValue in applicableFilterValue.ParameterValues)
				{
					if (string.IsNullOrEmpty(text2))
					{
						text2 = KPIHelper.BuildOneItem(fieldNameAndType, parameterValue, "IsEqualTo");
						continue;
					}
					string query = KPIHelper.BuildOneItem(fieldNameAndType, parameterValue, "IsEqualTo");
					text2 = KPIHelper.CombineItems(text2, query, "Or");
				}
				text = ((!string.IsNullOrEmpty(text)) ? KPIHelper.CombineItems(text, text2, "And") : text2);
			}
		}
		return text;
	}
}

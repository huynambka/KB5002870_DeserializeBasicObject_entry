using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class Kpi
{
	private SPListItem listItem;

	private IList<ConsumerParameter> consumerParameters;

	private Dictionary<string, List<string>> filterParameterDataSources = new Dictionary<string, List<string>>();

	public SPListItem ListItem => listItem;

	public bool CachingEnabled
	{
		get
		{
			object obj = ListItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")];
			if (obj != null)
			{
				return !(bool)obj;
			}
			return false;
		}
		set
		{
			ListItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] = !value;
		}
	}

	public string DataSource
	{
		get
		{
			return KPIHelper.GetUrlFromProperty(ListItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
		}
		set
		{
			ListItem[new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")] = value;
		}
	}

	public string LinkTitle
	{
		get
		{
			object obj = ((SPItem)ListItem)["LinkTitle"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
	}

	public string EditLink => ListItem.ParentList.RootFolder.ServerRelativeUrl + "/EditForm.aspx?ID=" + ((SPItem)ListItem).ID.ToString(CultureInfo.InvariantCulture) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.PathAndQuery);

	public string DisplayFormLinkNoParams
	{
		get
		{
			string text = KPIHelper.GetUrlFromProperty(ListItem, new Guid("9730102C-9470-4515-960E-6DFB2D89A68B"));
			if (!string.IsNullOrEmpty(text) && !KPIHelper.isValidUrl(text))
			{
				text = string.Empty;
			}
			if (string.IsNullOrEmpty(text) || text.IndexOf("KpiProfilePage", StringComparison.OrdinalIgnoreCase) != -1)
			{
				text = ListItem.ParentList.RootFolder.ServerRelativeUrl + "/DispForm.aspx?ID=" + ((SPItem)ListItem).ID.ToString(CultureInfo.InvariantCulture) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.PathAndQuery);
			}
			return text;
		}
	}

	public string DisplayFormLink => DisplayFormLinkNoParams;

	public string Title
	{
		get
		{
			object obj = ((SPItem)ListItem)["Title"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			((SPItem)ListItem)["Title"] = value;
		}
	}

	public string Comments
	{
		get
		{
			object obj = ListItem[new Guid("0121CB2B-4515-44f2-9D5A-0DCB3BF556AA")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
	}

	public string Description
	{
		get
		{
			object obj = ListItem[new Guid("249A1C1A-5A3E-4173-ABAD-779B01892510")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			ListItem[new Guid("249A1C1A-5A3E-4173-ABAD-779B01892510")] = value;
		}
	}

	public double Goal
	{
		get
		{
			object obj = ListItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")];
			if (obj != null)
			{
				return (double)obj;
			}
			return 0.0;
		}
		set
		{
			ListItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] = value;
		}
	}

	public double Warning
	{
		get
		{
			object obj = ListItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")];
			if (obj != null)
			{
				return (double)obj;
			}
			return 0.0;
		}
		set
		{
			ListItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] = value;
		}
	}

	public double Trend
	{
		get
		{
			object obj = ListItem[new Guid("11A86235-9D18-4134-B58C-FA7243F4CBBA")];
			if (obj != null)
			{
				return (double)obj;
			}
			return double.MinValue;
		}
		set
		{
			ListItem[new Guid("11A86235-9D18-4134-B58C-FA7243F4CBBA")] = value;
		}
	}

	public double Status
	{
		get
		{
			object obj = ListItem[new Guid("3C497036-038F-41db-AEC7-C9849649B135")];
			if (obj != null)
			{
				return (double)obj;
			}
			return 0.0;
		}
	}

	public double Value
	{
		get
		{
			object obj = ListItem[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")];
			if (obj != null)
			{
				return (double)obj;
			}
			return double.NaN;
		}
	}

	public string FormattedGoal
	{
		get
		{
			object obj = ListItem[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			ListItem[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = value;
		}
	}

	public string FormattedWarning
	{
		get
		{
			object obj = ListItem[new Guid("F53D350D-854E-4962-9318-89D56D30773A")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			ListItem[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = value;
		}
	}

	public string FormattedValue
	{
		get
		{
			object obj = ListItem[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			ListItem[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = value;
		}
	}

	public bool LowerValuesAreBetter
	{
		get
		{
			object obj = ListItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ListItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")] = value;
		}
	}

	public string UpdateError
	{
		get
		{
			object obj = ListItem[new Guid("E247CBB0-ABB3-4759-B9F4-0128E37DD34A")];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			ListItem[new Guid("E247CBB0-ABB3-4759-B9F4-0128E37DD34A")] = value;
		}
	}

	public bool IsCustomDisplayForm => !DisplayFormLink.Contains("DispForm.aspx");

	public abstract bool SupportsFiltering { get; }

	public IList<ConsumerParameter> ConsumerParameters
	{
		get
		{
			if (consumerParameters == null)
			{
				consumerParameters = new DeferredList<ConsumerParameter>(GetConsumerParameters);
			}
			return consumerParameters;
		}
	}

	protected Kpi(SPListItem listItem)
	{
		this.listItem = listItem;
	}

	protected IEnumerable<IFilterValues> GetApplicableFilterValues(IList<IFilterValues> filters)
	{
		List<IFilterValues> list = new List<IFilterValues>();
		if (filters.Count > 0)
		{
			Dictionary<string, IFilterValues> dictionary = new Dictionary<string, IFilterValues>();
			foreach (IFilterValues filter in filters)
			{
				if (!dictionary.ContainsKey(filter.ParameterName))
				{
					dictionary.Add(filter.ParameterName, filter);
				}
			}
			foreach (ConsumerParameter consumerParameter in ConsumerParameters)
			{
				if (dictionary.ContainsKey(consumerParameter.Name))
				{
					list.Add(dictionary[consumerParameter.Name]);
				}
			}
		}
		return list;
	}

	protected virtual IEnumerable<ConsumerParameter> GetConsumerParameters()
	{
		return new List<ConsumerParameter>();
	}

	public KPIConsts.KPIData GetKpiData()
	{
		return GetKpiData(null, null, null);
	}

	public KPIConsts.KPIData GetKpiData(KpiFilterProvider filterProvider)
	{
		return GetKpiData(filterProvider, null, null);
	}

	public KPIConsts.KPIData GetKpiData(KpiFilterProvider filterProvider, string multiColumnParameter, string multiColumnParameterValue)
	{
		bool flag = filterProvider != null && (filterProvider.Filters.Count > 0 || filterProvider.Filters.Count > 0);
		bool flag2 = !string.IsNullOrEmpty(multiColumnParameter) && !string.IsNullOrEmpty(multiColumnParameterValue);
		bool flag3 = this is AnalysisServicesKpi analysisServicesKpi && analysisServicesKpi.IncludeHierarchy;
		if (!CachingEnabled || flag || flag2 || flag3)
		{
			return CalculateKpiData(filterProvider, multiColumnParameter, multiColumnParameterValue);
		}
		return GetCachedKpiData();
	}

	public abstract KPIConsts.KPIData CalculateKpiData(KpiFilterProvider filterProvider, string multiColumnParameter, string multiColumnParameterValue);

	protected virtual KPIConsts.KPIData GetCachedKpiData()
	{
		if (!string.IsNullOrEmpty(UpdateError))
		{
			throw new ArgumentException(SPHttpUtility.HtmlEncode(UpdateError));
		}
		KPIConsts.KPIData kPIData = new KPIConsts.KPIData();
		kPIData.Name = Title;
		kPIData.Description = Description;
		kPIData.Goal = Goal;
		kPIData.Value = Value;
		kPIData.StatusIcon = KPIHelper.getIcon(Value, Goal, Warning, LowerValuesAreBetter);
		kPIData.DetailLink = DisplayFormLinkNoParams;
		kPIData.Warning = Warning;
		kPIData.FormattedGoal = FormattedGoal;
		kPIData.FormattedValue = FormattedValue;
		kPIData.FormattedWarning = FormattedWarning;
		kPIData.TrendIcon = Trend;
		return kPIData;
	}
}

using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[DataContract]
internal class RefinerConfiguration
{
	private const int DEFAULT_NUM_DEEPHITS = 100000;

	private const string Sort = "sort";

	private const string DeepHitsString = "deephits";

	private const string DiscretizeManual = "discretize=manual";

	private const string Frequency = "frequency";

	private const string NameString = "name";

	private const string Number = "number";

	private const string Ascending = "ascending";

	private const string Descending = "descending";

	private const string Filter = "filter";

	[DataMember(Name = "propertyName")]
	public string propertyName;

	[DataMember(Name = "deepHits")]
	public int deepHits = 100000;

	[DataMember(Name = "displayName")]
	public string displayName;

	[DataMember(Name = "displayTemplate")]
	public string displayTemplate;

	[DataMember(Name = "maxNumberRefinementOptions")]
	public int maxNumberRefinementOptions;

	[DataMember(Name = "type")]
	public string type;

	[DataMember(Name = "refinerSpecStringOverride")]
	public string refinerSpecStringOverride;

	[DataMember(Name = "useDefaultDateIntervals")]
	public bool useDefaultDateIntervals;

	[DataMember(Name = "isInherited")]
	public bool isInherited;

	[DataMember(Name = "sortBy")]
	public int sortBy;

	[DataMember(Name = "sortOrder")]
	public int sortOrder;

	[DataMember(Name = "intervals")]
	public float[] intervals;

	[DataMember(Name = "aliases")]
	public string[] aliases;

	[ScriptIgnore]
	public RefinementOptionsSortBy SortBy
	{
		get
		{
			return (RefinementOptionsSortBy)sortBy;
		}
		set
		{
			sortBy = (int)value;
		}
	}

	[ScriptIgnore]
	public RefinementOptionsSortOrder SortOrder
	{
		get
		{
			return (RefinementOptionsSortOrder)sortOrder;
		}
		set
		{
			sortOrder = (int)value;
		}
	}

	[ScriptIgnore]
	public ManagedDataType ManagedDataType
	{
		get
		{
			if (string.IsNullOrEmpty(type))
			{
				return ManagedDataType.Unsupported;
			}
			return (ManagedDataType)Enum.Parse(typeof(ManagedDataType), type);
		}
		set
		{
			type = Enum.Format(typeof(ManagedDataType), value, "G");
		}
	}

	public RefinerConfiguration Copy()
	{
		return (RefinerConfiguration)MemberwiseClone();
	}

	internal string RefinerString(bool includePropertyName = true, string valueFilter = "*")
	{
		if (!string.IsNullOrEmpty(refinerSpecStringOverride))
		{
			string text = refinerSpecStringOverride;
			if (includePropertyName)
			{
				text = propertyName + text;
			}
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("deephits");
		stringBuilder.Append("=");
		stringBuilder.Append(deepHits.ToString(CultureInfo.InvariantCulture));
		if (ManagedDataType == ManagedDataType.Text || ManagedDataType == ManagedDataType.YesNo || ManagedDataType == ManagedDataType.Unsupported)
		{
			if (SortBy != RefinementOptionsSortBy.Frequency || SortOrder != RefinementOptionsSortOrder.Descending)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("sort");
				stringBuilder.Append("=");
				switch (SortBy)
				{
				case RefinementOptionsSortBy.Frequency:
					stringBuilder.Append("frequency");
					break;
				case RefinementOptionsSortBy.Name:
					stringBuilder.Append("name");
					break;
				case RefinementOptionsSortBy.Number:
					stringBuilder.Append("number");
					break;
				default:
					stringBuilder.Append("frequency");
					break;
				}
				stringBuilder.Append("/");
				switch (SortOrder)
				{
				case RefinementOptionsSortOrder.Ascending:
					stringBuilder.Append("ascending");
					break;
				case RefinementOptionsSortOrder.Descending:
					stringBuilder.Append("descending");
					break;
				default:
					stringBuilder.Append("descending");
					break;
				}
			}
			if (maxNumberRefinementOptions > 0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("filter");
				stringBuilder.Append("=");
				stringBuilder.Append(maxNumberRefinementOptions.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("/0/");
				stringBuilder.Append(valueFilter);
			}
		}
		else if (ManagedDataType == ManagedDataType.Decimal || ManagedDataType == ManagedDataType.Double || ManagedDataType == ManagedDataType.Integer)
		{
			if (intervals != null && intervals.Length > 0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("discretize=manual");
				float[] array = intervals;
				foreach (float num in array)
				{
					stringBuilder.Append("/");
					string text2 = ((ManagedDataType == ManagedDataType.Integer) ? "F0" : "F");
					stringBuilder.Append(num.ToString(text2));
				}
			}
		}
		else if (ManagedDataType == ManagedDataType.DateTime)
		{
			if (intervals != null && intervals.Length > 0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("discretize=manual");
				float[] array2 = intervals;
				foreach (float num2 in array2)
				{
					DateTime dateTime = DateTime.Now.AddDays(num2);
					dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0).ToUniversalTime();
					stringBuilder.Append("/");
					stringBuilder.Append(SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime));
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1954501u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefinerConfiguration.RefinerString is invoked for unsupported managed property type '{0}'", type);
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Insert(0, "(");
			if (includePropertyName)
			{
				stringBuilder.Insert(0, propertyName);
			}
			stringBuilder.Insert(stringBuilder.Length, ")");
		}
		else if (includePropertyName)
		{
			stringBuilder.Append(propertyName);
		}
		return stringBuilder.ToString();
	}
}

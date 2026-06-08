using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.ProjectServer;

public abstract class CostRate : PJClientCallable
{
	internal const string UrlSegment = "GetByDateUrl";

	internal const string DateArgument = "effectiveDate";

	private Lazy<Uri> _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>
	{
		{ "RES_UID", "Id" },
		{ "RES_RATE_EFFECTIVE_DATE", "EffectiveStarting" },
		{ "RES_STD_RATE", "StandardRate" },
		{ "RES_OVT_RATE", "OvertimeRate" },
		{ "RES_COST_PER_USE", "CostPerUse" },
		{ "RES_RATE_TABLE", "Name" }
	});

	internal Uri UrlPath => _urlPath.Value;

	internal ICostRateData CostRateData { get; private set; }

	protected CostRateCollection CostRateCollection { get; private set; }

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(CostRateCollection.Table.ObjectId, EffectiveStarting);

	public virtual DateTime EffectiveStarting => CostRateData.EffectiveDate;

	public virtual DateTime EffectiveUntil => CostRateCollection.GetEffectiveEndDate(this);

	public virtual double StandardRate
	{
		get
		{
			return CostRateData.StandardRate;
		}
		set
		{
			CostRateData.StandardRate = value;
		}
	}

	public virtual double OvertimeRate
	{
		get
		{
			return CostRateData.OvertimeRate;
		}
		set
		{
			CostRateData.OvertimeRate = value;
		}
	}

	public virtual double CostPerUse
	{
		get
		{
			return CostRateData.CostPerUse;
		}
		set
		{
			CostRateData.CostPerUse = value;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal CostRate(ICostRateData costRateData, CostRateCollection parentCollection)
	{
		CostRateData = costRateData;
		CostRateCollection = parentCollection;
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}({2}='{3}')", CostRateCollection.UrlPath, "GetByDateUrl", "effectiveDate", PJClientCallable<UpdateTracker>.DateToString(EffectiveStarting)), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	public virtual bool DeleteObject()
	{
		return CostRateCollection.Remove(this);
	}

	internal void RESTfulUpdate()
	{
		CostRateCollection.RESTfulUpdate();
	}
}

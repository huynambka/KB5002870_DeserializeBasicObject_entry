using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ExperimentSessionMetrics : SPSimpleUsageEvent
{
	internal Guid ExperimentId;

	internal Guid ModelId;

	internal bool IsTreatment;

	internal string TenantId;

	internal string UserId;

	internal DateTime SessionTime;

	internal string MetricType;

	internal double Value;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ExperimentId", ExperimentId);
			dictionary.Add("ModelId", ModelId);
			dictionary.Add("IsTreatment", IsTreatment);
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("UserId", UserId);
			dictionary.Add("SessionTime", SessionTime);
			dictionary.Add("MetricType", MetricType);
			dictionary.Add("Value", Value);
			return dictionary;
		}
	}

	public ExperimentSessionMetrics(Guid pExperimentId, Guid pModelId, bool pIsTreatment, string pTenantId, string pUserId, DateTime pSessionTime, string pMetricType, double pValue)
	{
		ExperimentId = pExperimentId;
		ModelId = pModelId;
		IsTreatment = pIsTreatment;
		TenantId = pTenantId;
		UserId = pUserId;
		SessionTime = pSessionTime;
		MetricType = pMetricType;
		Value = pValue;
	}

	internal ExperimentSessionMetrics()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ExperimentSessionMetrics", PropertyDictionary);
	}

	public static void WriteLog(Guid pExperimentId, Guid pModelId, bool pIsTreatment, string pTenantId, string pUserId, DateTime pSessionTime, string pMetricType, double pValue)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ExperimentId", pExperimentId);
		dictionary.Add("ModelId", pModelId);
		dictionary.Add("IsTreatment", pIsTreatment);
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("UserId", pUserId);
		dictionary.Add("SessionTime", pSessionTime);
		dictionary.Add("MetricType", pMetricType);
		dictionary.Add("Value", pValue);
		SPSimpleUsageEventLog.WriteLog("ExperimentSessionMetrics", dictionary);
	}
}

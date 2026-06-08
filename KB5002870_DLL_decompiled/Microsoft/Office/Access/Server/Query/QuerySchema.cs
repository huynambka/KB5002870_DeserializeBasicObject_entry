using System;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Engine;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QuerySchema : ISchemaProvider
{
	private SPWeb m_web;

	private IMSysAso m_sysAso;

	public QuerySchema(SPWeb web, IMSysAso msysAso)
	{
		ULS.ShipAssertTag(859006512u, ULSCat.msoulscat_ACCSRV14_Query, null != web, "QuerySchema.QuerySchema: WEB argument should be valid.");
		m_web = web;
		m_sysAso = msysAso;
	}

	public IObjectMetaData GetMetaData(string objectName, AccessServerObjectType objectType)
	{
		if (string.IsNullOrEmpty(objectName))
		{
			throw new ArgumentNullException("objectName");
		}
		IObjectMetaData objectMetaData = null;
		ULS.PerfmonIncrement(PCID.As14QpActiveGetMetaDataRequests, 1L);
		ULS.PerfmonEvent(PCID.As14QpGetMetaDataPerSecond);
		try
		{
			if (QueryUtilities.ValidObjectName(objectName))
			{
				IMSysAsoItem iMSysAsoItem = m_sysAso.FindItem(objectName, AccessServerObjectType.Query);
				if (iMSysAsoItem != null)
				{
					if (iMSysAsoItem.ObjectType == AccessServerObjectType.Entity && (objectType == AccessServerObjectType.Entity || objectType == AccessServerObjectType.Unknown))
					{
						SPList val = iMSysAsoItem.EnsureList(m_web);
						if (val == null)
						{
							ULS.SendTraceTag(859006822u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.GetSchema: Invalid source '{0}' to get schema", objectName);
							return null;
						}
						objectMetaData = new ObjectMetaData(val, iMSysAsoItem);
					}
					else if (AccessServerObjectType.Query == iMSysAsoItem.ObjectType && (objectType == AccessServerObjectType.Query || objectType == AccessServerObjectType.Unknown))
					{
						objectMetaData = new ObjectMetaData(null, iMSysAsoItem);
						ExecutionPlan executionPlan = QueryStorage.GetExecutionPlan(iMSysAsoItem, m_web);
						ULS.ShipAssertTag(1681094452u, ULSCat.msoulscat_ACCSRV14_Query, executionPlan != null);
						QueryUtilities.FillInSchema(objectMetaData, executionPlan);
					}
				}
			}
			else if (AccessServerObjectType.Query == objectType || AccessServerObjectType.Unknown == objectType)
			{
				return GetObjectMetaDataFromAXL(m_sysAso, objectName);
			}
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14QpActiveGetMetaDataRequests, -1L);
		}
		return objectMetaData;
	}

	private IObjectMetaData GetObjectMetaDataFromAXL(IMSysAso msysAso, string axl)
	{
		IObjectMetaData objectMetaData = new ObjectMetaData(null, null);
		ULS.PerfmonEvent(PCID.As14QpCompilationsPerSecond);
		ExecutionPlan executionPlan = QueryStorage.CreateTransientExecutionPlan(this, axl, msysAso);
		QueryUtilities.FillInSchema(objectMetaData, executionPlan);
		return objectMetaData;
	}
}

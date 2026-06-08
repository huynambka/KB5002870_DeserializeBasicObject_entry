using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

public sealed class SPEventExecutionScopeData
{
	private const string SPEventExecutionScopeDataKey = "_SPEventExectionScopeData";

	private List<Exception> eventExecutionExceptions;

	public static SPEventExecutionScopeData Current
	{
		get
		{
			object obj = SPThreadContext.Get("_SPEventExectionScopeData");
			if (obj == null)
			{
				obj = new SPEventExecutionScopeData();
				SPThreadContext.Set("_SPEventExectionScopeData", obj);
				ULS.SendTraceTag(2417377u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Added SPEventExecutionScopeData to thread context.");
			}
			return (SPEventExecutionScopeData)obj;
		}
	}

	internal List<Exception> EventExecutionExceptions
	{
		get
		{
			if (eventExecutionExceptions == null)
			{
				eventExecutionExceptions = new List<Exception>();
			}
			return eventExecutionExceptions;
		}
	}

	public ReadOnlyCollection<Exception> ExecutionExceptions => new ReadOnlyCollection<Exception>(EventExecutionExceptions);

	internal string GetCompoundExceptionString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Exception eventExecutionException in EventExecutionExceptions)
		{
			stringBuilder.Append("\n");
			stringBuilder.Append(eventExecutionException.ToString());
		}
		return stringBuilder.ToString();
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Ceres.ContentEngine.ComponentClient;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.Cmdlet;

internal sealed class DictionaryImport
{
	internal delegate void CallBackMessageWriter(string message, bool exception, Guid flowId);

	private const int Interval = 5000;

	internal void Deploy(CtsConnection connection, string fileName, string deploymentFlow, IDictionary<string, string> flowParameters, CallBackMessageWriter messageWriter)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		FlowExecutionInfo val = connection.StartFlow(deploymentFlow, flowParameters);
		VerifyNotNull(val, messageWriter, flowParameters);
		ULSEvent.eventLinguisticsDictionaryImportCmdletStarted.Send(ULS.LogSourceName, flowParameters["Correlation"], flowParameters["SearchServiceApplicationId"], flowParameters["DictionaryName"], fileName, val.FlowIdentifier.ToString());
		if ((int)val.State == 4)
		{
			messageWriter(StringResourceManager.GetString((LocStringId)2066), exception: false, val.FlowIdentifier);
		}
		try
		{
			while ((int)val.State == 4)
			{
				Thread.Sleep(5000);
				val = connection.GetFlowStatus();
				VerifyNotNull(val, messageWriter, flowParameters);
			}
		}
		catch (Exception)
		{
			VerifyNotNull(null, messageWriter, flowParameters);
		}
		if ((int)val.State == 8)
		{
			ULSEvent.eventLinguisticsDictionaryImportCmdletCompleted.Send(ULS.LogSourceName, flowParameters["Correlation"], flowParameters["SearchServiceApplicationId"], flowParameters["DictionaryName"]);
			messageWriter(StringResourceManager.GetString((LocStringId)2067), exception: false, Guid.Empty);
			return;
		}
		string text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2068), new object[2]
		{
			flowParameters["DictionaryName"],
			val.FailMessage
		});
		ULSEvent.eventLinguisticsDictionaryImportCmdletFailed.Send(ULS.LogSourceName, flowParameters["Correlation"], flowParameters["SearchServiceApplicationId"], flowParameters["DictionaryName"], text);
		messageWriter(text, exception: false, Guid.Empty);
	}

	private static void VerifyNotNull(FlowExecutionInfo executionInfo, CallBackMessageWriter messageWriter, IDictionary<string, string> flowParameters)
	{
		if (executionInfo == null)
		{
			string text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2069), new object[1] { flowParameters["DictionaryName"] });
			ULSEvent.eventLinguisticsDictionaryImportCmdletFailed.Send(ULS.LogSourceName, flowParameters["Correlation"], flowParameters["SearchServiceApplicationId"], flowParameters["DictionaryName"], text);
			messageWriter(text, exception: true, Guid.Empty);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[DataContract]
public class ConversionWorkerRequest : WorkerRequest
{
	[DataMember]
	public ViewFormat ViewFormat { get; private set; }

	public ConversionWorkerRequest(Guid id, ViewFormat format, Dictionary<string, string> settings, string outputFile)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		((WorkerRequest)this).Guid = id;
		ViewFormat = format;
		((WorkerRequest)this).Settings = new AppSettings();
		if (settings != null)
		{
			StringBuilder stringBuilder = new StringBuilder("Conversion settings - ", 256);
			foreach (KeyValuePair<string, string> setting in settings)
			{
				((WorkerRequest)this).Settings.AddSetting(setting.Key, setting.Value);
				stringBuilder.AppendFormat("{0} : {1}, ", setting.Key, setting.Value);
			}
			Log.TraceTag(136896u, (LogCategory)684, Log.Level.Info, stringBuilder.ToString());
		}
		EnsureSettings(outputFile);
	}

	public sealed override IRequestHandler GetRequestHandler(IAppServerHost appServerHost, AppManagerProxy appManagerProxy)
	{
		if (appServerHost == null)
		{
			throw new ArgumentNullException("appServerHost");
		}
		IServer server = appServerHost.GetServer();
		return (IRequestHandler)(object)new ConversionRequestHandler((IViewerServer)(object)((server is IViewerServer) ? server : null), appManagerProxy);
	}

	private void EnsureSettings(string outputFile)
	{
		((WorkerRequest)this).Settings.AddSetting("EnabledFormats", "pptx,potx,ppsx,pptm,potm,ppsm,ppt,pot,pps");
		((WorkerRequest)this).Settings.AddSetting("DisableBinaryFileScan", value: false);
		((WorkerRequest)this).Settings.AddSetting("outputFile", outputFile);
	}
}

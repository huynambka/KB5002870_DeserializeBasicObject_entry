using System;
using System.IO;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public interface ILocalCobaltRequestContext
{
	string ClientId { get; }

	string UserSessionId { get; }

	string LocalCobaltClusterId { get; }

	string LocalCobaltMachineId { get; }

	string LocalCobaltSessionId { get; }

	string RealtimeChannelMachineIdHint { get; }

	string ServiceUri { get; }

	bool? IsUserAlone { get; }

	bool LocalCobaltSessionHasBackup { get; set; }

	bool LocalCobaltEnabled { get; }

	bool DisableAutoSaveForSession { get; set; }

	bool ForceUpdateBaseDoc { get; set; }

	bool IsInitialCobaltCommit { get; set; }

	bool LocalCobaltSessionInfoUpdated { get; }

	void AddToCorrelation();

	bool CanUseLocalCobaltForPartition(Guid partition);

	void Dispose();

	Stream ExecuteRequest(BaseDocument baseDoc, Stream requestStream);
}

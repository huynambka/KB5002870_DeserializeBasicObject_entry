using System;
using System.Collections.Generic;
using Microsoft.SharePoint.FileSync;

namespace Microsoft.Vroom.Helpers;

internal class SkySyncResult
{
	public Exception Exception { get; set; }

	public bool HasMoreResults { get; set; }

	public IEnumerable<SyncRecordBase> Records { get; set; }

	public SkySyncResyncAction ResyncAction { get; set; }

	public SkySyncStatus Status { get; set; }

	public string Token { get; set; }
}

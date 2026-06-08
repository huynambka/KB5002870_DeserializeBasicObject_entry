using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
public abstract class TrackedUpdatesInfo
{
	public TrackedUpdate[] Updates { get; private set; }

	protected TrackedUpdatesInfo(IEnumerable<TrackedUpdate> updates)
	{
		Updates = (updates ?? ((IEnumerable<TrackedUpdate>)new TrackedUpdate[0])).ToArray();
	}
}
[Serializable]
public class TrackedUpdatesInfo<TIdType> : TrackedUpdatesInfo
{
	public TIdType UpdateTrackingId { get; private set; }

	public TrackedUpdatesInfo(TIdType trackingId, IEnumerable<TrackedUpdate> updates)
		: base(updates)
	{
		UpdateTrackingId = trackingId;
	}
}

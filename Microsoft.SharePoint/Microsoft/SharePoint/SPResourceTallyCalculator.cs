using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF3 RID: 7667
	// (Invoke) Token: 0x06012EF2 RID: 77554
	internal delegate SPResourceTally SPResourceTallyCalculator<TKey>(TKey key, SPResourceKind kind, int slots, SPLongTickTimer timer);
}

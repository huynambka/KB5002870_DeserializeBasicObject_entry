namespace Microsoft.SharePoint;

internal delegate SPResourceTally SPResourceTallyCalculator<TKey>(TKey key, SPResourceKind kind, int slots, SPLongTickTimer timer);

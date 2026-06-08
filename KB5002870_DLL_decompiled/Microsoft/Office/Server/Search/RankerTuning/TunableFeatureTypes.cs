namespace Microsoft.Office.Server.Search.RankerTuning;

public enum TunableFeatureTypes
{
	UnknownGeneric = -1,
	BM25FStream,
	GenericStatic,
	BucketedStaticFeature,
	Proximity,
	GenericDynamic,
	SocialDistance
}

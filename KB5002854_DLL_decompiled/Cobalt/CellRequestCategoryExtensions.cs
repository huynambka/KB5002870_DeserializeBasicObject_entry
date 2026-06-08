using Cobalt.AllMetrics;

namespace Cobalt;

public static class CellRequestCategoryExtensions
{
	public static QueryChangesRequest QueryChanges(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<QueryChangesRequest>();
	}

	public static QueryChangesRequest QueryChanges(this RequestBatch requestBatch)
	{
		return requestBatch.CreateRequest<QueryChangesRequest>();
	}

	public static void NoChanges(this QueryChangesRequest query)
	{
		StorageIndex.Builder builder = new StorageIndex.Builder(DataElementId.New(), SerialNumber.New());
		StorageIndex storageIndex = builder.FinishBuild();
		query.Output = new QueryChangesRequest.OutputType
		{
			IsPartialResult = false,
			StorageIndexId = storageIndex.Id
		};
		query.ResponseDataElementCollection.AddDataElement(storageIndex);
		CellRequestConciseLoggingMetrics metrics = query.GetMetrics<CellRequestConciseLoggingMetrics>();
		if (metrics != null)
		{
			metrics.NoChanges = true;
		}
	}

	public static PutChangesRequest PutChanges(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<PutChangesRequest>();
	}

	public static PutChangesRequest PutChanges(this RequestBatch requestBatch)
	{
		return requestBatch.CreateRequest<PutChangesRequest>();
	}

	public static QueryTotalDataElementSizeRequest QueryTotalDataElementSize(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<QueryTotalDataElementSizeRequest>();
	}

	public static AllocateExtendedGuidRangeRequest AllocateExtendedGuidRange(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<AllocateExtendedGuidRangeRequest>();
	}

	public static QueryExpectedAccessRequest QueryExpectedAccess(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<QueryExpectedAccessRequest>();
	}

	public static QueryDiagnosticStorageDumpRequest QueryDiagnosticStorageDumpRequest(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<QueryDiagnosticStorageDumpRequest>();
	}

	public static PutDiagnosticStorageDumpRequest PutDiagnosticStorageDumpRequest(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<PutDiagnosticStorageDumpRequest>();
	}

	public static QueryDiagnosticInfoRequest QueryDiagnosticInfoRequest(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<QueryDiagnosticInfoRequest>();
	}

	public static GetCollabVectorClockRequest GetCollabVectorClockRequest(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<GetCollabVectorClockRequest>();
	}
}

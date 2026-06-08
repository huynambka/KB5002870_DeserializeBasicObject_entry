using System.Linq;
using Cobalt.Base;

namespace Cobalt;

public static class ClientCompatabilityShim
{
	public static void ShimPreRequest(Request request, FileType fileType)
	{
		switch (request.Kind)
		{
		case RequestKind.PutChangesRequest:
			ShimPrePutChanges((PutChangesRequest)request);
			break;
		case RequestKind.AllocateExtendedGuidRangeRequest:
			ShimPreAllocateExtendedGuidRange((AllocateExtendedGuidRangeRequest)request);
			break;
		}
	}

	public static void ShimPostRequest(Request request, FileType fileType)
	{
		RequestKind kind = request.Kind;
		if (kind == RequestKind.QueryChangesRequest)
		{
			ShimPostQueryChangesRequest((QueryChangesRequest)request, fileType);
		}
	}

	private static void ShimPostQueryChangesRequest(QueryChangesRequest request, FileType fileType)
	{
		if (request.Error != null)
		{
			return;
		}
		UserAgent userAgent = null;
		if (request.RequestBatch.CoreRequestBatchOption != null && request.RequestBatch.CoreRequestBatchOption.Input != null)
		{
			userAgent = request.RequestBatch.CoreRequestBatchOption.Input.UserAgent;
		}
		if (request.WssCellRequestOption != null && request.WssCellRequestOption.Output != null && userAgent != null && fileType != null && !fileType.HasExtension(".docx") && !fileType.HasExtension(".docm") && !fileType.HasExtension(".dotx") && !fileType.HasExtension(".dotm") && !fileType.HasExtension(".doc") && !fileType.HasExtension(".dot") && !fileType.HasExtension(".odt") && !fileType.HasExtension(".pptx") && !fileType.HasExtension(".ppsx") && !fileType.HasExtension(".vsdx") && userAgent.Client == UserAgentClient.Known.MsoSync)
		{
			request.WssCellRequestOption.Output.HaveOnlyDemotionChanges = false;
		}
		if (!(userAgent != null) || (!(userAgent.Client == UserAgentClient.Known.OneNote) && !(userAgent.Client == UserAgentClient.Known.OneNoteService) && !(userAgent.Client == UserAgentClient.Known.UniversalOneNote)) || request.Input.TheFilter == null)
		{
			return;
		}
		StorageIndex storageIndex = ((request.ResponseDataElementCollection != null && !request.Output.StorageIndexId.IsNil) ? request.ResponseDataElementCollection.GetDataElement<StorageIndex>(request.Output.StorageIndexId, nullIfNotFound: true, nullIfWrongType: true) : null);
		if (storageIndex != null && storageIndex.IndexEntries.Any((IndexEntry x) => x.Edge.TargetNodeId.IsNil))
		{
			StorageIndex.Builder builder = new StorageIndex.Builder(storageIndex.Id, storageIndex.SerialNumber);
			builder.AddEntries(storageIndex.IndexEntries.Where((IndexEntry x) => !x.Edge.TargetNodeId.IsNil));
			StorageIndex dataElement = builder.FinishBuild();
			request.ResponseDataElementCollection.ReplaceDataElement(dataElement);
		}
	}

	private static void ShimPrePutChanges(PutChangesRequest request)
	{
		UserAgent userAgent = request.RequestBatch.CoreRequestBatchOption.Input.UserAgent;
		if (userAgent != null && userAgent.Client == UserAgentClient.Known.OneNote && (userAgent.ClientBuildNumber < new BuildNumber(16, 3130, 1000, 0) || ((userAgent.Platform == UserAgentPlatform.Known.iOS || userAgent.Platform == UserAgentPlatform.Known.MacOSX) && userAgent.ClientBuildNumber.Major < 16)))
		{
			Log.WriteTag(7438745u, ComponentId.CellStorage, Log.Level.Verbose, "Detected legacy OneNote client, forcing RequireStorageMappingsRooted");
			request.Input.RequireStorageMappingsRooted = true;
		}
	}

	private static void ShimPreAllocateExtendedGuidRange(AllocateExtendedGuidRangeRequest request)
	{
		UserAgent userAgent = request.RequestBatch.CoreRequestBatchOption.Input.UserAgent;
		if (userAgent != null && userAgent.Client.TheClientInfo.HasFlag(UserAgentClient.ClientInfo.MicrosoftClient) && ((!userAgent.ClientBuildNumber.IsNil && userAgent.ClientBuildNumber.Major == 15 && userAgent.ClientBuildNumber < new BuildNumber(15, 0, 4594, 1000)) || (!userAgent.ClientBuildNumber.IsNil && userAgent.ClientBuildNumber.Major == 16 && userAgent.ClientBuildNumber < new BuildNumber(16, 0, 2603, 1000))))
		{
			Log.WriteTag(7438746u, ComponentId.CellStorage, Log.Level.Verbose, "Detected client with incompatible ID compression implementation. Return nil allocation.");
			request.Output = new AllocateExtendedGuidRangeRequest.OutputType
			{
				GuidComponent = ArrayGuid.Empty,
				IntegerRange = Range.Nil
			};
			request.SetCompletedSuccessfully();
		}
	}

	public static ErrorException ShimResponseErrorException(Request request, ErrorException errorException)
	{
		if (request is PutChangesRequest && errorException.Error.ErrorValue == ErrorValue.MrtSessionAbortedRetry)
		{
			UserAgent userAgent = request.RequestBatch.CoreRequestBatchOption.Input.UserAgent;
			if (userAgent != null && (userAgent.Client == UserAgentClient.Known.Excel || userAgent.Client == UserAgentClient.Known.PowerPoint || userAgent.Client == UserAgentClient.Known.Word || userAgent.Client == UserAgentClient.Known.UniversalExcel || userAgent.Client == UserAgentClient.Known.UniversalPowerPoint || userAgent.Client == UserAgentClient.Known.UniversalWord || userAgent.Client == UserAgentClient.Known.MsoSync))
			{
				return new ErrorExceptionTag(18994051u, ErrorValue.ReferencedDataElementNotFound, errorException.Message);
			}
		}
		if (errorException.Error.ErrorValue == ErrorValue.SiteReadOnlyMode && (request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber == null || request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber.MajorVersion < 2 || request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber.MinorVersion < 2))
		{
			return new ErrorExceptionTag(25966601u, ErrorValue.FileUnauthorizedAccess, errorException.Message);
		}
		return errorException;
	}
}

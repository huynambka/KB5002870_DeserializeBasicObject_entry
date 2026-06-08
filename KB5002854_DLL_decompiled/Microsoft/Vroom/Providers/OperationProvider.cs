using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class OperationProvider : OperationProviderBase<ResourceHandle>
{
	private readonly IStringSerializer<DriveKey> driveKeySerializer;

	private readonly IStringSerializer<ItemKey, DriveKey> itemKeySerializer;

	private readonly IOwinRequest owinRequest;

	private readonly ISelma selma;

	public OperationProvider(IStringSerializer<DriveKey> driveKeySerializer, IStringSerializer<ItemKey, DriveKey> itemKeySerializer, IOwinRequest owinRequest, ISelma selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)driveKeySerializer, "driveKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)itemKeySerializer, "itemKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)owinRequest, "owinRequest");
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.driveKeySerializer = driveKeySerializer;
		this.itemKeySerializer = itemKeySerializer;
		this.owinRequest = owinRequest;
		this.selma = selma;
	}

	protected override Task CancelOperationAsync(ResourceHandle resourceHandle, string operationKey)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		string text = owinRequest.Query["c"];
		if (text != null)
		{
			MoveCopyJobId moveCopyJobId = new MoveCopyJobId();
			moveCopyJobId.JobId = operationKey;
			MoveCopyJobId moveCopyJobId2 = moveCopyJobId;
			moveCopyJobId2.ApplyContext(text);
			IMoveCopyHelper moveCopyHelper = selma.Get<IMoveCopyHelper>("AsynchronousMoveCopyHelper");
			moveCopyHelper.Cancel(resourceHandle.GetSite(), moveCopyJobId2);
			return Task.FromResult(0);
		}
		throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)1, "Requested operation cannot be cancelled")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36766532u));
	}

	protected override Task<Operation> GetOperationAsync(ResourceHandle resourceHandle, string operationKey, ODataQueryOptions oDataQueryOptions)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		ObjectExtensions.ThrowIfArgumentNull((object)operationKey, "operationKey can't be null.");
		Guid guid;
		try
		{
			guid = Guid.Parse(operationKey);
		}
		catch (FormatException ex)
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)ex, "Invalid operationKey format.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36766533u));
		}
		Operation val = new Operation();
		string text = owinRequest.Query["c"];
		if (text != null)
		{
			MoveCopyJobId moveCopyJobId = new MoveCopyJobId();
			moveCopyJobId.JobId = operationKey;
			MoveCopyJobId moveCopyJobId2 = moveCopyJobId;
			moveCopyJobId2.ApplyContext(text);
			IMoveCopyHelper moveCopyHelper = selma.Get<IMoveCopyHelper>("AsynchronousMoveCopyHelper");
			MoveCopyJobProgress progress = moveCopyHelper.GetProgress(resourceHandle.GetSite(), moveCopyJobId2);
			if (progress == null)
			{
				throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The requested operation was not found")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36766534u));
			}
			if (owinRequest.Query["lograwmessage"] == "1")
			{
				ITracer val2 = selma.Get<ITracer>();
				val2.Report("RawLogMessage = " + SPHttpUtility.Base64UrlEncode(progress.RawLog)).ID(TaggingUtilities.ReserveTag(36766535u));
			}
			val.Id = operationKey;
			val.Status = progress.Status;
			((VroomObject)val).DynamicProperties["statusDescription"] = progress.StatusDescription;
			switch (progress.Status)
			{
			case "completed":
			{
				string text2 = owinRequest.Query["v"] ?? "2.1";
				if (progress.ResourceId != Guid.Empty)
				{
					val.ResourceLocation = SPUrlUtility.CombineUrl(new string[6]
					{
						resourceHandle.GetWeb().Path.ToUri().AbsoluteUri,
						"_api/v" + text2,
						"drives",
						driveKeySerializer.Serialize(resourceHandle.DriveKey),
						"items",
						itemKeySerializer.Serialize(new ItemKey(progress.ResourceId), resourceHandle.DriveKey)
					});
				}
				else if (owinRequest.Query["tempauth"] != null)
				{
					string text3 = owinRequest.Query["trl"];
					if (text3 != null)
					{
						val.ResourceLocation = SPHttpUtility.Base64UrlDecode(text3);
					}
				}
				if (val.ResourceLocation != null && owinRequest.Headers["Authorization"] != null)
				{
					throw new SeeOtherVroomException<Operation>(new Uri(val.ResourceLocation), val);
				}
				break;
			}
			case "inProgress":
				val.PercentComplete = progress.Percentage.GetValueOrDefault();
				break;
			default:
				throw new GeneralVroomException((ErrorType)1, "Unexpected progress status");
			case "cancelled":
			case "failed":
				break;
			}
		}
		else
		{
			SPDocumentLibraryRestoreJobStatus sPDocumentLibraryRestoreStatus = SPDocumentLibraryRestoreUtility.GetSPDocumentLibraryRestoreStatus(SPWrapperBase<SPList>.Unwrap(resourceHandle.GetList()), guid);
			val.PercentComplete = sPDocumentLibraryRestoreStatus.Percentage;
			val.Status = ((object)sPDocumentLibraryRestoreStatus.Status).ToString();
		}
		return Task.FromResult<Operation>(val);
	}

	protected override Task<IEnumerable<Operation>> GetOperationsAsync(ResourceHandle resourceHandle, ODataQueryOptions oDataQueryOptions)
	{
		List<Operation> list = new List<Operation>();
		list.AddIfNotNull(GetSPListRestoreOperation(resourceHandle));
		return Task.FromResult((IEnumerable<Operation>)list);
	}

	private Operation GetSPListRestoreOperation(ResourceHandle resourceHandle)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		Operation result = null;
		Guid sPDocumentLibraryRestoreWorkItemId = SPDocumentLibraryRestoreUtility.GetSPDocumentLibraryRestoreWorkItemId(SPWrapperBase<SPList>.Unwrap(resourceHandle.GetList()));
		if (Guid.Empty != sPDocumentLibraryRestoreWorkItemId)
		{
			Operation val = new Operation();
			val.Id = sPDocumentLibraryRestoreWorkItemId.ToString();
			val.Type = VroomSPConstants.DocumentLibraryRestoreTypeString;
			val.ResourceLocation = VroomUrlBuilder.BuildOperationUrl(resourceHandle.GetWeb(), resourceHandle.DriveKey, sPDocumentLibraryRestoreWorkItemId.ToString(), driveKeySerializer, selma.Get<IFeatureHelper>()).ToString();
			result = val;
		}
		return result;
	}
}

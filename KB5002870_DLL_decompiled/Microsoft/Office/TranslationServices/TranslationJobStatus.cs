using System;
using System.Collections.ObjectModel;
using Microsoft.Office.ConversionServices.Conversions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "A41FFF40-2FF3-44E6-9436-B3E3BA60E174", SampleUrl = "{apiroot}/TranslationJobStatus({jobId})")]
public class TranslationJobStatus : ConversionJobStatus
{
	[ClientCallable]
	public new int Count => base.Count;

	[ClientCallable]
	public new int NotStarted => base.NotStarted;

	[ClientCallable]
	public new int InProgress => base.InProgress;

	[ClientCallable]
	public new int Succeeded => base.Succeeded;

	[ClientCallable]
	public new int Canceled => base.Canceled;

	[ClientCallable]
	public new int Failed => base.Failed;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new string Name => base.Name;

	public TranslationJobStatus(SPServiceContext context, Guid jobId)
		: base(TranslationJob.GetProxy(context), jobId, TranslationJob.GetSubscriptionId(context))
	{
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal TranslationJobStatus(Guid jobId)
		: this(SPServiceContext.Current, jobId)
	{
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new ReadOnlyCollection<TranslationItemInfo> GetItems(ItemTypes types)
	{
		return base.GetItems(types);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public ReadOnlyCollection<TranslationItemInfo> GetAllItems()
	{
		return base.GetItems(ItemTypes.Succeeded | ItemTypes.InProgress | ItemTypes.NotStarted | ItemTypes.Failed | ItemTypes.Canceled);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new void Refresh()
	{
		base.Refresh();
	}

	public static ReadOnlyCollection<TranslationJobInfo> GetAllActiveJobs(SPServiceContext context)
	{
		return GetAllActiveJobs(context, TranslationJobUserScope.CurrentUser);
	}

	public static ReadOnlyCollection<TranslationJobInfo> GetAllActiveJobs(SPServiceContext context, TranslationJobUserScope userScope)
	{
		TranslationJobInfo[] jobs = ConversionJobStatus.GetJobs(TranslationJob.GetProxy(context), userScope == TranslationJobUserScope.AllUsers, TranslationJob.GetSubscriptionId(context), activeOnly: true, submittedOnly: true);
		return new ReadOnlyCollection<TranslationJobInfo>(jobs);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static ReadOnlyCollection<TranslationJobInfo> GetAllActiveJobs()
	{
		return GetAllActiveJobs(SPServiceContext.Current, TranslationJobUserScope.CurrentUser);
	}

	public static ReadOnlyCollection<TranslationJobInfo> GetAllJobs(SPServiceContext context)
	{
		return GetAllJobs(context, TranslationJobUserScope.CurrentUser);
	}

	public static ReadOnlyCollection<TranslationJobInfo> GetAllJobs(SPServiceContext context, TranslationJobUserScope userScope)
	{
		TranslationJobInfo[] jobs = ConversionJobStatus.GetJobs(TranslationJob.GetProxy(context), userScope == TranslationJobUserScope.AllUsers, TranslationJob.GetSubscriptionId(context), activeOnly: false, submittedOnly: true);
		return new ReadOnlyCollection<TranslationJobInfo>(jobs);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static ReadOnlyCollection<TranslationJobInfo> GetAllJobs()
	{
		return GetAllJobs(SPServiceContext.Current, TranslationJobUserScope.CurrentUser);
	}
}

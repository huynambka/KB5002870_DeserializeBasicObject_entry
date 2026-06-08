using System;
using System.Collections.ObjectModel;
using Microsoft.Office.ConversionServices.Conversions;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Word.Server.Conversions;

public class ConversionJobStatus : Microsoft.Office.ConversionServices.Conversions.ConversionJobStatus
{
	public new int Count => base.Count;

	public new int NotStarted => base.NotStarted;

	public new int InProgress => base.InProgress;

	public new int Succeeded => base.Succeeded;

	public new int Canceled => base.Canceled;

	public new int Failed => base.Failed;

	public new string Name => base.Name;

	public ConversionJobStatus(WordServiceApplicationProxy serviceApplicationProxy, Guid jobId, Guid? subscriptionId)
		: base(serviceApplicationProxy, jobId, subscriptionId)
	{
	}

	public ConversionJobStatus(string name, Guid jobId, Guid? subscriptionId)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(name, throwIfNotFound: true), jobId, subscriptionId)
	{
	}

	public ConversionJobStatus(Guid id, Guid jobId, Guid? subscriptionId)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(id, throwIfNotFound: true), jobId, subscriptionId)
	{
	}

	public new ReadOnlyCollection<ConversionItemInfo> GetItems(ItemTypes types)
	{
		return base.GetItems(types);
	}

	public new void Refresh()
	{
		base.Refresh();
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllActiveJobs(WordServiceApplicationProxy serviceApplicationProxy, Guid? subscriptionId)
	{
		return GetAllActiveJobs(serviceApplicationProxy, null, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllActiveJobs(WordServiceApplicationProxy serviceApplicationProxy, SPUserToken user, Guid? subscriptionId)
	{
		if ((SPPersistedObject)(object)serviceApplicationProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		ConversionJobInfo[] jobs = Microsoft.Office.ConversionServices.Conversions.ConversionJobStatus.GetJobs(serviceApplicationProxy, user, subscriptionId, activeOnly: true, submittedOnly: true);
		return new ReadOnlyCollection<ConversionJobInfo>(jobs);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllActiveJobs(string name, Guid? subscriptionId)
	{
		return GetAllActiveJobs(name, null, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllActiveJobs(string name, SPUserToken user, Guid? subscriptionId)
	{
		WordServiceApplicationProxy serviceApplicationProxy = WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(name, throwIfNotFound: true);
		return GetAllActiveJobs(serviceApplicationProxy, user, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllActiveJobs(Guid id, Guid? subscriptionId)
	{
		return GetAllActiveJobs(id, null, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllActiveJobs(Guid id, SPUserToken user, Guid? subscriptionId)
	{
		WordServiceApplicationProxy serviceApplicationProxy = WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(id, throwIfNotFound: true);
		return GetAllActiveJobs(serviceApplicationProxy, user, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllJobs(WordServiceApplicationProxy serviceApplicationProxy, Guid? subscriptionId)
	{
		return GetAllJobs(serviceApplicationProxy, null, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllJobs(WordServiceApplicationProxy serviceApplicationProxy, SPUserToken user, Guid? subscriptionId)
	{
		if ((SPPersistedObject)(object)serviceApplicationProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		ConversionJobInfo[] jobs = Microsoft.Office.ConversionServices.Conversions.ConversionJobStatus.GetJobs(serviceApplicationProxy, user, subscriptionId, activeOnly: false, submittedOnly: true);
		return new ReadOnlyCollection<ConversionJobInfo>(jobs);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllJobs(string name, Guid? subscriptionId)
	{
		return GetAllJobs(name, null, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllJobs(string name, SPUserToken user, Guid? subscriptionId)
	{
		WordServiceApplicationProxy serviceApplicationProxy = WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(name, throwIfNotFound: true);
		return GetAllJobs(serviceApplicationProxy, user, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllJobs(Guid id, Guid? subscriptionId)
	{
		return GetAllJobs(id, null, subscriptionId);
	}

	public static ReadOnlyCollection<ConversionJobInfo> GetAllJobs(Guid id, SPUserToken user, Guid? subscriptionId)
	{
		WordServiceApplicationProxy serviceApplicationProxy = WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(id, throwIfNotFound: true);
		return GetAllJobs(serviceApplicationProxy, user, subscriptionId);
	}
}

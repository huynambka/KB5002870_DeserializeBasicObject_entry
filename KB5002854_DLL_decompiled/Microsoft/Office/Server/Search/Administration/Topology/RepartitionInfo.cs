using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("DABA3581-5CFA-4FCE-B464-00CC8EF40E07")]
internal class RepartitionInfo : SPPersistedObject, IRepartitionInfo
{
	private const string ObjectName = "RepartitionInfo";

	[Persisted]
	private bool _cancelingRepartitioning;

	[Persisted]
	private bool _ongoingRepartitioning;

	public bool IsRepartitioningCanceling => _cancelingRepartitioning;

	public bool IsRepartitioningOngoing => _ongoingRepartitioning;

	public RepartitionInfo()
	{
	}

	private RepartitionInfo(SPPersistedObject parent)
		: base("RepartitionInfo", parent)
	{
		_cancelingRepartitioning = false;
		_ongoingRepartitioning = false;
	}

	public static RepartitionInfo GetInstance(SearchServiceApplication searchServiceApplication)
	{
		SPPersistedObject parent = (SPPersistedObject)(object)searchServiceApplication;
		RepartitionInfo repartitionInfo = null;
		SearchServiceApplication.CreateOrFetchIgnoreSPDuplicateObjectException(string.Format("Creating or fetching {0} object from configDb", "RepartitionInfo"), delegate
		{
			repartitionInfo = parent.GetChild<RepartitionInfo>("RepartitionInfo");
			if ((SPPersistedObject)(object)repartitionInfo == (SPPersistedObject)null)
			{
				repartitionInfo = new RepartitionInfo(parent);
				((SPPersistedObject)repartitionInfo).Update();
			}
			else
			{
				repartitionInfo = ((SPPersistedObject)repartitionInfo).Clone() as RepartitionInfo;
			}
		}, null, 4);
		return repartitionInfo;
	}

	public void SetCancelingRepartitioning()
	{
		_cancelingRepartitioning = true;
		((SPPersistedObject)this).Update();
	}

	public void ResetCancelingRepartitioning()
	{
		_cancelingRepartitioning = false;
		((SPPersistedObject)this).Update();
	}

	public void SetOngoingRepartitioning()
	{
		_ongoingRepartitioning = true;
		((SPPersistedObject)this).Update();
	}

	public void ResetOngoingRepartitioning()
	{
		_ongoingRepartitioning = false;
		((SPPersistedObject)this).Update();
	}
}

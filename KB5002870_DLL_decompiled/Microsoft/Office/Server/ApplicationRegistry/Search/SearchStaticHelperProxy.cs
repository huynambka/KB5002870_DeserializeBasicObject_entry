using System;
using System.Runtime.Remoting.Lifetime;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
internal sealed class SearchStaticHelperProxy : MarshalByRefObject
{
	internal SearchStaticHelperProxy()
	{
	}

	public override object InitializeLifetimeService()
	{
		ILease lease = (ILease)base.InitializeLifetimeService();
		if (lease.CurrentState == LeaseState.Initial)
		{
			lease.InitialLeaseTime = TimeSpan.Zero;
		}
		return lease;
	}

	internal void SetBdcSspContext(string searchAppId)
	{
		SearchStaticHelper.SetBdcSspContext(searchAppId);
	}

	internal string NormalizeBdcUri(string unnormalizedUrl)
	{
		return SearchStaticHelper.NormalizeBdcUri(unnormalizedUrl);
	}

	internal uint[] GetSystemInstanceIds()
	{
		return SearchStaticHelper.GetSystemInstanceIds();
	}

	internal uint[] GetEntityIds(uint systemInstanceId)
	{
		return SearchStaticHelper.GetEntityIds(systemInstanceId);
	}

	internal EntityInstanceEnumeratorHandle GetEntityInstanceIds(uint entityId, uint systemInstanceId)
	{
		return SearchStaticHelper.GetEntityInstanceIds(entityId, systemInstanceId);
	}

	internal bool AdvanceEntityInstanceEnumerator(EntityInstanceEnumeratorHandle handle)
	{
		return SearchStaticHelper.AdvanceEntityInstanceEnumerator(handle);
	}

	internal IdPacket GetCurrentIdPacketFromEntityInstanceEnumerator(EntityInstanceEnumeratorHandle handle)
	{
		return SearchStaticHelper.GetCurrentIdPacketFromEntityInstanceEnumerator(handle);
	}

	internal void CloseEntityInstanceEnumerator(EntityInstanceEnumeratorHandle handle)
	{
		SearchStaticHelper.CloseEntityInstanceEnumerator(handle);
	}

	internal object[] GetEntityInstance(string serializedEntityInstanceId, uint entityId, uint systemInstanceId)
	{
		return SearchStaticHelper.GetEntityInstance(serializedEntityInstanceId, entityId, systemInstanceId);
	}

	internal string[] GetEntitySecurity(uint entityId)
	{
		return SearchStaticHelper.GetEntitySecurity(entityId);
	}
}

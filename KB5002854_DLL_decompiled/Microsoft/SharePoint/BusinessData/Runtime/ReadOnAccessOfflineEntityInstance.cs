using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Offlining;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class ReadOnAccessOfflineEntityInstance : ReadOnAccessEntityInstance, IOfflineEntityInstance, IEntityInstance, IInstance, IFieldValueDictionary
{
	private IOfflineEntityInstance internalInstance;

	public bool IsAuthoritative
	{
		get
		{
			EnsureData();
			return internalInstance.IsAuthoritative;
		}
	}

	public SynchronizationStatus SynchronizationStatus
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			EnsureData();
			return internalInstance.SynchronizationStatus;
		}
	}

	public bool HasAssociationErrors
	{
		get
		{
			EnsureData();
			return internalInstance.HasAssociationErrors;
		}
	}

	public ReadOnAccessOfflineEntityInstance(IEntity entity, Identity identity, string specificFinderName, ILobSystemInstance lsi, OperationMode mode)
		: base(entity, identity, specificFinderName, lsi, mode)
	{
	}

	protected override void EnsureData()
	{
		base.EnsureData();
		IEntityInstance val = base.InternalInstance;
		internalInstance = (IOfflineEntityInstance)(object)((val is IOfflineEntityInstance) ? val : null);
	}

	public IEntityInstance GetAuthoritativeData()
	{
		if (internalInstance == null)
		{
			return (IEntityInstance)(object)EntityRuntime.Instance.OfflineController.ReadAuthoritative(base.ViewDefinition, GetIdentity(), base.LobSystemInstance);
		}
		return internalInstance.GetAuthoritativeData();
	}

	public IEntityInstance GetAuthoritativeData(out IAuthoritativeDataInformation authoritativeDataInformation)
	{
		EnsureData();
		return internalInstance.GetAuthoritativeData(ref authoritativeDataInformation);
	}

	public void RequestRefresh()
	{
		EnsureData();
		internalInstance.RequestRefresh();
	}

	public void MakeObsolete()
	{
		EnsureData();
		internalInstance.MakeObsolete();
	}

	public IOperation GetFailedOperation()
	{
		EnsureData();
		return internalInstance.GetFailedOperation();
	}

	public IOperation GetLastOperation()
	{
		EnsureData();
		return internalInstance.GetLastOperation();
	}

	public IOperationCollection GetAssociationOperations()
	{
		EnsureData();
		return internalInstance.GetAssociationOperations();
	}

	public IOperationCollection GetFailedAssociationOperations()
	{
		EnsureData();
		return internalInstance.GetFailedAssociationOperations();
	}

	public void CancelAllInstanceOperations()
	{
		EnsureData();
		internalInstance.CancelAllInstanceOperations();
	}

	public void GetConflictData(out ConflictData[] conflictData)
	{
		EnsureData();
		internalInstance.GetConflictData(ref conflictData);
	}

	public void ReplaceChanges()
	{
		EnsureData();
		internalInstance.ReplaceChanges();
	}
}

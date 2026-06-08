using System;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class EntityInstanceAsChangeLinkEnumerator : EntityInstanceEnumerator<IItemChangeInfo>
{
	private IEntity entity;

	private IEntityInstance parentEntityInstance;

	private INamingContainer namingContainer;

	private bool deletes;

	private IMethodInstance methodInstance;

	private ILobSystemInstance lobSystemInstance;

	private Executor executor;

	internal EntityInstanceAsChangeLinkEnumerator(IEntity entity, INamingContainer namingContainer, ILobSystemInstance lobSystemInstance, bool deletes)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Util.EnsureNotNull("entity", entity);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.namingContainer = namingContainer;
		this.lobSystemInstance = lobSystemInstance;
		this.entity = entity;
		this.deletes = deletes;
		MethodInstanceType methodInstanceType = (MethodInstanceType)11;
		if (deletes)
		{
			methodInstanceType = (MethodInstanceType)12;
		}
		methodInstance = Util.GetStereoType(this.entity, methodInstanceType, throwIfNotFound: true);
		executor = EnumerateFromEntity;
	}

	internal EntityInstanceAsChangeLinkEnumerator(IAssociation association, IEntityInstance parentEntityInstance, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("association", association);
		Util.EnsureNotNull("parentEntityInstance", parentEntityInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.namingContainer = namingContainer;
		this.parentEntityInstance = parentEntityInstance;
		methodInstance = (IMethodInstance)(object)association;
		this.lobSystemInstance = lobSystemInstance;
		entity = association.GetDestination();
		executor = EnumerateFromEntityInstance;
	}

	~EntityInstanceAsChangeLinkEnumerator()
	{
		Dispose(disposing: false);
	}

	protected override IFilterCollection GetFilters()
	{
		return methodInstance.GetFilters();
	}

	protected override IEntityInstanceEnumerator Execute(IFilterCollection filters)
	{
		return executor(filters);
	}

	protected override IItemChangeInfo MorphEntityInstance(IEntityInstance entityInstance)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		INamedPropertyDictionary properties = ((IMetadataObject)methodInstance).GetProperties();
		bool flag = ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("UseClientCachingForSearch");
		bool flag2 = ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("WindowsSecurityDescriptorField");
		MethodInstanceType methodInstanceType = methodInstance.MethodInstanceType;
		switch (methodInstanceType - 11)
		{
		case 0:
		case 1:
		{
			bool isDeleted = (int)methodInstance.MethodInstanceType == 12;
			if (flag && !flag2)
			{
				return new CacheableEntityInstanceChangeLink(entityInstance, methodInstance, namingContainer, isDeleted);
			}
			return new EntityInstanceChangeLink(entityInstance, methodInstance, namingContainer, isDeleted);
		}
		case 2:
			if (flag && !flag2)
			{
				return new CacheableEntityInstanceChangeLink(entityInstance, methodInstance, namingContainer);
			}
			return new EntityInstanceChangeLink(entityInstance, methodInstance, namingContainer);
		default:
			return null;
		}
	}

	private IEntityInstanceEnumerator EnumerateFromEntity(IFilterCollection filters)
	{
		if (deletes)
		{
			return entity.EnumerateDeletedIdentities(new DateTime(1900, 1, 1), filters, lobSystemInstance);
		}
		return entity.EnumerateChangedIdentities(new DateTime(1900, 1, 1), filters, lobSystemInstance);
	}

	private IEntityInstanceEnumerator EnumerateFromEntityInstance(IFilterCollection filters)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return parentEntityInstance.GetAssociatedInstances((IAssociation)methodInstance, filters);
	}
}

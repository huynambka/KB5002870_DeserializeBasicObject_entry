using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class EntityInstanceAsLinkEnumerator : EntityInstanceEnumerator<IItemInfo>
{
	private INamingContainer namingContainer;

	private IEntityInstance parentEntityInstance;

	private IMethodInstance methodInstance;

	private ILobSystemInstance lobSystemInstance;

	private IEntity entity;

	private Executor executor;

	internal EntityInstanceAsLinkEnumerator(IAssociation association, IEntityInstance parentEntityInstance, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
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
		executor = ExecuteAssociated;
	}

	internal EntityInstanceAsLinkEnumerator(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("methodInstance", methodInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.namingContainer = namingContainer;
		this.methodInstance = methodInstance;
		this.lobSystemInstance = lobSystemInstance;
		ref IEntity reference = ref entity;
		IDataClass dataClass = this.methodInstance.GetMethod().GetDataClass();
		reference = (IEntity)(object)((dataClass is IEntity) ? dataClass : null);
		executor = ExecuteFiltered;
	}

	internal EntityInstanceAsLinkEnumerator(IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("entity", entity);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.namingContainer = namingContainer;
		this.lobSystemInstance = lobSystemInstance;
		this.entity = entity;
		methodInstance = Util.GetStereoType(entity, (MethodInstanceType)5, throwIfNotFound: true);
		executor = ExecuteIdEnumerator;
	}

	~EntityInstanceAsLinkEnumerator()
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

	protected override IItemInfo MorphEntityInstance(IEntityInstance entityInstance)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		INamedPropertyDictionary properties = ((IMetadataObject)methodInstance).GetProperties();
		bool flag = ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("UseClientCachingForSearch");
		bool flag2 = ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("WindowsSecurityDescriptorField");
		MethodInstanceType methodInstanceType = methodInstance.MethodInstanceType;
		if ((int)methodInstanceType != 1)
		{
			if ((int)methodInstanceType != 5)
			{
				if ((int)methodInstanceType == 13)
				{
					if (flag && !flag2)
					{
						return new CacheableEntityInstanceLink(entityInstance, methodInstance, namingContainer, parentEntityInstance);
					}
					return new EntityInstanceLink(entityInstance, methodInstance, namingContainer, parentEntityInstance);
				}
				return null;
			}
			bool useChangeLog = Util.HasChangeLog(entity);
			if (flag && !flag2)
			{
				return new CacheableEntityInstanceLink(entityInstance, methodInstance, namingContainer, parentEntityInstance, useChangeLog);
			}
			return new EntityInstanceLink(entityInstance, methodInstance, namingContainer, parentEntityInstance, useChangeLog);
		}
		if (flag && !flag2)
		{
			return new CacheableEntityInstanceLink(entityInstance, methodInstance, namingContainer, parentEntityInstance, useChangeLog: false);
		}
		return new EntityInstanceLink(entityInstance, methodInstance, namingContainer, parentEntityInstance, useChangeLog: false);
	}

	private IEntityInstanceEnumerator ExecuteFiltered(IFilterCollection filters)
	{
		return entity.FindFiltered(filters, ((IMetadataStruct)methodInstance).Name, lobSystemInstance);
	}

	private IEntityInstanceEnumerator ExecuteIdEnumerator(IFilterCollection filters)
	{
		return entity.EnumerateIdentities(filters, lobSystemInstance);
	}

	private IEntityInstanceEnumerator ExecuteAssociated(IFilterCollection filters)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return parentEntityInstance.GetAssociatedInstances((IAssociation)methodInstance, filters);
	}
}

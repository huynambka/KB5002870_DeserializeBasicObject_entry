using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class EntityInstanceChangeLink : IItemChangeInfo, IInfo
{
	protected IEntityInstance entityInstance;

	protected INamingContainer namingContainer;

	protected IMethodInstance methodInstance;

	private Uri accessUri;

	private Uri displayUri;

	private string itemId;

	private string parentId;

	private ChangeTypes changeType;

	private ChangeScopes changeScope;

	public string ParentId => parentId;

	public ChangeTypes Change
	{
		get
		{
			return changeType;
		}
		set
		{
			changeType = value;
		}
	}

	public ChangeScopes Scope
	{
		get
		{
			return changeScope;
		}
		set
		{
			changeScope = value;
		}
	}

	public Uri AccessUri => accessUri;

	public Uri DisplayUri => displayUri;

	public string ItemId => itemId;

	internal EntityInstanceChangeLink(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer, bool isDeleted)
	{
		Util.EnsureNotNull("entityInstance", entityInstance);
		Util.EnsureNotNull("methodInstance", methodInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.entityInstance = entityInstance;
		this.methodInstance = methodInstance;
		this.namingContainer = namingContainer;
		changeType = (isDeleted ? ChangeTypes.Delete : ChangeTypes.Add);
		changeScope = ChangeScopes.Shallow;
		accessUri = this.namingContainer.GetAccessUri(this.entityInstance);
		displayUri = this.namingContainer.GetDisplayUri(this.entityInstance, string.Empty);
		parentId = this.namingContainer.GetAccessUri(this.entityInstance.Entity, this.entityInstance.LobSystemInstance).ToString();
		itemId = Util.GetIdentityAsString(entityInstance);
	}

	internal EntityInstanceChangeLink(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("entityInstance", entityInstance);
		Util.EnsureNotNull("methodInstance", methodInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.entityInstance = entityInstance;
		this.methodInstance = methodInstance;
		this.namingContainer = namingContainer;
		accessUri = this.namingContainer.GetAccessUri(this.entityInstance);
		displayUri = this.namingContainer.GetDisplayUri(this.entityInstance, string.Empty);
		itemId = Util.GetIdentityAsString(entityInstance);
		parentId = null;
		string stringProperty = Util.GetStringProperty("ParentId", (IMetadataObject)(object)methodInstance);
		if (!string.IsNullOrEmpty(stringProperty))
		{
			parentId = Util.GetStringField(stringProperty, entityInstance, methodInstance);
		}
		changeType = ChangeTypes.Modify;
		string stringProperty2 = Util.GetStringProperty("ChangeTypeField", (IMetadataObject)(object)methodInstance);
		if (!string.IsNullOrEmpty(stringProperty2))
		{
			changeType = (ChangeTypes)Util.GetPrimitiveField<int>(stringProperty2, entityInstance, methodInstance);
		}
		changeScope = ChangeScopes.Deep;
		string stringProperty3 = Util.GetStringProperty("ChangeScopeField", (IMetadataObject)(object)methodInstance);
		if (!string.IsNullOrEmpty(stringProperty3))
		{
			changeScope = (ChangeScopes)Util.GetPrimitiveField<int>(stringProperty3, entityInstance, methodInstance);
		}
	}

	internal EntityInstanceChangeLink(Uri accessUri, Uri displayUri, string itemId, string parentId, ChangeTypes changeType, ChangeScopes changeScope)
	{
		this.accessUri = accessUri;
		this.displayUri = displayUri;
		this.itemId = itemId;
		this.parentId = parentId;
		this.changeType = changeType;
		this.changeScope = changeScope;
	}
}

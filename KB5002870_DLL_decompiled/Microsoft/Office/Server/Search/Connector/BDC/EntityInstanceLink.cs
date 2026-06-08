using System;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class EntityInstanceLink : IItemInfo, IInfo
{
	protected IEntityInstance entityInstance;

	protected IEntityInstance parentEntityInstance;

	protected INamingContainer namingContainer;

	protected IMethodInstance methodInstance;

	protected EntityInstanceContent content;

	private string itemId;

	private bool useChangeLog;

	private bool inheritSecurity;

	private bool isContainer;

	public string Description => string.Empty;

	public DateTime? LastModifiedTime => content.LastModifiedTime;

	public bool InheritSecurity => inheritSecurity;

	public bool UseChangeLog => useChangeLog;

	public bool IsContainer => isContainer;

	public Uri AccessUri
	{
		get
		{
			if (parentEntityInstance == null)
			{
				return namingContainer.GetAccessUri(entityInstance);
			}
			return namingContainer.GetAccessUri(entityInstance, parentEntityInstance);
		}
	}

	public Uri DisplayUri => content.DisplayUri;

	public string ItemId => itemId;

	internal EntityInstanceLink(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer, IEntityInstance parentEntityInstance, bool useChangeLog)
	{
		Util.EnsureNotNull("entityInstance", entityInstance);
		Util.EnsureNotNull("methodInstance", methodInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.entityInstance = entityInstance;
		this.methodInstance = methodInstance;
		this.namingContainer = namingContainer;
		this.parentEntityInstance = parentEntityInstance;
		content = new EntityInstanceContent(entityInstance, methodInstance, namingContainer);
		itemId = Util.GetIdentityAsString(entityInstance);
		this.useChangeLog = useChangeLog;
		isContainer = Util.IsContainer(entityInstance.Entity);
		inheritSecurity = ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)methodInstance).GetProperties()).ContainsKey("SecurityInheritance");
	}

	internal EntityInstanceLink(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer, IEntityInstance parentEntityInstance)
	{
		Util.EnsureNotNull("entityInstance", entityInstance);
		Util.EnsureNotNull("methodInstance", methodInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.entityInstance = entityInstance;
		this.methodInstance = methodInstance;
		this.namingContainer = namingContainer;
		this.parentEntityInstance = parentEntityInstance;
		content = new EntityInstanceContent(entityInstance, methodInstance, namingContainer);
		itemId = Util.GetIdentityAsString(entityInstance);
		useChangeLog = content.ChangeLogCrawlRole != ChangeLogCrawlRole.None;
		isContainer = Util.IsContainer(entityInstance.Entity);
		inheritSecurity = ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)methodInstance).GetProperties()).ContainsKey("SecurityInheritance");
	}
}

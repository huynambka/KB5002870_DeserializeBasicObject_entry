using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.WebPartPages;

[ClientCallableType(Name = "WebPartDefinitionCollection", ServerTypeId = "{01c986b2-57a6-49fb-b8f1-df159f5b2349}", CollectionChildItemType = typeof(SPWebPartDefinition), SampleUrl = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})/WebParts")]
internal class SPWebPartDefinitionCollection : IEnumerable<SPWebPartDefinition>, IEnumerable
{
	private SPLimitedWebPartCollection m_webParts;

	public int Count => m_webParts.Count;

	public SPWebPartDefinition this[Guid id]
	{
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = m_webParts[id];
			return new SPWebPartDefinition(id, webPart, m_webParts.LimitedWebPartManager);
		}
	}

	public SPWebPartDefinition this[string controlId]
	{
		[ClientCallableExceptionConstraint(FixedId = "System.ArgumentOutOfRangeException$0", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "There is no WebPartDefinition object in the collection with a ControlId property equal to the controlId parameter.")]
		[ClientCallableMethod(Name = "GetByControlId", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = m_webParts[controlId];
			if (webPart == null)
			{
				throw new ArgumentOutOfRangeException("controlId");
			}
			Guid storageKey = WSSProps.GetStorageKey(webPart, m_webParts.LimitedWebPartManager.WebPartManager.AttachedProperties);
			return new SPWebPartDefinition(storageKey, webPart, m_webParts.LimitedWebPartManager);
		}
	}

	internal SPWebPartDefinitionCollection(SPLimitedWebPartCollection webParts)
	{
		m_webParts = webParts;
	}

	public IEnumerator<SPWebPartDefinition> GetEnumerator()
	{
		for (int i = 0; i < m_webParts.Count; i++)
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = m_webParts[i];
			Guid id = m_webParts.LimitedWebPartManager.GetStorageKey(webPart);
			yield return new SPWebPartDefinition(id, webPart, m_webParts.LimitedWebPartManager);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}

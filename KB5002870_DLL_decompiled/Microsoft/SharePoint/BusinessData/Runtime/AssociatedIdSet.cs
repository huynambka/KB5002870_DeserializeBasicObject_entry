using System;
using System.Collections.Specialized;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class AssociatedIdSet : MarshalByRefObject, IAssociatedIdSet
{
	private Identity destinationId;

	private HybridDictionary sourceIds;

	internal AssociatedIdSet(int numberOfSources)
	{
		sourceIds = new HybridDictionary(numberOfSources);
	}

	public Identity GetSourceIdentity(IEntity source)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		return (Identity)sourceIds[((IMetadataStruct)source).Id];
	}

	public Identity GetDestinationIdentity()
	{
		return destinationId;
	}

	internal void SetDestinationIdentity(Identity id)
	{
		destinationId = id;
	}

	internal void SetSourceIdentity(IEntity source, Identity id)
	{
		sourceIds.Add(((IMetadataStruct)source).Id, id);
	}
}

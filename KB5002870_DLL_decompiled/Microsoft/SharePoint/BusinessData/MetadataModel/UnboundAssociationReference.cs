using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class UnboundAssociationReference : MarshalByRefObject, IAssociationReference
{
	private string associationName;

	private UnboundEntityReference entityReference;

	public IEntityReference Entity => (IEntityReference)(object)entityReference;

	public string Name => associationName;

	public UnboundAssociationReference(string associationName, UnboundEntityReference entityReference)
	{
		if (associationName == null)
		{
			throw new ArgumentNullException("associationName");
		}
		if (entityReference == null)
		{
			throw new ArgumentNullException("entityReference");
		}
		this.associationName = associationName;
		this.entityReference = entityReference;
	}

	public virtual IAssociation Bind(IMetadataCatalog metadataCatalog)
	{
		IEntity e = entityReference.Bind(metadataCatalog);
		return FindAssociationOnEntity(e);
	}

	private IAssociation FindAssociationOnEntity(IEntity e)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, IMethodInstance> item in (IEnumerable<KeyValuePair<string, IMethodInstance>>)((IDataClass)e).GetMethodInstances())
		{
			if (((IMetadataStruct)item.Value).Name.Equals(associationName))
			{
				IMethodInstance value = item.Value;
				IAssociation val = (IAssociation)(object)((value is IAssociation) ? value : null);
				if (val != null)
				{
					return val;
				}
				throw new MetadataObjectNotFoundException(typeof(IAssociation), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { associationName }), ExceptionHelper.Instance);
			}
		}
		throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_AssociationBind"), new object[3]
		{
			associationName,
			((IMetadataStruct)e).Name,
			((IDataClass)e).Namespace
		}), typeof(IAssociation), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { associationName }), ExceptionHelper.Instance);
	}

	public bool TryBind(IMetadataCatalog metadataCatalog, out IAssociation association)
	{
		if (!entityReference.TryBind(metadataCatalog, out var entity))
		{
			association = null;
			return false;
		}
		association = FindAssociationOnEntity(entity);
		return association.IsBound;
	}
}

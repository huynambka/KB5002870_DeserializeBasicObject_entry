using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Offlining;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class AssociationInfo
{
	private IAssociation association;

	private IAssociationGroup associationGroup;

	private string columnName;

	internal IAssociationGroup AssociationGroup => associationGroup;

	internal IAssociation Association => association;

	internal string StorageName
	{
		get
		{
			if (columnName == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				IEntityReference destinationReference = GetDestinationReference();
				stringBuilder.Append(destinationReference.Namespace.Length);
				stringBuilder.Append(':');
				stringBuilder.Append(destinationReference.Namespace);
				stringBuilder.Append(destinationReference.Name.Length);
				stringBuilder.Append(':');
				stringBuilder.Append(destinationReference.Name);
				if (associationGroup != null)
				{
					stringBuilder.Append('G');
					stringBuilder.Append(((IMetadataStruct)associationGroup).Name.Length);
					stringBuilder.Append(':');
					stringBuilder.Append(((IMetadataStruct)associationGroup).Name);
				}
				else
				{
					stringBuilder.Append('A');
					stringBuilder.Append(((IMetadataStruct)association).Name.Length);
					stringBuilder.Append(':');
					stringBuilder.Append(((IMetadataStruct)association).Name);
				}
				columnName = stringBuilder.ToString();
			}
			return columnName;
		}
	}

	public AssociationInfo(IAssociation association)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		this.association = association;
		associationGroup = association.AssociationGroup;
	}

	internal AssociationInfo(string storageName, IMetadataCatalog catalog)
	{
		ParseStorageName(storageName, out var entityNamespace, out var entityName, out var metadataObjectName, out var isGroup);
		IEntity entity = catalog.GetEntity(entityNamespace, entityName);
		if (isGroup)
		{
			associationGroup = ((IReadOnlyDictionary<string, IAssociationGroup>)(object)entity.GetAssociationGroups())[metadataObjectName];
			return;
		}
		association = ((IReadOnlyDictionary<string, IAssociation>)(object)entity.GetDestinationAssociations())[metadataObjectName];
		associationGroup = association.AssociationGroup;
	}

	internal static void ParseStorageName(string storageName, out string entityNamespace, out string entityName, out string metadataObjectName, out bool isGroup)
	{
		int num = 0;
		int num2 = storageName.IndexOf(':', num);
		int num3 = int.Parse(storageName.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		entityNamespace = storageName.Substring(num2 + 1, num3);
		num = num2 + 1 + num3;
		num2 = storageName.IndexOf(':', num);
		num3 = int.Parse(storageName.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		entityName = storageName.Substring(num2 + 1, num3);
		num = num2 + 1 + num3;
		char c = storageName[num];
		isGroup = c == 'G';
		num++;
		num2 = storageName.IndexOf(':', num);
		num3 = int.Parse(storageName.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		metadataObjectName = storageName.Substring(num2 + 1, num3);
	}

	internal INamespacedEntityDictionaryDictionary GetSources()
	{
		if (associationGroup != null)
		{
			return associationGroup.GetSources();
		}
		return association.GetSources();
	}

	internal IEntity GetDestination()
	{
		if (associationGroup != null)
		{
			return associationGroup.GetDestination();
		}
		return association.GetDestination();
	}

	internal IEntityReference GetDestinationReference()
	{
		if (associationGroup != null)
		{
			return associationGroup.DestinationReference;
		}
		return association.DestinationReference;
	}

	public override int GetHashCode()
	{
		return StorageName.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj is AssociationInfo associationInfo)
		{
			return IsSameAssociation(associationInfo);
		}
		return false;
	}

	public bool IsSameAssociation(IAssociation otherAssociation)
	{
		if (otherAssociation == null)
		{
			throw new ArgumentNullException("otherAssociation");
		}
		if (association == null || ((IMetadataStruct)association).Id != ((IMetadataStruct)otherAssociation).Id)
		{
			if (otherAssociation.AssociationGroup != null && associationGroup != null)
			{
				return ((IMetadataStruct)associationGroup).Id == ((IMetadataStruct)otherAssociation.AssociationGroup).Id;
			}
			return false;
		}
		return true;
	}

	public bool IsSameAssociation(IAssociationGroup otherAssociationGroup)
	{
		if (otherAssociationGroup == null)
		{
			throw new ArgumentNullException("otherAssociationGroup");
		}
		if (associationGroup != null)
		{
			return ((IMetadataStruct)associationGroup).Id == ((IMetadataStruct)otherAssociationGroup).Id;
		}
		return false;
	}

	public bool IsSameAssociation(AssociationInfo associationInfo)
	{
		if (associationInfo == null)
		{
			throw new ArgumentNullException("associationInfo");
		}
		if (associationGroup == null || associationInfo.associationGroup == null || ((IMetadataStruct)associationGroup).Id != ((IMetadataStruct)associationInfo.associationGroup).Id)
		{
			if (association != null && associationInfo.association != null)
			{
				return ((IMetadataStruct)association).Id == ((IMetadataStruct)associationInfo.association).Id;
			}
			return false;
		}
		return true;
	}
}

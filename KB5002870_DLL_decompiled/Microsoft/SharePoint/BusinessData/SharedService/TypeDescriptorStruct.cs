using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "TypeDescriptorStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TypeDescriptorStruct : MetadataObjectStruct, IParseContextTypeDescriptor, IParseContextMetadataObject
{
	[DataMember]
	private bool containsIdentifier;

	[DataMember]
	private bool containsFilterDescriptor;

	[DataMember]
	private bool containsReadOnly;

	[DataMember]
	private bool childrenContainRules;

	[DataMember]
	private string lobName;

	[DataMember]
	private string typeName;

	[DataMember]
	private TypeDescriptorFlags flags;

	[DataMember]
	private string serializedRules;

	[DataMember]
	private uint associationId;

	[DataMember]
	private uint filterDescriptorId;

	[DataMember]
	private uint parameterId;

	[DataMember]
	private uint parentTypeDescriptorId;

	[DataMember]
	private uint identifierId;

	[DataMember]
	private string associationReferenceName;

	[DataMember]
	private string associationReferenceEntityName;

	[DataMember]
	private string associationReferenceEntityNamespace;

	[DataMember]
	private string identifierReferenceName;

	[DataMember]
	private string identifierReferenceEntityName;

	[DataMember]
	private string identifierReferenceEntityNamespace;

	public bool ContainsIdentifier
	{
		get
		{
			return containsIdentifier;
		}
		set
		{
			containsIdentifier = value;
		}
	}

	public bool ContainsFilterDescriptor
	{
		get
		{
			return containsFilterDescriptor;
		}
		set
		{
			containsFilterDescriptor = value;
		}
	}

	public bool ContainsReadOnly
	{
		get
		{
			return containsReadOnly;
		}
		set
		{
			containsReadOnly = value;
		}
	}

	public string LobName
	{
		get
		{
			return lobName;
		}
		set
		{
			lobName = value;
		}
	}

	public string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			typeName = value;
		}
	}

	public TypeDescriptorFlags Flags
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return flags;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			flags = value;
		}
	}

	public uint AssociationId
	{
		get
		{
			return associationId;
		}
		set
		{
			associationId = value;
		}
	}

	public uint FilterDescriptorId
	{
		get
		{
			return filterDescriptorId;
		}
		set
		{
			filterDescriptorId = value;
		}
	}

	public uint ParameterId
	{
		get
		{
			return parameterId;
		}
		set
		{
			parameterId = value;
		}
	}

	public uint ParentTypeDescriptorId
	{
		get
		{
			return parentTypeDescriptorId;
		}
		set
		{
			parentTypeDescriptorId = value;
		}
	}

	public uint IdentifierId
	{
		get
		{
			return identifierId;
		}
		set
		{
			identifierId = value;
		}
	}

	public string AssociationReferenceName
	{
		get
		{
			return associationReferenceName;
		}
		set
		{
			associationReferenceName = value;
		}
	}

	public string AssociationReferenceEntityName
	{
		get
		{
			return associationReferenceEntityName;
		}
		set
		{
			associationReferenceEntityName = value;
		}
	}

	public string AssociationReferenceEntityNamespace
	{
		get
		{
			return associationReferenceEntityNamespace;
		}
		set
		{
			associationReferenceEntityNamespace = value;
		}
	}

	public string IdentifierReferenceName
	{
		get
		{
			return identifierReferenceName;
		}
		set
		{
			identifierReferenceName = value;
		}
	}

	public string IdentifierReferenceEntityName
	{
		get
		{
			return identifierReferenceEntityName;
		}
		set
		{
			identifierReferenceEntityName = value;
		}
	}

	public string IdentifierReferenceEntityNamespace
	{
		get
		{
			return identifierReferenceEntityNamespace;
		}
		set
		{
			identifierReferenceEntityNamespace = value;
		}
	}

	public string SerializedRules
	{
		get
		{
			return serializedRules;
		}
		set
		{
			serializedRules = value;
		}
	}

	public bool ChildrenContainRules
	{
		get
		{
			return childrenContainRules;
		}
		set
		{
			childrenContainRules = value;
		}
	}

	internal override MetadataObjectAccessor Accessor => TypeDescriptorAccessor.Value;

	internal TypeDescriptorStruct()
	{
		Flags = (TypeDescriptorFlags)0;
	}

	public TypeDescriptorStruct(TypeDescriptor typeDescriptor)
		: base(typeDescriptor)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		TypeName = typeDescriptor.TypeName;
		LobName = typeDescriptor.LobName;
		Flags = typeDescriptor.Flags;
		ContainsIdentifier = typeDescriptor.ContainsIdentifier;
		ContainsFilterDescriptor = typeDescriptor.ContainsFilterDescriptor;
		ContainsReadOnly = typeDescriptor.ContainsReadOnly;
		ParameterId = typeDescriptor.Parameter.Id;
		TypeDescriptor parentTypeDescriptor = typeDescriptor.ParentTypeDescriptor;
		if (parentTypeDescriptor != null)
		{
			ParentTypeDescriptorId = parentTypeDescriptor.Id;
		}
		else
		{
			ParentTypeDescriptorId = 0u;
		}
		FilterDescriptor filterDescriptor = typeDescriptor.FilterDescriptor;
		if (filterDescriptor != null)
		{
			FilterDescriptorId = filterDescriptor.Id;
		}
		if (typeDescriptor.IsAssociationSet)
		{
			AssociationReference associationReference = typeDescriptor.AssociationReference;
			uint num = 0u;
			string text = null;
			string text2 = null;
			string text3 = null;
			if (associationReference != null)
			{
				if (associationReference.IsResolved())
				{
					num = associationReference.GetAssociation().Id;
				}
				else
				{
					text = associationReference.Name;
					EntityReference entityReference = associationReference.EntityReference;
					text2 = entityReference.Name;
					text3 = entityReference.Namespace;
				}
			}
			AssociationId = num;
			AssociationReferenceName = text;
			AssociationReferenceEntityName = text2;
			AssociationReferenceEntityNamespace = text3;
		}
		if (typeDescriptor.IsIdentifierSet)
		{
			IdentifierReference identifierReference = typeDescriptor.IdentifierReference;
			uint num2 = 0u;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			if (identifierReference != null)
			{
				if (identifierReference.IsResolved())
				{
					num2 = identifierReference.GetIdentifier().Id;
				}
				else
				{
					text4 = identifierReference.Name;
					EntityReference entityReference2 = identifierReference.EntityReference;
					text5 = entityReference2.Name;
					text6 = entityReference2.Namespace;
				}
			}
			IdentifierId = num2;
			IdentifierReferenceName = text4;
			IdentifierReferenceEntityName = text5;
			IdentifierReferenceEntityNamespace = text6;
		}
		serializedRules = typeDescriptor.SerializedInterpretation;
	}

	public TypeDescriptorStruct(uint id, string name, bool isCached, int version, string typeName, string lobName, TypeDescriptorFlags flags, bool containsIdentifier, bool containsFilterDescriptor, bool containsReadOnly, uint parameterId, uint parentTypeDescriptorId, uint filterDescriptorId, uint identifierId, uint associationId, string associationReferenceName, string associationReferenceEntityName, string associationReferenceEntityNamespace, string identifierReferenceName, string identifierReferenceEntityName, string identifierReferenceEntityNamespace, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		TypeName = typeName;
		LobName = lobName;
		Flags = flags;
		ContainsIdentifier = containsIdentifier;
		ContainsFilterDescriptor = containsFilterDescriptor;
		ContainsReadOnly = containsReadOnly;
		ParameterId = parameterId;
		ParentTypeDescriptorId = parentTypeDescriptorId;
		FilterDescriptorId = filterDescriptorId;
		AssociationId = associationId;
		IdentifierId = identifierId;
		AssociationReferenceName = associationReferenceName;
		AssociationReferenceEntityName = associationReferenceEntityName;
		AssociationReferenceEntityNamespace = associationReferenceEntityNamespace;
		IdentifierReferenceName = identifierReferenceName;
		IdentifierReferenceEntityName = identifierReferenceEntityName;
		IdentifierReferenceEntityNamespace = identifierReferenceEntityNamespace;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.TypeDescriptor;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		parameterId = typeDescriptorStruct.parameterId;
	}
}

using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RelatedField", ServerTypeId = "{a91deb1a-2f24-4ac5-a1a6-3b1e530c307f}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/lists({listid})/GetRelatedFields()/GetByFieldId({fieldid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPRelatedField
{
	private SPRelatedFieldCollection m_RelatedFields;

	private int m_Index = -1;

	private object[,] m_arrRelatedFieldsSchema;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPList LookupList => m_RelatedFields.List;

	[ClientCallable]
	public Guid WebId => new Guid((byte[])m_arrRelatedFieldsSchema[0, (int)checked((nint)m_Index)]);

	[ClientCallable]
	public Guid ListId => new Guid((byte[])m_arrRelatedFieldsSchema[1, (int)checked((nint)m_Index)]);

	[ClientCallable]
	public Guid FieldId => new Guid((byte[])m_arrRelatedFieldsSchema[2, (int)checked((nint)m_Index)]);

	[ClientCallable]
	public SPRelationshipDeleteBehavior RelationshipDeleteBehavior => (SPRelationshipDeleteBehavior)Enum.ToObject(typeof(SPRelationshipDeleteBehavior), m_arrRelatedFieldsSchema[3, (int)checked((nint)m_Index)]);

	internal string CanonicalId => SPObjectFactory.GetRelatedFieldCanonicalId(this);

	internal SPRelatedField(SPRelatedFieldCollection fields, object[,] arrRelatedFieldsSchema, int ifld)
	{
		m_RelatedFields = fields;
		m_arrRelatedFieldsSchema = arrRelatedFieldsSchema;
		m_Index = ifld;
	}
}

using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmEnumType : EdmType, IEdmEnumType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly IEdmPrimitiveType underlyingType;

	private readonly string namespaceName;

	private readonly string name;

	private readonly bool isFlags;

	private readonly List<IEdmEnumMember> members = new List<IEdmEnumMember>();

	public override EdmTypeKind TypeKind => EdmTypeKind.Enum;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => namespaceName;

	public string Name => name;

	public IEdmPrimitiveType UnderlyingType => underlyingType;

	public virtual IEnumerable<IEdmEnumMember> Members => members;

	public bool IsFlags => isFlags;

	public EdmEnumType(string namespaceName, string name)
		: this(namespaceName, name, isFlags: false)
	{
	}

	public EdmEnumType(string namespaceName, string name, bool isFlags)
		: this(namespaceName, name, EdmPrimitiveTypeKind.Int32, isFlags)
	{
	}

	public EdmEnumType(string namespaceName, string name, EdmPrimitiveTypeKind underlyingType, bool isFlags)
		: this(namespaceName, name, EdmCoreModel.Instance.GetPrimitiveType(underlyingType), isFlags)
	{
	}

	public EdmEnumType(string namespaceName, string name, IEdmPrimitiveType underlyingType, bool isFlags)
	{
		EdmUtil.CheckArgumentNull(underlyingType, "underlyingType");
		EdmUtil.CheckArgumentNull(namespaceName, "namespaceName");
		EdmUtil.CheckArgumentNull(name, "name");
		this.underlyingType = underlyingType;
		this.name = name;
		this.namespaceName = namespaceName;
		this.isFlags = isFlags;
	}

	public void AddMember(IEdmEnumMember member)
	{
		members.Add(member);
	}

	public EdmEnumMember AddMember(string name, IEdmEnumMemberValue value)
	{
		EdmEnumMember edmEnumMember = new EdmEnumMember(this, name, value);
		AddMember(edmEnumMember);
		return edmEnumMember;
	}
}

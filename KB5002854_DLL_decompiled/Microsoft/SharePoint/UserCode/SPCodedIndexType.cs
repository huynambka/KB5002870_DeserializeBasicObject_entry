namespace Microsoft.SharePoint.UserCode;

internal enum SPCodedIndexType
{
	None,
	TypeDefOrRef,
	HasConstant,
	HasCustomAttribute,
	HasFieldMarshall,
	HasDeclSecurity,
	MemberRefParent,
	HasSemantics,
	MethodDefOrRef,
	MemberForwarded,
	Implementation,
	CustomAttributeType,
	ResolutionScope,
	TypeOrMethodDef
}

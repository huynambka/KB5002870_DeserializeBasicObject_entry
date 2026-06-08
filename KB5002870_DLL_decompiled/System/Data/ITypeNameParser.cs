namespace System.Data;

public interface ITypeNameParser
{
	ParsedType ParseTypeName(string typeName);
}

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class ParserEntityReference
{
	public string Name;

	public string Namespace;

	public static ParserEntityReference Create(string @namespace, string name, ParameterStruct parameterStruct, DbSessionWrapper dbSessionWrapper)
	{
		ParserEntityReference parserEntityReference = new ParserEntityReference();
		if (name != null && @namespace != null)
		{
			parserEntityReference.Namespace = @namespace;
			parserEntityReference.Name = name;
		}
		else
		{
			MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(parameterStruct.MethodId, parameterStruct.PartitionId, dbSessionWrapper);
			EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
			parserEntityReference.Namespace = entityStruct.Namespace;
			parserEntityReference.Name = entityStruct.Name;
		}
		return parserEntityReference;
	}
}

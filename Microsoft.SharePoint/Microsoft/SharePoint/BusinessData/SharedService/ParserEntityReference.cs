using System;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003883 RID: 14467
	internal class ParserEntityReference
	{
		// Token: 0x0602175D RID: 137053 RVA: 0x00BA5A18 File Offset: 0x00BA3C18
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

		// Token: 0x0401B02E RID: 110638
		public string Name;

		// Token: 0x0401B02F RID: 110639
		public string Namespace;
	}
}

namespace Microsoft.AnalysisServices.BackEnd;

public static class RelationshipDefinitionTypeEnumHelper
{
	public static DefinitionType Convert(this RelationshipDefinitionType definitionType)
	{
		if (definitionType == RelationshipDefinitionType.Identity)
		{
			return (DefinitionType)0;
		}
		return (DefinitionType)2;
	}

	public static RelationshipDefinitionType Convert(this DefinitionType amoDefinitionType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)amoDefinitionType != 0)
		{
			return RelationshipDefinitionType.DatetimeToDate;
		}
		return RelationshipDefinitionType.Identity;
	}
}

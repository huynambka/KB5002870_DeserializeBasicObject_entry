using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class FieldTypeConverter
{
	internal static FieldType ConvertCustomFieldType(CustomField.Type cfType)
	{
		return cfType switch
		{
			CustomField.Type.COST => FieldType.Cost, 
			CustomField.Type.DATE => FieldType.Date, 
			CustomField.Type.DURATION => FieldType.Duration, 
			CustomField.Type.FLAG => FieldType.Flag, 
			CustomField.Type.NUMBER => FieldType.Number, 
			CustomField.Type.TEXT => FieldType.Text, 
			_ => FieldType.None, 
		};
	}

	internal static CustomField.Type ConvertCustomFieldType(FieldType cfType)
	{
		return cfType switch
		{
			FieldType.Cost => CustomField.Type.COST, 
			FieldType.Date => CustomField.Type.DATE, 
			FieldType.Duration => CustomField.Type.DURATION, 
			FieldType.Flag => CustomField.Type.FLAG, 
			FieldType.Number => CustomField.Type.NUMBER, 
			FieldType.Text => CustomField.Type.TEXT, 
			_ => throw new ArgumentException("Invalid field type"), 
		};
	}
}

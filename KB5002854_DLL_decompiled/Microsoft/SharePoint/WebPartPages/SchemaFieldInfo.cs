using System;

namespace Microsoft.SharePoint.WebPartPages;

internal class SchemaFieldInfo
{
	public string fieldName;

	public Type fieldType;

	public VirtualFieldType virtualField;

	public bool isSimpleType;

	public string realFieldName;

	public SPField spField;

	public SPField spfield2;

	public int fieldIndex;

	public int fieldIndex2;

	public int fieldIndex3;

	public int fieldIndex4;

	public int fieldIndex5;

	public int schemaIndex;

	public SPFieldRenderWorker fieldRenderer;

	public bool bMayContainLookupId;

	public bool bDotField;

	public bool bGroupDisp;

	public SchemaFieldInfo(string name, Type type)
	{
		fieldName = name;
		fieldType = type;
		isSimpleType = DataFormWebPart.IsSimpleType(type);
		virtualField = VirtualFieldType.None;
		fieldIndex = -1;
		fieldIndex2 = -1;
		fieldIndex3 = -1;
		fieldIndex4 = -1;
		fieldIndex5 = -1;
		schemaIndex = -1;
		bMayContainLookupId = false;
		bDotField = false;
	}

	public SchemaFieldInfo Clone()
	{
		SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo(fieldName, fieldType);
		schemaFieldInfo.virtualField = virtualField;
		schemaFieldInfo.isSimpleType = isSimpleType;
		schemaFieldInfo.realFieldName = realFieldName;
		schemaFieldInfo.spField = spField;
		schemaFieldInfo.fieldIndex = fieldIndex;
		schemaFieldInfo.fieldIndex2 = fieldIndex2;
		schemaFieldInfo.fieldIndex3 = fieldIndex3;
		schemaFieldInfo.fieldIndex4 = fieldIndex4;
		schemaFieldInfo.fieldIndex5 = fieldIndex5;
		schemaFieldInfo.schemaIndex = schemaIndex;
		schemaFieldInfo.fieldRenderer = fieldRenderer;
		return schemaFieldInfo;
	}

	public void ComputeFieldValueType(SPList list, SPListItem listItem, bool bUseServerDataFormat, bool bClientRender, BaseXsltListWebPart webpart)
	{
		if (!bUseServerDataFormat)
		{
			if (fieldType == typeof(DateTime) && !(spField is SPFieldCalculated))
			{
				fieldRenderer = new SPRawDateTimeFieldRenderWorker();
				return;
			}
			if (spField is SPFieldBoolean)
			{
				fieldRenderer = new SPFieldRenderWorker();
				return;
			}
			if (spField is SPFieldNumber || spField is SPFieldCurrency)
			{
				fieldRenderer = new SPFieldFormatValueRenderWorker();
				return;
			}
			if (spField is SPFieldLookup && !(spField is SPFieldUser))
			{
				fieldRenderer = new SPModStatFieldRenderWorker();
				return;
			}
			if (spField is SPFieldUrl)
			{
				fieldRenderer = new SPUrlFieldRenderWorker();
				fieldIndex2 = listItem.GetColumnNumber(spField.InternalName + "#desc", bThrowException: false);
				return;
			}
		}
		if (spField is SPFieldMultiLineText && ((SPFieldMultiLineText)spField).AppendOnly && list.EnableVersioning)
		{
			fieldRenderer = new SPAppendFieldRenderWorker();
			fieldIndex = listItem.GetColumnNumber("ID", bThrowException: false);
		}
		else if (spField is SPFieldUser)
		{
			fieldRenderer = new SPUserFieldRenderWorker();
		}
		else if (virtualField != VirtualFieldType.OriginalValue && spField.GetType() != typeof(SPField) && (!isSimpleType || fieldType == typeof(object) || spField is SPFieldCalculated || spField is SPFieldCurrency || spField is SPFieldMultiLineText || (spField is SPFieldNumber && spField.Type == SPFieldType.Number)))
		{
			if (spField.IsStrFileRef)
			{
				fieldRenderer = new SPFieldRefRenderWorker();
			}
			else
			{
				fieldRenderer = new SPHtmlFieldRenderWorker();
			}
			if (spField is SPFieldCalculated)
			{
				SPFieldCalculated sPFieldCalculated = spField as SPFieldCalculated;
				sPFieldCalculated.NoHtmlEncode = true;
				XsltListViewWebPart xsltListViewWebPart = webpart as XsltListViewWebPart;
				if (sPFieldCalculated.OutputType == SPFieldType.DateTime)
				{
					if (xsltListViewWebPart != null && xsltListViewWebPart.DatesInUTC)
					{
						fieldRenderer = new SPDateTimeFieldRenderWorker(webpart);
					}
					else
					{
						fieldRenderer = new SPFieldRenderWorker();
					}
				}
			}
			SPFieldLookup sPFieldLookup = spField as SPFieldLookup;
			if (!bClientRender && sPFieldLookup != null && sPFieldLookup.HasPrefix && sPFieldLookup.IsDependentLookup)
			{
				sPFieldLookup.RenderAsText = true;
			}
		}
		else if (spField is SPFieldBoolean)
		{
			fieldRenderer = new SPBooleanFieldRenderWorker();
		}
		else if (spField is SPFieldWorkflowStatus)
		{
			fieldRenderer = new SPWorkFlowStatusFieldRenderWorker();
		}
		else if (spField.Type == SPFieldType.Computed && spField.InternalName == "ContentType")
		{
			fieldIndex2 = listItem.GetColumnNumber("ContentTypeId", bThrowException: false);
			fieldRenderer = new SPContentTypeFieldRenderWorker();
		}
		else if (virtualField != VirtualFieldType.OriginalValue && spField is SPFieldModStat)
		{
			fieldRenderer = new SPModStatFieldRenderWorker();
		}
		else if (spField.IsLookupToDocsField)
		{
			fieldRenderer = new SPLookupFieldRenderWorker();
		}
		else if (spField.Type == SPFieldType.Invalid || (spField.Type == SPFieldType.Lookup && (spField as SPFieldLookup).AllowMultipleValues) || (spField.Type == SPFieldType.User && (spField as SPFieldUser).AllowMultipleValues))
		{
			fieldRenderer = new SPLookupFieldRenderWorker();
		}
		else if (spField is SPFieldDateTime)
		{
			fieldRenderer = new SPDateTimeFieldRenderWorker(webpart);
		}
		else if (list.BaseTemplate == (SPListTemplateType)550 && list.TemplateFeatureId == new Guid("fa8379c9-791a-4fb0-812e-d0cfcac809c8") && spField.InternalName == "Url" && SPContext.Current.Site.WebApplication.AlternateUrls.Count > 1)
		{
			fieldRenderer = new SPAAMFieldRenderWorker();
		}
		else
		{
			fieldRenderer = new SPFieldRenderWorker();
		}
	}

	public override string ToString()
	{
		return "FieldName: " + fieldName + ", Type: " + fieldType.ToString();
	}
}

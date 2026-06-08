using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DB4 RID: 11700
	internal class SchemaFieldInfo
	{
		// Token: 0x0601C5F8 RID: 116216 RVA: 0x009AC204 File Offset: 0x009AA404
		public SchemaFieldInfo(string name, Type type)
		{
			this.fieldName = name;
			this.fieldType = type;
			this.isSimpleType = DataFormWebPart.IsSimpleType(type);
			this.virtualField = VirtualFieldType.None;
			this.fieldIndex = -1;
			this.fieldIndex2 = -1;
			this.fieldIndex3 = -1;
			this.fieldIndex4 = -1;
			this.fieldIndex5 = -1;
			this.schemaIndex = -1;
			this.bMayContainLookupId = false;
			this.bDotField = false;
		}

		// Token: 0x0601C5F9 RID: 116217 RVA: 0x009AC270 File Offset: 0x009AA470
		public SchemaFieldInfo Clone()
		{
			return new SchemaFieldInfo(this.fieldName, this.fieldType)
			{
				virtualField = this.virtualField,
				isSimpleType = this.isSimpleType,
				realFieldName = this.realFieldName,
				spField = this.spField,
				fieldIndex = this.fieldIndex,
				fieldIndex2 = this.fieldIndex2,
				fieldIndex3 = this.fieldIndex3,
				fieldIndex4 = this.fieldIndex4,
				fieldIndex5 = this.fieldIndex5,
				schemaIndex = this.schemaIndex,
				fieldRenderer = this.fieldRenderer
			};
		}

		// Token: 0x0601C5FA RID: 116218 RVA: 0x009AC314 File Offset: 0x009AA514
		public void ComputeFieldValueType(SPList list, SPListItem listItem, bool bUseServerDataFormat, bool bClientRender, BaseXsltListWebPart webpart)
		{
			if (!bUseServerDataFormat)
			{
				if (this.fieldType == typeof(DateTime) && !(this.spField is SPFieldCalculated))
				{
					this.fieldRenderer = new SPRawDateTimeFieldRenderWorker();
					return;
				}
				if (this.spField is SPFieldBoolean)
				{
					this.fieldRenderer = new SPFieldRenderWorker();
					return;
				}
				if (this.spField is SPFieldNumber || this.spField is SPFieldCurrency)
				{
					this.fieldRenderer = new SPFieldFormatValueRenderWorker();
					return;
				}
				if (this.spField is SPFieldLookup && !(this.spField is SPFieldUser))
				{
					this.fieldRenderer = new SPModStatFieldRenderWorker();
					return;
				}
				if (this.spField is SPFieldUrl)
				{
					this.fieldRenderer = new SPUrlFieldRenderWorker();
					this.fieldIndex2 = listItem.GetColumnNumber(this.spField.InternalName + "#desc", false);
					return;
				}
			}
			if (this.spField is SPFieldMultiLineText && ((SPFieldMultiLineText)this.spField).AppendOnly && list.EnableVersioning)
			{
				this.fieldRenderer = new SPAppendFieldRenderWorker();
				this.fieldIndex = listItem.GetColumnNumber("ID", false);
				return;
			}
			if (this.spField is SPFieldUser)
			{
				this.fieldRenderer = new SPUserFieldRenderWorker();
				return;
			}
			if (this.virtualField != VirtualFieldType.OriginalValue && this.spField.GetType() != typeof(SPField) && (!this.isSimpleType || this.fieldType == typeof(object) || this.spField is SPFieldCalculated || this.spField is SPFieldCurrency || this.spField is SPFieldMultiLineText || (this.spField is SPFieldNumber && this.spField.Type == SPFieldType.Number)))
			{
				if (this.spField.IsStrFileRef)
				{
					this.fieldRenderer = new SPFieldRefRenderWorker();
				}
				else
				{
					this.fieldRenderer = new SPHtmlFieldRenderWorker();
				}
				if (this.spField is SPFieldCalculated)
				{
					SPFieldCalculated spfieldCalculated = this.spField as SPFieldCalculated;
					spfieldCalculated.NoHtmlEncode = true;
					XsltListViewWebPart xsltListViewWebPart = webpart as XsltListViewWebPart;
					if (spfieldCalculated.OutputType == SPFieldType.DateTime)
					{
						if (xsltListViewWebPart != null && xsltListViewWebPart.DatesInUTC)
						{
							this.fieldRenderer = new SPDateTimeFieldRenderWorker(webpart);
						}
						else
						{
							this.fieldRenderer = new SPFieldRenderWorker();
						}
					}
				}
				SPFieldLookup spfieldLookup = this.spField as SPFieldLookup;
				if (!bClientRender && spfieldLookup != null && spfieldLookup.HasPrefix && spfieldLookup.IsDependentLookup)
				{
					spfieldLookup.RenderAsText = true;
					return;
				}
			}
			else
			{
				if (this.spField is SPFieldBoolean)
				{
					this.fieldRenderer = new SPBooleanFieldRenderWorker();
					return;
				}
				if (this.spField is SPFieldWorkflowStatus)
				{
					this.fieldRenderer = new SPWorkFlowStatusFieldRenderWorker();
					return;
				}
				if (this.spField.Type == SPFieldType.Computed && this.spField.InternalName == "ContentType")
				{
					this.fieldIndex2 = listItem.GetColumnNumber("ContentTypeId", false);
					this.fieldRenderer = new SPContentTypeFieldRenderWorker();
					return;
				}
				if (this.virtualField != VirtualFieldType.OriginalValue && this.spField is SPFieldModStat)
				{
					this.fieldRenderer = new SPModStatFieldRenderWorker();
					return;
				}
				if (this.spField.IsLookupToDocsField)
				{
					this.fieldRenderer = new SPLookupFieldRenderWorker();
					return;
				}
				if (this.spField.Type == SPFieldType.Invalid || (this.spField.Type == SPFieldType.Lookup && (this.spField as SPFieldLookup).AllowMultipleValues) || (this.spField.Type == SPFieldType.User && (this.spField as SPFieldUser).AllowMultipleValues))
				{
					this.fieldRenderer = new SPLookupFieldRenderWorker();
					return;
				}
				if (this.spField is SPFieldDateTime)
				{
					this.fieldRenderer = new SPDateTimeFieldRenderWorker(webpart);
					return;
				}
				if (list.BaseTemplate == (SPListTemplateType)550 && list.TemplateFeatureId == new Guid("fa8379c9-791a-4fb0-812e-d0cfcac809c8") && this.spField.InternalName == "Url" && SPContext.Current.Site.WebApplication.AlternateUrls.Count > 1)
				{
					this.fieldRenderer = new SPAAMFieldRenderWorker();
					return;
				}
				this.fieldRenderer = new SPFieldRenderWorker();
			}
		}

		// Token: 0x0601C5FB RID: 116219 RVA: 0x009AC730 File Offset: 0x009AA930
		public override string ToString()
		{
			return "FieldName: " + this.fieldName + ", Type: " + this.fieldType.ToString();
		}

		// Token: 0x040179A3 RID: 96675
		public string fieldName;

		// Token: 0x040179A4 RID: 96676
		public Type fieldType;

		// Token: 0x040179A5 RID: 96677
		public VirtualFieldType virtualField;

		// Token: 0x040179A6 RID: 96678
		public bool isSimpleType;

		// Token: 0x040179A7 RID: 96679
		public string realFieldName;

		// Token: 0x040179A8 RID: 96680
		public SPField spField;

		// Token: 0x040179A9 RID: 96681
		public SPField spfield2;

		// Token: 0x040179AA RID: 96682
		public int fieldIndex;

		// Token: 0x040179AB RID: 96683
		public int fieldIndex2;

		// Token: 0x040179AC RID: 96684
		public int fieldIndex3;

		// Token: 0x040179AD RID: 96685
		public int fieldIndex4;

		// Token: 0x040179AE RID: 96686
		public int fieldIndex5;

		// Token: 0x040179AF RID: 96687
		public int schemaIndex;

		// Token: 0x040179B0 RID: 96688
		public SPFieldRenderWorker fieldRenderer;

		// Token: 0x040179B1 RID: 96689
		public bool bMayContainLookupId;

		// Token: 0x040179B2 RID: 96690
		public bool bDotField;

		// Token: 0x040179B3 RID: 96691
		public bool bGroupDisp;
	}
}

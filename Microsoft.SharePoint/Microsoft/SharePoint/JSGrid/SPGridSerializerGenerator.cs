using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C6D RID: 7277
	internal class SPGridSerializerGenerator
	{
		// Token: 0x06012026 RID: 73766 RVA: 0x006EEAF2 File Offset: 0x006ECCF2
		public SPGridSerializerGenerator(SPList list, SPView view, SPWeb web)
			: this(list, view, web, false)
		{
		}

		// Token: 0x06012027 RID: 73767 RVA: 0x006EEB00 File Offset: 0x006ECD00
		public SPGridSerializerGenerator(SPList list, SPView view, SPWeb web, bool bSharePointGrid)
		{
			this.m_bSharePointGrid = bSharePointGrid;
			this.m_list = list;
			this.m_view = view;
			this.m_web = web;
			this.SerializeMode = SerializeMode.Full;
			this.m_viewFields = new SPGridHelper.ViewFieldFilter(this.m_list, this.m_view, this.m_bSharePointGrid);
		}

		// Token: 0x170057BE RID: 22462
		// (get) Token: 0x06012028 RID: 73768 RVA: 0x006EEB6A File Offset: 0x006ECD6A
		// (set) Token: 0x06012029 RID: 73769 RVA: 0x006EEB72 File Offset: 0x006ECD72
		public DataTable DataSource { get; set; }

		// Token: 0x170057BF RID: 22463
		// (get) Token: 0x0601202A RID: 73770 RVA: 0x006EEB7B File Offset: 0x006ECD7B
		// (set) Token: 0x0601202B RID: 73771 RVA: 0x006EEB83 File Offset: 0x006ECD83
		public SerializeMode SerializeMode { get; set; }

		// Token: 0x170057C0 RID: 22464
		// (get) Token: 0x0601202C RID: 73772 RVA: 0x006EEB8C File Offset: 0x006ECD8C
		// (set) Token: 0x0601202D RID: 73773 RVA: 0x006EEB94 File Offset: 0x006ECD94
		public bool HierarchyEnabled { get; private set; }

		// Token: 0x170057C1 RID: 22465
		// (get) Token: 0x0601202E RID: 73774 RVA: 0x006EEB9D File Offset: 0x006ECD9D
		// (set) Token: 0x0601202F RID: 73775 RVA: 0x006EEBA5 File Offset: 0x006ECDA5
		public PagingFilter PagingFilter { get; set; }

		// Token: 0x06012030 RID: 73776 RVA: 0x006EEBAE File Offset: 0x006ECDAE
		public void EnableGanttPane(GanttIntrinsicFields fields)
		{
			this.m_ganttFields = fields;
		}

		// Token: 0x06012031 RID: 73777 RVA: 0x006EEBB7 File Offset: 0x006ECDB7
		public void EnableHierarchy(HierarchyIntrinsicFields fields)
		{
			this.m_hierarchyFields = fields;
			this.HierarchyEnabled = true;
		}

		// Token: 0x06012032 RID: 73778 RVA: 0x006EEBC8 File Offset: 0x006ECDC8
		private void AddEditField()
		{
			if (this.DataSource != null)
			{
				DataColumn dataColumn = this.DataSource.Columns["Edit"];
				if (dataColumn == null)
				{
					dataColumn = this.DataSource.Columns.Add("Edit", typeof(short));
				}
				DataColumn dataColumn2 = this.DataSource.Columns["ID"];
				foreach (object obj in this.DataSource.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow[dataColumn] = (this.DataSourceItemCollection.List.ReadOnlyUI ? 0 : ((short)this.DataSourceItemCollection.PermissionsHelper(this.IdToIndexMap[(int)dataRow[dataColumn2]])));
				}
			}
		}

		// Token: 0x06012033 RID: 73779 RVA: 0x006EECC0 File Offset: 0x006ECEC0
		private void AddFolderLinkField()
		{
			if (this.DataSource != null && !this.HierarchyEnabled)
			{
				DataColumn dataColumn = this.DataSource.Columns.Add("_FolderLink", typeof(string));
				DataColumn dataColumn2 = this.DataSource.Columns["ID"];
				foreach (object obj in this.DataSource.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					SPListItem splistItem = this.DataSourceItemCollection[this.IdToIndexMap[(int)dataRow[dataColumn2]]];
					if (splistItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
					{
						dataRow[dataColumn] = splistItem.Url;
					}
				}
			}
		}

		// Token: 0x06012034 RID: 73780 RVA: 0x006EEDA4 File Offset: 0x006ECFA4
		private void AddContentTypeIdField()
		{
			if (this.DataSource != null)
			{
				DataColumn dataColumn = this.DataSource.Columns.Add("_ContentTypeId", typeof(string));
				DataColumn dataColumn2 = this.DataSource.Columns["ID"];
				foreach (object obj in this.DataSource.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					SPListItem splistItem = this.DataSourceItemCollection[this.IdToIndexMap[(int)dataRow[dataColumn2]]];
					dataRow[dataColumn] = splistItem.ContentTypeId.ToString();
				}
			}
		}

		// Token: 0x06012035 RID: 73781 RVA: 0x006EEE84 File Offset: 0x006ED084
		private void RegisterLookupTables(GridSerializer gds)
		{
			foreach (LookupTypeInfo lookupTypeInfo in this.m_choiceFields)
			{
				gds.RegisterPropLookupType(lookupTypeInfo);
			}
			gds.RegisterPropLookupType(new LookupTypeInfo("SPAttachmentsFlag", new LookupTypeItem[]
			{
				new LookupTypeItem(0, string.Empty),
				new LookupTypeItem(1, SPResource.GetString(CultureInfo.CurrentCulture, "RssAttachmentsField", new object[0]))
				{
					ImageUrl = SPUtility.GetThemedImageUrl(SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "attach16.png"), "attach16")
				}
			})
			{
				ShowText = false,
				ShowImage = true
			});
		}

		// Token: 0x06012036 RID: 73782 RVA: 0x006EEF54 File Offset: 0x006ED154
		private static void SetAutoFilterState(GridSerializer gs)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 1;
			for (;;)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FilterField" + num.ToString(CultureInfo.InvariantCulture));
				if (string.IsNullOrEmpty(value))
				{
					break;
				}
				dictionary[value] = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FilterValue" + num.ToString(CultureInfo.InvariantCulture));
				num++;
			}
			if (dictionary.Count<KeyValuePair<string, string>>() != 0)
			{
				gs.RowAutoFilter = dictionary;
			}
		}

		// Token: 0x06012037 RID: 73783 RVA: 0x006EF048 File Offset: 0x006ED248
		private IEnumerable<DataColumn> GetFilteredDataSourceColumns(SPFieldType typeFilter, Func<SPField, bool> pred)
		{
			return (from dc in this.DataSource.Columns.OfType<DataColumn>()
				where this.m_list.Fields.GetFieldByInternalName(dc.ColumnName).Type == typeFilter && (pred == null || pred(this.m_list.Fields.GetFieldByInternalName(dc.ColumnName)))
				select dc).ToArray<DataColumn>();
		}

		// Token: 0x06012038 RID: 73784 RVA: 0x006EF0B3 File Offset: 0x006ED2B3
		private void NormalizeDateFields()
		{
			this.TransformDataTableColumns<DateTime?, DateTime>(this.GetFilteredDataSourceColumns(SPFieldType.DateTime, null), (DateTime? value) => SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(value.Value));
		}

		// Token: 0x06012039 RID: 73785 RVA: 0x006EF113 File Offset: 0x006ED313
		private void NormalizeUrlFields()
		{
			this.TransformDataTableColumns<string, Hyperlink>(this.GetFilteredDataSourceColumns(SPFieldType.URL, null), delegate(string value)
			{
				SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(value);
				return new Hyperlink
				{
					Display = spfieldUrlValue.Description,
					Address = spfieldUrlValue.Url
				};
			});
		}

		// Token: 0x0601203A RID: 73786 RVA: 0x006EF1B4 File Offset: 0x006ED3B4
		private void NormalizeLookupFields()
		{
			IEnumerable<DataColumn> filteredDataSourceColumns = this.GetFilteredDataSourceColumns(SPFieldType.Lookup, (SPField f) => !((SPFieldLookup)f).AllowMultipleValues && !f.Hidden);
			IEnumerable<DataColumn> filteredDataSourceColumns2 = this.GetFilteredDataSourceColumns(SPFieldType.Lookup, (SPField f) => ((SPFieldLookup)f).AllowMultipleValues && !f.Hidden);
			this.CacheOriginalLookupFieldValues(filteredDataSourceColumns, true);
			this.CacheOriginalLookupFieldValues(filteredDataSourceColumns2, false);
			this.TransformDataTableColumns<string, int>(filteredDataSourceColumns, (string value) => new SPFieldLookupValue(value).LookupId);
			this.TransformDataTableColumns<string, IEnumerable<int>>(filteredDataSourceColumns2, (string value) => new SPFieldLookupValueCollection(value).Select<SPFieldLookupValue, int>((SPFieldLookupValue lv) => lv.LookupId));
		}

		// Token: 0x0601203B RID: 73787 RVA: 0x006EF29D File Offset: 0x006ED49D
		private void NormalizeMultiChoiceFields()
		{
			this.TransformDataTableColumns<string, List<string>>(this.GetFilteredDataSourceColumns(SPFieldType.MultiChoice, null), delegate(string value)
			{
				SPFieldMultiChoiceValue spfieldMultiChoiceValue = new SPFieldMultiChoiceValue(value);
				List<string> list = new List<string>();
				for (int i = 0; i < spfieldMultiChoiceValue.Count; i++)
				{
					list.Add(spfieldMultiChoiceValue[i]);
				}
				return list;
			});
		}

		// Token: 0x0601203C RID: 73788 RVA: 0x006EF304 File Offset: 0x006ED504
		private void NormalizeUserFields()
		{
			this.TransformDataTableColumns<string, HierarchyTaskListSPFieldUserValue>(this.GetFilteredDataSourceColumns(SPFieldType.User, (SPField f) => !((SPFieldUser)f).AllowMultipleValues), (string value) => new HierarchyTaskListSPFieldUserValue(this.m_web, value));
			this.TransformDataTableColumns<string, SPFieldUserValueCollection>(this.GetFilteredDataSourceColumns(SPFieldType.User, (SPField f) => ((SPFieldUser)f).AllowMultipleValues), (string value) => new SPFieldUserValueCollection(this.m_web, value));
		}

		// Token: 0x0601203D RID: 73789 RVA: 0x006EF37F File Offset: 0x006ED57F
		private bool ShouldSkipLookupfield(string fieldName)
		{
			return fieldName == "_ComplianceTag" || fieldName == "_ComplianceFlags" || fieldName == "_ComplianceTagWrittenTime" || fieldName == "_ComplianceTagUserId";
		}

		// Token: 0x0601203E RID: 73790 RVA: 0x006EF3B8 File Offset: 0x006ED5B8
		private void CacheOriginalLookupFieldValues(IEnumerable<DataColumn> cols, bool isSingleValue)
		{
			foreach (DataColumn dataColumn in cols)
			{
				string columnName = dataColumn.ColumnName;
				if (!this.ShouldSkipLookupfield(columnName))
				{
					Dictionary<int, object> dictionary = (this.m_fullFieldValueCache[columnName] = new Dictionary<int, object>());
					foreach (object obj in this.DataSource.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[dataColumn] as string;
						if (!string.IsNullOrEmpty(text))
						{
							if (isSingleValue)
							{
								try
								{
									SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(text);
									dictionary[spfieldLookupValue.LookupId] = spfieldLookupValue;
									continue;
								}
								catch (ArgumentOutOfRangeException)
								{
									ULS.SendTraceTag(18494404U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "CacheOriginalLookupFieldValues method. Field value look up failed for data column name {0}", new object[] { dataColumn.ColumnName });
									throw;
								}
								catch (Exception)
								{
									ULS.SendTraceTag(18494405U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "CacheOriginalLookupFieldValues method. Field value look up failed for data column name {0}", new object[] { dataColumn.ColumnName });
									throw;
								}
							}
							foreach (SPFieldLookupValue spfieldLookupValue2 in new SPFieldLookupValueCollection(text))
							{
								dictionary[spfieldLookupValue2.LookupId] = spfieldLookupValue2;
							}
						}
					}
				}
			}
		}

		// Token: 0x0601203F RID: 73791 RVA: 0x006EF5B8 File Offset: 0x006ED7B8
		private void TransformDataTableColumns<TSource, TResult>(IEnumerable<DataColumn> cols, Func<TSource, TResult> transform)
		{
			foreach (DataColumn dataColumn in cols)
			{
				string columnName = dataColumn.ColumnName;
				if (!this.ShouldSkipLookupfield(columnName))
				{
					dataColumn.ColumnName += "_old";
					DataColumn dataColumn2 = new DataColumn(columnName, typeof(TResult));
					if (typeof(TResult) == typeof(DateTime))
					{
						dataColumn2.DateTimeMode = dataColumn.DateTimeMode;
					}
					this.DataSource.Columns.Add(dataColumn2);
					foreach (object obj in this.DataSource.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						TSource tsource = dataRow.Field<TSource>(dataColumn);
						if (tsource != null)
						{
							dataRow.SetField(dataColumn2, transform(tsource));
						}
					}
					this.DataSource.Columns.Remove(dataColumn);
				}
			}
		}

		// Token: 0x06012040 RID: 73792 RVA: 0x006EF710 File Offset: 0x006ED910
		internal static bool IsReadOnlyField(SPField field)
		{
			SPFieldMultiLineText spfieldMultiLineText = field as SPFieldMultiLineText;
			bool flag = spfieldMultiLineText != null && (spfieldMultiLineText.AppendOnly || (spfieldMultiLineText.RichText && spfieldMultiLineText.RichTextMode != SPRichTextMode.FullHtml));
			SPFieldMultiChoice spfieldMultiChoice = field as SPFieldMultiChoice;
			bool flag2 = spfieldMultiChoice != null && !(field is SPFieldChoice) && spfieldMultiChoice.FillInChoice;
			return flag || flag2 || field.ReadOnlyField || SPGridSerializerGenerator.readOnlyFieldTypes.Contains(field.Type);
		}

		// Token: 0x06012041 RID: 73793 RVA: 0x006EF79C File Offset: 0x006ED99C
		private void PopulateGridFields()
		{
			this.m_gridFields = new Dictionary<string, GridField>();
			this.m_gridColumns = new List<GridColumn>();
			this.m_choiceFields = new List<LookupTypeInfo>();
			this.m_customFieldInfo = new Dictionary<string, object>();
			IEnumerable<string> enumerable = this.m_viewFields.FilteredFields.Select<SPField, string>((SPField field) => field.InternalName);
			IEnumerable<string> enumerable2 = enumerable.Union<string>(this.RequiredColumnNames);
			foreach (string text in enumerable2)
			{
				if (this.DataSource == null || this.DataSource.Columns.Contains(text) || !this.m_bSharePointGrid || this.RequiredColumnNames.Contains(text))
				{
					SPField fieldByInternalName = this.m_list.Fields.GetFieldByInternalName(text);
					bool flag = fieldByInternalName.Id.Equals(SPBuiltInFieldId.Edit);
					GridField gridField = new GridField
					{
						FieldKey = text
					};
					gridField.SerializeDataValue = this.RequiredColumnNames.Contains(text) || fieldByInternalName.Type == SPFieldType.Attachments || fieldByInternalName.Type == SPFieldType.Boolean || fieldByInternalName.Type == SPFieldType.Lookup || fieldByInternalName.Type == SPFieldType.URL || fieldByInternalName.Type == SPFieldType.Invalid || flag;
					gridField.SerializeLocalizedValue = enumerable.Contains(text) && fieldByInternalName.Type != SPFieldType.Attachments && fieldByInternalName.Type != SPFieldType.Boolean && fieldByInternalName.Type != SPFieldType.URL && !flag;
					gridField.Localizer = this.CreateValueLocalizer(fieldByInternalName);
					SPFieldMultiLineText spfieldMultiLineText = fieldByInternalName as SPFieldMultiLineText;
					bool flag2 = spfieldMultiLineText != null && spfieldMultiLineText.RichText && spfieldMultiLineText.RichTextMode == SPRichTextMode.FullHtml;
					bool flag3 = spfieldMultiLineText != null && !spfieldMultiLineText.RichText;
					gridField.PropertyTypeId = ((fieldByInternalName.InternalName == "Created_x0020_Date" || fieldByInternalName.InternalName == "Last_x0020_Modified") ? GridSerializer.StringPropTypeId : (fieldByInternalName.IsLookupToDocsField ? GridSerializer.StringPropTypeId : ((fieldByInternalName.Type == SPFieldType.DateTime) ? "SPDateTime" : ((fieldByInternalName.Type == SPFieldType.Choice || fieldByInternalName.Type == SPFieldType.MultiChoice) ? (text + "_Choice") : ((fieldByInternalName.Type == SPFieldType.Attachments) ? "SPAttachmentsFlag" : ((fieldByInternalName.Type == SPFieldType.User) ? "SPUser" : ((fieldByInternalName.Type == SPFieldType.URL) ? "Hyperlink" : ((fieldByInternalName.Type == SPFieldType.Lookup) ? (text + "_Lookup") : ((fieldByInternalName.Type == SPFieldType.Boolean && !SPUtility.IsCompatibilityLevel15Up) ? "CheckBoxBoolean" : (flag ? "SPEdit" : (SPUtility.IsCompatibilityLevel15Up ? (flag2 ? "SPEnhancedRichText" : (flag3 ? "SPMultilineText" : ((fieldByInternalName.TypeAsString == "TaxonomyFieldType" || fieldByInternalName.TypeAsString == "TaxonomyFieldTypeMulti") ? "TaxonomyField" : ((fieldByInternalName.Type == SPFieldType.Text) ? "SPTextMaxLength" : ((fieldByInternalName.Type == SPFieldType.Boolean) ? "DropdownBoolean" : GridSerializer.StringPropTypeId))))) : GridSerializer.StringPropTypeId)))))))))));
					gridField.EditMode = (SPGridSerializerGenerator.IsReadOnlyField(fieldByInternalName) ? EditMode.ReadOnlyDefer : EditMode.ReadWriteDefer);
					gridField.MultiValue = fieldByInternalName.Type == SPFieldType.MultiChoice || (fieldByInternalName is SPFieldLookup && ((SPFieldLookup)fieldByInternalName).AllowMultipleValues);
					if (fieldByInternalName.Type == SPFieldType.Choice || fieldByInternalName.Type == SPFieldType.MultiChoice)
					{
						SPFieldMultiChoice spfieldMultiChoice = (SPFieldMultiChoice)fieldByInternalName;
						StringCollection choices = spfieldMultiChoice.Choices;
						if (string.IsNullOrEmpty(fieldByInternalName.DefaultValue))
						{
							choices.Add(string.Empty);
						}
						IEnumerable<LookupTypeItem> enumerable3 = from s in choices.OfType<string>()
							select new LookupTypeItem(s, s);
						this.m_choiceFields.Add(new LookupTypeInfo(text + "_Choice", enumerable3.ToList<LookupTypeItem>())
						{
							LimitToList = !spfieldMultiChoice.FillInChoice
						});
					}
					else if (fieldByInternalName.Type == SPFieldType.User)
					{
						if (SPUtility.IsCompatibilityLevel15Up)
						{
							this.m_customFieldInfo[gridField.FieldKey] = SPGridHelper.GetPeoplePickerUrl(fieldByInternalName as SPFieldUser, this.m_web);
						}
						else
						{
							this.m_customFieldInfo[gridField.FieldKey] = SPUtility.GetPeoplePickerURL(this.m_web, fieldByInternalName as SPFieldUser);
						}
						gridField.CustomComparer = new ValueComparer(this.CompareUserFields);
					}
					if (fieldByInternalName.Type == SPFieldType.DateTime)
					{
						gridField.DateOnly = ((SPFieldDateTime)fieldByInternalName).DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
					}
					else
					{
						gridField.DateOnly = true;
					}
					this.m_gridFields[gridField.FieldKey] = gridField;
				}
			}
			this.m_gridFields["_FolderLink"] = new GridField
			{
				FieldKey = "_FolderLink",
				SerializeDataValue = true
			};
			this.m_gridFields["_ContentTypeId"] = new GridField
			{
				FieldKey = "_ContentTypeId",
				SerializeDataValue = true
			};
			foreach (SPField spfield in this.m_viewFields.FilteredFields)
			{
				if (!spfield.Hidden && !this.m_viewFields.IsOrderedOnlyField(spfield) && (!this.m_bSharePointGrid || this.DataSource == null || this.DataSource.Columns.Contains(spfield.InternalName)))
				{
					GridColumn gridColumn = new GridColumn();
					gridColumn.FieldKey = spfield.InternalName;
					gridColumn.Name = spfield.Title;
					gridColumn.IsSortable = spfield.Sortable;
					if (spfield.Type == SPFieldType.Attachments)
					{
						gridColumn.ImgSrc = SPUtility.GetThemedImageUrl(SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "attach16.png"), "attach16");
						gridColumn.Width = 50;
						gridColumn.IsResizable = false;
						gridColumn.IsAutoFilterable = false;
					}
					else if (spfield.InternalName == "Checkmark")
					{
						gridColumn.ImgSrc = "spcommon.png";
						gridColumn.ImgRawSrc = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-chkmark-container\" style=\"padding-left: 3px;cursor: default;\"><div class=\"ms-chkmark-container-centerer\"><span class=\"ms-cui-img-16by16 ms-cui-img-cont-float\" unselectable=\"on\" style=\"z-index:0\"><img class=\"ms-chkmark-marktaskcomplete\" src=\"{0}\" /></span></div></div>", new object[] { SPUtility.GetThemedImageUrl(SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "spcommon.png"), "spcommon") });
						gridColumn.Width = 25;
						gridColumn.IsResizable = false;
					}
					else if (spfield.Id.Equals(SPBuiltInFieldId.Edit))
					{
						gridColumn.Width = 50;
						gridColumn.IsResizable = false;
						gridColumn.IsAutoFilterable = false;
					}
					else if (spfield.InternalName == "DocIcon")
					{
						gridColumn.ImgSrc = "/" + SPUtility.ContextLayoutsFolder + "/Images/icgen.gif";
						gridColumn.Width = 26;
						gridColumn.IsResizable = false;
					}
					else if (SPUtility.IsCompatibilityLevel15Up && spfield.Type == SPFieldType.User)
					{
						gridColumn.Width = 165;
					}
					else if (this.m_bSharePointGrid)
					{
						int num = ((gridColumn.Name == null) ? 0 : gridColumn.Name.Length);
						gridColumn.Width = num * 10 + 30;
					}
					else if (spfield.Id.Equals(SPBuiltInFieldId.Title))
					{
						gridColumn.Width = 250;
					}
					else
					{
						gridColumn.Width = 100;
					}
					this.m_gridColumns.Add(gridColumn);
				}
			}
		}

		// Token: 0x06012042 RID: 73794 RVA: 0x006EFF74 File Offset: 0x006EE174
		private int CompareUserFields(object x, object y, bool strict)
		{
			SPFieldUserValue spfieldUserValue = x as SPFieldUserValue;
			SPFieldUserValue spfieldUserValue2 = y as SPFieldUserValue;
			if (spfieldUserValue != null && string.IsNullOrEmpty(spfieldUserValue.LookupValue) && spfieldUserValue2 != null && string.IsNullOrEmpty(spfieldUserValue2.LookupValue))
			{
				return StringComparer.CurrentCultureIgnoreCase.Compare((spfieldUserValue.User != null) ? spfieldUserValue.User.Name : null, (spfieldUserValue2.User != null) ? spfieldUserValue2.User.Name : null);
			}
			return StringComparer.CurrentCultureIgnoreCase.Compare((spfieldUserValue != null) ? spfieldUserValue.LookupValue : null, (spfieldUserValue2 != null) ? spfieldUserValue2.LookupValue : null);
		}

		// Token: 0x06012043 RID: 73795 RVA: 0x006F0008 File Offset: 0x006EE208
		private ValueLocalizer CreateValueLocalizer(SPField field)
		{
			SPFieldType type = field.Type;
			if (type <= SPFieldType.Lookup)
			{
				if (type == SPFieldType.DateTime)
				{
					return SPGridSerializerGenerator.CreateDateTimeValueLocalizer(field);
				}
				if (type == SPFieldType.Lookup)
				{
					return this.CreateLookupValueLocalizer(field as SPFieldLookup);
				}
			}
			else
			{
				if (type == SPFieldType.URL)
				{
					return SPGridSerializerGenerator.CreateURLValueLocalizer();
				}
				switch (type)
				{
				case SPFieldType.Calculated:
					return SPGridSerializerGenerator.CreateCalculatedValueLocalizer();
				case SPFieldType.File:
					return this.CreateFileValueLocalizer();
				}
			}
			return this.CreateDefaultValueLocalizer(field);
		}

		// Token: 0x06012044 RID: 73796 RVA: 0x006F0078 File Offset: 0x006EE278
		private static ValueLocalizer CreateCalculatedValueLocalizer()
		{
			return (DataRow row, object value) => value as string;
		}

		// Token: 0x06012045 RID: 73797 RVA: 0x006F00A9 File Offset: 0x006EE2A9
		private static ValueLocalizer CreateURLValueLocalizer()
		{
			return delegate(DataRow row, object value)
			{
				if (value != null)
				{
					return ((Hyperlink)value).Display;
				}
				return null;
			};
		}

		// Token: 0x06012046 RID: 73798 RVA: 0x006F0104 File Offset: 0x006EE304
		private static ValueLocalizer CreateDateTimeValueLocalizer(SPField field)
		{
			return delegate(DataRow row, object value)
			{
				if (value != null)
				{
					return field.GetFieldValueAsText(SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)value));
				}
				return null;
			};
		}

		// Token: 0x06012047 RID: 73799 RVA: 0x006F017C File Offset: 0x006EE37C
		private ValueLocalizer CreateDefaultValueLocalizer(SPField field)
		{
			return delegate(DataRow row, object value)
			{
				string text;
				try
				{
					text = ((value == null) ? null : field.GetFieldValueAsText(value));
				}
				catch (InvalidCastException)
				{
					if (!this.m_bSharePointGrid)
					{
						throw;
					}
					text = null;
				}
				return text;
			};
		}

		// Token: 0x06012048 RID: 73800 RVA: 0x006F0208 File Offset: 0x006EE408
		private ValueLocalizer CreateLookupValueLocalizer(SPFieldLookup field)
		{
			if (field.CountRelated)
			{
				return (DataRow row, object value) => value as string;
			}
			Dictionary<int, object> fieldValues;
			if (this.m_fullFieldValueCache.TryGetValue(field.InternalName, out fieldValues))
			{
				return delegate(DataRow row, object value)
				{
					object obj;
					if (value == null || !fieldValues.TryGetValue((int)value, out obj))
					{
						return null;
					}
					SPFieldLookupValue spfieldLookupValue = obj as SPFieldLookupValue;
					if (spfieldLookupValue != null)
					{
						return spfieldLookupValue.LookupValue;
					}
					return field.GetFieldValueAsText(obj);
				};
			}
			return (DataRow row, object value) => string.Empty;
		}

		// Token: 0x06012049 RID: 73801 RVA: 0x006F0320 File Offset: 0x006EE520
		private ValueLocalizer CreateFileValueLocalizer()
		{
			return delegate(DataRow row, object value)
			{
				string text = value as string;
				if (string.IsNullOrEmpty(text))
				{
					return text;
				}
				string text2 = text;
				string[] array = new string[] { ";#" };
				string[] array2 = text.Split(array, StringSplitOptions.None);
				if (array2.Length > 1)
				{
					text2 = array2[1];
				}
				char c = '.';
				array2 = text2.Split(new char[] { c });
				if (array2.Length == 0)
				{
					return null;
				}
				if (array2.Length == 1)
				{
					return array2[0];
				}
				return string.Join(".", array2, 0, array2.Length - 1);
			};
		}

		// Token: 0x170057C2 RID: 22466
		// (get) Token: 0x0601204A RID: 73802 RVA: 0x006F0340 File Offset: 0x006EE540
		private ICollection<string> RequiredColumnNames
		{
			get
			{
				if (this.m_requiredColumnNames == null)
				{
					if (this.m_bSharePointGrid)
					{
						this.m_requiredColumnNames = new HashSet<string> { "ID", "Edit" };
					}
					else
					{
						this.m_requiredColumnNames = new HashSet<string>
						{
							"ID",
							this.m_ganttFields.StartDate,
							this.m_ganttFields.EndDate,
							"Edit"
						};
						if (!string.IsNullOrEmpty(this.m_ganttFields.PercentComplete))
						{
							this.m_requiredColumnNames.Add(this.m_ganttFields.PercentComplete);
						}
						if (!string.IsNullOrEmpty(this.m_ganttFields.Predecessors))
						{
							this.m_requiredColumnNames.Add(this.m_ganttFields.Predecessors);
						}
					}
					if (this.HierarchyEnabled)
					{
						this.m_requiredColumnNames.Add(this.m_hierarchyFields.Order);
					}
				}
				return this.m_requiredColumnNames;
			}
		}

		// Token: 0x0601204B RID: 73803 RVA: 0x006F044C File Offset: 0x006EE64C
		private GridSerializer GenerateGridSerializer()
		{
			if (this.DataSource != null)
			{
				this.NormalizeDateFields();
				this.NormalizeLookupFields();
				this.NormalizeMultiChoiceFields();
				this.NormalizeUrlFields();
				this.NormalizeUserFields();
			}
			this.PopulateGridFields();
			this.AddEditField();
			this.AddContentTypeIdField();
			if (this.m_bSharePointGrid)
			{
				FieldOrderCollection fieldOrderCollection;
				FieldOrderCollection fieldOrderCollection2;
				bool flag;
				this.GetSortAndFilterViewInfo(out fieldOrderCollection, out fieldOrderCollection2, out flag);
				GridSerializer gridSerializer = new GridSerializer(this.SerializeMode, this.DataSource, "ID", fieldOrderCollection, this.m_gridFields.Values, this.m_gridColumns);
				gridSerializer.EnableAutoFilterEntryGeneration = true;
				gridSerializer.EnableMinimalMode(this.DataSourceItemCollection.Count, 0);
				gridSerializer.SharePointGrid = true;
				this.RegisterLookupTables(gridSerializer);
				if (this.DataSource != null)
				{
					this.DataSource.Columns.Add(gridSerializer.GridRowStyleIdColumnName, typeof(object));
					string text = this.DetermineSPOutlinedField();
					if (!string.IsNullOrEmpty(text))
					{
						if (fieldOrderCollection2 != null)
						{
							gridSerializer.EnableGrouping(fieldOrderCollection2, null, new object[] { SPGridSerializerGenerator.BarStyle.Summary }, new PopulateGroupingRows(new SPGridSerializerGenerator.GroupingRowPopulator(gridSerializer, this.m_view, this.m_list, text).Populate), text, false);
							if (flag)
							{
								gridSerializer.SetHierarchyStateExpandedToLevel(0U);
							}
						}
						else if (this.HierarchyEnabled)
						{
							gridSerializer.EnableHierarchyWithExplicitFilter<SPGridSerializerGenerator.HierarchyTaskExtraInfo>(this.GetUnfilteredHierarchyTable(fieldOrderCollection, gridSerializer), this.m_hierarchyFields.ParentID, text, true, HierarchyValidationMode.ThrowOnInvalidSet, this.GetFilteredTable());
						}
					}
				}
				int num = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "PageFirstRow");
				int num2 = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "PageLastRow");
				if (num == 0 && num2 == 0)
				{
					num = 1;
				}
				if (num != 0)
				{
					num2 = num + this.DataSourceItemCollection.Count - 1;
				}
				if (num2 != 0)
				{
					num = num2 - this.DataSourceItemCollection.Count + 1;
				}
				gridSerializer.AdditionalParams["first"] = num;
				gridSerializer.AdditionalParams["last"] = num2;
				if (this.DataSourceItemCollection.PreviousPage != null)
				{
					gridSerializer.AdditionalParams["prevHref"] = this.DataSourceItemCollection.PreviousPage.PagingInfo;
				}
				gridSerializer.AdditionalParams["nextHref"] = ((this.DataSourceItemCollection.ListItemCollectionPosition == null) ? string.Empty : this.DataSourceItemCollection.ListItemCollectionPosition.PagingInfo);
				return gridSerializer;
			}
			this.AddFolderLinkField();
			FieldOrderCollection fieldOrderCollection3;
			FieldOrderCollection fieldOrderCollection4;
			bool flag2;
			this.GetSortAndFilterViewInfo(out fieldOrderCollection3, out fieldOrderCollection4, out flag2);
			GridSerializer gridSerializer2 = new GridSerializer(this.SerializeMode, this.DataSource, "ID", fieldOrderCollection3, this.m_gridFields.Values, this.m_gridColumns);
			gridSerializer2.EnableMinimalMode(this.DataSourceItemCollection.Count, 0);
			this.RegisterLookupTables(gridSerializer2);
			if (this.DataSource != null)
			{
				this.DataSource.Columns.Add(gridSerializer2.GanttBarStyleIdsColumnName, typeof(SPGridSerializerGenerator.BarStyle));
			}
			gridSerializer2.EnableGantt(this.GetEarliestDateInList(), this.GetLatestDateInList(), SPGridSerializerGenerator.CreateAndAssignGanttStyles(), this.m_ganttFields.Predecessors);
			if (fieldOrderCollection4 != null && this.DataSource != null)
			{
				this.DataSource.Columns.Add(gridSerializer2.GridRowStyleIdColumnName, typeof(object));
				gridSerializer2.EnableGrouping(fieldOrderCollection4, null, new object[] { SPGridSerializerGenerator.BarStyle.Summary }, new PopulateGroupingRows(new SPGridSerializerGenerator.GroupingRowPopulator(gridSerializer2, this.m_view, this.m_list, this.m_ganttFields.Title).Populate), this.m_ganttFields.Title, false);
				if (flag2)
				{
					gridSerializer2.SetHierarchyStateExpandedToLevel(0U);
				}
			}
			SPGridSerializerGenerator.SetAutoFilterState(gridSerializer2);
			if (this.HierarchyEnabled)
			{
				gridSerializer2.PagingFilter = this.PagingFilter;
				if (!gridSerializer2.IsGroupingEnabled)
				{
					gridSerializer2.EnableHierarchyWithExplicitFilter<SPGridSerializerGenerator.HierarchyTaskExtraInfo>(this.GetUnfilteredHierarchyTable(fieldOrderCollection3, gridSerializer2), this.m_hierarchyFields.ParentID, this.m_ganttFields.Title, true, HierarchyValidationMode.ThrowOnInvalidSet, this.GetFilteredTable());
				}
			}
			return gridSerializer2;
		}

		// Token: 0x0601204C RID: 73804 RVA: 0x006F0830 File Offset: 0x006EEA30
		private string DetermineSPOutlinedField()
		{
			if (this.m_ganttFields != null)
			{
				return this.m_ganttFields.Title;
			}
			string[] array = new string[] { "LinkTitle", "LinkTitleNoMenu", "Title", "SelectTitle" };
			foreach (string text in array)
			{
				if (this.m_gridFields.ContainsKey(text))
				{
					return text;
				}
			}
			foreach (GridField gridField in this.m_gridFields.Values)
			{
				if (gridField.SerializeLocalizedValue && gridField.Localizer != null && this.DataSource.Columns.Contains(gridField.FieldKey))
				{
					return gridField.FieldKey;
				}
			}
			return null;
		}

		// Token: 0x0601204D RID: 73805 RVA: 0x006F0928 File Offset: 0x006EEB28
		private DataTable GetFilteredTable()
		{
			DataTable dataTable;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPGridSerializerGenerator.GetFilteredItems web: {0} and list: {1}", new object[]
			{
				this.m_web.ID.ToString(),
				this.m_list.ID.ToString()
			})))
			{
				bool flag = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FilterField1")) || !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FilterFields1"));
				if (!flag && !string.IsNullOrEmpty(this.m_view.Query))
				{
					XDocument xdocument = XDocument.Parse("<Query>" + this.m_view.Query + "</Query>");
					if (xdocument.Descendants("Where").Count<XElement>() > 0)
					{
						flag = true;
					}
				}
				if (flag)
				{
					SPQuery spquery;
					if (this.m_list.queryForHierarchy == null)
					{
						spquery = new SPQuery(this.m_view);
						spquery.ViewFields = new QueryViewFieldsHandler(null)
						{
							ViewFieldNames = { "ID" }
						}.ComplementViewFields();
					}
					else
					{
						spquery = new SPQuery(this.m_list.queryForHierarchy);
						spquery.Query = this.m_view.Query;
					}
					spquery.RowLimit = 2147483647U;
					Dictionary<string, FilterOperation> filterOperationsFromUrl = this.m_list.GetFilterOperationsFromUrl(HttpContext.Current.Request.QueryString);
					XmlElement xmlElement = SPDataSourceView.ModifyQueryForMultipleFilters(this.m_list, "<View><Query>" + spquery.Query + "</Query></View>", filterOperationsFromUrl);
					if (xmlElement != null)
					{
						spquery.Query = xmlElement.SelectSingleNode("Query").InnerXml;
					}
					else
					{
						string text = DataFormWebPart.ApplyFilterToSelectCommandHelper("<View><Query>" + spquery.Query + "</Query></View>", filterOperationsFromUrl, false, null, this.m_list);
						if (!string.IsNullOrEmpty(text))
						{
							XmlDocument xmlDocument = new XmlDocument();
							xmlDocument.Load(XmlReader.Create(new StringReader(text)));
							spquery.Query = xmlDocument.SelectSingleNode("View").SelectSingleNode("Query").InnerXml;
						}
					}
					SPListItemCollection items = this.m_list.GetItems(spquery);
					DataTable dataTableCore = items.GetDataTableCore(DataTableFetchOptions.ForGridSerializer);
					this.m_list.filteredItemsForHierarchy = items;
					dataTable = dataTableCore;
				}
				else
				{
					dataTable = this.DataSource;
				}
			}
			return dataTable;
		}

		// Token: 0x0601204E RID: 73806 RVA: 0x006F0BD8 File Offset: 0x006EEDD8
		private DataTable GetUnfilteredHierarchyTable(FieldOrderCollection sortInfo, GridSerializer gds)
		{
			DataTable dataTable2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPGridSerializerGenerator.GetUnfilteredHierarchyTable web: {0} and list: {1}", new object[]
			{
				this.m_web.ID.ToString(),
				this.m_list.ID.ToString()
			})))
			{
				DataRow[] array = this.DataSource.Select(null, string.Join(",", sortInfo.Select<FieldOrder, string>((FieldOrder field) => field.FieldKey + (field.IsDescending ? " DESC" : string.Empty))));
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				DataColumn dataColumn = this.DataSource.Columns["ID"];
				int num = 1;
				foreach (DataRow dataRow in array)
				{
					dictionary[(int)dataRow[dataColumn]] = num++;
				}
				DataTable dataTable = new DataTable
				{
					Locale = CultureInfo.InvariantCulture
				};
				dataTable.Columns.Add("Key", typeof(int));
				dataTable.Columns.Add("Parent", typeof(int));
				dataTable.Columns.Add("Tag", typeof(object));
				dataTable.Rows.Add(new object[]
				{
					0,
					DBNull.Value,
					DBNull.Value
				});
				foreach (DataRow dataRow2 in array)
				{
					int lookupId = new SPFieldLookupValue((string)dataRow2[this.m_hierarchyFields.ParentID]).LookupId;
					int num2 = 0;
					if (lookupId != 0)
					{
						if (dictionary.ContainsKey(lookupId))
						{
							num2 = dictionary[lookupId];
						}
						else
						{
							gds.AdditionalParams["missingParentLinks"] = true;
						}
					}
					dataTable.Rows.Add(new object[]
					{
						(int)dataRow2["ID"],
						num2,
						new SPGridSerializerGenerator.HierarchyTaskExtraInfo
						{
							Order = (double)dataRow2[this.m_hierarchyFields.Order]
						}
					});
				}
				dataTable2 = dataTable;
			}
			return dataTable2;
		}

		// Token: 0x170057C3 RID: 22467
		// (get) Token: 0x0601204F RID: 73807 RVA: 0x006F0E7C File Offset: 0x006EF07C
		private Dictionary<int, int> IdToIndexMap
		{
			get
			{
				if (this.m_idToIndexMap == null)
				{
					this.m_idToIndexMap = new Dictionary<int, int>();
					for (int i = 0; i < this.DataSourceItemCollection.Count; i++)
					{
						this.m_idToIndexMap[this.DataSourceItemCollection[i].ID] = i;
					}
				}
				return this.m_idToIndexMap;
			}
		}

		// Token: 0x170057C4 RID: 22468
		// (get) Token: 0x06012050 RID: 73808 RVA: 0x006F0ED5 File Offset: 0x006EF0D5
		// (set) Token: 0x06012051 RID: 73809 RVA: 0x006F0EDD File Offset: 0x006EF0DD
		public SPListItemCollection DataSourceItemCollection { get; set; }

		// Token: 0x06012052 RID: 73810 RVA: 0x006F0EE8 File Offset: 0x006EF0E8
		internal GridSerializer CreateGridSerializer()
		{
			if (!this.m_bSharePointGrid)
			{
				if (this.DataSourceItemCollection == null)
				{
					this.DataSourceItemCollection = this.m_list.GetItems(this.m_view);
				}
				if (this.DataSourceItemCollection != null && this.DataSource == null)
				{
					this.DataSource = this.DataSourceItemCollection.GetDataTableCore(DataTableFetchOptions.ForGridSerializer);
				}
			}
			GridSerializer gridSerializer = this.GenerateGridSerializer();
			gridSerializer.FilterState = this.FilterState;
			return gridSerializer;
		}

		// Token: 0x06012053 RID: 73811 RVA: 0x006F0F54 File Offset: 0x006EF154
		private DateTime GetEarliestDateInList()
		{
			if (this.DataSource == null)
			{
				return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.Subtract(new TimeSpan(14, 0, 0, 0)));
			}
			return SPGridSerializerGenerator.GetMinDate(this.DataSource.Compute("Min(" + this.m_ganttFields.StartDate + ")", "") as DateTime?, this.DataSource.Compute("Min(" + this.m_ganttFields.EndDate + ")", "") as DateTime?);
		}

		// Token: 0x06012054 RID: 73812 RVA: 0x006F1004 File Offset: 0x006EF204
		private DateTime GetLatestDateInList()
		{
			if (this.DataSource == null)
			{
				return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.Add(new TimeSpan(14, 0, 0, 0)));
			}
			return SPGridSerializerGenerator.GetMaxDate(this.DataSource.Compute("Max(" + this.m_ganttFields.StartDate + ")", "") as DateTime?, this.DataSource.Compute("Max(" + this.m_ganttFields.EndDate + ")", "") as DateTime?);
		}

		// Token: 0x06012055 RID: 73813 RVA: 0x006F10B4 File Offset: 0x006EF2B4
		private static DateTime GetMinDate(DateTime? dt1, DateTime? dt2)
		{
			if (dt1 != null && dt2 == null)
			{
				return dt1.Value;
			}
			if (dt1 == null && dt2 != null)
			{
				return dt2.Value;
			}
			if (dt1 == null || dt2 == null)
			{
				return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.Subtract(new TimeSpan(14, 0, 0, 0)));
			}
			if (dt1.Value.CompareTo(dt2.Value) >= 0)
			{
				return dt2.Value;
			}
			return dt1.Value;
		}

		// Token: 0x06012056 RID: 73814 RVA: 0x006F1160 File Offset: 0x006EF360
		private static DateTime GetMaxDate(DateTime? dt1, DateTime? dt2)
		{
			if (dt1 != null && dt2 == null)
			{
				return dt1.Value;
			}
			if (dt1 == null && dt2 != null)
			{
				return dt2.Value;
			}
			if (dt1 == null || dt2 == null)
			{
				return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.Add(new TimeSpan(14, 0, 0, 0)));
			}
			if (dt1.Value.CompareTo(dt2.Value) <= 0)
			{
				return dt2.Value;
			}
			return dt1.Value;
		}

		// Token: 0x06012057 RID: 73815 RVA: 0x006F120C File Offset: 0x006EF40C
		private static GanttStyleInfo CreateAndAssignGanttStyles()
		{
			GanttStyleInfo ganttStyleInfo = new GanttStyleInfo();
			ganttStyleInfo.AddBarStyle(new GanttBarStyle(SPGridSerializerGenerator.BarStyle.Summary, BarShape.TopHalf, Color.Black, BarPattern.Solid, BarEndShape.HomePlateDown, Color.Black, BarShapePattern.Filled, BarEndShape.HomePlateDown, Color.Black, BarShapePattern.Filled, null, null, 1));
			ganttStyleInfo.AddBarStyle(new GanttBarStyle(SPGridSerializerGenerator.BarStyle.Standard, BarShape.Full, Color.FromArgb(19, 154, 161), BarPattern.Solid, BarEndShape.OpenBracket, Color.Black, BarShapePattern.Filled, BarEndShape.CloseBracket, Color.Black, BarShapePattern.Filled, null, null, 1));
			ganttStyleInfo.AddBarStyle(new GanttBarStyle(SPGridSerializerGenerator.BarStyle.Milestone, BarShape.None, Color.Black, BarPattern.Solid, BarEndShape.None, Color.Black, BarShapePattern.Filled, BarEndShape.Diamond, Color.FromArgb(19, 154, 161), BarShapePattern.Filled, null, null, 1));
			ganttStyleInfo.AddBarStyle(new GanttBarStyle(SPGridSerializerGenerator.BarStyle.PctComplete, BarShape.MidHalf, Color.Black, BarPattern.Solid, BarEndShape.None, Color.Black, BarShapePattern.Filled, BarEndShape.None, Color.Black, BarShapePattern.Filled, null, null, 0));
			return ganttStyleInfo;
		}

		// Token: 0x06012058 RID: 73816 RVA: 0x006F136C File Offset: 0x006EF56C
		private void GetSortAndFilterViewInfo(out FieldOrderCollection sortInfo, out FieldOrderCollection groupInfo, out bool collapseGrouping)
		{
			FieldOrderCollection fieldOrderCollection;
			groupInfo = (fieldOrderCollection = null);
			sortInfo = fieldOrderCollection;
			collapseGrouping = false;
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Query>" + this.m_view.Query + "</Query>"));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.LocalName.Equals("GroupBy", StringComparison.OrdinalIgnoreCase))
				{
					string attribute = xmlTextReader.GetAttribute("Collapse");
					collapseGrouping = attribute != null && attribute.Equals("true", StringComparison.OrdinalIgnoreCase);
					groupInfo = SPGridSerializerGenerator.ReadXmlFieldRefs(xmlTextReader);
				}
				if ((!this.m_bSharePointGrid || this.HierarchyEnabled) && xmlTextReader.LocalName.Equals("OrderBy", StringComparison.OrdinalIgnoreCase))
				{
					sortInfo = SPGridSerializerGenerator.ReadXmlFieldRefs(xmlTextReader);
				}
			}
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SortField");
			bool flag = SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "SortDir", "DESC", StringComparison.OrdinalIgnoreCase);
			if (!string.IsNullOrEmpty(value))
			{
				sortInfo = new FieldOrderCollection
				{
					new FieldOrder(value, flag)
				};
			}
			if (sortInfo == null)
			{
				if (this.HierarchyEnabled)
				{
					sortInfo = new FieldOrderCollection
					{
						new FieldOrder(this.m_hierarchyFields.Order, false)
					};
				}
				else if (this.m_bSharePointGrid)
				{
					sortInfo = new FieldOrderCollection();
				}
				else
				{
					sortInfo = new FieldOrderCollection
					{
						new FieldOrder("ID", false)
					};
				}
			}
			else
			{
				sortInfo = new FieldOrderCollection(sortInfo.Select<FieldOrder, FieldOrder>(delegate(FieldOrder fieldOrder)
				{
					string text = fieldOrder.FieldKey;
					if (text.Equals("LinkTitle", StringComparison.OrdinalIgnoreCase) || text.Equals("LinkTitleNoMenu", StringComparison.OrdinalIgnoreCase) || text.Equals("Title", StringComparison.OrdinalIgnoreCase) || text.Equals("SelectTitle", StringComparison.OrdinalIgnoreCase))
					{
						text = "Title";
					}
					return new FieldOrder(text, fieldOrder.IsDescending);
				}));
			}
			if (!this.m_bSharePointGrid && ((sortInfo != null && sortInfo.Any<FieldOrder>((FieldOrder fo) => !this.m_gridFields.ContainsKey(fo.FieldKey))) || (groupInfo != null && groupInfo.Any<FieldOrder>((FieldOrder fo) => !this.m_gridFields.ContainsKey(fo.FieldKey)))))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "GanttFieldNotInView", new object[0]));
			}
		}

		// Token: 0x06012059 RID: 73817 RVA: 0x006F1554 File Offset: 0x006EF754
		private static FieldOrderCollection ReadXmlFieldRefs(XmlTextReader rdr)
		{
			FieldOrderCollection fieldOrderCollection = new FieldOrderCollection();
			while (rdr.Read() && rdr.LocalName.Equals("FieldRef", StringComparison.OrdinalIgnoreCase))
			{
				string attribute = rdr.GetAttribute("Name");
				bool flag = rdr.GetAttribute("Ascending") == "FALSE";
				fieldOrderCollection.Add(new FieldOrder(attribute, flag));
			}
			return fieldOrderCollection;
		}

		// Token: 0x0601205A RID: 73818 RVA: 0x006F15B4 File Offset: 0x006EF7B4
		public string BuildPagingString(string qualifier)
		{
			int num = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "PageFirstRow");
			int num2 = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "PageLastRow");
			if (num == 0 && num2 == 0)
			{
				num = 1;
			}
			if (num != 0)
			{
				num2 = num + this.DataSourceItemCollection.Count - 1;
			}
			if (num2 != 0)
			{
				num = num2 - this.DataSourceItemCollection.Count + 1;
			}
			string text = (this.m_web.ServerRelativeUrl.Trim(new char[] { '/' }) + "/" + this.m_view.Url.Trim(new char[] { '/' })).Trim(new char[] { '/' });
			string text2 = ((num > 1 && this.DataSourceItemCollection.PreviousPage != null) ? string.Format(CultureInfo.InvariantCulture, "<td><a href='javascript:' onclick='javascript:SubmitFormPost(\"/{0}?{1}&PageLastRow={2}\")'><img src='/" + SPUtility.ContextLayoutsFolder + "/{3}/images/{4}' border='0' alt='{5}'/></a></td>", new object[]
			{
				text,
				this.DataSourceItemCollection.PreviousPage.PagingInfo,
				num - 1,
				this.m_web.Language,
				"prev.gif",
				SPResource.GetString("multipagesPreviousPage", new object[0])
			}) : string.Empty);
			string text3 = ((this.DataSourceItemCollection.Count > 0) ? string.Format(CultureInfo.InvariantCulture, "<td class='ms-paging' nowrap='nowrap'>{0}\u00a0-\u00a0{1}</td>", new object[] { num, num2 }) : string.Empty);
			string text4 = ((this.DataSourceItemCollection.ListItemCollectionPosition != null) ? string.Format(CultureInfo.InvariantCulture, "<td><a href='javascript:' onclick='javascript:SubmitFormPost(\"/{0}?{1}&PageFirstRow={2}\")'><img src='/" + SPUtility.ContextLayoutsFolder + "/{3}/images/{4}' border='0' alt='{5}'/></a></td>", new object[]
			{
				text,
				this.DataSourceItemCollection.ListItemCollectionPosition.PagingInfo,
				num2 + 1,
				this.m_web.Language,
				"next.gif",
				SPResource.GetString("multipagesNextPage", new object[0])
			}) : string.Empty);
			if (!string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(text4))
			{
				return string.Format(CultureInfo.InvariantCulture, string.Concat(new string[]
				{
					"<table width='100%' border='0' cellpadding='0' cellspacing='0' class='ms-bottompaging'><tr><td class='ms-bottompagingline1'><img src='/",
					SPUtility.ContextLayoutsFolder,
					"/images/blank.gif' width='1' height='1' alt=''></td></tr><tr><td class='ms-bottompagingline2'><img src='/",
					SPUtility.ContextLayoutsFolder,
					"/images/blank.gif' width='1' height='1' alt=''></td></tr><tr><td class='ms-vb' id='bottomPagingCell{0}' align='center'><table><tr>{1}{2}{3}</tr></table></td></tr><tr><td class='ms-bottompagingline3'><img src='/",
					SPUtility.ContextLayoutsFolder,
					"/images/blank.gif' width='1' height='1' alt=''></td></tr></table>"
				}), new object[] { qualifier, text2, text3, text4 });
			}
			return string.Empty;
		}

		// Token: 0x0400BC23 RID: 48163
		private const int NowDateDiff = 14;

		// Token: 0x0400BC24 RID: 48164
		private static readonly HashSet<SPFieldType> readOnlyFieldTypes = new HashSet<SPFieldType>(new SPFieldType[]
		{
			SPFieldType.AllDayEvent,
			SPFieldType.Attachments,
			SPFieldType.Calculated,
			SPFieldType.Computed,
			SPFieldType.Counter,
			SPFieldType.CrossProjectLink,
			SPFieldType.Geolocation,
			SPFieldType.Recurrence
		});

		// Token: 0x0400BC25 RID: 48165
		public IDictionary<string, string> FilterState = new Dictionary<string, string>();

		// Token: 0x0400BC26 RID: 48166
		private SPView m_view;

		// Token: 0x0400BC27 RID: 48167
		private SPList m_list;

		// Token: 0x0400BC28 RID: 48168
		private SPWeb m_web;

		// Token: 0x0400BC29 RID: 48169
		private bool m_bSharePointGrid;

		// Token: 0x0400BC2A RID: 48170
		private GanttIntrinsicFields m_ganttFields;

		// Token: 0x0400BC2B RID: 48171
		private HierarchyIntrinsicFields m_hierarchyFields;

		// Token: 0x0400BC2C RID: 48172
		private IDictionary<string, GridField> m_gridFields;

		// Token: 0x0400BC2D RID: 48173
		private IList<GridColumn> m_gridColumns;

		// Token: 0x0400BC2E RID: 48174
		private IList<LookupTypeInfo> m_choiceFields;

		// Token: 0x0400BC2F RID: 48175
		private IDictionary<string, object> m_customFieldInfo;

		// Token: 0x0400BC30 RID: 48176
		private SPGridHelper.ViewFieldFilter m_viewFields;

		// Token: 0x0400BC31 RID: 48177
		private Dictionary<string, Dictionary<int, object>> m_fullFieldValueCache = new Dictionary<string, Dictionary<int, object>>();

		// Token: 0x0400BC32 RID: 48178
		private HashSet<string> m_requiredColumnNames;

		// Token: 0x0400BC33 RID: 48179
		private Dictionary<int, int> m_idToIndexMap;

		// Token: 0x02001C6E RID: 7278
		private class GroupingRowPopulator
		{
			// Token: 0x06012073 RID: 73843 RVA: 0x006F18D8 File Offset: 0x006EFAD8
			public GroupingRowPopulator(GridSerializer serializer, SPView spView, SPList spList, string taskTitleColumnName)
			{
				Dictionary<string, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator> dictionary = new Dictionary<string, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator>();
				dictionary.Add("MAX", new SPGridSerializerGenerator.GroupingRowPopulator.SimpleAggregator((double accum, double next) => Math.Max(accum, next), true));
				dictionary.Add("MIN", new SPGridSerializerGenerator.GroupingRowPopulator.SimpleAggregator((double accum, double next) => Math.Min(accum, next), true));
				dictionary.Add("SUM", new SPGridSerializerGenerator.GroupingRowPopulator.SimpleAggregator((double accum, double next) => accum + next, false));
				dictionary.Add("AVG", new SPGridSerializerGenerator.GroupingRowPopulator.AverageAggregator());
				dictionary.Add("COUNT", new SPGridSerializerGenerator.GroupingRowPopulator.CountAggregator());
				dictionary.Add("VAR", new SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator());
				dictionary.Add("STDEV", new SPGridSerializerGenerator.GroupingRowPopulator.StdDevAggregator());
				this.m_aggregatorMap = dictionary;
				base..ctor();
				this.m_serializer = serializer;
				this.m_spView = spView;
				this.m_spList = spList;
				this.m_taskTitleColumnName = taskTitleColumnName;
			}

			// Token: 0x06012074 RID: 73844 RVA: 0x006F19E8 File Offset: 0x006EFBE8
			public void Populate(IEnumerable<GroupingNode> nodes)
			{
				SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider groupingNodeDataProvider = new SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider(nodes);
				foreach (GroupingNode groupingNode in nodes)
				{
					GroupBy groupBy = groupingNode.Criteria[groupingNode.Criteria.Count - 1];
					groupingNode.Row[this.m_taskTitleColumnName] = this.m_spList.Fields.GetFieldByInternalName(groupBy.FieldKey).Title + ": " + this.m_serializer.LocalizeField(groupingNode.Row, this.m_serializer.GridFieldMap[groupBy.FieldKey], groupBy.DataValue);
					foreach (string text in this.m_serializer.GridColumns.SelectMany<GridColumn, string>((GridColumn col) => col.FieldKeys))
					{
						SPField fieldByInternalName = this.m_spList.Fields.GetFieldByInternalName(text);
						string aggregationString = this.m_spView.GetAggregationString(fieldByInternalName.InternalName);
						SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator hierarchyAggregator;
						SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter objectDoubleConverter;
						if (!string.IsNullOrEmpty(aggregationString) && this.m_aggregatorMap.TryGetValue(aggregationString, out hierarchyAggregator) && SPGridSerializerGenerator.GroupingRowPopulator.s_dataConverters.TryGetValue(fieldByInternalName.FieldValueType, out objectDoubleConverter))
						{
							groupingNode.Row[text] = hierarchyAggregator.Aggregate(objectDoubleConverter, groupingNodeDataProvider, groupingNode.Row["ID"], text) ?? DBNull.Value;
						}
					}
				}
			}

			// Token: 0x0400BC4C RID: 48204
			private GridSerializer m_serializer;

			// Token: 0x0400BC4D RID: 48205
			private SPView m_spView;

			// Token: 0x0400BC4E RID: 48206
			private SPList m_spList;

			// Token: 0x0400BC4F RID: 48207
			private string m_taskTitleColumnName;

			// Token: 0x0400BC50 RID: 48208
			private Dictionary<string, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator> m_aggregatorMap;

			// Token: 0x0400BC51 RID: 48209
			private static readonly Dictionary<Type, SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter> s_dataConverters = new Dictionary<Type, SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter>
			{
				{
					typeof(double),
					new SPGridSerializerGenerator.GroupingRowPopulator.DoubleConverter()
				},
				{
					typeof(DateTime),
					new SPGridSerializerGenerator.GroupingRowPopulator.DateTimeConverter()
				}
			};

			// Token: 0x02001C6F RID: 7279
			private interface IHierarchyDataProvider
			{
				// Token: 0x0601207A RID: 73850
				IEnumerable<object> GetChildKeys(object nodeKey);

				// Token: 0x0601207B RID: 73851
				bool HasChildren(object nodeKey);

				// Token: 0x0601207C RID: 73852
				bool IsSummaryRow(object nodeKey);

				// Token: 0x0601207D RID: 73853
				uint GetDescendantCount(object nodeKey, bool includeSummaryNodes, bool includeGroupingNodes);

				// Token: 0x0601207E RID: 73854
				object GetFieldData(object nodeKey, string fieldKey);
			}

			// Token: 0x02001C70 RID: 7280
			private interface IObjectDoubleConverter
			{
				// Token: 0x0601207F RID: 73855
				double? ObjectToDouble(object obj);

				// Token: 0x06012080 RID: 73856
				object DoubleToObject(double? doub);
			}

			// Token: 0x02001C71 RID: 7281
			private interface IHierarchyAggregator
			{
				// Token: 0x06012081 RID: 73857
				object Aggregate(SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter conv, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey);
			}

			// Token: 0x02001C72 RID: 7282
			private class GroupingNodeDataProvider : SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyDataProvider
			{
				// Token: 0x06012082 RID: 73858 RVA: 0x006F1C30 File Offset: 0x006EFE30
				public GroupingNodeDataProvider(IEnumerable<GroupingNode> nodes)
				{
					this.m_index = nodes.SelectMany<GroupingNode, HierarchyNode>((GroupingNode node) => node.Children).ToDictionary<HierarchyNode, object>((HierarchyNode node) => node.Row["ID"]);
					foreach (KeyValuePair<object, HierarchyNode> keyValuePair in nodes.ToDictionary<GroupingNode, object, HierarchyNode>((GroupingNode node) => node.Row["ID"], (GroupingNode node) => node))
					{
						this.m_index[keyValuePair.Key] = keyValuePair.Value;
					}
				}

				// Token: 0x06012083 RID: 73859 RVA: 0x006F1D40 File Offset: 0x006EFF40
				public IEnumerable<object> GetChildKeys(object nodeKey)
				{
					List<HierarchyNode> children = this.m_index[nodeKey].Children;
					if (children == null)
					{
						return new object[0];
					}
					return children.Select<HierarchyNode, object>((HierarchyNode node) => node.Row["ID"]);
				}

				// Token: 0x06012084 RID: 73860 RVA: 0x006F1D8C File Offset: 0x006EFF8C
				public bool HasChildren(object nodeKey)
				{
					List<HierarchyNode> children = this.m_index[nodeKey].Children;
					return children != null && children.Count != 0;
				}

				// Token: 0x06012085 RID: 73861 RVA: 0x006F1DBC File Offset: 0x006EFFBC
				public bool IsSummaryRow(object nodeKey)
				{
					return false;
				}

				// Token: 0x06012086 RID: 73862 RVA: 0x006F1DC0 File Offset: 0x006EFFC0
				public uint GetDescendantCount(object nodeKey, bool includeSummaryNodes, bool includeGroupingNodes)
				{
					SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider.DescCounts descendantCounts = this.GetDescendantCounts(this.m_index[nodeKey]);
					return descendantCounts.Total - (includeSummaryNodes ? 0U : descendantCounts.Summary) - (includeGroupingNodes ? 0U : descendantCounts.Grouping);
				}

				// Token: 0x06012087 RID: 73863 RVA: 0x006F1E00 File Offset: 0x006F0000
				private SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider.DescCounts GetDescendantCounts(HierarchyNode node)
				{
					object obj = node.Row["ID"];
					SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider.DescCounts descCounts;
					if (!this.m_descCountCache.TryGetValue(obj, out descCounts))
					{
						descCounts = (this.m_descCountCache[obj] = new SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider.DescCounts());
						if (node.Children != null)
						{
							descCounts.Total += (uint)node.Children.Count;
							foreach (HierarchyNode hierarchyNode in node.Children)
							{
								if (this.IsSummaryRow(hierarchyNode.Row["ID"]))
								{
									descCounts.Summary += 1U;
								}
								if (hierarchyNode.Children != null)
								{
									descCounts.Grouping += 1U;
									SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider.DescCounts descendantCounts = this.GetDescendantCounts(hierarchyNode);
									descCounts.Total += descendantCounts.Total;
									descCounts.Summary += descendantCounts.Summary;
									descCounts.Grouping += descendantCounts.Grouping;
								}
							}
						}
					}
					return descCounts;
				}

				// Token: 0x06012088 RID: 73864 RVA: 0x006F1F2C File Offset: 0x006F012C
				public object GetFieldData(object nodeKey, string fieldKey)
				{
					return this.m_index[nodeKey].Row[fieldKey];
				}

				// Token: 0x0400BC56 RID: 48214
				private Dictionary<object, HierarchyNode> m_index;

				// Token: 0x0400BC57 RID: 48215
				private Dictionary<object, SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider.DescCounts> m_descCountCache = new Dictionary<object, SPGridSerializerGenerator.GroupingRowPopulator.GroupingNodeDataProvider.DescCounts>();

				// Token: 0x02001C73 RID: 7283
				private class DescCounts
				{
					// Token: 0x170057C5 RID: 22469
					// (get) Token: 0x0601208E RID: 73870 RVA: 0x006F1F45 File Offset: 0x006F0145
					// (set) Token: 0x0601208F RID: 73871 RVA: 0x006F1F4D File Offset: 0x006F014D
					public uint Total { get; set; }

					// Token: 0x170057C6 RID: 22470
					// (get) Token: 0x06012090 RID: 73872 RVA: 0x006F1F56 File Offset: 0x006F0156
					// (set) Token: 0x06012091 RID: 73873 RVA: 0x006F1F5E File Offset: 0x006F015E
					public uint Summary { get; set; }

					// Token: 0x170057C7 RID: 22471
					// (get) Token: 0x06012092 RID: 73874 RVA: 0x006F1F67 File Offset: 0x006F0167
					// (set) Token: 0x06012093 RID: 73875 RVA: 0x006F1F6F File Offset: 0x006F016F
					public uint Grouping { get; set; }
				}
			}

			// Token: 0x02001C74 RID: 7284
			private class DoubleConverter : SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter
			{
				// Token: 0x06012095 RID: 73877 RVA: 0x006F1F80 File Offset: 0x006F0180
				public double? ObjectToDouble(object obj)
				{
					if (obj != null && obj != DBNull.Value)
					{
						return new double?((double)obj);
					}
					return null;
				}

				// Token: 0x06012096 RID: 73878 RVA: 0x006F1FAD File Offset: 0x006F01AD
				public object DoubleToObject(double? doub)
				{
					if (doub != null)
					{
						return doub.Value;
					}
					return null;
				}
			}

			// Token: 0x02001C75 RID: 7285
			private class DateTimeConverter : SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter
			{
				// Token: 0x06012098 RID: 73880 RVA: 0x006F1FD0 File Offset: 0x006F01D0
				public double? ObjectToDouble(object obj)
				{
					if (obj != null && obj != DBNull.Value)
					{
						return new double?(Convert.ToDouble(((DateTime)obj).Ticks));
					}
					return null;
				}

				// Token: 0x06012099 RID: 73881 RVA: 0x006F200A File Offset: 0x006F020A
				public object DoubleToObject(double? doub)
				{
					if (doub != null)
					{
						return new DateTime(Convert.ToInt64(doub.Value));
					}
					return null;
				}
			}

			// Token: 0x02001C76 RID: 7286
			private class SimpleAggregator : SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator
			{
				// Token: 0x0601209B RID: 73883 RVA: 0x006F2035 File Offset: 0x006F0235
				public SimpleAggregator(Func<double, double, double> aggFunc, bool includeSummaries)
				{
					this.m_aggFunc = aggFunc;
					this.m_includeSummaries = includeSummaries;
				}

				// Token: 0x0601209C RID: 73884 RVA: 0x006F20A4 File Offset: 0x006F02A4
				public object Aggregate(SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter conv, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
				{
					IEnumerable<double> enumerable = from childKey in dataProvider.GetChildKeys(nodeKey)
						where this.m_includeSummaries || !dataProvider.IsSummaryRow(childKey)
						select conv.ObjectToDouble(dataProvider.GetFieldData(childKey, fieldKey)) into doub
						where doub != null
						select doub.Value;
					if (!enumerable.Any<double>())
					{
						return null;
					}
					return conv.DoubleToObject(new double?(enumerable.Aggregate<double>(this.m_aggFunc)));
				}

				// Token: 0x0400BC60 RID: 48224
				private Func<double, double, double> m_aggFunc;

				// Token: 0x0400BC61 RID: 48225
				private bool m_includeSummaries;
			}

			// Token: 0x02001C77 RID: 7287
			private class AverageAggregator : SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator
			{
				// Token: 0x0601209F RID: 73887 RVA: 0x006F2204 File Offset: 0x006F0404
				public object Aggregate(SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter conv, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
				{
					IEnumerable<double> enumerable = from doub in (from childKey in dataProvider.GetChildKeys(nodeKey)
							where !dataProvider.IsSummaryRow(childKey)
							select childKey).Select<object, double?>(delegate(object childKey)
						{
							double? num = conv.ObjectToDouble(dataProvider.GetFieldData(childKey, fieldKey));
							double num2 = Math.Max(dataProvider.GetDescendantCount(childKey, false, false), 1U);
							if (num == null)
							{
								return null;
							}
							return new double?(num.GetValueOrDefault() * num2);
						})
						where doub != null
						select doub.Value;
					uint descendantCount = dataProvider.GetDescendantCount(nodeKey, false, false);
					if (!enumerable.Any<double>() || descendantCount == 0U)
					{
						return null;
					}
					return conv.DoubleToObject(new double?(enumerable.Aggregate<double>((double accum, double value) => accum + value) / descendantCount));
				}
			}

			// Token: 0x02001C78 RID: 7288
			private class StdDevAggregator : SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator
			{
				// Token: 0x060120A4 RID: 73892 RVA: 0x006F22FC File Offset: 0x006F04FC
				public object Aggregate(SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter conv, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
				{
					object obj = this.m_varAgg.Aggregate(conv, dataProvider, nodeKey, fieldKey);
					if (obj != null)
					{
						return conv.DoubleToObject(new double?(Math.Sqrt(conv.ObjectToDouble(obj).Value)));
					}
					return null;
				}

				// Token: 0x0400BC67 RID: 48231
				private SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator m_varAgg = new SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator();
			}

			// Token: 0x02001C79 RID: 7289
			private class VarianceAggregator : SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator
			{
				// Token: 0x060120A6 RID: 73894 RVA: 0x006F24C4 File Offset: 0x006F06C4
				public object Aggregate(SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter conv, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
				{
					IEnumerable<SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo> enumerable = from nodeInfo in (from childKey in dataProvider.GetChildKeys(nodeKey)
							where !dataProvider.IsSummaryRow(childKey)
							select childKey).Select<object, SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo>(delegate(object childKey)
						{
							if (dataProvider.HasChildren(childKey))
							{
								SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfoCacheKey nodeInfoCacheKey = new SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfoCacheKey(childKey, fieldKey);
								if (!this.m_nodeInfoCache.ContainsKey(nodeInfoCacheKey))
								{
									return null;
								}
								return this.m_nodeInfoCache[nodeInfoCacheKey];
							}
							else
							{
								double? num = conv.ObjectToDouble(dataProvider.GetFieldData(childKey, fieldKey));
								if (num == null)
								{
									return null;
								}
								SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo nodeInfo3 = new SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo();
								nodeInfo3.Sum = num.Value;
								SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo nodeInfo2 = nodeInfo3;
								double? num2 = num;
								nodeInfo2.SumOfSquares = ((num2 != null) ? new double?(num2.GetValueOrDefault() * num2.GetValueOrDefault()) : null).Value;
								return nodeInfo3;
							}
						})
						where nodeInfo != null
						select nodeInfo;
					uint totalDesc = dataProvider.GetDescendantCount(nodeKey, false, false);
					if (!enumerable.Any<SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo>() || totalDesc == 0U)
					{
						return null;
					}
					return conv.DoubleToObject(new double?(enumerable.Aggregate(new SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo(), delegate(SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo accum, SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo value)
					{
						accum.Sum += value.Sum;
						accum.SumOfSquares += value.SumOfSquares;
						return accum;
					}, delegate(SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo accum)
					{
						this.m_nodeInfoCache[new SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfoCacheKey(nodeKey, fieldKey)] = accum;
						return accum.SumOfSquares / totalDesc - accum.Sum * accum.Sum / (totalDesc * totalDesc);
					})));
				}

				// Token: 0x0400BC68 RID: 48232
				private IDictionary<SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfoCacheKey, SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo> m_nodeInfoCache = new Dictionary<SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfoCacheKey, SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfo>();

				// Token: 0x02001C7A RID: 7290
				private class NodeInfo
				{
					// Token: 0x170057C8 RID: 22472
					// (get) Token: 0x060120AA RID: 73898 RVA: 0x006F25D3 File Offset: 0x006F07D3
					// (set) Token: 0x060120AB RID: 73899 RVA: 0x006F25DB File Offset: 0x006F07DB
					public double Sum { get; set; }

					// Token: 0x170057C9 RID: 22473
					// (get) Token: 0x060120AC RID: 73900 RVA: 0x006F25E4 File Offset: 0x006F07E4
					// (set) Token: 0x060120AD RID: 73901 RVA: 0x006F25EC File Offset: 0x006F07EC
					public double SumOfSquares { get; set; }
				}

				// Token: 0x02001C7B RID: 7291
				private class NodeInfoCacheKey
				{
					// Token: 0x060120AF RID: 73903 RVA: 0x006F25FD File Offset: 0x006F07FD
					public NodeInfoCacheKey(object nodeKey, string fieldKey)
					{
						this.nodeKey = nodeKey;
						this.fieldKey = fieldKey;
					}

					// Token: 0x060120B0 RID: 73904 RVA: 0x006F2614 File Offset: 0x006F0814
					public override bool Equals(object ob)
					{
						SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfoCacheKey nodeInfoCacheKey = ob as SPGridSerializerGenerator.GroupingRowPopulator.VarianceAggregator.NodeInfoCacheKey;
						return nodeInfoCacheKey != null && nodeInfoCacheKey.nodeKey.Equals(this.nodeKey) && nodeInfoCacheKey.fieldKey.Equals(this.fieldKey);
					}

					// Token: 0x060120B1 RID: 73905 RVA: 0x006F2651 File Offset: 0x006F0851
					public override int GetHashCode()
					{
						return this.nodeKey.GetHashCode() ^ this.fieldKey.GetHashCode();
					}

					// Token: 0x0400BC6D RID: 48237
					private object nodeKey;

					// Token: 0x0400BC6E RID: 48238
					private string fieldKey;
				}
			}

			// Token: 0x02001C7C RID: 7292
			private class CountAggregator : SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyAggregator
			{
				// Token: 0x060120B2 RID: 73906 RVA: 0x006F266A File Offset: 0x006F086A
				public object Aggregate(SPGridSerializerGenerator.GroupingRowPopulator.IObjectDoubleConverter conv, SPGridSerializerGenerator.GroupingRowPopulator.IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
				{
					return conv.DoubleToObject(new double?(dataProvider.GetDescendantCount(nodeKey, true, false)));
				}
			}
		}

		// Token: 0x02001C7D RID: 7293
		private class HierarchyTaskExtraInfo : IJsonSerializable
		{
			// Token: 0x170057CA RID: 22474
			// (get) Token: 0x060120B4 RID: 73908 RVA: 0x006F268A File Offset: 0x006F088A
			// (set) Token: 0x060120B5 RID: 73909 RVA: 0x006F2692 File Offset: 0x006F0892
			public double Order { get; set; }

			// Token: 0x060120B6 RID: 73910 RVA: 0x006F269B File Offset: 0x006F089B
			public string ToJson(Serializer s)
			{
				return JsonUtility.SerializeToJsonFromProperties(s, this);
			}
		}

		// Token: 0x02001C7E RID: 7294
		private enum BarStyle
		{
			// Token: 0x0400BC71 RID: 48241
			Summary,
			// Token: 0x0400BC72 RID: 48242
			Standard,
			// Token: 0x0400BC73 RID: 48243
			Milestone,
			// Token: 0x0400BC74 RID: 48244
			PctComplete
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Schema;

[DesignerCategory("code")]
[HelpKeyword("vs.data.DataSet")]
[Serializable]
[ToolboxItem(true)]
[XmlRoot("ReportingResourceDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingResourceDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ResourceDataRowChangeEventHandler(object sender, ResourceDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ResourceDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnResourceUID;

		private DataColumn columnResourceName;

		private DataColumn columnResourceStandardRate;

		private DataColumn columnResourceOvertimeRate;

		private DataColumn columnResourceStatusUID;

		private DataColumn columnResourceCode;

		private DataColumn columnResourceCostPerUse;

		private DataColumn columnResourceEmailAddress;

		private DataColumn columnResourceInitials;

		private DataColumn columnResourceMaterialLabel;

		private DataColumn columnResourceType;

		private DataColumn columnResourceGroup;

		private DataColumn columnResourceMaxUnits;

		private DataColumn columnResourceBookingType;

		private DataColumn columnResourceTimesheetManagerUID;

		private DataColumn columnResourceEarliestAvailableFrom;

		private DataColumn columnResourceLatestAvailableTo;

		private DataColumn columnResourceCanLevel;

		private DataColumn columnResourceHyperlink;

		private DataColumn columnResourceHyperlinkHref;

		private DataColumn columnResourceNTAccount;

		private DataColumn columnResourceIsActive;

		private DataColumn columnResourceIsGeneric;

		private DataColumn columnResourceIsTeam;

		private DataColumn columnResourceBaseCalendar;

		private DataColumn columnResourceWorkgroup;

		private DataColumn columnResourceClientUniqueId;

		private DataColumn columnResourceCostCenter;

		private DataColumn columnResourceCreatedRevisionCounter;

		private DataColumn columnResourceModifiedRevisionCounter;

		private DataColumn columnResourceCreatedDate;

		private DataColumn columnResourceModifiedDate;

		private DataColumn columnResourceRequiresEngagements;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceUIDColumn => columnResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceNameColumn => columnResourceName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceStandardRateColumn => columnResourceStandardRate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceOvertimeRateColumn => columnResourceOvertimeRate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceStatusUIDColumn => columnResourceStatusUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceCodeColumn => columnResourceCode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceCostPerUseColumn => columnResourceCostPerUse;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceEmailAddressColumn => columnResourceEmailAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceInitialsColumn => columnResourceInitials;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceMaterialLabelColumn => columnResourceMaterialLabel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceTypeColumn => columnResourceType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceGroupColumn => columnResourceGroup;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceMaxUnitsColumn => columnResourceMaxUnits;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceBookingTypeColumn => columnResourceBookingType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceTimesheetManagerUIDColumn => columnResourceTimesheetManagerUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceEarliestAvailableFromColumn => columnResourceEarliestAvailableFrom;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceLatestAvailableToColumn => columnResourceLatestAvailableTo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceCanLevelColumn => columnResourceCanLevel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceHyperlinkColumn => columnResourceHyperlink;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceHyperlinkHrefColumn => columnResourceHyperlinkHref;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceNTAccountColumn => columnResourceNTAccount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceIsActiveColumn => columnResourceIsActive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceIsGenericColumn => columnResourceIsGeneric;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceIsTeamColumn => columnResourceIsTeam;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceBaseCalendarColumn => columnResourceBaseCalendar;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceWorkgroupColumn => columnResourceWorkgroup;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceClientUniqueIdColumn => columnResourceClientUniqueId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceCostCenterColumn => columnResourceCostCenter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceCreatedRevisionCounterColumn => columnResourceCreatedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceModifiedRevisionCounterColumn => columnResourceModifiedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceCreatedDateColumn => columnResourceCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceModifiedDateColumn => columnResourceModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceRequiresEngagementsColumn => columnResourceRequiresEngagements;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDataRow this[int index] => (ResourceDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceDataRowChangeEventHandler ResourceDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceDataRowChangeEventHandler ResourceDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceDataRowChangeEventHandler ResourceDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ResourceDataRowChangeEventHandler ResourceDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDataDataTable()
		{
			base.TableName = "ResourceData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceDataDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected ResourceDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddResourceDataRow(ResourceDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDataRow AddResourceDataRow(Guid ResourceUID, string ResourceName, decimal ResourceStandardRate, decimal ResourceOvertimeRate, Guid ResourceStatusUID, string ResourceCode, decimal ResourceCostPerUse, string ResourceEmailAddress, string ResourceInitials, string ResourceMaterialLabel, short ResourceType, string ResourceGroup, decimal ResourceMaxUnits, byte ResourceBookingType, Guid ResourceTimesheetManagerUID, DateTime ResourceEarliestAvailableFrom, DateTime ResourceLatestAvailableTo, bool ResourceCanLevel, string ResourceHyperlink, string ResourceHyperlinkHref, string ResourceNTAccount, bool ResourceIsActive, bool ResourceIsGeneric, bool ResourceIsTeam, string ResourceBaseCalendar, short ResourceWorkgroup, int ResourceClientUniqueId, string ResourceCostCenter, int ResourceCreatedRevisionCounter, int ResourceModifiedRevisionCounter, DateTime ResourceCreatedDate, DateTime ResourceModifiedDate, bool ResourceRequiresEngagements)
		{
			ResourceDataRow resourceDataRow = (ResourceDataRow)NewRow();
			object[] itemArray = new object[33]
			{
				ResourceUID, ResourceName, ResourceStandardRate, ResourceOvertimeRate, ResourceStatusUID, ResourceCode, ResourceCostPerUse, ResourceEmailAddress, ResourceInitials, ResourceMaterialLabel,
				ResourceType, ResourceGroup, ResourceMaxUnits, ResourceBookingType, ResourceTimesheetManagerUID, ResourceEarliestAvailableFrom, ResourceLatestAvailableTo, ResourceCanLevel, ResourceHyperlink, ResourceHyperlinkHref,
				ResourceNTAccount, ResourceIsActive, ResourceIsGeneric, ResourceIsTeam, ResourceBaseCalendar, ResourceWorkgroup, ResourceClientUniqueId, ResourceCostCenter, ResourceCreatedRevisionCounter, ResourceModifiedRevisionCounter,
				ResourceCreatedDate, ResourceModifiedDate, ResourceRequiresEngagements
			};
			resourceDataRow.ItemArray = itemArray;
			base.Rows.Add(resourceDataRow);
			return resourceDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDataRow FindByResourceUID(Guid ResourceUID)
		{
			return (ResourceDataRow)base.Rows.Find(new object[1] { ResourceUID });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			ResourceDataDataTable resourceDataDataTable = (ResourceDataDataTable)base.Clone();
			resourceDataDataTable.InitVars();
			return resourceDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ResourceDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnResourceUID = base.Columns["ResourceUID"];
			columnResourceName = base.Columns["ResourceName"];
			columnResourceStandardRate = base.Columns["ResourceStandardRate"];
			columnResourceOvertimeRate = base.Columns["ResourceOvertimeRate"];
			columnResourceStatusUID = base.Columns["ResourceStatusUID"];
			columnResourceCode = base.Columns["ResourceCode"];
			columnResourceCostPerUse = base.Columns["ResourceCostPerUse"];
			columnResourceEmailAddress = base.Columns["ResourceEmailAddress"];
			columnResourceInitials = base.Columns["ResourceInitials"];
			columnResourceMaterialLabel = base.Columns["ResourceMaterialLabel"];
			columnResourceType = base.Columns["ResourceType"];
			columnResourceGroup = base.Columns["ResourceGroup"];
			columnResourceMaxUnits = base.Columns["ResourceMaxUnits"];
			columnResourceBookingType = base.Columns["ResourceBookingType"];
			columnResourceTimesheetManagerUID = base.Columns["ResourceTimesheetManagerUID"];
			columnResourceEarliestAvailableFrom = base.Columns["ResourceEarliestAvailableFrom"];
			columnResourceLatestAvailableTo = base.Columns["ResourceLatestAvailableTo"];
			columnResourceCanLevel = base.Columns["ResourceCanLevel"];
			columnResourceHyperlink = base.Columns["ResourceHyperlink"];
			columnResourceHyperlinkHref = base.Columns["ResourceHyperlinkHref"];
			columnResourceNTAccount = base.Columns["ResourceNTAccount"];
			columnResourceIsActive = base.Columns["ResourceIsActive"];
			columnResourceIsGeneric = base.Columns["ResourceIsGeneric"];
			columnResourceIsTeam = base.Columns["ResourceIsTeam"];
			columnResourceBaseCalendar = base.Columns["ResourceBaseCalendar"];
			columnResourceWorkgroup = base.Columns["ResourceWorkgroup"];
			columnResourceClientUniqueId = base.Columns["ResourceClientUniqueId"];
			columnResourceCostCenter = base.Columns["ResourceCostCenter"];
			columnResourceCreatedRevisionCounter = base.Columns["ResourceCreatedRevisionCounter"];
			columnResourceModifiedRevisionCounter = base.Columns["ResourceModifiedRevisionCounter"];
			columnResourceCreatedDate = base.Columns["ResourceCreatedDate"];
			columnResourceModifiedDate = base.Columns["ResourceModifiedDate"];
			columnResourceRequiresEngagements = base.Columns["ResourceRequiresEngagements"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnResourceUID = new DataColumn("ResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceUID);
			columnResourceName = new DataColumn("ResourceName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceName);
			columnResourceStandardRate = new DataColumn("ResourceStandardRate", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnResourceStandardRate);
			columnResourceOvertimeRate = new DataColumn("ResourceOvertimeRate", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnResourceOvertimeRate);
			columnResourceStatusUID = new DataColumn("ResourceStatusUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceStatusUID);
			columnResourceCode = new DataColumn("ResourceCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceCode);
			columnResourceCostPerUse = new DataColumn("ResourceCostPerUse", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnResourceCostPerUse);
			columnResourceEmailAddress = new DataColumn("ResourceEmailAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceEmailAddress);
			columnResourceInitials = new DataColumn("ResourceInitials", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceInitials);
			columnResourceMaterialLabel = new DataColumn("ResourceMaterialLabel", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceMaterialLabel);
			columnResourceType = new DataColumn("ResourceType", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnResourceType);
			columnResourceGroup = new DataColumn("ResourceGroup", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceGroup);
			columnResourceMaxUnits = new DataColumn("ResourceMaxUnits", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnResourceMaxUnits);
			columnResourceBookingType = new DataColumn("ResourceBookingType", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnResourceBookingType);
			columnResourceTimesheetManagerUID = new DataColumn("ResourceTimesheetManagerUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceTimesheetManagerUID);
			columnResourceEarliestAvailableFrom = new DataColumn("ResourceEarliestAvailableFrom", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnResourceEarliestAvailableFrom);
			columnResourceLatestAvailableTo = new DataColumn("ResourceLatestAvailableTo", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnResourceLatestAvailableTo);
			columnResourceCanLevel = new DataColumn("ResourceCanLevel", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceCanLevel);
			columnResourceHyperlink = new DataColumn("ResourceHyperlink", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceHyperlink);
			columnResourceHyperlinkHref = new DataColumn("ResourceHyperlinkHref", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceHyperlinkHref);
			columnResourceNTAccount = new DataColumn("ResourceNTAccount", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceNTAccount);
			columnResourceIsActive = new DataColumn("ResourceIsActive", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceIsActive);
			columnResourceIsGeneric = new DataColumn("ResourceIsGeneric", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceIsGeneric);
			columnResourceIsTeam = new DataColumn("ResourceIsTeam", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceIsTeam);
			columnResourceBaseCalendar = new DataColumn("ResourceBaseCalendar", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceBaseCalendar);
			columnResourceWorkgroup = new DataColumn("ResourceWorkgroup", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnResourceWorkgroup);
			columnResourceClientUniqueId = new DataColumn("ResourceClientUniqueId", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnResourceClientUniqueId);
			columnResourceCostCenter = new DataColumn("ResourceCostCenter", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnResourceCostCenter);
			columnResourceCreatedRevisionCounter = new DataColumn("ResourceCreatedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnResourceCreatedRevisionCounter);
			columnResourceModifiedRevisionCounter = new DataColumn("ResourceModifiedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnResourceModifiedRevisionCounter);
			columnResourceCreatedDate = new DataColumn("ResourceCreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnResourceCreatedDate);
			columnResourceModifiedDate = new DataColumn("ResourceModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnResourceModifiedDate);
			columnResourceRequiresEngagements = new DataColumn("ResourceRequiresEngagements", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnResourceRequiresEngagements);
			base.Constraints.Add(new UniqueConstraint("ReportingResourceDataSetKey1", new DataColumn[1] { columnResourceUID }, isPrimaryKey: true));
			columnResourceUID.AllowDBNull = false;
			columnResourceUID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDataRow NewResourceDataRow()
		{
			return (ResourceDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ResourceDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ResourceDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ResourceDataRowChanged != null)
			{
				this.ResourceDataRowChanged(this, new ResourceDataRowChangeEvent((ResourceDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ResourceDataRowChanging != null)
			{
				this.ResourceDataRowChanging(this, new ResourceDataRowChangeEvent((ResourceDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ResourceDataRowDeleted != null)
			{
				this.ResourceDataRowDeleted(this, new ResourceDataRowChangeEvent((ResourceDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ResourceDataRowDeleting != null)
			{
				this.ResourceDataRowDeleting(this, new ResourceDataRowChangeEvent((ResourceDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveResourceDataRow(ResourceDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingResourceDataSet reportingResourceDataSet = new ReportingResourceDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = reportingResourceDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ResourceDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingResourceDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public class ResourceDataRow : DataRow
	{
		private ResourceDataDataTable tableResourceData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceUID
		{
			get
			{
				return (Guid)base[tableResourceData.ResourceUIDColumn];
			}
			set
			{
				base[tableResourceData.ResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceName
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceName' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ResourceStandardRate
		{
			get
			{
				try
				{
					return (decimal)base[tableResourceData.ResourceStandardRateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceStandardRate' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceStandardRateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ResourceOvertimeRate
		{
			get
			{
				try
				{
					return (decimal)base[tableResourceData.ResourceOvertimeRateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceOvertimeRate' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceOvertimeRateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceStatusUID
		{
			get
			{
				try
				{
					return (Guid)base[tableResourceData.ResourceStatusUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceStatusUID' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceStatusUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceCode
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceCodeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceCode' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ResourceCostPerUse
		{
			get
			{
				try
				{
					return (decimal)base[tableResourceData.ResourceCostPerUseColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceCostPerUse' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceCostPerUseColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceEmailAddress
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceEmailAddressColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceEmailAddress' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceEmailAddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceInitials
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceInitialsColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceInitials' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceInitialsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceMaterialLabel
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceMaterialLabelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceMaterialLabel' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceMaterialLabelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ResourceType
		{
			get
			{
				try
				{
					return (short)base[tableResourceData.ResourceTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceType' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceGroup
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceGroupColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceGroup' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceGroupColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal ResourceMaxUnits
		{
			get
			{
				try
				{
					return (decimal)base[tableResourceData.ResourceMaxUnitsColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceMaxUnits' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceMaxUnitsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte ResourceBookingType
		{
			get
			{
				try
				{
					return (byte)base[tableResourceData.ResourceBookingTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceBookingType' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceBookingTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceTimesheetManagerUID
		{
			get
			{
				try
				{
					return (Guid)base[tableResourceData.ResourceTimesheetManagerUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceTimesheetManagerUID' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceTimesheetManagerUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ResourceEarliestAvailableFrom
		{
			get
			{
				try
				{
					return (DateTime)base[tableResourceData.ResourceEarliestAvailableFromColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceEarliestAvailableFrom' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceEarliestAvailableFromColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ResourceLatestAvailableTo
		{
			get
			{
				try
				{
					return (DateTime)base[tableResourceData.ResourceLatestAvailableToColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceLatestAvailableTo' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceLatestAvailableToColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceCanLevel
		{
			get
			{
				try
				{
					return (bool)base[tableResourceData.ResourceCanLevelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceCanLevel' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceCanLevelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceHyperlink
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceHyperlinkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceHyperlink' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceHyperlinkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceHyperlinkHref
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceHyperlinkHrefColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceHyperlinkHref' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceHyperlinkHrefColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceNTAccount
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceNTAccountColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceNTAccount' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceNTAccountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceIsActive
		{
			get
			{
				try
				{
					return (bool)base[tableResourceData.ResourceIsActiveColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceIsActive' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceIsActiveColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceIsGeneric
		{
			get
			{
				try
				{
					return (bool)base[tableResourceData.ResourceIsGenericColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceIsGeneric' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceIsGenericColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceIsTeam
		{
			get
			{
				try
				{
					return (bool)base[tableResourceData.ResourceIsTeamColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceIsTeam' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceIsTeamColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceBaseCalendar
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceBaseCalendarColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceBaseCalendar' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceBaseCalendarColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ResourceWorkgroup
		{
			get
			{
				try
				{
					return (short)base[tableResourceData.ResourceWorkgroupColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceWorkgroup' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceWorkgroupColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ResourceClientUniqueId
		{
			get
			{
				try
				{
					return (int)base[tableResourceData.ResourceClientUniqueIdColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceClientUniqueId' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceClientUniqueIdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ResourceCostCenter
		{
			get
			{
				try
				{
					return (string)base[tableResourceData.ResourceCostCenterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceCostCenter' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceCostCenterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ResourceCreatedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableResourceData.ResourceCreatedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceCreatedRevisionCounter' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceCreatedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ResourceModifiedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableResourceData.ResourceModifiedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceModifiedRevisionCounter' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceModifiedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ResourceCreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableResourceData.ResourceCreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceCreatedDate' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceCreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ResourceModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableResourceData.ResourceModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceModifiedDate' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ResourceRequiresEngagements
		{
			get
			{
				try
				{
					return (bool)base[tableResourceData.ResourceRequiresEngagementsColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceRequiresEngagements' in table 'ResourceData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableResourceData.ResourceRequiresEngagementsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ResourceDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableResourceData = (ResourceDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceNameNull()
		{
			return IsNull(tableResourceData.ResourceNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceNameNull()
		{
			base[tableResourceData.ResourceNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceStandardRateNull()
		{
			return IsNull(tableResourceData.ResourceStandardRateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceStandardRateNull()
		{
			base[tableResourceData.ResourceStandardRateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceOvertimeRateNull()
		{
			return IsNull(tableResourceData.ResourceOvertimeRateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceOvertimeRateNull()
		{
			base[tableResourceData.ResourceOvertimeRateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceStatusUIDNull()
		{
			return IsNull(tableResourceData.ResourceStatusUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceStatusUIDNull()
		{
			base[tableResourceData.ResourceStatusUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceCodeNull()
		{
			return IsNull(tableResourceData.ResourceCodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceCodeNull()
		{
			base[tableResourceData.ResourceCodeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceCostPerUseNull()
		{
			return IsNull(tableResourceData.ResourceCostPerUseColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceCostPerUseNull()
		{
			base[tableResourceData.ResourceCostPerUseColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceEmailAddressNull()
		{
			return IsNull(tableResourceData.ResourceEmailAddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceEmailAddressNull()
		{
			base[tableResourceData.ResourceEmailAddressColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceInitialsNull()
		{
			return IsNull(tableResourceData.ResourceInitialsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceInitialsNull()
		{
			base[tableResourceData.ResourceInitialsColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceMaterialLabelNull()
		{
			return IsNull(tableResourceData.ResourceMaterialLabelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceMaterialLabelNull()
		{
			base[tableResourceData.ResourceMaterialLabelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceTypeNull()
		{
			return IsNull(tableResourceData.ResourceTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceTypeNull()
		{
			base[tableResourceData.ResourceTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceGroupNull()
		{
			return IsNull(tableResourceData.ResourceGroupColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceGroupNull()
		{
			base[tableResourceData.ResourceGroupColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceMaxUnitsNull()
		{
			return IsNull(tableResourceData.ResourceMaxUnitsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceMaxUnitsNull()
		{
			base[tableResourceData.ResourceMaxUnitsColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceBookingTypeNull()
		{
			return IsNull(tableResourceData.ResourceBookingTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceBookingTypeNull()
		{
			base[tableResourceData.ResourceBookingTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceTimesheetManagerUIDNull()
		{
			return IsNull(tableResourceData.ResourceTimesheetManagerUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceTimesheetManagerUIDNull()
		{
			base[tableResourceData.ResourceTimesheetManagerUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceEarliestAvailableFromNull()
		{
			return IsNull(tableResourceData.ResourceEarliestAvailableFromColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceEarliestAvailableFromNull()
		{
			base[tableResourceData.ResourceEarliestAvailableFromColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceLatestAvailableToNull()
		{
			return IsNull(tableResourceData.ResourceLatestAvailableToColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceLatestAvailableToNull()
		{
			base[tableResourceData.ResourceLatestAvailableToColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceCanLevelNull()
		{
			return IsNull(tableResourceData.ResourceCanLevelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceCanLevelNull()
		{
			base[tableResourceData.ResourceCanLevelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceHyperlinkNull()
		{
			return IsNull(tableResourceData.ResourceHyperlinkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceHyperlinkNull()
		{
			base[tableResourceData.ResourceHyperlinkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceHyperlinkHrefNull()
		{
			return IsNull(tableResourceData.ResourceHyperlinkHrefColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceHyperlinkHrefNull()
		{
			base[tableResourceData.ResourceHyperlinkHrefColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceNTAccountNull()
		{
			return IsNull(tableResourceData.ResourceNTAccountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceNTAccountNull()
		{
			base[tableResourceData.ResourceNTAccountColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceIsActiveNull()
		{
			return IsNull(tableResourceData.ResourceIsActiveColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceIsActiveNull()
		{
			base[tableResourceData.ResourceIsActiveColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceIsGenericNull()
		{
			return IsNull(tableResourceData.ResourceIsGenericColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceIsGenericNull()
		{
			base[tableResourceData.ResourceIsGenericColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceIsTeamNull()
		{
			return IsNull(tableResourceData.ResourceIsTeamColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceIsTeamNull()
		{
			base[tableResourceData.ResourceIsTeamColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceBaseCalendarNull()
		{
			return IsNull(tableResourceData.ResourceBaseCalendarColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceBaseCalendarNull()
		{
			base[tableResourceData.ResourceBaseCalendarColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceWorkgroupNull()
		{
			return IsNull(tableResourceData.ResourceWorkgroupColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceWorkgroupNull()
		{
			base[tableResourceData.ResourceWorkgroupColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceClientUniqueIdNull()
		{
			return IsNull(tableResourceData.ResourceClientUniqueIdColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceClientUniqueIdNull()
		{
			base[tableResourceData.ResourceClientUniqueIdColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceCostCenterNull()
		{
			return IsNull(tableResourceData.ResourceCostCenterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceCostCenterNull()
		{
			base[tableResourceData.ResourceCostCenterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceCreatedRevisionCounterNull()
		{
			return IsNull(tableResourceData.ResourceCreatedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceCreatedRevisionCounterNull()
		{
			base[tableResourceData.ResourceCreatedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceModifiedRevisionCounterNull()
		{
			return IsNull(tableResourceData.ResourceModifiedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceModifiedRevisionCounterNull()
		{
			base[tableResourceData.ResourceModifiedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceCreatedDateNull()
		{
			return IsNull(tableResourceData.ResourceCreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceCreatedDateNull()
		{
			base[tableResourceData.ResourceCreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceModifiedDateNull()
		{
			return IsNull(tableResourceData.ResourceModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceModifiedDateNull()
		{
			base[tableResourceData.ResourceModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceRequiresEngagementsNull()
		{
			return IsNull(tableResourceData.ResourceRequiresEngagementsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceRequiresEngagementsNull()
		{
			base[tableResourceData.ResourceRequiresEngagementsColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ResourceDataRowChangeEvent : EventArgs
	{
		private ResourceDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ResourceDataRowChangeEvent(ResourceDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ResourceDataDataTable tableResourceData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ResourceDataDataTable ResourceData => tableResourceData;

	[Browsable(true)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataRelationCollection Relations => base.Relations;

	public new void EndInit()
	{
		base.EndInit();
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ResourceData, "ResourceCostCenter", "ResourceModifiedRevisionCounter", "ResourceIsTeam", "ResourceHyperlink", "ResourceInitials", "ResourceIsActive", "ResourceCreatedRevisionCounter", "ResourceType", "ResourceUID", "ResourceBaseCalendar", "ResourceEmailAddress", "ResourceOvertimeRate", "ResourceCanLevel", "ResourceHyperlinkHref", "ResourceEarliestAvailableFrom", "ResourceCode", "ResourceRequiresEngagements", "ResourceCreatedDate", "ResourceName", "ResourceWorkgroup", "ResourceMaterialLabel", "ResourceGroup", "ResourceBookingType", "ResourceCostPerUse", "ResourceMaxUnits", "ResourceStandardRate", "ResourceClientUniqueId", "ResourceLatestAvailableTo", "ResourceIsGeneric", "ResourceStatusUID", "ResourceTimesheetManagerUID", "ResourceNTAccount", "ResourceModifiedDate");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingResourceDataSet()
	{
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected ReportingResourceDataSet(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = (string)info.GetValue("XmlSchema", typeof(string));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["ResourceData"] != null)
			{
				base.Tables.Add(new ResourceDataDataTable(dataSet.Tables["ResourceData"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override DataSet Clone()
	{
		ReportingResourceDataSet reportingResourceDataSet = (ReportingResourceDataSet)base.Clone();
		reportingResourceDataSet.InitVars();
		reportingResourceDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingResourceDataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["ResourceData"] != null)
			{
				base.Tables.Add(new ResourceDataDataTable(dataSet.Tables["ResourceData"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableResourceData = (ResourceDataDataTable)base.Tables["ResourceData"];
		if (initTable && tableResourceData != null)
		{
			tableResourceData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingResourceDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingResourceDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableResourceData = new ResourceDataDataTable();
		base.Tables.Add(tableResourceData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeResourceData()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		ReportingResourceDataSet reportingResourceDataSet = new ReportingResourceDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingResourceDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingResourceDataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}

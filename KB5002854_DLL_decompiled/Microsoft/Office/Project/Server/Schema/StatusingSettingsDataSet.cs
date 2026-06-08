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
[XmlRoot("StatusingSettingsDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class StatusingSettingsDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void StatusingSettingsRowChangeEventHandler(object sender, StatusingSettingsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class StatusingSettingsDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWADMIN_UIDFAKE;

		private DataColumn columnWADMIN_DEFAULT_TRACKING_METHOD;

		private DataColumn columnWADMIN_IS_TRACKING_METHOD_LOCKED;

		private DataColumn columnWADMIN_PROTECT_ACTUALS;

		private DataColumn columnWADMIN_STAT_LOOK_AHEAD;

		private DataColumn columnWADMIN_STAT_PERIOD_TYPE;

		private DataColumn columnWADMIN_TS_DEF_ENTRY_MODE_ENUM;

		private DataColumn columnWADMIN_WEEK_START_ON_ENUM;

		private DataColumn columnWADMIN_STAT_ENABLE_DOWNLOAD;

		private DataColumn columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM;

		private DataColumn columnWADMIN_STAT_TIMESHEET_TIED;

		private DataColumn columnWADMIN_TS_TIED_MODE;

		private DataColumn columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS;

		private DataColumn columnWADMIN_STAT_LOOK_AHEAD_PERIODS;

		private DataColumn columnWADMIN_TS_IS_FUTURE_REP_ALLOWED;

		private DataColumn columnWADMIN_TEAMTASK_MULTIASSIGN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UIDFAKEColumn => columnWADMIN_UIDFAKE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DEFAULT_TRACKING_METHODColumn => columnWADMIN_DEFAULT_TRACKING_METHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_TRACKING_METHOD_LOCKEDColumn => columnWADMIN_IS_TRACKING_METHOD_LOCKED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PROTECT_ACTUALSColumn => columnWADMIN_PROTECT_ACTUALS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_LOOK_AHEADColumn => columnWADMIN_STAT_LOOK_AHEAD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_PERIOD_TYPEColumn => columnWADMIN_STAT_PERIOD_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn => columnWADMIN_TS_DEF_ENTRY_MODE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WEEK_START_ON_ENUMColumn => columnWADMIN_WEEK_START_ON_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_ENABLE_DOWNLOADColumn => columnWADMIN_STAT_ENABLE_DOWNLOAD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_OUTLOOK_DISPLAY_ENUMColumn => columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_TIMESHEET_TIEDColumn => columnWADMIN_STAT_TIMESHEET_TIED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_TIED_MODEColumn => columnWADMIN_TS_TIED_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn => columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_LOOK_AHEAD_PERIODSColumn => columnWADMIN_STAT_LOOK_AHEAD_PERIODS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn => columnWADMIN_TS_IS_FUTURE_REP_ALLOWED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TEAMTASK_MULTIASSIGNColumn => columnWADMIN_TEAMTASK_MULTIASSIGN;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingSettingsRow this[int index] => (StatusingSettingsRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusingSettingsRowChangeEventHandler StatusingSettingsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusingSettingsRowChangeEventHandler StatusingSettingsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusingSettingsRowChangeEventHandler StatusingSettingsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event StatusingSettingsRowChangeEventHandler StatusingSettingsRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingSettingsDataTable()
		{
			base.TableName = "StatusingSettings";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusingSettingsDataTable(DataTable table)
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
		protected StatusingSettingsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddStatusingSettingsRow(StatusingSettingsRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingSettingsRow AddStatusingSettingsRow(Guid WADMIN_UIDFAKE, byte WADMIN_DEFAULT_TRACKING_METHOD, bool WADMIN_IS_TRACKING_METHOD_LOCKED, byte WADMIN_PROTECT_ACTUALS, int WADMIN_STAT_LOOK_AHEAD, byte WADMIN_STAT_PERIOD_TYPE, byte WADMIN_TS_DEF_ENTRY_MODE_ENUM, byte WADMIN_WEEK_START_ON_ENUM, bool WADMIN_STAT_ENABLE_DOWNLOAD, byte WADMIN_TS_OUTLOOK_DISPLAY_ENUM, bool WADMIN_STAT_TIMESHEET_TIED, bool WADMIN_TS_TIED_MODE, bool WADMIN_STAT_ALLOW_FREEFORM_PERIODS, int WADMIN_STAT_LOOK_AHEAD_PERIODS, bool WADMIN_TS_IS_FUTURE_REP_ALLOWED, bool WADMIN_TEAMTASK_MULTIASSIGN)
		{
			StatusingSettingsRow statusingSettingsRow = (StatusingSettingsRow)NewRow();
			object[] itemArray = new object[16]
			{
				WADMIN_UIDFAKE, WADMIN_DEFAULT_TRACKING_METHOD, WADMIN_IS_TRACKING_METHOD_LOCKED, WADMIN_PROTECT_ACTUALS, WADMIN_STAT_LOOK_AHEAD, WADMIN_STAT_PERIOD_TYPE, WADMIN_TS_DEF_ENTRY_MODE_ENUM, WADMIN_WEEK_START_ON_ENUM, WADMIN_STAT_ENABLE_DOWNLOAD, WADMIN_TS_OUTLOOK_DISPLAY_ENUM,
				WADMIN_STAT_TIMESHEET_TIED, WADMIN_TS_TIED_MODE, WADMIN_STAT_ALLOW_FREEFORM_PERIODS, WADMIN_STAT_LOOK_AHEAD_PERIODS, WADMIN_TS_IS_FUTURE_REP_ALLOWED, WADMIN_TEAMTASK_MULTIASSIGN
			};
			statusingSettingsRow.ItemArray = itemArray;
			base.Rows.Add(statusingSettingsRow);
			return statusingSettingsRow;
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
			StatusingSettingsDataTable statusingSettingsDataTable = (StatusingSettingsDataTable)base.Clone();
			statusingSettingsDataTable.InitVars();
			return statusingSettingsDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new StatusingSettingsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWADMIN_UIDFAKE = base.Columns["WADMIN_UIDFAKE"];
			columnWADMIN_DEFAULT_TRACKING_METHOD = base.Columns["WADMIN_DEFAULT_TRACKING_METHOD"];
			columnWADMIN_IS_TRACKING_METHOD_LOCKED = base.Columns["WADMIN_IS_TRACKING_METHOD_LOCKED"];
			columnWADMIN_PROTECT_ACTUALS = base.Columns["WADMIN_PROTECT_ACTUALS"];
			columnWADMIN_STAT_LOOK_AHEAD = base.Columns["WADMIN_STAT_LOOK_AHEAD"];
			columnWADMIN_STAT_PERIOD_TYPE = base.Columns["WADMIN_STAT_PERIOD_TYPE"];
			columnWADMIN_TS_DEF_ENTRY_MODE_ENUM = base.Columns["WADMIN_TS_DEF_ENTRY_MODE_ENUM"];
			columnWADMIN_WEEK_START_ON_ENUM = base.Columns["WADMIN_WEEK_START_ON_ENUM"];
			columnWADMIN_STAT_ENABLE_DOWNLOAD = base.Columns["WADMIN_STAT_ENABLE_DOWNLOAD"];
			columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM = base.Columns["WADMIN_TS_OUTLOOK_DISPLAY_ENUM"];
			columnWADMIN_STAT_TIMESHEET_TIED = base.Columns["WADMIN_STAT_TIMESHEET_TIED"];
			columnWADMIN_TS_TIED_MODE = base.Columns["WADMIN_TS_TIED_MODE"];
			columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS = base.Columns["WADMIN_STAT_ALLOW_FREEFORM_PERIODS"];
			columnWADMIN_STAT_LOOK_AHEAD_PERIODS = base.Columns["WADMIN_STAT_LOOK_AHEAD_PERIODS"];
			columnWADMIN_TS_IS_FUTURE_REP_ALLOWED = base.Columns["WADMIN_TS_IS_FUTURE_REP_ALLOWED"];
			columnWADMIN_TEAMTASK_MULTIASSIGN = base.Columns["WADMIN_TEAMTASK_MULTIASSIGN"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWADMIN_UIDFAKE = new DataColumn("WADMIN_UIDFAKE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UIDFAKE);
			columnWADMIN_DEFAULT_TRACKING_METHOD = new DataColumn("WADMIN_DEFAULT_TRACKING_METHOD", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DEFAULT_TRACKING_METHOD);
			columnWADMIN_IS_TRACKING_METHOD_LOCKED = new DataColumn("WADMIN_IS_TRACKING_METHOD_LOCKED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_TRACKING_METHOD_LOCKED);
			columnWADMIN_PROTECT_ACTUALS = new DataColumn("WADMIN_PROTECT_ACTUALS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PROTECT_ACTUALS);
			columnWADMIN_STAT_LOOK_AHEAD = new DataColumn("WADMIN_STAT_LOOK_AHEAD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_LOOK_AHEAD);
			columnWADMIN_STAT_PERIOD_TYPE = new DataColumn("WADMIN_STAT_PERIOD_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_PERIOD_TYPE);
			columnWADMIN_TS_DEF_ENTRY_MODE_ENUM = new DataColumn("WADMIN_TS_DEF_ENTRY_MODE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_DEF_ENTRY_MODE_ENUM);
			columnWADMIN_WEEK_START_ON_ENUM = new DataColumn("WADMIN_WEEK_START_ON_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WEEK_START_ON_ENUM);
			columnWADMIN_STAT_ENABLE_DOWNLOAD = new DataColumn("WADMIN_STAT_ENABLE_DOWNLOAD", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_ENABLE_DOWNLOAD);
			columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM = new DataColumn("WADMIN_TS_OUTLOOK_DISPLAY_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM);
			columnWADMIN_STAT_TIMESHEET_TIED = new DataColumn("WADMIN_STAT_TIMESHEET_TIED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_TIMESHEET_TIED);
			columnWADMIN_TS_TIED_MODE = new DataColumn("WADMIN_TS_TIED_MODE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_TIED_MODE);
			columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS = new DataColumn("WADMIN_STAT_ALLOW_FREEFORM_PERIODS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS);
			columnWADMIN_STAT_LOOK_AHEAD_PERIODS = new DataColumn("WADMIN_STAT_LOOK_AHEAD_PERIODS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_LOOK_AHEAD_PERIODS);
			columnWADMIN_TS_IS_FUTURE_REP_ALLOWED = new DataColumn("WADMIN_TS_IS_FUTURE_REP_ALLOWED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_IS_FUTURE_REP_ALLOWED);
			columnWADMIN_TEAMTASK_MULTIASSIGN = new DataColumn("WADMIN_TEAMTASK_MULTIASSIGN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TEAMTASK_MULTIASSIGN);
			columnWADMIN_UIDFAKE.AllowDBNull = false;
			columnWADMIN_IS_TRACKING_METHOD_LOCKED.AllowDBNull = false;
			columnWADMIN_STAT_LOOK_AHEAD.AllowDBNull = false;
			columnWADMIN_STAT_ENABLE_DOWNLOAD.AllowDBNull = false;
			columnWADMIN_STAT_TIMESHEET_TIED.AllowDBNull = false;
			columnWADMIN_STAT_LOOK_AHEAD_PERIODS.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingSettingsRow NewStatusingSettingsRow()
		{
			return (StatusingSettingsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new StatusingSettingsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(StatusingSettingsRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.StatusingSettingsRowChanged != null)
			{
				this.StatusingSettingsRowChanged(this, new StatusingSettingsRowChangeEvent((StatusingSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.StatusingSettingsRowChanging != null)
			{
				this.StatusingSettingsRowChanging(this, new StatusingSettingsRowChangeEvent((StatusingSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.StatusingSettingsRowDeleted != null)
			{
				this.StatusingSettingsRowDeleted(this, new StatusingSettingsRowChangeEvent((StatusingSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.StatusingSettingsRowDeleting != null)
			{
				this.StatusingSettingsRowDeleting(this, new StatusingSettingsRowChangeEvent((StatusingSettingsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveStatusingSettingsRow(StatusingSettingsRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			StatusingSettingsDataSet statusingSettingsDataSet = new StatusingSettingsDataSet();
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
			xmlSchemaAttribute.FixedValue = statusingSettingsDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "StatusingSettingsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = statusingSettingsDataSet.GetSchemaSerializable();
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

	public class StatusingSettingsRow : DataRow
	{
		private StatusingSettingsDataTable tableStatusingSettings;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_UIDFAKE
		{
			get
			{
				return (Guid)base[tableStatusingSettings.WADMIN_UIDFAKEColumn];
			}
			set
			{
				base[tableStatusingSettings.WADMIN_UIDFAKEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_DEFAULT_TRACKING_METHOD
		{
			get
			{
				try
				{
					return (byte)base[tableStatusingSettings.WADMIN_DEFAULT_TRACKING_METHODColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_DEFAULT_TRACKING_METHOD' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_DEFAULT_TRACKING_METHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_TRACKING_METHOD_LOCKED
		{
			get
			{
				return (bool)base[tableStatusingSettings.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn];
			}
			set
			{
				base[tableStatusingSettings.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_PROTECT_ACTUALS
		{
			get
			{
				try
				{
					return (byte)base[tableStatusingSettings.WADMIN_PROTECT_ACTUALSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_PROTECT_ACTUALS' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_PROTECT_ACTUALSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_LOOK_AHEAD
		{
			get
			{
				return (int)base[tableStatusingSettings.WADMIN_STAT_LOOK_AHEADColumn];
			}
			set
			{
				base[tableStatusingSettings.WADMIN_STAT_LOOK_AHEADColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_STAT_PERIOD_TYPE
		{
			get
			{
				try
				{
					return (byte)base[tableStatusingSettings.WADMIN_STAT_PERIOD_TYPEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_PERIOD_TYPE' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_STAT_PERIOD_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_DEF_ENTRY_MODE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableStatusingSettings.WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_DEF_ENTRY_MODE_ENUM' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_WEEK_START_ON_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableStatusingSettings.WADMIN_WEEK_START_ON_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WEEK_START_ON_ENUM' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_WEEK_START_ON_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_STAT_ENABLE_DOWNLOAD
		{
			get
			{
				return (bool)base[tableStatusingSettings.WADMIN_STAT_ENABLE_DOWNLOADColumn];
			}
			set
			{
				base[tableStatusingSettings.WADMIN_STAT_ENABLE_DOWNLOADColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_OUTLOOK_DISPLAY_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableStatusingSettings.WADMIN_TS_OUTLOOK_DISPLAY_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_OUTLOOK_DISPLAY_ENUM' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_TS_OUTLOOK_DISPLAY_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_STAT_TIMESHEET_TIED
		{
			get
			{
				return (bool)base[tableStatusingSettings.WADMIN_STAT_TIMESHEET_TIEDColumn];
			}
			set
			{
				base[tableStatusingSettings.WADMIN_STAT_TIMESHEET_TIEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_TIED_MODE
		{
			get
			{
				try
				{
					return (bool)base[tableStatusingSettings.WADMIN_TS_TIED_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_TIED_MODE' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_TS_TIED_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_STAT_ALLOW_FREEFORM_PERIODS
		{
			get
			{
				try
				{
					return (bool)base[tableStatusingSettings.WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_ALLOW_FREEFORM_PERIODS' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_LOOK_AHEAD_PERIODS
		{
			get
			{
				return (int)base[tableStatusingSettings.WADMIN_STAT_LOOK_AHEAD_PERIODSColumn];
			}
			set
			{
				base[tableStatusingSettings.WADMIN_STAT_LOOK_AHEAD_PERIODSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_IS_FUTURE_REP_ALLOWED
		{
			get
			{
				try
				{
					return (bool)base[tableStatusingSettings.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_IS_FUTURE_REP_ALLOWED' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TEAMTASK_MULTIASSIGN
		{
			get
			{
				try
				{
					return (bool)base[tableStatusingSettings.WADMIN_TEAMTASK_MULTIASSIGNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TEAMTASK_MULTIASSIGN' in table 'StatusingSettings' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableStatusingSettings.WADMIN_TEAMTASK_MULTIASSIGNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal StatusingSettingsRow(DataRowBuilder rb)
			: base(rb)
		{
			tableStatusingSettings = (StatusingSettingsDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_DEFAULT_TRACKING_METHODNull()
		{
			return IsNull(tableStatusingSettings.WADMIN_DEFAULT_TRACKING_METHODColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_DEFAULT_TRACKING_METHODNull()
		{
			base[tableStatusingSettings.WADMIN_DEFAULT_TRACKING_METHODColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_PROTECT_ACTUALSNull()
		{
			return IsNull(tableStatusingSettings.WADMIN_PROTECT_ACTUALSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_PROTECT_ACTUALSNull()
		{
			base[tableStatusingSettings.WADMIN_PROTECT_ACTUALSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_PERIOD_TYPENull()
		{
			return IsNull(tableStatusingSettings.WADMIN_STAT_PERIOD_TYPEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_PERIOD_TYPENull()
		{
			base[tableStatusingSettings.WADMIN_STAT_PERIOD_TYPEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_DEF_ENTRY_MODE_ENUMNull()
		{
			return IsNull(tableStatusingSettings.WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_DEF_ENTRY_MODE_ENUMNull()
		{
			base[tableStatusingSettings.WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WEEK_START_ON_ENUMNull()
		{
			return IsNull(tableStatusingSettings.WADMIN_WEEK_START_ON_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WEEK_START_ON_ENUMNull()
		{
			base[tableStatusingSettings.WADMIN_WEEK_START_ON_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_OUTLOOK_DISPLAY_ENUMNull()
		{
			return IsNull(tableStatusingSettings.WADMIN_TS_OUTLOOK_DISPLAY_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_OUTLOOK_DISPLAY_ENUMNull()
		{
			base[tableStatusingSettings.WADMIN_TS_OUTLOOK_DISPLAY_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_TIED_MODENull()
		{
			return IsNull(tableStatusingSettings.WADMIN_TS_TIED_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_TIED_MODENull()
		{
			base[tableStatusingSettings.WADMIN_TS_TIED_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_ALLOW_FREEFORM_PERIODSNull()
		{
			return IsNull(tableStatusingSettings.WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_ALLOW_FREEFORM_PERIODSNull()
		{
			base[tableStatusingSettings.WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_IS_FUTURE_REP_ALLOWEDNull()
		{
			return IsNull(tableStatusingSettings.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_IS_FUTURE_REP_ALLOWEDNull()
		{
			base[tableStatusingSettings.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TEAMTASK_MULTIASSIGNNull()
		{
			return IsNull(tableStatusingSettings.WADMIN_TEAMTASK_MULTIASSIGNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TEAMTASK_MULTIASSIGNNull()
		{
			base[tableStatusingSettings.WADMIN_TEAMTASK_MULTIASSIGNColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class StatusingSettingsRowChangeEvent : EventArgs
	{
		private StatusingSettingsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingSettingsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public StatusingSettingsRowChangeEvent(StatusingSettingsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private StatusingSettingsDataTable tableStatusingSettings;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusingSettingsDataTable StatusingSettings => tableStatusingSettings;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(StatusingSettings, "WADMIN_TEAMTASK_MULTIASSIGN", "WADMIN_WEEK_START_ON_ENUM", "WADMIN_DEFAULT_TRACKING_METHOD", "WADMIN_STAT_TIMESHEET_TIED", "WADMIN_STAT_LOOK_AHEAD_PERIODS", "WADMIN_IS_TRACKING_METHOD_LOCKED", "WADMIN_TS_TIED_MODE", "WADMIN_UIDFAKE", "WADMIN_TS_OUTLOOK_DISPLAY_ENUM", "WADMIN_TS_IS_FUTURE_REP_ALLOWED", "WADMIN_TS_DEF_ENTRY_MODE_ENUM", "WADMIN_STAT_ENABLE_DOWNLOAD", "WADMIN_STAT_ALLOW_FREEFORM_PERIODS", "WADMIN_STAT_LOOK_AHEAD", "WADMIN_STAT_PERIOD_TYPE", "WADMIN_PROTECT_ACTUALS");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public StatusingSettingsDataSet()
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
	protected StatusingSettingsDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["StatusingSettings"] != null)
			{
				base.Tables.Add(new StatusingSettingsDataTable(dataSet.Tables["StatusingSettings"]));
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
		StatusingSettingsDataSet statusingSettingsDataSet = (StatusingSettingsDataSet)base.Clone();
		statusingSettingsDataSet.InitVars();
		statusingSettingsDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return statusingSettingsDataSet;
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
			if (dataSet.Tables["StatusingSettings"] != null)
			{
				base.Tables.Add(new StatusingSettingsDataTable(dataSet.Tables["StatusingSettings"]));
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
		tableStatusingSettings = (StatusingSettingsDataTable)base.Tables["StatusingSettings"];
		if (initTable && tableStatusingSettings != null)
		{
			tableStatusingSettings.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "StatusingSettingsDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/StatusingSettingsDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableStatusingSettings = new StatusingSettingsDataTable();
		base.Tables.Add(tableStatusingSettings);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeStatusingSettings()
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
		StatusingSettingsDataSet statusingSettingsDataSet = new StatusingSettingsDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = statusingSettingsDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = statusingSettingsDataSet.GetSchemaSerializable();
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

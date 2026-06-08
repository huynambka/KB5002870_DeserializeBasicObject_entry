using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.SharePoint.ApplicationPages;

[DesignerCategory("code")]
[Serializable]
public sealed class SPThemes : DataSet
{
	public delegate void TemplatesRowChangeEventHandler(object sender, TemplatesRowChangeEventArgs e);

	public class TemplatesDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTemplateID;

		private DataColumn columnDisplayName;

		private DataColumn columnDescription;

		private DataColumn columnThumbnail;

		private DataColumn columnPreview;

		[Browsable(false)]
		public int Count => base.Rows.Count;

		internal DataColumn TemplateIDColumn => columnTemplateID;

		internal DataColumn DisplayNameColumn => columnDisplayName;

		internal DataColumn DescriptionColumn => columnDescription;

		internal DataColumn ThumbnailColumn => columnThumbnail;

		internal DataColumn PreviewColumn => columnPreview;

		public TemplatesRow this[int index] => (TemplatesRow)base.Rows[index];

		public event TemplatesRowChangeEventHandler TemplatesRowChanged;

		public event TemplatesRowChangeEventHandler TemplatesRowChanging;

		public event TemplatesRowChangeEventHandler TemplatesRowDeleted;

		public event TemplatesRowChangeEventHandler TemplatesRowDeleting;

		internal TemplatesDataTable()
			: base("Templates")
		{
			InitClass();
		}

		public void AddTemplatesRow(TemplatesRow row)
		{
			base.Rows.Add(row);
		}

		public TemplatesRow AddTemplatesRow(string TemplateID, string DisplayName, string Description, string Thumbnail, string Preview)
		{
			TemplatesRow templatesRow = (TemplatesRow)NewRow();
			templatesRow.ItemArray = new object[5] { TemplateID, DisplayName, Description, Thumbnail, Preview };
			base.Rows.Add(templatesRow);
			return templatesRow;
		}

		public TemplatesRow FindByTemplateID(string TemplateID)
		{
			return (TemplatesRow)base.Rows.Find(new object[1] { TemplateID });
		}

		public IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		private void InitClass()
		{
			columnTemplateID = new DataColumn("TemplateID", typeof(string), "", MappingType.Element);
			columnTemplateID.AllowDBNull = false;
			columnTemplateID.Unique = true;
			base.Columns.Add(columnTemplateID);
			columnDisplayName = new DataColumn("DisplayName", typeof(string), "", MappingType.Element);
			base.Columns.Add(columnDisplayName);
			columnDescription = new DataColumn("Description", typeof(string), "", MappingType.Element);
			base.Columns.Add(columnDescription);
			columnThumbnail = new DataColumn("Thumbnail", typeof(string), "", MappingType.Element);
			base.Columns.Add(columnThumbnail);
			columnPreview = new DataColumn("Preview", typeof(string), "", MappingType.Element);
			base.Columns.Add(columnPreview);
			base.PrimaryKey = new DataColumn[1] { columnTemplateID };
		}

		public TemplatesRow NewTemplatesRow()
		{
			return (TemplatesRow)NewRow();
		}

		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TemplatesRow(builder);
		}

		protected override Type GetRowType()
		{
			return typeof(TemplatesRow);
		}

		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TemplatesRowChanged != null)
			{
				this.TemplatesRowChanged(this, new TemplatesRowChangeEventArgs((TemplatesRow)e.Row, e.Action));
			}
		}

		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TemplatesRowChanging != null)
			{
				this.TemplatesRowChanging(this, new TemplatesRowChangeEventArgs((TemplatesRow)e.Row, e.Action));
			}
		}

		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TemplatesRowDeleted != null)
			{
				this.TemplatesRowDeleted(this, new TemplatesRowChangeEventArgs((TemplatesRow)e.Row, e.Action));
			}
		}

		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TemplatesRowDeleting != null)
			{
				this.TemplatesRowDeleting(this, new TemplatesRowChangeEventArgs((TemplatesRow)e.Row, e.Action));
			}
		}

		public void RemoveTemplatesRow(TemplatesRow row)
		{
			base.Rows.Remove(row);
		}
	}

	public class TemplatesRow : DataRow
	{
		private TemplatesDataTable tableTemplates;

		public string TemplateID
		{
			get
			{
				return (string)base[tableTemplates.TemplateIDColumn];
			}
			set
			{
				base[tableTemplates.TemplateIDColumn] = value;
			}
		}

		public string DisplayName
		{
			get
			{
				try
				{
					return (string)base[tableTemplates.DisplayNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException(SPResource.GetString("CannotGetValue", new object[0]), innerException);
				}
			}
			set
			{
				base[tableTemplates.DisplayNameColumn] = value;
			}
		}

		public string Description
		{
			get
			{
				try
				{
					return (string)base[tableTemplates.DescriptionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException(SPResource.GetString("CannotGetValue", new object[0]), innerException);
				}
			}
			set
			{
				base[tableTemplates.DescriptionColumn] = value;
			}
		}

		public string Thumbnail
		{
			get
			{
				try
				{
					return (string)base[tableTemplates.ThumbnailColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException(SPResource.GetString("CannotGetValue", new object[0]), innerException);
				}
			}
			set
			{
				base[tableTemplates.ThumbnailColumn] = value;
			}
		}

		public string Preview
		{
			get
			{
				try
				{
					return (string)base[tableTemplates.PreviewColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException(SPResource.GetString("CannotGetValue", new object[0]), innerException);
				}
			}
			set
			{
				base[tableTemplates.PreviewColumn] = value;
			}
		}

		internal TemplatesRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTemplates = (TemplatesDataTable)base.Table;
		}

		public bool IsDisplayNameNull()
		{
			return IsNull(tableTemplates.DisplayNameColumn);
		}

		public void SetDisplayNameNull()
		{
			base[tableTemplates.DisplayNameColumn] = Convert.DBNull;
		}

		public bool IsDescriptionNull()
		{
			return IsNull(tableTemplates.DescriptionColumn);
		}

		public void SetDescriptionNull()
		{
			base[tableTemplates.DescriptionColumn] = Convert.DBNull;
		}

		public bool IsThumbnailNull()
		{
			return IsNull(tableTemplates.ThumbnailColumn);
		}

		public void SetThumbnailNull()
		{
			base[tableTemplates.ThumbnailColumn] = Convert.DBNull;
		}

		public bool IsPreviewNull()
		{
			return IsNull(tableTemplates.PreviewColumn);
		}

		public void SetPreviewNull()
		{
			base[tableTemplates.PreviewColumn] = Convert.DBNull;
		}
	}

	public class TemplatesRowChangeEventArgs : EventArgs
	{
		private TemplatesRow eventRow;

		private DataRowAction eventAction;

		public TemplatesRow Row => eventRow;

		public DataRowAction Action => eventAction;

		public TemplatesRowChangeEventArgs(TemplatesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TemplatesDataTable tableTemplates;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public TemplatesDataTable Templates => tableTemplates;

	public SPThemes()
	{
		InitClass();
	}

	private SPThemes(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		InitClass();
		GetSerializationData(info, context);
	}

	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	protected override void ReadXmlSerializable(XmlReader reader)
	{
		ReadXml(reader, XmlReadMode.IgnoreSchema);
	}

	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		XmlTextReader xmlTextReader = new XmlTextReader(memoryStream);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return XmlSchema.Read(xmlTextReader, null);
	}

	private void InitClass()
	{
		base.DataSetName = "SPThemes";
		base.Namespace = "http://tempuri.org/SPThemes.xsd";
		tableTemplates = new TemplatesDataTable();
		base.Tables.Add(tableTemplates);
	}

	private bool ShouldSerializeTemplates()
	{
		return false;
	}
}

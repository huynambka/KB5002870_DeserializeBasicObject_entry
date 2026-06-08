using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017B4 RID: 6068
	internal class MetaInfoProperty
	{
		// Token: 0x0600FC2A RID: 64554 RVA: 0x006345C0 File Offset: 0x006327C0
		public MetaInfoProperty()
		{
			this.Access = MetaInfoAccess.ReadWrite;
			this.Type = MetaInfoValueType.String;
			this.Id = Guid.Empty;
		}

		// Token: 0x0600FC2B RID: 64555 RVA: 0x006345E1 File Offset: 0x006327E1
		public MetaInfoProperty(string name, object value)
		{
			this.Access = MetaInfoAccess.ReadWrite;
			this.Id = Guid.Empty;
			this.Name = name;
			this.Type = MetaInfoHandler.ConvertObjectTypeToMataInfoType(value);
			this.Value = value;
		}

		// Token: 0x0600FC2C RID: 64556 RVA: 0x00634618 File Offset: 0x00632818
		public MetaInfoProperty(XmlElement element)
		{
			this.Name = element.GetAttribute("Name");
			if (element.HasAttribute("Access"))
			{
				this.Access = (MetaInfoAccess)Enum.Parse(typeof(MetaInfoAccess), element.GetAttribute("Access"));
			}
			else
			{
				this.Access = MetaInfoAccess.ReadWrite;
			}
			if (element.HasAttribute("Type"))
			{
				this.Type = (MetaInfoValueType)Enum.Parse(typeof(MetaInfoValueType), element.GetAttribute("Type"));
			}
			else
			{
				this.Type = MetaInfoValueType.String;
			}
			if (element.HasAttribute("Id"))
			{
				try
				{
					this.Id = new Guid(element.GetAttribute("Id"));
				}
				catch
				{
					this.Id = Guid.Empty;
				}
			}
			if (element.HasAttribute("Value"))
			{
				switch (this.Type)
				{
				case MetaInfoValueType.Integer:
					this.Value = int.Parse(element.GetAttribute("Value"), CultureInfo.InvariantCulture);
					return;
				case MetaInfoValueType.Time:
				case MetaInfoValueType.FileSystemTime:
					this.Value = DateTime.Parse(element.GetAttribute("Value"), CultureInfo.InvariantCulture);
					return;
				case MetaInfoValueType.Empty:
					this.Value = string.Empty;
					return;
				}
				this.Value = element.GetAttribute("Value");
			}
		}

		// Token: 0x0600FC2D RID: 64557 RVA: 0x006347A0 File Offset: 0x006329A0
		public MetaInfoProperty(SerializationInfoHelper infoHelper)
		{
			SerializationInfo info = infoHelper.Info;
			this.Name = info.GetString("Name");
			if (infoHelper.Contains("Access"))
			{
				this.Access = (MetaInfoAccess)Enum.Parse(typeof(MetaInfoAccess), info.GetString("Access"));
			}
			else
			{
				this.Access = MetaInfoAccess.ReadWrite;
			}
			if (infoHelper.Contains("Type"))
			{
				this.Type = (MetaInfoValueType)Enum.Parse(typeof(MetaInfoValueType), info.GetString("Type"));
			}
			else
			{
				this.Type = MetaInfoValueType.String;
			}
			if (infoHelper.Contains("Id"))
			{
				try
				{
					this.Id = new Guid(info.GetString("Id"));
				}
				catch
				{
					this.Id = Guid.Empty;
				}
			}
			if (infoHelper.Contains("Value"))
			{
				switch (this.Type)
				{
				case MetaInfoValueType.String:
				case MetaInfoValueType.StringVector:
				case MetaInfoValueType.Boolean:
				case MetaInfoValueType.IntegerVector:
				case MetaInfoValueType.Double:
				case MetaInfoValueType.LongText:
					goto IL_01B9;
				case MetaInfoValueType.Integer:
					this.Value = info.GetInt32("Value");
					return;
				case MetaInfoValueType.Time:
				case MetaInfoValueType.FileSystemTime:
					try
					{
						this.Value = info.GetDateTime("Value");
						return;
					}
					catch (FormatException)
					{
						string @string = info.GetString("Value");
						if (@string.EndsWith(" -0000"))
						{
							ULS.SendTraceTag(51385927U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FormatException on DateTime Parse {0}. Trim Ending ' -0000' to avoid timezone influence.", new object[] { @string });
							this.Value = DateTime.Parse(@string.Substring(0, @string.Length - 6), CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
							return;
						}
						throw;
					}
					break;
				case MetaInfoValueType.Empty:
					break;
				default:
					goto IL_01B9;
				}
				this.Value = string.Empty;
				return;
				IL_01B9:
				this.Value = info.GetString("Value");
			}
		}

		// Token: 0x17004D81 RID: 19841
		// (get) Token: 0x0600FC2E RID: 64558 RVA: 0x00634994 File Offset: 0x00632B94
		// (set) Token: 0x0600FC2F RID: 64559 RVA: 0x00634A12 File Offset: 0x00632C12
		public string TheString
		{
			get
			{
				if (this.m_String == null)
				{
					this.m_String = string.Concat(new object[]
					{
						this.Name,
						":",
						MetaInfoHandler.ConvertTypeToChar(this.Type),
						MetaInfoHandler.ConvertAccessToChar(this.Access),
						"|",
						this.Value,
						"\r\n"
					});
				}
				return this.m_String;
			}
			internal set
			{
				this.m_String = value;
			}
		}

		// Token: 0x17004D82 RID: 19842
		// (get) Token: 0x0600FC30 RID: 64560 RVA: 0x00634A1B File Offset: 0x00632C1B
		// (set) Token: 0x0600FC31 RID: 64561 RVA: 0x00634A23 File Offset: 0x00632C23
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17004D83 RID: 19843
		// (get) Token: 0x0600FC32 RID: 64562 RVA: 0x00634A2C File Offset: 0x00632C2C
		// (set) Token: 0x0600FC33 RID: 64563 RVA: 0x00634A34 File Offset: 0x00632C34
		public object Value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x17004D84 RID: 19844
		// (get) Token: 0x0600FC34 RID: 64564 RVA: 0x00634A40 File Offset: 0x00632C40
		public object ValueForWebProperties
		{
			get
			{
				if (this.Value == null)
				{
					return this.Value;
				}
				Type type = this.Value.GetType();
				if (type != typeof(string) && type != typeof(DateTime) && type != typeof(int) && type != typeof(bool))
				{
					return string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { this.Value });
				}
				if (type == typeof(string) && this.Type == MetaInfoValueType.Boolean)
				{
					return bool.Parse((string)this.Value);
				}
				return this.Value;
			}
		}

		// Token: 0x17004D85 RID: 19845
		// (get) Token: 0x0600FC35 RID: 64565 RVA: 0x00634B08 File Offset: 0x00632D08
		// (set) Token: 0x0600FC36 RID: 64566 RVA: 0x00634B10 File Offset: 0x00632D10
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x17004D86 RID: 19846
		// (get) Token: 0x0600FC37 RID: 64567 RVA: 0x00634B19 File Offset: 0x00632D19
		// (set) Token: 0x0600FC38 RID: 64568 RVA: 0x00634B21 File Offset: 0x00632D21
		public MetaInfoValueType Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x17004D87 RID: 19847
		// (get) Token: 0x0600FC39 RID: 64569 RVA: 0x00634B2A File Offset: 0x00632D2A
		// (set) Token: 0x0600FC3A RID: 64570 RVA: 0x00634B32 File Offset: 0x00632D32
		public MetaInfoAccess Access
		{
			get
			{
				return this.m_Access;
			}
			set
			{
				this.m_Access = value;
			}
		}

		// Token: 0x0600FC3B RID: 64571 RVA: 0x00634B3C File Offset: 0x00632D3C
		public void Serialize(SerializationInfo info)
		{
			if (this.Access == MetaInfoAccess.NoAccess)
			{
				return;
			}
			info.AddValue("Name", this.Name);
			info.AddValue("Type", this.Type.ToString());
			info.AddValue("Access", this.Access.ToString());
			info.AddValue("Value", this.Value);
			if (this.Id != Guid.Empty)
			{
				info.AddValue("Id", this.Id);
			}
		}

		// Token: 0x04009B87 RID: 39815
		private string m_String;

		// Token: 0x04009B88 RID: 39816
		private string m_Name;

		// Token: 0x04009B89 RID: 39817
		private object m_Value;

		// Token: 0x04009B8A RID: 39818
		private MetaInfoAccess m_Access;

		// Token: 0x04009B8B RID: 39819
		private MetaInfoValueType m_Type;

		// Token: 0x04009B8C RID: 39820
		private Guid m_Id;
	}
}

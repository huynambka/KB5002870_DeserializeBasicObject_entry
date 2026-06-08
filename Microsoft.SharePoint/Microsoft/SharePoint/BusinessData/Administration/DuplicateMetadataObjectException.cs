using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C8 RID: 13768
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class DuplicateMetadataObjectException : MetadataException
	{
		// Token: 0x06020019 RID: 131097 RVA: 0x00B167F0 File Offset: 0x00B149F0
		public DuplicateMetadataObjectException()
		{
			if (base.GetType().Equals(typeof(DuplicateMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602001A RID: 131098 RVA: 0x00B1684C File Offset: 0x00B14A4C
		internal DuplicateMetadataObjectException(DuplicateMetadataObjectExceptionState state)
			: base(state)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			this.duplicateFieldName = state.DuplicateFieldName;
			this.duplicateMetadataObjectName = state.DuplicateMetadataObjectName;
		}

		// Token: 0x0602001B RID: 131099 RVA: 0x00B168B0 File Offset: 0x00B14AB0
		public DuplicateMetadataObjectException(string DuplicateMetadataObjectName, string DuplicateFieldName, Type metadataObjectType)
			: base(metadataObjectType)
		{
			this.Initialize(DuplicateMetadataObjectName, DuplicateFieldName, metadataObjectType);
			if (base.GetType().Equals(typeof(DuplicateMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602001C RID: 131100 RVA: 0x00B16914 File Offset: 0x00B14B14
		public DuplicateMetadataObjectException(string message)
			: base(message)
		{
			if (base.GetType().Equals(typeof(DuplicateMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602001D RID: 131101 RVA: 0x00B16970 File Offset: 0x00B14B70
		public DuplicateMetadataObjectException(string message, string DuplicateMetadataObjectName, string DuplicateFieldName, Type metadataObjectType)
			: base(message, metadataObjectType)
		{
			this.Initialize(DuplicateMetadataObjectName, DuplicateFieldName, metadataObjectType);
			if (base.GetType().Equals(typeof(DuplicateMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602001E RID: 131102 RVA: 0x00B169D8 File Offset: 0x00B14BD8
		public DuplicateMetadataObjectException(string message, Exception inner)
			: base(message, inner)
		{
			if (base.GetType().Equals(typeof(DuplicateMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602001F RID: 131103 RVA: 0x00B16A34 File Offset: 0x00B14C34
		public DuplicateMetadataObjectException(string message, Exception inner, string DuplicateMetadataObjectName, string DuplicateFieldName, Type metadataObjectType)
			: base(message, inner, metadataObjectType)
		{
			this.Initialize(DuplicateMetadataObjectName, DuplicateFieldName, metadataObjectType);
			if (base.GetType().Equals(typeof(DuplicateMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020020 RID: 131104 RVA: 0x00B16AA0 File Offset: 0x00B14CA0
		protected DuplicateMetadataObjectException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.DuplicateMetadataObjectName = info.GetString("DuplicateMetadataObjectName");
			this.DuplicateFieldName = info.GetString("DuplicateFieldName");
			if (base.GetType().Equals(typeof(DuplicateMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020021 RID: 131105 RVA: 0x00B16B2C File Offset: 0x00B14D2C
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("DuplicateMetadataObjectName", this.DuplicateMetadataObjectName);
			info.AddValue("DuplicateFieldName", this.DuplicateFieldName);
		}

		// Token: 0x1700A44C RID: 42060
		// (get) Token: 0x06020022 RID: 131106 RVA: 0x00B16B68 File Offset: 0x00B14D68
		internal override MetadataExceptionState State
		{
			get
			{
				DuplicateMetadataObjectExceptionState duplicateMetadataObjectExceptionState = new DuplicateMetadataObjectExceptionState();
				this.FillState(duplicateMetadataObjectExceptionState);
				return duplicateMetadataObjectExceptionState;
			}
		}

		// Token: 0x06020023 RID: 131107 RVA: 0x00B16B84 File Offset: 0x00B14D84
		internal override void FillState(MetadataExceptionState state)
		{
			DuplicateMetadataObjectExceptionState duplicateMetadataObjectExceptionState = state as DuplicateMetadataObjectExceptionState;
			base.FillState(duplicateMetadataObjectExceptionState);
			duplicateMetadataObjectExceptionState.DuplicateFieldName = this.duplicateFieldName;
			duplicateMetadataObjectExceptionState.DuplicateMetadataObjectName = this.duplicateMetadataObjectName;
		}

		// Token: 0x1700A44D RID: 42061
		// (get) Token: 0x06020024 RID: 131108 RVA: 0x00B16BB7 File Offset: 0x00B14DB7
		// (set) Token: 0x06020025 RID: 131109 RVA: 0x00B16BBF File Offset: 0x00B14DBF
		public string DuplicateFieldName
		{
			get
			{
				return this.duplicateFieldName;
			}
			set
			{
				this.duplicateFieldName = value;
			}
		}

		// Token: 0x1700A44E RID: 42062
		// (get) Token: 0x06020026 RID: 131110 RVA: 0x00B16BC8 File Offset: 0x00B14DC8
		// (set) Token: 0x06020027 RID: 131111 RVA: 0x00B16BD0 File Offset: 0x00B14DD0
		public string DuplicateMetadataObjectName
		{
			get
			{
				return this.duplicateMetadataObjectName;
			}
			set
			{
				this.duplicateMetadataObjectName = value;
			}
		}

		// Token: 0x1700A44F RID: 42063
		// (get) Token: 0x06020028 RID: 131112 RVA: 0x00B16BDC File Offset: 0x00B14DDC
		public override string Message
		{
			get
			{
				if (!base.HasExplicitMessage)
				{
					string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
					return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DuplicateMetadataObjectException_DefaultMessageAdmin"), new object[] { text, this.DuplicateMetadataObjectName, this.DuplicateFieldName });
				}
				return base.Message;
			}
		}

		// Token: 0x06020029 RID: 131113 RVA: 0x00B16C5C File Offset: 0x00B14E5C
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		public override string ToString()
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
				string text2 = string.Concat(new string[] { "The ", text, " with Name '", this.DuplicateMetadataObjectName, "' has an Duplicate value in Field '", this.DuplicateFieldName, "'." });
				text2 = text2 + "\nStack Trace: " + this.StackTrace + "\n";
				if (base.InnerException != null)
				{
					text2 += "\n------------------------\n";
					text2 += "Inner Exception: \n";
					text2 = text2 + base.InnerException.ToString() + "\n";
				}
				return text2;
			}
			return base.ToString();
		}

		// Token: 0x0602002A RID: 131114 RVA: 0x00B16D2F File Offset: 0x00B14F2F
		protected void Initialize(string DuplicateMetadataObjectName, string DuplicateFieldName, Type metadataObjectType)
		{
			if (!string.IsNullOrEmpty(DuplicateFieldName))
			{
				this.DuplicateFieldName = DuplicateFieldName;
			}
			if (!string.IsNullOrEmpty(DuplicateMetadataObjectName))
			{
				this.DuplicateMetadataObjectName = DuplicateMetadataObjectName;
			}
			if (metadataObjectType != null)
			{
				base.MetadataObjectType = metadataObjectType;
			}
		}

		// Token: 0x0401A3DE RID: 107486
		private string duplicateFieldName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

		// Token: 0x0401A3DF RID: 107487
		private string duplicateMetadataObjectName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");
	}
}

using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D6 RID: 13782
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class InvalidMetadataObjectException : MetadataException
	{
		// Token: 0x060200AB RID: 131243 RVA: 0x00B1965C File Offset: 0x00B1785C
		public InvalidMetadataObjectException()
		{
			if (base.GetType().Equals(typeof(InvalidMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200AC RID: 131244 RVA: 0x00B196B8 File Offset: 0x00B178B8
		internal InvalidMetadataObjectException(InvalidMetadataObjectExceptionState state)
			: base(state)
		{
			this.invalidFieldName = state.InvalidFieldName;
			this.invalidMetadataObjectId = state.InvalidMetadataObjectId;
			this.invalidMetadataObjectName = state.InvalidMetadataObjectName;
		}

		// Token: 0x060200AD RID: 131245 RVA: 0x00B1971C File Offset: 0x00B1791C
		public InvalidMetadataObjectException(uint invalidMetadataObjectId, string invalidMetadataObjectName, string invalidFieldName, Type metadataObjectType)
			: base(metadataObjectType)
		{
			this.Initialize(invalidMetadataObjectId, invalidMetadataObjectName, invalidFieldName, metadataObjectType);
			if (base.GetType().Equals(typeof(InvalidMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200AE RID: 131246 RVA: 0x00B19784 File Offset: 0x00B17984
		public InvalidMetadataObjectException(string message)
			: base(message)
		{
			if (base.GetType().Equals(typeof(InvalidMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200AF RID: 131247 RVA: 0x00B197E0 File Offset: 0x00B179E0
		public InvalidMetadataObjectException(string message, uint invalidMetadataObjectId, string invalidMetadataObjectName, string invalidFieldName, Type metadataObjectType)
			: base(message, metadataObjectType)
		{
			this.Initialize(invalidMetadataObjectId, invalidMetadataObjectName, invalidFieldName, metadataObjectType);
			if (base.GetType().Equals(typeof(InvalidMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200B0 RID: 131248 RVA: 0x00B1984C File Offset: 0x00B17A4C
		public InvalidMetadataObjectException(string message, Exception inner)
			: base(message, inner)
		{
			if (base.GetType().Equals(typeof(InvalidMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200B1 RID: 131249 RVA: 0x00B198A8 File Offset: 0x00B17AA8
		public InvalidMetadataObjectException(string message, Exception inner, uint invalidMetadataObjectId, string invalidMetadataObjectName, string invalidFieldName, Type metadataObjectType)
			: base(message, inner, metadataObjectType)
		{
			this.Initialize(invalidMetadataObjectId, invalidMetadataObjectName, invalidFieldName, metadataObjectType);
			if (base.GetType().Equals(typeof(InvalidMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200B2 RID: 131250 RVA: 0x00B19914 File Offset: 0x00B17B14
		protected InvalidMetadataObjectException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.invalidMetadataObjectId = info.GetUInt32("invalidMetadataObjectId");
			this.invalidMetadataObjectName = info.GetString("invalidMetadataObjectName");
			this.invalidFieldName = info.GetString("invalidFieldName");
			if (base.GetType().Equals(typeof(InvalidMetadataObjectException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200B3 RID: 131251 RVA: 0x00B199B4 File Offset: 0x00B17BB4
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("invalidMetadataObjectId", this.invalidMetadataObjectId);
			info.AddValue("invalidMetadataObjectName", this.invalidMetadataObjectName);
			info.AddValue("invalidFieldName", this.invalidFieldName);
		}

		// Token: 0x1700A470 RID: 42096
		// (get) Token: 0x060200B4 RID: 131252 RVA: 0x00B19A0C File Offset: 0x00B17C0C
		internal override MetadataExceptionState State
		{
			get
			{
				InvalidMetadataObjectExceptionState invalidMetadataObjectExceptionState = new InvalidMetadataObjectExceptionState();
				this.FillState(invalidMetadataObjectExceptionState);
				return invalidMetadataObjectExceptionState;
			}
		}

		// Token: 0x060200B5 RID: 131253 RVA: 0x00B19A28 File Offset: 0x00B17C28
		internal override void FillState(MetadataExceptionState state)
		{
			InvalidMetadataObjectExceptionState invalidMetadataObjectExceptionState = state as InvalidMetadataObjectExceptionState;
			base.FillState(invalidMetadataObjectExceptionState);
			invalidMetadataObjectExceptionState.InvalidFieldName = this.invalidFieldName;
			invalidMetadataObjectExceptionState.InvalidMetadataObjectId = this.invalidMetadataObjectId;
			invalidMetadataObjectExceptionState.InvalidMetadataObjectName = this.invalidMetadataObjectName;
		}

		// Token: 0x1700A471 RID: 42097
		// (get) Token: 0x060200B6 RID: 131254 RVA: 0x00B19A67 File Offset: 0x00B17C67
		// (set) Token: 0x060200B7 RID: 131255 RVA: 0x00B19A6F File Offset: 0x00B17C6F
		public string InvalidFieldName
		{
			get
			{
				return this.invalidFieldName;
			}
			set
			{
				this.invalidFieldName = value;
			}
		}

		// Token: 0x1700A472 RID: 42098
		// (get) Token: 0x060200B8 RID: 131256 RVA: 0x00B19A78 File Offset: 0x00B17C78
		// (set) Token: 0x060200B9 RID: 131257 RVA: 0x00B19A80 File Offset: 0x00B17C80
		public uint InvalidMetadataObjectId
		{
			get
			{
				return this.invalidMetadataObjectId;
			}
			set
			{
				this.invalidMetadataObjectId = value;
			}
		}

		// Token: 0x1700A473 RID: 42099
		// (get) Token: 0x060200BA RID: 131258 RVA: 0x00B19A89 File Offset: 0x00B17C89
		// (set) Token: 0x060200BB RID: 131259 RVA: 0x00B19A91 File Offset: 0x00B17C91
		public string InvalidMetadataObjectName
		{
			get
			{
				return this.invalidMetadataObjectName;
			}
			set
			{
				this.invalidMetadataObjectName = value;
			}
		}

		// Token: 0x1700A474 RID: 42100
		// (get) Token: 0x060200BC RID: 131260 RVA: 0x00B19A9C File Offset: 0x00B17C9C
		public override string Message
		{
			get
			{
				if (!base.HasExplicitMessage)
				{
					string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
					return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataObjectException_DefaultMessage"), new object[] { text, this.InvalidMetadataObjectName, this.InvalidMetadataObjectId, this.InvalidFieldName });
				}
				return base.Message;
			}
		}

		// Token: 0x060200BD RID: 131261 RVA: 0x00B19B28 File Offset: 0x00B17D28
		public override string ToString()
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
				string text2 = string.Concat(new object[] { "The ", text, " with Name '", this.invalidMetadataObjectName, "' and Id '", this.invalidMetadataObjectId, "' has an invalid value in Field '", this.InvalidFieldName, "'." });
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

		// Token: 0x060200BE RID: 131262 RVA: 0x00B19C12 File Offset: 0x00B17E12
		protected void Initialize(uint invalidMetadataObjectIdParameter, string invalidMetadataObjectNameParameter, string invalidFieldNameParameter, Type metadataObjectType)
		{
			if (invalidMetadataObjectIdParameter != 0U)
			{
				this.InvalidMetadataObjectId = invalidMetadataObjectIdParameter;
			}
			if (!string.IsNullOrEmpty(invalidFieldNameParameter))
			{
				this.InvalidFieldName = invalidFieldNameParameter;
			}
			if (!string.IsNullOrEmpty(invalidMetadataObjectNameParameter))
			{
				this.InvalidMetadataObjectName = invalidMetadataObjectNameParameter;
			}
			if (metadataObjectType != null)
			{
				base.MetadataObjectType = metadataObjectType;
			}
		}

		// Token: 0x0401A419 RID: 107545
		private string invalidFieldName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

		// Token: 0x0401A41A RID: 107546
		private uint invalidMetadataObjectId;

		// Token: 0x0401A41B RID: 107547
		private string invalidMetadataObjectName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");
	}
}

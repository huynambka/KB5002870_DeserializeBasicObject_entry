using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D8 RID: 13784
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class InvalidMetadataPropertyException : MetadataException
	{
		// Token: 0x060200C1 RID: 131265 RVA: 0x00B19C60 File Offset: 0x00B17E60
		public InvalidMetadataPropertyException()
		{
			if (base.GetType().Equals(typeof(InvalidMetadataPropertyException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200C2 RID: 131266 RVA: 0x00B19CBC File Offset: 0x00B17EBC
		internal InvalidMetadataPropertyException(InvalidMetadataPropertyExceptionState state)
			: base(state)
		{
			this.storedInvalidPropertyName = state.InvalidPropertyName;
			this.storedMetadataObjectName = state.MetadataObjectName;
		}

		// Token: 0x060200C3 RID: 131267 RVA: 0x00B19D14 File Offset: 0x00B17F14
		public InvalidMetadataPropertyException(Type metadataObjectType)
			: base(metadataObjectType)
		{
			if (base.GetType().Equals(typeof(InvalidMetadataPropertyException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200C4 RID: 131268 RVA: 0x00B19D70 File Offset: 0x00B17F70
		public InvalidMetadataPropertyException(string invalidPropertyName, string metadataObjectName, Type metadataObjectType)
			: base(metadataObjectType)
		{
			this.storedInvalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
			this.storedMetadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
			if (base.GetType().Equals(typeof(InvalidMetadataPropertyException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200C5 RID: 131269 RVA: 0x00B19DF0 File Offset: 0x00B17FF0
		public InvalidMetadataPropertyException(string message)
			: base(message)
		{
			if (base.GetType().Equals(typeof(InvalidMetadataPropertyException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200C6 RID: 131270 RVA: 0x00B19E4C File Offset: 0x00B1804C
		public InvalidMetadataPropertyException(string message, string invalidPropertyName, string metadataObjectName, Type metadataObjectType)
			: base(message, metadataObjectType)
		{
			this.storedInvalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
			this.storedMetadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
			if (base.GetType().Equals(typeof(InvalidMetadataPropertyException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200C7 RID: 131271 RVA: 0x00B19ECC File Offset: 0x00B180CC
		public InvalidMetadataPropertyException(string message, Exception inner)
			: base(message, inner)
		{
			if (base.GetType().Equals(typeof(InvalidMetadataPropertyException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200C8 RID: 131272 RVA: 0x00B19F28 File Offset: 0x00B18128
		public InvalidMetadataPropertyException(string message, Exception inner, string invalidPropertyName, string metadataObjectName, Type metadataObjectType)
			: base(message, inner, metadataObjectType)
		{
			this.storedInvalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
			this.storedMetadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
			if (base.GetType().Equals(typeof(InvalidMetadataPropertyException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200C9 RID: 131273 RVA: 0x00B19FAC File Offset: 0x00B181AC
		protected InvalidMetadataPropertyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.storedInvalidPropertyName = info.GetString("invalidPropertyName");
			this.storedMetadataObjectName = info.GetString("metadataObjectName");
			if (base.GetType().Equals(typeof(InvalidMetadataPropertyException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x060200CA RID: 131274 RVA: 0x00B1A038 File Offset: 0x00B18238
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("invalidPropertyName", this.storedInvalidPropertyName);
			info.AddValue("metadataObjectName", this.storedMetadataObjectName);
		}

		// Token: 0x1700A476 RID: 42102
		// (get) Token: 0x060200CB RID: 131275 RVA: 0x00B1A074 File Offset: 0x00B18274
		internal override MetadataExceptionState State
		{
			get
			{
				InvalidMetadataPropertyExceptionState invalidMetadataPropertyExceptionState = new InvalidMetadataPropertyExceptionState();
				this.FillState(invalidMetadataPropertyExceptionState);
				return invalidMetadataPropertyExceptionState;
			}
		}

		// Token: 0x060200CC RID: 131276 RVA: 0x00B1A090 File Offset: 0x00B18290
		internal override void FillState(MetadataExceptionState state)
		{
			InvalidMetadataPropertyExceptionState invalidMetadataPropertyExceptionState = state as InvalidMetadataPropertyExceptionState;
			base.FillState(invalidMetadataPropertyExceptionState);
			invalidMetadataPropertyExceptionState.InvalidPropertyName = this.storedInvalidPropertyName;
			invalidMetadataPropertyExceptionState.MetadataObjectName = this.storedMetadataObjectName;
		}

		// Token: 0x1700A477 RID: 42103
		// (get) Token: 0x060200CD RID: 131277 RVA: 0x00B1A0C3 File Offset: 0x00B182C3
		// (set) Token: 0x060200CE RID: 131278 RVA: 0x00B1A0CB File Offset: 0x00B182CB
		public string InvalidPropertyName
		{
			get
			{
				return this.storedInvalidPropertyName;
			}
			set
			{
				this.storedInvalidPropertyName = value;
			}
		}

		// Token: 0x1700A478 RID: 42104
		// (get) Token: 0x060200CF RID: 131279 RVA: 0x00B1A0D4 File Offset: 0x00B182D4
		// (set) Token: 0x060200D0 RID: 131280 RVA: 0x00B1A0DC File Offset: 0x00B182DC
		public string MetadataObjectName
		{
			get
			{
				return this.storedMetadataObjectName;
			}
			set
			{
				this.storedMetadataObjectName = value;
			}
		}

		// Token: 0x1700A479 RID: 42105
		// (get) Token: 0x060200D1 RID: 131281 RVA: 0x00B1A0E8 File Offset: 0x00B182E8
		public override string Message
		{
			get
			{
				if (!base.HasExplicitMessage)
				{
					string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
					return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataPropertyException_DefaultMessage"), new object[] { this.MetadataObjectName, text, this.InvalidPropertyName });
				}
				return base.Message;
			}
		}

		// Token: 0x060200D2 RID: 131282 RVA: 0x00B1A168 File Offset: 0x00B18368
		public override string ToString()
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
				string text2 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataPropertyException_DefaultMessage"), new object[] { this.MetadataObjectName, text, this.InvalidPropertyName });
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

		// Token: 0x0401A41E RID: 107550
		private string storedInvalidPropertyName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

		// Token: 0x0401A41F RID: 107551
		private string storedMetadataObjectName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");
	}
}

using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C5 RID: 13765
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class MetadataException : Exception
	{
		// Token: 0x0601FFF4 RID: 131060 RVA: 0x00B15F20 File Offset: 0x00B14120
		public MetadataException()
		{
			this.explicitMessage = false;
			if (base.GetType().Equals(typeof(MetadataException)))
			{
				this.LogEvent();
			}
		}

		// Token: 0x0601FFF5 RID: 131061 RVA: 0x00B15F54 File Offset: 0x00B14154
		internal MetadataException(MetadataExceptionState state)
			: base(state.Message)
		{
			this.explicitMessage = state.ExplicitMessage;
			this.metadataObjectTypeName = state.MetadataObjectTypeName;
			this.serverStackTrace = state.ServerStackTrace;
			this.innerExceptionToStringed = state.InnerExceptionToStringed;
		}

		// Token: 0x0601FFF6 RID: 131062 RVA: 0x00B15FA4 File Offset: 0x00B141A4
		public MetadataException(Type metadataObjectType)
		{
			if (metadataObjectType == null)
			{
				throw new ArgumentNullException("metadataObjectType");
			}
			this.metadataObjectTypeName = metadataObjectType.AssemblyQualifiedName;
			this.explicitMessage = false;
			if (base.GetType().Equals(typeof(MetadataException)))
			{
				this.LogEvent();
			}
		}

		// Token: 0x0601FFF7 RID: 131063 RVA: 0x00B16002 File Offset: 0x00B14202
		public MetadataException(string message)
			: base(message)
		{
			if (string.IsNullOrEmpty(message))
			{
				this.explicitMessage = false;
			}
			if (base.GetType().Equals(typeof(MetadataException)))
			{
				this.LogEvent();
			}
		}

		// Token: 0x0601FFF8 RID: 131064 RVA: 0x00B16040 File Offset: 0x00B14240
		public MetadataException(string message, Type metadataObjectType)
			: base(message)
		{
			if (metadataObjectType == null)
			{
				throw new ArgumentNullException("metadataObjectType");
			}
			this.metadataObjectTypeName = metadataObjectType.AssemblyQualifiedName;
			if (string.IsNullOrEmpty(message))
			{
				this.explicitMessage = false;
			}
			if (base.GetType().Equals(typeof(MetadataException)))
			{
				this.LogEvent();
			}
		}

		// Token: 0x0601FFF9 RID: 131065 RVA: 0x00B160A7 File Offset: 0x00B142A7
		public MetadataException(string message, Exception inner)
			: base(message, inner)
		{
			if (string.IsNullOrEmpty(message))
			{
				this.explicitMessage = false;
			}
			if (base.GetType().Equals(typeof(MetadataException)))
			{
				this.LogEvent();
			}
		}

		// Token: 0x0601FFFA RID: 131066 RVA: 0x00B160E4 File Offset: 0x00B142E4
		public MetadataException(string message, Exception inner, Type metadataObjectType)
			: base(message, inner)
		{
			if (metadataObjectType == null)
			{
				throw new ArgumentNullException("metadataObjectType");
			}
			this.metadataObjectTypeName = metadataObjectType.AssemblyQualifiedName;
			if (string.IsNullOrEmpty(message))
			{
				this.explicitMessage = false;
			}
			if (base.GetType().Equals(typeof(MetadataException)))
			{
				this.LogEvent();
			}
		}

		// Token: 0x0601FFFB RID: 131067 RVA: 0x00B1614C File Offset: 0x00B1434C
		protected MetadataException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.metadataObjectTypeName = info.GetString("metadataObjectTypeName");
			this.explicitMessage = info.GetBoolean("explicitMessage");
			this.serverStackTrace = info.GetString("serverStackTrace");
			this.serverStackTrace = ((this.serverStackTrace.Length == 0) ? null : this.serverStackTrace);
			if (base.GetType().Equals(typeof(MetadataException)))
			{
				this.LogEvent();
			}
		}

		// Token: 0x0601FFFC RID: 131068 RVA: 0x00B161E4 File Offset: 0x00B143E4
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("metadataObjectTypeName", this.metadataObjectTypeName);
			info.AddValue("explicitMessage", this.explicitMessage);
			info.AddValue("serverStackTrace", (this.serverStackTrace != null) ? this.serverStackTrace : string.Empty);
		}

		// Token: 0x1700A443 RID: 42051
		// (get) Token: 0x0601FFFD RID: 131069 RVA: 0x00B1624C File Offset: 0x00B1444C
		internal virtual MetadataExceptionState State
		{
			get
			{
				MetadataExceptionState metadataExceptionState = new MetadataExceptionState();
				this.FillState(metadataExceptionState);
				return metadataExceptionState;
			}
		}

		// Token: 0x0601FFFE RID: 131070 RVA: 0x00B16268 File Offset: 0x00B14468
		internal virtual void FillState(MetadataExceptionState state)
		{
			state.ExplicitMessage = this.explicitMessage;
			state.MetadataObjectTypeName = this.metadataObjectTypeName;
			state.Message = this.Message;
			state.ServerStackTrace = this.StackTrace;
			state.InnerExceptionToStringed = ((base.InnerException != null) ? base.InnerException.ToString() : null);
			state.InnerExceptionTypeFullName = ((base.InnerException != null) ? base.InnerException.GetType().FullName : null);
		}

		// Token: 0x1700A444 RID: 42052
		// (get) Token: 0x0601FFFF RID: 131071 RVA: 0x00B162E2 File Offset: 0x00B144E2
		// (set) Token: 0x06020000 RID: 131072 RVA: 0x00B162F0 File Offset: 0x00B144F0
		public Type MetadataObjectType
		{
			get
			{
				return Type.GetType(this.metadataObjectTypeName, true);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.metadataObjectTypeName = value.AssemblyQualifiedName;
			}
		}

		// Token: 0x1700A445 RID: 42053
		// (get) Token: 0x06020001 RID: 131073 RVA: 0x00B16312 File Offset: 0x00B14512
		// (set) Token: 0x06020002 RID: 131074 RVA: 0x00B1631A File Offset: 0x00B1451A
		public string ServerStackTrace
		{
			get
			{
				return this.serverStackTrace;
			}
			set
			{
				this.serverStackTrace = value;
			}
		}

		// Token: 0x1700A446 RID: 42054
		// (get) Token: 0x06020003 RID: 131075 RVA: 0x00B16323 File Offset: 0x00B14523
		public bool HasExplicitMessage
		{
			get
			{
				return this.explicitMessage;
			}
		}

		// Token: 0x1700A447 RID: 42055
		// (get) Token: 0x06020004 RID: 131076 RVA: 0x00B1632C File Offset: 0x00B1452C
		public override string Message
		{
			get
			{
				if (!this.HasExplicitMessage)
				{
					return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_DefaultMessage"), new object[]
					{
						base.Message,
						(this.metadataObjectTypeName != null) ? this.MetadataObjectType.Name : ""
					});
				}
				return base.Message;
			}
		}

		// Token: 0x06020005 RID: 131077 RVA: 0x00B16390 File Offset: 0x00B14590
		public override string ToString()
		{
			string text = ((this.innerExceptionToStringed != null) ? string.Format(CultureInfo.CurrentCulture, "Server side exception: {0}", new object[] { this.innerExceptionToStringed }) : string.Empty);
			if (!this.HasExplicitMessage)
			{
				string text2 = this.Message + "\n(Exception thrown by MetadataObject of Type '" + this.MetadataObjectType.Name + "')";
				text2 = text2 + "\nStack Trace: " + this.StackTrace + "\n";
				if (base.InnerException != null)
				{
					text2 += "\n------------------------\n";
					text2 += "Inner Exception: \n";
					text2 = text2 + base.InnerException.ToString() + "\n";
				}
				text2 += "\n------------------------\n";
				return text2 + text;
			}
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Concatenator"), new object[]
			{
				base.ToString(),
				text
			});
		}

		// Token: 0x06020006 RID: 131078 RVA: 0x00B1648B File Offset: 0x00B1468B
		protected void LogEvent()
		{
		}

		// Token: 0x0401A3D7 RID: 107479
		private bool explicitMessage = true;

		// Token: 0x0401A3D8 RID: 107480
		private string metadataObjectTypeName;

		// Token: 0x0401A3D9 RID: 107481
		private string serverStackTrace;

		// Token: 0x0401A3DA RID: 107482
		private string innerExceptionToStringed;
	}
}

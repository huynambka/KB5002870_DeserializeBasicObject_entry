using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035CE RID: 13774
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class ExceededMetadataObjectLimitException : MetadataException
	{
		// Token: 0x0602006B RID: 131179 RVA: 0x00B1845C File Offset: 0x00B1665C
		public ExceededMetadataObjectLimitException()
		{
			if (base.GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602006C RID: 131180 RVA: 0x00B18481 File Offset: 0x00B16681
		internal ExceededMetadataObjectLimitException(ExceededMetadataObjectLimitExceptionState state)
			: base(state)
		{
			this.limit = state.Limit;
		}

		// Token: 0x0602006D RID: 131181 RVA: 0x00B18496 File Offset: 0x00B16696
		public ExceededMetadataObjectLimitException(Type metadataObjectType, int limit)
			: base(metadataObjectType)
		{
			this.limit = limit;
			if (base.GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602006E RID: 131182 RVA: 0x00B184C3 File Offset: 0x00B166C3
		public ExceededMetadataObjectLimitException(string message)
			: base(message)
		{
			if (base.GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602006F RID: 131183 RVA: 0x00B184E9 File Offset: 0x00B166E9
		public ExceededMetadataObjectLimitException(string message, Type metadataObjectType, int limit)
			: base(message, metadataObjectType)
		{
			this.limit = limit;
			if (base.GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020070 RID: 131184 RVA: 0x00B18517 File Offset: 0x00B16717
		public ExceededMetadataObjectLimitException(string message, Exception inner)
			: base(message, inner)
		{
			if (base.GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020071 RID: 131185 RVA: 0x00B1853E File Offset: 0x00B1673E
		public ExceededMetadataObjectLimitException(string message, Exception inner, Type metadataObjectType, int limit)
			: base(message, inner, metadataObjectType)
		{
			this.limit = limit;
			if (base.GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020072 RID: 131186 RVA: 0x00B1856E File Offset: 0x00B1676E
		protected ExceededMetadataObjectLimitException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info != null)
			{
				this.limit = info.GetInt32("exceededMetadataObjectLimitId");
			}
			if (base.GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020073 RID: 131187 RVA: 0x00B185A9 File Offset: 0x00B167A9
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			if (info != null)
			{
				info.AddValue("exceededMetadataObjectLimitId", this.limit);
			}
		}

		// Token: 0x1700A464 RID: 42084
		// (get) Token: 0x06020074 RID: 131188 RVA: 0x00B185C8 File Offset: 0x00B167C8
		internal override MetadataExceptionState State
		{
			get
			{
				ExceededMetadataObjectLimitExceptionState exceededMetadataObjectLimitExceptionState = new ExceededMetadataObjectLimitExceptionState();
				this.FillState(exceededMetadataObjectLimitExceptionState);
				return exceededMetadataObjectLimitExceptionState;
			}
		}

		// Token: 0x06020075 RID: 131189 RVA: 0x00B185E4 File Offset: 0x00B167E4
		internal override void FillState(MetadataExceptionState state)
		{
			ExceededMetadataObjectLimitExceptionState exceededMetadataObjectLimitExceptionState = state as ExceededMetadataObjectLimitExceptionState;
			base.FillState(exceededMetadataObjectLimitExceptionState);
			exceededMetadataObjectLimitExceptionState.Limit = this.limit;
		}

		// Token: 0x1700A465 RID: 42085
		// (get) Token: 0x06020076 RID: 131190 RVA: 0x00B1860B File Offset: 0x00B1680B
		// (set) Token: 0x06020077 RID: 131191 RVA: 0x00B18613 File Offset: 0x00B16813
		public int Limit
		{
			get
			{
				return this.limit;
			}
			set
			{
				this.limit = value;
			}
		}

		// Token: 0x1700A466 RID: 42086
		// (get) Token: 0x06020078 RID: 131192 RVA: 0x00B1861C File Offset: 0x00B1681C
		public override string Message
		{
			get
			{
				if (!base.HasExplicitMessage)
				{
					string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
					return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ExceededMetadataObjectLimitException_DefaultMessage"), new object[] { text });
				}
				return base.Message;
			}
		}

		// Token: 0x06020079 RID: 131193 RVA: 0x00B18688 File Offset: 0x00B16888
		public override string ToString()
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
				string text2 = "<unknown>";
				string text3 = text + " exceeded an internal limit of '" + text2 + "'";
				text3 = text3 + "\nStack Trace: " + this.StackTrace + "\n";
				if (base.InnerException != null)
				{
					text3 += "\n------------------------\n";
					text3 += "Inner Exception: \n";
					text3 = text3 + base.InnerException.ToString() + "\n";
				}
				return text3;
			}
			return base.ToString();
		}

		// Token: 0x0401A400 RID: 107520
		private int limit;
	}
}

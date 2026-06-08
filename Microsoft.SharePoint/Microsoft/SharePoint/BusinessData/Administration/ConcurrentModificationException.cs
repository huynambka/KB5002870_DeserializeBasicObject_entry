using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C6 RID: 13766
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class ConcurrentModificationException : MetadataException
	{
		// Token: 0x06020007 RID: 131079 RVA: 0x00B1648D File Offset: 0x00B1468D
		public ConcurrentModificationException()
		{
			if (base.GetType().Equals(typeof(ConcurrentModificationException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020008 RID: 131080 RVA: 0x00B164B2 File Offset: 0x00B146B2
		internal ConcurrentModificationException(ConcurrentModificationExceptionState state)
			: base(state)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			this.metadataObjectId = state.MetadataObjectId;
		}

		// Token: 0x06020009 RID: 131081 RVA: 0x00B164D5 File Offset: 0x00B146D5
		public ConcurrentModificationException(uint metadataObjectId, Type metadataObjectType)
			: base(metadataObjectType)
		{
			this.metadataObjectId = metadataObjectId;
			if (base.GetType().Equals(typeof(ConcurrentModificationException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602000A RID: 131082 RVA: 0x00B16502 File Offset: 0x00B14702
		public ConcurrentModificationException(string message)
			: base(message)
		{
			if (base.GetType().Equals(typeof(ConcurrentModificationException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602000B RID: 131083 RVA: 0x00B16528 File Offset: 0x00B14728
		public ConcurrentModificationException(string message, uint metadataObjectId, Type metadataObjectType)
			: base(message, metadataObjectType)
		{
			this.metadataObjectId = metadataObjectId;
			if (base.GetType().Equals(typeof(ConcurrentModificationException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602000C RID: 131084 RVA: 0x00B16556 File Offset: 0x00B14756
		public ConcurrentModificationException(string message, Exception inner)
			: base(message, inner)
		{
			if (base.GetType().Equals(typeof(ConcurrentModificationException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602000D RID: 131085 RVA: 0x00B1657D File Offset: 0x00B1477D
		public ConcurrentModificationException(string message, Exception inner, uint metadataObjectId, Type metadataObjectType)
			: base(message, inner, metadataObjectType)
		{
			this.metadataObjectId = metadataObjectId;
			if (base.GetType().Equals(typeof(ConcurrentModificationException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602000E RID: 131086 RVA: 0x00B165B0 File Offset: 0x00B147B0
		protected ConcurrentModificationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.metadataObjectId = info.GetUInt32("metadataObjectId");
			if (base.GetType().Equals(typeof(ConcurrentModificationException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x0602000F RID: 131087 RVA: 0x00B16601 File Offset: 0x00B14801
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("metadataObjectId", this.metadataObjectId);
		}

		// Token: 0x1700A448 RID: 42056
		// (get) Token: 0x06020010 RID: 131088 RVA: 0x00B1662C File Offset: 0x00B1482C
		internal override MetadataExceptionState State
		{
			get
			{
				ConcurrentModificationExceptionState concurrentModificationExceptionState = new ConcurrentModificationExceptionState();
				this.FillState(concurrentModificationExceptionState);
				return concurrentModificationExceptionState;
			}
		}

		// Token: 0x06020011 RID: 131089 RVA: 0x00B16648 File Offset: 0x00B14848
		internal override void FillState(MetadataExceptionState state)
		{
			ConcurrentModificationExceptionState concurrentModificationExceptionState = state as ConcurrentModificationExceptionState;
			base.FillState(concurrentModificationExceptionState);
			concurrentModificationExceptionState.MetadataObjectId = this.metadataObjectId;
		}

		// Token: 0x1700A449 RID: 42057
		// (get) Token: 0x06020012 RID: 131090 RVA: 0x00B1666F File Offset: 0x00B1486F
		// (set) Token: 0x06020013 RID: 131091 RVA: 0x00B16677 File Offset: 0x00B14877
		public uint MetadataObjectId
		{
			get
			{
				return this.metadataObjectId;
			}
			set
			{
				this.metadataObjectId = value;
			}
		}

		// Token: 0x1700A44A RID: 42058
		// (get) Token: 0x06020014 RID: 131092 RVA: 0x00B16680 File Offset: 0x00B14880
		public override string Message
		{
			get
			{
				if (!base.HasExplicitMessage)
				{
					string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
					return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ConcurrentMetadataObjectException_DefaultMessage"), new object[] { text, this.MetadataObjectId });
				}
				return base.Message;
			}
		}

		// Token: 0x06020015 RID: 131093 RVA: 0x00B166FC File Offset: 0x00B148FC
		public override string ToString()
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
				string text2 = string.Concat(new object[] { "The ", text, " with Id '", this.MetadataObjectId, "' was modified concurrently. Re-read the object from the database and retry the operation." });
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

		// Token: 0x06020016 RID: 131094 RVA: 0x00B167C3 File Offset: 0x00B149C3
		protected void Initialize(uint metadataObjectIdParameter, Type metadataObjectTypeParameter)
		{
			if (metadataObjectIdParameter != 0U)
			{
				this.MetadataObjectId = metadataObjectIdParameter;
			}
			if (metadataObjectTypeParameter != null)
			{
				base.MetadataObjectType = metadataObjectTypeParameter;
			}
		}

		// Token: 0x0401A3DB RID: 107483
		private uint metadataObjectId;
	}
}

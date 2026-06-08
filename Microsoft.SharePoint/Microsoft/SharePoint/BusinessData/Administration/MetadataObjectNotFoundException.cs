using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E0 RID: 13792
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class MetadataObjectNotFoundException : MetadataException
	{
		// Token: 0x06020120 RID: 131360 RVA: 0x00B1B775 File Offset: 0x00B19975
		public MetadataObjectNotFoundException()
		{
			if (base.GetType().Equals(typeof(MetadataObjectNotFoundException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020121 RID: 131361 RVA: 0x00B1B7AF File Offset: 0x00B199AF
		internal MetadataObjectNotFoundException(MetadataObjectNotFoundExceptionState state)
			: base(state)
		{
			this.searchCriteria = state.SearchCriteria;
		}

		// Token: 0x06020122 RID: 131362 RVA: 0x00B1B7DC File Offset: 0x00B199DC
		public MetadataObjectNotFoundException(Type metadataObjectType, string searchCriteria)
			: base(metadataObjectType)
		{
			this.searchCriteria = searchCriteria;
			if (base.GetType().Equals(typeof(MetadataObjectNotFoundException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020123 RID: 131363 RVA: 0x00B1B829 File Offset: 0x00B19A29
		public MetadataObjectNotFoundException(string message)
			: base(message)
		{
			if (base.GetType().Equals(typeof(MetadataObjectNotFoundException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020124 RID: 131364 RVA: 0x00B1B864 File Offset: 0x00B19A64
		public MetadataObjectNotFoundException(string message, Type metadataObjectType, string searchCriteria)
			: base(message, metadataObjectType)
		{
			this.searchCriteria = searchCriteria;
			if (base.GetType().Equals(typeof(MetadataObjectNotFoundException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020125 RID: 131365 RVA: 0x00B1B8B2 File Offset: 0x00B19AB2
		public MetadataObjectNotFoundException(string message, Exception inner)
			: base(message, inner)
		{
			if (base.GetType().Equals(typeof(MetadataObjectNotFoundException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020126 RID: 131366 RVA: 0x00B1B8F0 File Offset: 0x00B19AF0
		public MetadataObjectNotFoundException(string message, Exception inner, Type metadataObjectType, string searchCriteria)
			: base(message, inner, metadataObjectType)
		{
			this.searchCriteria = searchCriteria;
			if (base.GetType().Equals(typeof(MetadataObjectNotFoundException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020127 RID: 131367 RVA: 0x00B1B940 File Offset: 0x00B19B40
		protected MetadataObjectNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.searchCriteria = info.GetString("searchCriteria");
			if (base.GetType().Equals(typeof(MetadataObjectNotFoundException)))
			{
				base.LogEvent();
			}
		}

		// Token: 0x06020128 RID: 131368 RVA: 0x00B1B9A6 File Offset: 0x00B19BA6
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("searchCriteria", this.searchCriteria);
		}

		// Token: 0x1700A48C RID: 42124
		// (get) Token: 0x06020129 RID: 131369 RVA: 0x00B1B9D0 File Offset: 0x00B19BD0
		internal override MetadataExceptionState State
		{
			get
			{
				MetadataObjectNotFoundExceptionState metadataObjectNotFoundExceptionState = new MetadataObjectNotFoundExceptionState();
				this.FillState(metadataObjectNotFoundExceptionState);
				return metadataObjectNotFoundExceptionState;
			}
		}

		// Token: 0x0602012A RID: 131370 RVA: 0x00B1B9EC File Offset: 0x00B19BEC
		internal override void FillState(MetadataExceptionState state)
		{
			MetadataObjectNotFoundExceptionState metadataObjectNotFoundExceptionState = state as MetadataObjectNotFoundExceptionState;
			base.FillState(metadataObjectNotFoundExceptionState);
			metadataObjectNotFoundExceptionState.SearchCriteria = this.searchCriteria;
		}

		// Token: 0x1700A48D RID: 42125
		// (get) Token: 0x0602012B RID: 131371 RVA: 0x00B1BA13 File Offset: 0x00B19C13
		// (set) Token: 0x0602012C RID: 131372 RVA: 0x00B1BA1B File Offset: 0x00B19C1B
		public string SearchCriteria
		{
			get
			{
				return this.searchCriteria;
			}
			set
			{
				this.searchCriteria = value;
			}
		}

		// Token: 0x1700A48E RID: 42126
		// (get) Token: 0x0602012D RID: 131373 RVA: 0x00B1BA24 File Offset: 0x00B19C24
		public override string Message
		{
			get
			{
				if (!base.HasExplicitMessage)
				{
					string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
					return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectNotFoundException_DefaultMessage"), new object[] { text, this.SearchCriteria });
				}
				return base.Message;
			}
		}

		// Token: 0x0602012E RID: 131374 RVA: 0x00B1BA9C File Offset: 0x00B19C9C
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		public override string ToString()
		{
			string text = ((base.ServerStackTrace != null) ? string.Format(CultureInfo.CurrentCulture, "Server stack trace: {0}", new object[] { base.ServerStackTrace }) : string.Empty);
			if (!base.HasExplicitMessage)
			{
				string text2 = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
				string text3 = text2 + " could not be found by " + this.searchCriteria;
				text3 = text3 + "\nStack Trace: " + this.StackTrace + "\n";
				if (base.InnerException != null)
				{
					text3 += "\n------------------------\n";
					text3 += "Inner Exception: \n";
					text3 = text3 + base.InnerException.ToString() + "\n";
				}
				text3 += "\n------------------------\n";
				return text3 + text;
			}
			return base.ToString();
		}

		// Token: 0x0401A434 RID: 107572
		private string searchCriteria = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");
	}
}

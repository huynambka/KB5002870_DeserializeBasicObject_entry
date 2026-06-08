using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036C5 RID: 14021
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class PackageFormatException : Exception
	{
		// Token: 0x0602076E RID: 132974 RVA: 0x00B3EB47 File Offset: 0x00B3CD47
		public PackageFormatException()
		{
		}

		// Token: 0x0602076F RID: 132975 RVA: 0x00B3EB4F File Offset: 0x00B3CD4F
		internal PackageFormatException(PackageFormatExceptionState state)
			: base(state.Message)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			this.errors = state.ParseErrors;
			this.serverStackTrace = state.ServerStackTrace;
		}

		// Token: 0x06020770 RID: 132976 RVA: 0x00B3EB83 File Offset: 0x00B3CD83
		internal PackageFormatException(PackageFormatExceptionState state, Exception innerException)
			: base(state.Message, innerException)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			this.errors = state.ParseErrors;
			this.serverStackTrace = state.ServerStackTrace;
		}

		// Token: 0x06020771 RID: 132977 RVA: 0x00B3EBB8 File Offset: 0x00B3CDB8
		public PackageFormatException(ParseContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.errors = context.Errors;
		}

		// Token: 0x06020772 RID: 132978 RVA: 0x00B3EBDA File Offset: 0x00B3CDDA
		public PackageFormatException(string message)
			: base(message)
		{
		}

		// Token: 0x06020773 RID: 132979 RVA: 0x00B3EBE3 File Offset: 0x00B3CDE3
		public PackageFormatException(string message, ParseContext context)
			: base(message)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.errors = context.Errors;
		}

		// Token: 0x06020774 RID: 132980 RVA: 0x00B3EC06 File Offset: 0x00B3CE06
		public PackageFormatException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x06020775 RID: 132981 RVA: 0x00B3EC10 File Offset: 0x00B3CE10
		public PackageFormatException(string message, Exception inner, ParseContext context)
			: base(message, inner)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.errors = context.Errors;
		}

		// Token: 0x06020776 RID: 132982 RVA: 0x00B3EC34 File Offset: 0x00B3CE34
		protected PackageFormatException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.errors = (string[])info.GetValue("errors", typeof(string[]));
		}

		// Token: 0x06020777 RID: 132983 RVA: 0x00B3EC6C File Offset: 0x00B3CE6C
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("errors", this.errors);
		}

		// Token: 0x1700A5C7 RID: 42439
		// (get) Token: 0x06020778 RID: 132984 RVA: 0x00B3EC98 File Offset: 0x00B3CE98
		internal virtual PackageFormatExceptionState State
		{
			get
			{
				PackageFormatExceptionState packageFormatExceptionState = new PackageFormatExceptionState();
				this.FillState(packageFormatExceptionState);
				return packageFormatExceptionState;
			}
		}

		// Token: 0x06020779 RID: 132985 RVA: 0x00B3ECB4 File Offset: 0x00B3CEB4
		internal virtual void FillState(PackageFormatExceptionState state)
		{
			state.Message = this.Message;
			state.ParseErrors = this.errors;
			state.ServerStackTrace = this.StackTrace;
			if (base.InnerException != null)
			{
				MetadataException ex = base.InnerException as MetadataException;
				if (ex == null)
				{
					string @string = Resources.ResourceManager.GetString("ApplicationRegistry_BdcException_GenericError");
					state.SerializedInnerSystemException = new MetadataException(@string, base.InnerException).State;
					return;
				}
				state.SerializedInnerSystemException = ex.State;
			}
		}

		// Token: 0x1700A5C8 RID: 42440
		// (get) Token: 0x0602077A RID: 132986 RVA: 0x00B3ED30 File Offset: 0x00B3CF30
		// (set) Token: 0x0602077B RID: 132987 RVA: 0x00B3ED38 File Offset: 0x00B3CF38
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

		// Token: 0x1700A5C9 RID: 42441
		// (get) Token: 0x0602077C RID: 132988 RVA: 0x00B3ED41 File Offset: 0x00B3CF41
		public string[] Errors
		{
			get
			{
				return this.errors;
			}
		}

		// Token: 0x0602077D RID: 132989 RVA: 0x00B3ED4C File Offset: 0x00B3CF4C
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		public override string ToString()
		{
			string text = "There was a fatal error when loading the metadata package: " + this.Message + "\n";
			if (this.errors != null)
			{
				text += "Other warnings/errors up to this point:\n";
				foreach (string text2 in this.errors)
				{
					text = text + text2 + "\n";
				}
				text += "\n";
			}
			text = text + "\nStack Trace:\n" + this.StackTrace + "\n";
			if (base.InnerException != null)
			{
				text += "\n------------------------\n";
				text += "Inner Exception: \n";
				text = text + base.InnerException.ToString() + "\n";
			}
			return text;
		}

		// Token: 0x0401A8CD RID: 108749
		private string[] errors;

		// Token: 0x0401A8CE RID: 108750
		private string serverStackTrace;
	}
}

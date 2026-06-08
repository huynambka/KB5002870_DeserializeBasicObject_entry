using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003519 RID: 13593
	[Serializable]
	internal class CabinetException : IOException
	{
		// Token: 0x0601FABD RID: 129725 RVA: 0x00AFC1D2 File Offset: 0x00AFA3D2
		internal CabinetException(string message, Exception innerException)
			: this(0, 0, message, innerException)
		{
		}

		// Token: 0x0601FABE RID: 129726 RVA: 0x00AFC1DE File Offset: 0x00AFA3DE
		internal CabinetException(string message)
			: this(0, 0, message, null)
		{
		}

		// Token: 0x0601FABF RID: 129727 RVA: 0x00AFC1EA File Offset: 0x00AFA3EA
		internal CabinetException()
			: this(0, 0, null, null)
		{
		}

		// Token: 0x0601FAC0 RID: 129728 RVA: 0x00AFC1F6 File Offset: 0x00AFA3F6
		internal CabinetException(int error, int errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.error = error;
			this.errorCode = errorCode;
		}

		// Token: 0x0601FAC1 RID: 129729 RVA: 0x00AFC20F File Offset: 0x00AFA40F
		internal CabinetException(int error, int errorCode, string message)
			: this(error, errorCode, message, null)
		{
		}

		// Token: 0x0601FAC2 RID: 129730 RVA: 0x00AFC21B File Offset: 0x00AFA41B
		protected CabinetException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.error = info.GetInt32("cabError");
			this.errorCode = info.GetInt32("cabErrorCode");
		}

		// Token: 0x1700A2F0 RID: 41712
		// (get) Token: 0x0601FAC3 RID: 129731 RVA: 0x00AFC255 File Offset: 0x00AFA455
		internal int Error
		{
			get
			{
				return this.error;
			}
		}

		// Token: 0x1700A2F1 RID: 41713
		// (get) Token: 0x0601FAC4 RID: 129732 RVA: 0x00AFC25D File Offset: 0x00AFA45D
		internal int ErrorCode
		{
			get
			{
				return this.errorCode;
			}
		}

		// Token: 0x0601FAC5 RID: 129733 RVA: 0x00AFC265 File Offset: 0x00AFA465
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("cabError", this.error);
			info.AddValue("cabErrorCode", this.errorCode);
			base.GetObjectData(info, context);
		}

		// Token: 0x0601FAC6 RID: 129734 RVA: 0x00AFC2A0 File Offset: 0x00AFA4A0
		internal static string GetErrorMessage(int error, int errorCode, bool extracting)
		{
			string text;
			if (extracting)
			{
				text = SPResource.GetString("FailedToUncompressCab", new object[0]);
			}
			else
			{
				text = SPResource.GetString("FailedToCompressCab", new object[0]);
			}
			return text;
		}

		// Token: 0x04019E67 RID: 106087
		private int error;

		// Token: 0x04019E68 RID: 106088
		private int errorCode;
	}
}

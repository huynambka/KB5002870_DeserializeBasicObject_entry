using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D72 RID: 7538
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class AppPackageValidationException : SPException
	{
		// Token: 0x06012A3D RID: 76349 RVA: 0x00724764 File Offset: 0x00722964
		public AppPackageValidationException()
		{
			this.ErrorContext = null;
		}

		// Token: 0x06012A3E RID: 76350 RVA: 0x00724773 File Offset: 0x00722973
		public AppPackageValidationException(string message)
			: base(message)
		{
			this.ErrorContext = null;
		}

		// Token: 0x06012A3F RID: 76351 RVA: 0x00724783 File Offset: 0x00722983
		public AppPackageValidationException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.ErrorContext = null;
		}

		// Token: 0x06012A40 RID: 76352 RVA: 0x00724794 File Offset: 0x00722994
		public AppPackageValidationException(string message, Exception innerException, ValidationErrorContext errorContext)
			: base(message, innerException)
		{
			this.ErrorContext = errorContext;
		}

		// Token: 0x06012A41 RID: 76353 RVA: 0x007247A5 File Offset: 0x007229A5
		private AppPackageValidationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.ErrorContext = (ValidationErrorContext)info.GetValue("ErrorContext", typeof(ValidationErrorContext));
		}

		// Token: 0x06012A42 RID: 76354 RVA: 0x007247CF File Offset: 0x007229CF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("ErrorContext", this.ErrorContext);
		}

		// Token: 0x17005A67 RID: 23143
		// (get) Token: 0x06012A43 RID: 76355 RVA: 0x007247F8 File Offset: 0x007229F8
		// (set) Token: 0x06012A44 RID: 76356 RVA: 0x00724800 File Offset: 0x00722A00
		public ValidationErrorContext ErrorContext { get; set; }

		// Token: 0x06012A45 RID: 76357 RVA: 0x0072480C File Offset: 0x00722A0C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("There were errors when validating the App package: {0}\n", this.Message);
			if (this.ErrorContext != null)
			{
				stringBuilder.AppendLine("Other warnings / errors associated with this exception:");
				foreach (string text in this.ErrorContext.ErrorMessages)
				{
					stringBuilder.AppendLine(text);
				}
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendFormat("\nStack Trace: {0}\n", this.StackTrace);
			int num = 0;
			Exception ex = base.InnerException;
			while (ex != null && num < 30)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\nInner Exception {0}:", new object[] { num++ }));
				stringBuilder.AppendLine(ex.ToString());
				ex = ex.InnerException;
			}
			return stringBuilder.ToString();
		}
	}
}

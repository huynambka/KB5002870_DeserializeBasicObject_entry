using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200336F RID: 13167
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPDataSourceMigratorException : Exception
	{
		// Token: 0x0601EE36 RID: 126518 RVA: 0x00AA515B File Offset: 0x00AA335B
		public SPDataSourceMigratorException()
		{
		}

		// Token: 0x0601EE37 RID: 126519 RVA: 0x00AA5163 File Offset: 0x00AA3363
		private SPDataSourceMigratorException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x0601EE38 RID: 126520 RVA: 0x00AA516D File Offset: 0x00AA336D
		public SPDataSourceMigratorException(string message)
			: base(message)
		{
		}

		// Token: 0x0601EE39 RID: 126521 RVA: 0x00AA5176 File Offset: 0x00AA3376
		public SPDataSourceMigratorException(string message, Exception ex)
			: base(message, ex)
		{
		}

		// Token: 0x17009FBF RID: 40895
		// (get) Token: 0x0601EE3A RID: 126522 RVA: 0x00AA5180 File Offset: 0x00AA3380
		public bool DoNotAddIISRestartInfo
		{
			get
			{
				return this.Data[SPDataSourceMigratorException.DoNotAddIISRestartInfoKey] != null && this.Data[SPDataSourceMigratorException.DoNotAddIISRestartInfoKey] is bool && (bool)this.Data[SPDataSourceMigratorException.DoNotAddIISRestartInfoKey];
			}
		}

		// Token: 0x0601EE3B RID: 126523 RVA: 0x00AA51CD File Offset: 0x00AA33CD
		internal static void ThrowEx(string message)
		{
			throw new SPDataSourceMigratorException(message);
		}

		// Token: 0x0601EE3C RID: 126524 RVA: 0x00AA51D8 File Offset: 0x00AA33D8
		internal static void ThrowEx(string message, bool longMessage)
		{
			SPDataSourceMigratorException ex = new SPDataSourceMigratorException(message);
			if (longMessage)
			{
				ex.Data[SPDataSourceMigratorException.DoNotAddIISRestartInfoKey] = true;
			}
			throw ex;
		}

		// Token: 0x0601EE3D RID: 126525 RVA: 0x00AA5206 File Offset: 0x00AA3406
		internal static void ThrowEx(string message, Exception ex)
		{
			throw new SPDataSourceMigratorException(message, ex);
		}

		// Token: 0x0601EE3E RID: 126526 RVA: 0x00AA5210 File Offset: 0x00AA3410
		internal static void ThrowNULLArgEx(string argument)
		{
			throw new SPDataSourceMigratorException(SPResource.GetString("NULLArgument0", new object[] { argument }));
		}

		// Token: 0x0601EE3F RID: 126527 RVA: 0x00AA5238 File Offset: 0x00AA3438
		internal static void ThrowNULLArgEx(string argument, string function)
		{
			throw new SPDataSourceMigratorException(SPResource.GetString("NULLArgument0to1", new object[] { argument, function }));
		}

		// Token: 0x0601EE40 RID: 126528 RVA: 0x00AA5264 File Offset: 0x00AA3464
		internal static void ThrowExIfNullArg(object arg, string argName, string functionName)
		{
			if (arg == null)
			{
				SPDataSourceMigratorException.ThrowNULLArgEx(argName, functionName);
			}
		}

		// Token: 0x04019620 RID: 103968
		private static string DoNotAddIISRestartInfoKey = "SPDataSourceMigratorExceptionDoNotAddIISRestartInfo";
	}
}

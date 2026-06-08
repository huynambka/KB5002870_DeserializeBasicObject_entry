using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02000FAA RID: 4010
	internal sealed class DomainUnloadHelper
	{
		// Token: 0x0600A30E RID: 41742 RVA: 0x0041E3D8 File Offset: 0x0041C5D8
		static DomainUnloadHelper()
		{
			AppDomain.CurrentDomain.DomainUnload += DomainUnloadHelper.DomainUnloadHandler;
			ULS.SendTraceTag(1635149175U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An application domain id [{0}] and name [{1}], app pool name [{2}] has just been loaded.", new object[]
			{
				AppDomain.CurrentDomain.Id,
				AppDomain.CurrentDomain.FriendlyName,
				SPSecurity.CurrentProcessIsWebServer() ? SPUtility.GetApplicationPoolName() : "N/A"
			});
		}

		// Token: 0x0600A30F RID: 41743 RVA: 0x0041E44E File Offset: 0x0041C64E
		internal static void EnsureDomainUnloadHandlerAttached()
		{
		}

		// Token: 0x0600A310 RID: 41744 RVA: 0x0041E450 File Offset: 0x0041C650
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static void DomainUnloadHandler(object sender, EventArgs args)
		{
			ULS.SendTraceTag(1635149177U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The application domain id [{0}] and name [{1}], app pool name [{2}] is unloading and going to be recycled.", new object[]
			{
				AppDomain.CurrentDomain.Id,
				AppDomain.CurrentDomain.FriendlyName,
				SPSecurity.CurrentProcessIsWebServer() ? SPUtility.GetApplicationPoolName() : "N/A"
			});
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				HttpRuntime httpRuntime = (HttpRuntime)typeof(HttpRuntime).InvokeMember("_theRuntime", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField, null, null, null, CultureInfo.CurrentCulture);
				string text = (string)httpRuntime.GetType().InvokeMember("_shutDownMessage", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField, null, httpRuntime, null, CultureInfo.CurrentCulture);
				stringBuilder.Append("Shutdown Reason: ");
				stringBuilder.Append(text);
				ULS.SendTraceTag(1635149178U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				if (ex is OutOfMemoryException || ex is AccessViolationException)
				{
					throw;
				}
			}
		}
	}
}

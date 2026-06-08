using System;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC2 RID: 8130
	public static class GetStringFromFile
	{
		// Token: 0x060140E3 RID: 82147 RVA: 0x007C4C94 File Offset: 0x007C2E94
		public static string GetStringFromResource(string resourceName)
		{
			string text;
			try
			{
				using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
				{
					using (StreamReader streamReader = new StreamReader(manifestResourceStream))
					{
						text = streamReader.ReadToEnd();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(539349015U, ULSCat.msoulscat_Unknown, ULSTraceLevel.High, "Read embedded resource failed, ex: {0}", new object[] { ex.Message });
				throw;
			}
			return text;
		}
	}
}

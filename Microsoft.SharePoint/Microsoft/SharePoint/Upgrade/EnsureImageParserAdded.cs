using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200325B RID: 12891
	[TargetSchemaVersion("4.0.3.0")]
	internal class EnsureImageParserAdded : SPWebServiceAction
	{
		// Token: 0x17009DF1 RID: 40433
		// (get) Token: 0x0601E940 RID: 125248 RVA: 0x00A87239 File Offset: 0x00A85439
		public override string Description
		{
			get
			{
				return "Ensure new image parser is registered";
			}
		}

		// Token: 0x0601E941 RID: 125249 RVA: 0x00A87240 File Offset: 0x00A85440
		public override void Upgrade()
		{
			string[] array = new string[]
			{
				"gif", "jpeg", "jpg", "jpe", "jfif", "bmp", "dib", "png", "tif", "tiff",
				"ico", "wdp", "hdp"
			};
			try
			{
				SPWebService webService = base.WebService;
				base.Log.InfoTag(2458631U, "Registering new parseable image extensions for WebService: " + webService.Name + " ...\n");
				foreach (string text in array)
				{
					SPDocumentParser spdocumentParser = new SPDocumentParser("SharePoint.SPDocumentParser.ImageParser", text);
					webService.PluggableParsers.Add(text, spdocumentParser);
				}
				base.Log.InfoTag(2458632U, "\tCommitting new info to DB...\n");
				webService.Update();
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2458633U, "\tAn error occurred: " + ex.Message);
			}
		}
	}
}

using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003269 RID: 12905
	[TargetSchemaVersion("16.0.6.0")]
	internal class UpdateVisioMetroFileParserRegistration : SPWebServiceAction
	{
		// Token: 0x17009DFF RID: 40447
		// (get) Token: 0x0601E96A RID: 125290 RVA: 0x00A87987 File Offset: 0x00A85B87
		public override string Description
		{
			get
			{
				return "Add SPDocumentParser.OfficeParser for Visio Metro files.";
			}
		}

		// Token: 0x0601E96B RID: 125291 RVA: 0x00A8798E File Offset: 0x00A85B8E
		public override void Upgrade()
		{
		}
	}
}

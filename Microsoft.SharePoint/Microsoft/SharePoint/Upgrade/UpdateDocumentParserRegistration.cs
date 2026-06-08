using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200325D RID: 12893
	[TargetSchemaVersion("4.0.5.0")]
	internal class UpdateDocumentParserRegistration : SPWebServiceAction
	{
		// Token: 0x17009DF3 RID: 40435
		// (get) Token: 0x0601E946 RID: 125254 RVA: 0x00A873B7 File Offset: 0x00A855B7
		public override string Description
		{
			get
			{
				return "Update document parser registrations";
			}
		}

		// Token: 0x0601E947 RID: 125255 RVA: 0x00A873C0 File Offset: 0x00A855C0
		public override void Upgrade()
		{
			Guid guid = new Guid("0D55445B-FA00-4E5B-AB7F-8BB5D90EA044");
			Guid guid2 = new Guid("6A7C6B52-90F6-4C38-8AA9-26A39558F7CE");
			string text = "SharePoint.SPDocumentParser.OfficeParser";
			string text2 = "SharePoint.SPDocumentParser.OfficeParser.4";
			bool flag = false;
			foreach (KeyValuePair<string, SPDocumentParser> keyValuePair in base.WebService.PluggableParsers)
			{
				SPDocumentParser value = keyValuePair.Value;
				if (value.ClassId == guid)
				{
					flag = true;
					base.Log.DebugTag(2458634U, string.Format(CultureInfo.InvariantCulture, "Document parser requires upgrade: classid = [{0}], progid = [{1}]", new object[] { value.ClassId, value.ProgId }));
					if (string.Compare(text, value.ProgId, StringComparison.OrdinalIgnoreCase) != 0)
					{
						base.Log.WarningTag(2458635U, string.Format(CultureInfo.InvariantCulture, "Document parser with ClassId [{0}] is expected to have prog id [{1}], not [{2}].", new object[] { guid, text, value.ProgId }));
					}
					value.UpdateProgIdClassId(text2);
					base.Log.DebugTag(2458636U, string.Format(CultureInfo.InvariantCulture, "Document parser upgraded to: classid = [{0}], progid = [{1}]", new object[] { value.ClassId, value.ProgId }));
					if (value.ClassId != guid2)
					{
						base.Log.ErrorTag(2458637U, string.Format(CultureInfo.InvariantCulture, "Document parser with ProgId [{0}] is expected to have Class id [{1}], not [{2}].", new object[] { value.ProgId, guid2, value.ClassId }));
					}
				}
			}
			if (flag)
			{
				base.WebService.Update();
			}
		}
	}
}

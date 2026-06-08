using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.5.0")]
internal class UpdateDocumentParserRegistration : SPWebServiceAction
{
	public override string Description => "Update document parser registrations";

	public override void Upgrade()
	{
		Guid guid = new Guid("0D55445B-FA00-4E5B-AB7F-8BB5D90EA044");
		Guid guid2 = new Guid("6A7C6B52-90F6-4C38-8AA9-26A39558F7CE");
		string text = "SharePoint.SPDocumentParser.OfficeParser";
		string progId = "SharePoint.SPDocumentParser.OfficeParser.4";
		bool flag = false;
		foreach (KeyValuePair<string, SPDocumentParser> pluggableParser in base.WebService.PluggableParsers)
		{
			SPDocumentParser value = pluggableParser.Value;
			if (value.ClassId == guid)
			{
				flag = true;
				base.Log.DebugTag(2458634u, string.Format(CultureInfo.InvariantCulture, "Document parser requires upgrade: classid = [{0}], progid = [{1}]", new object[2] { value.ClassId, value.ProgId }));
				if (string.Compare(text, value.ProgId, StringComparison.OrdinalIgnoreCase) != 0)
				{
					base.Log.WarningTag(2458635u, string.Format(CultureInfo.InvariantCulture, "Document parser with ClassId [{0}] is expected to have prog id [{1}], not [{2}].", new object[3] { guid, text, value.ProgId }));
				}
				value.UpdateProgIdClassId(progId);
				base.Log.DebugTag(2458636u, string.Format(CultureInfo.InvariantCulture, "Document parser upgraded to: classid = [{0}], progid = [{1}]", new object[2] { value.ClassId, value.ProgId }));
				if (value.ClassId != guid2)
				{
					base.Log.ErrorTag(2458637u, string.Format(CultureInfo.InvariantCulture, "Document parser with ProgId [{0}] is expected to have Class id [{1}], not [{2}].", new object[3] { value.ProgId, guid2, value.ClassId }));
				}
			}
		}
		if (flag)
		{
			base.WebService.Update();
		}
	}
}

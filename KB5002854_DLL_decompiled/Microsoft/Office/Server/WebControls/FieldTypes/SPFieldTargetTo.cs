using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls.FieldTypes;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPFieldTargetTo : SPField
{
	internal const string AllowDL = "AllowDL";

	internal const string AllowGlobalAudience = "AllowGlobalAudience";

	internal const string AllowSPGroup = "AllowSPGroup";

	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPFieldTargetTo(SPFieldCollection fields, string fieldName)
	{
	}

	public SPFieldTargetTo(SPFieldCollection fields, string typeName, string displayName)
	{
	}

	public override void OnAdded(SPAddFieldOptions op)
	{
	}

	public override string GetFieldValueAsHtml(object value)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override string GetFieldValueAsText(object value)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static AudienceEditor.AudienceType GetAudienceType(SPFieldTargetTo field)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static AudienceEditor.AudienceType GetAudienceType(bool allowGlobalAudience, bool allowDL, bool allowSPGroup)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool GetBooleanCustomProperty(string propertyName, bool defaultValueToUse)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetCreateFieldAsXml()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

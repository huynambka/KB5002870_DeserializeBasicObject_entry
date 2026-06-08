using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfIsMajorVersion : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.isMajorVersion.ToString();

	public override string DisplayName => enumPropertiesDocument.isMajorVersion.ToString();

	public override string QueryName => enumPropertiesDocument.isMajorVersion.ToString();

	public CmisPropertyOfIsMajorVersion(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfIsMajorVersion(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373783u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfIsMajorVersion::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		object[] array = new object[1] { false };
		if (base.TargetListItemVersion == null)
		{
			array[0] = "";
		}
		else
		{
			string[] array2 = base.TargetListItemVersion.VersionLabel.Split('.');
			int result = 0;
			if (array2.Length == 2 && int.TryParse(array2[1], out result) && result == 0)
			{
				array[0] = true;
			}
			else
			{
				array[0] = false;
			}
		}
		return array;
	}
}

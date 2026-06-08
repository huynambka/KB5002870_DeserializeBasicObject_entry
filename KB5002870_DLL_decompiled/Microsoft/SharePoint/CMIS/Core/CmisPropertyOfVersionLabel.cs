using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfVersionLabel : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.versionLabel.ToString();

	public override string DisplayName => enumPropertiesDocument.versionLabel.ToString();

	public override string QueryName => enumPropertiesDocument.versionLabel.ToString();

	public CmisPropertyOfVersionLabel(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfVersionLabel(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373787u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfVersionLabel::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		object[] array = null;
		if (base.TargetListItemVersion == null)
		{
			return new string[1] { "" };
		}
		return new string[1] { base.TargetListItemVersion.VersionLabel };
	}
}

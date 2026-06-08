using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfIsLatestMajorVersion : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.isLatestMajorVersion.ToString();

	public override string DisplayName => enumPropertiesDocument.isLatestMajorVersion.ToString();

	public override string QueryName => enumPropertiesDocument.isLatestMajorVersion.ToString();

	public CmisPropertyOfIsLatestMajorVersion(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfIsLatestMajorVersion(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373784u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfIsLatestMajorVersion::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		object[] array = new object[1] { false };
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			val = base.TargetListItemVersion.ListItem;
		}
		if (val.File == null || base.TargetListItemVersion == null)
		{
			array[0] = "";
		}
		else
		{
			CmisPropertyOfIsMajorVersion cmisPropertyOfIsMajorVersion = new CmisPropertyOfIsMajorVersion(base.TargetListItemVersion);
			if ((bool)cmisPropertyOfIsMajorVersion.GetValue()[0])
			{
				array[0] = true;
				for (int i = 0; i < ((SPBaseCollection)val.Versions).Count; i = checked(i + 1))
				{
					SPListItemVersion val2 = val.Versions[i];
					if (val2.VersionId == base.TargetListItemVersion.VersionId)
					{
						break;
					}
					CmisPropertyOfIsMajorVersion cmisPropertyOfIsMajorVersion2 = new CmisPropertyOfIsMajorVersion(val2);
					if ((bool)cmisPropertyOfIsMajorVersion2.GetValue()[0])
					{
						array[0] = false;
						break;
					}
				}
			}
			else
			{
				array[0] = false;
			}
		}
		return array;
	}
}

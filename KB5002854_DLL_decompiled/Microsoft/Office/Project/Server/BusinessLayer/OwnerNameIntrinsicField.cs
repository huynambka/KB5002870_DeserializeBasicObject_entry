using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OwnerNameIntrinsicField : BaseOwnerIntrinsicField
{
	public override string PropertyName => ProjectPropertyIntrinsicField.OwnerName;

	public override bool UsesClaims => true;

	public OwnerNameIntrinsicField(IPlatformContext context)
		: base(context)
	{
	}

	protected override object GetFieldValue(ProjectDataSet ds)
	{
		if (!IsNull(ds))
		{
			ResourceDataSet ownerDataSet = GetOwnerDataSet(ds, "WRES_ACCOUNT");
			if (ownerDataSet.Resources.Count > 0)
			{
				return ownerDataSet.Resources[0].WRES_ACCOUNT;
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Missing intrinsic field: propertyName = {0}", new object[1] { PropertyName }), "ds");
	}
}

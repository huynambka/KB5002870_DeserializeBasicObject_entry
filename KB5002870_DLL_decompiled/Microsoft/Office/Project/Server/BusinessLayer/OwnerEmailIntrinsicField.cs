using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OwnerEmailIntrinsicField : BaseOwnerIntrinsicField
{
	public override string PropertyName => ProjectPropertyIntrinsicField.OwnerEmail;

	public OwnerEmailIntrinsicField(IPlatformContext context)
		: base(context)
	{
	}

	protected override object GetFieldValue(ProjectDataSet ds)
	{
		if (!IsNull(ds))
		{
			ResourceDataSet ownerDataSet = GetOwnerDataSet(ds, "WRES_EMAIL");
			if (ownerDataSet.Resources.Count > 0 && !ownerDataSet.Resources[0].IsWRES_EMAILNull())
			{
				return ownerDataSet.Resources[0].WRES_EMAIL;
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Missing intrinsic field: propertyName = {0}", new object[1] { PropertyName }), "ds");
	}
}

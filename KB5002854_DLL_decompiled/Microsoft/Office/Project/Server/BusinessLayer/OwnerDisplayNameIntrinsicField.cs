using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OwnerDisplayNameIntrinsicField : BaseOwnerIntrinsicField
{
	public override string PropertyName => ProjectPropertyIntrinsicField.OwnerDisplayName;

	public OwnerDisplayNameIntrinsicField(IPlatformContext context)
		: base(context)
	{
	}

	protected override object GetFieldValue(ProjectDataSet ds)
	{
		if (!IsNull(ds))
		{
			ResourceDataSet ownerDataSet = GetOwnerDataSet(ds, "RES_NAME");
			if (ownerDataSet.Resources.Count > 0)
			{
				return ownerDataSet.Resources[0].RES_NAME;
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Missing intrinsic field: propertyName = {0}", new object[1] { PropertyName }), "ds");
	}
}

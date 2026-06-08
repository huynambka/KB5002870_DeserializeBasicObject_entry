using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class View
{
	private TypeDescriptor rootTypeDescriptor;

	public string Name => rootTypeDescriptor.Name + ":" + rootTypeDescriptor.Parameter.Method.Name;

	public TypeDescriptorCollection Fields => rootTypeDescriptor.ChildTypeDescriptors;

	public View(TypeDescriptor rootTypeDescriptor)
	{
		if (rootTypeDescriptor == null)
		{
			throw new ArgumentNullException("rootTypeDescriptor");
		}
		if (rootTypeDescriptor.IsCollection)
		{
			IList<TypeDescriptor> list = new List<TypeDescriptor>(rootTypeDescriptor.ChildTypeDescriptors);
			if (list.Count != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)9015), new object[1] { rootTypeDescriptor.Id }), rootTypeDescriptor.Id, rootTypeDescriptor.Name, "IsCollection", typeof(TypeDescriptor));
			}
			this.rootTypeDescriptor = list[0];
		}
		else
		{
			this.rootTypeDescriptor = rootTypeDescriptor;
		}
	}
}

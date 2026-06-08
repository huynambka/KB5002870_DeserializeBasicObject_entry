using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Field
{
	private TypeDescriptor typeDescriptor;

	public string Name => typeDescriptor.Name;

	public bool ContainsLocalizedDisplayName => typeDescriptor.ContainsLocalizedDisplayName();

	public string LocalizedDisplayName => typeDescriptor.GetLocalizedDisplayName();

	public TypeDescriptor TypeDescriptor => typeDescriptor;

	public string DefaultDisplayName => typeDescriptor.GetDefaultDisplayName();

	public Field(TypeDescriptor typeDescriptor)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		this.typeDescriptor = typeDescriptor;
	}
}

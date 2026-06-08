using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class View
{
	private FieldCollection fields;

	private TypeDescriptor rootTypeDescriptor;

	public string Name => rootTypeDescriptor.Name + ":" + rootTypeDescriptor.GetParameter().GetMethod().Name;

	public FieldCollection Fields
	{
		get
		{
			if (fields == null)
			{
				TypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
				if (childTypeDescriptors.Count != 0)
				{
					fields = new FieldCollection(childTypeDescriptors.Count);
					foreach (TypeDescriptor item3 in childTypeDescriptors)
					{
						Field item = new Field(item3);
						fields.Add(item);
					}
				}
				else
				{
					fields = new FieldCollection(1);
					Field item2 = new Field(rootTypeDescriptor);
					fields.Add(item2);
				}
			}
			return fields;
		}
	}

	public View(TypeDescriptor rootTypeDescriptor)
	{
		if (rootTypeDescriptor == null)
		{
			throw new ArgumentNullException("rootTypeDescriptor");
		}
		if (rootTypeDescriptor.IsCollection)
		{
			TypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
			if (childTypeDescriptors.Count != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8956), new object[1] { rootTypeDescriptor.Id }), rootTypeDescriptor, "IsCollection");
			}
			this.rootTypeDescriptor = childTypeDescriptors[0];
		}
		else
		{
			this.rootTypeDescriptor = rootTypeDescriptor;
		}
		fields = null;
	}
}

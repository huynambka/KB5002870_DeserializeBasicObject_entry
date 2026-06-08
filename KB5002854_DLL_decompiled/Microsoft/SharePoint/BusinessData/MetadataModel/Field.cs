using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

[ClientCallableType(ServerTypeId = "2EA29BD5-5A5E-407C-A956-BA7BABC6DCC7", Name = "EntityField")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Field : MarshalByRefObject, IField
{
	private ITypeDescriptor typeDescriptor;

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	public string Name => ((IMetadataStruct)typeDescriptor).Name;

	[ClientCallable]
	public bool ContainsLocalizedDisplayName => ((IMetadataObject)typeDescriptor).ContainsLocalizedDisplayName();

	public string LocalizedDisplayName => ((IMetadataObject)typeDescriptor).GetLocalizedDisplayName();

	[ClientCallableProperty(Name = "LocalizedDisplayName")]
	public string LocalizedDisplayName_Client
	{
		get
		{
			string result = null;
			try
			{
				result = LocalizedDisplayName;
			}
			catch (InvalidMetadataObjectException)
			{
			}
			return result;
		}
	}

	public ITypeDescriptor TypeDescriptor => typeDescriptor;

	[ClientCallable]
	public string DefaultDisplayName => ((IMetadataObject)typeDescriptor).GetDefaultDisplayName();

	public Field(ITypeDescriptor typeDescriptor)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		this.typeDescriptor = typeDescriptor;
	}
}

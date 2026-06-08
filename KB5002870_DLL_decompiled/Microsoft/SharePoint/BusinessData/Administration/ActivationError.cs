using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class ActivationError
{
	private MetadataObject errorObject;

	private string containingEntityName;

	private string containingEntityNamespace;

	private Version containingEntityVersion;

	protected string ContainingEntityName => containingEntityName;

	protected string ContainingEntityNamespace => containingEntityNamespace;

	protected Version ContainingEntityVersion => containingEntityVersion;

	protected MetadataObject ErrorObject
	{
		get
		{
			return errorObject;
		}
		set
		{
			errorObject = value;
		}
	}

	protected ActivationError(ActivationErrorRecordStruct errorStruct)
	{
		if (errorStruct == null)
		{
			throw new ArgumentNullException("errorStruct");
		}
		containingEntityName = errorStruct.ContainingEntityName;
		containingEntityNamespace = errorStruct.ContainingEntityNamespace;
		containingEntityVersion = new Version(errorStruct.ContainingEntityVersion);
	}

	internal static ActivationError CreateFrom(ActivationErrorRecordStruct activationErrorRecordStruct)
	{
		return activationErrorRecordStruct.ErrorCode switch
		{
			-1003 => new UnboundIdentifierReferenceError(activationErrorRecordStruct), 
			-1004 => new UnboundAssociationReferenceError(activationErrorRecordStruct), 
			-1008 => new UnboundAssociationGroupAssociationReferenceError(activationErrorRecordStruct), 
			-1005 => new IdentifierCountMismatchError(activationErrorRecordStruct), 
			-800 => new AssociationGroupSourceMismatchError(activationErrorRecordStruct), 
			-801 => new AssociationGroupNotOnCorrectEntityOrReverseSourceError(activationErrorRecordStruct), 
			-802 => new AssociationGroupMoreThanOneAssociatorOrDisassociatorError(activationErrorRecordStruct), 
			-803 => new AssociationGroupIdEnumeratorCountMismatchError(activationErrorRecordStruct), 
			-804 => new AssociationGroupInvalidReverseError(activationErrorRecordStruct), 
			-805 => new AssociationGroupAloneBulkNavigatorError(activationErrorRecordStruct), 
			-806 => new AssociationReferenceInMultipleGroupsError(activationErrorRecordStruct), 
			-1011 => new DestinationNotFromContainingLobSystemError(activationErrorRecordStruct), 
			-1012 => new AssociationCardinalityMismatchError(activationErrorRecordStruct), 
			_ => throw new InvalidProgramException(), 
		};
	}

	public virtual MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
	{
		if (errorObject == null)
		{
			errorObject = catalog.GetEntityVersion(containingEntityNamespace, containingEntityName, containingEntityVersion);
		}
		return errorObject;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_Generic"), new object[3]
		{
			containingEntityName,
			containingEntityNamespace,
			containingEntityVersion.ToString()
		});
	}
}

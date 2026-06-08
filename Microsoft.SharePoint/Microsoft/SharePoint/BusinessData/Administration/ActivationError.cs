using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A7 RID: 13735
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public abstract class ActivationError
	{
		// Token: 0x0601FF30 RID: 130864 RVA: 0x00B133AF File Offset: 0x00B115AF
		protected ActivationError(ActivationErrorRecordStruct errorStruct)
		{
			if (errorStruct == null)
			{
				throw new ArgumentNullException("errorStruct");
			}
			this.containingEntityName = errorStruct.ContainingEntityName;
			this.containingEntityNamespace = errorStruct.ContainingEntityNamespace;
			this.containingEntityVersion = new Version(errorStruct.ContainingEntityVersion);
		}

		// Token: 0x0601FF31 RID: 130865 RVA: 0x00B133F0 File Offset: 0x00B115F0
		internal static ActivationError CreateFrom(ActivationErrorRecordStruct activationErrorRecordStruct)
		{
			int errorCode = activationErrorRecordStruct.ErrorCode;
			switch (errorCode)
			{
			case -1012:
				return new AssociationCardinalityMismatchError(activationErrorRecordStruct);
			case -1011:
				return new DestinationNotFromContainingLobSystemError(activationErrorRecordStruct);
			case -1010:
			case -1009:
			case -1007:
			case -1006:
				break;
			case -1008:
				return new UnboundAssociationGroupAssociationReferenceError(activationErrorRecordStruct);
			case -1005:
				return new IdentifierCountMismatchError(activationErrorRecordStruct);
			case -1004:
				return new UnboundAssociationReferenceError(activationErrorRecordStruct);
			case -1003:
				return new UnboundIdentifierReferenceError(activationErrorRecordStruct);
			default:
				switch (errorCode)
				{
				case -806:
					return new AssociationReferenceInMultipleGroupsError(activationErrorRecordStruct);
				case -805:
					return new AssociationGroupAloneBulkNavigatorError(activationErrorRecordStruct);
				case -804:
					return new AssociationGroupInvalidReverseError(activationErrorRecordStruct);
				case -803:
					return new AssociationGroupIdEnumeratorCountMismatchError(activationErrorRecordStruct);
				case -802:
					return new AssociationGroupMoreThanOneAssociatorOrDisassociatorError(activationErrorRecordStruct);
				case -801:
					return new AssociationGroupNotOnCorrectEntityOrReverseSourceError(activationErrorRecordStruct);
				case -800:
					return new AssociationGroupSourceMismatchError(activationErrorRecordStruct);
				}
				break;
			}
			throw new InvalidProgramException();
		}

		// Token: 0x0601FF32 RID: 130866 RVA: 0x00B134C2 File Offset: 0x00B116C2
		public virtual MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
		{
			if (this.errorObject == null)
			{
				this.errorObject = catalog.GetEntityVersion(this.containingEntityNamespace, this.containingEntityName, this.containingEntityVersion);
			}
			return this.errorObject;
		}

		// Token: 0x0601FF33 RID: 130867 RVA: 0x00B134F0 File Offset: 0x00B116F0
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_Generic"), new object[]
			{
				this.containingEntityName,
				this.containingEntityNamespace,
				this.containingEntityVersion.ToString()
			});
		}

		// Token: 0x1700A40C RID: 41996
		// (get) Token: 0x0601FF34 RID: 130868 RVA: 0x00B1353E File Offset: 0x00B1173E
		protected string ContainingEntityName
		{
			get
			{
				return this.containingEntityName;
			}
		}

		// Token: 0x1700A40D RID: 41997
		// (get) Token: 0x0601FF35 RID: 130869 RVA: 0x00B13546 File Offset: 0x00B11746
		protected string ContainingEntityNamespace
		{
			get
			{
				return this.containingEntityNamespace;
			}
		}

		// Token: 0x1700A40E RID: 41998
		// (get) Token: 0x0601FF36 RID: 130870 RVA: 0x00B1354E File Offset: 0x00B1174E
		protected Version ContainingEntityVersion
		{
			get
			{
				return this.containingEntityVersion;
			}
		}

		// Token: 0x1700A40F RID: 41999
		// (get) Token: 0x0601FF37 RID: 130871 RVA: 0x00B13556 File Offset: 0x00B11756
		// (set) Token: 0x0601FF38 RID: 130872 RVA: 0x00B1355E File Offset: 0x00B1175E
		protected MetadataObject ErrorObject
		{
			get
			{
				return this.errorObject;
			}
			set
			{
				this.errorObject = value;
			}
		}

		// Token: 0x0401A399 RID: 107417
		private MetadataObject errorObject;

		// Token: 0x0401A39A RID: 107418
		private string containingEntityName;

		// Token: 0x0401A39B RID: 107419
		private string containingEntityNamespace;

		// Token: 0x0401A39C RID: 107420
		private Version containingEntityVersion;
	}
}

using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Offlining
{
	// Token: 0x02003698 RID: 13976
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class AssociationInfo
	{
		// Token: 0x06020695 RID: 132757 RVA: 0x00B39009 File Offset: 0x00B37209
		public AssociationInfo(IAssociation association)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			this.association = association;
			this.associationGroup = association.AssociationGroup;
		}

		// Token: 0x06020696 RID: 132758 RVA: 0x00B39034 File Offset: 0x00B37234
		internal AssociationInfo(string storageName, IMetadataCatalog catalog)
		{
			string text;
			string text2;
			string text3;
			bool flag;
			AssociationInfo.ParseStorageName(storageName, out text, out text2, out text3, out flag);
			IEntity entity = catalog.GetEntity(text, text2);
			if (flag)
			{
				this.associationGroup = entity.GetAssociationGroups()[text3];
				return;
			}
			this.association = entity.GetDestinationAssociations()[text3];
			this.associationGroup = this.association.AssociationGroup;
		}

		// Token: 0x06020697 RID: 132759 RVA: 0x00B3909C File Offset: 0x00B3729C
		internal static void ParseStorageName(string storageName, out string entityNamespace, out string entityName, out string metadataObjectName, out bool isGroup)
		{
			int num = 0;
			int num2 = storageName.IndexOf(':', num);
			int num3 = int.Parse(storageName.Substring(num, num2 - num), CultureInfo.InvariantCulture);
			entityNamespace = storageName.Substring(num2 + 1, num3);
			num = num2 + 1 + num3;
			num2 = storageName.IndexOf(':', num);
			num3 = int.Parse(storageName.Substring(num, num2 - num), CultureInfo.InvariantCulture);
			entityName = storageName.Substring(num2 + 1, num3);
			num = num2 + 1 + num3;
			char c = storageName[num];
			isGroup = c == 'G';
			num++;
			num2 = storageName.IndexOf(':', num);
			num3 = int.Parse(storageName.Substring(num, num2 - num), CultureInfo.InvariantCulture);
			metadataObjectName = storageName.Substring(num2 + 1, num3);
		}

		// Token: 0x1700A5C1 RID: 42433
		// (get) Token: 0x06020698 RID: 132760 RVA: 0x00B3914C File Offset: 0x00B3734C
		internal IAssociationGroup AssociationGroup
		{
			get
			{
				return this.associationGroup;
			}
		}

		// Token: 0x1700A5C2 RID: 42434
		// (get) Token: 0x06020699 RID: 132761 RVA: 0x00B39154 File Offset: 0x00B37354
		internal IAssociation Association
		{
			get
			{
				return this.association;
			}
		}

		// Token: 0x0602069A RID: 132762 RVA: 0x00B3915C File Offset: 0x00B3735C
		internal INamespacedEntityDictionaryDictionary GetSources()
		{
			if (this.associationGroup != null)
			{
				return this.associationGroup.GetSources();
			}
			return this.association.GetSources();
		}

		// Token: 0x0602069B RID: 132763 RVA: 0x00B3917D File Offset: 0x00B3737D
		internal IEntity GetDestination()
		{
			if (this.associationGroup != null)
			{
				return this.associationGroup.GetDestination();
			}
			return this.association.GetDestination();
		}

		// Token: 0x0602069C RID: 132764 RVA: 0x00B3919E File Offset: 0x00B3739E
		internal IEntityReference GetDestinationReference()
		{
			if (this.associationGroup != null)
			{
				return this.associationGroup.DestinationReference;
			}
			return this.association.DestinationReference;
		}

		// Token: 0x1700A5C3 RID: 42435
		// (get) Token: 0x0602069D RID: 132765 RVA: 0x00B391C0 File Offset: 0x00B373C0
		internal string StorageName
		{
			get
			{
				if (this.columnName == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					IEntityReference destinationReference = this.GetDestinationReference();
					stringBuilder.Append(destinationReference.Namespace.Length);
					stringBuilder.Append(':');
					stringBuilder.Append(destinationReference.Namespace);
					stringBuilder.Append(destinationReference.Name.Length);
					stringBuilder.Append(':');
					stringBuilder.Append(destinationReference.Name);
					if (this.associationGroup != null)
					{
						stringBuilder.Append('G');
						stringBuilder.Append(this.associationGroup.Name.Length);
						stringBuilder.Append(':');
						stringBuilder.Append(this.associationGroup.Name);
					}
					else
					{
						stringBuilder.Append('A');
						stringBuilder.Append(this.association.Name.Length);
						stringBuilder.Append(':');
						stringBuilder.Append(this.association.Name);
					}
					this.columnName = stringBuilder.ToString();
				}
				return this.columnName;
			}
		}

		// Token: 0x0602069E RID: 132766 RVA: 0x00B392C7 File Offset: 0x00B374C7
		public override int GetHashCode()
		{
			return this.StorageName.GetHashCode();
		}

		// Token: 0x0602069F RID: 132767 RVA: 0x00B392D4 File Offset: 0x00B374D4
		public override bool Equals(object obj)
		{
			AssociationInfo associationInfo = obj as AssociationInfo;
			return associationInfo != null && this.IsSameAssociation(associationInfo);
		}

		// Token: 0x060206A0 RID: 132768 RVA: 0x00B392F4 File Offset: 0x00B374F4
		public bool IsSameAssociation(IAssociation otherAssociation)
		{
			if (otherAssociation == null)
			{
				throw new ArgumentNullException("otherAssociation");
			}
			return (this.association != null && this.association.Id == otherAssociation.Id) || (otherAssociation.AssociationGroup != null && this.associationGroup != null && this.associationGroup.Id == otherAssociation.AssociationGroup.Id);
		}

		// Token: 0x060206A1 RID: 132769 RVA: 0x00B39356 File Offset: 0x00B37556
		public bool IsSameAssociation(IAssociationGroup otherAssociationGroup)
		{
			if (otherAssociationGroup == null)
			{
				throw new ArgumentNullException("otherAssociationGroup");
			}
			return this.associationGroup != null && this.associationGroup.Id == otherAssociationGroup.Id;
		}

		// Token: 0x060206A2 RID: 132770 RVA: 0x00B39384 File Offset: 0x00B37584
		public bool IsSameAssociation(AssociationInfo associationInfo)
		{
			if (associationInfo == null)
			{
				throw new ArgumentNullException("associationInfo");
			}
			return (this.associationGroup != null && associationInfo.associationGroup != null && this.associationGroup.Id == associationInfo.associationGroup.Id) || (this.association != null && associationInfo.association != null && this.association.Id == associationInfo.association.Id);
		}

		// Token: 0x0401A8BD RID: 108733
		private IAssociation association;

		// Token: 0x0401A8BE RID: 108734
		private IAssociationGroup associationGroup;

		// Token: 0x0401A8BF RID: 108735
		private string columnName;
	}
}

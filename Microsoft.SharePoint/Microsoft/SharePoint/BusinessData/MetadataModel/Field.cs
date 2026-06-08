using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003633 RID: 13875
	[ClientCallableType(ServerTypeId = "2EA29BD5-5A5E-407C-A956-BA7BABC6DCC7", Name = "EntityField")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class Field : MarshalByRefObject, IField
	{
		// Token: 0x060203C0 RID: 132032 RVA: 0x00B2BF88 File Offset: 0x00B2A188
		public Field(ITypeDescriptor typeDescriptor)
		{
			if (typeDescriptor == null)
			{
				throw new ArgumentNullException("typeDescriptor");
			}
			this.typeDescriptor = typeDescriptor;
		}

		// Token: 0x1700A501 RID: 42241
		// (get) Token: 0x060203C1 RID: 132033 RVA: 0x00B2BFA5 File Offset: 0x00B2A1A5
		[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
		public string Name
		{
			get
			{
				return this.typeDescriptor.Name;
			}
		}

		// Token: 0x1700A502 RID: 42242
		// (get) Token: 0x060203C2 RID: 132034 RVA: 0x00B2BFB2 File Offset: 0x00B2A1B2
		[ClientCallable]
		public bool ContainsLocalizedDisplayName
		{
			get
			{
				return this.typeDescriptor.ContainsLocalizedDisplayName();
			}
		}

		// Token: 0x1700A503 RID: 42243
		// (get) Token: 0x060203C3 RID: 132035 RVA: 0x00B2BFBF File Offset: 0x00B2A1BF
		public string LocalizedDisplayName
		{
			get
			{
				return this.typeDescriptor.GetLocalizedDisplayName();
			}
		}

		// Token: 0x1700A504 RID: 42244
		// (get) Token: 0x060203C4 RID: 132036 RVA: 0x00B2BFCC File Offset: 0x00B2A1CC
		[ClientCallableProperty(Name = "LocalizedDisplayName")]
		public string LocalizedDisplayName_Client
		{
			get
			{
				string text = null;
				try
				{
					text = this.LocalizedDisplayName;
				}
				catch (InvalidMetadataObjectException)
				{
				}
				return text;
			}
		}

		// Token: 0x1700A505 RID: 42245
		// (get) Token: 0x060203C5 RID: 132037 RVA: 0x00B2BFF8 File Offset: 0x00B2A1F8
		public ITypeDescriptor TypeDescriptor
		{
			get
			{
				return this.typeDescriptor;
			}
		}

		// Token: 0x1700A506 RID: 42246
		// (get) Token: 0x060203C6 RID: 132038 RVA: 0x00B2C000 File Offset: 0x00B2A200
		[ClientCallable]
		public string DefaultDisplayName
		{
			get
			{
				return this.typeDescriptor.GetDefaultDisplayName();
			}
		}

		// Token: 0x0401A55A RID: 107866
		private ITypeDescriptor typeDescriptor;
	}
}

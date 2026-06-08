using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014AA RID: 5290
	[ClientCallableType(Name = "GroupCreationInformation", ServerTypeId = "{9fd1540e-59e6-47fa-9a00-5173c9c35785}", ValueObject = true)]
	internal class SPGroupCreationInformation
	{
		// Token: 0x1700419B RID: 16795
		// (get) Token: 0x0600D67F RID: 54911 RVA: 0x0054C788 File Offset: 0x0054A988
		// (set) Token: 0x0600D680 RID: 54912 RVA: 0x0054C790 File Offset: 0x0054A990
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 3)]
		[ClientCallableConstraint(FixedId = "reqex1", Type = ClientCallableConstraintType.RegularExpression, Value = "[^\\s\"/\\\\\\[\\]:|<>+=;,?*'@]+[^\"/\\\\\\[\\]:|<>+=;,?*'@]*", Sequence = 1)]
		public string Title
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x1700419C RID: 16796
		// (get) Token: 0x0600D681 RID: 54913 RVA: 0x0054C799 File Offset: 0x0054A999
		// (set) Token: 0x0600D682 RID: 54914 RVA: 0x0054C7A1 File Offset: 0x0054A9A1
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				this.m_description = value;
			}
		}

		// Token: 0x04008762 RID: 34658
		private string m_name;

		// Token: 0x04008763 RID: 34659
		private string m_description;
	}
}

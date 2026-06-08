using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x0200367A RID: 13946
	[ClientCallableType(ServerTypeId = "EA36AF83-3D6A-4AE3-9EB1-4ED8E85EB176")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class Filter : IFilter
	{
		// Token: 0x060204D1 RID: 132305 RVA: 0x00B2FC9C File Offset: 0x00B2DE9C
		internal Filter(IFilter filter)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			this.m_filter = filter;
		}

		// Token: 0x1700A54C RID: 42316
		// (get) Token: 0x060204D2 RID: 132306 RVA: 0x00B2FCB9 File Offset: 0x00B2DEB9
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
		internal string Name
		{
			get
			{
				return this.m_filter.FilterDescriptor.Name;
			}
		}

		// Token: 0x1700A54D RID: 42317
		// (get) Token: 0x060204D3 RID: 132307 RVA: 0x00B2FCCC File Offset: 0x00B2DECC
		[ClientCallable]
		internal string FilterField
		{
			get
			{
				string text = null;
				try
				{
					text = this.m_filter.FilterDescriptor.FilterField;
				}
				catch (InvalidMetadataObjectException)
				{
				}
				return text;
			}
		}

		// Token: 0x1700A54E RID: 42318
		// (get) Token: 0x060204D4 RID: 132308 RVA: 0x00B2FD04 File Offset: 0x00B2DF04
		[ClientCallable]
		internal string DefaultDisplayName
		{
			get
			{
				string text = null;
				try
				{
					text = this.m_filter.FilterDescriptor.GetDefaultDisplayName();
				}
				catch (InvalidMetadataObjectException)
				{
				}
				return text;
			}
		}

		// Token: 0x1700A54F RID: 42319
		// (get) Token: 0x060204D5 RID: 132309 RVA: 0x00B2FD3C File Offset: 0x00B2DF3C
		[ClientCallable]
		public string LocalizedDisplayName
		{
			get
			{
				string text = null;
				try
				{
					text = this.m_filter.LocalizedDisplayName;
				}
				catch (InvalidMetadataObjectException)
				{
				}
				return text;
			}
		}

		// Token: 0x1700A550 RID: 42320
		// (get) Token: 0x060204D6 RID: 132310 RVA: 0x00B2FD70 File Offset: 0x00B2DF70
		[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		internal string FilterType
		{
			get
			{
				return Enum.GetName(typeof(FilterType), this.m_filter.FilterDescriptor.Type);
			}
		}

		// Token: 0x1700A551 RID: 42321
		// (get) Token: 0x060204D7 RID: 132311 RVA: 0x00B2FD98 File Offset: 0x00B2DF98
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.MinValue, Value = 0)]
		internal int ValueCount
		{
			get
			{
				int num = 0;
				IUserInputFilter userInputFilter = this.m_filter as IUserInputFilter;
				if (userInputFilter != null)
				{
					num = userInputFilter.ValueCount;
				}
				return num;
			}
		}

		// Token: 0x1700A552 RID: 42322
		// (get) Token: 0x060204D8 RID: 132312 RVA: 0x00B2FDBE File Offset: 0x00B2DFBE
		public IFilterDescriptor FilterDescriptor
		{
			get
			{
				return this.m_filter.FilterDescriptor;
			}
		}

		// Token: 0x0401A850 RID: 108624
		private IFilter m_filter;
	}
}

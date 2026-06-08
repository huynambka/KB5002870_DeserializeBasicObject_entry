using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003734 RID: 14132
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public sealed class WildcardFilter : ComparisonFilter
	{
		// Token: 0x06020ACC RID: 133836 RVA: 0x00B5915C File Offset: 0x00B5735C
		public WildcardFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WildcardFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			if (fd == null)
			{
				throw new ArgumentNullException("fd");
			}
			if (mi == null)
			{
				throw new ArgumentNullException("mi");
			}
			IFilterDescriptorInternal filterDescriptorInternal = fd as IFilterDescriptorInternal;
			this.systemWildcard = filterDescriptorInternal.GetSystemWildcardCharacter();
			this.systemWildcardEscapeFormat = filterDescriptorInternal.GetSystemWildcardCharacterEscapeFormat();
		}

		// Token: 0x1700A66A RID: 42602
		// (get) Token: 0x06020ACD RID: 133837 RVA: 0x00B5920D File Offset: 0x00B5740D
		// (set) Token: 0x06020ACE RID: 133838 RVA: 0x00B59234 File Offset: 0x00B57434
		public string SystemIndependentValue
		{
			get
			{
				if (this.systemIndependentValue == null)
				{
					this.systemIndependentValue = this.ReverseFixupWildcardedString((string)this.Value);
				}
				return this.systemIndependentValue;
			}
			set
			{
				this.systemIndependentValue = value;
				string text = ((value == null) ? null : this.FixupWildcardedString(value));
				this.Value = text;
			}
		}

		// Token: 0x1700A66B RID: 42603
		// (get) Token: 0x06020ACF RID: 133839 RVA: 0x00B59260 File Offset: 0x00B57460
		// (set) Token: 0x06020AD0 RID: 133840 RVA: 0x00B592BC File Offset: 0x00B574BC
		public override object Value
		{
			get
			{
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				object obj = base[typeDescriptor];
				string text = obj as string;
				if (text != null || obj == null)
				{
					return text;
				}
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WildcardFilter_cs1"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
			set
			{
				if (value != null && !(value is string))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_WildcardFilter_NonStringValue"), "value");
				}
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
				if (dotNetType.Equals(typeof(string)))
				{
					base[typeDescriptor] = value;
					return;
				}
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WildcardFilter_cs2"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
		}

		// Token: 0x06020AD1 RID: 133841 RVA: 0x00B59354 File Offset: 0x00B57554
		public static string Escape(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			StringBuilder stringBuilder = new StringBuilder(str.Length + str.Length / 32);
			foreach (char c in str)
			{
				if (c == '\\' || c == '*')
				{
					stringBuilder.Append('\\');
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06020AD2 RID: 133842 RVA: 0x00B593BF File Offset: 0x00B575BF
		private string FixupWildcardedString(string clientString)
		{
			return Util.FixupWildcardedString(clientString, this.systemWildcard, this.systemWildcardEscapeFormat);
		}

		// Token: 0x06020AD3 RID: 133843 RVA: 0x00B593D3 File Offset: 0x00B575D3
		private string ReverseFixupWildcardedString(string clientString)
		{
			return Util.ReverseFixupWildcardedString(clientString, this.systemWildcard, this.systemWildcardEscapeFormat);
		}

		// Token: 0x0401AA2B RID: 109099
		private string systemWildcard;

		// Token: 0x0401AA2C RID: 109100
		private string systemWildcardEscapeFormat;

		// Token: 0x0401AA2D RID: 109101
		private string systemIndependentValue;
	}
}

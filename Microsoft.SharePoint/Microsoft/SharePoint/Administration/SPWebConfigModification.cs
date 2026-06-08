using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000750 RID: 1872
	[Guid("2BE8CC87-138D-4A5F-96A7-A842D6364FA4")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebConfigModification : SPAutoSerializingObject
	{
		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x060048FC RID: 18684 RVA: 0x0023D1F2 File Offset: 0x0023B3F2
		// (set) Token: 0x060048FD RID: 18685 RVA: 0x0023D1FC File Offset: 0x0023B3FC
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(SPResource.GetString("WebConfigEmptyValue", new object[] { "Name" }));
				}
				this.m_Name = value;
			}
		}

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x060048FE RID: 18686 RVA: 0x0023D241 File Offset: 0x0023B441
		// (set) Token: 0x060048FF RID: 18687 RVA: 0x0023D24C File Offset: 0x0023B44C
		public string Path
		{
			get
			{
				return this.m_XPath;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(SPResource.GetString("WebConfigEmptyValue", new object[] { "Path" }));
				}
				this.m_XPath = value;
			}
		}

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06004900 RID: 18688 RVA: 0x0023D291 File Offset: 0x0023B491
		// (set) Token: 0x06004901 RID: 18689 RVA: 0x0023D299 File Offset: 0x0023B499
		public uint Sequence
		{
			get
			{
				return this.m_Sequence;
			}
			set
			{
				this.m_Sequence = value;
			}
		}

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06004902 RID: 18690 RVA: 0x0023D2A2 File Offset: 0x0023B4A2
		// (set) Token: 0x06004903 RID: 18691 RVA: 0x0023D2AA File Offset: 0x0023B4AA
		public string Owner
		{
			get
			{
				return this.m_Owner;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.m_Owner = value;
			}
		}

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06004904 RID: 18692 RVA: 0x0023D2BC File Offset: 0x0023B4BC
		// (set) Token: 0x06004905 RID: 18693 RVA: 0x0023D2C4 File Offset: 0x0023B4C4
		public string Value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (value.Length == 0 && this.Type != SPWebConfigModification.SPWebConfigModificationType.EnsureChildNode)
				{
					throw new ArgumentException(SPResource.GetString("WebConfigEmptyValue", new object[] { "Value" }));
				}
				this.m_Value = value;
			}
		}

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06004906 RID: 18694 RVA: 0x0023D311 File Offset: 0x0023B511
		// (set) Token: 0x06004907 RID: 18695 RVA: 0x0023D319 File Offset: 0x0023B519
		public SPWebConfigModification.SPWebConfigModificationType Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x06004908 RID: 18696 RVA: 0x0023D322 File Offset: 0x0023B522
		// (set) Token: 0x06004909 RID: 18697 RVA: 0x0023D32A File Offset: 0x0023B52A
		internal string PreviousAttrValue
		{
			get
			{
				return this.m_PreviousAttrValue;
			}
			set
			{
				if (value != null)
				{
					this.m_PreviousAttrValue = value;
				}
			}
		}

		// Token: 0x0600490A RID: 18698 RVA: 0x0023D336 File Offset: 0x0023B536
		public SPWebConfigModification()
		{
		}

		// Token: 0x0600490B RID: 18699 RVA: 0x0023D36C File Offset: 0x0023B56C
		public SPWebConfigModification(string name, string xpath)
		{
			this.Name = name;
			this.Path = xpath;
		}

		// Token: 0x0600490C RID: 18700 RVA: 0x0023D3BC File Offset: 0x0023B5BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			SPWebConfigModification spwebConfigModification = obj as SPWebConfigModification;
			return spwebConfigModification != null && this.Name.Equals(spwebConfigModification.Name) && this.Path.Equals(spwebConfigModification.Path) && this.Value.Equals(spwebConfigModification.Value) && this.Type.Equals(spwebConfigModification.Type) && this.Owner.Equals(spwebConfigModification.Owner);
		}

		// Token: 0x0600490D RID: 18701 RVA: 0x0023D440 File Offset: 0x0023B640
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			string text = this.Name + this.Path;
			return text.GetHashCode();
		}

		// Token: 0x04002DA2 RID: 11682
		[Persisted]
		private string m_Name;

		// Token: 0x04002DA3 RID: 11683
		[Persisted]
		private uint m_Sequence = 65536U;

		// Token: 0x04002DA4 RID: 11684
		[Persisted]
		private string m_XPath;

		// Token: 0x04002DA5 RID: 11685
		[Persisted]
		private string m_Owner = string.Empty;

		// Token: 0x04002DA6 RID: 11686
		[Persisted]
		private string m_Value = string.Empty;

		// Token: 0x04002DA7 RID: 11687
		[Persisted]
		private SPWebConfigModification.SPWebConfigModificationType m_Type;

		// Token: 0x04002DA8 RID: 11688
		[Persisted]
		internal string m_PreviousAttrValue = string.Empty;

		// Token: 0x02000751 RID: 1873
		public enum SPWebConfigModificationType
		{
			// Token: 0x04002DAA RID: 11690
			EnsureChildNode,
			// Token: 0x04002DAB RID: 11691
			EnsureAttribute,
			// Token: 0x04002DAC RID: 11692
			EnsureSection
		}
	}
}

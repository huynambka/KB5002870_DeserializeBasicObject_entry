using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F7E RID: 3966
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPProviderHierarchyElement
	{
		// Token: 0x0600A192 RID: 41362 RVA: 0x00416BF8 File Offset: 0x00414DF8
		protected internal SPProviderHierarchyElement()
		{
			this.m_Name = string.Empty;
			this.m_ProviderName = string.Empty;
			this.m_HierarchyNodeID = string.Empty;
			this.m_IsLeaf = true;
			this.m_Count = -1;
			this.m_PickerEntities = new List<PickerEntity>();
			this.m_Children = new Dictionary<string, SPProviderHierarchyNode>();
		}

		// Token: 0x17003154 RID: 12628
		// (get) Token: 0x0600A193 RID: 41363 RVA: 0x00416C50 File Offset: 0x00414E50
		// (set) Token: 0x0600A194 RID: 41364 RVA: 0x00416C70 File Offset: 0x00414E70
		[DataMember(Name = "Dt")]
		internal SPEntityResultTable DataResults
		{
			get
			{
				SPEntityResultTable spentityResultTable = new SPEntityResultTable();
				spentityResultTable.AddRows(this.m_PickerEntities);
				return spentityResultTable;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
			}
		}

		// Token: 0x0600A195 RID: 41365 RVA: 0x00416C80 File Offset: 0x00414E80
		internal void CalculateCount()
		{
			if (this.Count == -1)
			{
				this.Count = 0;
				if (this.DataResults != null)
				{
					this.Count += this.DataResults.Count;
				}
				for (int i = 0; i < this.Children.Length; i++)
				{
					this.Children[i].CalculateCount();
					this.Count += this.Children[i].Count;
				}
			}
		}

		// Token: 0x17003155 RID: 12629
		// (get) Token: 0x0600A196 RID: 41366 RVA: 0x00416CF7 File Offset: 0x00414EF7
		// (set) Token: 0x0600A197 RID: 41367 RVA: 0x00416CFF File Offset: 0x00414EFF
		[DataMember(Name = "Nm")]
		[XmlElement(ElementName = "Nm")]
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
					throw new ArgumentNullException("value");
				}
				this.m_Name = value;
			}
		}

		// Token: 0x17003156 RID: 12630
		// (get) Token: 0x0600A198 RID: 41368 RVA: 0x00416D16 File Offset: 0x00414F16
		// (set) Token: 0x0600A199 RID: 41369 RVA: 0x00416D20 File Offset: 0x00414F20
		[DataMember(Name = "PNm")]
		public virtual string ProviderName
		{
			get
			{
				return this.m_ProviderName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ProviderName = value;
				foreach (SPProviderHierarchyNode spproviderHierarchyNode in this.Children)
				{
					spproviderHierarchyNode.ProviderName = value;
				}
			}
		}

		// Token: 0x17003157 RID: 12631
		// (get) Token: 0x0600A19A RID: 41370 RVA: 0x00416D62 File Offset: 0x00414F62
		// (set) Token: 0x0600A19B RID: 41371 RVA: 0x00416D6A File Offset: 0x00414F6A
		[DataMember(Name = "Id")]
		public virtual string HierarchyNodeID
		{
			get
			{
				return this.m_HierarchyNodeID;
			}
			set
			{
				this.m_HierarchyNodeID = value;
			}
		}

		// Token: 0x17003158 RID: 12632
		// (get) Token: 0x0600A19C RID: 41372 RVA: 0x00416D73 File Offset: 0x00414F73
		// (set) Token: 0x0600A19D RID: 41373 RVA: 0x00416D7B File Offset: 0x00414F7B
		[DataMember(Name = "Il")]
		public bool IsLeaf
		{
			get
			{
				return this.m_IsLeaf;
			}
			set
			{
				this.m_IsLeaf = value;
			}
		}

		// Token: 0x17003159 RID: 12633
		// (get) Token: 0x0600A19E RID: 41374 RVA: 0x00416D84 File Offset: 0x00414F84
		// (set) Token: 0x0600A19F RID: 41375 RVA: 0x00416D98 File Offset: 0x00414F98
		[DataMember(Name = "Ch")]
		public SPProviderHierarchyNode[] Children
		{
			get
			{
				return this.m_Children.Values.ToArray<SPProviderHierarchyNode>();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.m_Children == null)
				{
					this.m_Children = new Dictionary<string, SPProviderHierarchyNode>();
				}
				this.m_Children.Clear();
				for (int i = 0; i < value.Length; i++)
				{
					SPProviderHierarchyNode spproviderHierarchyNode = value[i];
					this.m_Children.Add(spproviderHierarchyNode.HierarchyNodeID, spproviderHierarchyNode);
				}
			}
		}

		// Token: 0x1700315A RID: 12634
		// (get) Token: 0x0600A1A0 RID: 41376 RVA: 0x00416DF7 File Offset: 0x00414FF7
		// (set) Token: 0x0600A1A1 RID: 41377 RVA: 0x00416DFF File Offset: 0x00414FFF
		public List<PickerEntity> EntityData
		{
			get
			{
				return this.m_PickerEntities;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_PickerEntities = value;
			}
		}

		// Token: 0x1700315B RID: 12635
		// (get) Token: 0x0600A1A2 RID: 41378 RVA: 0x00416E16 File Offset: 0x00415016
		// (set) Token: 0x0600A1A3 RID: 41379 RVA: 0x00416E1E File Offset: 0x0041501E
		[DataMember(Name = "Ct")]
		public int Count
		{
			get
			{
				return this.m_Count;
			}
			set
			{
				this.m_Count = value;
			}
		}

		// Token: 0x1700315C RID: 12636
		// (get) Token: 0x0600A1A4 RID: 41380 RVA: 0x00416E27 File Offset: 0x00415027
		[XmlIgnore]
		public bool HasChildren
		{
			get
			{
				return this.m_Children.Values.Count > 1;
			}
		}

		// Token: 0x0600A1A5 RID: 41381 RVA: 0x00416E3C File Offset: 0x0041503C
		public void AddChild(SPProviderHierarchyNode child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			this.m_IsLeaf = false;
			this.m_Children.Add(child.HierarchyNodeID, child);
			child.Parent = this;
		}

		// Token: 0x0600A1A6 RID: 41382 RVA: 0x00416E6C File Offset: 0x0041506C
		public SPProviderHierarchyNode GetChild(string identifier)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			return this.m_Children[identifier];
		}

		// Token: 0x0600A1A7 RID: 41383 RVA: 0x00416E88 File Offset: 0x00415088
		public bool HasChild(string identifier)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			return this.m_Children.ContainsKey(identifier);
		}

		// Token: 0x0600A1A8 RID: 41384 RVA: 0x00416EA4 File Offset: 0x004150A4
		public void AddEntity(PickerEntity entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			this.m_PickerEntities.Add(entity);
		}

		// Token: 0x0600A1A9 RID: 41385 RVA: 0x00416EC0 File Offset: 0x004150C0
		public void AddEntities(IEnumerable<PickerEntity> entities)
		{
			if (entities == null)
			{
				throw new ArgumentNullException("entities");
			}
			foreach (PickerEntity pickerEntity in entities)
			{
				this.m_PickerEntities.Add(pickerEntity);
			}
		}

		// Token: 0x04005CEF RID: 23791
		private string m_Name;

		// Token: 0x04005CF0 RID: 23792
		private string m_ProviderName;

		// Token: 0x04005CF1 RID: 23793
		private string m_HierarchyNodeID;

		// Token: 0x04005CF2 RID: 23794
		private bool m_IsLeaf;

		// Token: 0x04005CF3 RID: 23795
		private int m_Count;

		// Token: 0x04005CF4 RID: 23796
		private List<PickerEntity> m_PickerEntities;

		// Token: 0x04005CF5 RID: 23797
		private Dictionary<string, SPProviderHierarchyNode> m_Children;
	}
}

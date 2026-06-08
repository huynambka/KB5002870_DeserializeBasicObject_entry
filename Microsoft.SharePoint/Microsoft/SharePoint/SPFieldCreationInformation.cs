using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001411 RID: 5137
	[ClientCallableType(Name = "FieldCreationInformation", ServerTypeId = "{46C21C03-8E93-4e5a-BF90-228366397C9A}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
	internal class SPFieldCreationInformation
	{
		// Token: 0x17003E6B RID: 15979
		// (get) Token: 0x0600CDFD RID: 52733 RVA: 0x00523E46 File Offset: 0x00522046
		// (set) Token: 0x0600CDFE RID: 52734 RVA: 0x00523E4E File Offset: 0x0052204E
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string Title
		{
			get
			{
				return this.m_title;
			}
			set
			{
				this.m_title = value;
			}
		}

		// Token: 0x17003E6C RID: 15980
		// (get) Token: 0x0600CDFF RID: 52735 RVA: 0x00523E57 File Offset: 0x00522057
		// (set) Token: 0x0600CE00 RID: 52736 RVA: 0x00523E5F File Offset: 0x0052205F
		[ClientCallable(Name = "FieldTypeKind")]
		public int Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x17003E6D RID: 15981
		// (get) Token: 0x0600CE01 RID: 52737 RVA: 0x00523E68 File Offset: 0x00522068
		// (set) Token: 0x0600CE02 RID: 52738 RVA: 0x00523E70 File Offset: 0x00522070
		[ClientCallable]
		public bool Required
		{
			get
			{
				return this.m_required;
			}
			set
			{
				this.m_required = value;
			}
		}

		// Token: 0x17003E6E RID: 15982
		// (get) Token: 0x0600CE03 RID: 52739 RVA: 0x00523E79 File Offset: 0x00522079
		// (set) Token: 0x0600CE04 RID: 52740 RVA: 0x00523E81 File Offset: 0x00522081
		[ClientCallable]
		public bool IsCompactName
		{
			get
			{
				return this.m_isCompactName;
			}
			set
			{
				this.m_isCompactName = value;
			}
		}

		// Token: 0x17003E6F RID: 15983
		// (get) Token: 0x0600CE05 RID: 52741 RVA: 0x00523E8A File Offset: 0x0052208A
		// (set) Token: 0x0600CE06 RID: 52742 RVA: 0x00523E92 File Offset: 0x00522092
		[ClientCallable]
		public Guid LookupListId
		{
			get
			{
				return this.m_lookupListId;
			}
			set
			{
				this.m_lookupListId = value;
			}
		}

		// Token: 0x17003E70 RID: 15984
		// (get) Token: 0x0600CE07 RID: 52743 RVA: 0x00523E9B File Offset: 0x0052209B
		// (set) Token: 0x0600CE08 RID: 52744 RVA: 0x00523EA3 File Offset: 0x005220A3
		[ClientCallable]
		public Guid LookupWebId
		{
			get
			{
				return this.m_lookupWebId;
			}
			set
			{
				this.m_lookupWebId = value;
			}
		}

		// Token: 0x17003E71 RID: 15985
		// (get) Token: 0x0600CE09 RID: 52745 RVA: 0x00523EAC File Offset: 0x005220AC
		// (set) Token: 0x0600CE0A RID: 52746 RVA: 0x00523EB4 File Offset: 0x005220B4
		[ClientCallable]
		public StringCollection Choices
		{
			get
			{
				return this.m_choices;
			}
			set
			{
				this.m_choices = value;
			}
		}

		// Token: 0x17003E72 RID: 15986
		// (get) Token: 0x0600CE0B RID: 52747 RVA: 0x00523EBD File Offset: 0x005220BD
		// (set) Token: 0x0600CE0C RID: 52748 RVA: 0x00523EC5 File Offset: 0x005220C5
		[ClientCallable]
		public string LookupFieldName
		{
			get
			{
				return this.m_lookupFieldName;
			}
			set
			{
				this.m_lookupFieldName = value;
			}
		}

		// Token: 0x040083E3 RID: 33763
		private string m_title;

		// Token: 0x040083E4 RID: 33764
		private int m_type;

		// Token: 0x040083E5 RID: 33765
		private bool m_required;

		// Token: 0x040083E6 RID: 33766
		private bool m_isCompactName;

		// Token: 0x040083E7 RID: 33767
		private Guid m_lookupListId;

		// Token: 0x040083E8 RID: 33768
		private Guid m_lookupWebId;

		// Token: 0x040083E9 RID: 33769
		private StringCollection m_choices;

		// Token: 0x040083EA RID: 33770
		private string m_lookupFieldName;
	}
}

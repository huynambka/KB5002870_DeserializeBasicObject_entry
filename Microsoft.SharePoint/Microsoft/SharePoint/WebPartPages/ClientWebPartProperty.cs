using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D84 RID: 11652
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ClientWebPartProperty
	{
		// Token: 0x0601C3DA RID: 115674 RVA: 0x0099FC85 File Offset: 0x0099DE85
		public ClientWebPartProperty()
		{
		}

		// Token: 0x0601C3DB RID: 115675 RVA: 0x0099FC8D File Offset: 0x0099DE8D
		internal ClientWebPartProperty(ClientWebPart clientWebPart, string name, string value)
		{
			this.m_clientWebPart = clientWebPart;
			this.m_name = name;
			this.m_value = value;
			this.m_clientWebPartPropertyFlags |= ClientWebPartProperty.ClientWebPartPropertyFlag.ValueSet;
		}

		// Token: 0x170092FE RID: 37630
		// (get) Token: 0x0601C3DC RID: 115676 RVA: 0x0099FCB8 File Offset: 0x0099DEB8
		// (set) Token: 0x0601C3DD RID: 115677 RVA: 0x0099FCC0 File Offset: 0x0099DEC0
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				if (this.m_name != null || this.m_clientPropertyMetadata != null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_TryingTChangePropertyName", new object[] { this.Name }));
				}
				this.m_name = value;
			}
		}

		// Token: 0x170092FF RID: 37631
		// (get) Token: 0x0601C3DE RID: 115678 RVA: 0x0099FD08 File Offset: 0x0099DF08
		// (set) Token: 0x0601C3DF RID: 115679 RVA: 0x0099FD49 File Offset: 0x0099DF49
		public string Value
		{
			get
			{
				string text = this.m_value;
				if (!this.m_clientWebPartPropertyFlags.HasFlag(ClientWebPartProperty.ClientWebPartPropertyFlag.ValueSet) && this.m_clientPropertyMetadata != null)
				{
					text = this.m_clientPropertyMetadata.DefaultValue;
				}
				return text;
			}
			set
			{
				if (this.m_clientPropertyMetadata != null)
				{
					this.TestIfValidValue(value);
				}
				this.m_value = value;
				this.m_clientWebPartPropertyFlags |= ClientWebPartProperty.ClientWebPartPropertyFlag.ValueSet;
			}
		}

		// Token: 0x17009300 RID: 37632
		// (get) Token: 0x0601C3E0 RID: 115680 RVA: 0x0099FD70 File Offset: 0x0099DF70
		internal SPClientWebPartElement.ClientWebPartPropertyMetadata PropertyMetadata
		{
			get
			{
				return this.m_clientPropertyMetadata;
			}
		}

		// Token: 0x17009301 RID: 37633
		// (get) Token: 0x0601C3E1 RID: 115681 RVA: 0x0099FD78 File Offset: 0x0099DF78
		internal bool IsSensitive
		{
			get
			{
				return this.m_clientPropertyMetadata.PersonalizableIsSensitive;
			}
		}

		// Token: 0x17009302 RID: 37634
		// (get) Token: 0x0601C3E2 RID: 115682 RVA: 0x0099FD85 File Offset: 0x0099DF85
		internal PersonalizationScope Scope
		{
			get
			{
				return this.m_clientPropertyMetadata.PersonalizationScope;
			}
		}

		// Token: 0x17009303 RID: 37635
		// (get) Token: 0x0601C3E3 RID: 115683 RVA: 0x0099FD92 File Offset: 0x0099DF92
		internal bool ManagedLinkFixup
		{
			get
			{
				return this.m_clientPropertyMetadata.ManagedLinkFixup;
			}
		}

		// Token: 0x17009304 RID: 37636
		// (get) Token: 0x0601C3E4 RID: 115684 RVA: 0x0099FD9F File Offset: 0x0099DF9F
		internal bool ManagedLinkConvertServerLinksToRelative
		{
			get
			{
				return this.m_clientPropertyMetadata.ManagedLinkConvertServerLinksToRelative;
			}
		}

		// Token: 0x17009305 RID: 37637
		// (get) Token: 0x0601C3E5 RID: 115685 RVA: 0x0099FDAC File Offset: 0x0099DFAC
		internal bool Multilingual
		{
			get
			{
				return this.m_clientPropertyMetadata.Multilingual;
			}
		}

		// Token: 0x17009306 RID: 37638
		// (get) Token: 0x0601C3E6 RID: 115686 RVA: 0x0099FDB9 File Offset: 0x0099DFB9
		internal bool RequiresDesignerPermission
		{
			get
			{
				return this.m_clientPropertyMetadata.RequiresDesignerPermission;
			}
		}

		// Token: 0x17009307 RID: 37639
		// (get) Token: 0x0601C3E7 RID: 115687 RVA: 0x0099FDC6 File Offset: 0x0099DFC6
		internal bool WebBrowsable
		{
			get
			{
				return this.m_clientPropertyMetadata.WebBrowsable;
			}
		}

		// Token: 0x17009308 RID: 37640
		// (get) Token: 0x0601C3E8 RID: 115688 RVA: 0x0099FDD3 File Offset: 0x0099DFD3
		internal string WebDisplayName
		{
			get
			{
				return this.m_clientPropertyMetadata.WebDisplayName;
			}
		}

		// Token: 0x17009309 RID: 37641
		// (get) Token: 0x0601C3E9 RID: 115689 RVA: 0x0099FDE0 File Offset: 0x0099DFE0
		internal string WebCategory
		{
			get
			{
				return this.m_clientPropertyMetadata.WebCategory;
			}
		}

		// Token: 0x1700930A RID: 37642
		// (get) Token: 0x0601C3EA RID: 115690 RVA: 0x0099FDED File Offset: 0x0099DFED
		internal string WebDescription
		{
			get
			{
				return this.m_clientPropertyMetadata.WebDescription;
			}
		}

		// Token: 0x1700930B RID: 37643
		// (get) Token: 0x0601C3EB RID: 115691 RVA: 0x0099FDFA File Offset: 0x0099DFFA
		internal SPClientWebPartElement.ClientWebPartPropertyType PropertyType
		{
			get
			{
				return this.m_clientPropertyMetadata.PropertyType;
			}
		}

		// Token: 0x1700930C RID: 37644
		// (get) Token: 0x0601C3EC RID: 115692 RVA: 0x0099FE07 File Offset: 0x0099E007
		internal string DefaultValue
		{
			get
			{
				return this.m_clientPropertyMetadata.DefaultValue;
			}
		}

		// Token: 0x0601C3ED RID: 115693 RVA: 0x0099FE14 File Offset: 0x0099E014
		internal void SetPropertyMetadata(ClientWebPart clientWebPart, SPClientWebPartElement.ClientWebPartPropertyMetadata metadata)
		{
			this.m_clientWebPart = clientWebPart;
			this.m_clientPropertyMetadata = metadata;
		}

		// Token: 0x0601C3EE RID: 115694 RVA: 0x0099FE24 File Offset: 0x0099E024
		internal bool TestIfCurrentValueValid()
		{
			return this.TestIfValidValue(this.Value);
		}

		// Token: 0x0601C3EF RID: 115695 RVA: 0x0099FE34 File Offset: 0x0099E034
		internal bool TestIfValidValue(string value)
		{
			if (this.m_clientPropertyMetadata == null || this.m_clientWebPart == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_TryingToValidatePropertyValueWhenNoPropertyData", new object[] { this.Name }));
			}
			bool flag = this.m_clientPropertyMetadata.TestIfPropertyValueValid(value);
			if (flag)
			{
				return flag;
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyValueCannotBeNull", new object[]
				{
					this.Name,
					this.m_clientWebPart.WebPartName
				}));
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyValueIsInvalid", new object[]
			{
				value,
				this.Name,
				this.m_clientWebPart.WebPartName
			}));
		}

		// Token: 0x0601C3F0 RID: 115696 RVA: 0x0099FEF0 File Offset: 0x0099E0F0
		internal List<SPEditorPartChoicePropertyItem> GetToolPaneChoiceItems()
		{
			List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
			Dictionary<string, string> clientPropertyEnumItems = this.m_clientPropertyMetadata.GetClientPropertyEnumItems();
			foreach (string text in clientPropertyEnumItems.Keys)
			{
				string text2 = clientPropertyEnumItems[text];
				list.Add(new SPEditorPartChoicePropertyItem(text2, text));
			}
			return list;
		}

		// Token: 0x04017869 RID: 96361
		private string m_name;

		// Token: 0x0401786A RID: 96362
		private string m_value;

		// Token: 0x0401786B RID: 96363
		private SPClientWebPartElement.ClientWebPartPropertyMetadata m_clientPropertyMetadata;

		// Token: 0x0401786C RID: 96364
		private ClientWebPart m_clientWebPart;

		// Token: 0x0401786D RID: 96365
		private ClientWebPartProperty.ClientWebPartPropertyFlag m_clientWebPartPropertyFlags;

		// Token: 0x02002D85 RID: 11653
		[Flags]
		private enum ClientWebPartPropertyFlag
		{
			// Token: 0x0401786F RID: 96367
			None = 0,
			// Token: 0x04017870 RID: 96368
			ValueSet = 1,
			// Token: 0x04017871 RID: 96369
			NeedToFetchMetadata = 2
		}
	}
}
